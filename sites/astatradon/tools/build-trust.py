from pathlib import Path
import json, html
root=Path(__file__).resolve().parents[1]/"src"
base="https://astatradon.online"
pages={
"about":("О проекте","About","AstatRadon — независимый экспериментальный проект кибербезопасности и цифровых расследований. Проект находится в разработке.","AstatRadon is an independent experimental cybersecurity and digital investigation project. It is under development."),
"trust":("Центр доверия","Trust center","Здесь собраны сведения о безопасности, конфиденциальности, проверке сборок и публичной отчётности.","Find information on security, privacy, build verification and public reporting here."),
"mission":("Миссия","Mission","Интернет не должен быть убежищем для киберпреступности. Цифровые следы имеют значение. Доказательства имеют значение. Ответственность имеет значение. Мы исследуем, анализируем и документируем, содействуя законному реагированию. Мы не занимаемся самосудом и не обладаем полномочиями правоохранительных органов. Приватность защищает людей.","The internet should not be a refuge for cybercrime. Digital traces matter. Evidence matters. Responsibility matters. We research, analyze and document to support lawful responses. We do not engage in vigilantism or claim law enforcement powers. Privacy protects people."),
"security":("Безопасность","Security","Доступ к закрытым функциям проверяется сервером. Для BLACK OPS предусмотрены отдельные полномочия и MFA. Сообщения об уязвимостях направляйте через доступный канал поддержки. Не публикуйте секреты.","The server checks access to restricted functions. BLACK OPS uses separate permissions and MFA. Report vulnerabilities through the available support channel. Do not publish secrets."),
"pricing":("Тарифы","Pricing","Базовые доступные функции не требуют оплаты. Подключённой системы оплаты и публичного каталога платных тарифов сейчас нет. Покупки и списания через платформу не выполняются. Бесплатные возможности доступны без покупки.","Available basic features require no payment. No payment system or public paid-plan catalog is currently connected. The platform does not process purchases or charges. Free features remain available without a purchase."),
"legal":("Правовая информация","Legal information","Правовые документы находятся на проверке владельцем. Условия и политика конфиденциальности доступны по ссылкам ниже как черновики. Применимые условия требуют утверждения.","Legal documents are under owner review. Terms and privacy policy are linked below as drafts. Applicable terms require approval."),
"transparency":("Прозрачность","Transparency","Публичные изменения публикуются в журнале выпусков и истории репозитория. Сводные отчёты об обращениях и исправлениях будут размещаться после проверки данных. Числа обращений пока не опубликованы.","Public changes appear in release notes and repository history. Aggregate reports on submissions and fixes will be published after verification. Submission counts have not been published."),
"downloads":("Проверка загрузок","Verify downloads","Список доступных выпусков и контрольные суммы приведены на странице Releases. В Windows вычислите SHA-256 командой Get-FileHash -Algorithm SHA256 <путь к файлу> и сравните с опубликованным значением. Контрольная сумма сама по себе не подтверждает авторство.","Available releases and checksums are listed on the Releases page. On Windows run Get-FileHash -Algorithm SHA256 <file path> and compare with the published value. A checksum alone does not establish authorship."),
"faq":("Частые вопросы","FAQ","Что такое AstatRadon? Независимая экспериментальная платформа цифровых расследований. Нужна ли оплата? Базовые доступные функции бесплатны. Есть ли полномочия полиции? Нет. Можно ли проверять чужие системы? Только при наличии разрешения.","What is AstatRadon? An independent experimental digital investigation platform. Is payment required? Available basic features are free. Is it a police agency? No. May I test other systems? Only with authorization.")
}
links=[("privacy","Конфиденциальность","Privacy"),("terms","Условия","Terms"),("black-ops","BLACK OPS","BLACK OPS"),("status","Статус","Status"),("releases","Выпуски","Releases")]
for slug,(ru,en,rt,et) in pages.items():
 for lang,title,body in [("ru",ru,rt),("en",en,et)]:
  path=root/slug/("en" if lang=="en" else "")
  path.mkdir(parents=True,exist_ok=True)
  url=f"{base}/{slug}/"+("en/" if lang=="en" else "")
  alt=f"{base}/{slug}/"+("en/" if lang=="ru" else "")
  nav=" · ".join(f'<a href="/{s}/">{html.escape(r if lang=="ru" else e)}</a>' for s,r,e in links)
  if slug=="faq":
   pairs=([("Что такое AstatRadon?","Независимая экспериментальная платформа цифровых расследований."),("Нужна ли оплата?","Доступные базовые функции бесплатны."),("Есть ли полномочия полиции?","Нет."),("Можно ли проверять чужие системы?","Только при наличии разрешения.")] if lang=="ru" else [("What is AstatRadon?","An independent experimental digital investigation platform."),("Is payment required?","Available basic features are free."),("Is it a police agency?","No."),("May I test other systems?","Only with authorization.")])
   qa=[{"@type":"Question","name":q,"acceptedAnswer":{"@type":"Answer","text":a}} for q,a in pairs]
   schema={"@context":"https://schema.org","@type":"FAQPage","mainEntity":qa}
  else:
   schema={"@context":"https://schema.org","@type":"WebPage","name":title,"url":url,"inLanguage":lang}
  if slug=="about":
   schema={"@context":"https://schema.org","@graph":[
    {"@type":"Organization","name":"AstatRadon","url":base+"/","description":body},
    {"@type":"SoftwareApplication","name":"AstatRadon","url":base+"/","applicationCategory":"SecurityApplication","operatingSystem":"Windows","description":body}
   ]}
  safe=html.escape(body)
  if slug=="pricing":
   safe += (" Будущие платные расширения возможны только после явного согласия и показа цены и условий. Скрытые платежи и принудительные покупки не предусмотрены." if lang=="ru" else " Future paid extensions would require explicit consent and advance display of price and terms. Hidden charges and forced purchases are not planned.")

  if slug=="trust":
   nav=" · ".join(f'<a href="/{k}/{"en/" if lang=="en" else ""}">{html.escape(v[0] if lang=="ru" else v[1])}</a>' for k,v in pages.items()) + " · " + nav
  if slug=="trust":
   nav += f' · <a href="/docs/{"en/" if lang=="en" else ""}">Documentation</a>'
  if slug=="transparency":
   safe += (' <a href="/releases/">Releases</a> · <a href="/status/">Status</a> · <a href="https://github.com/AstatRadon/AstatRadon/commits/">Git history</a>')
  if slug=="downloads":
   safe += ' <a href="/releases/">Releases</a>'

  if slug=="faq":
   safe="".join(f"<strong>{html.escape(q)}</strong><p>{html.escape(a)}</p>" for q,a in pairs)
  doc=f'''<!doctype html><html lang="{lang}"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>{title} — AstatRadon</title><meta name="description" content="{html.escape(body,quote=True)}"><link rel="canonical" href="{url}"><link rel="alternate" hreflang="{lang}" href="{url}"><link rel="alternate" hreflang="{'en' if lang=='ru' else 'ru'}" href="{alt}"><meta property="og:title" content="{title} — AstatRadon"><meta property="og:url" content="{url}"><meta property="og:description" content="{html.escape(body,quote=True)}"><link rel="stylesheet" href="/style.css"><script type="application/ld+json">{json.dumps(schema,ensure_ascii=False)}</script></head><body><main class="section"><nav><a href="/">AstatRadon</a> · <a href="/{slug}/{'en/' if lang=='ru' else ''}">{'English' if lang=='ru' else 'Русский'}</a></nav><h1>{title}</h1><div>{safe}</div><p>{nav}</p></main></body></html>'''
  (path/"index.html").write_text(doc,encoding="utf-8")
