const assert = require("node:assert/strict");
const fs = require("node:fs");
const vm = require("node:vm");
const source = fs.readFileSync("sites/astatradon/src/downloads/details.js","utf8");
const manifest = {version:"0.5.0",size:123,sha256:"a".repeat(64),sbom:"dependency-sbom.spdx.json",sbomSha256:"b".repeat(64)};
async function run(catalog) {
 const output = {children:[],replaceChildren(){this.children=[]},append(x){this.children.push(x)}};
 const document = {documentElement:{lang:"en"},querySelector(){return output},createElement(tag){return {tag}}};
 const fetch = async url => ({ok:true,json:async()=>url.includes("release.json") ? manifest : catalog});
 await vm.runInNewContext(source,{document,fetch});
 return output.children;
}
(async()=>{
 const matched = await run([{...manifest,sizeBytes:123,channel:"Beta",notes:"Changes",minOs:"Windows 10",publishedAt:"2026-12-27"}]);
 assert(matched.some(x=>x.textContent==="Release notes - Changes"));
 assert(matched.some(x=>x.href==="/download/dependency-sbom.spdx.json"));
 const mismatch = await run([{...manifest,sizeBytes:124,notes:"Wrong"}]);
 assert(!mismatch.some(x=>x.textContent?.includes("Wrong")));
 console.log("PASS matched release metadata and mismatched catalog exclusion");
})().catch(e=>{console.error(e);process.exitCode=1});
