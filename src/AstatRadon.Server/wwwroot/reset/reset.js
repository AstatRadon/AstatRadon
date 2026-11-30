const form=document.querySelector('#reset-form'),result=document.querySelector('#result');
const token=location.hash.slice(1);history.replaceState(null,'',location.pathname);
form.addEventListener('submit',async event=>{
  event.preventDefault();const data=new FormData(form);
  try{
    const response=await fetch('/auth/reset',{method:'POST',headers:{'Content-Type':'application/json'},cache:'no-store',
      body:JSON.stringify({token,code:data.get('code'),password:data.get('password')})});
    if(!response.ok)throw new Error('Ссылка или код недействительны либо истекли.');
    form.reset();result.textContent='Пароль обновлён. Все активные сессии завершены.';
  }catch(error){result.style.color='#f04438';result.textContent=error.message;}
});
