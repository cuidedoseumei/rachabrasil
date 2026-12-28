// Gera banner, foto do canal, as 8 thumbnails e os 3 moldes em branco: node final.js <kit do MidiaStudio>
// O fundo do banner é o posto do jogo (cena posto_noite do kit), só com carros liberados para divulgação.
const { chromium } = require('playwright'), http = require('http'), path = require('path'), fs = require('fs');
const kit = path.resolve(process.argv[2]), raiz = path.resolve(__dirname, '../../../..'), out = path.resolve(__dirname, '..');
const P = { kit, fontes: raiz + '/Assets/_RachaBrasil/Resources/Fonts', divulgacao: raiz + '/docs/divulgacao', y: __dirname }, tipos = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.png': 'image/png' };
const srv = http.createServer((q, r) => { const [, p, ...f] = decodeURIComponent(q.url.split('?')[0]).split('/'), b = P[p], a = b && path.join(b, ...f); if (!a || !a.startsWith(b) || !fs.existsSync(a)) { r.writeHead(404); return r.end(); } r.writeHead(200, { 'content-type': tipos[path.extname(a)] || 'application/octet-stream' }); fs.createReadStream(a).pipe(r); }).listen(0, async () => {
  const U = `http://127.0.0.1:${srv.address().port}/`, b = await chromium.launch(), png = d => Buffer.from(d.split(',')[1], 'base64'); let erro = 0;
  const nova = async u => { const p = await b.newPage({ viewport: { width: 2560, height: 1440 } }); p.on('pageerror', e => { console.log('ERRO', e.message); erro = 1; }); await p.goto(U + u); return p; };
  for (const d of ['final', 'thumbnails', 'thumbnails/moldes']) fs.mkdirSync(`${out}/${d}`, { recursive: true });
  const banner = async () => { const p = await nova('y/video/index.html');
    const d = await p.evaluate(async () => { await carrega({ carros: [], cenas: ['posto_noite'] }); const W = T_.width = 2560, H = T_.height = 1440, g = T_.getContext('2d'); cena(g, Kit.cenas.posto_noite, { W, H, s: 96, x: 0, y: 1.75 }, 2.4, { semLargada: true });
      g.save(); g.translate(W / 2, H / 2); g.scale(1, 330 / 760); const r = g.createRadialGradient(0, 0, 0, 0, 0, 760); r.addColorStop(0, 'rgba(6,9,19,.97)'); r.addColorStop(.62, 'rgba(6,9,19,.95)'); r.addColorStop(1, 'rgba(6,9,19,.12)'); g.fillStyle = r; g.fillRect(-W, -H * 3, W * 2, H * 6); g.restore();
      const w = 1090; logo(g, W / 2, H / 2 - w * Kit.logo.height / Kit.logo.width / 2, w); return T_.toDataURL('image/png'); }); fs.writeFileSync(out + '/final/banner_2560x1440.png', png(d)); };
  const foto = async () => { const p = await nova('y/pecas.html?op=a&peca=foto'); await p.evaluate(() => document.fonts.ready); await p.locator('#p').screenshot({ path: out + '/final/foto_800x800.png' }); };
  const thumbs = async () => { const p = await nova('y/final.html'), n = await p.evaluate(() => [THUMBS.length, MOLDES.length]);
    for (const [lista, qt, pasta] of [['THUMBS', n[0], 'thumbnails'], ['MOLDES', n[1], 'thumbnails/moldes']]) for (let i = 0; i < qt; i++) { const [arq, d] = await p.evaluate(async ([l, i]) => { const c = document.getElementById('t'), t = (l === 'THUMBS' ? THUMBS : MOLDES)[i]; await thumb(c, t); return [t.arq, c.toDataURL('image/png')]; }, [lista, i]); fs.writeFileSync(`${out}/${pasta}/${arq}.png`, png(d)); } };
  await Promise.all([banner(), foto(), thumbs()]); await b.close(); srv.close(); process.exit(erro);
});
