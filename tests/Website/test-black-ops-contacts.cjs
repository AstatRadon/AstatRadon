const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const root = path.resolve(__dirname, '../../sites/astatradon/src/black-ops');
const source = fs.readFileSync(path.join(root, 'contacts.js'), 'utf8');
async function run(lang, settings, fail = false) {
  const list = { children: [], textContent: '', replaceChildren(){this.children=[]}, append(x){this.children.push(x)} };
  const document = { documentElement:{lang}, getElementById:()=>list,
    createElement:()=>({children:[],append(x){this.children.push(x)}}) };
  await vm.runInNewContext(source.replace('if(typeof document!==\'undefined\')loadBlackOpsContacts();','loadBlackOpsContacts();'),
    {document,URL,AbortSignal,encodeURIComponent,fetch:async()=>({ok:!fail,json:async()=>settings})});
  return list;
}
(async()=>{
  const valid=await run('en',{supportEmail:'help@example.org',officialGitHubUrl:'https://github.com/AstatRadon/AstatRadon',officialWebsiteUrl:'http://bad.example'});
  assert.equal(valid.children.length,2);
  assert.equal(valid.children[0].children[0].href,'mailto:help@example.org');
  assert.equal(valid.children[1].children[0].href,'https://github.com/AstatRadon/AstatRadon');
  const empty=await run('ru',{supportEmail:'bad\n@example.org',officialGitHubUrl:'https://github.com.evil.example/a/b'});
  assert.match(empty.textContent,/не опубликованы/);
  const injection=await run('en',{supportEmail:'help?subject=unexpected@example.org'});
  assert.equal(injection.children[0].children[0].href,'mailto:help%3Fsubject%3Dunexpected@example.org');
  assert.match((await run('en',{},true)).textContent,/temporarily unavailable/);
  for(const file of ['index.html','en/index.html']){
    const html=fs.readFileSync(path.join(root,file),'utf8');
    assert.match(html,/id="black-ops-contacts"/);
    assert.match(html,/src="\/black-ops\/contacts\.js\?v=20261228-r2"/);
  }
  console.log('PASS BLACK OPS official contacts, invalid links and unavailable settings');
})().catch(error=>{console.error(error);process.exitCode=1});
