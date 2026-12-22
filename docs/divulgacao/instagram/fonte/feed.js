// Feed de lançamento na linha C (Cartaz de arrancada): 12 posts e 3 carrosséis.
// Texto nos 780 px centrais: a grade do perfil corta os lados do quadrado.
const { pagina, carro, logo, icone, u } = require('./comum');
const Y = '#ffc430', N = '#090e1b', C = '#38c7ff', W = '#edf5ff', X0 = 150, LARG = 780;
const css = `.et{position:absolute;left:${X0}px;top:72px;font:italic 800 46px/1 BC;text-transform:uppercase;letter-spacing:.02em;color:var(--i)}
.sub{position:absolute;left:${X0}px;width:${LARG}px;font:600 40px/1.22 BS;color:var(--i);text-wrap:balance}
.fx{position:absolute;left:-40px;width:1160px;background:${N};transform:skewY(-6deg)}
.risco{position:absolute;height:12px;transform:skewX(-14deg)}
.pt{position:absolute;inset:0;opacity:.13;background:conic-gradient(var(--i) 25%,transparent 0 50%,var(--i) 0 75%,transparent 0) 0 0/24px 24px;-webkit-mask:linear-gradient(transparent 30%,#000)}`;
const P = (bg, ink, corpo) => pagina(1080, 1080, css + `body{background:${bg};--i:${ink}}`, '<div class=pt></div>' + corpo);
const ass = icone(100, `right:${X0}px;top:46px;border-radius:14px`);
/** Título: topo da caixa em px, tamanho máximo, cor. Ajusta sozinho à largura. */
const T = (top, max, txt, cor = 'var(--i)', larg = LARG, left = X0) => `<div class="a t" data-fit="${larg},${max}" style="left:${left}px;top:${top}px;color:${cor}">${txt}</div>`;
const S = (top, txt, cor, larg, extra = '') => `<div class=sub style="top:${top}px;${cor ? `color:${cor};` : ''}${larg ? `width:${larg}px;` : ''}${extra}">${txt}</div>`;
const fx = (top, cor = N, h = 700) => `<div class=fx style="top:${top}px;height:${h}px;background:${cor}"></div>`;
const et = (t, cor) => `<div class=et style="${cor ? `color:${cor}` : ''}">${t}</div>`;
const peca = (arq, z, w, x, y, extra = '') => `<img class=a src="${u(`arte/pecas/${arq}.png`)}" style="width:${w * z}px;left:${x}px;top:${y}px;${extra}">`;

