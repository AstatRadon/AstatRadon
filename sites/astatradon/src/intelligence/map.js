let mapConfirmSequence=0;
function confirmMapAction(titleText,descriptionText,confirmLabel='Продолжить'){return new Promise(resolve=>{const dialog=document.createElement('dialog'),title=document.createElement('h2'),description=document.createElement('p'),actions=document.createElement('div'),cancel=document.createElement('button'),confirm=document.createElement('button'),id=++mapConfirmSequence;dialog.className='mapConfirmDialog';title.id='mapConfirmTitle-'+id;title.textContent=titleText;description.id='mapConfirmDescription-'+id;description.textContent=descriptionText;dialog.setAttribute('aria-labelledby',title.id);dialog.setAttribute('aria-describedby',description.id);cancel.type='button';cancel.className='secondary';cancel.textContent='Отмена';cancel.onclick=()=>dialog.close('cancel');confirm.type='button';confirm.className='primary';confirm.textContent=confirmLabel;confirm.onclick=()=>dialog.close('confirm');actions.className='mapConfirmActions';actions.append(cancel,confirm);dialog.append(title,description,actions);dialog.addEventListener('click',event=>{if(event.target===dialog)dialog.close('cancel')});dialog.addEventListener('close',()=>{resolve(dialog.returnValue==='confirm');dialog.remove()},{once:true});document.body.append(dialog);dialog.showModal();cancel.focus()})}
const $=s=>document.querySelector(s),mapStore=astatIntelligenceMapStorage.createStore(localStorage),graphViewport=astatGraphViewport,graph=$('#graph'),status=$('#status'),details=$('#details'),graphZoomLevel=$('#graphZoomLevel');let data=mapStore.load(),selected=null,query='',graphBase={x:0,y:0,width:1000,height:620},graphView=graphViewport.reset(graphBase),graphZoom=1,graphDrag=null,suppressGraphClick=false,lastGraphPanelWidth=0;
function save(next=data,replaceInvalid=false){data=mapStore.save(next,replaceInvalid);render();return data}
function tell(s,error=false){status.textContent=s;status.className=error?'error':''}
function renderGraphLayout(){const width=Math.max(280,Math.round(graph.getBoundingClientRect().width||graph.parentElement.clientWidth)),count=data.entities.length,margin=Math.min(110,width*.2),maxColumns=Math.max(1,Math.floor((width-2*margin)/240)+1),columns=Math.min(maxColumns,Math.max(1,Math.ceil(Math.sqrt(count*1.7)))),rows=Math.max(1,Math.ceil(count/columns)),height=Math.max(420,150+(rows-1)*120),nextBase={x:0,y:0,width,height},changed=nextBase.width!==graphBase.width||nextBase.height!==graphBase.height,currentZoom=graphBase.width/graphView.width;graph.style.height=height+"px";if(changed){graphBase=nextBase;graphView=graphViewport.zoom(graphViewport.reset(graphBase),Number.isFinite(currentZoom)?currentZoom:1,graphBase)}applyGraphView();return{width,height,columns}}
function positions(layout){const rows=Math.max(1,Math.ceil(data.entities.length/layout.columns)),margin=Math.min(110,layout.width*.2);return new Map(data.entities.map((e,i)=>[e.id,{x:layout.columns===1?layout.width/2:margin+(i%layout.columns)*(layout.width-2*margin)/(layout.columns-1),y:rows===1?layout.height/2:70+Math.floor(i/layout.columns)*120}]))}
function svg(tag,attrs={}){const n=document.createElementNS('http://www.w3.org/2000/svg',tag);for(const[k,v]of Object.entries(attrs))n.setAttribute(k,v);return n}
function render(){const layout=renderGraphLayout();graph.replaceChildren();const pos=positions(layout),entities=new Map(data.entities.map(e=>[e.id,e]));for(const l of data.links){const a=pos.get(l.from),b=pos.get(l.to);if(!a||!b)continue;graph.append(svg('line',{x1:a.x,y1:a.y,x2:b.x,y2:b.y,class:'edge'}));const label=svg('text',{x:(a.x+b.x)/2,y:(a.y+b.y)/2-6,class:'edgeLabel'});label.textContent=l.label;graph.append(label)}for(const e of data.entities){const p=pos.get(e.id),g=svg('g',{class:`node${selected===e.id?' selected':''}${query&&!e.name.toLowerCase().includes(query.toLowerCase())?' dim':''}`,transform:`translate(${p.x} ${p.y})`,tabindex:'0',role:'button','aria-label':`${e.type}: ${e.name}`});g.append(svg('circle',{r:30}));const label=svg('text',{y:49});label.textContent=e.name.length>24?e.name.slice(0,21)+'…':e.name;g.append(label);g.addEventListener('click',()=>{if(suppressGraphClick){suppressGraphClick=false;return}show(e)});g.addEventListener('keydown',event=>{if(event.key==='Enter'||event.key===' '){event.preventDefault();show(e)}});graph.append(g)}$('#empty').hidden=data.entities.length>0}
function show(e){selected=e.id;render();details.replaceChildren();const h=document.createElement('h2');h.textContent=e.name;const meta=document.createElement('p');meta.textContent=`${e.type} · уверенность ${e.confidence}%`;const source=document.createElement('p');source.textContent='Источник: '+(e.source||'не указан');const created=document.createElement('small');created.textContent='Зафиксировано: '+new Date(e.createdAt).toLocaleString();const remove=document.createElement('button');remove.textContent='Удалить сущность';remove.onclick=async()=>{if(!await confirmMapAction('Удалить сущность','Сущность и все связанные с ней связи будут удалены.','Удалить сущность'))return;try{save({entities:data.entities.filter(x=>x.id!==e.id),links:data.links.filter(x=>x.from!==e.id&&x.to!==e.id)});selected=null;const emptyTitle=document.createElement('h2');emptyTitle.textContent='Выберите сущность';const emptyText=document.createElement('p');emptyText.textContent='Карточка показывает только введённые вами данные.';details.replaceChildren(emptyTitle,emptyText)}catch(error){tell(error.message,true)}};details.append(h,meta,source,created,remove);const related=data.links.filter(l=>l.from===e.id||l.to===e.id);for(const l of related){const p=document.createElement('p');p.textContent=`${l.from===e.id?'→':'←'} ${l.label}: ${entitiesName(l.from===e.id?l.to:l.from)}${l.note?' · '+l.note:''}`;details.append(p)}}
function entitiesName(id){return data.entities.find(x=>x.id===id)?.name||'—'}
$('#search').oninput=e=>{query=e.target.value.trim();render()};$('#addEntity').onclick=()=>{$('#entityForm').hidden=false;$('#linkForm').hidden=true};$('#addLink').onclick=()=>{const f=$('#linkForm'),from=f.elements.from,to=f.elements.to;from.replaceChildren();to.replaceChildren();for(const e of data.entities){for(const s of[from,to]){const o=document.createElement('option');o.value=e.id;o.textContent=e.name;s.append(o)}}if(data.entities.length<2){tell('Добавьте хотя бы две сущности, чтобы связать их.',true);return}f.hidden=false;$('#entityForm').hidden=true};$('#entityForm').elements.confidence.oninput=e=>$('#confidenceOut').value=e.target.value+'%';document.querySelectorAll('[data-cancel]').forEach(b=>b.onclick=()=>b.closest('form').hidden=true);
$('#entityForm').onsubmit=e=>{e.preventDefault();const form=e.currentTarget,f=new FormData(form),source=String(f.get('source')).trim();if(source&&!/^(https?:\/\/|[^\s]+$)/i.test(source)){tell('Укажите понятное имя источника или ссылку.',true);return}const item={id:crypto.randomUUID(),name:String(f.get('name')).trim(),type:f.get('type'),source,confidence:Number(f.get('confidence')),createdAt:new Date().toISOString()};try{save({entities:[...data.entities,item],links:data.links});form.reset();form.hidden=true;show(item);tell('Сущность сохранена локально.')}catch(error){tell(error.message,true)}};
$('#linkForm').onsubmit=e=>{e.preventDefault();const form=e.currentTarget,f=new FormData(form),from=f.get('from'),to=f.get('to');if(from===to){tell('Связь должна вести к другой сущности.',true);return}try{save({entities:data.entities,links:[...data.links,{id:crypto.randomUUID(),from,to,label:String(f.get('label')).trim(),note:String(f.get('note')).trim()}]});form.reset();form.hidden=true;tell('Связь добавлена.')}catch(error){tell(error.message,true)}};
$('#export').onclick=()=>{const contents=mapStore.issue&&mapStore.raw!==null?mapStore.raw:JSON.stringify({schemaVersion:1,exportedAt:new Date().toISOString(),...data},null,2),blob=new Blob([contents],{type:'application/json'}),url=URL.createObjectURL(blob),a=document.createElement('a');a.href=url;a.download=mapStore.issue?'astat-intelligence-map-recovery.json':'astat-intelligence-map.json';a.click();setTimeout(()=>URL.revokeObjectURL(url),1000);if(mapStore.issue)tell('Скачана исходная локальная карта для восстановления.',true)};$('#import').onclick=()=>$('#file').click();$('#file').onchange=async e=>{const file=e.target.files[0];if(!file)return;if(file.size>2_000_000){tell('Файл карты ограничен 2 МБ.',true);return}try{const parsed=JSON.parse(await file.text()),checked=mapStore.validate(parsed);if(!await confirmMapAction('Заменить локальную карту',`Текущая карта будет заменена на ${checked.entities.length} сущностей. Импортируйте резервную копию, если хотите сохранить её отдельно.`,'Импортировать'))return;save(checked,true);selected=null;tell('Карта импортирована в локальное хранилище.')}catch(x){tell(x.message||'Не удалось прочитать JSON.',true)}finally{e.target.value=''}};$('#clear').onclick=async()=>{if(!await confirmMapAction('Очистить локальную карту','Будут удалены все локальные сущности и связи. Экспортируйте резервную копию, если она нужна.','Очистить карту'))return;try{save({entities:[],links:[]},true);selected=null;details.replaceChildren();tell('Локальная карта очищена.')}catch(error){tell(error.message,true)}};render();if(mapStore.issue)tell(`Локальная карта не загружена: ${mapStore.issue} Существующие данные не изменены; восстановите резервную копию или очистите карту после проверки.`,true);
function applyGraphView(){graph.setAttribute('viewBox',`${graphView.x} ${graphView.y} ${graphView.width} ${graphView.height}`);const percent=graphViewport.percent(graphView,graphBase);graphZoomLevel.value=percent+'%';graphZoomLevel.textContent=percent+'%';graph.setAttribute('data-zoomed',percent===100?'false':'true');$('#graphZoomOut').disabled=percent<=50;$('#graphZoomIn').disabled=percent>=300;graph.setAttribute('aria-label',`Граф связей. Масштаб ${percent} процентов. При увеличении перетаскивайте граф для навигации.`)}
function zoomGraph(factor,event){const rect=graph.getBoundingClientRect(),anchorX=event?Math.max(0,Math.min(1,(event.clientX-rect.left)/rect.width)):.5,anchorY=event?Math.max(0,Math.min(1,(event.clientY-rect.top)/rect.height)):.5;graphView=graphViewport.zoom(graphView,factor,graphBase,anchorX,anchorY);graphZoom=graphBase.width/graphView.width;applyGraphView()}
$('#graphZoomIn').addEventListener('click',()=>zoomGraph(1.25));$('#graphZoomOut').addEventListener('click',()=>zoomGraph(.8));$('#graphZoomReset').addEventListener('click',()=>{graphZoom=1;graphView=graphViewport.reset(graphBase);applyGraphView()});
graph.addEventListener('wheel',event=>{if(!event.ctrlKey)return;event.preventDefault();zoomGraph(event.deltaY<0?1.2:1/1.2,event)},{passive:false});graph.addEventListener('keydown',event=>{if(event.key==='+'||event.key==='='){event.preventDefault();zoomGraph(1.25)}else if(event.key==='-'){event.preventDefault();zoomGraph(.8)}else if(event.key==='0'){event.preventDefault();graphZoom=1;graphView=graphViewport.reset(graphBase);applyGraphView()}});
graph.addEventListener('pointerdown',event=>{if(event.button!==0||graphViewport.percent(graphView,graphBase)<=100)return;graphDrag={pointerId:event.pointerId,startX:event.clientX,startY:event.clientY,view:{...graphView},moved:false};graph.setPointerCapture(event.pointerId);graph.parentElement.classList.add('is-panning')});graph.addEventListener('pointermove',event=>{if(!graphDrag||event.pointerId!==graphDrag.pointerId)return;const rect=graph.getBoundingClientRect(),dx=(graphDrag.startX-event.clientX)*graphDrag.view.width/rect.width,dy=(graphDrag.startY-event.clientY)*graphDrag.view.height/rect.height;if(Math.abs(event.clientX-graphDrag.startX)+Math.abs(event.clientY-graphDrag.startY)>4)graphDrag.moved=true;graphView=graphViewport.pan(graphDrag.view,dx,dy,graphBase);applyGraphView()});function finishGraphPan(event){if(!graphDrag||event.pointerId!==graphDrag.pointerId)return;suppressGraphClick=graphDrag.moved;graphDrag=null;graph.parentElement.classList.remove('is-panning');if(suppressGraphClick)setTimeout(()=>{suppressGraphClick=false},0)}graph.addEventListener('pointerup',finishGraphPan);graph.addEventListener('pointercancel',finishGraphPan);const graphObserver=typeof ResizeObserver==='undefined'?null:new ResizeObserver(entries=>{const width=Math.round(entries[0].contentRect.width);if(width!==lastGraphPanelWidth){lastGraphPanelWidth=width;render()}});if(graphObserver)graphObserver.observe(graph.parentElement);else window.addEventListener('resize',render);let nvdRows=[];
const cveCards=document.querySelector('#cveCards'),feedStatus=document.querySelector('#feedStatus'),severityFilter=document.querySelector('#severityFilter'),sourceFilter=document.querySelector('#sourceFilter');
function cveSeverity(item){if(item.severity)return item.severity;if(item.score==null)return 'Unknown';return item.score>=9?'Critical':item.score>=7?'High':item.score>=4?'Medium':'Low'}
function drawCves(){cveCards.replaceChildren();const severity=severityFilter.value,source=sourceFilter.value,search=document.querySelector('#cveSearch').value.trim().toLowerCase();const rows=nvdRows.filter(x=>(source==='all'||(source==='kev'&&x.source==='CISA KEV')||(source==='nvd'&&x.source==='NIST NVD'))&&(severity==='Все уровни'||cveSeverity(x)===severity)&&(!search||[x.id,x.description,x.vendor,x.product].some(v=>String(v||'').toLowerCase().includes(search))));if(!rows.length){cveCards.textContent='Нет записей для выбранных фильтров.';return}for(const item of rows){const card=document.createElement('article');card.className='cveCard';const head=document.createElement('div'),title=document.createElement('a'),badge=document.createElement('span'),desc=document.createElement('p'),meta=document.createElement('small');head.className='cveCardHead';title.href='https://nvd.nist.gov/vuln/detail/'+encodeURIComponent(item.id||'');title.target='_blank';title.rel='noopener noreferrer';title.textContent=item.id||'CVE';badge.className='severity '+cveSeverity(item).toLowerCase();badge.textContent=item.source==='CISA KEV'?'CISA KEV'+(item.ransomware==='Known'?' · ransomware':''):(cveSeverity(item)==='Unknown'?'Неизвестно':cveSeverity(item))+(item.score==null?'':' · '+item.score);head.append(title,badge);desc.textContent=item.description||'Описание недоступно.';meta.textContent=(item.source||'NIST NVD')+' · '+(item.published?new Date(item.published).toLocaleDateString():'дата не указана')+(item.dueDate?' · срок устранения '+item.dueDate:'')+(item.vendor?' · '+item.vendor+(item.product?' / '+item.product:''):'');card.append(head,desc,meta);cveCards.append(card)}}
async function loadCves(query=''){
  feedStatus.textContent='Запрос публичных источников…';
  const nvdUrl=new URL('/intel/cve',location.origin);
  if(query.trim())nvdUrl.searchParams.set('q',query.trim());
  const requests=await Promise.allSettled([
    fetch(nvdUrl,{cache:'no-store'}).then(async r=>{if(!r.ok)throw Error('NIST NVD HTTP '+r.status);return r.json()}),
    fetch('/intel/kev'+(query.trim()?'?q='+encodeURIComponent(query.trim()):''),{cache:'no-store'}).then(async r=>{if(!r.ok)throw Error('CISA KEV HTTP '+r.status);return r.json()})
  ]);
  const errors=[],rows=[],nvd=requests[0].status==='fulfilled'?requests[0].value:null,kev=requests[1].status==='fulfilled'?requests[1].value:null;
  if(nvd)rows.push(...(nvd.results||[]).map(x=>({...x,source:'NIST NVD'})));else errors.push(requests[0].reason.message);
  if(kev)rows.push(...(kev.results||[]));else errors.push(requests[1].reason.message);
  nvdRows=rows;
  const sourceTime=data=>data?.updatedAt?new Date(data.updatedAt).toLocaleString():'время источника недоступно';
  feedStatus.textContent=`${rows.length} CVE · NIST NVD: ${sourceTime(nvd)} · CISA KEV: ${sourceTime(kev)}${errors.length?' · '+errors.join('; '):''}`;
  drawCves();
}
document.querySelector('#refreshFeed').onclick=()=>loadCves(document.querySelector('#cveSearch').value);document.querySelector('#cveSearch').addEventListener('keydown',e=>{if(e.key==='Enter')loadCves(e.currentTarget.value)});document.querySelector('#cveSearch').addEventListener('input',drawCves);severityFilter.addEventListener('change',drawCves);sourceFilter.addEventListener('change',drawCves);loadCves();


