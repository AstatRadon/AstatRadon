const output = document.querySelector("#release-details");
async function showRelease() {
 try {
  const response = await fetch("/download/release.json", {cache:"no-store"});
  if (!response.ok) throw Error();
  const r = await response.json();
  if (typeof r.version !== "string" || !/^[0-9A-Za-z.+-]+$/.test(r.version) ||
      !Number.isSafeInteger(r.size) || r.size <= 0 || !/^[a-f0-9]{64}$/i.test(r.sha256)) throw Error();
  const fields = [["Version",r.version],["Bytes",r.size.toLocaleString(document.documentElement.lang)],["SHA-256",r.sha256]];
  output.replaceChildren();
  for (const [label,value] of fields) {
   const row = document.createElement("p");
   row.textContent = label + " · " + value;
   output.append(row);
  }
 } catch {
  output.textContent = document.documentElement.lang === "ru" ? "Манифест выпуска недоступен." : "Release manifest unavailable.";
 }
}
showRelease();