// fumaça do jogo: tufo de 16 x 16 com a borda pontilhada
const tufo = (() => { let r = ''; for (let j = 0; j < 16; j++) for (let i = 0; i < 16; i++) { const d = Math.hypot(i - 7.5, j - 7.5); if (d < 5.2 || (d < 7.6 && !((i + j) & 1))) r += `<rect x="${i}" y="${j}" width="1" height="1"/>`; } return 'data:image/svg+xml,' + encodeURIComponent(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 16 16" width="64" height="64" fill="#fff" shape-rendering="crispEdges">${r}</svg>`); })();
function fumaca(x, y, n = 26, larg = 420, alto = 150, a = .5) {
  let s = 7; const r = () => (s = (s * 16807) % 2147483647) / 2147483647; let h = '';
  for (let i = 0; i < n; i++) { const k = i / n, t = 60 + k * 150 + r() * 50; h += `<img class=a src="${tufo}" style="width:${t}px;left:${x - k * larg - t / 2 + r() * 40}px;top:${y + 6 - t - k * alto * r()}px;opacity:${a * (1 - k * .75)}">`; }
  return h;
}
const riscos = (y0, y1, n = 16, cor = [Y, C, W]) => { let s = 5; const r = () => (s = (s * 16807) % 2147483647) / 2147483647; let h = ''; for (let i = 0; i < n; i++) { const w = 120 + r() * 420; h += `<div class=risco style="left:${r() * 1080 - 200}px;top:${y0 + (y1 - y0) * r()}px;width:${w}px;height:${4 + r() * 9}px;opacity:${.35 + r() * .5};background:linear-gradient(90deg,transparent,${cor[i % cor.length]})"></div>`; } return h; };
/** Pinheirinho do jogo com as luzes pintadas: {alinhado, amarelo: 0 a 3, verde, vermelho}. */
function pinheirinho(x, chao, z, l = {}) {
  const bola = (cx, cy, r, cor, halo) => `<div class=a style="left:${x + (cx - r) * z}px;top:${chao - (cy + r) * z}px;width:${2 * r * z}px;height:${2 * r * z}px;border-radius:50%;background:${cor};${halo ? `box-shadow:0 0 ${18 * z}px ${6 * z}px ${halo}` : ''}"></div>`;
  let h = peca('pinheirinho', z, 120, x, chao - 320 * z);
  for (const cx of [32, 88]) {
    for (const cy of [296, 274]) h += bola(cx, cy, 8, l.alinhado ? '#fff2b0' : '#3a3626', l.alinhado && '#ffe69699');
    [244, 214, 184].forEach((cy, i) => { h += bola(cx, cy, 12, l.amarelo > i ? '#ffc21a' : '#40300c', l.amarelo > i && '#ffb41e99'); });
    h += bola(cx, 154, 10, l.verde ? '#4dff7a' : '#0e3018', l.verde && '#46ff78aa') + bola(cx, 132, 8, l.vermelho ? '#ff3b30' : '#3a1010', l.vermelho && '#ff3b30aa');
  }
  return h;
}

// ------------------------------------------------------------------ moldes
const semana = ({ id, nome, frase, dados, max = 330, z = 2.1 }) => P(Y, N, `${et('Carro da semana')}${ass}${T(178, max, nome)}${fx(640)}${carro(id, { x: 540, y: 812, z })}
${S(850, frase, W)}<div class="a t" data-fit="${LARG},62" style="left:${X0}px;top:978px;color:${Y}">${dados.join(' &nbsp; ')}</div>`);
const semanaNoite = ({ id, nome, frase, dados, max = 330, z = 2.1 }) => P(N, W, `${et('Carro da semana', Y)}${ass}${T(178, max, nome, Y)}${fx(640, C)}${carro(id, { x: 540, y: 812, z })}
${S(850, frase, N)}<div class="a t" data-fit="${LARG},62" style="left:${X0}px;top:978px;color:${N}">${dados.join(' &nbsp; ')}</div>`);
const x1 = ({ a, b, na, nb, z = 1.9 }) => P(N, W, `<div class=a style="inset:0;background:${C};clip-path:polygon(0 0,100% 0,100% 42%,0 58%)"></div>
${T(56, 165, na, N)}${carro(a, { x: 490, y: 520, z })}${carro(b, { x: 590, y: 868, z })}${T(912, 160, nb, Y)}
<div class="a t" style="left:772px;top:424px;font-size:200px;color:${W};-webkit-text-stroke:18px ${N};paint-order:stroke fill">X1</div>`);
const dica = ({ t1, t2, texto, id, extra = '', x = 690, z = 2 }) => P(C, N, `${et('Dica de pista')}${ass}${T(164, 185, t1)}${T(346, 185, t2, W)}${S(546, texto)}${fx(900)}${extra}${carro(id, { x, y: 1010, z })}`);

// ------------------------------------------------------------------ 12 posts
const posts = {
  '01-abertura': P(N, W, `${logo(780, `left:${X0}px;top:84px`)}<div class="a t" style="left:0;width:1080px;text-align:center;top:372px;font-size:74px;font-weight:800">Os carros do Brasil na reta</div>
${fx(560, Y, 330)}${carro('golzera_quadrado_ap', { x: 965, y: 690, z: 1.5 })}${carro('fusqueta_1600', { x: 130, y: 740, z: 1.5 })}${carro('opalao_4100', { x: 560, y: 838, z: 2.05 })}
<div class="a t" style="left:0;width:1080px;text-align:center;top:938px;font-size:66px;font-weight:800;color:${C}">Em breve, grátis no Android</div>`),
  '02-carro-opalao': semana({ id: 'opalao_4100', nome: 'Opalão 4100', frase: 'Seis cilindros em linha. Torque de trator e bloco que aguenta desaforo.', dados: ['135 cv', '28,5 kgfm', '1.180 kg', '1975'] }),
  '03-x1-fusqueta-chevettao': x1({ a: 'fusqueta_1600', b: 'chevettao_tubarao', na: 'Fusqueta', nb: 'Chevettão' }),
  '04-dica-pneu-frio': dica({ t1: 'Pneu frio', t2: 'não larga', texto: 'Segure o burnout até a Zona Ideal e vá alinhar. Frio perde tração, passado gasta pneu.', id: 'chevettinho_sr', x: 730, extra: fumaca(480, 1010, 26, 430, 120) }),
  '05-carro-golzera': semana({ id: 'golzera_quadrado_ap', nome: 'Golzera', frase: 'O quadrado que é base de muita preparação. Aceita turbina como ninguém.', dados: ['96 cv', '15,2 kgfm', '900 kg', '1989'], z: 2.2 }),
  '06-x1-monzao-uninho': x1({ a: 'monzao_sr', b: 'uninho_bota', na: 'Monzão', nb: 'Uninho' }),
  '07-bastidores-pixel': P(W, N, `${et('Bastidores')}${ass}${T(170, 250, 'Pixel por pixel')}${S(318, 'Cada metro do carro vira 96 pixels. <span style="white-space:nowrap">Entre-eixos</span>, roda e teto saem em escala.')}${fx(900)}${carro('fusqueta_1600', { x: 420, y: 1044, z: 4 })}`),
  '08-carro-brasilinha': semanaNoite({ id: 'brasilinha_1600', nome: 'Brasilinha', frase: 'Motor a ar lá atrás e espaço para a família toda. Leve e boa de tração.', dados: ['60 cv', '11,7 kgfm', '890 kg', '1978'], z: 2.2 }),
  '09-dica-largada': P(C, N, `${et('Dica de pista')}${ass}${T(164, 185, 'Queimou?')}${T(346, 185, 'Depende', W)}${S(546, 'Em pista oficial, sair antes do verde desclassifica. Na Reta 011, vale o combinado.', null, 520)}${fx(900)}${carro('monzao_sr', { x: 330, y: 1010, z: 2 })}${pinheirinho(716, 1010, 1.55, { alinhado: 1, vermelho: 1 })}`),
  '10-x1-opalao-mavericao': x1({ a: 'opalao_4100', b: 'mavericao_v8', na: 'Opalão', nb: 'Mavericão', z: 1.8 }),
  '11-carro-omegao': semana({ id: 'omegao_cd', nome: 'Omegão', frase: 'Sedã de luxo com o <span style="white-space:nowrap">seis-em-linha</span> do Opalão, agora com injeção.', dados: ['168 cv', '29,1 kgfm', '1.449 kg', '1995'], z: 2 }),
  '12-qual-voce-leva': P(Y, N, `${et('Garagem nova')}${ass}${T(166, 300, 'R$ 14.000')}${S(374, 'É o que você tem para começar a carreira. Qual você leva?')}
${[['brasilinha_1600', 'Brasilinha', '7.500', 0, 0], ['chevettao_tubarao', 'Chevettão', '8.000', 1, 0], ['uninho_bota', 'Uninho', '12.000', 0, 1], ['monzao_sr', 'Monzão', '14.000', 1, 1]].map(([id, n, p, i, j]) => `<div class=a style="left:${150 + i * 400}px;top:${506 + j * 272}px;width:380px;height:252px;background:${N}"></div>${carro(id, { x: 340 + i * 400, y: 662 + j * 272, z: .92 })}<div class="a t" style="left:${168 + i * 400}px;top:${694 + j * 272}px;font-size:44px;color:${W}">${n}</div><div class="a t" style="right:${568 - i * 400}px;top:${694 + j * 272}px;font-size:44px;color:${Y}">${p}</div>`).join('')}`),
};

// ------------------------------------------------------------------ carrosséis
const G = 'golzera_quadrado_ap', num = (n, cor, top = 420, left = 610) => `<div class="a t" style="left:${left}px;top:${top}px;font-size:700px;color:${cor}">${n}</div>`;
const fase = (n, t, texto, miolo) => P(Y, N, `${num(n, '#f2b01f', 330, 560)}${et('Fase ' + n)}${T(150, 235, t)}${S(384, texto)}${fx(820)}${miolo}`);
const quatro = [
  P(Y, N, `${et('Arraste para o lado')}${ass}${T(184, 320, 'A puxada')}${T(410, 320, 'em 4 fases')}${fx(820)}${fumaca(740, 940, 36, 640, 190, .62)}${carro(G, { x: 1010, y: 940, z: 2.2, giro: 20 })}`),
  fase(1, 'Burnout', 'Segure o acelerador para esquentar o pneu. Entrou na Zona Ideal, vá para a linha.', carro(G, { x: -70, y: 940, z: 2.2, giro: 20 })),
  fase(2, 'Pinheirinho', 'Segure o freio para acender o Stage, suba o giro e solte no verde.', carro(G, { x: 330, y: 940, z: 2.05 }) + pinheirinho(790, 940, 1.45, { alinhado: 1, amarelo: 3 })),
  fase(3, 'Puxada', 'O acelerador é automático. Seu trabalho é trocar de marcha quando a luz acender.', riscos(640, 1000, 22, [N, W, C]) + carro(G, { x: 560, y: 940, z: 2.2, giro: 40 })),
  fase(4, 'Frenagem', 'Cruzou a linha, o carro freia sozinho. Se tiver paraquedas, ele abre sozinho também.', carro(G, { x: 1010, y: 940, z: 2.2 })),
  P(N, W, `<div class=a style="inset:0;background:${Y};clip-path:polygon(0 0,100% 0,100% 50%,0 62%)"></div>${T(96, 190, 'Em qual fase', N)}${T(262, 230, 'você perde?', N)}${S(462, 'Conte nos comentários.', N)}${carro(G, { x: -70, y: 940, z: 2.2 })}${logo(560, 'left:430px;bottom:150px')}`),
];
const erro = (n, t1, t2, grande, legenda, texto, miolo = '', larg = 780) => P(C, N, `${et(`Erro ${n} de 5`)}${T(142, 118, t1)}${T(258, 118, t2, W)}<div class="a t" data-fit="${LARG},215" style="left:${X0}px;top:408px">${grande}</div>${S(628, legenda, null, null, 'font-weight:700')}${S(684, texto, null, larg, 'font-size:36px')}${fx(900)}${miolo}`);
const cinco = [
  P(C, N, `${et('Arraste antes de gastar')}${ass}${T(184, 320, '5 erros')}${T(420, 320, 'de preparação', W)}${S(600, 'Peça cara no lugar errado deixa o carro mais lento. Medimos no simulador do jogo.')}${fx(870)}${carro('chevettao_tubarao', { x: 1010, y: 990, z: 2.1 })}`),
  erro(1, 'Turbina grande', 'em motor pequeno', '125 <span style="font-size:.6em">vira</span> 97 cv', 'Chevettão 1.4, etanol, 1,2 bar', 'Falta escape para girar a turbina. Com a média, o mesmo motor faz 125 cv.', carro('chevettao_tubarao', { x: -70, y: 990, z: 2.1 })),
  erro(2, 'Muita pressão', 'no miolo original', '57% <span style="font-size:.6em">de quebra</span>', 'Golzera a 2,2 bar, por puxada', 'Até 1,0 bar o risco é zero. E passar disso nem deixou o carro mais rápido.', carro(G, { x: 1010, y: 1000, z: 2.1 }), 440),
  erro(3, 'Potência demais', 'no pneu de rua', '+1,25 seg', 'Golzera de 195 cv nos 201 m', '10,52 s com pneu de rua, 9,27 s com radial largo. O resto virou fumaça.', carro(G, { x: -70, y: 1000, z: 2.1 })),
  erro(4, 'Ponto adiantado', 'na gasolina', '28% <span style="font-size:.6em">de quebra</span>', 'Uninho turbo a 1,0 bar, 4 graus a mais', 'Rende só 11 cv e a chance de quebrar o motor fica 7 vezes maior.', carro('uninho_bota', { x: 1010, y: 1000, z: 2.1 }), 460),
  erro(5, 'Metanol', 'na injeção original', '84 <span style="font-size:.6em">vira</span> 65 cv', 'Uninho aspirado, só trocando o combustível', 'O metanol pede muito mais combustível, e os bicos de fábrica não dão conta.', carro('uninho_bota', { x: -70, y: 1000, z: 2.1 })),
  P(N, W, `<div class=a style="inset:0;background:${C};clip-path:polygon(0 0,100% 0,100% 50%,0 62%)"></div>${T(96, 200, 'Qual desses', N)}${T(262, 230, 'você já fez?', W)}${S(462, 'Pode ser no jogo ou na vida. Salve para a próxima montagem.', N)}${logo(640, 'left:220px;bottom:130px')}`),
];
const nivel = (n, nome, texto, id, y, z = 1.35, noite) => { const topo = y === 0; return `<div class="a t" style="left:${topo ? 590 : 590}px;top:${y + 20}px;font-size:470px;color:${topo ? '#f2b01f' : '#131b30'}">${n}</div><div class="a et" style="top:${y + 72}px;color:${topo ? N : C}">Nível ${n}</div>${T(y + 126, 130, nome, topo ? N : Y, 620)}${S(y + 254, texto, topo ? N : W, 560, 'font-size:36px')}${carro(id, { x: topo ? 800 : 780, y: y + (topo ? 480 : 494), z })}`; };
const par = (a, b) => P(N, W, `<div class=a style="inset:0;background:${Y};clip-path:polygon(0 0,100% 0,100% 47%,0 53%)"></div>${nivel(...a, 0)}${nivel(...b, 540)}`);
const lenda = [
  P(N, W, `${et('Arraste para subir', Y)}${ass}${T(166, 250, 'Da rua', Y)}${T(398, 250, 'à lenda', W)}${S(626, 'A carreira tem 6 níveis e 48 puxadas. Em cada nível, 4 na rua e 4 em pista oficial.')}${fx(890, Y, 700)}${carro('fusqueta_1600', { x: 540, y: 1000, z: 1.85 })}`),
  par([1, 'Estreante', 'Carro original ainda ganha as primeiras.', 'chevettinho_sr'], [2, 'Amador', 'Sem mexer no carro, já não dá mais.', 'chevettao_tubarao']),
  par([3, 'Regional', 'Aspirado forte entra no jogo.', 'golzera_quadrado_ap'], [4, 'Nacional', 'A partir daqui, todo mundo pensa em turbo.', 'monzao_sr']),
  par([5, 'Elite', 'Turbo forte e piloto profissional do outro lado.', 'opalao_4100'], [6, 'Lenda', 'Só bólido. A última é a Rei da Reta, 402 m.', 'mavericao_v8']),
  P(Y, N, `${T(110, 200, 'Com qual carro')}${T(262, 230, 'você começa?')}${S(452, 'Escreva o apelido dele nos comentários.')}${fx(640)}${logo(700, 'left:190px;bottom:130px')}`),
];
const carrosseis = { 'c1-puxada-em-4-fases': quatro, 'c2-5-erros-de-preparacao': cinco, 'c3-da-rua-a-lenda': lenda };
module.exports = { posts, carrosseis, pinheirinho, peca, fumaca, tufo };
