// Peças comuns às linhas visuais: página base, carro montado com a arte real, logo.
const fs = require('fs'), path = require('path');
const F = __dirname, u = p => 'file://' + path.join(F, p);
const CARROS = JSON.parse(fs.readFileSync(path.join(F, 'arte/carros.json')));
const faces = [['BC', 700, 'italic', 'bc700'], ['BC', 800, 'italic', 'bc800'], ['BC', 900, 'italic', 'bc900'],
  ['BS', 500, 'normal', 'bs500'], ['BS', 600, 'normal', 'bs600'], ['BS', 700, 'normal', 'bs700']]
  .map(([f, w, s, a]) => `@font-face{font-family:${f};font-weight:${w};font-style:${s};src:url(${u(`fontes/${a}.woff2`)})}`).join('');
const pagina = (w, h, css, corpo) => `<!doctype html><meta charset=utf8><style>${faces}
*{box-sizing:border-box;margin:0}body{width:${w}px;height:${h}px;position:relative;overflow:hidden;font:600 34px/1.25 BS;color:#edf5ff;background:#090e1b}
img{image-rendering:pixelated;display:block}.a{position:absolute}.t{font-family:BC;font-weight:900;font-style:italic;text-transform:uppercase;line-height:.86;letter-spacing:-.005em;white-space:nowrap}
.logo{position:absolute;image-rendering:auto}${css}</style><body>${corpo}
<script>for(const e of document.querySelectorAll('[data-fit]')){const [w,max]=e.dataset.fit.split(',').map(Number);e.style.display='inline-block';e.style.fontSize='100px';const r=e.offsetWidth;e.style.fontSize=Math.min(max||999,100*w/r)+'px'}</script>`;
/** Carro com a linha do chão em y e o centro em x. flip = virado para a esquerda; giro = graus da roda. */
function carro(id, { x, y, z = 2, flip = false, giro = 0, cls = '', sombra = true, extra = '' }) {
  const c = CARROS[id], roda = ([rx, ry]) => `<img class=a src="${u(`arte/carros/${id}_roda.png`)}" style="width:${c.roda * z}px;left:${(rx - c.roda / 2) * z}px;top:${(ry - c.roda / 2) * z}px;transform:rotate(${giro}deg)">`;
  return `<div class="a ${cls}" style="width:${c.w * z}px;height:${c.h * z}px;left:${x - c.w * z / 2}px;top:${y - c.solo * z}px;${flip ? 'transform:scaleX(-1);' : ''}${extra}">
${sombra ? `<div class=a style="left:3%;right:3%;top:${c.solo * z - 7 * z}px;height:${10 * z}px;background:#0007;clip-path:polygon(3% 20%,97% 20%,100% 50%,96% 100%,4% 100%,0 50%)"></div>` : ''}
<img class=a src="${u(`arte/carros/${id}_corpo.png`)}" style="width:100%">${roda(c.tras)}${roda(c.frente)}</div>`;
}
const cena = (arq, z, x, y, extra = '') => `<img class=a src="${u('arte/' + arq)}" style="transform-origin:0 0;transform:translate(${x}px,${y}px) scale(${z});max-width:none;${extra}">`;
const logo = (w, css) => `<img class=logo src="file://${path.join(F, '../../racha-brasil-logo.png')}" style="width:${w}px;${css}">`;
const icone = (w, css) => `<img class=logo src="file://${path.join(F, '../../racha-brasil-icone-512.png')}" style="width:${w}px;${css}">`;
module.exports = { u, CARROS, pagina, carro, cena, logo, icone };
