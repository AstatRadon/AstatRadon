const form=document.querySelector('#reset-form'),result=document.querySelector('#result');
const password=form.elements.password,toggle=document.querySelector('#toggle-password'),hint=document.querySelector('#password-hint');
const token=location.hash.slice(1);history.replaceState(null,'',location.pathname);
toggle.addEventListener('click',()=>{
  const reveal=password.type==='password';
  password.type=reveal?'text':'password';
  toggle.textContent=reveal?'Скрыть':'Показать';
  toggle.setAttribute('aria-pressed',String(reveal));
});
password.addEventListener('input',()=>{
  const length=[...password.value].length;
  const valid=length>=8&&length<=256;
  hint.textContent=length===0?'От 8 до 256 символов.':valid?'Длина подходит.':'Нужно от 8 до 256 символов.';
  hint.dataset.valid=String(valid);
});
form.addEventListener('submit',async event=>{
  event.preventDefault();const data=new FormData(form);
  try{
    const response=await fetch('/auth/reset',{method:'POST',headers:{'Content-Type':'application/json'},cache:'no-store',
      body:JSON.stringify({token,code:data.get('code'),password:data.get('password')})});
    if(!response.ok)throw new Error('Ссылка или код недействительны либо истекли.');
    form.reset();result.textContent='Пароль обновлён. Все активные сессии завершены.';
  }catch(error){result.style.color='#f04438';result.textContent=error.message;}
});

