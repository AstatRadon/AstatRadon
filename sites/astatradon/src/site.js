const canvas = document.querySelector('#atom');
const reducedMotion=matchMedia('(prefers-reduced-motion: reduce)');
const roadmapCategory=value=>['Platform','Desktop','Website','API','Security','Community','Academy','Infrastructure','Other'].includes(value)?tr(value):'Неизвестная категория';
const ctx=canvas.getContext('2d');let nodes=[],frame=0,raf=0,last=0;
function resize(){const r=canvas.getBoundingClientRect(),dpr=Math.min(devicePixelRatio||1,2);canvas.width=Math.max(1,Math.round(r.width*dpr));canvas.height=Math.max(1,Math.round(r.height*dpr));ctx.setTransform(dpr,0,0,dpr,0,0);nodes=Array.from({length:78},(_,i)=>({x:Math.random()*r.width,y:Math.random()*r.height,vx:(Math.random()-.5)*.16,vy:(Math.random()-.5)*.16,p:i/78*100}));draw(0)}
function draw(now){const w=canvas.clientWidth,h=canvas.clientHeight;if(!w||!h)return;ctx.clearRect(0,0,w,h);ctx.strokeStyle='#2d211e';ctx.lineWidth=.65;for(let x=12;x<w;x+=40)for(let y=12;y<h;y+=40){ctx.fillStyle='#31231f';ctx.fillRect(x,y,1,1)}
  if(!reducedMotion.matches&&now-last>1000/30){last=now;for(const n of nodes){n.x+=n.vx;n.y+=n.vy;if(n.x<0||n.x>w)n.vx*=-1;if(n.y<0||n.y>h)n.vy*=-1;n.p=(n.p+.0025)%1}}
  for(let i=0;i<nodes.length;i++){const a=nodes[i];for(let j=i+1;j<nodes.length;j++){const b=nodes[j],dx=a.x-b.x,dy=a.y-b.y,d=Math.hypot(dx,dy);if(d<Math.min(w,h)*.19){ctx.strokeStyle=`rgba(255,91,39,${(1-d/(Math.min(w,h)*.19))*.17})`;ctx.beginPath();ctx.moveTo(a.x,a.y);ctx.lineTo(b.x,b.y);ctx.stroke();const pulse=(a.p%1);if(pulse*d<2){ctx.fillStyle='#ff794b';ctx.beginPath();ctx.arc(a.x+dx*pulse,a.y+dy*pulse,1.4,0,Math.PI*2);ctx.fill()}}}ctx.fillStyle='rgba(255,119,72,.62)';ctx.beginPath();ctx.arc(a.x,a.y,1.2,0,Math.PI*2);ctx.fill()}
  if(!reducedMotion.matches)raf=requestAnimationFrame(draw);
}
new ResizeObserver(resize).observe(canvas);reducedMotion.addEventListener('change',()=>{cancelAnimationFrame(raf);draw(0)});
const button=document.querySelector('#get'),state=document.querySelector('#state');
const tr=value=>window.astatText?.(value)??value;
let verifiedReleaseVersion=null;
async function checkPlatformAvailability(){const banner=document.querySelector('#platformOutage');if(!banner)return;try{const response=await fetch('/health',{cache:'no-store',signal:AbortSignal.timeout(6000)});if(!response.ok)throw Error();const health=await response.json();if(health.status!=='ready')throw Error();banner.hidden=true}catch{banner.hidden=false}}
checkPlatformAvailability();window.setInterval(checkPlatformAvailability,30000);
async function release(){const [manifestResponse,catalogResponse]=await Promise.all([fetch('/download/release.json',{cache:'no-store'}),fetch('/releases',{cache:'no-store'})]);if(!manifestResponse.ok||!catalogResponse.ok)throw Error('Не удалось проверить официальный каталог выпусков.');const [manifest,catalog]=await Promise.all([manifestResponse.json(),catalogResponse.json()]);if(!Array.isArray(catalog))throw Error('Официальный API-каталог имеет неверный формат.');const published=catalog.find(item=>item.version===manifest.version);if(!published||published.channel!==manifest.channel||!Number.isSafeInteger(published.sizeBytes)||published.sizeBytes!==manifest.size||typeof published.sha256!=='string'||typeof manifest.sha256!=='string'||published.sha256.toLowerCase()!==manifest.sha256.toLowerCase())throw Error('Официальный API-каталог и пакет расходятся; загрузка отключена.');return manifest;}
button.disabled=true;state.textContent='Проверяю официальный каталог и пакет…';
release().then(r=>{verifiedReleaseVersion=r.version;document.querySelector('#size').textContent='· '+(r.size/1048576).toFixed(1)+' МБ';button.disabled=false;state.textContent='Каталог API и пакет согласованы.'}).catch(error=>{state.textContent=error.message||'Не удалось проверить релиз; загрузка отключена.'});
button.onclick=async()=>{
  button.disabled=true;
  verifiedReleaseVersion=null;
  try {
    const info=await release(),chunks=[];let bytes=0;
    verifiedReleaseVersion=info.version;
    for (const part of info.parts) {
      state.textContent='Загрузка архива · '+Math.floor(bytes/info.size*100)+'%';
      const response=await fetch('download/'+part);if(!response.ok)throw Error();
      const chunk=await response.arrayBuffer();chunks.push(chunk);bytes+=chunk.byteLength;
    }
    const blob=new Blob(chunks,{type:'application/zip'});
    if(bytes!==info.size)throw Error();
    state.textContent='Проверка контрольной суммы…';
    const hash=Array.from(new Uint8Array(await crypto.subtle.digest('SHA-256',await blob.arrayBuffer())),b=>b.toString(16).padStart(2,'0')).join('');
    if(hash!==info.sha256)throw Error();
    const url=URL.createObjectURL(blob),a=document.createElement('a');a.href=url;a.download=info.name;document.body.append(a);a.click();a.remove();
    setTimeout(()=>URL.revokeObjectURL(url),60000);state.textContent='Архив готов к сохранению.';
  } catch {state.textContent='Не удалось загрузить или проверить архив. Попробуйте ещё раз.';}
  finally {button.disabled=verifiedReleaseVersion===null;}
};

