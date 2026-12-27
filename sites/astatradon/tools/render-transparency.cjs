const fs = require("node:fs");
const path = require("node:path");
const root = path.join(__dirname, "../src/transparency");
const feed = JSON.parse(fs.readFileSync(path.join(root, "reports.json"), "utf8"));
for (const lang of ["ru", "en"]) {
 const file = path.join(root, lang === "en" ? "en/index.html" : "index.html");
 let page = fs.readFileSync(file, "utf8");
 const escape = s => String(s).replace(/[&<>"']/g, c => ({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]));
 const categories = {updates:["Выпуски","Releases"], fixes:["Исправления","Fixes"], threats:["Категории угроз","Threat categories"], research:["Исследования","Research"], reports:["Обращения","Security reports"], infrastructure:["Инфраструктура","Infrastructure"], privacy:["Конфиденциальность","Privacy"], pricing:["Тарифы","Pricing"], tools:["Инструменты","Tools"]};
 const entries = feed.reports.map(r => {
   const url = new URL(r.source);
   if (url.protocol !== "https:" || !url.hostname || url.username || url.password ||
       /[\s\u0000-\u001f\\]/.test(r.source) || !Object.hasOwn(categories, r.category) ||
       !["id","publishedAt","title","summary"].every(k => typeof r[k] === "string" && r[k].trim()))
     throw Error("Invalid report");
   return '<article><h3>'+escape(r.title)+'</h3><p>'+escape(categories[r.category][lang==="ru"?0:1])+' · '+escape(r.publishedAt)+'</p><p>'+escape(r.summary)+'</p><a href="'+escape(url.href)+'">'+(lang==="ru"?"Источник":"Source")+'</a></article>';
 }).join("");
 const empty = lang==="ru"?"Проверенных сводных отчётов пока нет.":"No verified aggregate reports have been published.";
 const block = '<section id="reports"><h2>'+(lang==="ru"?"Публичные отчёты":"Public reports")+'</h2>'+(entries || '<p>'+empty+'</p>')+'<a href="/transparency/reports.json">JSON</a></section>';
 page = page.replace(/<section id="reports">[\s\S]*?<\/section>/g, '');
 page = page.replace('</main>',block+'</main>');
 fs.writeFileSync(file,page);
}