const providerStatus=document.querySelector('#providerStatus'),iocForm=document.querySelector('#iocForm'),iocStatus=document.querySelector('#iocStatus'),iocCards=document.querySelector('#iocCards'),iocTypeFilter=document.querySelector('#iocTypeFilter');
let activeIocRows=[],activeIocFeed='';
function refreshIocTypeFilter(){
  const cards=[...iocCards.querySelectorAll('.cveCard')],types=[...new Set(cards.map(card=>card.querySelector('.severity')?.textContent?.trim()||'Не указан'))],previous=iocTypeFilter.value;
  iocTypeFilter.replaceChildren(new Option('Все типы угрозы','all'));
  for(const type of types)iocTypeFilter.add(new Option(type,type));
  iocTypeFilter.value=previous==='all'||types.includes(previous)?previous:'all';
  for(const card of cards)card.hidden=iocTypeFilter.value!=='all'&&(card.querySelector('.severity')?.textContent?.trim()||'Не указан')!==iocTypeFilter.value;
  if(activeIocFeed)drawGeoObservations(activeIocRows.filter(item=>{const type=String(item.threatType||item.threat||item.iocType||item.queryStatus||item.urlStatus||'Не указан');return iocTypeFilter.value==='all'||type===iocTypeFilter.value}),activeIocFeed);
}
new MutationObserver(refreshIocTypeFilter).observe(iocCards,{childList:true});iocTypeFilter.addEventListener('change',refreshIocTypeFilter);
async function loadProviderStatus(){try{const r=await fetch('/intel/providers',{cache:'no-store'});if(!r.ok)throw Error();const data=await r.json();providerStatus.replaceChildren();for(const provider of data.providers||[]){const chip=document.createElement('span');chip.className='providerState'+(provider.state==='ready'?'':' required');chip.textContent=`${provider.id}: ${provider.state==='ready'?'готов':'Требуется API'}`;chip.style.marginRight='14px';providerStatus.append(chip)}}catch{providerStatus.textContent='Статус публичных источников сейчас недоступен.'}}
iocForm.addEventListener('submit',async event=>{event.preventDefault();const ioc=document.querySelector('#iocValue').value.trim(),provider=document.querySelector('#iocProvider').value;if(!ioc)return;drawGeoObservations([],provider);activeIocRows=[];activeIocFeed=provider;geoEmpty.textContent='Запрос выполняется; старые маркеры сняты.';iocStatus.textContent='Запрос отправляется выбранному публичному источнику…';iocCards.replaceChildren();try{const response=await fetch('/intel/'+provider,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({ioc}),signal:AbortSignal.timeout(18000)});const data=await response.json().catch(()=>({}));if(response.status===503&&data.state==='api_required'){geoEmpty.textContent='Для выбранного источника сейчас не настроен доступ.';iocStatus.textContent=data.message||'API Required';return}if(!response.ok)throw Error(response.status===429?'Слишком много запросов; повторите позже.':data.message||'Источник временно недоступен.');iocStatus.textContent=`${data.source||provider} · ${data.results?.length||(data.url?1:0)} совпадений · ${data.updatedAt?new Date(data.updatedAt).toLocaleString():''}`;const rows=Array.isArray(data.results)?data.results:(data.source==='URLhaus'&&data.url?[{ioc:data.url,urlStatus:data.urlStatus,host:data.host,threatType:data.threat,dateAdded:data.dateAdded,payloadHash:data.payloadHash}]:[]);activeIocRows=rows;activeIocFeed=data.source||provider;drawGeoObservations(rows,activeIocFeed);if(!rows.length){const empty=document.createElement('p');empty.className='muted';empty.textContent='Источник не вернул точных совпадений.';iocCards.append(empty)}for(const item of rows){const card=document.createElement('article');card.className='cveCard';const head=document.createElement('div');head.className='cveCardHead';const title=document.createElement('strong');title.textContent=item.ioc||item.url||data.query||'IOC';const badge=document.createElement('span');badge.className='severity high';badge.textContent=item.threatType||item.threat||item.iocType||item.queryStatus||item.urlStatus||'Индикатор';head.append(title,badge);card.append(head);const info=document.createElement('p');info.textContent=[item.malware,item.host,item.confidence==null?'':`confidence ${item.confidence}%`,item.firstSeen?'first seen '+item.firstSeen:'',item.lastSeen?'last seen '+item.lastSeen:'',item.dateAdded?'added '+item.dateAdded:'',item.payloadHash?'payload SHA-256 '+item.payloadHash:'',...(item.tags||[])].filter(Boolean).join(' · ')||'Совпадение найдено; подробные поля недоступны.';card.append(info);const reference=safeExternalHttpsUrl(item.reference);if(reference){const link=document.createElement('a');link.href=reference;link.target='_blank';link.rel='noopener noreferrer';link.textContent=`Справочная ссылка · ${new URL(reference).hostname}`;card.append(link)}iocCards.append(card)}}catch(error){geoEmpty.textContent='Источник недоступен; геомаркеры не отображаются.';iocStatus.textContent=error.message||'Запрос к источнику не выполнен.'}});
loadProviderStatus();

