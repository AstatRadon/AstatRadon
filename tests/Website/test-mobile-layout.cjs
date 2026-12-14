const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../../sites/astatradon/src');
const toolsCss = fs.readFileSync(path.join(root, 'tools', 'tools.css'), 'utf8');
const mapCss = fs.readFileSync(path.join(root, 'intelligence', 'map.css'), 'utf8');
const landingCss = fs.readFileSync(path.join(root, 'style.css'), 'utf8');
const landingHtml = fs.readFileSync(path.join(root, 'index.html'), 'utf8');

assert.ok(toolsCss.includes('@media(max-width:600px){.toolPanel{grid-template-columns:minmax(0,1fr);min-width:0}'));
assert.ok(toolsCss.includes('.toolPanel select,.toolPanel textarea,.options input{box-sizing:border-box;width:100%;min-width:0;max-width:100%}'));
assert.ok(toolsCss.includes('.options{grid-template-columns:minmax(0,1fr);min-width:0}'));
assert.ok(mapCss.includes('.mapPanel svg{display:block;width:100%;min-width:0;height:560px;'), 'The local intelligence graph must scale to narrow screens without a fixed minimum width');
assert.ok(mapCss.includes('.geoViewport{position:relative;overflow:auto;min-height:240px;aspect-ratio:1200/560;'));
assert.ok(mapCss.includes('@media(max-width:650px){.iocFeed .feedControls select,.iocFeed .feedControls input{box-sizing:border-box;width:100%;min-width:0;max-width:100%;flex:1 1 100%}.geoViewport{min-height:0}}'));
assert.ok(landingCss.includes('@media(max-width:630px){.appMock{grid-template-columns:1fr}.appMock aside{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));'), 'Landing-page workspace demo navigation must remain available on narrow screens');
assert.match(landingHtml, /href="style\.css\?v=mobile-workspace-nav-r1(?:&rev=[^"]+)?"/, 'The mobile navigation stylesheet must bypass stale browser caches while allowing release cache-busting');

console.log('PASS mobile Arsenal controls and Intelligence map stay within narrow layouts');
