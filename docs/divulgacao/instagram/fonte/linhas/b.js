// B · "Ficha de oficina": o carro em destaque numa prancheta, com cotas e números reais do jogo.
const { pagina, carro, logo, CARROS } = require('../comum');
const css = `body{background:#0e1a38}.gr{position:absolute;inset:0;background:repeating-linear-gradient(0deg,#1a2a52 0 2px,transparent 2px 48px),repeating-linear-gradient(90deg,#1a2a52 0 2px,transparent 2px 48px)}
.cab{position:absolute;left:0;right:0;top:0;height:112px;background:#38c7ff;color:#07142b;font:italic 800 46px/112px BC;letter-spacing:.03em;padding-left:135px;text-transform:uppercase}
.sub{position:absolute;left:135px;width:810px;font:500 38px/1.28 BS;color:#c4d6f2}.ou{color:#ffc430}
.ct{position:absolute;height:26px;border:solid #38c7ff;border-width:0 4px}.ct:before{content:"";position:absolute;left:0;right:0;top:11px;height:4px;background:#38c7ff}
.ct span{position:absolute;left:50%;top:-10px;transform:translateX(-50%);background:#0e1a38;padding:0 18px;font:700 36px/46px BS;color:#38c7ff;white-space:nowrap}
.d{position:absolute;left:0;right:0;bottom:0;height:226px;display:grid;padding:0 117px;background:#090e1b}
.d div{font:500 30px/1 BS;color:#9fb4d6;padding:40px 18px 0}.d b{display:block;font:italic 900 104px/.9 BC;color:#edf5ff;margin-bottom:12px}.d div:first-child b{color:#ffc430}`;
const P = corpo => pagina(1080, 1080, css, '<div class=gr></div>' + corpo);
const cab = t => `<div class=cab>${t}</div>${logo(230, 'right:135px;top:22px')}`;
const cota = (x, w, y, t) => `<div class=ct style="left:${x}px;width:${w}px;top:${y}px"><span>${t}</span></div>`;
const chao = y => `<div class=a style="left:0;right:0;top:${y}px;height:6px;background:#edf5ff"></div>`;
const GRAF = {
  zona: `<div class=a style="left:135px;top:894px;width:810px;height:72px;display:grid;grid-template-columns:3fr 4fr 3fr;font:700 34px/72px BS;text-align:center;color:#07142b"><div style="background:#38c7ff">Frio</div><div style="background:#3ddc84">Zona Ideal</div><div style="background:#ff6b4a">Passado</div></div>
<div class=a style="left:135px;top:984px;width:810px;display:grid;grid-template-columns:3fr 4fr 3fr;font:500 30px/1.2 BS;text-align:center;color:#c4d6f2"><div>perde tração</div><div>vá alinhar</div><div>gasta pneu</div></div>`,
  luz: `<div class=a style="left:135px;top:906px;width:810px;display:grid;grid-template-columns:repeat(4,1fr);gap:18px;font:700 34px/72px BS;text-align:center;color:#07142b">${['1ª', '2ª', '3ª', '4ª'].map((m, i) => `<div style="background:${i ? '#c4d6f2' : '#ffc430'}">${m}</div>`).join('')}</div><div class=a style="left:135px;top:996px;font:500 30px/1.2 BS;color:#c4d6f2">Acendeu, trocou. Uma marcha por vez.</div>`,
};
module.exports = {
  nome: 'Ficha de oficina',
  carro: ({ id, nome, frase, dados, eixo }) => { const c = CARROS[id], z = 2, x0 = 540 - c.w * z / 2;
    return P(`${cab('Carro da semana')}<div class="a t" data-fit="810,230" style="left:135px;top:160px">${nome}</div><div class=sub style="top:372px">${frase}</div>
${carro(id, { x: 540, y: 768, z, sombra: false })}${chao(768)}${cota(x0 + c.tras[0] * z, (c.frente[0] - c.tras[0]) * z, 796, eixo)}
<div class=d style="grid-template-columns:repeat(3,auto)">${dados.slice(0, 3).map(([v, r]) => `<div><b>${v}</b>${r}</div>`).join('')}</div>`); },
  x1: ({ a, b, na, nb, da, db }) => P(`${cab('X1 da rua')}
${[[a, na, da, 150], [b, nb, db, 560]].map(([id, n, d, y], i) => `<div class="a t ${i ? '' : 'ou'}" style="left:135px;top:${y}px;font-size:120px">${n}</div><div class=a style="right:135px;top:${y + 14}px;text-align:right;font:500 32px/1.3 BS;color:#c4d6f2">${d}</div>${carro(id, { x: 540, y: y + 372, z: 1.75, sombra: false })}${chao(y + 372)}`).join('')}
<div class=a style="left:0;right:0;bottom:0;height:120px;background:#ffc430;color:#1a1200;font:italic 800 54px/120px BC;text-align:center">Quem passa primeiro nos 201 m?</div>`),
  dica: ({ t1, t2, texto, graf, id }) => P(`${cab('Dica de pista')}<div class="a t" data-fit="810,170" style="left:135px;top:158px">${t1}</div><div class="a t ou" data-fit="810,170" style="left:135px;top:316px">${t2}</div><div class=sub style="top:482px">${texto}</div>
${carro(id, { x: 540, y: 850, z: 1.5, sombra: false })}${chao(850)}${GRAF[graf]}`),
  bast: ({ t1, texto, id }) => P(`${cab('Bastidores')}<div class="a t" data-fit="810,180" style="left:135px;top:160px">${t1}</div><div class=sub style="top:340px">${texto}</div>
<div class=a style="left:0;right:0;top:520px;height:560px;overflow:hidden">${carro(id, { x: 420, y: 500, z: 4, sombra: false })}${chao(500)}${cota(135, 384, 30, '1 metro = 96 pixels')}</div>`),
  c1: ({ t1, t2 }) => P(`${cab('Passo a passo')}<div class="a t" data-fit="810,260" style="left:135px;top:180px">${t1}</div><div class="a t ou" data-fit="810,260" style="left:135px;top:380px">${t2}</div>
${carro('golzera_quadrado_ap', { x: 1000, y: 900, z: 2, sombra: false })}${chao(900)}<div class=sub style="top:960px">Arraste para o lado</div>`),
  c2: ({ n, t, texto }) => P(`<div class=cab style="padding-left:135px">Fase ${n} de 4</div><div class="a t" data-fit="810,250" style="left:135px;top:170px">${t}</div><div class=sub style="top:410px;font-size:42px">${texto}</div>
${carro('golzera_quadrado_ap', { x: -80, y: 900, z: 2, sombra: false })}${chao(900)}<div class=a style="left:440px;top:770px;width:640px;height:74px;display:grid;grid-template-columns:3fr 4fr 3fr;font:700 30px/74px BS;text-align:center;color:#07142b"><div style="background:#38c7ff">Frio</div><div style="background:#3ddc84">Zona Ideal</div><div style="background:#ff6b4a">Passado</div></div>`),
  c3: ({ t1, t2, texto }) => P(`<div class="a t" data-fit="810,190" style="left:135px;top:130px">${t1}</div><div class="a t ou" data-fit="810,230" style="left:135px;top:290px">${t2}</div><div class=sub style="top:490px">${texto}</div>${carro('golzera_quadrado_ap', { x: 540, y: 830, z: 1.5, sombra: false })}${chao(830)}${logo(560, 'left:260px;bottom:34px')}`),
};
