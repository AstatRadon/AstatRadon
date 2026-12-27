let accessToken = null;
let refreshToken = null;
let refreshInFlight = null;
let currentRoleKey = null;
let currentUserName = null;
let activeCapabilities = {};
let rolePriorities = new Map();
let roleDefinitions = [];
let auditPage = 1;
let auditRecords = [];
let editingProfessionalStatusKey = null;
const $ = (selector) => document.querySelector(selector);
const login = $('#login'), app = $('#app'), toast = $('#toast');
if (location.protocol === 'file:') {
  $('#file-notice').classList.remove('hidden');
  $('#login-form button[type="submit"]').disabled = true;
}

function notify(message, error = false) {
  toast.textContent = window.astatText ? window.astatText(message) : message;
  toast.style.borderColor = error ? '#f0443888' : '#32d58366';
  toast.classList.add('show');
  window.setTimeout(() => toast.classList.remove('show'), 3200);
}

function clearControlSession(message = 'Сессия завершена. Войдите повторно.') {
  accessToken = refreshToken = null;
  currentRoleKey = currentUserName = null;
  activeCapabilities = {};
  rolePriorities = new Map();
  roleDefinitions = [];
  login.classList.remove('hidden');
  app.classList.add('hidden');
  $('#login-form').reset();
  $('#identity').textContent = '';
  $('#login-error').textContent = message;
}

async function renewControlSession() {
  if (refreshInFlight) return refreshInFlight;
  const token = refreshToken;
  if (!token) return false;
  refreshInFlight = (async () => {
    try {
      const renewed = await fetch('/auth/refresh', { method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ token }), cache: 'no-store' });
      if (!renewed.ok) return false;
      const session = await renewed.json();
      if (refreshToken !== token || typeof session.accessToken !== 'string' || !session.accessToken ||
          typeof session.refreshToken !== 'string' || !session.refreshToken) return false;
      accessToken = session.accessToken;
      refreshToken = session.refreshToken;
      return true;
    } catch { return false; }
    finally { refreshInFlight = null; }
  })();
  return refreshInFlight;
}

async function apiResponse(path, options = {}, retry = true) {
  const headers = new Headers(options.headers || {});
  if (accessToken) headers.set('Authorization', `Bearer ${accessToken}`);
  if (options.body) headers.set('Content-Type', 'application/json');
  const response = await fetch(path, { ...options, headers, cache: 'no-store' });
  if (response.status === 401) {
    if (retry && await renewControlSession()) return apiResponse(path, options, false);
    clearControlSession();
  }
  if (!response.ok) {
    const messages = { 400: 'Проверьте введённые данные.', 401: 'Сессия завершена. Войдите повторно.', 403: 'Недостаточно прав.', 404: 'Запись не найдена.', 408: 'Сервер не получил ответ вовремя (HTTP 408). Повторите позже.', 500: 'На сервере произошла ошибка (HTTP 500). Попробуйте позже.', 502: 'Шлюз API временно недоступен (HTTP 502). Попробуйте позже.', 503: 'API временно недоступен (HTTP 503). Попробуйте позже.', 504: 'API не ответил вовремя (HTTP 504). Попробуйте позже.' };
    throw new Error(messages[response.status] || `Ошибка запроса (${response.status})`);
  }
  return response;
}

async function api(path, options = {}) {
  const response = await apiResponse(path, options);
  return response.status === 204 ? null : response.json();
}

async function applyAdminModeration(body) {
  if (['block', 'unblock', 'revoke_sessions'].includes(body.action)) {
    const credentials = await window.astatControlDialogs.reauthentication('Подтвердите критическое действие модерации');
    if (!credentials) return false;
    body.reauthPassword = credentials.password;
    body.reauthTotpCode = credentials.totpCode;
  }
  await api('/account/admin/moderation', { method: 'POST', body: JSON.stringify(body) });
  return true;
}

async function showApp(data) {
  currentUserName = data.currentUser;
  currentRoleKey = data.currentRole;
  $('#identity').textContent = `${data.currentUser} · ${window.astatRole ? window.astatRole(data.currentRole) : data.currentRole}`;
  let capabilities = {};
  try { capabilities = (await api('/account/profile')).capabilities || {}; } catch { /* Backend controls every request; inaccessible panels remain hidden. */ }
  if (!accessToken) return;
  const canModerate = capabilities.canModerateCommunity === true;
  const canManageRoles = capabilities.canManageRoles === true;
  const canManageStatuses = capabilities.canManageProfessionalStatuses === true;
  const canManageSecurity = capabilities.canManageSecurity === true;
  const canAudit = capabilities.canViewAuditLogs === true;
  const isOwner = capabilities.isOwner === true;
  activeCapabilities = capabilities;
  rolePriorities = new Map();
  roleDefinitions = [];
  if (canModerate || capabilities.canManageUsers === true) {
    try {
      const hierarchy = await api('/account/admin/role-hierarchy');
      rolePriorities = new Map(hierarchy.filter(item => typeof item.key === 'string' && Number.isInteger(item.priority))
        .map(item => [item.key, item.priority]));
    } catch { /* Without authoritative priorities, hierarchy-dependent controls remain hidden. */ }
  }
  if (canManageRoles) {
    try { roleDefinitions = await api('/account/admin/role-catalog'); }
    catch { /* Role assignment stays unavailable until the server catalog loads. */ }
  }
  document.querySelector('[data-view="roles"]').hidden = !canManageRoles;
  document.querySelector('[data-view="professional-statuses"]').hidden = !canManageStatuses;
  document.querySelector('[data-view="security-policies"]').hidden = !canManageSecurity;
  document.querySelector('[data-view="audit"]').hidden = !canAudit;
  document.querySelector('[data-view="settings"]').hidden = !isOwner;
  document.querySelector('[data-view="newsroom"]').hidden = capabilities.canPublishNews !== true;
  document.querySelector('[data-view="academy"]').hidden = capabilities.canManageAcademy !== true;
  document.querySelector('#academy-progression-panel').hidden = !isOwner;
  document.querySelector('[data-view="community"]').hidden = !canModerate;
  document.querySelector('[data-view="moderation"]').hidden = !canModerate;
  document.querySelector('[data-view="support"]').hidden = capabilities.canManageSupport !== true;
  for (const view of ['achievements','releases','roadmap','incidents']) document.querySelector(`[data-view="${view}"]`).hidden = !isOwner;
  renderOverview(data);
  // Keep the protected console hidden until the server capability projection has been applied.
  login.classList.add('hidden'); app.classList.remove('hidden');
  loadOverviewHealth().catch((e) => notify(e.message, true));
  if (canAudit) loadAudit().catch((e) => notify(e.message, true));
  if (canManageSecurity) loadSecurityPolicies().catch((e) => notify(e.message, true));
  if (isOwner) loadSettings().catch((e) => notify(e.message, true));
  if (capabilities.canPublishNews === true) loadNewsroom().catch((e) => notify(e.message, true));
  if (capabilities.canManageSupport === true) loadSupport().catch((e) => notify(e.message, true));
  if (isOwner) { loadRoadmap().catch((e) => notify(e.message, true)); loadReleases().catch((e) => notify(e.message, true)); loadIncidents().catch((e) => notify(e.message, true)); }
}

function renderOverview(data) {
  const values = [data.totalUsers, data.confirmedUsers, data.newUsersLast7Days, data.activeSessions];
  $('#stats').querySelectorAll('strong').forEach((node, i) => node.textContent = Number(values[i]).toLocaleString('ru-RU'));
  for (const key of ['openReports','openSupportTickets','activeModerationCases','recentWarningsLast30Days']) {
    const card = document.querySelector(`[data-overview-stat="${key}"]`), value = data[key];
    card.hidden = value === null || value === undefined;
    if (!card.hidden) card.querySelector('strong').textContent = Number(value).toLocaleString('ru-RU');
  }
  const eventsPanel = $('#overview-events-panel'), events = $('#overview-events');
  events.replaceChildren(); eventsPanel.hidden = !Array.isArray(data.recentAdminEvents);
  if (Array.isArray(data.recentAdminEvents)) {
    if (!data.recentAdminEvents.length) events.append(element('div','empty','Административных событий пока нет.'));
    for (const item of data.recentAdminEvents) {
      const row = element('article','user-row'), details = element('div');
      details.append(element('strong','',item.action), element('small','',`${item.actor} → ${item.target} · ${new Date(item.createdAt).toLocaleString('ru-RU')}`), element('p','',item.reason));
      row.append(details); events.append(row);
    }
  }
  $('#build-hash').textContent = data.buildHash;
  $('#server-time').textContent = new Date(data.serverTime).toLocaleString('ru-RU');
}

async function loadOverviewHealth() {
  const root = $('#overview-health'), badge = $('#health-badge');
  root.replaceChildren(element('span','','Сервисы'),element('span','','Проверка…'));
  const snapshot = await api('/status/health'), components = Array.isArray(snapshot.components) ? snapshot.components : [];
  root.replaceChildren();
  if (!components.length) { root.append(element('span','','Сервисы'),element('span','','Данные не предоставлены')); badge.textContent='СТАТУС НЕИЗВЕСТЕН'; badge.className='badge warning'; return; }
  const labels = { Operational:'Работает', Degraded:'Нарушена работа', Outage:'Недоступен', Maintenance:'Обслуживание' };
  const healthy = components.every(item => item.status === 'Operational');
  badge.textContent = healthy ? 'ВСЕ СИСТЕМЫ ДОСТУПНЫ' : 'ЕСТЬ СБОИ'; badge.className = healthy ? 'badge' : 'badge warning';
  for (const item of components) {
    root.append(element('span','',item.name),element('span',item.status === 'Operational' ? 'ok' : 'health-warning',`${labels[item.status] || item.status}${item.message ? ` · ${item.message}` : ''}`));
  }
}

$('#login-form').addEventListener('submit', async (event) => {
  event.preventDefault(); $('#login-error').textContent = '';
  const form = new FormData(event.currentTarget);
  try {
    const sessionResponse = await fetch('/auth/login', { method: 'POST', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email: form.get('email'), password: form.get('password') }), cache: 'no-store' });
    if (!sessionResponse.ok) throw new Error(sessionResponse.status === 401 ? 'Неверные данные или email ещё не подтверждён.' : 'Не удалось войти.');
    const session = await sessionResponse.json(); accessToken = session.accessToken; refreshToken = session.refreshToken;
    const overview = await api('/account/admin/overview'); await showApp(overview);
  } catch (error) {
    accessToken = refreshToken = null; $('#login-error').textContent = error.message;
  }
});

