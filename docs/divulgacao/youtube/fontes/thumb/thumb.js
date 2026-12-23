// Molde das thumbnails do canal (1280x720), desenhado em canvas. Usado pelo gerador (thumbs.js) e pela
// página de molde (molde.html). Precisa de arte/carros.js e das imagens de arte/carros.
'use strict';
const TH = { W: 1280, H: 720, ouro: '#ffc430', noite: '#090e1b', ciano: '#38c7ff', texto: '#edf5ff', arte: 'arte/', img: {} };
async function thPega(url) { if (!TH.img[url]) { const i = new Image(); i.src = url; await i.decode(); TH.img[url] = i; } return TH.img[url]; }
async function thFonte() { if (TH.fonte) return; const f = new FontFace('Preta', `url(${TH.arte}fontes/barlow-condensed-latin-900-italic.woff2)`, { weight: '900' }); await f.load(); document.fonts.add(f); TH.fonte = 1; }
const thMede = (g, t, tam) => { g.font = `900 ${tam}px Preta`; g.letterSpacing = '0px'; return g.measureText(t).width; };
/** Carro com o meio em x e o chão em y. o: {vira, linha: só o contorno, corta:[x0,x1]} */
async function thCarro(g, id, x, y, k, o = {}) {
  const c = CARROS[id], s = o.linha ? '_linha' : '', B = await thPega(`${TH.arte}carros/${id}_body${s}.png`), R = await thPega(`${TH.arte}carros/${id}_wheel${s}${o.slick ? '_slick' : ''}.png`), m = 96 * k;
  g.save(); if (o.corta) { g.beginPath(); g.rect(o.corta[0], 0, o.corta[1] - o.corta[0], TH.H); g.clip(); } g.imageSmoothingEnabled = false; g.translate(x, y); if (o.vira) g.scale(-1, 1);
  if (!o.linha) { g.save(); g.scale(1, .055); const r = c.w * k * .53, d = g.createRadialGradient(0, 0, r * .55, 0, 0, r); d.addColorStop(0, 'rgba(0,0,0,.6)'); d.addColorStop(1, 'rgba(0,0,0,0)'); g.fillStyle = d; g.beginPath(); g.arc(0, 0, r, 0, 7); g.fill(); g.restore(); }
  g.drawImage(B, -c.pivot[0] * k, -(c.h - c.pivot[1]) * k, c.w * k, c.h * k); for (const e of [c.rear, c.front]) g.drawImage(R, e[0] * m - c.wh * k / 2, -e[1] * m - c.wh * k / 2, c.wh * k, c.wh * k); g.restore();
}
function thEtiqueta(g, t, x, y, tam, cor, tinta, dir) { if (!t) return; g.save(); g.font = `900 ${tam}px Preta`; g.letterSpacing = tam * .04 + 'px'; const w = g.measureText(t).width + tam * 1.1, h = tam * 1.34, i = h * .18; if (dir) x -= w; g.fillStyle = cor; g.beginPath(); g.moveTo(x + i, y); g.lineTo(x + w + i, y); g.lineTo(x + w, y + h); g.lineTo(x, y + h); g.fill(); g.fillStyle = tinta; g.fillText(t, x + tam * .66, y + h * .765); g.restore(); }
function thPinheiro(g, x, y, k, acesas) { const cor = ['#ffb020', '#ffb020', '#ffb020', '#39e07a'], ap = ['#3b2a0c', '#3b2a0c', '#3b2a0c', '#0c3319']; g.fillStyle = '#05070f'; g.fillRect(x + 34 * k, y + 150 * k, 14 * k, 90 * k); g.fillRect(x, y, 82 * k, 154 * k); g.fillStyle = '#161c2c'; g.fillRect(x + 3 * k, y + 3 * k, 76 * k, 148 * k); g.fillStyle = TH.ouro; g.fillRect(x + 3 * k, y + 3 * k, 76 * k, 4 * k);
  for (let i = 0; i < 4; i++) for (let c = 0; c < 2; c++) { const on = acesas.includes(i), X = x + (24 + c * 34) * k, Y = y + (25 + i * 35) * k; if (on) { const d = g.createRadialGradient(X, Y, 0, X, Y, 34 * k); d.addColorStop(0, cor[i]); d.addColorStop(1, cor[i] + '00'); g.fillStyle = d; g.fillRect(X - 34 * k, Y - 34 * k, 68 * k, 68 * k); } g.fillStyle = '#000'; g.beginPath(); g.arc(X, Y, 15 * k, 0, 7); g.fill(); g.fillStyle = on ? cor[i] : ap[i]; g.beginPath(); g.arc(X, Y, 12.5 * k, 0, 7); g.fill(); if (on) { g.fillStyle = 'rgba(255,255,255,.85)'; g.beginPath(); g.arc(X - 3 * k, Y - 4 * k, 4 * k, 0, 7); g.fill(); } } }
