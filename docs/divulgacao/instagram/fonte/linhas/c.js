// C · "Cartaz de arrancada": cor chapada por assunto, letra gigante e carro cortado, como lambe-lambe.
const { pagina, carro, logo, icone } = require('../comum');
const css = `.ti{color:var(--i)}.et{position:absolute;left:135px;top:70px;font:italic 800 48px/1 BC;text-transform:uppercase;letter-spacing:.02em;color:var(--i)}
.sub{position:absolute;left:135px;width:810px;font:600 40px/1.2 BS;color:var(--i)}
.fx{position:absolute;left:-40px;width:1160px;background:#090e1b;transform:skewY(-6deg)}
.pt{position:absolute;inset:0;background:radial-gradient(#0000 0 0);opacity:.16;background-image:conic-gradient(var(--i) 25%,transparent 0 50%,var(--i) 0 75%,transparent 0);background-size:24px 24px;-webkit-mask:linear-gradient(transparent 35%,#000)}`;
const P = (bg, ink, corpo) => pagina(1080, 1080, css + `body{background:${bg};--i:${ink}}`, '<div class=pt></div>' + corpo);
const ass = icone(104, 'right:135px;top:44px;border-radius:14px'), Y = '#ffc430', N = '#090e1b', C = '#38c7ff', W = '#edf5ff';
module.exports = {
  nome: 'Cartaz de arrancada',
  carro: ({ id, nome, frase, dados }) => P(Y, N, `<div class=et>Carro da semana</div>${ass}<div class="a t ti" data-fit="810,330" style="left:135px;top:176px">${nome}</div>
<div class=fx style="top:640px;height:600px"></div>${carro(id, { x: 540, y: 812, z: 2.25 })}
<div class=sub style="top:846px;color:${W}">${frase}</div><div class="a t" style="left:135px;top:974px;font-size:62px;color:${Y}">${dados.slice(0, 3).map(d => d[0] + (d[2] || '')).join(' &nbsp; ')}</div>`),
  x1: ({ a, b, na, nb }) => P(N, W, `<div class=a style="inset:0;background:${C};clip-path:polygon(0 0,100% 0,100% 42%,0 58%)"></div>
<div class="a t" data-fit="810,170" style="left:135px;top:54px;color:${N}">${na}</div>${carro(a, { x: 500, y: 526, z: 2 })}
${carro(b, { x: 590, y: 876, z: 2 })}<div class="a t" data-fit="810,160" style="left:135px;top:914px;color:${Y}">${nb}</div>
<div class="a t" style="left:790px;top:430px;font-size:210px;color:${W};-webkit-text-stroke:18px ${N};paint-order:stroke fill">X1</div>`),
  dica: ({ t1, t2, texto, id }) => P(C, N, `<div class=et>Dica de pista</div>${ass}<div class="a t ti" data-fit="810,190" style="left:135px;top:160px">${t1}</div><div class="a t" data-fit="810,190" style="left:135px;top:346px;color:${W}">${t2}</div>
<div class=sub style="top:544px">${texto}</div><div class=fx style="top:900px;height:400px"></div>${carro(id, { x: 700, y: 1010, z: 2 })}`),
  bast: ({ t1, texto, id }) => P(W, N, `<div class=et>Bastidores</div>${ass}<div class="a t ti" data-fit="810,250" style="left:135px;top:166px">${t1}</div><div class=sub style="top:326px">${texto}</div>
<div class=fx style="top:900px;height:400px"></div>${carro(id, { x: 420, y: 1044, z: 4 })}`),
  c1: ({ t1, t2 }) => P(Y, N, `<div class=et>Arraste para o lado</div>${ass}<div class="a t ti" data-fit="810,330" style="left:135px;top:176px">${t1}</div><div class="a t ti" data-fit="810,330" style="left:135px;top:400px">${t2}</div>
<div class=fx style="top:820px;height:500px"></div>${carro('golzera_quadrado_ap', { x: 1010, y: 940, z: 2.25 })}`),
  c2: ({ n, t, texto }) => P(Y, N, `<div class="a t" style="left:640px;top:430px;font-size:760px;color:#f2a41c">${n}</div><div class=et>Fase ${n}</div><div class="a t ti" data-fit="810,260" style="left:135px;top:150px">${t}</div><div class=sub style="top:390px;font-size:44px">${texto}</div>
<div class=fx style="top:820px;height:500px"></div>${carro('golzera_quadrado_ap', { x: -70, y: 940, z: 2.25 })}`),
  c3: ({ t1, t2, texto }) => P(N, W, `<div class=a style="inset:0;background:${Y};clip-path:polygon(0 0,100% 0,100% 52%,0 64%)"></div><div class="a t" data-fit="810,190" style="left:135px;top:90px;color:${N}">${t1}</div><div class="a t" data-fit="810,230" style="left:135px;top:240px;color:${N}">${t2}</div><div class=sub style="top:430px;color:${N}">${texto}</div>${logo(660, 'left:210px;bottom:110px')}`),
};
