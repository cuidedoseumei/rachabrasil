// Gera as peças paradas. Uso: node gerar.js <saída> [posts|carrosseis|perfil|stories] [filtro]
const { chromium } = require('playwright'), fs = require('fs'), os = require('os'), path = require('path'), { execFile } = require('child_process');
const [saida, so, filtro] = [path.resolve(process.argv[2]), process.argv[3], process.argv[4]];
const { posts, carrosseis } = require('./feed'), fila = [];
const poe = (grupo, nome, html, w = 1080, h = 1080) => { if ((!so || so === grupo) && (!filtro || nome.includes(filtro))) fila.push({ arq: path.join(saida, nome), html, w, h }); };
for (const [n, h] of Object.entries(posts)) poe('posts', `feed/${n}.png`, h);
for (const [n, q] of Object.entries(carrosseis)) q.forEach((h, i) => poe('carrosseis', `carrosseis/${n}/${i + 1}.png`, h));
for (const [n, [w, h, html]] of Object.entries(require('./perfil'))) poe('perfil', n, html, w, h);
if (fs.existsSync(path.join(saida, 'fundos'))) for (const [n, f] of Object.entries(require('./stories'))) { const [w, h, html] = f(saida); poe('stories', `stories/${n}.jpg`, html, w, h); }
(async () => {
  const b = await chromium.launch(), tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'rb-')); let k = 0;
  const ff = (de, para, w) => new Promise((ok, x) => execFile('ffmpeg', ['-v', 'error', '-y', '-i', de, '-vf', `scale=${w}:-1:flags=area`, ...(para.endsWith('.jpg') ? ['-q:v', '2'] : ['-pix_fmt', 'rgb24']), para], e => e ? x(e) : ok()));
  await Promise.all([0, 1, 2, 3].map(async () => {
    const p = await b.newPage({ deviceScaleFactor: 2 });
    for (let i; (i = k++) < fila.length;) {
      const { arq, html, w, h } = fila[i], f = path.join(tmp, i + '.html'), g = path.join(tmp, i + '.png');
      fs.mkdirSync(path.dirname(arq), { recursive: true }); fs.writeFileSync(f, html);
      await p.setViewportSize({ width: w, height: h }); await p.goto('file://' + f);
      await p.evaluate(async () => { await document.fonts.ready; for (const e of document.querySelectorAll('[data-fit]')) { const [w, m] = e.dataset.fit.split(',').map(Number); e.style.fontSize = '100px'; e.style.fontSize = Math.min(m || 999, 100 * w / e.offsetWidth) + 'px'; } });
      await p.screenshot({ path: g }); await ff(g, arq, w);
    }
  }));
  await b.close(); fs.rmSync(tmp, { recursive: true }); console.log(fila.length + ' peças');
})();
