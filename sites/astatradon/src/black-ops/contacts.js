function officialContactUrl(value,kind){if(typeof value!=='string'||value.length>300||/[\u0000-\u0020\u007f]/.test(value))return null;try{const url=new URL(value);if(url.protocol!=='https:'||url.username||url.password||url.port)return null;if(kind==='github'&&(url.hostname!=='github.com'||url.search||url.hash||url.pathname.split('/').filter(Boolean).length<2))return null;return url}catch{return null}}
async function loadBlackOpsContacts(){
  const root=document.getElementById('black-ops-contacts');
  if(!root)return;
  const en=document.documentElement.lang==='en';
  try{
    const response=await fetch('/platform/settings',{cache:'no-store',signal:AbortSignal.timeout(8000)});
    if(!response.ok)throw Error();
    const settings=await response.json(), entries=[];
    if(typeof settings.supportEmail==='string' && settings.supportEmail.length<=254 && /^[A-Za-z0-9.!#$%&'*+/=?^_`{|}~-]+@[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?(?:\.[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?)+$/.test(settings.supportEmail))
      entries.push([en?'Support email':'Почта поддержки','mailto:'+encodeURIComponent(settings.supportEmail).replace('%40','@')]);
    for(const [label,value,kind] of [[en?'Official website':'Официальный сайт',settings.officialWebsiteUrl,'website'],['GitHub',settings.officialGitHubUrl,'github']]){
      const url=officialContactUrl(value,kind);
      if(url)entries.push([label+' · '+url.hostname,url.href]);
    }
    root.replaceChildren();
    if(!entries.length){root.textContent=en?'Official contacts have not been published.':'Официальные контакты пока не опубликованы.';return;}
    for(const [label,href] of entries){
      const link=document.createElement('a');link.textContent=label;link.href=href;
      if(href.startsWith('https:')){link.target='_blank';link.rel='noopener noreferrer';}
      const item=document.createElement('li');item.append(link);root.append(item);
    }
  }catch{root.textContent=en?'Official contacts are temporarily unavailable.':'Официальные контакты временно недоступны.';}
}
if(typeof document!=='undefined')loadBlackOpsContacts();