/** p: {linhas:[a,b], tag, faixa, carros:[{id,x,y,k,vira}], risco:id, pinheiro:[x,y,k,[acesas]], tam, vazio} */
async function thumb(cv, p) {
  await thFonte(); cv.width = TH.W; cv.height = TH.H; const g = cv.getContext('2d');
  g.fillStyle = TH.ouro; g.fillRect(0, 0, TH.W, TH.H); g.save(); g.translate(640, 640); g.rotate(-Math.PI / 60); g.fillStyle = TH.noite; g.fillRect(-760, -210, 1520, 480); g.restore();
  const L = (p.linhas || []).map(t => t.toUpperCase()).filter(Boolean); let tam = p.tam || 190; if (!p.tam) { if (L[0]) tam = Math.min(tam, tam * 900 / thMede(g, L[0], tam)); if (L[1]) tam = Math.min(tam, tam * 860 / thMede(g, L[1], tam)); }
  const acento = /[ÁÀÂÃÉÊÍÓÔÕÚ]/.test(L[1] || ''), passo = acento ? 1.0 : .85; if (acento && !p.tam) tam = Math.min(tam, 166); // acento da 2ª linha não encosta na 1ª
  if (p.pinheiro) thPinheiro(g, ...p.pinheiro);
  if (p.risco) { const k = 2.35, x = 815, y = 612, c = CARROS[p.risco]; await thCarro(g, p.risco, x, y, k, { linha: 1, corta: [0, x] }); await thCarro(g, p.risco, x, y, k, { corta: [x, TH.W] }); g.fillStyle = TH.ciano; g.fillRect(x - 4, y - c.h * k - 26, 8, c.h * k + 50); }
  for (const c of p.carros || []) await thCarro(g, c.id, c.x, c.y, c.k, c);
  g.fillStyle = TH.noite; g.textBaseline = 'alphabetic'; g.letterSpacing = '0px'; g.font = `900 ${tam}px Preta`; L.forEach((t, i) => g.fillText(t, 50, 44 + tam * (.79 + i * passo)));
  thEtiqueta(g, (p.tag || '').toUpperCase(), 1226, 40, 38, '#05070f', TH.texto, true); thEtiqueta(g, p.faixa, 56, 626, 52, TH.ciano, '#04121c');
}
const THUMBS = [
  { arq: '01_trailer', tag: 'Trailer', linhas: ['De rua', 'à lenda'], faixa: 'Racha Brasil para Android', carros: [{ id: 'mavericao_v8', x: 930, y: 452, k: 1.35 }, { id: 'opalao_4100', x: 810, y: 612, k: 1.95 }] },
  { arq: '02_que_jogo_e_esse', tag: 'Comece por aqui', linhas: ['Que jogo', 'é esse?'], faixa: '61 carros · 201 ou 402 m', carros: [{ id: 'chevettao_tubarao', x: 960, y: 440, k: 1.3 }, { id: 'golzera_quadrado_ap', x: 965, y: 604, k: 1.5 }, { id: 'fusqueta_1600', x: 370, y: 604, k: 1.5 }] },
  { arq: '03_opalao_4100', tag: 'Ficha da garagem', linhas: ['Opalão', '4100'], faixa: '135 cv · 28,5 kgfm', carros: [{ id: 'opalao_4100', x: 765, y: 608, k: 2.3 }] },
  { arq: '04_primeira_largada', tag: 'Comece por aqui', linhas: ['Largue', 'no verde'], faixa: 'Burnout, luz e troca', tam: 170, pinheiro: [1010, 128, 2.05, [3]], carros: [{ id: 'chevettao_tubarao', x: 560, y: 608, k: 2.1 }] },
  { arq: '05_slick_no_fusqueta', tag: 'Preparação', linhas: ['Slick no', 'Fusqueta?'], faixa: '0,36 s mais lento', tam: 156, carros: [{ id: 'fusqueta_1600', x: 850, y: 608, k: 2.05, slick: 1 }] },
  { arq: '06_do_risco_ao_pixel', tag: 'Devlog', linhas: ['Do risco', 'ao pixel'], faixa: 'Como nasce um carro', tam: 158, risco: 'golzera_quadrado_ap' },
  { arq: '07_turbina_grande', tag: 'Preparação', linhas: ['Turbina maior,', 'tempo pior'], faixa: '9,10 s × 9,67 s', tam: 140, carros: [{ id: 'golzera_quadrado_ap', x: 850, y: 608, k: 2.1 }] },
  { arq: '08_primeiro_carro', tag: 'Comece por aqui', linhas: ['R$ 14.000', 'na mão'], faixa: 'Qual você leva?', carros: [{ id: 'monzao_sr', x: 960, y: 446, k: 1.3 }, { id: 'brasilinha_1600', x: 990, y: 604, k: 1.5 }, { id: 'fusqueta_1600', x: 390, y: 604, k: 1.5 }] }
];
const MOLDES = [{ arq: 'molde_ficha_da_garagem', tag: 'Ficha da garagem' }, { arq: 'molde_preparacao', tag: 'Preparação' }, { arq: 'molde_devlog', tag: 'Devlog' }];
