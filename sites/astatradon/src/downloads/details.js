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
  // Only display catalog details for the exact archive described by the manifest.
  try {
   const catalogResponse = await fetch("/api/releases", {cache:"no-store"});
   if (!catalogResponse.ok) throw Error();
   const catalog = await catalogResponse.json();
   if (!Array.isArray(catalog)) throw Error();
   const release = catalog.find(item => item && item.version === r.version &&
    typeof item.sha256 === "string" && item.sha256.toLowerCase() === r.sha256.toLowerCase() &&
    item.sizeBytes === r.size);
   if (release) {
    const ru = document.documentElement.lang === "ru";
    for (const [label, value] of [
     [ru ? "Канал" : "Channel", release.channel],
     [ru ? "Дата выпуска" : "Published", release.publishedAt],
     [ru ? "Системные требования" : "Requirements", release.minOs],
     [ru ? "Изменения" : "Release notes", release.notes]
    ]) {
     if (typeof value !== "string" || !value.trim()) continue;
     const row = document.createElement("p");
     row.textContent = label + " - " + value;
     output.append(row);
    }
   }
  } catch {
   // The manifest remains usable when the optional catalog is unavailable.
  }
  if (r.sbom === "dependency-sbom.spdx.json" && /^[a-f0-9]{64}$/i.test(r.sbomSha256)) {
   const link = document.createElement("a");
   link.href = "/download/dependency-sbom.spdx.json";
   link.textContent = document.documentElement.lang === "ru" ? "Список компонентов (SPDX)" : "Component inventory (SPDX)";
   output.append(link);
   const hash = document.createElement("p");
   hash.textContent = "SBOM SHA-256 - " + r.sbomSha256;
   output.append(hash);
  }
 } catch {
  output.textContent = document.documentElement.lang === "ru" ? "Манифест выпуска недоступен." : "Release manifest unavailable.";
 }
}
showRelease();
