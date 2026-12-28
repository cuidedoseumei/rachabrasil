// Cópia de Tools/MidiaStudio/web/motor.js (branch claude/conteudo-midia). Mudanças do motor devem ser feitas lá.
// Motor de divulgação: remonta as cenas do jogo a partir das peças exportadas pelo MidiaStudio (C#).
// Mesmas contas da câmera lateral (parallax, ordem de desenho, plateia). Não é captura do jogo.
'use strict';
const PPU = 96;
const COR = { noite: '#090e1b', fundo: '#060912', dourado: '#ffc430', laranja: '#f59a1f', ciano: '#38c7ff', texto: '#edf5ff', escuro: '#1a1200' };
const limita = (v, a = 0, b = 1) => Math.max(a, Math.min(b, v));
const mistura = (a, b, t) => a + (b - a) * t;
const suave = t => { t = limita(t); return t * t * (3 - 2 * t); };
const sai = t => 1 - Math.pow(1 - limita(t), 3);
const passo = (t, a, b) => limita((t - a) / (b - a));
function sorteio(semente) { let s = semente >>> 0; return () => { s = (s + 0x6D2B79F5) | 0; let t = Math.imul(s ^ (s >>> 15), 1 | s); t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t; return ((t ^ (t >>> 14)) >>> 0) / 4294967296; }; }

const Kit = { carros: {}, cenas: {}, img: {} };
async function imagem(url) {
  if (Kit.img[url]) return Kit.img[url];
  const i = new Image(); i.src = url; await i.decode();
  return (Kit.img[url] = await createImageBitmap(i));
}
async function carrega({ carros = [], cenas = [] }) {
  if (!Object.keys(Kit.carros).length) {
    for (const c of await (await fetch('/kit/carros.json')).json()) Kit.carros[c.id] = c;
    for (const [nome, arq, peso, estilo] of [
      ['Titulo', 'BarlowCondensed-BoldItalic.ttf', '700', 'normal'],
      ['Texto', 'BarlowSemiCondensed-SemiBold.ttf', '600', 'normal']]) {
      const f = new FontFace(nome, `url(/fontes/${arq})`, { weight: peso, style: estilo }); await f.load(); document.fonts.add(f);
    }
    Kit.logo = await imagem('/divulgacao/racha-brasil-logo.png');
  }
  for (const id of carros) { const c = Kit.carros[id]; c.corpo = await imagem(`/kit/corpo_${id}.png`); c.roda = await imagem(`/kit/roda_${id}.png`); }
  for (const id of cenas) if (!Kit.cenas[id]) {
    const c = await (await fetch(`/kit/cena_${id}.json`)).json(); c.id = id; c.atlas = await imagem(`/kit/cena_${id}.png`); c.animo = new Map(); Kit.cenas[id] = c;
  }
}
function tela(w, h) { const c = new OffscreenCanvas(Math.ceil(w), Math.ceil(h)); const x = c.getContext('2d'); x.imageSmoothingEnabled = false; return x; }

// ------------------------------------------------------------------ plateia (CrowdBehavior do jogo)
function alvo(x, animo, torcida, carros) {
  let local = 0;
  for (const c of carros) {
    const d = Math.abs(c.x - x); if (d >= 16) continue;
    const perto = 1 - d / 16, show = Math.max(limita(c.v / 18), (c.fumaca || 0) * 0.9);
    local = Math.max(local, perto * perto * (0.35 + 0.85 * show));
  }
  return limita((torcida * 0.55 + local) * animo);
}
function pose(e, tempo, s, sent, prop) {
  const t = tempo * (0.9 + (s % 7) * 0.06) + (s % 997) * 0.173, lento = Math.sin(t * 1.3) > 0, rapido = Math.sin(t * 13) > 0;
  const cel = prop === 'Phone', ban = prop === 'Flag', f = { pulo: 0 };
  const bandeira = r => Math.sin(t * r) > 0 ? 'StandFlagA' : 'StandFlagB';
  if (e < 0.28) {
    if (cel && s % 3 === 0) f.longe = sent ? 'SitPhone' : 'StandFilm';
    else if (sent) f.longe = lento ? 'SitIdle' : 'SitLean'; else f.longe = lento ? 'StandIdle' : 'StandIdle2';
    if (ban && !sent) f.longe = bandeira(5);
    f.perto = s % 4 === 0 ? 'HandsOnHips' : 'Idle'; if (cel && s % 2 === 0) f.perto = 'Film';
    return f;
  }
  if (e < 0.55) {
    f.longe = rapido ? (sent ? 'SitClap' : 'StandClap') : (sent ? 'SitIdle' : 'StandIdle');
    if (cel) f.longe = 'StandFilm'; if (ban) f.longe = bandeira(8);
    f.perto = cel ? 'Film' : s % 3 === 0 ? 'Point' : 'ArmsUp2'; if (f.perto === 'ArmsUp2' && !lento) f.perto = 'Idle';
    return f;
  }
  if (cel) { f.longe = 'StandFilm'; f.perto = 'Film'; }
  else if (ban) { f.longe = bandeira(11); f.perto = 'ArmsUp'; }
  else { const alt = Math.sin(t * 9) > 0; f.longe = s % 5 === 0 ? 'StandFist' : alt ? 'StandCheer' : 'StandCheer2'; f.perto = alt ? 'ArmsUp' : 'ArmsUp2'; }
  if (e > 0.8 && !cel) f.pulo = Math.round(Math.abs(Math.sin(t * 7.5)) * 5 * (e - 0.6) * 2.5);
  return f;
}

