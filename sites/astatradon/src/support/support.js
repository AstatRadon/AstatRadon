const $=s=>document.querySelector(s), authSection=$('#auth'), workspace=$('#workspace'), notice=$('#notice');
let access=sessionStorage.getItem('astat-access')||'',refresh=sessionStorage.getItem('astat-refresh')||'',currentUser=null,refreshInFlight=null;
function message(text,error=false){notice.textContent=text;notice.className=error?'error':'muted'}
async function renewSession(){
  if(refreshInFlight)return refreshInFlight;
  const token=refresh;if(!token)return false;
  refreshInFlight=(async()=>{try{
    const renewed=await fetch('/auth/refresh',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({token}),cache:'no-store'});
    if(!renewed.ok)return false;
    const data=await renewed.json();
    if(refresh!==token||typeof data.accessToken!=='string'||!data.accessToken||typeof data.refreshToken!=='string'||!data.refreshToken)return false;
    access=data.accessToken;refresh=data.refreshToken;sessionStorage.setItem('astat-access',access);sessionStorage.setItem('astat-refresh',refresh);return true;
  }catch{return false}finally{refreshInFlight=null}})();
  return refreshInFlight;
}
async function authorizedFetch(path,options={}){
  const send=token=>fetch(path,{...options,headers:{...(options.headers||{}),...(token?{Authorization:'Bearer '+token}:{}),...(options.body?{'Content-Type':'application/json'}:{})}});
  const used=access;let response=await send(used);
  if(response.status===401&&refresh){const renewed=access===used?await renewSession():true;if(renewed&&access)response=await send(access);if(response.status===401)clearSession()}
  return response;
}
async function api(path,options={}){
  const response=await authorizedFetch(path,options);
  if(!response.ok){const messages={400:'Проверьте введённые данные.',408:'Сервер не получил ответ вовремя (HTTP 408). Повторите позже.',500:'На сервере произошла ошибка (HTTP 500). Попробуйте позже.',502:'Шлюз API временно недоступен (HTTP 502). Попробуйте позже.',503:'API временно недоступен (HTTP 503). Попробуйте позже.',504:'API не ответил вовремя (HTTP 504). Попробуйте позже.'};let detail=messages[response.status]||'Запрос не выполнен ('+response.status+').';if(!messages[response.status])try{const data=await response.json();if(data.message)detail=data.message}catch{}throw Error(detail)}
  return response.status===204?null:response.json();
}
async function signedIn(){if(!access)return false;try{currentUser=await api('/account/profile');authSection.hidden=true;workspace.hidden=false;await loadTickets();return true}catch{clearSession();return false}}
function clearSession(){access='';refresh='';currentUser=null;sessionStorage.removeItem('astat-access');sessionStorage.removeItem('astat-refresh');authSection.hidden=false;workspace.hidden=true}
$('#login').addEventListener('submit',async e=>{e.preventDefault();const button=e.submitter;button.disabled=true;try{const data=await api('/auth/login',{method:'POST',body:JSON.stringify({email:$('#email').value,password:$('#password').value})});access=data.accessToken;refresh=data.refreshToken;sessionStorage.setItem('astat-access',access);sessionStorage.setItem('astat-refresh',refresh);if(!await signedIn())throw Error('Не удалось загрузить профиль. Попробуйте войти снова.');message('Вход выполнен для '+currentUser.userName)}catch(error){message(error.message,true)}finally{button.disabled=false}});
$('#logout').onclick=async()=>{const token=refresh;let revoked=false;try{if(token){const response=await fetch('/auth/logout',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({token}),cache:'no-store'});revoked=response.ok}}catch{revoked=false}clearSession();$('#thread').hidden=true;message(revoked?'Вы вышли из аккаунта; серверная сессия отозвана.':'Локальный выход выполнен, но серверный отзыв сессии не подтверждён.',!revoked)};
$('#create').addEventListener('submit',async e=>{e.preventDefault();const button=e.submitter;button.disabled=true;try{await api('/support/tickets',{method:'POST',body:JSON.stringify({category:$('#category').value,subject:$('#subject').value,body:$('#body').value,priority:$('#priority').value})});$('#subject').value='';$('#body').value='';message('Обращение создано.');await loadTickets()}catch(error){message(error.message,true)}finally{button.disabled=false}});
async function loadTickets(){const list=$('#tickets');list.replaceChildren();let notices=$('#notifications');if(!notices){notices=document.createElement('section');notices.id='notifications';notices.className='ticketList';list.before(notices)}notices.replaceChildren();try{const tickets=await api('/support/tickets');let notifications=[];try{notifications=await api('/account/notifications')}catch{}for(const item of notifications){const card=document.createElement('article'),summary=document.createElement('p'),time=document.createElement('small'),open=document.createElement('button'),accountNotice=item.type==='account'||item.type==='black_ops',ticketId=accountNotice?null:(Number.isSafeInteger(item.ticketId)&&item.ticketId>0?item.ticketId:null);card.className='ticket';summary.textContent=item.type==='black_ops'?'BLACK OPS · '+(item.subject||'Операция')+' — '+item.summary:ticketId!==null?'#'+ticketId+' · '+(item.subject||'Обращение')+' — '+item.summary:'Уведомление аккаунта — '+item.summary;time.textContent=new Date(item.createdAt).toLocaleString();open.className='secondary';open.textContent=ticketId!==null?'Открыть обращение':'Отметить прочитанным';open.onclick=async()=>{try{await api('/account/notifications/'+item.id+'/read',{method:'PUT'});if(ticketId!==null){const ticket=tickets.find(x=>x.id===ticketId);if(ticket)await openTicket(ticket)}await loadTickets()}catch(error){message(error.message,true)}};card.append(summary,time,open);notices.append(card)}if(!notifications.length)notices.hidden=true;else notices.hidden=false;for(const ticket of tickets){const card=document.createElement('button');card.className='ticket';const title=document.createElement('strong'),meta=document.createElement('span');title.textContent='#'+ticket.id+' · '+ticket.subject;meta.textContent=ticket.status+' · '+ticket.priority+' · '+ticket.messages+' сообщений · '+new Date(ticket.updatedAt).toLocaleString();card.append(title,meta);card.onclick=()=>openTicket(ticket);list.append(card)}if(!tickets.length)list.textContent='Обращений пока нет.'}catch(error){message(error.message,true)}}
async function downloadAttachment(ticketId,item){try{const response=await authorizedFetch('/support/tickets/'+ticketId+'/attachments/'+item.attachmentId);if(!response.ok)throw Error('Не удалось скачать вложение ('+response.status+').');const url=URL.createObjectURL(await response.blob()),anchor=document.createElement('a');anchor.href=url;anchor.download=item.attachmentName||'attachment.txt';anchor.click();setTimeout(()=>URL.revokeObjectURL(url),1000)}catch(error){message(error.message,true)}}
async function openTicket(ticket){
  const section=$('#thread');section.replaceChildren();section.hidden=false;
  const title=document.createElement('h2');title.textContent='#'+ticket.id+' · '+ticket.subject+' · '+ticket.status;section.append(title);
  try{
    const messages=await api('/support/tickets/'+ticket.id+'/messages');
    for(const item of messages){
      const card=document.createElement('article'),head=document.createElement('small'),body=document.createElement('p');
      head.textContent=item.sender+' · #'+String(item.senderAstatId).padStart(15,'0')+' · '+new Date(item.createdAt).toLocaleString();
      body.textContent=item.body;card.className='ticketMessage';card.append(head,body);
      if(item.attachmentId){const download=document.createElement('button');download.type='button';download.className='secondary';download.textContent='Скачать: '+item.attachmentName;download.onclick=()=>downloadAttachment(ticket.id,item);card.append(download)}
      section.append(card)
    }
    if(!['Resolved','Closed'].includes(ticket.status)){
      const form=document.createElement('form'),textarea=document.createElement('textarea'),file=document.createElement('input'),submit=document.createElement('button');
      textarea.required=false;textarea.maxLength=8000;textarea.placeholder='Ответ…';file.type='file';file.accept='.txt,.log,.csv,.json,text/plain,application/json';submit.className='primary';submit.textContent='Отправить ответ';form.className='supportForm';form.append(textarea,file,submit);
      form.onsubmit=async e=>{
        e.preventDefault();submit.disabled=true;
        try{
          const selected=file.files[0];
          if(selected){
            const extension=selected.name.toLowerCase().split('.').pop();
            if(!['txt','log','csv','json'].includes(extension)||selected.size>131072)throw Error('Разрешены текстовые файлы .txt, .log, .csv, .json размером до 128 КиБ.');
          }
          if(textarea.value.trim())await api('/support/tickets/'+ticket.id+'/messages',{method:'POST',body:JSON.stringify({body:textarea.value})});
          if(selected){
            const bytes=new Uint8Array(await selected.arrayBuffer());let binary='';
            for(let i=0;i<bytes.length;i+=8192)binary+=String.fromCharCode(...bytes.subarray(i,Math.min(i+8192,bytes.length)));
            await api('/support/tickets/'+ticket.id+'/attachments',{method:'POST',body:JSON.stringify({fileName:selected.name,contentBase64:btoa(binary)})})
          }
          if(!textarea.value.trim()&&!file.files[0])throw Error('Введите ответ или выберите файл.');
          await openTicket(ticket);await loadTickets()
        }catch(error){message(error.message,true)}finally{submit.disabled=false}
      };
      section.append(form)
    }else if(ticket.owner===currentUser?.userName){
      const reopen=document.createElement('button');reopen.className='primary';reopen.textContent='Переоткрыть обращение';
      reopen.onclick=async()=>{reopen.disabled=true;try{await api('/support/tickets/'+ticket.id+'/reopen',{method:'POST',body:JSON.stringify({})});message('Обращение переоткрыто.');await loadTickets();const refreshed=(await api('/support/tickets')).find(x=>x.id===ticket.id);if(refreshed)await openTicket(refreshed)}catch(error){message(error.message,true)}finally{reopen.disabled=false}};
      section.append(reopen)
      const ratingForm=document.createElement('form'),ratingLabel=document.createElement('label'),rating=document.createElement('select'),save=document.createElement('button');
      ratingForm.className='supportForm';ratingLabel.textContent='Оценка поддержки';
      for(let value=1;value<=5;value++){const option=document.createElement('option');option.value=String(value);option.textContent=value+' / 5';rating.append(option)}
      if(ticket.rating!=null)rating.value=String(ticket.rating);
      ratingLabel.append(rating);save.type='submit';save.className='primary';save.textContent='Сохранить оценку';ratingForm.append(ratingLabel,save);
      ratingForm.onsubmit=async e=>{e.preventDefault();save.disabled=true;try{await api('/support/tickets/'+ticket.id+'/rating',{method:'PUT',body:JSON.stringify({rating:Number(rating.value)})});ticket.rating=Number(rating.value);message('Спасибо за оценку поддержки.');}catch(error){message(error.message,true)}finally{save.disabled=false}};
      section.append(ratingForm)
    }
  }catch(error){message(error.message,true)}
}
fetch('/platform/settings',{cache:'no-store'}).then(r=>r.ok?r.json():Promise.reject()).then(data=>{const link=$('#contact'),email=data.supportEmail;if(email){link.href='mailto:'+email;link.textContent='Официальная почта поддержки: '+email;link.hidden=false}}).catch(()=>{});
signedIn();
