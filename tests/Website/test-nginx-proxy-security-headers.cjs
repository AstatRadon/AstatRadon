const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const config = fs.readFileSync(path.resolve(__dirname, '../../docs/nginx/astatradon-security-headers.conf'), 'utf8');
const expectedHidden = [
  'Cache-Control',
  'Strict-Transport-Security',
  'X-Content-Type-Options',
  'X-Frame-Options',
  'Referrer-Policy',
  'Permissions-Policy',
  'Content-Security-Policy',
];
const hidden = [...config.matchAll(/^\s*proxy_hide_header\s+([^;]+);/gm)].map((match) => match[1]);
const added = [...config.matchAll(/^\s*add_header\s+([^\s]+)\s+/gm)].map((match) => match[1]);

assert.deepEqual(hidden, expectedHidden, 'all upstream copies of public/cache headers must be hidden once');
assert.deepEqual(added, expectedHidden.slice(1), 'Nginx must emit one authoritative copy of each security header');
assert.match(config, /Include only inside API proxy locations[\s\S]*proxy_hide_header Cache-Control/,
  'the snippet must document proxy scope and cache-header requirements');
assert.match(config, /add_header Content-Security-Policy .*frame-ancestors 'none'.*upgrade-insecure-requests/,
  'the authoritative policy must retain the current restrictive directives');

function locationsWithProxy(content) {
  const locations = [];
  let current = null;
  let depth = 0;
  for (const line of content.split(/\r?\n/)) {
    if (current === null && /^\s*location\b.*\{\s*$/.test(line)) current = [];
    if (current !== null) {
      current.push(line);
      for (const character of line) {
        if (character === '{') depth++;
        if (character === '}') depth--;
      }
      if (depth === 0) {
        const block = current.join('\n');
        if (/\bproxy_pass\b/.test(block)) locations.push(block);
        current = null;
      }
    }
  }
  assert.equal(current, null, 'all Nginx locations must have balanced braces');
  return locations;
}

const proxyConfigs = [
  path.resolve(__dirname, '../../docs/nginx/astatradon.online.conf'),
  path.resolve(__dirname, '../../docs/nginx/astatradon-api-routes.conf'),
];
let proxyLocationCount = 0;
for (const file of proxyConfigs) {
  const locations = locationsWithProxy(fs.readFileSync(file, 'utf8'));
  assert.ok(locations.length > 0, `${path.basename(file)} must describe API proxy locations`);
  for (const location of locations) {
    proxyLocationCount++;
    assert.match(location, /include\s+\/etc\/nginx\/snippets\/astatradon-security-headers\.conf;/,
      `${path.basename(file)} proxy locations must use the single-authority security snippet`);
    assert.match(location, /add_header\s+Cache-Control\s+"no-store"\s+always;/,
      `${path.basename(file)} proxy locations must re-add no-store after hiding upstream cache headers`);
  }
}
assert.ok(proxyLocationCount >= 25, `expected coverage for all main API proxy locations; found ${proxyLocationCount}`);
console.log('PASS Nginx proxy header ownership, duplicate suppression, and restrictive CSP');
