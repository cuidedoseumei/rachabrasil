// Reels e fundos dos stories na linha A (Noite de racha), com a arte do jogo e o motor do MidiaStudio.
// Não simula tela do jogo: nada de painel, botão ou medidor.
'use strict';
const L = 1080, A = 1920, FPS = 30, G = document.getElementById('t').getContext('2d');
G.imageSmoothingEnabled = false;
const RETA = 'reta_011', AERO = 'aeroporto_abandonado', POSTO = 'posto_noite';
let TEL = {}, R = null;

async function abre(nome) {
  for (const w of [800, 900]) { const f = new FontFace('BC', `url(/fontes/bc${w}.woff2)`, { weight: w, style: 'italic' }); await f.load(); document.fonts.add(f); }
  const f = new FontFace('BS', 'url(/fontes/bs600.woff2)', { weight: 600 }); await f.load(); document.fonts.add(f);
  R = ROTEIROS[nome]; await carrega({ carros: R.carros, cenas: R.cenas });
  for (const id of R.telemetria || []) TEL[id] = await (await fetch(`/arte/telemetria/${id}.json`)).json();
  // no celular as pistas de rua ficam escuras demais: clareia só o cenário, não os carros
  for (const [id, k] of [[RETA, 1.75], [AERO, 1.45]]) { const c = Kit.cenas[id]; if (c && !c.claro) { const x = tela(c.atlas.width, c.atlas.height); x.filter = `brightness(${k})`; x.drawImage(c.atlas, 0, 0); c.atlas = x.canvas; c.claro = 1; c.ceuTopo = c.ceuTopo.map(v => v * k); c.ceuBase = c.ceuBase.map(v => v * k); } }
  if (R.abre) await R.abre(); return R.dur;
}
async function dados(tipo, q) { const b = await new Promise(r => G.canvas.toBlob(r, tipo, q)), a = new Uint8Array(await b.arrayBuffer()); let s = ''; for (let i = 0; i < a.length; i += 32768) s += String.fromCharCode.apply(null, a.subarray(i, i + 32768)); return btoa(s); }
async function quadro(i, tipo = 'image/jpeg') { G.save(); G.globalAlpha = 1; R.desenha(i / FPS, i); G.restore(); return dados(tipo, .95); }