// ------------------------------------------------------------------ fumaça (SmokeSystem do jogo)
class Fumaca {
  constructor(semente = 7) { this.p = []; this.r = sorteio(semente); }
  entre(a, b) { return a + (b - a) * this.r(); }
  solta(x, y, v, forca, ordem) {
    this.p.push({ x: x + this.entre(-.15, .15), y: y + this.entre(-.06, .06), h: .15, vx: -this.entre(.6, 2.2) + v * .12, vh: this.entre(.5, 1.4),
      vida: this.entre(.8, 1.7) * (.7 + .5 * forca), tam: this.entre(.30, .55), cresce: this.entre(.6, 1.2), idade: 0, o: ordem });
  }
  anda(dt) {
    for (const q of this.p) { q.idade += dt; q.x += q.vx * dt; q.h += q.vh * dt; q.vx *= Math.max(0, 1 - 1.6 * dt); q.tam += q.cresce * dt; }
    this.p = this.p.filter(q => q.idade < q.vida);
  }
}
let bufa;
function tufo() {
  if (bufa) return bufa; const x = tela(16, 16); x.fillStyle = '#fff';
  for (let j = 0; j < 16; j++) for (let i = 0; i < 16; i++) { const d = Math.hypot(i + .5 - 8, j + .5 - 8); if (d < 5.2 || (d < 7.6 && ((i + j) & 1) === 0)) x.fillRect(i, j, 1, 1); }
  return (bufa = x.canvas);
}

// ------------------------------------------------------------------ carro
function carro(g, id, X, Y, s, o = {}) {
  const c = Kit.carros[id], k = s / c.ppu;
  g.save(); g.imageSmoothingEnabled = false;
  g.translate(Math.round(X), Math.round(Y)); if (o.espelha) g.scale(-1, 1);
  if (o.sombra !== 0) { // sombra no chão
    g.save(); g.scale(1, .055); const r = c.comprimentoM * .53 * s, gr = g.createRadialGradient(0, 0, r * .55, 0, 0, r);
    gr.addColorStop(0, `rgba(0,0,0,${o.sombra ?? .5})`); gr.addColorStop(1, 'rgba(0,0,0,0)'); g.fillStyle = gr; g.beginPath(); g.arc(0, 0, r, 0, 7); g.fill(); g.restore();
  }
  g.save(); // carroceria (empina em volta do eixo traseiro)
  const ex = c.traseiro[0] * s, ey = -c.traseiro[1] * s; g.translate(ex, ey); g.rotate(-(o.empina || 0)); g.translate(-ex, -ey);
  g.drawImage(c.corpo, Math.round(-c.pivo[0] * k), Math.round(-(c.corpo.height - c.pivo[1]) * k + (o.balanco || 0) * k), Math.round(c.corpo.width * k), Math.round(c.corpo.height * k));
  g.restore();
  for (const e of [c.traseiro, c.dianteiro]) {
    g.save(); g.translate(e[0] * s, -e[1] * s - (e === c.dianteiro ? (o.empina || 0) * s * .5 : 0));
    if (o.borra > .01) { // roda em velocidade: várias posições somadas
      const n = 6; for (let i = 0; i < n; i++) { g.save(); g.globalAlpha = 1 / (i + 1); g.rotate((o.giro || 0) + i * o.borra * .9 / n); g.drawImage(c.roda, -c.roda.width * k / 2, -c.roda.height * k / 2, c.roda.width * k, c.roda.height * k); g.restore(); }
    } else { g.rotate(o.giro || 0); g.drawImage(c.roda, -c.roda.width * k / 2, -c.roda.height * k / 2, c.roda.width * k, c.roda.height * k); }
    g.restore();
  }
  if (o.farol) {
    g.globalCompositeOperation = 'screen'; const fx = (c.comprimentoM / 2 - .08) * s, fy = -.6 * s;
    let gr = g.createRadialGradient(fx, fy, 0, fx, fy, .55 * s); gr.addColorStop(0, `rgba(255,246,214,${o.farol})`); gr.addColorStop(.25, `rgba(255,236,180,${.45 * o.farol})`); gr.addColorStop(1, 'rgba(255,236,180,0)');
    g.fillStyle = gr; g.fillRect(fx - s, fy - s, 2 * s, 2 * s);
    // facho no asfalto: elipse macia, sem borda
    const L = 2.1 * s; g.save(); g.translate(fx + L * .92, -.05 * s); g.scale(1, .15); gr = g.createRadialGradient(-L * .35, 0, 0, 0, 0, L); gr.addColorStop(0, `rgba(255,240,200,${.42 * o.farol})`); gr.addColorStop(.5, `rgba(255,240,200,${.17 * o.farol})`); gr.addColorStop(1, 'rgba(255,240,200,0)');
    g.fillStyle = gr; g.beginPath(); g.arc(0, 0, L, 0, 7); g.fill(); g.restore();
    const tx = -(c.comprimentoM / 2 - .05) * s; gr = g.createRadialGradient(tx, fy, 0, tx, fy, .4 * s); gr.addColorStop(0, `rgba(255,50,40,${.75 * o.farol})`); gr.addColorStop(1, 'rgba(255,40,30,0)');
    g.fillStyle = gr; g.fillRect(tx - s, fy - s, 2 * s, 2 * s);
  }
  g.restore();
}

