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
   row.textContent = label + " Â· " + value;
   output.append(row);
  }
  if (r.sbom === "dependency-sbom.spdx.json" && /^[a-f0-9]{64}$/i.test(r.sbomSha256)) {
   const link = document.createElement("a");
   link.href = "/download/dependency-sbom.spdx.json";
   link.textContent = document.documentElement.lang === "ru" ? "Ñïèñîê êîìïîíåíòîâ (SPDX)" : "Component inventory (SPDX)";
   output.append(link);
   const hash = document.createElement("p");
   hash.textContent = "SBOM SHA-256 · " + r.sbomSha256;
   output.append(hash);
  }
 } catch {
  output.textContent = document.documentElement.lang === "ru" ? "ÐœÐ°Ð½Ð¸Ñ„ÐµÑÑ‚ Ð²Ñ‹Ð¿ÑƒÑÐºÐ° Ð½ÐµÐ´Ð¾ÑÑ‚ÑƒÐ¿ÐµÐ½." : "Release manifest unavailable.";
 }
}
showRelease();