// ------------------------------------------------------------------ texto e acabamento
/** Letreiro: contorno escuro como na logo. o = {tam, larg, cor, x, alinha, peso, contorno, a} */
function txt(s, y, o = {}) {
  let tam = o.tam || 120; const x = o.x ?? L / 2; G.save(); G.globalAlpha = limita(o.a ?? 1); if (!G.globalAlpha) return G.restore();
  const fonte = () => G.font = o.bs ? `600 ${tam}px BS` : `italic ${o.peso || 900} ${tam}px BC`; fonte();
  const T = o.bs ? s : s.toUpperCase(), w = G.measureText(T).width; if (o.larg && w > o.larg) { tam *= o.larg / w; fonte(); }
  G.textAlign = o.alinha || 'center'; G.textBaseline = 'alphabetic'; G.lineJoin = 'round';
  if (o.contorno !== 0) { G.lineWidth = o.contorno || tam * .15; G.strokeStyle = COR.fundo; G.strokeText(T, x, y + tam * .05); G.strokeText(T, x, y); }
  G.fillStyle = o.cor || COR.texto; G.fillText(T, x, y); G.restore(); return tam;
}
/** Entrada do letreiro: escala de 1,25 para 1 em 0,18 s, e saída por transparência. */
function bate(t, de, ate, s, y, o = {}) {
  if (t < de || t > ate) return; const p = sai((t - de) / .18), k = 1.25 - .25 * p, a = Math.min(p, passo(ate - t, 0, .15));
  G.save(); G.translate(L / 2, y); G.scale(k, k); G.translate(-L / 2, -y); txt(s, y, { ...o, a }); G.restore();
}
function tarja(s, y, o = {}) { // faixa dourada da logo
  const tam = o.tam || 52, a = o.a ?? 1; if (a <= 0) return; G.save(); G.globalAlpha = a; G.font = `italic 800 ${tam}px BC`; const w = G.measureText(s.toUpperCase()).width + tam * 1.3, h = tam * 1.5, x = L / 2 - w / 2 - h * .12;
  faixa(G, x, y, w, h, ouro(G, y, h)); faixa(G, x + w + 10, y, 16, h, COR.ciano); G.fillStyle = COR.escuro; G.textAlign = 'center'; G.textBaseline = 'middle'; G.fillText(s.toUpperCase(), L / 2 + 2, y + h * .54); G.restore();
}
/** Clima de noite por cima da cena, e escuro em cima e embaixo para o texto. */
function noite(topo = .9, base = .85, v = .6) {
  brilho(G, L, A, .42); G.save(); G.globalCompositeOperation = 'soft-light'; G.fillStyle = 'rgba(30,60,150,.4)'; G.fillRect(0, 0, L, A); G.restore();
  degrade(G, 0, 0, 0, A, L, A, [0, topo], [.17, topo * .86], [.36, 0], [.74, 0], [1, base]); vinheta(G, L, A, v);
}
const escuro = a => { if (a > 0) { G.fillStyle = `rgba(6,9,18,${limita(a)})`; G.fillRect(0, 0, L, A); } };
const clarao = (a, cor = '237,245,255') => { if (a > 0) { G.fillStyle = `rgba(${cor},${limita(a)})`; G.fillRect(0, 0, L, A); } };
const aviso = (t, de = 0) => txt('Animação com a arte do jogo. Não é gravação.', 1540, { bs: 1, tam: 32, cor: '#b9c8e2', a: Math.min(passo(t, de, de + .3), 1) });
function assina(t, de, linha = 'Em breve, grátis no Android') { // fecho: igual nos quatro
  const p = sai((t - de) / .35); if (p <= 0) return; escuro(p * .72); logo(G, L / 2, 640 - (1 - p) * 60, 900 * (1.12 - .12 * p), p); txt(linha, 1090, { tam: 78, peso: 800, cor: COR.ciano, a: passo(t, de + .3, de + .6) });
}
const semCarro = ids => (k, p) => p.g === 'encostado' || ids.some(id => k.includes('carro_' + id + '_'));

/** Telemetria no instante t depois da largada: posição, velocidade, giro, patinagem. */
function tele(id, t) {
  const q = TEL[id].q; if (t <= 0) return { x: 0, v: 0, rpm: TEL[id].largada, slip: 0, a: 0, g: 1 };
  const i = Math.min(q.length - 1, t * 60), a = q[Math.floor(i)], b = q[Math.min(q.length - 1, Math.floor(i) + 1)], f = i - Math.floor(i), m = k => mistura(a[k], b[k], f);
  const resto = Math.max(0, t - (q.length - 1) / 60); return { x: m(1) + resto * m(2), v: m(2), rpm: m(3), g: a[4], slip: m(6), a: m(7) };
}
/** Um carro com roda girando de verdade: gira pelo quanto andou, mais o que patinou. */
class Piloto {
  constructor(id, y, o) { this.id = id; this.y = y; this.o = o; this.giro = 0; this.extra = 0; this.x = 0; this.v = 0; this.farol = 1; }
  poe(x, v, dt, patina = 0, acel = 0) {
    const k = Kit.carros[this.id], w = v / k.raioRodaM * (1 + patina); this.giro += w * dt; this.borra = Math.min(1.4, w * dt); this.x = x; this.v = v; this.fumaca = patina;
    this.empina = limita(acel / 9.8, -.4, .7) * .03; return this;
  }
}

