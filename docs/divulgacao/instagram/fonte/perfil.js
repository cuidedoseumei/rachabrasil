// Foto de perfil e capas de destaques: um motivo só, no centro, porque o Instagram corta em círculo.
const { pagina, carro, u } = require('./comum'), { pinheirinho, peca } = require('./feed'), path = require('path');
const Y = '#ffc430', N = '#090e1b', C = '#38c7ff', W = '#edf5ff';
const icone = `file://${path.join(__dirname, '../../racha-brasil-icone-512.png')}`;
// a área visível é o círculo de 1080 px no meio dos 1920; o motivo cabe em 640 px
const capa = (bg, corte, corpo) => [1080, 1920, pagina(1080, 1920, `body{background:${bg}}`, `<div class=a style="left:-60px;width:1200px;top:${corte.y}px;height:1200px;background:${corte.cor};transform:skewY(-6deg)"></div>${corpo}`)];
const quadriculada = (x, y, n, m, t, a, b) => { let h = ''; for (let j = 0; j < m; j++) for (let i = 0; i < n; i++) h += `<div class=a style="left:${x + i * t}px;top:${y + j * t}px;width:${t}px;height:${t}px;background:${(i + j) & 1 ? a : b}"></div>`; return h; };
module.exports = {
  'perfil/foto-de-perfil.png': [1080, 1080, pagina(1080, 1080, `body{background:radial-gradient(#17233f,${N} 70%)}`,
    `<div class=a style="left:-60px;width:1200px;top:800px;height:400px;background:${Y};transform:skewY(-6deg)"></div><div class=a style="left:-60px;width:1200px;top:776px;height:12px;background:${C};transform:skewY(-6deg)"></div>
<div class="a t" style="left:0;width:1066px;text-align:center;top:236px;font-size:600px;letter-spacing:-.03em"><span style="color:${Y}">R</span><span style="color:${W}">B</span></div>`)],
  'destaques/1-garagem.png': capa(Y, { y: 1010, cor: N }, carro('fusqueta_1600', { x: 540, y: 1110, z: 1.95 })),
  'destaques/2-x1.png': capa(C, { y: 960, cor: N }, `<div class="a t" style="left:0;width:1060px;text-align:center;top:736px;font-size:520px;color:${W};-webkit-text-stroke:40px ${N};paint-order:stroke fill">X1</div>`),
  'destaques/3-dicas.png': capa(C, { y: 1180, cor: N }, pinheirinho(540 - 60 * 2.2, 1310, 2.2, { alinhado: 1, verde: 1 })),
  'destaques/4-pistas.png': capa(Y, { y: 1130, cor: N }, `<div class=a style="left:300px;top:760px;width:480px;height:300px;background:${W};border:26px solid ${N}"></div><div class="a t" style="left:300px;width:470px;text-align:center;top:814px;font-size:230px;color:${N}">201</div><div class=a style="left:360px;top:1060px;width:30px;height:170px;background:#8a93a6"></div><div class=a style="left:690px;top:1060px;width:30px;height:170px;background:#8a93a6"></div>`),
  'destaques/5-bastidores.png': capa(W, { y: 1060, cor: N }, `<img class=a src="${u('arte/carros/golzera_quadrado_ap_roda.png')}" style="width:600px;left:240px;top:660px">`),
  'destaques/6-novidades.png': capa(N, { y: 1180, cor: Y }, `<div class=a style="left:270px;top:690px;width:26px;height:620px;background:#c9d2e3"></div><div class=a style="transform:skewY(-6deg);left:0;top:0">${quadriculada(296, 740, 6, 4, 84, N, W)}<div class=a style="left:296px;top:740px;width:504px;height:336px;border:10px solid ${W}"></div></div>`),
};