document.querySelectorAll('.nav-item[data-view]').forEach((button) => button.addEventListener('click', () => {
  if (button.disabled) return;
  document.querySelectorAll('.nav-item').forEach((item) => item.classList.toggle('active', item === button));
  document.querySelectorAll('.view').forEach((view) => view.classList.toggle('hidden', view.id !== `view-${button.dataset.view}`));
  const viewLabel = button.querySelector('span')?.nextSibling?.textContent?.trim() || button.dataset.view;
  $('#page-name').textContent = `/ ${viewLabel.toLocaleUpperCase('ru-RU')}`;
  if (button.dataset.view === 'audit') loadAudit().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'health') loadHealth().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'settings') loadSettings().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'security-policies') loadSecurityPolicies().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'community') loadCommunity().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'moderation') loadModerationQueue().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'newsroom') loadNewsroom().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'support') loadSupport().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'roadmap') loadRoadmap().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'releases') loadReleases().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'incidents') loadIncidents().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'academy') loadAcademyCatalog().catch((e) => { $('#academy-editor-status').textContent = `Не удалось загрузить каталог: ${e.message}`; });
  if (button.dataset.view === 'roles') loadRoleCatalog().catch((e) => notify(e.message,true));
  if (button.dataset.view === 'professional-statuses') { loadProfessionalStatusCatalog().catch((e) => notify(e.message,true)); loadProfessionalStatusUsers().catch((e) => notify(e.message,true)); }
}));

$('#refresh-moderation').addEventListener('click',()=>loadModerationQueue().catch(e=>notify(e.message,true)));
async function loadModerationQueue(){
  const rows=await api('/account/admin/moderation/queue'),root=$('#moderation-queue');root.replaceChildren();$('#moderation-count').textContent=String(rows.length);
  if(!rows.length)root.append(element('div','empty','Активных предупреждений и ограничений нет.'));
  const actorRole=dataRole(),actorRank=rolePriorities.get(actorRole)||0,memberRank=rolePriorities.get('Member')||0;
  for(const item of rows){
    const card=element('article','user-row'),info=element('div'),title=element('strong','',`${item.name} · #${String(item.astatId).padStart(15,'0')} · ${window.astatRole?window.astatRole(item.role):item.role}`),states=[];
    if(item.blocked)states.push('Постоянная блокировка');if(item.suspendedUntil)states.push(`Временная блокировка до ${new Date(item.suspendedUntil).toLocaleString('ru-RU')}`);if(item.mutedUntil)states.push(`Ограничение чата до ${new Date(item.mutedUntil).toLocaleString('ru-RU')}`);if(item.reviewRequired)states.push('Требуется проверка');if(item.warningCount)states.push(`Предупреждений: ${item.warningCount}`);
    const state=element('small','',states.join(' · ')||'Требует внимания'),reason=element('p','',item.blocked?`Причина блокировки: ${item.reviewReason||item.latestWarning||'не указана'}`:item.reviewRequired?(item.reviewReason||'Проверка не имеет описания.'):item.latestWarning?`Последнее предупреждение: ${item.latestWarning}`:'');info.append(title,state);if(reason.textContent)info.append(reason);card.append(info);
    const targetRank=rolePriorities.get(item.role)||0;
    const canModerate=(activeCapabilities.canManageAccounts===true&&actorRank>targetRank&&item.role!=='Owner')||
      (activeCapabilities.canModerateCommunity===true&&memberRank>0&&targetRank>0&&targetRank<=memberRank);
    if(canModerate){
      const controls=element('div','role-cell'),action=element('select','role-select'),options=[['warn','Предупредить'],['suspend','Временно заблокировать'],['mute','Ограничить чат'],['unmute','Снять ограничение чата'],['revoke_sessions','Отозвать сессии']];
      if(activeCapabilities.canManageAccounts===true&&actorRank>targetRank){options.splice(2,0,['block','Заблокировать постоянно']);options.splice(4,0,['unblock','Снять блокировку'])}
      for(const [value,label]of options){const option=element('option','',label);option.value=value;action.add(option)}
      const duration=element('input','reason-input');duration.type='number';duration.min='1';duration.max='525600';duration.value='60';duration.placeholder='Минут';duration.hidden=true;
      action.onchange=()=>duration.hidden=!['suspend','mute'].includes(action.value);
      const note=element('input','reason-input');note.placeholder='Причина обязательна';note.maxLength=500;
      const apply=element('button','button secondary','Применить');apply.onclick=async()=>{if(!note.value.trim()){notify('Укажите причину действия.',true);return}if(!await window.astatControlDialogs.confirm('Подтвердите действие',`Применить «${action.options[action.selectedIndex].textContent}» к ${item.name}?`,'Применить'))return;const body={userName:item.name,action:action.value,reason:note.value.trim()};if(['suspend','mute'].includes(body.action))body.durationMinutes=Number(duration.value);try{if(!await applyAdminModeration(body))return;notify('Действие выполнено и сохранено в аудите.');await loadModerationQueue();if(actorRole!=='Moderator')await loadAudit()}catch(e){notify(e.message,true)}};
      controls.append(action,duration,note,apply);card.append(controls);
    }
    root.append(card);
  }
  const appealsRoot=$('#moderation-appeals');
  try{
    const appeals=await api('/account/admin/moderation/appeals');appealsRoot.replaceChildren();$('#appeal-count').textContent=String(appeals.length);
    if(!appeals.length){appealsRoot.append(element('div','empty','Открытых апелляций нет.'));return}
    for(const appeal of appeals){
      const card=element('article','user-row'),info=element('div'),title=element('strong','',`${appeal.userName} · #${String(appeal.astatId).padStart(15,'0')} · ${appeal.sanction}`),meta=element('small','',new Date(appeal.submittedAt).toLocaleString('ru-RU')),reason=element('p','',`Причина санкции: ${appeal.sanctionReason}`),message=element('p','',appeal.message),controls=element('div','role-cell'),decision=element('select','role-select'),response=element('input','reason-input');
      for(const [value,label] of [['accepted','Принять'],['declined','Отклонить']]){const option=element('option','',label);option.value=value;decision.add(option)}
      response.placeholder='Ответ пользователю (обязателен)';response.maxLength=1000;
      const submit=element('button','button secondary','Рассмотреть');submit.onclick=async()=>{if(response.value.trim().length<3){notify('Добавьте короткий ответ пользователю.',true);return}if(!await window.astatControlDialogs.confirm('Подтвердите решение',`${decision.value==='accepted'?'Принять':'Отклонить'} апелляцию ${appeal.userName}?`,'Сохранить'))return;const credentials=await window.astatControlDialogs.reauthentication('Подтвердите решение по апелляции');if(!credentials)return;try{await api(`/account/admin/moderation/appeals/${appeal.id}/review`,{method:'POST',body:JSON.stringify({decision:decision.value,response:response.value.trim(),reauthPassword:credentials.password,reauthTotpCode:credentials.totpCode})});notify('Решение сохранено в журнале аудита.');await loadModerationQueue();await loadAudit()}catch(e){notify(e.message,true)}};
      info.append(title,meta,reason,message);controls.append(decision,response,submit);card.append(info,controls);appealsRoot.append(card);
    }
  }catch(e){appealsRoot.replaceChildren(element('div','empty',`Апелляции недоступны: ${e.message}`));$('#appeal-count').textContent='!'}
}

