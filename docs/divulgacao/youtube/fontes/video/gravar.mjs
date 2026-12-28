// Grava trailer e vinhetas, um processo por cena, e junta tudo com o som feito por som.py.
//   node gravar.mjs <kit do MidiaStudio> <pasta de dados> <peça> <L>x<A> <saida.mp4> [som.wav]
//   node gravar.mjs <kit> <dados> <peça> <L>x<A> <pasta> --prova 0.5,3.2,...   (só quadros em JPEG)
import http from 'node:http'; import fs from 'node:fs'; import path from 'node:path'; import { spawn } from 'node:child_process'; import { createRequire } from 'node:module';
const { chromium } = createRequire(import.meta.url)('playwright');
const [kit, dados, peca, tam, saida, som, tempos] = process.argv.slice(2), [W, H] = tam.split('x').map(Number), prova = som === '--prova', FPS = 60;
const aqui = path.dirname(new URL(import.meta.url).pathname), raiz = path.resolve(aqui, '../../../../..');
const P = { kit: path.resolve(kit), dados: path.resolve(dados), arte: path.resolve(aqui, '../arte'), fontes: raiz + '/Assets/_RachaBrasil/Resources/Fonts', divulgacao: raiz + '/docs/divulgacao', video: aqui };
const tipos = { '.html': 'text/html', '.js': 'text/javascript', '.json': 'application/json', '.png': 'image/png' };
const srv = http.createServer((q, r) => { const [, p, ...f] = decodeURIComponent(q.url.split('?')[0]).split('/'), base = P[p], a = base && path.join(base, ...f); if (!a || !a.startsWith(base) || !fs.existsSync(a)) { r.writeHead(404); return r.end(); } r.writeHead(200, { 'content-type': tipos[path.extname(a)] || 'application/octet-stream' }); fs.createReadStream(a).pipe(r); }).listen(0, '127.0.0.1');
await new Promise(r => srv.once('listening', r));
const nav = await chromium.launch(); let falhas = 0;
const nova = async () => { const p = await nav.newPage(); p.on('pageerror', e => { console.error('ERRO', e.message); falhas++; }); await p.goto(`http://127.0.0.1:${srv.address().port}/video/index.html`); return p; };
const ff = (args, stdin) => { const p = spawn('ffmpeg', ['-y', '-loglevel', 'error', ...args], { stdio: [stdin ? 'pipe' : 'ignore', 'inherit', 'inherit'] }); p.fim = new Promise((r, x) => p.on('close', c => c ? x(new Error('ffmpeg ' + c)) : r())); return p; };
const p0 = await nova(), marcos = await p0.evaluate(p => inicios(p), peca); await p0.close();
const total = Math.round(marcos.at(-1)[1] * FPS), lim = marcos.map(m => m.map(x => Math.round(x * FPS)));
if (prova) {
  fs.mkdirSync(saida, { recursive: true });
  await Promise.all(marcos.map(async (_, i) => { const meus = tempos.split(',').map(Number).map(t => Math.min(total - 1, Math.round(t * FPS))).filter(q => q >= lim[i][0] && q < lim[i][1]).sort((a, b) => a - b); if (!meus.length) return;
    const p = await nova(); await p.evaluate(([a, i, W, H]) => abre(a, i, W, H), [peca, i, W, H]); let n = 0; for (const q of meus) { const k = q - lim[i][0] + 1 - n; const d = await p.evaluate(([k, dt]) => quadros(k, dt), [k, 1 / FPS]); n += k; fs.writeFileSync(`${saida}/${peca}_${H > W ? 'v' : 'h'}_${(q / FPS).toFixed(2).padStart(5, '0')}.jpg`, Buffer.from(d, 'base64')); } }));
} else {
  const tmp = fs.mkdtempSync(path.join(path.dirname(path.resolve(saida)), '.partes-')), fila = [];
  // cena longa vira dois pedaços só quando não carrega estado de quadro a quadro
  lim.forEach(([a, b], i) => fila.push({ i, n: b - a })); const ordem = [...fila].sort((x, y) => y.n - x.n);
  await Promise.all(Array.from({ length: 4 }, async () => { while (ordem.length) { const c = ordem.shift(), p = await nova(); await p.evaluate(([a, i, W, H]) => abre(a, i, W, H), [peca, c.i, W, H]);
    const f = ff(['-f', 'image2pipe', '-c:v', 'mjpeg', '-framerate', String(FPS), '-i', '-', '-vf', 'scale=out_color_matrix=bt709:out_range=tv,format=yuv420p', '-c:v', 'libx264', '-preset', 'medium', '-crf', process.env.CRF || '20', '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'bt709', `${tmp}/${c.i}.mp4`], true);
    for (let k = 0; k < c.n; k++) if (!f.stdin.write(Buffer.from(await p.evaluate(dt => quadros(1, dt), 1 / FPS), 'base64'))) await new Promise(r => f.stdin.once('drain', r));
    f.stdin.end(); await f.fim; await p.close(); } }));
  fs.writeFileSync(tmp + '/l.txt', fila.map(c => `file '${c.i}.mp4'`).join('\n'));
  await ff(['-f', 'concat', '-i', tmp + '/l.txt', ...(som ? ['-i', som, '-c:a', 'aac', '-b:a', '192k', '-shortest'] : []), '-c:v', 'copy', '-movflags', '+faststart', '-metadata', 'title=Racha Brasil - ' + peca, '-metadata', 'comment=Animação de divulgação feita com a arte do jogo. Não é gravação do jogo.', saida]).fim;
  fs.rmSync(tmp, { recursive: true });
}
await nav.close(); srv.close(); console.log(peca, tam, (total / FPS).toFixed(2) + ' s', falhas ? 'COM ERROS' : 'ok'); process.exit(falhas ? 1 : 0);
