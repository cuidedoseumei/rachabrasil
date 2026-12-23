// Stories na linha A: fundo desenhado por cenas.js (fundos/*.png) e letreiro por cima.
// Área livre: 250 px em cima e 340 px embaixo ficam sem texto; a faixa de y 1330 a 1570 é da figurinha.
const { pagina, logo } = require('./comum');
const css = `.t{text-align:center;left:90px;width:900px}.ti{color:#edf5ff;-webkit-text-stroke:16px #060912;paint-order:stroke fill;filter:drop-shadow(0 8px 0 #060912)}.ou{color:#ffc430}.ci{color:#38c7ff}
.fxw{position:absolute;left:0;width:1080px;display:flex;justify-content:center;gap:8px}.fx{height:70px;padding:0 40px;font:italic 800 42px/72px BC;letter-spacing:.08em;text-transform:uppercase;color:#1a1200;background:linear-gradient(#ffe07a,#ffc430 45%,#f29a20);clip-path:polygon(17px 0,100% 0,calc(100% - 17px) 100%,0 100%)}.fx+i{width:30px;height:70px;background:#38c7ff;clip-path:polygon(56% 0,100% 0,44% 100%,0 100%)}
.s{position:absolute;left:110px;width:860px;text-align:center;font:600 44px/1.25 BS;color:#edf5ff;text-shadow:0 0 16px #060912,0 3px 0 #060912;text-wrap:balance}
`;
const faixa = (y, t) => `<div class=fxw style="top:${y}px"><div class=fx>${t}</div><i></i></div>`;
const T = (y, max, t, cls = '') => `<div class="a t" style="top:${y}px"><span class="ti ${cls}" data-fit="860,${max}">${t}</span></div>`;
const st = (fundo, corpo) => pasta => [1080, 1920, pagina(1080, 1920, css, `<img class=a src="file://${pasta}/fundos/${fundo}.png" style="width:1080px;left:0;top:0">${corpo}`)];
const resultado = (fundo, quem, t1, t2) => st(fundo, `${faixa(270, 'Resultado do X1')}${T(372, 190, 'Deu ' + quem, 'ou')}${T(560, 110, `${t1} x ${t2}`)}<div class=s style="top:1400px">Carros originais, 201 m na Reta 011, no simulador do jogo.</div>`);
module.exports = {
  '1-abertura': st('s1', `${T(290, 190, 'Vai ter')}${T(460, 230, 'arrancada', 'ou')}<div class=s style="top:1350px;font-size:48px">Siga para conhecer os carros do jogo antes do lançamento.</div>${logo(400, 'left:340px;top:1488px')}`),
  '2-quiz-do-pneu': st('s2', `${faixa(270, 'Teste rápido')}${T(384, 170, 'Qual pneu')}${T(540, 170, 'larga melhor?', 'ou')}`),
  '3-enquete-x1': st('s3', `${faixa(270, 'Quem passa primeiro?')}${T(372, 165, 'Fusqueta')}${T(514, 165, 'ou Chevettão?', 'ou')}`),
  '4-resultado-fusqueta-chevettao': resultado('s4', 'Fusqueta', '13,13 s', '14,08 s'),
  '4b-resultado-monzao-uninho': resultado('s4b', 'Monzão', '12,40 s', '12,78 s'),
  '4c-resultado-opalao-mavericao': resultado('s4c', 'Mavericão', '13,14 s', '13,35 s'),
  '5-carro-da-semana-opalao': st('s5', `${faixa(270, 'Carro da semana')}${T(380, 230, 'Opalão 4100')}<div class=s style="top:596px">Seis cilindros em linha e torque de trator.</div>
<div class=a style="top:700px;left:110px;width:860px;display:flex;justify-content:space-between;font:600 34px/1 BS;color:#b9c8e2;text-align:center">${[['135', 'cv'], ['28,5', 'kgfm'], ['1.180', 'kg'], ['1975', 'ano']].map(([v, r]) => `<div><div style="font:italic 900 92px/1 BC;color:#ffc430">${v}</div>${r}</div>`).join('')}</div>`),
  '6-em-breve': st('s6', `${logo(860, 'left:110px;top:290px')}${T(1290, 100, 'Em breve')}${T(1390, 150, 'Grátis no Android', 'ou')}`),
};
