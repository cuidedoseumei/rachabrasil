// Anima os Reels e desenha os fundos dos stories.
// Uso: node cenas.js <MidiaStudio> <kit> <saída> fundos | node cenas.js ... r1|r2|r3|r4 [segundos,para,conferir]
const http = require('http'), fs = require('fs'), path = require('path'), { spawn } = require('child_process'), { chromium } = require('playwright');
const [midia, kit, saida, que, em] = process.argv.slice(2), FPS = 30;
const pastas = { motor: path.resolve(midia, 'web'), kit: path.resolve(kit), web: path.join(__dirname, 'web'), arte: path.join(__dirname, 'arte'), fontes: path.join(__dirname, 'fontes'), divulgacao: path.join(__dirname, '../..') };
const tipos = { '.html': 'text/html', '.js': 'text/javascript', '.json': 'application/json', '.png': 'image/png' };
const srv = http.createServer((q, r) => {
  const [, p, ...f] = decodeURIComponent(q.url.split('?')[0]).split('/'); let arq = pastas[p] && path.join(pastas[p], ...f);
  if (p === 'fontes' && f[0].endsWith('.ttf')) arq = path.join(__dirname, '../../../../Assets/_RachaBrasil/Resources/Fonts', f[0]);
  if (!arq || !fs.existsSync(arq)) { r.writeHead(404); return r.end(); }
  r.writeHead(200, { 'content-type': tipos[path.extname(arq)] || 'application/octet-stream' }); fs.createReadStream(arq).pipe(r);
}).listen(0, '127.0.0.1', async () => {
  const b = await chromium.launch(); let erro = 0; fs.mkdirSync(saida, { recursive: true });
  const abre = async nome => { const p = await b.newPage(); p.on('pageerror', e => { console.error(nome, e.message); erro = 1; }); await p.goto(`http://127.0.0.1:${srv.address().port}/web/index.html`); return [p, await p.evaluate(n => abre(n), nome)]; };
  if (que === 'fundos') await Promise.all(['s1', 's2', 's3', 's4', 's4b', 's4c', 's5', 's6'].map(async n => { const [p] = await abre(n); fs.writeFileSync(path.join(saida, n + '.png'), Buffer.from(await p.evaluate(() => quadro(0, 'image/png')), 'base64')); }));
  else {
    const [p, dur] = await abre(que), n = Math.round(dur * FPS), ver = em && em.split(',').map(x => Math.round(x * FPS)), ini = Date.now();
    const ff = ver ? null : spawn('ffmpeg', ['-y', '-loglevel', 'error', '-f', 'image2pipe', '-c:v', 'mjpeg', '-framerate', FPS, '-i', '-', '-vf', 'scale=out_color_matrix=bt709:out_range=tv,format=yuv420p', '-c:v', 'libx264', '-preset', 'medium', '-crf', '20', '-maxrate', '9M', '-bufsize', '14M', '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'bt709', path.join(saida, que + '_mudo.mp4')], { stdio: ['pipe', 'inherit', 'inherit'] });
    const fim = ff && new Promise(r => ff.on('close', r));
    for (let i = 0; i < n; i++) {
      if (ver && !ver.some(v => i <= v && i > v - 25)) continue; // confere só o trecho antes de cada quadro pedido
      if (ver && !ver.includes(i)) { await p.evaluate(i => { R.desenha(i / FPS, i); }, i); continue; }
      const d = Buffer.from(await p.evaluate(i => quadro(i), i), 'base64');
      if (ver) fs.writeFileSync(path.join(saida, `${que}_${(i / FPS).toFixed(1).padStart(4, '0')}.jpg`), d); else if (!ff.stdin.write(d)) await new Promise(r => ff.stdin.once('drain', r));
    }
    if (ff) { ff.stdin.end(); await fim; } console.log(que, n + ' quadros', ((Date.now() - ini) / 1000).toFixed(0) + ' s');
  }
  await b.close(); srv.close(); process.exit(erro);
});
