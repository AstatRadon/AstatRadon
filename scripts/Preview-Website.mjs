import { createServer } from 'node:http';
import { readFile, stat } from 'node:fs/promises';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(process.argv[2] ?? 'sites/astatradon/src');
const port = Number(process.argv[3] ?? '8098');
const contentTypes = new Map([
  ['.html', 'text/html; charset=utf-8'], ['.css', 'text/css; charset=utf-8'],
  ['.js', 'text/javascript; charset=utf-8'], ['.svg', 'image/svg+xml'],
  ['.json', 'application/json; charset=utf-8'], ['.png', 'image/png'],
]);

createServer(async (request, response) => {
  try {
    const pathname = decodeURIComponent(new URL(request.url ?? '/', 'http://localhost').pathname);
    const relative = path.normalize(pathname).replace(/^([/\\])+/, '');
    let target = path.resolve(root, relative || 'index.html');
    if (target !== root && !target.startsWith(root + path.sep)) {
      response.writeHead(400).end('Bad path');
      return;
    }
    try { if ((await stat(target)).isDirectory()) target = path.join(target, 'index.html'); }
    catch { /* The read below produces a uniform not-found response. */ }
    const body = await readFile(target);
    response.writeHead(200, { 'Content-Type': contentTypes.get(path.extname(target)) ?? 'application/octet-stream', 'X-Content-Type-Options': 'nosniff', 'Cache-Control': 'no-store' });
    response.end(request.method === 'HEAD' ? undefined : body);
  } catch {
    response.writeHead(404, { 'Content-Type': 'text/plain; charset=utf-8' }).end('Not found');
  }
}).listen(port, '127.0.0.1', () => process.stdout.write(`Website preview on http://127.0.0.1:${port}/\n`));