// ------------------------------------------------------------------ cena
const cssRgb = (c, a = 1) => `rgba(${c[0]},${c[1]},${c[2]},${a})`;
/** v = {W,H,s,x,y}: tamanho, px por metro e o ponto do mundo no centro. o = {carros, torcida, fumaca, luzes, esconde(k,obj), semLargador} */
function cena(g, c, v, t, o = {}) {
  const { W, H, s } = v, tx = x => (x - v.x) * s + W / 2, ty = y => H / 2 - (y - v.y) * s;
  g.save(); g.imageSmoothingEnabled = false;
  for (let i = 0; i < 40; i++) { const f = i / 39; g.fillStyle = cssRgb([0, 1, 2].map(k => mistura(c.ceuTopo[k], c.ceuBase[k], f) | 0)); g.fillRect(0, Math.floor(i * H * .8 / 40), W, Math.ceil(H * .8 / 40) + 1); }
  g.fillRect(0, H * .78, W, H);
  const lista = []; let seq = 0;
  const poe = (k, x, y, ord, corta, vira) => {
    const r = c.pecas[k]; if (!r) return; const w = corta ? Math.min(r[2], corta * PPU) : r[2];
    const x0 = Math.round(tx(x)), x1 = Math.round(tx(x + w / PPU)), y1 = Math.round(ty(y)), y0 = Math.round(ty(y + r[3] / PPU));
    if (x1 < 0 || x0 > W || y1 < 0 || y0 > H) return;
    lista.push({ o: ord, n: seq++, f: () => g.drawImage(c.atlas, r[0], r[1], w, r[3], x0, y0, x1 - x0, y1 - y0) });
  };
  const meia = W / 2 / s, esq = v.x - meia, dir = v.x + meia;
  const salta = (p, m) => v.x * p + Math.round((v.x - v.x * p) / m) * m;
  for (const f of c.faixas) {
    const m = c.pecas[f.k][2] / PPU;
    if (f.p <= 0) { const de = f.ate > f.de ? f.de : esq - m, ate = f.ate > f.de ? f.ate : dir + m;
      for (let k = Math.max(0, Math.floor((esq - de) / m)); de + k * m < Math.min(ate, dir); k++) poe(f.k, de + k * m, f.y, f.o, ate - (de + k * m)); }
    else { const gx = salta(f.p, m), n = Math.ceil(meia / m) + 1; for (let k = -n; k <= n; k++) poe(f.k, gx + k * m, f.y, f.o); }
  }
  for (const p of c.objetos) {
    if (o.esconde && o.esconde(p.k[0], p)) continue;
    let q = 0; const n = p.k.length;
    if (p.m === 'Wave') q = Math.floor(t * 6 + p.f * 3) % n;
    else if (p.m === 'Talk') q = Math.floor(t / 1.7 + p.f) % n;
    else if (p.m === 'FlashOnPass') q = (o.carros || []).some(k => Math.abs(k.x - p.x) < 1.2 && k.v > 5) ? 1 : 0;
    poe(p.k[q], p.x + p.p * (v.x - p.x) + p.ox, p.y, p.o);
  }
  const cs = o.carros || [], dt = o.dt || 0;
  const gente = (q, x, chave) => {
    if (x < esq - 1 || x > dir + 1) return; const a = alvo(x, q.t, o.torcida ?? .1, cs);
    let e = c.animo.get(chave); e = e === undefined ? a : a > e ? Math.min(a, e + 3.5 * dt) : Math.max(a, e - .45 * dt); c.animo.set(chave, e);
    const z = pose(e, t, q.s, q.sent, q.prop);
    if (q.perto) poe(`perto_${q.l}_${z.perto}${q.lado}`, x - c.pecas[`perto_${q.l}_${z.perto}${q.lado}`][2] / 2 / PPU, q.y - (c.pessoaPe - z.pulo) / PPU, q.o);
    else poe(`longe_${q.l}_${z.longe}`, x - c.torcedorX / PPU, q.y - (c.torcedorY - z.pulo) / PPU, q.o);
  };
  if (c.torcida.length) { const m = c.torcidaM, gx = salta(c.torcidaP, m), n = Math.ceil(meia / m) + 1; for (let k = -n; k <= n; k++) c.torcida.forEach((q, i) => gente(q, gx + q.x + k * m, 't' + i + '_' + Math.round(gx / m + k))); }
  c.pessoas.forEach((q, i) => gente(q, q.x, 'p' + i));
  if (!o.semLargada) {
    if (c.noite) {
      const r = c.pecas.largador; poe('largador', 6 - r[2] / 2 / PPU, -4 / PPU, 30);
      if (o.luzes) lista.push({ o: 99, n: seq++, f: () => { const cor = o.luzes.verde ? '90,255,120' : o.luzes.amarelo ? '255,190,50' : null; if (!cor) return; g.globalCompositeOperation = 'screen'; const X = tx(6 - .14), Y = ty(r[3] / PPU - .1), R = (o.luzes.verde ? 1.3 : .8) * s, gr = g.createRadialGradient(X, Y, 0, X, Y, R); gr.addColorStop(0, `rgba(${cor},1)`); gr.addColorStop(.2, `rgba(${cor},.5)`); gr.addColorStop(1, `rgba(${cor},0)`); g.fillStyle = gr; g.fillRect(X - R, Y - R, 2 * R, 2 * R); g.globalCompositeOperation = 'source-over'; } });
    } else {
      poe('arvore', 6 - 60 / PPU, 0, 30);
      lista.push({ o: 30, n: seq++, f: () => pinheiro(g, tx(6 - 60 / PPU), ty(0), s / PPU, o.luzes || {}) });
    }
  }
  for (const k of cs) lista.push({ o: k.o, n: seq++, f: () => carro(g, k.id, tx(k.x), ty(k.y), s, k) });
  if (o.fumaca) for (const q of o.fumaca.p) lista.push({ o: q.o, n: seq++, f: () => {
    const a = q.idade / q.vida, L = q.tam * s; g.globalAlpha = limita(a * 8) * (1 - a) * .42; g.drawImage(tufo(), Math.round(tx(q.x) - L / 2), Math.round(ty(q.y + q.h) - L / 2), Math.round(L), Math.round(L)); g.globalAlpha = 1; } });
  lista.sort((a, b) => a.o - b.o || a.n - b.n); for (const d of lista) d.f();
  g.restore();
}
function pinheiro(g, X, Y, k, l) {
  const bola = (cx, cy, r, cor, brilho) => { const x = X + cx * k, y = Y - cy * k; g.fillStyle = cor; g.beginPath(); g.arc(x, y, r * k, 0, 7); g.fill();
    if (brilho) { g.save(); g.globalCompositeOperation = 'screen'; const R = r * k * 3.4, gr = g.createRadialGradient(x, y, 0, x, y, R); gr.addColorStop(0, brilho); gr.addColorStop(1, 'rgba(0,0,0,0)'); g.fillStyle = gr; g.fillRect(x - R, y - R, 2 * R, 2 * R); g.restore(); } };
  for (const cx of [32, 88]) {
    bola(cx, 296, 8, l.pre ? '#fff2b0' : '#3a3626', l.pre && 'rgba(255,230,150,.6)'); bola(cx, 274, 8, l.alinhado ? '#fff2b0' : '#3a3626', l.alinhado && 'rgba(255,230,150,.6)');
    [244, 214, 184].forEach((y, i) => bola(cx, y, 12, l.amarelo > i ? '#ffc21a' : '#40300c', l.amarelo > i && 'rgba(255,180,30,.75)'));
    bola(cx, 154, 10, l.verde ? '#4dff7a' : '#0e3018', l.verde && 'rgba(70,255,120,.85)'); bola(cx, 132, 8, '#3a1010');
  }
}