// ------------------------------------------------------------------ R1 · a noite no posto
const R1 = {
  dur: 16, carros: ['fusqueta_1600', 'opalao_4100', 'golzera_quadrado_ap'], cenas: [POSTO],
  abre() { this.eu = new Piloto('fusqueta_1600', -1.55, 49); this.vis = new Piloto('golzera_quadrado_ap', -2.6, 72); },
  desenha(t) {
    // três planos: carros parados, a turma, a chegada
    const plano = t < 4.2 ? 0 : t < 8.4 ? 1 : 2, l = t - [0, 4.2, 8.4][plano], dt = 1 / FPS;
    const cam = [{ x: mistura(-13.4, -6.6, suave(l / 4.6) * .6 + l / 4.6 * .4), y: .9, s: 215 }, { x: mistura(9.8, 5.4, l / 4.2), y: .45, s: 300 }, { x: mistura(-2.4, .15, suave(l / 2.8)), y: .95, s: mistura(196, 214, suave(l / 5)) }][plano];
    const cs = [];
    if (plano === 0) cs.push(this.vis.poe(-20 + l * 5.2, 5.2, dt));
    if (plano === 2) { const u = passo(l, 0, 2.7), x = -8.5 * Math.pow(1 - u, 2); cs.push(this.eu.poe(x, l < 2.7 ? 17 / 2.7 * (1 - u) : 0, dt)); this.eu.farol = l > 4.1 && l < 4.2 ? .15 : l > 4.3 && l < 4.4 ? .15 : 1; }
    cena(G, Kit.cenas[POSTO], { W: L, H: A, s: cam.s, x: cam.x, y: cam.y }, t, { semLargada: true, dt, carros: cs, esconde: plano === 2 ? semCarro(['fusqueta_1600']) : (k, p) => p.g === 'encostado' });
    noite(.92, .9);
    bate(t, .35, 4.1, 'Sexta à noite', 330, { tam: 150, larg: 860 }); bate(t, 1.5, 4.1, 'no posto', 485, { tam: 150, larg: 860, cor: COR.dourado });
    bate(t, 4.4, 8.3, 'Todo mundo', 330, { tam: 150, larg: 860 }); bate(t, 5.3, 8.3, 'tem um carro favorito', 460, { tam: 130, larg: 860, cor: COR.dourado });
    bate(t, 8.8, 13, 'Qual é o seu?', 390, { tam: 190, larg: 860 });
    if (t < 13) aviso(t, .4); for (const c of [4.2, 8.4]) escuro(1 - Math.abs(t - c) / .1); escuro(1 - t / .3); assina(t, 13);
  }
};