const displaySupportLabel = (value) => window.astatText?.(value) ?? value;
const displayRoadmapCategory = (value) => window.astatText?.(value) ?? value;
for (const field of ['category', 'status', 'priority']) {
  for (const option of $('#roadmap-editor').elements[field].options) {
    const value = option.value;
    if (value) { option.value = value; option.textContent = displayRoadmapCategory(value); }
  }
}
async function loadSupport() {
  const rows=await api('/support/tickets'), root=$('#support-list'), assignees=await api('/account/admin/support/assignees').catch(()=>[]); root.replaceChildren();
  if(!rows.length){root.append(element('div','empty','Обращений пока нет.'));return;}
  for(const ticket of rows){
    const card=element('article','user-row'), info=element('div'), category=displaySupportLabel(ticket.category), title=element('strong','',`#${ticket.id} · ${ticket.subject}`), meta=element('small','',`${category} · ${ticket.owner} · #${String(ticket.ownerAstatId).padStart(15,'0')} · ${ticket.messages} сообщений · ${new Date(ticket.updatedAt).toLocaleString('ru-RU')}`);
    const status=document.createElement('select'); for(const v of ['Open','In Progress','Waiting for User','Resolved','Closed']){const o=element('option','',displaySupportLabel(v));o.value=v;o.selected=ticket.status===v;status.add(o)}
    const priority=document.createElement('select');for(const v of ['Low','Normal','High','Urgent']){const o=element('option','',displaySupportLabel(v));o.value=v;o.selected=ticket.priority===v;priority.add(o)}
    const assignee=document.createElement('select'),keep=element('option','','Ответственный без изменений');keep.value='__keep';assignee.add(keep);const clear=element('option','','Снять ответственного');clear.value='__clear';assignee.add(clear);for(const user of assignees){const option=element('option','',`${user.username} · #${String(user.astatId).padStart(15,'0')} · ${user.role}`);option.value=user.id;assignee.add(option)}if(ticket.assigneeId&&!assignees.some(x=>x.id===ticket.assigneeId)){const current=element('option','',`${ticket.assignee||'Текущий сотрудник'} · текущее назначение`);current.value=ticket.assigneeId;assignee.add(current)}assignee.value=ticket.assigneeId||'__keep';
    const save=element('button','button secondary','Сохранить'); save.onclick=async()=>{const value=assignee.value,body={status:status.value,priority:priority.value,clearAssignee:value==='__clear'};if(value!=='__keep'&&value!=='__clear')body.assignee=value||null;try{await api(`/account/admin/support/tickets/${ticket.id}`,{method:'PUT',body:JSON.stringify(body)});notify('Тикет обновлён; назначение записано в аудит.');await loadSupport();await loadAudit()}catch(e){notify(e.message,true)}};
    const open=element('button','button quiet','Переписка'); const thread=element('div','settings-form');thread.hidden=true;const renderMessages=async()=>{const messages=await api(`/support/tickets/${ticket.id}/messages`);thread.replaceChildren();for(const m of messages){const line=element('p');line.textContent=`${m.sender} · #${String(m.senderAstatId).padStart(15,'0')} · ${new Date(m.createdAt).toLocaleString('ru-RU')}\n${m.body}`;thread.append(line);if(m.attachmentId){const download=element('button','button secondary',`Скачать вложение: ${m.attachmentName||'файл'}`);download.onclick=async()=>{try{const response=await apiResponse(`/support/tickets/${ticket.id}/attachments/${m.attachmentId}`);const blob=await response.blob(),url=URL.createObjectURL(blob),a=document.createElement('a');a.href=url;a.download=(m.attachmentName||'attachment').replace(/[\\/:*?"<>|]/g,'_');document.body.append(a);a.click();a.remove();setTimeout(()=>URL.revokeObjectURL(url),30000)}catch(err){notify(err.message,true)}};thread.append(download)}}};open.onclick=async()=>{thread.hidden=!thread.hidden;if(!thread.hidden){try{await renderMessages();const form=document.createElement('form');form.className='search';const input=document.createElement('input');input.placeholder='Ответ пользователю';input.maxLength=8000;input.required=true;const send=element('button','button primary','Отправить');form.append(input,send);form.onsubmit=async e=>{e.preventDefault();try{await api(`/support/tickets/${ticket.id}/messages`,{method:'POST',body:JSON.stringify({body:input.value})});notify('Ответ отправлен.');await renderMessages();thread.append(form)}catch(err){notify(err.message,true)}};thread.append(form)}catch(e){notify(e.message,true)}}};
    info.append(title,meta);if(ticket.assignee)info.append(element('small','',`Ответственный: ${ticket.assignee}`));card.append(info,status,priority,assignee,save,open,thread);root.append(card);
  }
}
$('#refresh-support').addEventListener('click',()=>loadSupport().catch(e=>notify(e.message,true)));

async function loadRoadmap(){const rows=await api('/roadmap/items'),root=$('#roadmap-list');root.replaceChildren();if(!rows.length){root.append(element('div','empty','Пунктов roadmap пока нет.'));return}for(const item of rows){const row=element('article','user-row'),info=element('div'),title=element('strong','',`${item.title} · ${displayRoadmapCategory(item.status)} · ${displayRoadmapCategory(item.priority)}`),desc=element('p','',`${displayRoadmapCategory(item.category)} · ${item.description}`),edit=element('button','button secondary','Изменить'),del=element('button','button quiet','Удалить');info.append(title,desc);edit.onclick=()=>{const f=$('#roadmap-editor');f.reset();f.elements.id.value=item.id;for(const k of ['title','description','category','status','priority'])f.elements[k].value=item[k];f.classList.remove('hidden');f.scrollIntoView({behavior:'smooth'})};del.onclick=async()=>{if(!await window.astatControlDialogs.confirm('Удалить пункт roadmap',`Удалить пункт «${item.title}»?`,'Удалить'))return;try{await api(`/account/admin/roadmap/${item.id}`,{method:'DELETE'});notify('Пункт скрыт с публичного Roadmap.');await loadRoadmap();await loadAudit()}catch(e){notify(e.message,true)}};row.append(info,edit,del);root.append(row)}}
$('#roadmap-new').addEventListener('click',()=>{const f=$('#roadmap-editor');f.reset();f.elements.id.value='';f.classList.remove('hidden');f.scrollIntoView({behavior:'smooth'})});
$('#roadmap-cancel').addEventListener('click',()=>$('#roadmap-editor').classList.add('hidden'));
$('#roadmap-editor').addEventListener('submit',async e=>{e.preventDefault();const f=e.currentTarget,d=new FormData(f),id=d.get('id'),body={title:d.get('title'),description:d.get('description'),category:d.get('category'),status:d.get('status'),priority:d.get('priority')};try{await api(id?`/account/admin/roadmap/${id}`:'/account/admin/roadmap',{method:id?'PUT':'POST',body:JSON.stringify(body)});f.classList.add('hidden');notify('Roadmap обновлён и записан в аудит.');await loadRoadmap();await loadAudit()}catch(err){notify(err.message,true)}});

function safeReleaseDownloadUrl(value){if(typeof value!=='string'||!value.trim()||value.trim()!==value||/[\\\u0000-\u001f]/.test(value))return null;try{if(value.startsWith('/download/')){const local=new URL(value,location.origin);return local.origin===location.origin&&local.pathname.startsWith('/download/')?`${local.pathname}${local.search}${local.hash}`:null}if(value.startsWith('//'))return null;const external=new URL(value);return external.protocol==='https:'&&!external.username&&!external.password?external.href:null}catch{return null}}
async function loadReleases(){const rows=await api('/account/admin/releases'),root=$('#release-list');root.replaceChildren();if(!rows.length){root.append(element('div','empty','Опубликованных релизов пока нет.'));return}for(const r of rows){const channel=window.astatText?window.astatText(r.channel):r.channel;const row=element('article','user-row'),info=element('div'),title=element('strong','',`${r.version} · ${channel} · ${r.title}${r.withdrawnAt?' · отозван':''}`),meta=element('small','',`${r.sizeBytes.toLocaleString('ru-RU')} байт · SHA-256 ${r.sha256} · ${r.minOs} · ${r.publishedAt?new Date(r.publishedAt).toLocaleDateString('ru-RU'):'не опубликован'}`),notes=element('p','',r.notes),link=element('a','button secondary','Скачать'),edit=element('button','button secondary','Изменить'),withdraw=element('button','button quiet','Отозвать'),safeUrl=safeReleaseDownloadUrl(r.downloadUrl);if(safeUrl){link.href=safeUrl;link.textContent='Скачать · '+new URL(safeUrl,location.origin).host;link.target='_blank';link.rel='noopener noreferrer'}else{link.textContent='Ссылка недоступна';link.setAttribute('aria-disabled','true');link.tabIndex=-1}edit.disabled=!!r.withdrawnAt;edit.onclick=()=>beginReleaseEdit(r);withdraw.disabled=!!r.withdrawnAt;withdraw.onclick=async()=>{if(!await window.astatControlDialogs.confirm('Отозвать релиз',`Отозвать релиз ${r.version}?`,'Отозвать'))return;try{await api(`/account/admin/releases/${r.id}`,{method:'DELETE'});notify('Релиз отозван и записан в аудит.');await loadReleases();await loadAudit()}catch(e){notify(e.message,true)}};info.append(title,meta,notes);row.append(info,link,edit,withdraw);root.append(row)}}
const releaseForm=$('#release-form');
function cancelReleaseEdit(){releaseForm.reset();releaseForm.elements.id.value='';$('#release-submit').textContent='Опубликовать релиз';$('#release-cancel').classList.add('hidden')}
function beginReleaseEdit(release){for(const key of ['version','channel','title','notes','downloadUrl','sha256','sizeBytes','minOs'])releaseForm.elements[key].value=release[key];releaseForm.elements.id.value=release.id;$('#release-submit').textContent='Сохранить изменения';$('#release-cancel').classList.remove('hidden');releaseForm.scrollIntoView({behavior:window.matchMedia('(prefers-reduced-motion: reduce)').matches?'auto':'smooth',block:'start'})}
$('#release-cancel').addEventListener('click',cancelReleaseEdit);
releaseForm.addEventListener('submit',async e=>{e.preventDefault();const d=new FormData(releaseForm),id=d.get('id'),body=Object.fromEntries(d);delete body.id;body.sizeBytes=Number(body.sizeBytes);try{await api(id?`/account/admin/releases/${encodeURIComponent(id)}`:'/account/admin/releases',{method:id?'PUT':'POST',body:JSON.stringify(body)});cancelReleaseEdit();notify(id?'Релиз обновлён и записан в аудит.':'Релиз опубликован и записан в аудит.');await loadReleases();await loadAudit()}catch(err){notify(err.message,true)}});

async function loadAcademyCatalog(){const status=$('#academy-editor-status');status.textContent='Загрузка каталога…';const courses=await api('/account/admin/academy/catalog');$('#academy-content').value=JSON.stringify(courses,null,2);status.textContent=`Загружено курсов: ${courses.length}.`}
$('#academy-load').addEventListener('click',()=>loadAcademyCatalog().catch(e=>$('#academy-editor-status').textContent=`Ошибка загрузки: ${e.message}`));
$('#academy-editor').addEventListener('submit',async e=>{e.preventDefault();const status=$('#academy-editor-status'),button=e.currentTarget.querySelector('button[type="submit"]')||e.currentTarget.querySelector('button');button.disabled=true;status.textContent='Проверка и сохранение…';try{const courses=JSON.parse($('#academy-content').value);if(!Array.isArray(courses))throw new Error('Корень JSON должен быть массивом курсов.');const result=await api('/account/admin/academy/catalog',{method:'PUT',body:JSON.stringify({courses})});status.textContent=`Каталог сохранён · курсов: ${result.courses}. Изменение записано в Audit Logs.`;notify('Учебный каталог обновлён.');await loadAudit()}catch(err){status.textContent=`Не удалось сохранить: ${err.message}`;notify(err.message,true)}finally{button.disabled=false}});
$('#academy-lookup').addEventListener('submit',async e=>{e.preventDefault();const root=$('#academy-result'),id=$('#academy-account').value.trim();root.replaceChildren();try{const p=await api(`/account/admin/academy/progression/${encodeURIComponent(id)}`);root.append(element('h2','',`${p.userName} · #${String(p.astatId).padStart(15,'0')}`),element('p','',`Уровень ${p.level} · ${p.rank} · ${p.xp} XP · регистрация ${new Date(p.createdAt).toLocaleDateString('ru-RU')}`),element('h3','','Курсы'));for(const c of p.completions)root.append(element('p','',`${c.courseId} · ${c.score}% · ${new Date(c.completedAt).toLocaleString('ru-RU')}`));root.append(element('h3','','Достижения'));for(const a of p.achievements)root.append(element('p','',`${a.code} · ${a.reason} · ${new Date(a.earnedAt).toLocaleString('ru-RU')}`));if(!p.completions.length&&!p.achievements.length)root.append(element('p','empty','Подтверждённого прогресса пока нет.'))}catch(err){root.append(element('div','empty',err.message))}});
$('#achievement-form').addEventListener('submit',async e=>{e.preventDefault();const form=e.currentTarget,d=new FormData(form),target=String(d.get('target')||'').trim();if(!form.reportValidity()||!target)return;const button=form.querySelector('button[type="submit"]')||form.querySelector('button');button.disabled=true;try{await api(`/account/admin/achievements/${encodeURIComponent(target)}`,{method:'POST',body:JSON.stringify({code:d.get('code'),reason:d.get('reason')})});notify('Достижение назначено и записано в аудит.');form.reset();await loadAudit()}catch(err){notify(err.message,true)}finally{button.disabled=false}});

async function loadIncidents(){const rows=await api('/status/incidents'),root=$('#incident-list');root.replaceChildren();if(!rows.length){root.append(element('div','empty','Инцидентов и плановых работ пока нет.'));return}for(const incident of rows){const isPlanned=incident.status==='Maintenance'&&!incident.resolvedAt&&new Date(incident.startsAt).getTime()>Date.now(),row=element('article','user-row'),info=element('div'),title=element('strong','',`${isPlanned?'Запланировано · ':''}${incident.component} · ${incident.status} · ${incident.title}`),meta=element('small','',`${new Date(incident.startsAt).toLocaleString()}${incident.endsAt?' — до '+new Date(incident.endsAt).toLocaleString():''}${incident.resolvedAt?' · закрыт '+new Date(incident.resolvedAt).toLocaleString():''}`),body=element('p','',incident.message);info.append(title,meta,body);row.append(info);if(!incident.resolvedAt&&dataRole()==='Owner'){const resolve=element('button','button secondary',isPlanned?'Отменить план':'Закрыть запись');resolve.onclick=async()=>{const reason=await window.astatControlDialogs.text({title:isPlanned?'Отменить плановую работу':'Закрыть инцидент',label:'Причина',description:'Причина будет записана в журнал аудита.',minLength:3,maxLength:500,type:'textarea'});if(reason===null)return;try{await api(`/account/admin/status/incidents/${incident.id}/resolve`,{method:'PUT',body:JSON.stringify({reason})});notify(isPlanned?'Плановая работа отменена и записана в аудит.':'Запись закрыта и добавлена в аудит.');await loadIncidents();await loadAudit()}catch(e){notify(e.message,true)}};row.append(resolve)}root.append(row)}}
$('#refresh-incidents').addEventListener('click',()=>loadIncidents().catch(e=>notify(e.message,true)));
$('#incident-form').addEventListener('submit',async e=>{e.preventDefault();const d=new FormData(e.currentTarget),body={component:d.get('component'),status:d.get('status'),title:d.get('title'),message:d.get('message'),startsAt:d.get('startsAt')?new Date(d.get('startsAt')).toISOString():null,endsAt:d.get('endsAt')?new Date(d.get('endsAt')).toISOString():null};try{await api('/account/admin/status/incidents',{method:'POST',body:JSON.stringify(body)});e.currentTarget.reset();notify('Статус опубликован и записан в аудит.');await loadIncidents();await loadAudit()}catch(err){notify(err.message,true)}});

async function loadCommunity() {
  const isModerator = dataRole() === 'Moderator';
  const [channels, roleCatalog, statusCatalog] = isModerator ? [[], [], []] : await Promise.all([
    api('/account/admin/community/channels'), api('/community/role-catalog'), api('/community/professional-status-catalog')
  ]);
  const root = $('#channel-policies'); root.replaceChildren();
  if (dataRole() === 'Moderator') {
    const note = document.createElement('p'); note.textContent = 'Модератор может просматривать жалобы, но изменять режим публикации может только Admin или Owner.'; root.append(note);
  } else for (const channel of channels) {
    const row = document.createElement('section'); row.className = 'user-row';
    const name = document.createElement('strong'); name.textContent = `${channel.title}${channel.isClosed?' · закрытый':''}`;
    const select = document.createElement('select');
    for (const [value,label] of [['Everyone','Все участники'],['Admin','Только администрация'],['Moderator','Модераторы и выше'],['Selected','Выбранные роли']]) {
      const option = document.createElement('option'); option.value = value; option.textContent = label; option.selected = channel.postMode === value; select.append(option);
    }
    const roles = document.createElement('select'); roles.multiple = true; roles.size = 6; roles.className = 'channel-policy-roles'; roles.setAttribute('aria-label',`Разрешённые роли и статусы для публикации в канале ${channel.title}`);
    const choices = new Map();
    for (const candidate of roleCatalog) if (candidate.assignable && candidate.key !== 'Owner') choices.set(candidate.key,{title:candidate.title,kind:'Роль'});
    for (const status of statusCatalog) {
      const current = choices.get(status.key);
      choices.set(status.key,{title:current?`${current.title} / ${status.title}`:status.title,kind:current?'Роль или статус':'Профессиональный статус'});
    }
    const selectedRoles = new Set(channel.allowedRoles || []);
    for (const [key,choice] of choices) { const option = document.createElement('option'); option.value = key; option.textContent = `${choice.kind}: ${choice.title} · ${key}`; option.selected = selectedRoles.has(key); roles.append(option); }
    roles.setAttribute('aria-describedby',`channel-policy-hint-${channel.slug}`);
    const roleHint = element('small','hint','Можно выбрать несколько значений; Owner всегда сохраняет доступ.'); roleHint.id = `channel-policy-hint-${channel.slug}`;
    roles.hidden = channel.postMode !== 'Selected'; roleHint.hidden = roles.hidden; select.onchange = () => { roles.hidden = select.value !== 'Selected'; roleHint.hidden = roles.hidden; };
    const closedLabel = document.createElement('label'); closedLabel.className = 'channel-closed-toggle';
    const closed = document.createElement('input'); closed.type = 'checkbox'; closed.checked = channel.isClosed === true; closed.setAttribute('aria-label',`Закрытый канал ${channel.title}`);
    closedLabel.append(closed,document.createTextNode('Закрытый канал'));
    const save = document.createElement('button'); save.className = 'button secondary'; save.textContent = 'Сохранить';
    save.onclick = async () => { try { await api(`/account/admin/community/channels/${encodeURIComponent(channel.slug)}`, {method:'PUT', body:JSON.stringify({postMode:select.value,allowedRoles:Array.from(roles.selectedOptions,option=>option.value),isClosed:closed.checked})}); channel.isClosed=closed.checked; name.textContent=`${channel.title}${channel.isClosed?' · закрытый':''}`; notify(`Настройки канала ${channel.title} сохранены`); } catch(e) { notify(e.message,true); } };
    const memberPanel = document.createElement('div'); memberPanel.className = 'channel-members';
    const memberTitle = element('b','','Участники закрытого канала');
    const memberForm = document.createElement('div'); memberForm.className = 'channel-member-form';
    const astatId = document.createElement('input'); astatId.type='number'; astatId.min='1'; astatId.step='1'; astatId.placeholder='ASTAT ID'; astatId.setAttribute('aria-label',`ASTAT ID участника канала ${channel.title}`);
    const addMember = element('button','button secondary','Добавить участника'); addMember.type='button';
    const memberList = document.createElement('div'); memberList.className='channel-member-list';
    const loadMembers = async () => { const members=await api(`/account/admin/community/channels/${encodeURIComponent(channel.slug)}/members`); memberList.replaceChildren(); if(!members.length){memberList.append(element('p','muted','Список участников пуст.'));return} for(const member of members){const item=element('div','channel-member'),label=element('span','',`${member.username} · #${String(member.astatId).padStart(15,'0')}`),remove=element('button','button quiet','Убрать');remove.type='button';remove.onclick=async()=>{try{await api(`/account/admin/community/channels/${encodeURIComponent(channel.slug)}/members/${member.astatId}`,{method:'DELETE'});notify(`${member.username} удалён из закрытого канала`);await loadMembers()}catch(e){notify(e.message,true)}};item.append(label,remove);memberList.append(item)} };
    addMember.onclick=async()=>{const id=Number(astatId.value);if(!Number.isSafeInteger(id)||id<1){notify('Укажи действительный ASTAT ID.',true);return}addMember.disabled=true;try{await api(`/account/admin/community/channels/${encodeURIComponent(channel.slug)}/members/${id}`,{method:'PUT'});astatId.value='';notify('Участник добавлен в закрытый канал и действие записано в аудит.');await loadMembers()}catch(e){notify(e.message,true)}finally{addMember.disabled=false}};
    memberForm.append(astatId,addMember);memberPanel.append(memberTitle,memberForm,memberList);row.append(name,select,roles,roleHint,closedLabel,save,memberPanel);root.append(row); loadMembers().catch(e=>{memberList.append(element('p','muted',e.message))});
  }
  const [reports,forumReports] = await Promise.all([api('/account/admin/community/reports'),api('/account/admin/forum/reports')]);
  const list = $('#community-reports'); list.replaceChildren();
  if (!reports.length && !forumReports.length) { const empty=document.createElement('div'); empty.className='empty'; empty.textContent='Новых жалоб нет.'; list.append(empty); return; }
  for (const report of reports) { const card=document.createElement('article'); card.className='user-row'; const info=document.createElement('div');
    const title=document.createElement('strong'); title.textContent=`Чат #${report.messageId} · ${report.channel} · ${report.reporter} · #${String(report.reporterAstatId).padStart(15,'0')}`;
    const body=document.createElement('p'); body.textContent=report.body; const reason=document.createElement('small'); reason.textContent=`Причина: ${report.reason} · ${new Date(report.createdAt).toLocaleString()}`; info.append(title,body,reason);
    const resolve=document.createElement('button'); resolve.className='button secondary'; resolve.textContent='Закрыть жалобу'; resolve.onclick=async()=>{const note=await window.astatControlDialogs.text({title:'Решение модератора',label:'Решение',description:'Решение будет записано в журнал аудита.',initialValue:'Проверено',minLength:3,maxLength:500,type:'textarea'});if(note===null)return;try{await api(`/account/admin/community/reports/${report.id}`,{method:'PUT',body:JSON.stringify({reason:note})});notify('Жалоба закрыта; решение записано в Audit Logs');await loadCommunity();if(dataRole()!=='Moderator')await loadAudit()}catch(e){notify(e.message,true)}};
    const remove=document.createElement('button'); remove.className='button quiet'; remove.textContent='Удалить сообщение'; remove.onclick=async()=>{const reasonText=await window.astatControlDialogs.text({title:'Удалить сообщение?',label:'Причина удаления',description:'Сообщение будет удалено, а причина сохранится в аудите.',initialValue:report.reason,minLength:3,maxLength:500,type:'textarea',confirmLabel:'Удалить сообщение'});if(!reasonText)return;try{await api(`/community/messages/${report.messageId}?reason=${encodeURIComponent(reasonText)}`,{method:'DELETE'});notify('Сообщение удалено и записано в аудит');await loadCommunity()}catch(e){notify(e.message,true)}}; card.append(info,resolve,remove);list.append(card); }
  for(const report of forumReports){const card=document.createElement('article');card.className='user-row';const info=document.createElement('div'),title=document.createElement('strong'),reason=document.createElement('small');title.textContent=`Forum: ${report.title} · ${report.reporter} · #${String(report.reporterAstatId).padStart(15,'0')}`;reason.textContent=`${report.reason} · ${new Date(report.createdAt).toLocaleString()}`;info.append(title,reason);const resolve=document.createElement('button');resolve.className='button secondary';resolve.textContent='Закрыть жалобу';resolve.onclick=async()=>{const note=await window.astatControlDialogs.text({title:'Решение модератора',label:'Решение',description:'Решение будет записано в журнал аудита.',initialValue:'Проверено',minLength:3,maxLength:500,type:'textarea'});if(note===null)return;try{await api(`/account/admin/forum/reports/${report.id}`,{method:'PUT',body:JSON.stringify({reason:note})});notify('Жалоба закрыта; решение записано в Audit Logs');await loadCommunity();if(dataRole()!=='Moderator')await loadAudit()}catch(e){notify(e.message,true)}};card.append(info,resolve);list.append(card)}
}
$('#refresh-roles').addEventListener('click',()=>loadRoleCatalog().catch(e=>notify(e.message,true)));
let editingRoleKey=null;
$('#role-editor').addEventListener('submit',async event=>{
  event.preventDefault();const form=event.currentTarget,data=new FormData(form);
  const request={key:String(data.get('key')).trim(),title:String(data.get('title')).trim(),description:String(data.get('description')).trim(),color:String(data.get('color')).trim(),icon:String(data.get('icon')).trim(),priority:Number(data.get('priority')),permissions:String(data.get('permissions')).split(',').map(x=>x.trim()).filter(Boolean),assignable:data.has('assignable')};
  const credentials=await window.astatControlDialogs.reauthentication(editingRoleKey?'Подтвердите изменение пользовательской роли':'Подтвердите создание пользовательской роли');if(!credentials)return;request.reauthPassword=credentials.password;request.reauthTotpCode=credentials.totpCode;
  try{if(editingRoleKey){delete request.key;await api(`/account/admin/role-definitions/${encodeURIComponent(editingRoleKey)}`,{method:'PUT',body:JSON.stringify(request)});notify('Роль обновлена и записана в аудит.')}else{await api('/account/admin/role-definitions',{method:'POST',body:JSON.stringify(request)});notify('Роль создана и записана в аудит.')}editingRoleKey=null;form.reset();form.elements.key.readOnly=false;form.querySelector('button').textContent='Создать роль';form.elements.color.value='#38BDF8';form.elements.icon.value='shield';form.elements.priority.value='100';form.elements.assignable.checked=true;await loadRoleCatalog();await loadAudit()}catch(e){$('#role-message').textContent=e.message}
});
async function loadRoleCatalog(){
  const root=$('#role-list');root.replaceChildren(element('div','empty','Загрузка каталога…'));
  const roles=await api('/account/admin/role-catalog');roleDefinitions=roles;rolePriorities=new Map(roles.filter(item=>typeof item.key==='string'&&Number.isInteger(item.priority)).map(item=>[item.key,item.priority]));root.replaceChildren();if(!roles.length){root.append(element('div','empty','Каталог пуст.'));return}
  const table=element('table','data-table'),head=table.createTHead().insertRow();['РОЛЬ','КЛЮЧ','ПРАВА','ТИП','ДЕЙСТВИЯ'].forEach(x=>head.append(element('th','',x)));const body=table.createTBody();
  for(const role of roles){const row=body.insertRow();row.insertCell().textContent=role.title;row.insertCell().textContent=role.key;row.insertCell().textContent=(role.permissions||[]).join(', ')||'Нет специальных прав';row.insertCell().textContent=role.isSystem?'Системная':'Пользовательская';const actions=row.insertCell();const history=element('button','button secondary','История');history.onclick=async()=>{try{const events=await api(`/account/admin/role-definitions/${encodeURIComponent(role.key)}/history`);notify(events.length?events.map(x=>`${x.action} · ${x.reason} · ${new Date(x.createdAt).toLocaleString('ru-RU')}`).join(' | '):'История пока пуста.')}catch(e){notify(e.message,true)}};actions.append(history);if(!role.isSystem){const edit=element('button','button secondary','Изменить');edit.onclick=()=>{const f=$('#role-editor');editingRoleKey=role.key;f.elements.key.value=role.key;f.elements.key.readOnly=true;f.elements.title.value=role.title;f.elements.description.value=role.description;f.elements.color.value=role.color;f.elements.icon.value=role.icon;f.elements.priority.value=role.priority;f.elements.permissions.value=(role.permissions||[]).join(', ');f.elements.assignable.checked=role.assignable;f.querySelector('button').textContent='Сохранить изменения';f.scrollIntoView({behavior:'smooth'})};actions.append(edit);const del=element('button','button quiet','Удалить');del.onclick=async()=>{if(!await window.astatControlDialogs.confirm('Удалить роль',`Удалить пользовательскую роль «${role.title}»?`,'Удалить'))return;const credentials=await window.astatControlDialogs.reauthentication('Подтвердите удаление пользовательской роли');if(!credentials)return;try{await api(`/account/admin/role-definitions/${encodeURIComponent(role.key)}/delete`,{method:'POST',body:JSON.stringify({reauthPassword:credentials.password,reauthTotpCode:credentials.totpCode})});notify('Роль удалена.');await loadRoleCatalog();await loadAudit()}catch(e){notify(e.message,true)}};actions.append(del)}}root.append(table)
}
$('#status-search').addEventListener('submit',async event=>{event.preventDefault();await loadProfessionalStatusUsers(new FormData(event.currentTarget).get('query'))});
$('#status-cancel').addEventListener('click',resetProfessionalStatusEditor);
$('#status-editor').addEventListener('submit',async event=>{
  event.preventDefault();const form=event.currentTarget,data=new FormData(form),request={key:editingProfessionalStatusKey?null:String(data.get('key')).trim(),title:String(data.get('title')).trim(),description:String(data.get('description')).trim(),color:String(data.get('color')).toUpperCase(),icon:String(data.get('icon')).trim(),displayPriority:Number(data.get('displayPriority'))};
  try{await api(editingProfessionalStatusKey?`/account/admin/professional-statuses/${encodeURIComponent(editingProfessionalStatusKey)}`:'/account/admin/professional-statuses',{method:editingProfessionalStatusKey?'PUT':'POST',body:JSON.stringify(request)});notify(editingProfessionalStatusKey?'Статус обновлён и записан в аудит.':'Статус создан и записан в аудит.');resetProfessionalStatusEditor();await loadProfessionalStatusCatalog();await loadAudit()}catch(e){$('#status-message').textContent=e.message}
});
function resetProfessionalStatusEditor(){const form=$('#status-editor');form.reset();editingProfessionalStatusKey=null;form.elements.key.readOnly=false;$('#status-editor-title').textContent='Создать пользовательский статус';form.querySelector('button[type="submit"]').textContent='Создать статус';$('#status-cancel').classList.add('hidden');$('#status-message').textContent=''}
async function loadProfessionalStatusCatalog(){
  const root=$('#status-catalog'),statuses=await api('/account/admin/professional-statuses');root.replaceChildren();
  if(!statuses.length){root.append(element('div','empty','Каталог пуст.'));return}
  const table=element('table','data-table'),head=table.createTHead().insertRow();['СТАТУС','КЛЮЧ','ПРИОРИТЕТ','ТИП','ДЕЙСТВИЯ'].forEach(x=>head.append(element('th','',x)));const body=table.createTBody();
  for(const item of statuses){const row=body.insertRow(),label=element('strong','',item.title),desc=element('small','',item.description);label.style.color=item.color;const titleCell=row.insertCell();titleCell.append(label,document.createElement('br'),desc);row.insertCell().textContent=item.key;row.insertCell().textContent=String(item.displayPriority);row.insertCell().textContent=item.isSystem?'Встроенный':'Пользовательский';const actions=row.insertCell();const history=element('button','button secondary','История');history.onclick=async()=>{try{const events=await api(`/account/admin/professional-statuses/${encodeURIComponent(item.key)}/history`);notify(events.length?events.map(x=>`${x.action} · ${x.actor} · ${new Date(x.createdAt).toLocaleString('ru-RU')}`).join(' | '):'История пока пуста.')}catch(e){notify(e.message,true)}};actions.append(history);if(item.isSystem)continue;const edit=element('button','button secondary','Изменить');edit.onclick=()=>{const f=$('#status-editor');editingProfessionalStatusKey=item.key;f.elements.key.value=item.key;f.elements.key.readOnly=true;f.elements.title.value=item.title;f.elements.description.value=item.description;f.elements.color.value=item.color;f.elements.icon.value=item.icon;f.elements.displayPriority.value=String(item.displayPriority);$('#status-editor-title').textContent=`Изменить статус: ${item.title}`;f.querySelector('button[type="submit"]').textContent='Сохранить изменения';$('#status-cancel').classList.remove('hidden');$('#status-message').textContent='';f.scrollIntoView({behavior:'smooth'})};const del=element('button','button quiet','Удалить');del.onclick=async()=>{if(!await window.astatControlDialogs.confirm('Удалить статус',`Удалить «${item.title}»? Используемый статус удалить нельзя.`,'Удалить'))return;try{await api(`/account/admin/professional-statuses/${encodeURIComponent(item.key)}`,{method:'DELETE'});notify('Статус удалён и записан в аудит.');await loadProfessionalStatusCatalog();await loadAudit()}catch(e){notify(e.message,true)}};actions.append(edit,del)}root.append(table)
}
async function loadProfessionalStatusUsers(term){
  const root=$('#status-users');if(term===undefined){root.replaceChildren(element('div','empty','Введите поисковый запрос.'));return}root.replaceChildren(element('div','empty','Идёт поиск…'));
  try{const [users,statuses]=await Promise.all([api(`/account/admin/professional-statuses/users?query=${encodeURIComponent(String(term).trim())}`),api('/account/admin/professional-statuses')]);root.replaceChildren();if(!users.length){root.append(element('div','empty','Совпадений нет.'));return}
    for(const user of users){const row=element('article','user-row'),details=element('div'),title=element('strong','',`${user.userName} · ASTAT #${String(user.astatId).padStart(15,'0')}`),meta=element('small','',`Административная роль: ${user.role} · профессиональный статус: ${user.professionalStatus}`);details.append(title,meta);const select=element('select','role-select');for(const status of statuses){const option=element('option','',status.title);option.value=status.key;option.selected=status.key===user.professionalStatus;select.append(option)}const reason=element('input','reason-input');reason.placeholder='Обязательное основание (3–500 символов)';reason.maxLength=500;reason.style.width='260px';const save=element('button','button primary','Назначить');save.onclick=async()=>{if(reason.value.trim().length<3){notify('Укажите основание (не менее 3 символов).',true);return}try{await api(`/account/admin/users/${encodeURIComponent(user.accountId)}/professional-status`,{method:'PUT',body:JSON.stringify({status:select.value,reason:reason.value.trim()})});notify('Статус назначен, запись внесена в аудит.');await loadProfessionalStatusUsers(term);await loadAudit()}catch(e){notify(e.message,true)}};const history=element('button','button secondary','История');history.onclick=async()=>{try{const events=await api(`/account/admin/users/${encodeURIComponent(user.accountId)}/professional-status-history`);notify(events.length?events.map(x=>`${x.oldStatus} → ${x.newStatus} · ${x.reason} · ${new Date(x.createdAt).toLocaleString('ru-RU')}`).join(' | '):'История пока пуста.')}catch(e){notify(e.message,true)}};row.append(details,select,reason,save,history);root.append(row)}
  }catch(e){root.replaceChildren(element('div','empty',e.message))}
}
function dataRole(){return currentRoleKey||''}
async function loadNewsroom() {
  const rows=await api('/dispatch'),root=$('#news-list');root.replaceChildren();
  if(!rows.length){const e=document.createElement('div');e.className='empty';e.textContent='Публикаций пока нет.';root.append(e);return}
  for(const n of rows){const row=document.createElement('article');row.className='user-row';const details=document.createElement('div');const title=document.createElement('strong');title.textContent=`${n.pinned?'◆ ':''}${n.title}`;const meta=document.createElement('small');meta.textContent=`${n.category} · ${n.author} · ${new Date(n.createdAt).toLocaleString()} · ${n.read?'прочитано':'непрочитано'}`;const summary=document.createElement('p');summary.textContent=n.summary;details.append(title,meta,summary);
    const edit=document.createElement('button');edit.className='button secondary';edit.textContent='Изменить';edit.onclick=()=>{const f=$('#news-editor');f.reset();f.classList.remove('hidden');for(const k of ['id','title','summary','category','body','imageUrl','appVersion'])if(f.elements[k])f.elements[k].value=k==='id'?n.id:(n[k]||'');f.elements.pinned.checked=n.pinned;f.scrollIntoView({behavior:'smooth'})};
    const del=document.createElement('button');del.className='button quiet';del.textContent='Удалить';del.onclick=async()=>{if(!await window.astatControlDialogs.confirm('Удалить новость',`Удалить новость «${n.title}»?`,'Удалить'))return;const credentials=await window.astatControlDialogs.reauthentication('Подтвердите удаление официальной новости');if(!credentials)return;try{await api(`/account/admin/news/${n.id}/delete`,{method:'POST',body:JSON.stringify({reauthPassword:credentials.password,reauthTotpCode:credentials.totpCode})});notify('Новость удалена');await loadNewsroom()}catch(e){notify(e.message,true)}};row.append(details,edit,del);root.append(row)}
}
$('#news-new').addEventListener('click',()=>{const f=$('#news-editor');f.reset();f.classList.remove('hidden');f.scrollIntoView({behavior:'smooth'})});
$('#news-cancel').addEventListener('click',()=>$('#news-editor').classList.add('hidden'));
$('#news-editor').addEventListener('submit',async e=>{e.preventDefault();const f=e.currentTarget,d=new FormData(f),id=d.get('id');const credentials=await window.astatControlDialogs.reauthentication('Подтвердите публикацию официальной новости');if(!credentials)return;const request={title:d.get('title'),summary:d.get('summary'),category:d.get('category'),body:d.get('body'),imageUrl:d.get('imageUrl')||null,appVersion:d.get('appVersion')||null,pinned:d.has('pinned'),reauthPassword:credentials.password,reauthTotpCode:credentials.totpCode};try{await api(id?`/account/admin/news/${id}`:'/account/admin/news',{method:id?'PUT':'POST',body:JSON.stringify(request)});f.classList.add('hidden');notify('Публикация сохранена');await loadNewsroom()}catch(error){$('#news-message').textContent=error.message}});

$('#refresh-overview').addEventListener('click', async () => {
  try { renderOverview(await api('/account/admin/overview')); await loadOverviewHealth(); notify('Сводка обновлена.'); }
  catch (e) { notify(e.message, true); }
});

$('#search-form').addEventListener('submit', async (event) => {
  event.preventDefault(); userPage = 1; await refreshUsers();
});

function element(tag, className, text) {
  const node = document.createElement(tag); if (className) node.className = className;
  if (text !== undefined) node.textContent = text; return node;
}

function renderUsers(users) {
  const container = $('#user-results'); container.replaceChildren();
  if (!users.length) { container.append(element('div', 'empty', 'Совпадений нет.')); return; }
  const table = element('table', 'data-table'), head = table.createTHead().insertRow();
  ['АККАУНТ', 'EMAIL', 'СОЗДАН', 'ASTAT ID / UUID', 'РОЛЬ / УПРАВЛЕНИЕ', 'СОСТОЯНИЕ'].forEach((label) => head.append(element('th', '', label)));
  const body = table.createTBody();
  for (const user of users) {
    const row = body.insertRow();
    row.insertCell().textContent = user.userName;
    row.insertCell().textContent = `${user.email}${user.emailConfirmed ? '' : ' · не подтверждён'}`;
    row.insertCell().textContent = new Date(user.createdAt).toLocaleDateString('ru-RU');
    const idCell=row.insertCell();idCell.append(element('span','mono',`#${String(user.astatId).padStart(15,'0')}`),element('small','sub-id',user.accountId));
    const cell = row.insertCell();
    const role = user.roles?.[0] || 'Guest';
    const label = element('span', 'badge-role', role); cell.append(label);
    const profile = element('button','button secondary','Карточка'); profile.type='button';
    profile.setAttribute('aria-label',`Открыть карточку администратора: ${user.userName}`);
    profile.addEventListener('click',()=>loadAdminUserDetail(user)); cell.append(profile);
    if (user.userName === currentUserName) { const selfState=row.insertCell();selfState.className='state-cell';selfState.textContent='Текущий аккаунт';continue; }
    const actorRank = rolePriorities.get(currentRoleKey) || 0;
    const targetRank = rolePriorities.get(role) || 0;
    const stateCell = row.insertCell(); stateCell.className = 'state-cell';
    const state = user.isBlocked ? 'Блокировка' : user.suspendedUntil && new Date(user.suspendedUntil) > new Date() ? 'Временный бан' : user.mutedUntil && new Date(user.mutedUntil) > new Date() ? 'Мут' : 'Активен';
    stateCell.textContent = `${state}${user.warningCount ? ` · ${user.warningCount} предупрежд.` : ''}`;
    const details = element('details', 'user-actions'); const summary = element('summary', '', 'Действия'); details.append(summary);
    if (activeCapabilities.canManageRoles === true && actorRank > targetRank && targetRank > 0) {
      const assignable = roleDefinitions.filter(candidate => candidate.assignable === true && candidate.key !== 'Owner' &&
        Number.isInteger(candidate.priority) && candidate.priority < actorRank && candidate.priority !== targetRank);
      const wrap = element('div', 'role-cell'); const select = element('select', 'role-select');
      const placeholder = element('option', '', 'Назначить роль…'); placeholder.value = ''; select.add(placeholder);
      assignable.forEach(candidate => { const option = element('option', '', `${candidate.title} · ${candidate.key}`); option.value = candidate.key; select.add(option); });
      const reason = element('input', 'reason-input'); reason.placeholder = 'Причина'; reason.maxLength = 500;
      const save = element('button', 'button', 'Сохранить роль');
      save.addEventListener('click', async () => {
        if (!select.value || !reason.value.trim()) { notify('Укажите новую роль и причину.', true); return; }
        if (!await window.astatControlDialogs.confirm('Изменить роль пользователя',`Изменить роль ${user.userName} на ${select.value}?`,'Изменить роль')) return;
        const credentials=await window.astatControlDialogs.reauthentication('Подтвердите назначение роли');if(!credentials)return;
        try { await api('/account/admin/roles', { method:'POST', body:JSON.stringify({userName:user.userName,role:select.value,reason:reason.value.trim(),reauthPassword:credentials.password,reauthTotpCode:credentials.totpCode}) }); notify('Роль изменена.'); await refreshUsers(); }
        catch (error) { notify(error.message,true); }
      }); wrap.append(select,reason,save); details.append(wrap);
    }
    const actions = element('div','role-cell'); const actionSelect = element('select','role-select');
    [['warn','Предупреждение'],['suspend','Временная блокировка'],['block','Постоянная блокировка'],['mute','Ограничить сообщения'],['unmute','Снять мут'],['unblock','Снять блокировку'],['revoke_sessions','Отозвать сессии']]
      .forEach(([value,text])=>{const option=element('option','',text);option.value=value;actionSelect.add(option);});
    const duration=element('input','reason-input');duration.type='number';duration.min='1';duration.max='525600';duration.placeholder='Минут';duration.value='60';
    const reason=element('input','reason-input');reason.placeholder='Причина обязательна';reason.maxLength=500;
    const apply=element('button','button','Применить');
    apply.addEventListener('click',async()=>{
      if(!reason.value.trim()){notify('Укажите причину.',true);return;}
      const action=actionSelect.value;
      if(!await window.astatControlDialogs.confirm('Подтвердите действие модерации',`Применить действие к ${user.userName}?`,'Применить'))return;
      const body={userName:user.userName,action,reason:reason.value.trim()};
      if(action==='mute'||action==='suspend')body.durationMinutes=Number(duration.value);
      try{if(!await applyAdminModeration(body))return;notify('Действие применено и записано в аудит.');await refreshUsers();await loadAudit();}
      catch(error){notify(error.message,true);}
    });
    actions.append(actionSelect,duration,reason,apply); details.append(actions);
    const canModerate=(activeCapabilities.canManageAccounts===true&&actorRank>targetRank&&role!=='Owner')||
      (activeCapabilities.canModerateCommunity===true&&(rolePriorities.get('Member')||0)>0&&targetRank>0&&targetRank<=(rolePriorities.get('Member')||0));
    actions.hidden=!canModerate;
    const profileReason=element('input','reason-input');profileReason.placeholder='Причина для сброса/удаления';profileReason.maxLength=500;
    if(activeCapabilities.canManageAccounts===true&&actorRank>targetRank&&targetRank>0&&role!=='Owner'){
      const reset=element('button','button','Отправить сброс пароля');
      reset.addEventListener('click',async()=>{if(!profileReason.value.trim()){notify('Укажите причину.',true);return;}if(!await window.astatControlDialogs.confirm('Сброс пароля',`Отправить ссылку сброса на ${user.email}?`,'Отправить'))return;const credentials=await window.astatControlDialogs.reauthentication('Подтвердите сброс пароля аккаунта');if(!credentials)return;try{await api('/account/admin/reset',{method:'POST',body:JSON.stringify({userName:user.userName,reason:profileReason.value.trim(),password:credentials.password,totpCode:credentials.totpCode})});notify('Ссылка и код сброса отправлены на email.');await loadAudit();}catch(e){notify(e.message,true);}});
      const remove=element('button','button danger','Удалить аккаунт');
      remove.addEventListener('click',async()=>{const confirmName=await window.astatControlDialogs.text({title:'Подтвердите удаление аккаунта',label:`Введите username ${user.userName}`,description:'Удаление анонимизирует аккаунт и не может быть отменено.',minLength:1,maxLength:32,confirmLabel:'Продолжить'});if(confirmName!==user.userName)return;if(!profileReason.value.trim()){notify('Укажите причину.',true);return;}if(!await window.astatControlDialogs.confirm('Подтвердите удаление аккаунта','Удаление необратимо для пользователя. Продолжить?','Продолжить'))return;const credentials=await window.astatControlDialogs.reauthentication('Подтвердите удаление аккаунта');if(!credentials)return;try{await api('/account/admin/delete',{method:'POST',body:JSON.stringify({userName:user.userName,confirmation:confirmName,reason:profileReason.value.trim(),password:credentials.password,totpCode:credentials.totpCode})});notify('Аккаунт удалён с анонимизацией данных.');await refreshUsers();await loadAudit();}catch(e){notify(e.message,true);}});
      details.append(profileReason,element('div','role-cell')); details.lastChild.append(reset,remove);
    }
    const history=element('button','button','История нарушений');
    history.addEventListener('click',async()=>{try{const events=await api(`/account/admin/history?userName=${encodeURIComponent(user.userName)}`);notify(events.length?events.map(x=>`${x.action}: ${x.reason}`).join(' · '):'Нарушений нет.');}catch(e){notify(e.message,true);}});
    details.append(history); cell.append(details);
  }
  container.append(table);
}

async function loadAdminUserDetail(user){
  const root=$('#user-detail');root.classList.remove('hidden');root.replaceChildren(element('div','empty','Загружаю карточку пользователя…'));
  try{
    const data=await api(`/account/admin/users/${encodeURIComponent(user.accountId)}/detail`),account=data.account,permissions=data.permissions;
    root.replaceChildren();
    const header=element('div','panel-head'),title=element('h2','',`${account.userName} · ASTAT #${String(account.astatId).padStart(15,'0')}`),close=element('button','button secondary','Закрыть');close.type='button';close.onclick=()=>root.classList.add('hidden');header.append(title,close);root.append(header);
    const state=account.blocked?'Заблокирован':account.reviewRequired?'Требует проверки':account.suspendedUntil&&new Date(account.suspendedUntil)>new Date()?`Приостановлен до ${new Date(account.suspendedUntil).toLocaleString('ru-RU')}`:account.mutedUntil&&new Date(account.mutedUntil)>new Date()?`Ограничен чат до ${new Date(account.mutedUntil).toLocaleString('ru-RU')}`:'Активен';
    const fields=[`UUID: ${account.accountId}`,`Email подтверждён: ${account.emailConfirmed?'да':'нет'}`,`Роль: ${account.role}`,`Профессиональный статус: ${account.professionalStatus}`,`Регистрация: ${new Date(account.createdAt).toLocaleString('ru-RU')}`,`Состояние: ${state}`];
    if(typeof account.email==='string')fields.splice(1,0,`Email: ${account.email}`);
    if(account.lastActivity)fields.push(`Последняя активность: ${new Date(account.lastActivity).toLocaleString('ru-RU')}`);
    if(typeof account.mfaEnabled==='boolean')fields.push(`MFA: ${account.mfaEnabled?'включена':'не включена'} · активные сессии: ${account.activeSessionCount}`);
    if(account.blockReason)fields.push(`Причина блокировки: ${account.blockReason}`);if(account.reviewReason)fields.push(`Причина проверки: ${account.reviewReason}`);
    root.append(element('p','',fields.join('\n')));
    const addHistory=(heading,items,format)=>{const section=element('section','user-detail-history');section.append(element('h3','',heading));if(!Array.isArray(items)||!items.length)section.append(element('p','muted','Записей пока нет.'));else for(const item of items.slice(0,30))section.append(element('p','',format(item)));root.append(section)};
    if(Array.isArray(data.sessions))addHistory('Активные сессии',data.sessions,item=>`${item.deviceName} · последняя активность ${new Date(item.lastSeenAt).toLocaleString('ru-RU')} · срок ${new Date(item.expiresAt).toLocaleString('ru-RU')}`);
    if(permissions.canManageRoles||permissions.canViewAudit)addHistory('История ролей',data.roleHistory,item=>`${new Date(item.createdAt).toLocaleString('ru-RU')} · ${item.oldRole||'старое значение не сохранено'} → ${item.newRole||'значение не сохранено'} · ${item.actor} · ${item.reason}`);
    if(permissions.canModerate||permissions.canViewAudit)addHistory('История модерации',data.moderationHistory,item=>`${new Date(item.createdAt).toLocaleString('ru-RU')} · ${item.actor} · ${item.action} · ${item.reason}`);
    if(permissions.canManageStatuses)addHistory('Профессиональные статусы',data.professionalStatusHistory,item=>`${new Date(item.createdAt).toLocaleString('ru-RU')} · ${item.oldStatus} → ${item.newStatus} · ${item.actor} · ${item.reason}`);
    const actorRank=rolePriorities.get(currentRoleKey)||0,targetRank=rolePriorities.get(account.role)||0;
    const canRevokeSessions=(permissions.canManageAccounts===true&&actorRank>targetRank&&account.role!=='Owner')||(permissions.canModerate===true&&targetRank>0&&targetRank<=(rolePriorities.get('Member')||0));
    if(user.userName!==currentUserName&&canRevokeSessions){
    const revoke=element('button','button danger','Отозвать все сессии');revoke.type='button';revoke.onclick=async()=>{const reason=await window.astatControlDialogs.text({title:'Отозвать сессии пользователя',label:'Причина',description:'Пользователь выйдет со всех устройств; действие попадёт в аудит.',minLength:3,maxLength:500,confirmLabel:'Продолжить'});if(reason===null)return;if(!await window.astatControlDialogs.confirm('Подтвердите отзыв сессий',`Завершить все сессии ${user.userName}?`,'Отозвать'))return;try{if(!await applyAdminModeration({userName:user.userName,action:'revoke_sessions',reason}))return;notify('Сессии отозваны и действие записано в аудит.');await loadAdminUserDetail(user);await refreshUsers()}catch(e){notify(e.message,true)}};root.append(revoke);
    }
    if(permissions.canManageAccounts){
      const notesSection=element('section','user-detail-history');notesSection.append(element('h3','','Приватные административные заметки'));const noteList=element('div','');notesSection.append(noteList);
      const renderNotes=notes=>{noteList.replaceChildren();if(!notes.length){noteList.append(element('p','muted','Заметок пока нет.'));return}for(const note of notes)noteList.append(element('p','',`${new Date(note.createdAt).toLocaleString('ru-RU')} · ${note.author}: ${note.note}`))};
      renderNotes(await api(`/account/admin/users/${encodeURIComponent(user.accountId)}/notes`));
      const form=document.createElement('form'),input=document.createElement('textarea');input.maxLength=2000;input.minLength=3;input.required=true;input.placeholder='Заметка видна только администраторам с правом управления аккаунтами';input.setAttribute('aria-label','Новая административная заметка');const save=element('button','button primary','Добавить заметку');save.type='submit';form.append(input,save);form.addEventListener('submit',async event=>{event.preventDefault();save.disabled=true;try{await api(`/account/admin/users/${encodeURIComponent(user.accountId)}/notes`,{method:'POST',body:JSON.stringify({note:input.value})});input.value='';renderNotes(await api(`/account/admin/users/${encodeURIComponent(user.accountId)}/notes`));notify('Заметка сохранена и записана в аудит.')}catch(e){notify(e.message,true)}finally{save.disabled=false}});notesSection.append(form);root.append(notesSection);
    }
    root.scrollIntoView({behavior:'smooth',block:'start'});
  }catch(error){root.replaceChildren(element('div','empty',error.message));}
}

let userPage = 1;
async function refreshUsers(){
  const query=$('#search-query').value.trim(),sort=$('#user-sort').value.split(':'),params=new URLSearchParams({query,page:String(userPage),pageSize:'50',state:$('#user-state').value,role:$('#user-role').value.trim(),sort:sort[0],direction:sort[1]});
  const container=$('#user-results'),pagination=$('#user-pagination');container.replaceChildren(element('div','empty','Идёт поиск…'));pagination.replaceChildren();
  try{
    const response=await apiResponse(`/account/admin/users?${params}`),users=await response.json();
    const total=Number(response.headers.get('X-Total-Count')||0),page=Number(response.headers.get('X-Current-Page')||userPage),size=Number(response.headers.get('X-Page-Size')||50),pages=Math.max(1,Math.ceil(total/size));
    userPage=page;renderUsers(users);pagination.append(element('span','muted',`${total} пользователей · страница ${page} из ${pages}`));
    const prev=element('button','button secondary','Назад'),next=element('button','button secondary','Дальше');prev.type=next.type='button';prev.disabled=page<=1;next.disabled=page>=pages;
    prev.onclick=()=>{userPage=Math.max(1,page-1);refreshUsers().catch(e=>notify(e.message,true))};next.onclick=()=>{userPage=Math.min(pages,page+1);refreshUsers().catch(e=>notify(e.message,true))};pagination.append(prev,next);
  }catch(error){container.replaceChildren(element('div','empty',error.message));}
}

const auditSourceLabels = Object.freeze({ admin: 'Административные действия', role: 'Изменения ролей', professional_status_catalog: 'Каталог профессиональных статусов' });
const displayAuditSource = (source) => auditSourceLabels[source] || source || 'Неизвестная категория';

async function loadAudit() {
  const container = $('#audit-results'); container.replaceChildren(element('div', 'empty', 'Загрузка журнала…'));
  const params = new URLSearchParams({ page: String(auditPage) });
  if ($('#audit-query').value.trim()) params.set('query', $('#audit-query').value.trim());
  if ($('#audit-action').value) params.set('action', $('#audit-action').value);
  if ($('#audit-source').value) params.set('source', $('#audit-source').value);
  const response = await apiResponse(`/account/admin/audit?${params}`), records = await response.json();
  auditRecords = records; auditPage = Number(response.headers.get('X-Current-Page') || auditPage);
  const total = Number(response.headers.get('X-Total-Count') || records.length), size = Number(response.headers.get('X-Page-Size') || 50), pages = Math.max(1, Math.ceil(total / size));
  $('#audit-pagination').textContent = `${total} событий · стр. ${auditPage} из ${pages}`;
  $('#audit-previous').disabled = auditPage <= 1; $('#audit-next').disabled = auditPage >= pages;
  container.replaceChildren();
  if (!records.length) { container.append(element('div', 'empty', 'Подходящих событий нет.')); return; }
  const table = element('table', 'data-table'), head = table.createTHead().insertRow();
  ['ДАТА', 'ИНИЦИАТОР', 'ЦЕЛЬ', 'КАТЕГОРИЯ', 'ДЕЙСТВИЕ', 'ПРИЧИНА', 'ИЗМЕНЕНИЕ', 'СВЕДЕНИЯ'].forEach((label) => head.append(element('th', '', label)));
  const body = table.createTBody();
  records.forEach((item) => {
    const row = body.insertRow(); row.insertCell().textContent = new Date(item.createdAt).toLocaleString('ru-RU');
    row.insertCell().textContent = item.actor; row.insertCell().textContent = item.target; row.insertCell().textContent = displayAuditSource(item.source);
    row.insertCell().textContent = item.action; row.insertCell().textContent = item.reason;
    row.insertCell().textContent = item.oldValue || item.newValue ? `${item.oldValue || '—'} → ${item.newValue || '—'}` : '—';
    const details = element('button', 'button secondary', 'Подробнее');
    details.setAttribute('aria-label', `Подробнее о событии: ${item.action} · ${item.target}`);
    details.addEventListener('click', () => window.astatControlDialogs.info('Сведения о событии аудита', [
      ['Результат', 'Успешно: событие записано после принятого сервером действия.'],
      ['Дата и время', new Date(item.createdAt).toLocaleString('ru-RU')], ['Категория', displayAuditSource(item.source)],
      ['Инициатор', item.actor], ['Цель', item.target], ['Действие', item.action], ['Причина', item.reason],
      ['Предыдущее значение', item.oldValue], ['Новое значение', item.newValue],
    ]));
    row.insertCell().append(details);
  });
  container.append(table);
}

$('#audit-filter').addEventListener('submit', (event) => { event.preventDefault(); auditPage = 1; loadAudit().catch((e) => notify(e.message, true)); });
$('#audit-previous').addEventListener('click', () => { auditPage = Math.max(1, auditPage - 1); loadAudit().catch((e) => notify(e.message, true)); });
$('#audit-next').addEventListener('click', () => { auditPage += 1; loadAudit().catch((e) => notify(e.message, true)); });
function downloadAudit(format) {
  if (!auditRecords.length) { notify('Нет событий для экспорта.', true); return; }
  let content, type, extension;
  if (format === 'json') { content = JSON.stringify(auditRecords, null, 2); type = 'application/json;charset=utf-8'; extension = 'json'; }
  else {
    const fields = ['id','createdAt','source','actor','target','action','reason','oldValue','newValue'];
    const escape = (value) => { const raw = String(value ?? ''), safe = /^[=+\-@\t\r]/.test(raw) ? `'${raw}` : raw; return `"${safe.replaceAll('"', '""')}"`; };
    content = [fields.map(escape).join(','), ...auditRecords.map((record) => fields.map((field) => escape(record[field])).join(','))].join('\r\n');
    type = 'text/csv;charset=utf-8'; extension = 'csv';
  }
  const url = URL.createObjectURL(new Blob([content], { type })), link = element('a');
  link.href = url; link.download = `astatradon-audit-page-${auditPage}.${extension}`; link.click(); URL.revokeObjectURL(url);
}
$('#audit-export-csv').addEventListener('click', () => downloadAudit('csv'));
$('#audit-export-json').addEventListener('click', () => downloadAudit('json'));

async function loadHealth() {
  const health = await fetch('/health', { cache: 'no-store' });
  if (!health.ok) throw new Error('Health endpoint недоступен.');
  const data = await health.json();
  $('#health-api').textContent = 'Доступен'; $('#health-api').className = 'ok';
  $('#health-db').textContent = data.status === 'ready' ? 'Доступна' : 'Недоступна'; $('#health-db').className = data.status === 'ready' ? 'ok' : '';
  $('#health-build').textContent = data.buildHash;
  const root = $('#health-components');
  root.replaceChildren();
  try {
    const response = await fetch('/status/health', { cache: 'no-store' });
    if (!response.ok) throw new Error(`HTTP ${response.status}`);
    const result = await response.json();
    if (!Array.isArray(result.components)) throw new Error('Неверный формат состояния компонентов.');
    if (!result.components.length) { root.append(element('div', 'empty', 'Backend не вернул состояния компонентов.')); return; }
    for (const item of result.components) {
      const state = ['Operational','Degraded','Maintenance','Outage','Unknown'].includes(item.status) ? item.status : 'Unknown';
      const card = element('article', 'health-component');
      const heading = element('div', 'health-component-head');
      heading.append(element('strong', '', String(item.name || 'Компонент')));
      heading.append(element('b', `health-state state-${state.toLowerCase()}`, state));
      card.append(heading, element('small', '', String(item.message || 'Описание состояния не предоставлено.')));
      root.append(card);
    }
  } catch (error) {
    root.append(element('div', 'empty', `Детальные проверки компонентов недоступны (${error.message}).`));
  }
}

$('#refresh-audit').addEventListener('click', () => loadAudit().catch((e) => notify(e.message, true)));
$('#refresh-health').addEventListener('click', () => loadHealth().then(() => notify('Проверка завершена.')).catch((e) => notify(e.message, true)));
async function loadSecurityPolicies() {
  const status = $('#security-policies-status'), root = $('#security-policies-data');
  root.replaceChildren();
  if (activeCapabilities.canManageSecurity !== true) {
    status.textContent = 'Для просмотра требуется разрешение ManageSecurity.';
    return;
  }
  status.textContent = 'Загрузка текущих политик…';
  const snapshot = await api('/account/admin/security-policies');
  const card = (title, value) => {
    const item = element('article', 'panel');
    item.append(element('h2', '', title), element('p', 'muted', value));
    return item;
  };
  const perMinute = value => Number.isSafeInteger(value) && value >= 0 ? `${value.toLocaleString('ru-RU')} запросов в минуту` : 'Сервер не предоставил значение';
  root.append(
    card('Ограничение API', perMinute(snapshot.apiRequestsPerMinute)),
    card('Аутентификация и MFA', perMinute(snapshot.authenticationRequestsPerMinute)),
    card('Шифрование секретов MFA', snapshot.totpEncryptionConfigured === true
      ? 'Настроено. Ключ шифрования не передаётся клиенту.'
      : 'Не настроено. Безопасное сохранение секретов MFA недоступно.'),
    card('Идентичность Owner', snapshot.configuredOwnerIdentityPresent === true
      ? 'Задана в серверной конфигурации.'
      : 'Не задана. Критические операции должны оставаться закрыты.')
  );
  const endpoints = Array.isArray(snapshot.authenticationRateLimitedEndpoints)
    ? snapshot.authenticationRateLimitedEndpoints.filter(value => typeof value === 'string' && value.length <= 160)
    : [];
  const routes = element('article', 'panel');
  routes.append(element('h2', '', 'Защищённые маршруты аутентификации'));
  if (endpoints.length) {
    const list = document.createElement('ul');
    for (const route of endpoints) list.append(element('li', '', route));
    routes.append(list);
  } else routes.append(element('p', 'muted', 'Список маршрутов не предоставлен.'));
  root.append(routes);
  status.textContent = 'Показаны текущие серверные значения. Изменение инфраструктурных лимитов выполняется через конфигурацию сервера.';
}

$('#refresh-security-policies').addEventListener('click',()=>loadSecurityPolicies().catch(e=>notify(e.message,true)));
async function loadSettings(){
  const settings=await api('/platform/settings');
  $('#setting-email').value=settings.supportEmail||'';$('#setting-github').value=settings.officialGitHubUrl||'';
  $('#setting-website').value=settings.officialWebsiteUrl||'';$('#setting-name').value=settings.platformName||'';
  $('#settings-updated').textContent=settings.updatedAt?`Изменено: ${new Date(settings.updatedAt).toLocaleString('ru-RU')}`:'Официальные контакты пока не указаны.';
}
$('#settings-form').addEventListener('submit',async event=>{
  event.preventDefault();$('#settings-error').textContent='';const button=$('#save-settings');button.disabled=true;
  try{
    const settings={supportEmail:$('#setting-email').value.trim(),officialGitHubUrl:$('#setting-github').value.trim(),
      officialWebsiteUrl:$('#setting-website').value.trim(),platformName:$('#setting-name').value.trim()};
    const reauthentication=await window.astatControlDialogs.reauthentication('Подтвердите изменение официальных настроек');
    if(!reauthentication)return;
    settings.reauthPassword=reauthentication.password;settings.reauthTotpCode=reauthentication.totpCode;
    await api('/account/admin/platform-settings',{method:'PUT',body:JSON.stringify(settings)});
    await loadSettings();notify('Официальные настройки сохранены и записаны в аудит.');await loadAudit();
  }catch(error){$('#settings-error').textContent=error.message;}
  finally{button.disabled=false;}
});
$('#logout').addEventListener('click', async () => {
  if (refreshToken) { try { await fetch('/auth/logout', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ token: refreshToken }) }); } catch { /* Clear local session regardless. */ } }
  clearControlSession('Вы вышли из аккаунта.');
});