// Geographic observations are rendered only when the server returns both
// coordinates and a named HTTPS source for those coordinates. Current feeds
// do not include such metadata, so the honest default is an unmarked map.
const geoRecords = new Map();
let geoScale = 1;
const geoSection = document.createElement('section');
geoSection.className = 'threatFeed geoThreatMap';
const geoFeedHead = document.createElement('div'); geoFeedHead.className = 'feedHead';
const geoIntroduction = document.createElement('div');
const geoEyebrow = document.createElement('p'); geoEyebrow.className = 'eyebrow'; geoEyebrow.textContent = 'PUBLIC GEO OBSERVATIONS';
const geoTitle = document.createElement('h2'); geoTitle.textContent = 'Intelligence World Map';
const geoSummary = document.createElement('p'); geoSummary.className = 'muted'; geoSummary.textContent = 'Markers show the reported location of network infrastructure only; they never represent a threat actor\'s physical location.';
geoIntroduction.append(geoEyebrow, geoTitle, geoSummary);
const geoControls = document.createElement('div'); geoControls.className = 'geoControls';
for (const [id, label, ariaLabel] of [['geoZoomOut', '−', 'Уменьшить масштаб карты'], ['geoZoomReset', 'Сбросить масштаб', ''], ['geoZoomIn', '＋', 'Увеличить масштаб карты']]) {
  const button = document.createElement('button'); button.type = 'button'; button.id = id; button.textContent = label;
  if (ariaLabel) button.setAttribute('aria-label', ariaLabel);
  geoControls.append(button);
}
geoFeedHead.append(geoIntroduction, geoControls);
const geoViewportElement = document.createElement('div'); geoViewportElement.className = 'geoViewport'; geoViewportElement.id = 'geoViewport';
const geoWorldImage = document.createElement('img'); geoWorldImage.className = 'geoWorld'; geoWorldImage.id = 'geoWorld'; geoWorldImage.src = 'world-map.svg'; geoWorldImage.alt = 'Карта мира с границами стран из набора Natural Earth';
const geoMarkerLayer = document.createElement('div'); geoMarkerLayer.className = 'geoMarkers'; geoMarkerLayer.id = 'geoMarkers'; geoMarkerLayer.setAttribute('aria-label', 'Географические наблюдения');
const geoEmptyStatus = document.createElement('p'); geoEmptyStatus.className = 'geoEmpty'; geoEmptyStatus.id = 'geoEmpty'; geoEmptyStatus.setAttribute('role', 'status'); geoEmptyStatus.textContent = 'Ленты CVE/IOC не дают координат. Для IP отдельно запросите страну регистрации через RDAP с явным согласием.';
geoViewportElement.append(geoWorldImage, geoMarkerLayer, geoEmptyStatus);
const geoDetailPanel = document.createElement('p'); geoDetailPanel.className = 'geoDetail muted'; geoDetailPanel.id = 'geoDetail'; geoDetailPanel.setAttribute('aria-live', 'polite');
geoDetailPanel.textContent = 'CVE/IOC остаются без геометок; RDAP может показать только страну регистрации публичного IP после отдельного согласия.';
const geoAttribution = document.createElement('p'); geoAttribution.className = 'geoAttribution'; geoAttribution.textContent = 'Картографическая основа: Natural Earth, Admin-0 Countries, 1:110m, версия 5.1.1 · Public domain.';
geoSection.append(geoFeedHead, geoViewportElement, geoDetailPanel, geoAttribution);
document.querySelector('.toolbar').before(geoSection);
const geoLookupForm = document.createElement('form');
geoLookupForm.className = 'geoLookupForm';
geoLookupForm.setAttribute('aria-label', 'Проверка страны регистрации IP в RDAP');
const geoAddressLabel = document.createElement('label'); geoAddressLabel.textContent = 'Публичный IP индикатора';
const geoAddressInput = document.createElement('input'); geoAddressInput.name = 'address'; geoAddressInput.maxLength = 64; geoAddressInput.required = true; geoAddressInput.autocomplete = 'off'; geoAddressInput.spellcheck = false; geoAddressInput.placeholder = 'Например, публичный IPv4 или IPv6'; geoAddressLabel.append(geoAddressInput);
const geoConsentLabel = document.createElement('label'); geoConsentLabel.className = 'geoConsent';
const geoConsentInput = document.createElement('input'); geoConsentInput.type = 'checkbox'; geoConsentInput.required = true;
geoConsentLabel.append(geoConsentInput, document.createTextNode('Отправить адрес в IANA bootstrap и назначенный региональный RDAP-реестр для чтения страны регистрации'));
const geoLookupButton = document.createElement('button'); geoLookupButton.type = 'submit'; geoLookupButton.className = 'primary'; geoLookupButton.textContent = 'Показать страну регистрации';
const geoLookupStatus = document.createElement('p'); geoLookupStatus.className = 'geoLookupStatus'; geoLookupStatus.setAttribute('role', 'status');
const geoDisclosure = document.createElement('p'); geoDisclosure.className = 'muted disclosure'; geoDisclosure.textContent = 'Запрос выполняется только после установки флажка. На карту ставится точка Natural Earth внутри страны, указанной в записи RDAP. Это страна регистрации сетевого диапазона; она может не совпадать с физическим расположением узла и никогда не указывает местоположение оператора угроз.';
geoLookupForm.append(geoAddressLabel, geoConsentLabel, geoLookupButton);
geoFeedHead.after(geoLookupForm, geoDisclosure, geoLookupStatus);
const geoViewport = geoSection.querySelector('#geoViewport');
const geoWorld = geoSection.querySelector('#geoWorld');
const geoMarkers = geoSection.querySelector('#geoMarkers');
const geoEmpty = geoSection.querySelector('#geoEmpty');
const geoDetail = geoSection.querySelector('#geoDetail');
function setGeoScale(value) {
  geoScale = Math.max(1, Math.min(2.5, value));
  geoWorld.style.transform = `scale(${geoScale})`;
  geoMarkers.style.transform = `scale(${geoScale})`;
}
geoSection.querySelector('#geoZoomIn').onclick = () => setGeoScale(geoScale + 0.25);
geoSection.querySelector('#geoZoomOut').onclick = () => setGeoScale(geoScale - 0.25);
geoSection.querySelector('#geoZoomReset').onclick = () => { setGeoScale(1); geoViewport.scrollTo({ left: 0, top: 0, behavior: 'smooth' }); };
function safeExternalHttpsUrl(value) {
  if (typeof value !== 'string' || value.length > 2048 || /[\u0000-\u0020\u007f]/.test(value)) return null;
  try {
    const url = new URL(value);
    return url.protocol === 'https:' && url.hostname && !url.username && !url.password ? url.href : null;
  } catch { return null; }
}
function drawGeoObservations(rows, feedName) {
  geoRecords.clear();
  for (const item of rows) {
    const geo = item.geolocation;
    if (!geo || typeof geo !== 'object') continue;
    const latitude = Number(geo.latitude), longitude = Number(geo.longitude);
    if (!Number.isFinite(latitude) || latitude < -90 || latitude > 90 || !Number.isFinite(longitude) || longitude < -180 || longitude > 180) continue;
    const reference = safeExternalHttpsUrl(geo.reference);
    if (typeof geo.source !== 'string' || !geo.source.trim() || geo.source.length > 120 || !reference) continue;
    const name = String(item.ioc || item.url || item.host || item.id || 'Индикатор').slice(0, 300);
    geoRecords.set(`${feedName}:${name}`, { latitude, longitude, name, feedName, source: geo.source.trim(), reference, type: String(item.threatType || item.threat || item.iocType || 'IOC').slice(0, 100), countryName: String(item.registrationCountry || '').slice(0, 120) });
  }
  geoMarkers.replaceChildren();
  const values = [...geoRecords.values()].slice(0, 100);
  for (const record of values) {
    const marker = document.createElement('button');
    marker.type = 'button';
    marker.className = 'geoMarker';
    marker.style.left = `${((record.longitude + 180) / 360) * 100}%`;
    marker.style.top = `${((90 - record.latitude) / 180) * 100}%`;
    marker.setAttribute('aria-label', `${record.name}; инфраструктура; ${record.source}`);
    marker.title = `${record.name} · координаты по ${record.source}`;
    marker.onclick = () => {
      geoDetail.replaceChildren();
      const summary = document.createElement('strong'); summary.textContent = record.name;
      const note = document.createElement('span'); note.textContent = record.countryName ? ` · запись RDAP страны регистрации: ${record.countryName} · точка Natural Earth показывает страну реестра, не точное физическое положение узла или оператора угроз.` : ` ${record.type} · источник индикатора: ${record.feedName} · точка относится к сетевой инфраструктуре, не к местонахождению оператора угроз.`;
      const link = document.createElement('a'); link.href = record.reference; link.target = '_blank'; link.rel = 'noopener noreferrer'; link.textContent = ` Геоданные: ${record.source} · ${new URL(record.reference).hostname}`;
      geoDetail.append(summary, note, link);
    };
    geoMarkers.append(marker);
  }
  geoEmpty.hidden = values.length > 0;
  geoEmpty.textContent = rows.length ? 'Источник не вернул одновременно координаты и проверяемое происхождение геоданных; маркеры не добавлены.' : 'Источник не вернул совпадений с географическими сведениями.';
}
let naturalEarthCountryLabels = null;
geoLookupForm.addEventListener('submit', async (event) => {
  event.preventDefault();
  if (!geoConsentInput.checked) { geoLookupStatus.textContent = 'Сначала подтвердите отправку IP в RDAP.'; return; }
  const address = geoAddressInput.value.trim();
  geoLookupButton.disabled = true;
  geoLookupStatus.textContent = 'Запрос страны регистрации в авторитетном RDAP-реестре…';
  drawGeoObservations([], 'RIR RDAP');
  geoEmpty.textContent = 'RDAP запрашивается; прежние маркеры очищены.';
  try {
    const response = await fetch('/intel/registration-country', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ address }), signal: AbortSignal.timeout(12000) });
    const data = await response.json().catch(() => ({}));
    if (!response.ok || data.state !== 'ready') throw new Error(data.message || `RDAP недоступен (${response.status}).`);
    if (!naturalEarthCountryLabels) {
      const labelsResponse = await fetch('world-country-labels.json', { cache: 'force-cache' });
      if (!labelsResponse.ok) throw new Error('Локальные точки стран Natural Earth не загрузились.');
      const labels = await labelsResponse.json();
      if (!Array.isArray(labels.points) || labels.points.length > 300) throw new Error('Локальный список стран имеет неверный формат.');
      naturalEarthCountryLabels = new Map(labels.points.filter((p) => /^[A-Z]{2}$/.test(p.code) && Number.isFinite(p.latitude) && Number.isFinite(p.longitude)).map((p) => [p.code, p]));
    }
    const country = naturalEarthCountryLabels.get(data.countryCode);
    if (!country) { geoLookupStatus.textContent = `RDAP сообщил код ${data.countryCode}, но для него нет точки Natural Earth; маркер не добавлен.`; geoEmpty.textContent = geoLookupStatus.textContent; return; }
    drawGeoObservations([{ ioc: data.address || address, registrationCountry: country.name, geolocation: { latitude: country.latitude, longitude: country.longitude, source: `RIR RDAP · ${data.countryCode} registration country`, reference: data.sourceUrl } }], 'RIR RDAP');
    geoLookupStatus.textContent = `RDAP · ${data.countryCode} · ${country.name}. Точка обозначает страну регистрации диапазона.`;
  } catch (error) {
    geoLookupStatus.textContent = error.message || 'Не удалось получить запись RDAP.';
    geoEmpty.textContent = 'RDAP не вернул подтверждённые данные; маркер не отображается.';
  } finally { geoLookupButton.disabled = false; }
});