// ------------------------------------------------------------------ R2 · X1 com a corrida inteira do simulador
const VERDE = 4.2, R2 = {
  dur: 24, carros: ['fusqueta_1600', 'chevettao_tubarao'], cenas: [RETA], telemetria: ['fusqueta_1600', 'chevettao_tubarao'],
  abre() { this.b = new Piloto('chevettao_tubarao', 1, 12); this.a = new Piloto('fusqueta_1600', -1, 52); this.f = new Fumaca(); },
  desenha(t) {
    const dt = 1 / FPS, l = t - VERDE;
    for (const c of [this.b, this.a]) {
      const k = Kit.carros[c.id], bico = k.comprimentoM / 2 + .25, q = tele(c.id, l - .05);
      if (l < 0) { const u = passo(t, .2, 2.2), x = -bico - 6 * Math.pow(1 - u, 3); c.poe(x, u < 1 ? 18 / 2 * Math.pow(1 - u, 2) : 0, dt); c.balanco = t > 2.4 ? Math.round(Math.sin(t * 60 + c.y) * .6) : 0; }
      else { c.poe(q.x - bico, q.v, dt, q.slip, q.a); c.balanco = 0; if ((q.slip > .08 || l < .5) && this.f.r() < .8) this.f.solta(c.x + k.traseiro[0], c.y, q.v, Math.max(.4, q.slip), c.o + 4); }
    }
    this.f.anda(dt);
    // direção de corrida: largada, o líder, quem ficou, o líder de novo e a linha de chegada parada
    const lado = Math.min(1.1, (this.a.x - this.b.x) / 2), corte = [4.6, 7.4, 10.4, 12.2], k = corte.filter(c => l >= c).length, trem = l > 0 && l < .4 ? Math.sin(l * 70) * .03 : 0;
    const cam = l < 0 ? mistura(-1.9, -1.3, suave(t / VERDE)) : [mistura(-1.3, this.a.x - lado + .2, suave(l / 1.4)), this.a.x - .3 + (l - 4.6) * .25, this.b.x + .4, this.a.x + .9 - (l - 10.4) * .4, 200.6][k];
    cena(G, Kit.cenas[RETA], { W: L, H: A, s: l < 0 ? mistura(196, 214, suave(t / VERDE)) : [mistura(214, 184, suave(l / 2)), 200, 212, 206, 172][k], x: cam + trem, y: [.72, .55, .9, .55, .75][l < 0 ? 0 : k] }, t,
      { dt, carros: [this.b, this.a], fumaca: this.f, torcida: l < 0 ? .5 : 1, luzes: { verde: l > 0, amarelo: t > VERDE - 1 ? 3 : 0 } });
    noite(.95, .9);
    bate(t, .3, 3, 'Fusqueta', 330, { tam: 190, larg: 860 }); bate(t, .9, 3, 'x Chevettão', 495, { tam: 160, larg: 860, cor: COR.dourado });
    bate(t, 3.1, VERDE + .1, 'Já escolheu?', 400, { tam: 170, larg: 860 }); bate(t, VERDE + .05, VERDE + 1.3, 'Valendo!', 410, { tam: 220, larg: 860, cor: COR.dourado });
    bate(t, VERDE + 1.8, VERDE + 4.5, '201 metros', 360, { tam: 130 }); bate(t, VERDE + 1.8, VERDE + 4.5, 'carros originais, Reta 011', 450, { tam: 64, peso: 800, cor: COR.ciano });
    const fim = VERDE + .05 + TEL.fusqueta_1600.q.findIndex(q => q[1] >= 201) / 60, fim2 = VERDE + .05 + TEL.chevettao_tubarao.q.findIndex(q => q[1] >= 201) / 60;
    this.fim = fim; bate(t, VERDE + 4.8, VERDE + 7.3, 'Motor atrás', 350, { tam: 150, larg: 860 }); bate(t, VERDE + 5.3, VERDE + 7.3, 'peso no pneu que empurra', 460, { tam: 84, larg: 860, cor: COR.ciano });
    bate(t, VERDE + 7.6, VERDE + 10.3, 'O Chevettão', 350, { tam: 150, larg: 860 }); bate(t, VERDE + 8, VERDE + 10.3, '16 m atrás', 490, { tam: 170, larg: 860, cor: COR.dourado }); bate(t, VERDE + 10.6, VERDE + 12.1, 'Falta pouco!', 400, { tam: 170, larg: 860 });
    bate(t, fim, 20.9, 'Deu Fusqueta', 340, { tam: 190, larg: 880, cor: COR.dourado }); bate(t, fim + .35, 20.9, '13,68 s x 14,48 s', 470, { tam: 110, larg: 860 });
    for (const c of corte) escuro(.8 * (1 - Math.abs(l - c) / .07)); clarao(.55 * (1 - Math.abs(t - fim) / .1)); if (t < 21) aviso(t, .4); escuro(1 - t / .3); assina(t, 21, 'No jogo é racha. Na rua, não.');
  }
};

