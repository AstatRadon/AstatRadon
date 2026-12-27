import json
from pathlib import Path
from html.parser import HTMLParser
import xml.etree.ElementTree as ET
import sys
class Page(HTMLParser):
 def __init__(self): super().__init__();self.canonical=[];self.alternates={};self.links=[]
 def handle_starttag(self,tag,attrs):
  a=dict(attrs)
  if tag=="link" and a.get("rel")=="canonical":self.canonical.append(a.get("href"))
  if tag=="link" and a.get("rel")=="alternate":self.alternates[a.get("hreflang")]=a.get("href")
  if tag=="a":self.links.append(a.get("href",""))
def verify(root):
 base="https://astatradon.online"
 sitemap={e.text for e in ET.parse(root/"sitemap.xml").iter() if e.tag.endswith("}loc")}
 for slug in ("about","trust","mission","privacy","security","pricing","legal","transparency","downloads","black-ops","faq","status"):
  for lang in ("","en/"):
   rel=f"/{slug}/{lang}";p=Page();p.feed((root/slug/lang/"index.html").read_text(encoding="utf-8-sig"))
   url=base+rel
   if p.canonical!=[url] or url not in sitemap:raise ValueError(f"Missing canonical or sitemap: {rel}")
   if p.alternates.get("ru")!=f"{base}/{slug}/" or p.alternates.get("en")!=f"{base}/{slug}/en/":raise ValueError(f"Invalid language links: {rel}")
 for name in ("llms.txt","llms-full.txt","project.json","transparency/reports.json","robots.txt"):
  if not (root/name).is_file():raise ValueError(f"Missing {name}")
 json.loads((root/"project.json").read_text(encoding="utf-8-sig"))
 return 22
if __name__=="__main__":
 print("Verified public pages:",verify(Path(sys.argv[1]) if len(sys.argv)>1 else Path(__file__).resolve().parents[1]/"src"))
