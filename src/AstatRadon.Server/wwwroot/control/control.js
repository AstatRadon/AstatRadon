let accessToken = null;
let refreshToken = null;
const $ = (selector) => document.querySelector(selector);
const login = $('#login'), app = $('#app'), toast = $('#toast');
if (location.protocol === 'file:') {
  $('#file-notice').classList.remove('hidden');
  $('#login-form button[type="submit"]').disabled = true;
}

function notify(message, error = false) {
  toast.textContent = message;
  toast.style.borderColor = error ? '#f0443888' : '#32d58366';
  toast.classList.add('show');
  window.setTimeout(() => toast.classList.remove('show'), 3200);
}

async function api(path, options = {}, retry = true) {
  const headers = new Headers(options.headers || {});
  if (accessToken) headers.set('Authorization', `Bearer ${accessToken}`);
  if (options.body) headers.set('Content-Type', 'application/json');
  const response = await fetch(path, { ...options, headers, cache: 'no-store' });
  if (response.status === 401 && retry && refreshToken) {
    const renewed = await fetch('/auth/refresh', { method: 'POST', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ token: refreshToken }), cache: 'no-store' });
    if (renewed.ok) {
      const session = await renewed.json(); accessToken = session.accessToken; refreshToken = session.refreshToken;
      return api(path, options, false);
    }
  }
  if (!response.ok) {
    const messages = { 401: 'Сессия завершена. Войдите повторно.', 403: 'Недостаточно прав.', 404: 'Запись не найдена.', 503: 'Сервис временно недоступен.' };
    throw new Error(messages[response.status] || `Ошибка запроса (${response.status})`);
  }
  return response.status === 204 ? null : response.json();
}

function showApp(data) {
  login.classList.add('hidden'); app.classList.remove('hidden');
  $('#identity').textContent = `${data.currentUser} · ${data.currentRole}`;
  document.querySelector('[data-view="audit"]').hidden = data.currentRole === 'Moderator';
  document.querySelector('[data-view="settings"]').hidden = data.currentRole !== 'Owner';
  document.querySelector('[data-view="newsroom"]').hidden = data.currentRole !== 'Owner';
  document.querySelector('[data-view="community"]').hidden = !['Owner','Admin','Moderator'].includes(data.currentRole);
  document.querySelectorAll('[data-owner-only]').forEach((button) => button.hidden = data.currentRole !== 'Owner');
  renderOverview(data);
  if (data.currentRole !== 'Moderator') loadAudit().catch((e) => notify(e.message, true));
  if (data.currentRole === 'Owner') loadSettings().catch((e) => notify(e.message, true));
  if (data.currentRole === 'Owner') loadNewsroom().catch((e) => notify(e.message, true));
}

function renderOverview(data) {
  const values = [data.totalUsers, data.confirmedUsers, data.newUsersLast7Days, data.activeSessions];
  $('#stats').querySelectorAll('strong').forEach((node, i) => node.textContent = Number(values[i]).toLocaleString('ru-RU'));
  $('#build-hash').textContent = data.buildHash;
  $('#server-time').textContent = new Date(data.serverTime).toLocaleString('ru-RU');
  $('#health-badge').textContent = 'ONLINE';
  $('#health-badge').className = 'badge';
}

$('#login-form').addEventListener('submit', async (event) => {
  event.preventDefault(); $('#login-error').textContent = '';
  const form = new FormData(event.currentTarget);
  try {
    const sessionResponse = await fetch('/auth/login', { method: 'POST', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email: form.get('email'), password: form.get('password') }), cache: 'no-store' });
    if (!sessionResponse.ok) throw new Error(sessionResponse.status === 401 ? 'Неверные данные или email ещё не подтверждён.' : 'Не удалось войти.');
    const session = await sessionResponse.json(); accessToken = session.accessToken; refreshToken = session.refreshToken;
    const overview = await api('/account/admin/overview'); showApp(overview);
  } catch (error) {
    accessToken = refreshToken = null; $('#login-error').textContent = error.message;
  }
});

