#!/usr/bin/env node
// Convert Natural Earth 1:110m Admin-0 country polygons to a compact SVG.
import fs from 'node:fs';
import path from 'node:path';

const [input, dbfPath, output, labelsPath] = process.argv.slice(2);
if (!input || !dbfPath || !output || !labelsPath) throw new Error('Usage: node build-world-map.mjs <countries.shp> <countries.dbf> <output.svg> <country-labels.json>');
const WIDTH = 1200;
const HEIGHT = 560;
const data = fs.readFileSync(input);

function project(lon, lat) {
  return [((lon + 180) / 360) * WIDTH, ((90 - Math.max(-84, Math.min(84, lat))) / 168) * HEIGHT];
}

const paths = [];
let offset = 100;
while (offset + 8 <= data.length) {
  const contentLength = data.readInt32BE(offset + 4) * 2;
  const end = offset + 8 + contentLength;
  if (end > data.length) throw new Error('Truncated shapefile record');
  const content = data.subarray(offset + 8, end);
  offset = end;
  if (content.length < 44) continue;
  const shapeType = content.readInt32LE(0);
  if (shapeType === 0) continue;
  if (shapeType !== 5) throw new Error(`Unexpected polygon shape type: ${shapeType}`);
  const partCount = content.readInt32LE(36);
  const pointCount = content.readInt32LE(40);
  if (pointCount < 1 || pointCount > 250000 || partCount < 1 || partCount > pointCount) throw new Error('Invalid polygon record size');
  const partsOffset = 44;
  const parts = Array.from({ length: partCount }, (_, i) => content.readInt32LE(partsOffset + i * 4));
  const pointsOffset = partsOffset + partCount * 4;
  if (pointsOffset + pointCount * 16 > content.length) throw new Error('Truncated polygon point data');
  const points = Array.from({ length: pointCount }, (_, i) => [content.readDoubleLE(pointsOffset + i * 16), content.readDoubleLE(pointsOffset + i * 16 + 8)]);
  const rings = [];
  for (let i = 0; i < parts.length; i++) {
    const first = parts[i];
    const last = parts[i + 1] ?? pointCount;
    if (last - first < 3) continue;
    const projected = points.slice(first, last).map(([lon, lat]) => project(lon, lat));
    rings.push(`M${projected[0][0].toFixed(1)},${projected[0][1].toFixed(1)}${projected.slice(1).map(([x, y]) => `L${x.toFixed(1)},${y.toFixed(1)}`).join('')}Z`);
  }
  if (rings.length) paths.push(rings.join(''));
}

if (!paths.length) throw new Error('No country polygons found');
const polygonMarkup = paths.map((d) => `<path d="${d}"/>`).join('\n');
const svg = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${WIDTH} ${HEIGHT}" role="img" aria-labelledby="title desc">
<title id="title">World country outlines</title>
<desc id="desc">Schematic equirectangular map generated from Natural Earth Admin-0 country boundaries, 1:110m scale.</desc>
<rect width="${WIDTH}" height="${HEIGHT}" fill="#0b1017"/>
<g stroke="#202c38" stroke-width="1" opacity=".58"><path d="M0 93H${WIDTH}M0 187H${WIDTH}M0 280H${WIDTH}M0 373H${WIDTH}M0 467H${WIDTH}"/><path d="M200 0V${HEIGHT}M400 0V${HEIGHT}M600 0V${HEIGHT}M800 0V${HEIGHT}M1000 0V${HEIGHT}"/></g>
<g fill="#14222b" stroke="#435462" stroke-width="1.15" stroke-linejoin="round" fill-rule="evenodd">${polygonMarkup}</g>
</svg>`;
fs.mkdirSync(path.dirname(output), { recursive: true });
fs.writeFileSync(output, svg, 'utf8');

// Use Natural Earth's label points to place country-level registry markers.
// These are cartographic country label points, never claims about host or actor location.
const dbf = fs.readFileSync(dbfPath);
const rowCount = dbf.readUInt32LE(4);
const headerLength = dbf.readUInt16LE(8);
const recordLength = dbf.readUInt16LE(10);
const fields = [];
for (let position = 32; position < headerLength - 1 && dbf[position] !== 0x0d; position += 32) {
  const name = dbf.subarray(position, position + 11).toString('ascii').replace(/\0.*$/, '').trim();
  fields.push({ name, length: dbf[position + 16] });
}
const required = ['ISO_A2_EH', 'NAME_EN', 'LABEL_X', 'LABEL_Y'];
if (required.some((name) => !fields.some((field) => field.name === name))) throw new Error('Natural Earth DBF is missing the country label fields');
const offsets = new Map();
let fieldOffset = 1;
for (const field of fields) { offsets.set(field.name, { offset: fieldOffset, length: field.length }); fieldOffset += field.length; }
const labelRows = [];
for (let row = 0; row < rowCount; row++) {
  const start = headerLength + row * recordLength;
  if (dbf[start] === 0x2a) continue;
  const value = (name) => { const field = offsets.get(name); return dbf.subarray(start + field.offset, start + field.offset + field.length).toString('ascii').replace(/\0/g, '').trim(); };
  const code = value('ISO_A2_EH');
  const longitude = Number(value('LABEL_X'));
  const latitude = Number(value('LABEL_Y'));
  if (!/^[A-Z]{2}$/.test(code) || !Number.isFinite(longitude) || longitude < -180 || longitude > 180 || !Number.isFinite(latitude) || latitude < -90 || latitude > 90) continue;
  labelRows.push({ code, name: value('NAME_EN'), longitude, latitude });
}
if (!labelRows.length) throw new Error('Natural Earth country label points were not found');
fs.mkdirSync(path.dirname(labelsPath), { recursive: true });
fs.writeFileSync(labelsPath, `${JSON.stringify({ source: 'Natural Earth Admin-0 Countries 1:110m v5.1.1', points: labelRows }, null, 2)}\n`, 'utf8');
process.stdout.write(`Wrote ${paths.length} country polygon groups and ${labelRows.length} label points\n`);
