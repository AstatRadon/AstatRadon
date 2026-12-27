import json
from pathlib import Path
from html.parser import HTMLParser
import xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]/"src"
class Page(HTMLParser):
 def __init__(self): super().__init__();self.canonical=[];self.lang=[];self.schemas=[];self.script=False
 def handle_starttag(self,tag,attrs):
  a=dict(attrs)
  if tag=="link" and a.get("rel")=="canonical": self.canonical.append(a.get("href"))
  if tag=="link" and a.get("rel")=="alternate": self.lang.append(a.get("hreflang"))
  if tag=="script" and a.get("type")=="application/ld+json": self.script=True
 def handle_data(self,data):
  if self.script: self.schemas.append(json.loads(data))
 def handle_endtag(self,tag):
  if tag=="script": self.script=False
sitemap=ET.parse(root/"sitemap.xml")
urls={e.text for e in sitemap.iter() if e.tag.endswith("}loc")}
for slug in ["about","trust","mission","privacy","security","pricing","legal","transparency","downloads","black-ops","faq","status"]:
 for lang in ["","en/"]:
  path=root/slug/lang/"index.html";p=Page();p.feed(path.read_text(encoding="utf-8"))
  url=f"https://astatradon.online/{slug}/{lang}"
  assert p.canonical==[url] and {"ru","en"} <= set(p.lang) and url in urls,url
  if slug not in {"privacy","status"}: assert p.schemas,url
  if slug=="faq": assert len(p.schemas[0]["mainEntity"])==4
print("24 public trust pages and sitemap verified")

for lang in ("","en/"):
 p=Page()
 p.feed((root/"about"/lang/"index.html").read_text(encoding="utf-8"))
 types={item["@type"] for schema in p.schemas for item in schema.get("@graph",[])}
 assert {"Organization","SoftwareApplication"} <= types
facts=json.loads((root/"project.json").read_text(encoding="utf-8"))
assert facts["privacy"]["status"]=="draft" and facts["legal"]["status"]=="draft"
assert facts["development"]["blackOps"]=="https://astatradon.online/black-ops/"
assert facts["security"]["reporting"].startswith("https://astatradon.online/")
print("Project facts and bilingual organization/application metadata verified")

for lang in ("", "en/"):
 privacy=(root/"privacy"/lang/"index.html").read_text(encoding="utf-8-sig")
 assert "2026-12-14-draft-1" in privacy
 for period in ("180", "90"): assert period in privacy

for lang in ("", "en/"):
 p=Page()
 p.feed((root/"docs"/lang/"index.html").read_text(encoding="utf-8-sig"))
 url="https://astatradon.online/docs/"+lang
 assert p.canonical==[url] and {"ru","en"} <= set(p.lang) and url in urls
assert facts["documentation"]=="https://astatradon.online/docs/"
print("Bilingual technical documentation verified")

for slug in ("terms","privacy"):
 for lang in ("","en/"):
  p=Page()
  p.feed((root/slug/lang/"index.html").read_text(encoding="utf-8-sig"))
  assert p.canonical==["https://astatradon.online/"+slug+"/"+lang] and {"ru","en"} <= set(p.lang)
print("Bilingual legal navigation verified")