// ------------------------------------------------------------------ R3 · quantos você reconhece?
const FILA = [['fusqueta_1600', 'Fusqueta'], ['uninho_bota', 'Botinha'], ['opalao_4100', 'Opalão'], ['golzera_quadrado_ap', 'Golzera'], ['chevettao_tubarao', 'Chevettão'], ['monzao_sr', 'Monjão'], ['brasilinha_1600', 'Brasileirinha'], ['omegao_cd', 'Magnata']];
const R3 = {
  dur: 21, ini: 2, passo: 1.75, carros: FILA.map(f => f[0]), cenas: [AERO],
  abre() { this.p = FILA.map(([id]) => new Piloto(id, -.6, 52)); },
  desenha(t) {
    const dt = 1 / FPS, i = Math.floor((t - this.ini) / this.passo), l = (t - this.ini) - i * this.passo, ativo = t >= this.ini && i < FILA.length, cs = [];
    // entra rápido pela esquerda, quase para no meio, sai rápido pela direita
    if (ativo) { const p = l / this.passo, x = 7 * Math.pow(2 * p - 1, 5) + 1.1 * (2 * p - 1), v = (70 * Math.pow(2 * p - 1, 4) + 2.2) / this.passo; cs.push(this.p[i].poe(x + 40 + t * 2, v + 2, dt)); }
    cena(G, Kit.cenas[AERO], { W: L, H: A, s: 236, x: 40 + t * 2, y: 1.15 }, t, { semLargada: true, dt, carros: cs, torcida: .7 });
    noite(.95, .92);
    bate(t, .25, 1.95, 'Quantos você', 340, { tam: 160, larg: 860 }); bate(t, .25, 1.95, 'reconhece?', 510, { tam: 190, larg: 860, cor: COR.dourado });
    if (ativo) { // silhueta primeiro, nome depois
      const c = cs[0], X = (c.x - 40 - t * 2) * 236 + L / 2, Y = A / 2 + (.6 + 1.15) * 236;
      const some = passo(l, .72, .82); if (some < 1) { G.save(); G.globalAlpha = 1 - some; silhueta(c.id, X, Y, 236, c); G.restore(); }
      txt(`${i + 1} de ${FILA.length}`, 262, { tam: 60, peso: 800, cor: COR.ciano });
      if (l < .78) txt('?', 470, { tam: 200, cor: COR.texto }); else bate(l, .78, this.passo, FILA[i][1], 460, { tam: 200, larg: 880, cor: COR.dourado });
    }
    bate(t, 16.15, 18.4, 'Acertou quantos?', 400, { tam: 160, larg: 880 }); bate(t, 16.6, 18.4, 'Conte nos comentários', 500, { tam: 80, peso: 800, larg: 860, cor: COR.ciano });
    if (t < 18.5) aviso(t, .3); escuro(1 - t / .25); assina(t, 18.5);
  }
};
const sombras = new Map();
/** O carro inteiro em azul-noite com contorno ciano, para adivinhar pela forma. */
function silhueta(id, X, Y, s, c) {
  const W = 1500, H = 700; let o = sombras.get('t'); if (!o) sombras.set('t', o = tela(W, H)); o.globalCompositeOperation = 'source-over'; o.clearRect(0, 0, W, H);
  carro(o, id, W / 2, H - 80, s, { ...c, farol: 0, sombra: 0 }); o.globalCompositeOperation = 'source-in'; o.fillStyle = '#0b1430'; o.fillRect(0, 0, W, H);
  G.imageSmoothingEnabled = false; const px = Math.round(X - W / 2), py = Math.round(Y - H + 80);
  G.save(); G.filter = 'drop-shadow(0 0 3px #38c7ff) drop-shadow(0 0 10px #38c7ff)'; G.drawImage(o.canvas, px, py); G.restore();
}