// ------------------------------------------------------------------ gráfica
function letra(g, txt, x, y, tam, o = {}) {
  g.save(); g.font = `${o.fonte === 'Texto' ? 600 : 700} ${tam}px ${o.fonte || 'Titulo'}`; g.textAlign = o.alinha || 'left'; g.textBaseline = 'alphabetic'; g.letterSpacing = (o.espaco || 0) + 'px';
  if (o.larg) { const w = g.measureText(txt).width; if (w > o.larg) { tam *= o.larg / w; g.font = `700 ${tam}px ${o.fonte || 'Titulo'}`; } }
  if (o.contorno) { g.lineJoin = 'round'; g.lineWidth = o.contorno; g.strokeStyle = o.corContorno || COR.fundo; g.strokeText(txt, x, y); }
  if (!o.soContorno) { g.fillStyle = o.cor || COR.texto; g.fillText(txt, x, y); }
  const m = g.measureText(txt).width; g.restore(); return { w: m, tam };
}
function faixa(g, x, y, w, h, cor, inc = .24) { g.fillStyle = cor; g.beginPath(); g.moveTo(x + h * inc, y); g.lineTo(x + w + h * inc, y); g.lineTo(x + w, y + h); g.lineTo(x, y + h); g.fill(); }
function ouro(g, y, h) { const d = g.createLinearGradient(0, y, 0, y + h); d.addColorStop(0, '#ffdf70'); d.addColorStop(.5, COR.dourado); d.addColorStop(1, COR.laranja); return d; }
function logo(g, cx, y, w, a = 1) { g.save(); g.globalAlpha *= a; g.imageSmoothingEnabled = true; g.imageSmoothingQuality = 'high'; const h = w * Kit.logo.height / Kit.logo.width; g.drawImage(Kit.logo, cx - w / 2, y, w, h); g.restore(); return h; }
function degrade(g, x0, y0, x1, y1, W, H, ...p) { const d = g.createLinearGradient(x0, y0, x1, y1); for (const [k, a] of p) d.addColorStop(k, `rgba(6,9,18,${a})`); g.fillStyle = d; g.fillRect(0, 0, W, H); }
function vinheta(g, W, H, a) { const d = g.createRadialGradient(W / 2, H / 2, Math.min(W, H) * .35, W / 2, H / 2, Math.hypot(W, H) * .55); d.addColorStop(0, 'rgba(4,6,14,0)'); d.addColorStop(1, `rgba(4,6,14,${a})`); g.fillStyle = d; g.fillRect(0, 0, W, H); }
let halo;
function brilho(g, W, H, a) { // luz que vaza das partes claras
  const w = W >> 3, h = H >> 3; if (!halo || halo.canvas.width !== w || halo.canvas.height !== h) halo = tela(w, h);
  halo.globalCompositeOperation = 'copy'; halo.imageSmoothingEnabled = true; halo.filter = 'brightness(.9) contrast(1.9) blur(4px)'; halo.drawImage(g.canvas, 0, 0, w, h); halo.filter = 'none';
  g.save(); g.globalCompositeOperation = 'screen'; g.globalAlpha = a; g.imageSmoothingEnabled = true; g.drawImage(halo.canvas, 0, 0, W, H); g.restore();
}
function duotom(g, W, H, forca = .72) { // cenário vira fundo azul-noite
  g.save(); g.globalCompositeOperation = 'color'; g.fillStyle = '#1c4f96'; g.fillRect(0, 0, W, H); g.globalCompositeOperation = 'multiply'; g.fillStyle = `rgba(14,24,56,${forca})`; g.fillRect(0, 0, W, H); g.restore();
}
function riscos(g, W, H, desloca, n = 26, semente = 3, a = 1) {
  const r = sorteio(semente); g.save();
  for (let i = 0; i < n; i++) { const y = r() * H, L = (.12 + r() * .4) * W, h = 2 + r() * H * .006, v = .6 + r() * 1.6, x = W * 1.3 - ((r() * W * 1.8 + desloca * v) % (W * 1.9)); const cor = r() < .3 ? '255,196,48' : r() < .7 ? '56,199,255' : '237,245,255';
    const d = g.createLinearGradient(x, 0, x + L, 0); d.addColorStop(0, `rgba(${cor},${(.25 + r() * .5) * a})`); d.addColorStop(1, `rgba(${cor},0)`); faixa(g, x, y, L, h, d); } g.restore();
}
