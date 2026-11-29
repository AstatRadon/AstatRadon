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
}));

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
  if (!reports.length) { const empty=document.createElement('div'); empty.className='empty'; empty.textContent='Новых жалоб нет.'; list.append(empty); return; }
  for (const report of reports) { const card=document.createElement('article'); card.className='user-row'; const info=document.createElement('div');
    const title=document.createElement('strong'); title.textContent=`#${report.messageId} · ${report.channel} · ${report.reporter} · #${String(report.reporterAstatId).padStart(15,'0')}`;
    const body=document.createElement('p'); body.textContent=report.body; const reason=document.createElement('small'); reason.textContent=`Причина: ${report.reason} · ${new Date(report.createdAt).toLocaleString()}`; info.append(title,body,reason);
    const remove=document.createElement('button'); remove.className='button secondary'; remove.textContent='Удалить сообщение'; remove.onclick=async()=>{const reasonText=prompt('Причина модераторского удаления',report.reason);if(!reasonText)return;try{await api(`/community/messages/${report.messageId}?reason=${encodeURIComponent(reasonText)}`,{method:'DELETE'});notify('Сообщение удалено и записано в аудит');await loadCommunity()}catch(e){notify(e.message,true)}}; card.append(info,remove);list.append(card); }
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
      reset.addEventListener('click',async()=>{if(!profileReason.value.trim()){notify('Укажите причину.',true);return;}if(!confirm(`Отправить ссылку сброса на ${user.email}?`))return;try{await api('/account/admin/reset',{method:'POST',body:JSON.stringify({userName:user.userName,reason:profileReason.value.trim()})});notify('Ссылка и код сброса отправлены на email.');await loadAudit();}catch(e){notify(e.message,true);}});
      const remove=element('button','button danger','Удалить аккаунт');
      remove.addEventListener('click',async()=>{const confirmName=prompt(`Для удаления введите username ${user.userName}`);if(confirmName!==user.userName)return;if(!profileReason.value.trim()){notify('Укажите причину.',true);return;}if(!confirm('Удаление необратимо для пользователя. Продолжить?'))return;try{await api('/account/admin/delete',{method:'POST',body:JSON.stringify({userName:user.userName,confirmation:confirmName,reason:profileReason.value.trim()})});notify('Аккаунт удалён с анонимизацией данных.');await refreshUsers();await loadAudit();}catch(e){notify(e.message,true);}});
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
}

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
