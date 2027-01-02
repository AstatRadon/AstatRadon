const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const http = require('node:http');
const { spawn } = require('node:child_process');
const root = path.resolve(__dirname, '../src');
const browser = [process.env.ASTAT_BROWSER, 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', 'C:/Program Files/Google/Chrome/Application/chrome.exe'].find(p => p && fs.existsSync(p));
if (!browser) throw Error('Set ASTAT_BROWSER to a Chromium executable');
const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'astat-browser-'));
const server = http.createServer((req, res) => {
  const pathname = new URL(req.url, 'http://localhost').pathname;
  const file = path.resolve(root, '.' + decodeURIComponent(pathname), pathname.endsWith('/') ? 'index.html' : '');
  if (!file.startsWith(root + path.sep)) { res.writeHead(403).end(); return; }
  fs.readFile(file, (err, data) => {
    if (err) { res.writeHead(404).end(); return; }
    res.setHeader('Content-Type', ({'.html':'text/html; charset=utf-8','.css':'text/css','.svg':'image/svg+xml'})[path.extname(file)] || 'application/octet-stream');
    res.end(data);
  });
});
const delay = ms => new Promise(resolve => setTimeout(resolve, ms));
function assert(value, message) { if (!value) throw Error(message); }
(async () => {
  let child, socket;
  try {
    await new Promise(resolve => server.listen(0, '127.0.0.1', resolve));
    child = spawn(browser, ['--headless=new','--disable-gpu','--disable-background-networking','--disable-extensions','--no-first-run','--no-default-browser-check','--remote-debugging-port=0','--user-data-dir=' + profile,'about:blank'], {stdio:'ignore'});
    const portFile = path.join(profile, 'DevToolsActivePort');
    for (let i=0; i<150 && !fs.existsSync(portFile); i++) await delay(100);
    const port = fs.readFileSync(portFile,'utf8').split(/\r?\n/)[0];
    const pages = await (await fetch('http://127.0.0.1:' + port + '/json/list')).json();
    socket = new WebSocket(pages.find(p => p.type === 'page').webSocketDebuggerUrl);
    await new Promise((resolve,reject) => { socket.onopen=resolve; socket.onerror=reject; });
    let id=0; const pending=new Map();
    socket.onmessage = event => {
      const msg=JSON.parse(event.data), item=pending.get(msg.id);
      if (item) { pending.delete(msg.id); clearTimeout(item.timer); msg.error ? item.reject(Error(msg.error.message)) : item.resolve(msg.result); }
    };
    function send(method, params={}) {
      return new Promise((resolve,reject) => {
        const n=++id, timer=setTimeout(() => {pending.delete(n); reject(Error(method + ' timeout'));}, 60000);
        pending.set(n,{resolve,reject,timer}); socket.send(JSON.stringify({id:n,method,params}));
      });
    }
    await send('Page.enable');
    for (const width of [320, 768, 1280, 1920]) for (const locale of ['', 'en/']) {
      await send('Emulation.setDeviceMetricsOverride',{width,height:800,deviceScaleFactor:1,mobile:false});
      await send('Emulation.setEmulatedMedia',{features:[{name:'prefers-reduced-motion',value:'reduce'}]});
      const url='http://127.0.0.1:' + server.address().port + '/black-ops/' + locale;
      await send('Page.navigate',{url});
      let result;
      for (let i=0;i<100;i++) {
        const response=await send('Runtime.evaluate',{expression:`(() => {
          if (location.href !== ${JSON.stringify(url)} || document.readyState !== 'complete') return null;
          const skip=document.querySelector('.bo-skipLink'), main=document.querySelector('main');
          const section=document.querySelector('#modules');
          const grid=section?.querySelector('.bo-moduleGrid');
          const cards=[...section.querySelectorAll('.bo-module')];
          const bounds=grid?.getBoundingClientRect();
          const sectionBounds=section.getBoundingClientRect();
          const rects=cards.map(card=>card.getBoundingClientRect());
          const overlapping=rects.reduce((count,a,i)=>count+rects.slice(i+1).filter(b=>
            Math.min(a.right,b.right)-Math.max(a.left,b.left)>1 &&
            Math.min(a.bottom,b.bottom)-Math.max(a.top,b.top)>1).length,0);
          const outside=rects.filter(r=>r.left<bounds.left-1 || r.right>bounds.right+1).length;
          const cardWidths=cards.map(card=>card.getBoundingClientRect().width);
          const overflowingCards=cards.filter(card=>card.scrollWidth>card.clientWidth+1).length;
          const headerPadding=cards.map(card=>parseFloat(getComputedStyle(card.querySelector('header')).paddingInlineStart));
          const animation=getComputedStyle(document.querySelector('.bo-network path')).animationName;
          return {overlapping,outside,overflowingCards,cardCount:cards.length,minCardWidth:Math.min(...cardWidths),maxHeaderPadding:Math.max(...headerPadding),
            gridWidth:bounds?.width,sectionWidth:sectionBounds.width,width:document.documentElement.scrollWidth, viewport:innerWidth, main:main?.id, skip:skip?.getAttribute('href'), animation, headings:document.querySelectorAll('h1').length};
        })()`,returnByValue:true});
        result=response.result.value; if(result) break; await delay(100);
      }
      assert(result && result.width <= result.viewport, 'Horizontal overflow: ' + JSON.stringify(result));
      assert(result.main==='main' && result.skip==='#main' && result.headings===1, 'Landmark failure');
      assert(result.cardCount===25 && result.gridWidth>result.sectionWidth*0.8, 'Module grid is too narrow: ' + JSON.stringify(result));
      assert(result.minCardWidth>=Math.min(250,width*0.8), 'Module cards are compressed: ' + JSON.stringify(result));
      assert(result.overlapping===0 && result.outside===0, 'Module cards overlap or escape grid: ' + JSON.stringify(result));
      assert(result.overflowingCards===0, 'Module content overflows cards: ' + JSON.stringify(result));
      assert(result.maxHeaderPadding===0, 'Global header padding compresses card content: ' + JSON.stringify(result));
      assert(result.animation==='none' , 'Reduced motion ignored');
      await send('Input.dispatchKeyEvent',{type:'keyDown',key:'Tab',code:'Tab',windowsVirtualKeyCode:9});
      await send('Input.dispatchKeyEvent',{type:'keyUp',key:'Tab',code:'Tab',windowsVirtualKeyCode:9});
      const focus=await send('Runtime.evaluate',{expression:"document.activeElement?.className",returnByValue:true});
      assert(focus.result.value==='bo-skipLink','First keyboard focus must be skip link');
      await send('Input.dispatchKeyEvent',{type:'keyDown',key:'Enter',code:'Enter',windowsVirtualKeyCode:13});
      await send('Input.dispatchKeyEvent',{type:'keyUp',key:'Enter',code:'Enter',windowsVirtualKeyCode:13});
      const skipTarget=await send('Runtime.evaluate',{expression:"document.activeElement?.id",returnByValue:true});
      assert(skipTarget.result.value==='main','Skip link must move keyboard focus to main');
      await send('Input.dispatchKeyEvent',{type:'keyDown',key:'Tab',code:'Tab',windowsVirtualKeyCode:9});
      await send('Input.dispatchKeyEvent',{type:'keyUp',key:'Tab',code:'Tab',windowsVirtualKeyCode:9});
      const afterSkip=await send('Runtime.evaluate',{expression:"document.querySelector('main')?.contains(document.activeElement)",returnByValue:true});
      assert(afterSkip.result.value===true,'Keyboard navigation must continue inside main');
      const accessibility=await send('Accessibility.getFullAXTree');
      const exposed=accessibility.nodes.filter(node=>!node.ignored);
      for (const role of ['main','navigation','heading','link'])
        assert(exposed.some(node=>node.role?.value===role),'Missing accessibility role: ' + role);
      const skipName=locale ? 'Skip to content' : 'Перейти к содержимому';
      assert(exposed.some(node=>node.role?.value==='link' && node.name?.value?.trim()===skipName),'Skip link accessible name missing');
      console.log('PASS',width,locale || 'ru');
    }
    for (const locale of ['', 'en/']) {
      const url='http://127.0.0.1:' + server.address().port + '/black-ops/' + locale + 'announcement/';
      await send('Page.navigate',{url});
      let ready=false;
      for(let i=0;i<100;i++) {
        const r=await send('Runtime.evaluate',{expression:"location.href === " + JSON.stringify(url) + " && document.readyState === 'complete'",returnByValue:true});
        if(r.result.value){ready=true;break;}
        await delay(100);
      }
      assert(ready,'Announcement did not load');
      const r=await send('Runtime.evaluate',{expression:`(() => ({
        lang:document.documentElement.lang,
        headings:document.querySelectorAll('h1').length,
        main:document.querySelector('main')?.id,
        skip:document.querySelector('.bo-skipLink')?.getAttribute('href'),
        width:document.documentElement.scrollWidth,
        viewport:innerWidth,
        canonical:document.querySelector('link[rel=canonical]')?.href
      }))()`,returnByValue:true});
      const v=r.result.value;
      assert(v.lang===(locale?'en':'ru') && v.headings===1 && v.main==='main' && v.skip==='#main','Announcement landmarks: '+JSON.stringify(v));
      assert(v.width<=v.viewport,'Announcement horizontal overflow: '+JSON.stringify(v));
      assert(v.canonical==='https://astatradon.online/black-ops/'+locale+'announcement/','Announcement canonical mismatch');
      const ax=await send('Accessibility.getFullAXTree');
      for(const role of ['main','navigation','heading'])
        assert(ax.nodes.some(n=>!n.ignored && n.role?.value===role),'Announcement missing role: '+role);
      console.log('PASS announcement',locale || 'ru');
    }
  } finally {
    socket?.close(); child?.kill(); server.close();
    if(child) await new Promise(resolve => { if(child.exitCode!==null || child.signalCode!==null) resolve(); else {child.once('exit',resolve);setTimeout(resolve,3000).unref();} });
    try { fs.rmSync(profile,{recursive:true,force:true,maxRetries:5,retryDelay:200}); } catch {}
  }
})().catch(err => {console.error(err);process.exitCode=1;});