// ------------------------------------------------------------------ R4 · do pixel à pista
const R4 = {
  dur: 18, carros: ['opalao_4100'], cenas: [RETA], id: 'opalao_4100',
  abre() { const k = Kit.carros[this.id]; this.c = new Piloto(this.id, -.8, 52); this.f = new Fumaca(); const x = tela(k.corpo.width, k.corpo.height); x.drawImage(k.corpo, 0, 0); this.px = x.getImageData(0, 0, k.corpo.width, k.corpo.height); },
  desenha(t) {
    const k = Kit.carros[this.id], dt = 1 / FPS, corte = 10.4;
    if (t < corte) {
      const z = 2.2, W = k.corpo.width, H = k.corpo.height, x0 = Math.round(L / 2 - W * z / 2), chao = 1130, y0 = chao - (H - k.pivo[1]) * z;
      G.fillStyle = '#0a1226'; G.fillRect(0, 0, L, A); G.strokeStyle = 'rgba(56,199,255,.13)'; G.lineWidth = 1; G.beginPath();
      const g = 8 * z; for (let x = x0 % g; x < L; x += g) { G.moveTo(x, 0); G.lineTo(x, A); } for (let y = y0 % g; y < A; y += g) { G.moveTo(0, y); G.lineTo(L, y); } G.stroke();
      // contorno, depois a pintura linha a linha de baixo para cima, depois as rodas
      const linha = Math.floor(H * (1 - suave(passo(t, 2.2, 6.2)))), cont = passo(t, .5, 2.2);
      for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
        const i = (y * W + x) * 4, d = this.px.data; if (d[i + 3] < 90) continue; const pintado = y >= linha;
        if (!pintado) { const viz = (a, b) => a < 0 || b < 0 || a >= W || b >= H || d[(b * W + a) * 4 + 3] < 90; if (x / W > cont || !(viz(x - 1, y) || viz(x + 1, y) || viz(x, y - 1) || viz(x, y + 1))) continue; G.fillStyle = COR.ciano; G.fillRect(Math.floor(x0 + x * z) - 1, Math.floor(y0 + y * z) - 1, 5, 5); continue; }
        else G.fillStyle = `rgb(${d[i]},${d[i + 1]},${d[i + 2]})`;
        G.fillRect(Math.floor(x0 + x * z), Math.floor(y0 + y * z), Math.ceil(z), Math.ceil(z));
      }
      if (t > 2.2 && linha > 0) { G.fillStyle = COR.dourado; G.fillRect(x0 - 40, y0 + linha * z - 2, W * z + 80, 4); }
      [k.traseiro, k.dianteiro].forEach((e, i) => { const p = passo(t, 6.4 + i * .5, 6.9 + i * .5); if (p <= 0) return; const q = p < 1 ? 1 - Math.pow(1 - p, 2) : 1, X = x0 + (k.pivo[0] + e[0] * PPU) * z, Y = chao - e[1] * PPU * z - (1 - q) * 700, D = k.roda.width * z; G.save(); G.translate(X, Y); G.rotate((1 - q) * 5); G.drawImage(k.roda, -D / 2, -D / 2, D, D); G.restore(); });
      // cota do entre-eixos, em metros do catálogo do jogo
      const p = suave(passo(t, 7.9, 8.5)); if (p > 0) { const a = x0 + (k.pivo[0] + k.traseiro[0] * PPU) * z, b = x0 + (k.pivo[0] + k.dianteiro[0] * PPU) * z, y = chao + 70; G.save(); G.strokeStyle = G.fillStyle = COR.ciano; G.lineWidth = 5; G.globalAlpha = p; G.beginPath(); G.moveTo(a, y - 22); G.lineTo(a, y + 22); G.moveTo(b, y - 22); G.lineTo(b, y + 22); G.moveTo(a, y); G.lineTo(mistura(a, b, p), y); G.stroke(); G.restore(); txt((k.dianteiro[0] - k.traseiro[0]).toFixed(2).replace('.', ',') + ' m de entre-eixos', y + 90, { tam: 68, peso: 800, cor: COR.ciano, a: p }); }
      bate(t, .2, 2.4, 'Todo carro começa', 330, { tam: 130, larg: 860 }); bate(t, .8, 2.4, 'num pixel', 495, { tam: 180, larg: 860, cor: COR.dourado });
      bate(t, 2.6, 6.2, '96 pixels', 350, { tam: 190, larg: 860, cor: COR.dourado }); bate(t, 3, 6.2, 'para cada metro', 470, { tam: 120, larg: 860 });
      bate(t, 6.4, 7.8, 'Roda no lugar', 400, { tam: 160, larg: 860 }); bate(t, 7.9, corte, 'Medida em escala', 400, { tam: 150, larg: 860 });
    } else {
      const l = t - corte, a = 4.6, u = Math.max(0, l - .9), pat = Math.max(0, 1 - u / 1.6) * (u > 0 ? 1 : 0), x = .5 * a * u * u, v = a * u;
      this.c.poe(x, v, dt, 0, u ? 4 : 0); if (pat) { this.c.giro += pat * 30 * dt; this.c.borra = 1; if (this.f.r() < .95) this.f.solta(x + k.traseiro[0], -.8, v, pat, 56); } this.f.anda(dt);
      const cam = l < .9 ? .3 : mistura(.3, x - .9, suave(u / 1.2));
      cena(G, Kit.cenas[RETA], { W: L, H: A, s: mistura(222, 196, suave(u)), x: cam + 14, y: .85 }, t, { semLargada: true, dt, carros: [Object.assign(Object.create(this.c), { x: x + 14 })], fumaca: { p: this.f.p.map(q => ({ ...q, x: q.x + 14 })) }, torcida: 1 });
      noite(.95, .9); bate(t, corte + .1, 15, 'E termina', 330, { tam: 150, larg: 860 }); bate(t, corte + .9, 15, 'na reta', 520, { tam: 210, larg: 860, cor: COR.dourado }); clarao(.8 * (1 - l / .2));
    }
    if (t < 15) aviso(t, .3); escuro(1 - t / .25); assina(t, 15);
  }
};