document.querySelectorAll('.nav-item[data-view]').forEach((button) => button.addEventListener('click', () => {
  if (button.disabled) return;
  document.querySelectorAll('.nav-item').forEach((item) => item.classList.toggle('active', item === button));
  document.querySelectorAll('.view').forEach((view) => view.classList.toggle('hidden', view.id !== `view-${button.dataset.view}`));
  $('#page-name').textContent = `/ ${button.dataset.view.toUpperCase()}`;
  if (button.dataset.view === 'audit') loadAudit().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'health') loadHealth().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'settings') loadSettings().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'community') loadCommunity().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'newsroom') loadNewsroom().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'academy') $('#academy-admin').innerHTML='<div class="empty">Введите ASTAT ID.</div>';
  if (button.dataset.view === 'support') loadSupport().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'roadmap') loadRoadmapAdmin().catch((e) => notify(e.message, true));
  if (button.dataset.view === 'releases') loadReleasesAdmin().catch((e) => notify(e.message, true));
}));

async function loadSupport(){const rows=await api('/support/tickets'),root=$('#support-admin');root.replaceChildren();if(!rows.length){root.append(element('div','empty','Очередь обращений пуста.'));return}for(const t of rows){const row=element('article','user-row'),info=element('div'),title=element('strong','',`#${t.id} · ${t.subject}`),meta=element('small','',`${t.category} · ${t.owner} · #${String(t.ownerAstatId).padStart(15,'0')} · ${t.messages} сообщений · ${new Date(t.updatedAt).toLocaleString()}`);info.append(title,meta);const status=document.createElement('select');['Open','In Progress','Waiting for User','Resolved','Closed'].forEach(x=>{const o=element('option','',x);o.value=x;o.selected=t.status===x;status.append(o)});const priority=document.createElement('select');['Low','Normal','High','Urgent'].forEach(x=>{const o=element('option','',x);o.value=x;o.selected=t.priority===x;priority.append(o)});const save=element('button','button secondary','Сохранить');save.onclick=async()=>{try{await api(`/account/admin/support/tickets/${t.id}`,{method:'PUT',body:JSON.stringify({status:status.value,priority:priority.value})});notify(`Обращение #${t.id} обновлено`);await loadSupport()}catch(e){notify(e.message,true)}};const thread=element('button','button quiet','Показать переписку');thread.onclick=async()=>{try{const messages=await api(`/support/tickets/${t.id}/messages`);const content=messages.map(m=>`${m.sender} · #${String(m.senderAstatId).padStart(15,'0')}\n${m.body}${m.attachmentName?`\nВложение: ${m.attachmentName}`:''}`).join('\n\n');alert(content||'Переписка пуста.')}catch(e){notify(e.message,true)}};row.append(info,status,priority,save,thread);root.append(row)}}
async function loadAcademyProgress(){const astatId=String(new FormData($('#academy-search')).get('astatId')).trim();const users=await api(`/account/admin/users?query=${encodeURIComponent(astatId)}`);const user=users.find(x=>String(x.astatId)===astatId.replace(/^#/,''));if(!user)throw Error('По этому ASTAT ID аккаунт не найден.');const data=await api(`/account/admin/academy/progression/${encodeURIComponent(user.accountId)}`),root=$('#academy-admin');root.replaceChildren();root.append(element('h2','',''+data.userName+` · #${String(data.astatId).padStart(15,'0')}`),element('p','',`${data.xp} XP · уровень ${data.level} · регистрация ${new Date(data.createdAt).toLocaleDateString()}`));root.append(element('h3','','Завершённые курсы'));for(const c of data.completions)root.append(element('p','',`${c.courseId} · ${c.score}% · ${new Date(c.completedAt).toLocaleDateString()}`));if(!data.completions.length)root.append(element('p','empty','Пока нет завершённых курсов.'));root.append(element('h3','','Достижения'));for(const a of data.achievements)root.append(element('p','',`${a.code} · ${a.reason} · ${new Date(a.earnedAt).toLocaleDateString()}`));if(!data.achievements.length)root.append(element('p','empty','Достижений пока нет.'))}
$('#academy-search').addEventListener('submit',async e=>{e.preventDefault();try{await loadAcademyProgress()}catch(x){notify(x.message,true)}});
$('#achievement-form').addEventListener('submit',async e=>{e.preventDefault();const f=new FormData(e.currentTarget),astatId=String(f.get('astatId')).replace(/^#/,'').trim();try{const users=await api(`/account/admin/users?query=${encodeURIComponent(astatId)}`),user=users.find(x=>String(x.astatId)===astatId);if(!user)throw Error('По этому ASTAT ID аккаунт не найден.');await api(`/account/admin/achievements/${encodeURIComponent(user.accountId)}`,{method:'POST',body:JSON.stringify({code:f.get('code'),reason:f.get('reason')})});notify('Достижение добавлено и записано в аудит.');e.currentTarget.reset()}catch(x){notify(x.message,true)}});
async function loadRoadmapAdmin(){const rows=await api('/roadmap/items'),root=$('#roadmap-admin');root.replaceChildren();for(const item of rows){const row=element('article','user-row'),info=element('div'),title=element('strong','',`${item.title} · ${item.status}`),meta=element('small','',`${item.category} · ${item.priority} · ${new Date(item.updatedAt).toLocaleDateString()}`),edit=element('button','button secondary','Изменить'),del=element('button','button quiet','Скрыть');info.append(title,meta,element('p','',item.description));edit.onclick=()=>{const f=$('#roadmap-form');for(const k of ['id','title','description','category','status','priority'])f.elements[k].value=k==='id'?item.id:item[k];f.scrollIntoView({behavior:'smooth'})};del.onclick=async()=>{if(!confirm(`Скрыть этап «${item.title}»?`))return;try{await api(`/account/admin/roadmap/${item.id}`,{method:'DELETE'});await loadRoadmapAdmin()}catch(x){notify(x.message,true)}};row.append(info,edit,del);root.append(row)}if(!rows.length)root.append(element('div','empty','Опубликованных этапов нет.'))}
$('#roadmap-form').addEventListener('submit',async e=>{e.preventDefault();const f=e.currentTarget,d=Object.fromEntries(new FormData(f)),id=d.id;delete d.id;try{await api(id?`/account/admin/roadmap/${id}`:'/account/admin/roadmap',{method:id?'PUT':'POST',body:JSON.stringify(d)});f.reset();f.elements.id.value='';await loadRoadmapAdmin();notify('Roadmap обновлён.')}catch(x){notify(x.message,true)}});$('#roadmap-cancel').onclick=()=>{$('#roadmap-form').reset();$('#roadmap-form').elements.id.value=''};
async function loadReleasesAdmin(){const rows=await api('/releases'),root=$('#releases-admin');root.replaceChildren();for(const item of rows){const row=element('article','user-row'),info=element('div'),title=element('strong','',`${item.version} · ${item.channel} · ${item.title}`),meta=element('small','',`${item.sizeBytes} bytes · SHA-256 ${item.sha256}`),link=element('a','',item.downloadUrl),withdraw=element('button','button quiet','Снять с публикации');link.href=item.downloadUrl;link.rel='noopener';info.append(title,meta);withdraw.onclick=async()=>{if(!confirm(`Снять релиз ${item.version} с публикации?`))return;try{await api(`/account/admin/releases/${item.id}`,{method:'DELETE'});await loadReleasesAdmin();notify('Релиз снят с публикации.')}catch(x){notify(x.message,true)}};row.append(info,link,withdraw);root.append(row)}if(!rows.length)root.append(element('div','empty','Опубликованных версий нет.'))}
$('#release-form').addEventListener('submit',async e=>{e.preventDefault();const f=new FormData(e.currentTarget),request={version:f.get('version'),channel:f.get('channel'),title:f.get('title'),notes:f.get('notes'),downloadUrl:f.get('downloadUrl'),sha256:f.get('sha256'),sizeBytes:Number(f.get('sizeBytes')),minOs:f.get('minOs')};try{await api('/account/admin/releases',{method:'POST',body:JSON.stringify(request)});e.currentTarget.reset();await loadReleasesAdmin();notify('Релиз опубликован и записан в аудит.')}catch(x){notify(x.message,true)}});
$('#refresh-support').addEventListener('click',()=>loadSupport().catch(e=>notify(e.message,true)));

async function loadCommunity() {
  const channels = await api('/community/channels');
  const root = $('#channel-policies'); root.replaceChildren();
  if (dataRole() === 'Moderator') {
    const note = document.createElement('p'); note.textContent = 'Модератор может просматривать жалобы, но изменять режим публикации может только Admin или Owner.'; root.append(note);
  } else for (const channel of channels) {
    const row = document.createElement('div'); row.className = 'settings-footer';
    const name = document.createElement('b'); name.textContent = channel.title;
    const select = document.createElement('select');
    for (const [value,label] of [['Everyone','Все участники'],['Admin','Только администрация'],['Moderator','Модераторы и выше'],['Selected','Выбранные роли']]) {
      const option = document.createElement('option'); option.value = value; option.textContent = label; option.selected = channel.postMode === value; select.append(option);
    }
    const roles = document.createElement('input'); roles.placeholder = 'Роли через запятую: Analyst, Member'; roles.value = '';
    roles.hidden = channel.postMode !== 'Selected'; select.onchange = () => roles.hidden = select.value !== 'Selected';
    const save = document.createElement('button'); save.className = 'button secondary'; save.textContent = 'Сохранить';
    save.onclick = async () => { try { await api(`/account/admin/community/channels/${encodeURIComponent(channel.slug)}`, {method:'PUT', body:JSON.stringify({postMode:select.value,allowedRoles:roles.value.split(',').map(x=>x.trim()).filter(Boolean)})}); notify(`Права канала ${channel.title} обновлены`); } catch(e) { notify(e.message,true); } };
    row.append(name,select,roles,save); root.append(row);
  }
  const reports = await api('/account/admin/community/reports'); const list = $('#community-reports'); list.replaceChildren();
  if (!reports.length) { const empty=document.createElement('div'); empty.className='empty'; empty.textContent='Новых жалоб на сообщения нет.'; list.append(empty); }
  for (const report of reports) { const card=document.createElement('article'); card.className='user-row'; const info=document.createElement('div');
    const title=document.createElement('strong'); title.textContent=`#${report.messageId} · ${report.channel} · ${report.reporter} · #${String(report.reporterAstatId).padStart(15,'0')}`;
    const body=document.createElement('p'); body.textContent=report.body; const reason=document.createElement('small'); reason.textContent=`Причина: ${report.reason} · ${new Date(report.createdAt).toLocaleString()}`; info.append(title,body,reason);
    const remove=document.createElement('button'); remove.className='button secondary'; remove.textContent='Удалить сообщение'; remove.onclick=async()=>{const reasonText=prompt('Причина модераторского удаления',report.reason);if(!reasonText)return;try{await api(`/community/messages/${report.messageId}?reason=${encodeURIComponent(reasonText)}`,{method:'DELETE'});notify('Сообщение удалено и записано в аудит');await loadCommunity()}catch(e){notify(e.message,true)}}; card.append(info,remove);list.append(card); }
  const forumReports=await api('/account/admin/forum/reports');for(const report of forumReports){const card=element('article','user-row'),info=element('div'),title=element('strong','',`Форум: ${report.title} · ${report.reporter} · #${String(report.reporterAstatId).padStart(15,'0')}`),reason=element('small','',`${report.reason} · ${new Date(report.createdAt).toLocaleString()}`),resolve=element('button','button secondary','Закрыть жалобу');info.append(title,reason);resolve.onclick=async()=>{const note=prompt('Решение модератора','Проверено');if(!note)return;try{await api(`/account/admin/forum/reports/${report.id}`,{method:'PUT',body:JSON.stringify({reason:note})});await loadCommunity();await loadAudit();notify('Решение записано в Audit Logs.')}catch(e){notify(e.message,true)}};card.append(info,resolve);list.append(card)}if(!reports.length&&!forumReports.length){const empty=element('div','empty','Новых жалоб нет.');list.replaceChildren(empty)}
}
function dataRole(){return $('#identity').textContent.split(' · ').at(-1)}
async function loadNewsroom() {
  const rows=await api('/dispatch'),root=$('#news-list');root.replaceChildren();
  if(!rows.length){const e=document.createElement('div');e.className='empty';e.textContent='Публикаций пока нет.';root.append(e);return}
  for(const n of rows){const row=document.createElement('article');row.className='user-row';const details=document.createElement('div');const title=document.createElement('strong');title.textContent=`${n.pinned?'◆ ':''}${n.title}`;const meta=document.createElement('small');meta.textContent=`${n.category} · ${n.author} · ${new Date(n.createdAt).toLocaleString()} · ${n.read?'прочитано':'непрочитано'}`;const summary=document.createElement('p');summary.textContent=n.summary;details.append(title,meta,summary);
    const edit=document.createElement('button');edit.className='button secondary';edit.textContent='Изменить';edit.onclick=()=>{const f=$('#news-editor');f.reset();f.classList.remove('hidden');for(const k of ['id','title','summary','category','body','imageUrl','appVersion'])if(f.elements[k])f.elements[k].value=k==='id'?n.id:(n[k]||'');f.elements.pinned.checked=n.pinned;f.scrollIntoView({behavior:'smooth'})};
    const del=document.createElement('button');del.className='button quiet';del.textContent='Удалить';del.onclick=async()=>{if(!confirm(`Удалить новость «${n.title}»?`))return;try{await api(`/account/admin/news/${n.id}`,{method:'DELETE'});notify('Новость удалена');await loadNewsroom()}catch(e){notify(e.message,true)}};row.append(details,edit,del);root.append(row)}
}
$('#news-new').addEventListener('click',()=>{const f=$('#news-editor');f.reset();f.classList.remove('hidden');f.scrollIntoView({behavior:'smooth'})});
$('#news-cancel').addEventListener('click',()=>$('#news-editor').classList.add('hidden'));
$('#news-editor').addEventListener('submit',async e=>{e.preventDefault();const f=e.currentTarget,d=new FormData(f),id=d.get('id');const request={title:d.get('title'),summary:d.get('summary'),category:d.get('category'),body:d.get('body'),imageUrl:d.get('imageUrl')||null,appVersion:d.get('appVersion')||null,pinned:d.has('pinned')};try{await api(id?`/account/admin/news/${id}`:'/account/admin/news',{method:id?'PUT':'POST',body:JSON.stringify(request)});f.classList.add('hidden');notify('Публикация сохранена');await loadNewsroom()}catch(error){$('#news-message').textContent=error.message}});

$('#refresh-overview').addEventListener('click', async () => {
  try { renderOverview(await api('/account/admin/overview')); notify('Сводка обновлена.'); }
  catch (e) { notify(e.message, true); }
});

$('#search-form').addEventListener('submit', async (event) => {
  event.preventDefault(); const query = $('#search-query').value.trim();
  const container = $('#user-results'); container.innerHTML = '<div class="empty">Идёт поиск…</div>';
  try { renderUsers(await api(`/account/admin/users?query=${encodeURIComponent(query)}`)); }
  catch (error) { container.innerHTML = ''; container.append(element('div', 'empty', error.message)); }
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
    if (user.userName === $('#identity').textContent.split(' · ')[0]) continue;
    const ranks = { Owner: 6, Admin: 5, Moderator: 4, Analyst: 3, Member: 2, Guest: 1 };
    const actorRank = ranks[$('#identity').textContent.split(' · ').at(-1)] || 0;
    const stateCell = row.insertCell(); stateCell.className = 'state-cell';
    const state = user.isBlocked ? 'Блокировка' : user.suspendedUntil && new Date(user.suspendedUntil) > new Date() ? 'Временный бан' : user.mutedUntil && new Date(user.mutedUntil) > new Date() ? 'Мут' : 'Активен';
    stateCell.textContent = `${state}${user.warningCount ? ` · ${user.warningCount} предупрежд.` : ''}`;
    const details = element('details', 'user-actions'); const summary = element('summary', '', 'Действия'); details.append(summary);
    if (actorRank >= 5 && role !== 'Owner' && ranks[role] < actorRank) {
      const assignable = Object.entries(ranks).filter(([candidate, rank]) => candidate !== 'Owner' && rank < actorRank && rank !== (ranks[role] || 0));
      const wrap = element('div', 'role-cell'); const select = element('select', 'role-select');
      const placeholder = element('option', '', 'Назначить роль…'); placeholder.value = ''; select.add(placeholder);
      assignable.forEach(([candidate]) => { const option = element('option', '', candidate); option.value = candidate; select.add(option); });
      const reason = element('input', 'reason-input'); reason.placeholder = 'Причина'; reason.maxLength = 500;
      const save = element('button', 'button', 'Сохранить роль');
      save.addEventListener('click', async () => {
        if (!select.value || !reason.value.trim()) { notify('Укажите новую роль и причину.', true); return; }
        if (!window.confirm(`Изменить роль ${user.userName} на ${select.value}?`)) return;
        try { await api('/account/admin/roles', { method:'POST', body:JSON.stringify({userName:user.userName,role:select.value,reason:reason.value.trim()}) }); notify('Роль изменена.'); await refreshUsers(); }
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
      if(!window.confirm(`Применить действие к ${user.userName}?`))return;
      const body={userName:user.userName,action,reason:reason.value.trim()};
      if(action==='mute'||action==='suspend')body.durationMinutes=Number(duration.value);
      try{await api('/account/admin/moderation',{method:'POST',body:JSON.stringify(body)});notify('Действие применено и записано в аудит.');await refreshUsers();await loadAudit();}
      catch(error){notify(error.message,true);}
    });
    actions.append(actionSelect,duration,reason,apply); details.append(actions);
    const canModerate=(actorRank>=5 && ranks[role]<actorRank && role!=='Owner') || (actorRank===4 && ranks[role]<=2);
    actions.hidden=!canModerate;
    const profileReason=element('input','reason-input');profileReason.placeholder='Причина для сброса/удаления';profileReason.maxLength=500;
    if(actorRank>=5 && role!=='Owner' && ranks[role]<actorRank){
      const reset=element('button','button','Отправить сброс пароля');
      reset.addEventListener('click',async()=>{if(!profileReason.value.trim()){notify('Укажите причину.',true);return;}if(!confirm(`Отправить ссылку сброса на ${user.email}?`))return;const password=prompt('Повторно введите пароль администратора');if(password===null||!password)return;try{await api('/account/admin/reset',{method:'POST',body:JSON.stringify({userName:user.userName,reason:profileReason.value.trim(),password})});notify('Ссылка и код сброса отправлены на email.');await loadAudit();}catch(e){notify(e.message,true);}});
      const remove=element('button','button danger','Удалить аккаунт');
      remove.addEventListener('click',async()=>{const confirmName=prompt(`Для удаления введите username ${user.userName}`);if(confirmName!==user.userName)return;if(!profileReason.value.trim()){notify('Укажите причину.',true);return;}if(!confirm('Удаление необратимо для пользователя. Продолжить?'))return;const password=prompt('Повторно введите пароль администратора');if(password===null||!password)return;try{await api('/account/admin/delete',{method:'POST',body:JSON.stringify({userName:user.userName,confirmation:confirmName,reason:profileReason.value.trim(),password})});notify('Аккаунт удалён с анонимизацией данных.');await refreshUsers();await loadAudit();}catch(e){notify(e.message,true);}});
      details.append(profileReason,element('div','role-cell')); details.lastChild.append(reset,remove);
    }
    const history=element('button','button','История нарушений');
    history.addEventListener('click',async()=>{try{const events=await api(`/account/admin/history?userName=${encodeURIComponent(user.userName)}`);notify(events.length?events.map(x=>`${x.action}: ${x.reason}`).join(' · '):'Нарушений нет.');}catch(e){notify(e.message,true);}});
    details.append(history); cell.append(details);
  }
  container.append(table);
}

async function refreshUsers(){const query=$('#search-query').value.trim();renderUsers(await api(`/account/admin/users?query=${encodeURIComponent(query)}`));}

async function loadAudit() {
  const container = $('#audit-results'); container.replaceChildren(element('div', 'empty', 'Загрузка журнала…'));
  const records = await api('/account/admin/audit'); container.replaceChildren();
  if (!records.length) { container.append(element('div', 'empty', 'Записей пока нет.')); return; }
  const table = element('table', 'data-table'), head = table.createTHead().insertRow();
  ['ДАТА', 'ИНИЦИАТОР', 'ЦЕЛЬ', 'ДЕЙСТВИЕ', 'ПРИЧИНА'].forEach((label) => head.append(element('th', '', label)));
  const body = table.createTBody();
  records.forEach((item) => {
    const row = body.insertRow(); row.insertCell().textContent = new Date(item.createdAt).toLocaleString('ru-RU');
    row.insertCell().textContent = item.actor; row.insertCell().textContent = item.target;
    row.insertCell().textContent = item.action; row.insertCell().textContent = item.reason;
  });
  container.append(table);
}

async function loadHealth() {
  const health = await fetch('/health', { cache: 'no-store' });
  if (!health.ok) throw new Error('Health endpoint недоступен.');
  const data = await health.json();
  $('#health-api').textContent = 'Доступен'; $('#health-api').className = 'ok';
  $('#health-db').textContent = data.status === 'ready' ? 'Доступна' : 'Недоступна'; $('#health-db').className = data.status === 'ready' ? 'ok' : '';
  $('#health-build').textContent = data.buildHash;
  const incidents=await api('/status/incidents'),root=$('#incident-admin');root.replaceChildren();if(!incidents.length)root.append(element('div','empty','Записей об инцидентах пока нет.'));
  for(const item of incidents){const row=element('article','user-row'),info=element('div'),title=element('strong','',`${item.status} · ${item.title}`),meta=element('small','',`${item.component} · начало ${new Date(item.startsAt).toLocaleString()}${item.endsAt?' · окончание '+new Date(item.endsAt).toLocaleString():''}${item.resolvedAt?' · закрыт '+new Date(item.resolvedAt).toLocaleString():''}`),message=element('p','',item.message);info.append(title,meta,message);row.append(info);if(!item.resolvedAt&&dataRole()==='Owner'){const resolve=element('button','button secondary','Закрыть запись');resolve.onclick=async()=>{const reason=prompt('Причина / итог');if(!reason)return;try{await api(`/account/admin/status/incidents/${item.id}/resolve`,{method:'PUT',body:JSON.stringify({reason})});await loadHealth();await loadAudit();notify('Запись закрыта и добавлена в аудит.')}catch(e){notify(e.message,true)}};row.append(resolve)}root.append(row)}
}
$('#incident-form').addEventListener('submit',async event=>{event.preventDefault();const f=event.currentTarget,d=new FormData(f),date=value=>value?new Date(value).toISOString():null;try{await api('/account/admin/status/incidents',{method:'POST',body:JSON.stringify({component:d.get('component'),status:d.get('status'),title:d.get('title'),message:d.get('message'),startsAt:date(d.get('startsAt')),endsAt:date(d.get('endsAt'))})});f.reset();await loadHealth();await loadAudit();notify('Публичная запись добавлена в журнал.')}catch(e){notify(e.message,true)}});

$('#refresh-audit').addEventListener('click', () => loadAudit().catch((e) => notify(e.message, true)));
$('#refresh-health').addEventListener('click', () => loadHealth().then(() => notify('Проверка завершена.')).catch((e) => notify(e.message, true)));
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
    await api('/account/admin/platform-settings',{method:'PUT',body:JSON.stringify(settings)});
    await loadSettings();notify('Официальные настройки сохранены и записаны в аудит.');await loadAudit();
  }catch(error){$('#settings-error').textContent=error.message;}
  finally{button.disabled=false;}
});
$('#logout').addEventListener('click', async () => {
  if (refreshToken) { try { await fetch('/auth/logout', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ token: refreshToken }) }); } catch { /* Clear local session regardless. */ } }
  accessToken = refreshToken = null; app.classList.add('hidden'); login.classList.remove('hidden'); $('#login-form').reset();
});
