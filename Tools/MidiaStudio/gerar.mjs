// Gera composições e animações a partir do kit exportado pelo MidiaStudio (C#).
//   node Tools/MidiaStudio/gerar.mjs <pasta do kit> <pasta de saída> <pedidos.json>
// pedidos (ver docs/divulgacao/midia/README.md):
//   {tipo:"imagem", arquivo, estilo:"A|B|C", car, [rival], [cena], W, H}       composição
//   {tipo:"imagem", arquivo, cena, ponto, W, H}                                cenário limpo
//   {tipo:"video", arquivo, estilo:"A|B|C", [roteiro:"largada"|"desfile"|"posto"], car, rival | carros:[...], [cena], W, H, [crf], [em:[segundos]]}
// "em" num vídeo grava só esses instantes em PNG (para conferir sem codificar).
import http from 'node:http'; import fs from 'node:fs'; import path from 'node:path'; import { spawn } from 'node:child_process'; import { createRequire } from 'node:module';
const { chromium } = createRequire(import.meta.url)('playwright');
const [kit, saida, pedidos] = process.argv.slice(2), aqui = path.dirname(new URL(import.meta.url).pathname), raiz = path.resolve(aqui, '../..');
const pastas = { kit: path.resolve(kit), fontes: raiz + '/Assets/_RachaBrasil/Resources/Fonts', divulgacao: raiz + '/docs/divulgacao', web: aqui + '/web' };
const tipos = { '.html': 'text/html', '.js': 'text/javascript', '.json': 'application/json', '.png': 'image/png' };
const srv = http.createServer((q, r) => { const [, p, ...f] = decodeURIComponent(q.url.split('?')[0]).split('/'); const base = pastas[p], arq = base && path.join(base, ...f); if (!arq || !arq.startsWith(base) || !fs.existsSync(arq)) { r.writeHead(404); return r.end(); } r.writeHead(200, { 'content-type': tipos[path.extname(arq)] || 'application/octet-stream' }); fs.createReadStream(arq).pipe(r); }).listen(0, '127.0.0.1');
await new Promise(r => srv.once('listening', r));
const FPS = 60, lista = JSON.parse(fs.readFileSync(pedidos)), nav = await chromium.launch(); let falhas = 0;
async function faz(p) {
  const pag = await nav.newPage(); pag.on('pageerror', e => { console.error(p.arquivo, e.message); falhas++; });
  await pag.goto(`http://127.0.0.1:${srv.address().port}/web/index.html`); const arq = path.join(saida, p.arquivo); fs.mkdirSync(path.dirname(arq), { recursive: true }); const ini = Date.now();
  if (p.tipo === 'imagem') fs.writeFileSync(arq, Buffer.from(await pag.evaluate(o => compo(o), p), 'base64'));
  else {
    const total = await pag.evaluate(o => prepara(o), p), n = Math.round(total * FPS);
    if (p.em) { let i = 0; // pula direto para cada instante; os 8 quadros antes dele acertam a plateia
      for (const alvo of p.em.map(x => Math.round(x * FPS))) { const pulo = Math.max(0, alvo - 8 - i); await pag.evaluate(([n, dt]) => pula(n, dt), [pulo, 1 / FPS]); i += pulo; let d; for (; i < alvo; i++) d = await pag.evaluate(dt => quadro(dt), 1 / FPS); fs.writeFileSync(arq.replace(/\.mp4$/, `_${(alvo / FPS).toFixed(1)}s.jpg`), Buffer.from(d, 'base64')); } }
    else {
      const ff = spawn('ffmpeg', ['-y', '-loglevel', 'error', '-f', 'image2pipe', '-c:v', 'mjpeg', '-framerate', FPS, '-i', '-', '-vf', 'scale=out_color_matrix=bt709:out_range=tv,format=yuv420p', '-c:v', 'libx264', '-preset', 'medium', '-crf', p.crf || 21, '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'bt709', '-movflags', '+faststart', '-metadata', 'title=Racha Brasil - animação de divulgação', '-metadata', 'comment=Animação de divulgação feita com a arte do jogo. Não é gravação do jogo.', arq], { stdio: ['pipe', 'inherit', 'inherit'] });
      const fim = new Promise((r, x) => ff.on('close', c => c ? x(new Error('ffmpeg ' + c)) : r()));
      for (let i = 0; i < n; i++) if (!ff.stdin.write(Buffer.from(await pag.evaluate(dt => quadro(dt), 1 / FPS), 'base64'))) await new Promise(r => ff.stdin.once('drain', r));
      ff.stdin.end(); await fim;
    }
  }
  await pag.close(); console.log(p.arquivo, ((Date.now() - ini) / 1000).toFixed(1) + 's');
}
const fila = [...lista]; await Promise.all(Array.from({ length: Math.min(4, fila.length) }, async () => { while (fila.length) { const p = fila.shift(); try { await faz(p); } catch (e) { falhas++; console.error(p.arquivo, e.message); } } }));
await nav.close(); srv.close(); process.exit(falhas ? 1 : 0);
