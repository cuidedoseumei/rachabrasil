// A · "Noite de racha": a cena real do jogo ocupa o quadro, letreiro igual ao da logo.
const { pagina, carro, cena, logo } = require('../comum');
const css = `.ti{color:#edf5ff;-webkit-text-stroke:14px #060912;paint-order:stroke fill;filter:drop-shadow(0 8px 0 #060912)}
.ou{color:#ffc430}.fx{position:absolute;left:135px;height:58px;padding:0 34px 0 30px;font:italic 800 36px/58px BC;letter-spacing:.09em;text-transform:uppercase;color:#1a1200;background:linear-gradient(#ffe07a,#ffc430 45%,#f29a20);clip-path:polygon(14px 0,100% 0,calc(100% - 14px) 100%,0 100%)}
.ci{position:absolute;width:26px;height:58px;background:#38c7ff;clip-path:polygon(50% 0,100% 0,50% 100%,0 100%)}
.veu{position:absolute;inset:0}.sub{position:absolute;left:135px;width:810px;font:600 38px/1.25 BS;color:#edf5ff;text-shadow:0 0 14px #060912,0 2px 0 #060912}
.pe{position:absolute;left:0;right:0;bottom:0;background:#060912;border-top:6px solid #ffc430;padding:26px 135px 0}.pe p{font:600 36px/1.24 BS}
.d{display:flex;justify-content:space-between;margin-top:16px;font:600 30px/1 BS;color:#9fb4d6}.d b{font:italic 900 66px/1 BC;color:#ffc430}`;
const Z = 1.5, PERTO = 937, LONGE = 753; // linha do chão de cada raia no cenário (px)
const cen = (arq, x, chao, raia) => cena('cenas/' + arq, Z, x, chao - raia * Z, arq[0] === 'v' ? '' : 'filter:brightness(1.35);');
const veu = (a = 14, b = 34) => `<div class=veu style="background:linear-gradient(#060912 ${a}%,#06091299 ${(a + b) / 2}%,#06091200 ${b}%)"></div>`;
const faixa = t => `<div class=a style="top:64px;left:135px;display:flex"><div class=fx style="position:relative;left:0">${t}</div><div class=ci style="position:relative;left:4px"></div><div class=ci style="position:relative;left:0;opacity:.5"></div></div>`;
const P = corpo => pagina(1080, 1080, css, corpo);
const ass = logo(236, 'right:135px;top:60px');
const pe = (h, html) => `<div class=pe style="height:${h}px">${html}</div>`;
const duplo = (t1, t2) => `<div class="a t ti" data-fit="810,150" style="left:135px;top:152px">${t1}</div><div class="a t ti ou" data-fit="810,150" style="left:135px;top:290px">${t2}</div>`;
module.exports = {
  nome: 'Noite de racha',
  carro: ({ id, nome, frase, dados, pista = 'reta_011_largada.png' }) => P(`${cen(pista, -560, 806, LONGE)}
${carro(id, { x: 480, y: 806, z: Z })}${veu(20, 42)}${ass}${faixa('Carro da semana')}
<div class="a t ti" data-fit="810,220" style="left:135px;top:160px">${nome}</div>
${pe(230, `<p>${frase}</p><div class=d>${dados.map(([v, r]) => `<div><b>${v}</b> ${r}</div>`).join('')}</div>`)}`),
  x1: ({ a, b, na, nb }) => P(`${cen('reta_011_largada.png', -640, 916, PERTO)}
${carro(b, { x: 470, y: 640, z: Z })}${carro(a, { x: 450, y: 916, z: Z })}${veu(16, 40)}${ass}${faixa('X1 da rua')}
<div class="a t ti" data-fit="810,150" style="left:135px;top:158px">${na} <span style="color:#38c7ff;font-size:.6em">x</span> <span class=ou>${nb}</span></div>
${pe(124, '<p style="font-size:44px">Quem passa primeiro nos 201 m?</p>')}`),
  dica: ({ t1, t2, texto, id }) => P(`${cen('aeroporto_abandonado_largada.png', -330, 850, LONGE)}
${carro(id, { x: 480, y: 850, z: Z })}${veu(30, 62)}${ass}${faixa('Dica de pista')}${duplo(t1, t2)}${pe(180, `<p>${texto}</p>`)}`),
  bast: ({ t1, texto, id }) => P(`${cen('aeroporto_abandonado_largada.png', -200, 1010, LONGE)}
${carro(id, { x: 420, y: 880, z: 4 })}${veu(24, 50)}${ass}${faixa('Bastidores')}
<div class="a t ti" data-fit="810,170" style="left:135px;top:154px">${t1}</div>${pe(180, `<p>${texto}</p>`)}`),
  c1: ({ t1, t2 }) => P(`${cen('velopark_largada.png', -100, 930, LONGE)}${carro('golzera_quadrado_ap', { x: 1010, y: 930, z: Z })}${veu(30, 58)}${ass}${faixa('Arraste para o lado')}${duplo(t1, t2)}`),
  c2: ({ n, t, texto }) => P(`${cen('velopark_largada.png', -1180, 930, LONGE)}${carro('golzera_quadrado_ap', { x: -70, y: 930, z: Z })}${veu(32, 58)}
<div class="a t ti ou" style="left:135px;top:72px;font-size:230px">${n}</div><div class="a t ti" data-fit="670,180" style="left:275px;top:104px">${t}</div><div class=sub style="top:296px;font-size:42px">${texto}</div>`),
  c3: ({ t1, t2, texto }) => P(`${cena('posto/posto_noite_menu.png', 1, -700, 175)}${veu(38, 62)}
<div class="a t ti" data-fit="810,150" style="left:135px;top:84px">${t1}</div><div class="a t ti ou" data-fit="810,170" style="left:135px;top:222px">${t2}</div><div class=sub style="top:396px">${texto}</div>${pe(190, '')}${logo(470, 'left:305px;bottom:26px')}`),
};