async function loadHomepageFeeds(){const news=document.querySelector("#latestNews");try{const r=await fetch("/dispatch/public",{cache:"no-store",signal:AbortSignal.timeout(8000)});if(!r.ok)throw Error();const rows=await r.json();news.replaceChildren();if(!rows.length){news.textContent="Официальных новостей пока нет."}for(const item of rows.slice(0,3)){const card=document.createElement("article"),symbol=document.createElement("div"),title=document.createElement("h3"),summary=document.createElement("p"),meta=document.createElement("small");symbol.className="symbol";symbol.textContent=item.pinned?"◆":"▤";title.textContent=item.title;summary.textContent=item.summary;meta.textContent=`${tr(item.category)} · ${new Date(item.createdAt).toLocaleDateString("ru-RU")} · ${item.author}`;card.append(symbol,title,summary,meta);news.append(card)}}catch{news.textContent="Новости временно недоступны."}const roadmap=document.querySelector("#roadmapPreview"),roadmapStatus=document.querySelector("#roadmapPreviewStatus");try{const r=await fetch("/roadmap/items",{cache:"no-store",signal:AbortSignal.timeout(8000)});if(!r.ok)throw Error();const rows=await r.json();roadmap.replaceChildren();if(!rows.length){roadmapStatus.textContent="Опубликованных задач пока нет."}else for(const item of rows.slice(0,3)){const card=document.createElement("article"),title=document.createElement("h3"),summary=document.createElement("p"),meta=document.createElement("small");title.textContent=item.title;summary.textContent=item.description;meta.textContent=`${tr(item.status)} · ${roadmapCategory(item.category)} · ${tr(item.priority)}`;card.append(title,summary,meta);roadmap.append(card)}}catch{roadmapStatus.textContent="Опубликованный roadmap сейчас недоступен."}try{const r=await fetch("/intel/providers",{cache:"no-store",signal:AbortSignal.timeout(8000)});if(r.ok){const data=await r.json(),map=document.querySelector("#mapSourceStatus"),stateLabels={ready:"Готов",api_required:"Требуется API"};map.textContent="CVE · NVD + CISA KEV · "+(data.providers||[]).map(x=>`${x.id}: ${stateLabels[x.state]??x.state}`).join(" · ")}}catch{}}
loadHomepageFeeds();

function officialContactUrl(value,kind){if(typeof value!=='string'||value.length>300||/[\u0000-\u0020\u007f]/.test(value))return null;try{const url=new URL(value);if(url.protocol!=='https:'||url.username||url.password||url.port)return null;if(kind==='github'&&(url.hostname!=='github.com'||url.search||url.hash||url.pathname.split('/').filter(Boolean).length<2))return null;return url}catch{return null}}
async function loadOfficialContacts(){const root=document.querySelector('#officialContacts');if(!root)return;try{const response=await fetch('/platform/settings',{cache:'no-store',signal:AbortSignal.timeout(8000)});if(!response.ok)throw Error();const settings=await response.json();root.replaceChildren();const entries=[];if(settings.supportEmail&&/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(settings.supportEmail))entries.push(['Почта поддержки',`mailto:${settings.supportEmail}`]);for(const [label,value,kind]of [['Официальный сайт',settings.officialWebsiteUrl,'website'],['GitHub',settings.officialGitHubUrl,'github']]){const url=officialContactUrl(value,kind);if(url)entries.push([label,url.href,url.hostname])}if(!entries.length){root.textContent='Официальные контакты пока не опубликованы.';return}for(let i=0;i<entries.length;i++){if(i)root.append(document.createTextNode(' · '));const a=document.createElement('a');a.className='quiet';a.href=entries[i][1];a.textContent=entries[i][2]?`${entries[i][0]} · ${entries[i][2]}`:entries[i][0];if(entries[i][2]){a.target='_blank';a.rel='noopener noreferrer'}root.append(a)}}catch{root.textContent='Официальные контакты временно недоступны.'}}
loadOfficialContacts();