// ------------------------------------------------------------------ fundos dos stories (um quadro só)
const parado = (id, x, y, o) => Object.assign(new Piloto(id, y, o), { x });
const F = (cenaId, cam, op, veu) => ({ dur: 1 / FPS, cenas: [cenaId], carros: (op.carros || []).map(c => c.id), desenha() { cena(G, Kit.cenas[cenaId], { W: L, H: A, ...cam }, op.t || 2.4, { semLargada: true, ...op, carros: op.carros }); noite(...veu); } });
const X1F = (a, b, op = {}) => { const m = id => Kit.carros[id] ? Kit.carros[id].comprimentoM / 2 : 2; const f = F(RETA, { s: 205, x: -1.75, y: .95 }, { semLargada: false, torcida: .6, carros: [parado(b, -2.4, 1, 12), parado(a, -2.3, -1, 52)], ...op }, [.95, .9]); return f; };
const ROTEIROS = {
  r1: R1, r2: R2, r3: R3, r4: R4,
  s1: F(POSTO, { s: 214, x: .1, y: 0 }, { carros: [parado('golzera_quadrado_ap', 0, -1.55, 49)], esconde: semCarro(['fusqueta_1600']) }, [.94, .92]),
  s2: F(AERO, { s: 236, x: 30, y: .95 }, { torcida: .7, carros: [parado('chevettinho_sr', 30.2, -.8, 52)] }, [.95, .92]),
  s3: X1F('fusqueta_1600', 'chevettao_tubarao'), s4: X1F('fusqueta_1600', 'chevettao_tubarao', { semLargada: true, torcida: 1 }),
  s4b: X1F('monzao_sr', 'uninho_bota', { semLargada: true, torcida: 1 }), s4c: X1F('opalao_4100', 'mavericao_v8', { semLargada: true, torcida: 1 }),
  s5: F(RETA, { s: 218, x: 30, y: 1 }, { torcida: .5, carros: [parado('opalao_4100', 30, -.7, 52)] }, [.95, .95]),
  s6: F(POSTO, { s: 150, x: 1, y: .2 }, {}, [.94, .95]),
};