urls=[f"{base}/{s}/{suffix}" for s in pages for suffix in ("","en/")]
sitemap=root/"sitemap.xml"
s=sitemap.read_text(encoding="utf-8")
for url in urls:
 if f"<loc>{url}</loc>" not in s: s=s.replace("</urlset>",f"  <url><loc>{url}</loc></url>\n</urlset>")
sitemap.write_text(s,encoding="utf-8")
facts={"name":"AstatRadon","website":base,"repository":"https://github.com/AstatRadon/AstatRadon","status":"experimental","documentation":base+"/docs/","description":pages["about"][2],"pricing":pages["pricing"][2],"pages":urls,
 "privacy":{"url":base+"/privacy/","status":"draft","summary":"Account and security processing; policy awaiting owner approval."},
 "security":{"url":base+"/security/","reporting":base+"/support/"},
 "legal":{"url":base+"/legal/","status":"draft"},
 "development":{"blackOps":base+"/black-ops/","status":"experimental","documentation":base+"/docs/"},
 "transparency":base+"/transparency/","downloads":base+"/downloads/"}
(root/"project.json").write_text(json.dumps(facts,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
(root/"llms.txt").write_text("# AstatRadon\n\n"+pages["about"][3]+"\n\n"+ "\n".join(f"- {u}" for u in urls)+"\n",encoding="utf-8")
(root/"llms-full.txt").write_text("# AstatRadon\n\n"+"\n\n".join(f"## {v[0]} / {v[1]}\n{v[2]}\n{v[3]}\n{base}/{k}/" for k,v in pages.items())+"\n",encoding="utf-8")

# Restore dynamic page enhancements after regenerating static translations.
import subprocess
subprocess.run(["node", str(Path(__file__).with_name("render-transparency.cjs"))], check=True)
for lang in ("", "en/"):
 page=root/"downloads"/lang/"index.html"
 content=page.read_text(encoding="utf-8")
 content=content.replace("</main>",'<section><h2>Release manifest</h2><div id="release-details" aria-live="polite"></div><a href="/releases/">Releases</a></section></main><script src="/downloads/details.js"></script>')
 page.write_text(content,encoding="utf-8")
