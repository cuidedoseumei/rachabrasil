// Trailer, vinheta de abertura e de encerramento. Tudo sai da arte do jogo (kit do MidiaStudio) e das
// trajetórias calculadas pelo simulador (fontes/dados). É animação de divulgação, não gravação do jogo.
'use strict';
const COMPASSO = 60 / 152 * 4;           // menu.ogg, 152 bpm
const T_ = document.getElementById('t'); let G_, PECA, CENA, EST_, QUADRO = 0;
const ARTE = {}; let PUX;

// ------------------------------------------------------------------ gráfica do canal
function fonte(g, tam) { g.font = `900 ${tam}px Preta`; }
function largura(g, txt, tam) { g.save(); fonte(g, tam); const w = g.measureText(txt).width; g.restore(); return w; }
/** Título com contorno grosso e sombra dura, igual às peças do canal. o: {cor, alinha, larg, limpo} */
function titulo(g, txt, x, y, tam, o = {}) {
  if (o.larg) { const w = largura(g, txt, tam); if (w > o.larg) tam *= o.larg / w; }
  g.save(); fonte(g, tam); g.textAlign = o.alinha || 'left'; g.textBaseline = 'alphabetic'; g.lineJoin = 'round';
  if (o.escala && o.escala !== 1) { g.translate(x, y - tam * .35); g.scale(o.escala, o.escala); g.translate(-x, -(y - tam * .35)); }
  g.globalAlpha *= o.a ?? 1;
  if (!o.limpo) { g.strokeStyle = g.fillStyle = '#05070f'; g.lineWidth = tam * .13; g.strokeText(txt, x + tam * .035, y + tam * .05); g.strokeText(txt, x, y); }
  g.fillStyle = o.cor || COR.texto; g.fillText(txt, x, y); const w = g.measureText(txt).width; g.restore(); return w;
}
/** Etiqueta inclinada. x é a borda esquerda, ou o centro/direita conforme alinha. */
function etiqueta(g, txt, x, y, tam, tipo = 'ciano', alinha = 'left', a = 1) {
  g.save(); g.globalAlpha *= a; g.font = `900 ${tam}px Preta`; g.letterSpacing = tam * .04 + 'px'; const w = g.measureText(txt).width + tam * 1.1, h = tam * 1.34;
  if (alinha === 'center') x -= w / 2; if (alinha === 'right') x -= w;
  faixa(g, x, y, w, h, tipo === 'ouro' ? ouro(g, y, h) : tipo === 'escura' ? '#05070f' : COR.ciano, .18);
  g.fillStyle = tipo === 'escura' ? COR.texto : '#04121c'; g.textBaseline = 'alphabetic'; g.fillText(txt, x + tam * .66, y + h * .765); g.restore(); return w;
}
/** Tapa a tela com uma lâmina inclinada: p de 0 (fora) a 1 (tudo coberto). */
function cortina(g, W, H, p, cor, filete) { if (p <= 0) return; const inc = H * .2, x = -inc + p * (W + inc * 2.2); g.fillStyle = cor; g.beginPath(); g.moveTo(-10, 0); g.lineTo(x + inc, 0); g.lineTo(x, H); g.lineTo(-10, H); g.fill(); if (filete && p < 1) { g.fillStyle = filete; g.beginPath(); g.moveTo(x + inc + W * .012, 0); g.lineTo(x + inc + W * .026, 0); g.lineTo(x + W * .026, H); g.lineTo(x + W * .012, H); g.fill(); } }
const batida = (t, d = .16) => 1 + .22 * Math.pow(1 - limita(t / d), 2);
function clarao(g, W, H, a) { if (a > 0) { g.fillStyle = `rgba(255,255,255,${a})`; g.fillRect(0, 0, W, H); } }
function aviso(g, W, H, escuro) { const v = H > W, tam = v ? 26 : 22; g.save(); g.font = `600 ${tam}px Texto`; g.letterSpacing = '1px'; g.textAlign = v ? 'left' : 'right'; g.fillStyle = escuro ? 'rgba(9,14,27,.72)' : 'rgba(237,245,255,.72)'; if (!escuro) { g.shadowColor = '#000'; g.shadowBlur = 6; } g.fillText('ANIMAÇÃO COM A ARTE DO JOGO · RASCUNHO', v ? 54 : W - 48, v ? 190 : 46); g.restore(); }
const ehV = (W, H) => H > W;

// ------------------------------------------------------------------ trajetória do simulador
function amostra(tr, t) {
  const L = tr.t; if (t <= 0) return { d: 0, v: 0, rpm: tr.largada, m: 1, slip: 0, vr: 0, tp: 0, giro: 0 };
  const alem = Math.max(0, t - L.at(-1)[0]), f = Math.min(t * 60, L.length - 1.001), i = Math.floor(f), k = f - i, a = L[i], b = L[i + 1], m = q => mistura(a[q], b[q], k);
  return { d: m(1) + alem * m(2), v: m(2), rpm: m(3), m: a[4], slip: m(5), vr: m(6), tp: m(7), giro: mistura(tr.volta[i], tr.volta[i + 1], k) + alem * m(6) };
}
function preparaTraj(tr) { tr.volta = [0]; for (let i = 1; i < tr.t.length; i++) tr.volta.push(tr.volta[i - 1] + (tr.t[i][6] + tr.t[i - 1][6]) / 2 * (tr.t[i][0] - tr.t[i - 1][0])); }
/** Tempo do simulador para o tempo da cena da puxada: largada em tempo real, salto no corte e câmera lenta na chegada. */
const CORTE_P = 1.5 * COMPASSO, FIM_P = 4 * COMPASSO, CHEGA = 7.36, LENTA = .42, FOTO = .06, FREIA = CHEGA - .25, U_LENTA = 2.52, SALTO = FREIA - U_LENTA, U_CHEGA = U_LENTA + (CHEGA - FREIA) / LENTA;
function tempoSim(t) { if (t < CORTE_P) return t; const u = t - CORTE_P, r = SALTO + u; return u < U_LENTA ? r : u < U_CHEGA ? FREIA + (u - U_LENTA) * LENTA : CHEGA + (u - U_CHEGA) * FOTO; }

// ------------------------------------------------------------------ cenas do trailer
const posto = (g, W, H, t, v, o = {}) => cena(g, Kit.cenas.posto_noite, { W, H, ...v }, t, { semLargada: true, ...o });
const CARTAS = [['fusqueta_1600', 'FUSQUETA', '12,79'], ['chevettao_tubarao', 'CHEVETTÃO', '13,20'], ['golzera_quadrado_ap', 'GOLZERA', '12,15'], ['uninho_bota', 'BOTINHA', '12,43'], ['mavericao_v8', 'MALVADÃO', '11,60'], ['opalao_4100', 'OPALÃO', '12,58']];

const cPosto = { dura: 2 * COMPASSO, f(g, W, H, t) {
  const v = ehV(W, H), p = t / this.dura;
  posto(g, W, H, t, { s: (v ? 196 : 150) * mistura(1, 1.1, p), x: mistura(v ? 2.6 : 4.2, v ? -.6 : -.4, suave(p)), y: v ? 1.55 : 1.35 });
  brilho(g, W, H, .42); degrade(g, 0, H, 0, H * .45, W, H, [0, .92], [.5, .5], [1, 0]); vinheta(g, W, H, .6);
  const q = t - COMPASSO / 2; if (q > 0) { const tam = v ? 190 : 170; if (v) { titulo(g, 'COMEÇA', 54, H - 560, tam, { escala: batida(q) }); titulo(g, 'NO POSTO.', 54, H - 390, tam, { escala: batida(q), cor: COR.dourado }); } else { const w = titulo(g, 'COMEÇA ', 90, H - 100, tam, { escala: batida(q) }); titulo(g, 'NO POSTO.', 90 + w, H - 100, tam, { escala: batida(q), cor: COR.dourado }); } }
  const preto = 1 - passo(t, 0, .55); if (preto > 0) { g.fillStyle = `rgba(4,6,14,${preto})`; g.fillRect(0, 0, W, H); }
  aviso(g, W, H); cortina(g, W, H, sai(passo(t, this.dura - .24, this.dura)), COR.dourado, COR.ciano);
} };

const cCartas = { dura: 3 * COMPASSO, f(g, W, H, t) {
  const v = ehV(W, H), cada = COMPASSO / 2, n = Math.min(5, Math.floor(t / cada + 1e-6)), u = t - n * cada, [id, nome, et] = CARTAS[n], alt = n % 2 === 1;
  g.fillStyle = alt ? COR.noite : COR.dourado; g.fillRect(0, 0, W, H);
  const y0 = v ? H * .62 : H * .60; g.save(); g.translate(W / 2, y0); g.rotate(-.052); g.fillStyle = alt ? COR.dourado : COR.noite; g.fillRect(-W, 0, W * 2, H); g.restore();
  const s = v ? 216 : 312, k = Kit.carros[id], entra = sai(u / .3), cx = (v ? W * .5 : W * .64), x = mistura(W + k.comprimentoM * s * .6, cx, entra) - passo(u, .3, cada) * 34, ch = v ? H * .735 : H * .845;
  carro(g, id, x, ch, s, { sombra: .7, giro: -x / s / k.raioRodaM * -1, borra: Math.max(0, .9 * (1 - u / .24)) });
  const cor = alt ? COR.dourado : COR.noite; if (v) { titulo(g, nome, 54, H * .36, 300, { limpo: 1, cor, larg: W - 110, escala: batida(u, .12) }); etiqueta(g, et + ' s nos 201 m', 58, H * .40, 58, 'ciano'); }
  else { titulo(g, nome, 84, 330, 330, { limpo: 1, cor, larg: 1240, escala: batida(u, .12) }); etiqueta(g, et + ' s nos 201 m', 84, 930, 62, 'ciano'); }
  aviso(g, W, H, !alt); clarao(g, W, H, .5 * (1 - passo(u, 0, .07)) * (n > 0));
  cortina(g, W, H, sai(passo(t, this.dura - .2, this.dura)), COR.noite, COR.ciano);
} };

function papel(g, W, H) { g.fillStyle = COR.noite; g.fillRect(0, 0, W, H); g.fillStyle = 'rgba(56,199,255,.07)'; for (let x = 0; x < W; x += 48) g.fillRect(x, 0, x % 240 ? 1 : 3, H); for (let y = 0; y < H; y += 48) g.fillRect(0, y, W, y % 240 ? 1 : 3); }
/** Carro do risco (contorno do desenho do jogo) ao pixel, com a divisa em x. */
function riscoPixel(g, id, X, Y, s, div) {
  const c = Kit.carros[id], k = s / PPU, a = ARTE[id], meia = c.comprimentoM * s * .62, corta = (x0, x1, f) => { g.save(); g.beginPath(); g.rect(x0, Y - s * 2.2, x1 - x0, s * 3); g.clip(); f(); g.restore(); };
  corta(X - meia, div, () => carro(g, id, X, Y, s, { sombra: .6 }));
  corta(div, X + meia, () => { g.imageSmoothingEnabled = false; g.drawImage(a.corpo, X - c.pivo[0] * k, Y - (a.corpo.height - c.pivo[1]) * k, a.corpo.width * k, a.corpo.height * k); for (const e of [c.traseiro, c.dianteiro]) g.drawImage(a.roda, X + e[0] * s - a.roda.width * k / 2, Y - e[1] * s - a.roda.height * k / 2, a.roda.width * k, a.roda.height * k); });
  if (div > X - meia && div < X + meia) { g.fillStyle = COR.dourado; g.fillRect(div - 4, Y - s * 1.75, 8, s * 1.95); }
}
function grafico(g, X, Y, w, h, p) {
  const o = PUX.curva_original, q = PUX.curva_turbo, rmax = 8500, cmax = 450, px = r => X + (r - 1000) / (rmax - 1000) * w, py = c => Y + h - c / cmax * h, v = w < 1000;
  g.save(); g.strokeStyle = 'rgba(237,245,255,.16)'; g.lineWidth = 2; g.font = `600 ${v ? 30 : 26}px Texto`; g.fillStyle = 'rgba(237,245,255,.65)';
  for (const c of [0, 150, 300, 450]) { g.beginPath(); g.moveTo(X, py(c)); g.lineTo(X + w, py(c)); g.stroke(); g.textAlign = 'right'; g.fillText(c, X - 14, py(c) + 9); }
  g.textAlign = 'center'; for (const r of [2000, 4000, 6000, 8000]) g.fillText(r + (r === 8000 ? ' rpm' : ''), px(r), Y + h + 42);
  const linha = (d, cor, ate, L) => { g.strokeStyle = cor; g.lineWidth = L; g.lineJoin = g.lineCap = 'round'; g.beginPath(); let fim; const m = ate * (d.rpm.length - 1); for (let i = 0; i <= Math.floor(m); i++) { const x = px(d.rpm[i]), y = py(d.cv[i]); i ? g.lineTo(x, y) : g.moveTo(x, y); fim = [x, y, d.cv[i]]; } g.stroke(); return fim; };
  linha(o, 'rgba(237,245,255,.85)', 1, 7); g.fillStyle = COR.texto; g.textAlign = 'left'; g.font = `600 ${v ? 36 : 30}px Texto`; g.fillText('Original', px(o.rpm.at(-1)) + 16, py(o.cv.at(-1)) + 10);
  if (p > 0) { const f = linha(q, COR.dourado, p, 11); g.fillStyle = COR.dourado; g.beginPath(); g.arc(f[0], f[1], 15, 0, 7); g.fill(); } g.restore();
}
const cOficina = { dura: 2.5 * COMPASSO, f(g, W, H, t) {
  const v = ehV(W, H), m = COMPASSO, id = 'golzera_quadrado_ap'; papel(g, W, H);
  if (t < m) {
    const X = W / 2, s = v ? 224 : 336, Y = v ? H * .6 : H * .83, L = Kit.carros[id].comprimentoM * s; riscoPixel(g, id, X, Y, s, mistura(X - L * .62, X + L * .63, suave(passo(t, .2, 1.3))));
    titulo(g, 'VOCÊ MONTA.', W / 2, v ? H * .33 : 250, v ? 250 : 230, { alinha: 'center', larg: W - 110, escala: batida(t) });
  } else {
    const u = t - m, p = suave(passo(u, .15, 1.75)), cv = Math.round(mistura(PUX.curva_original.pico, PUX.curva_turbo.pico, p));
    if (v) { titulo(g, 'VOCÊ ACERTA.', W / 2, H * .24, 250, { alinha: 'center', larg: W - 110, escala: batida(u) }); grafico(g, 130, H * .3, W - 210, 620, p); const w = titulo(g, String(cv), 60, H * .79, 300, { cor: COR.dourado }); titulo(g, 'cv', 60 + w + 24, H * .79, 130); etiqueta(g, 'GOLZERA · TURBO FORTE', 62, H * .815, 50, 'ciano'); }
    else { titulo(g, 'VOCÊ ACERTA.', 90, 250, 190, { escala: batida(u) }); grafico(g, 960, 300, 860, 600, p); const w = titulo(g, String(cv), 90, 660, 330, { cor: COR.dourado }); titulo(g, 'cv', 90 + w + 24, 660, 140); etiqueta(g, 'GOLZERA · TURBO FORTE', 92, 750, 54, 'ciano'); }
    clarao(g, W, H, .4 * (1 - passo(u, 0, .07)));
  }
  aviso(g, W, H);
} };

const frente = id => -Kit.carros[id].comprimentoM / 2 - .25;
const cLargada = { dura: 2.5 * COMPASSO, ini() { return { fum: new Fumaca(5), giro: 0 }; }, f(g, W, H, t, dt, e) {
  const v = ehV(W, H), c = Kit.cenas.velopark, eu = 'opalao_4100', riv = 'mavericao_v8', B = COMPASSO;
  if (t < B) { // burnout na caixa d'água
    const w = 44 * suave(t / .25) / Kit.carros[eu].raioRodaM; e.giro += w * dt; const x = -13.4 + Math.max(0, t - 1.1) * 1.2, r = Kit.carros[eu].traseiro[0];
    if (t > .12 && e.fum.r() < .55) e.fum.solta(x + r - .15, -1, -9, 1, e.fum.r() < .5 ? 60 : 50); e.fum.anda(dt);
    cena(g, c, { W, H, s: (v ? 250 : 250) * mistura(1, 1.08, t / B), x: x + (v ? -.55 : .2) + Math.sin(t * 71) * .012, y: (v ? .1 : .3) + Math.sin(t * 83) * .012 }, t, { torcida: .5, dt, fumaca: e.fum, carros: [{ id: eu, x, y: -1, o: 52, v: 0, giro: e.giro, borra: Math.min(1.3, w * dt), balanco: Math.round(Math.sin(t * 52)), fumaca: 1 }] });
    degrade(g, 0, 0, 0, H * .4, W, H, [0, .8], [1, 0]);
    if (v) { titulo(g, 'E PROVA', 54, 420, 220, { escala: batida(t), larg: W - 110 }); titulo(g, 'NA PISTA.', 54, 620, 220, { cor: COR.dourado, escala: batida(t), larg: W - 110 }); } else { const w0 = titulo(g, 'E PROVA ', 90, 210, 170, { escala: batida(t) }); titulo(g, 'NA PISTA.', 90 + w0, 210, 170, { cor: COR.dourado, escala: batida(t) }); }
  } else { // pinheirinho
    const u = t - B, a = [2.448, 2.948, 3.448].filter(x => t >= x).length, z = suave(u / 2.3), tr = Math.sin(t * 38) * .008;
    cena(g, c, { W, H, s: mistura(v ? 118 : 130, v ? 130 : 190, z), x: mistura(v ? 1.6 : .6, v ? 2.7 : 3.1, z) + tr, y: mistura(v ? 2.25 : 1.35, v ? 1.7 : 1.15, z) }, t, { torcida: mistura(.35, .8, z), dt, luzes: { pre: true, alinhado: u > .35, amarelo: a }, carros: [{ id: riv, x: frente(riv), y: 1, o: 12, v: 0, balanco: Math.round(Math.sin(t * 44) * .7) }, { id: eu, x: frente(eu), y: -1, o: 52, v: 0, balanco: Math.round(Math.sin(t * 40) * .7) }] });
    vinheta(g, W, H, mistura(.3, .75, z)); clarao(g, W, H, .4 * (1 - passo(u, 0, .07)));
  }
  brilho(g, W, H, .2); aviso(g, W, H);
} };

const cPuxada = { dura: FIM_P, ini() { return { fum: new Fumaca(9) }; }, f(g, W, H, t, dt, e) {
  const v = ehV(W, H), c = Kit.cenas.velopark, tm = tempoSim(t), ds = tm - tempoSim(Math.max(0, t - dt)); if (t >= CORTE_P && !e.salto) { e.salto = 1; e.fum.p = []; c.animo.clear(); }
  const faz = (id, tr, y, o, extra) => { const q = amostra(tr, tm), k = Kit.carros[id], x = frente(id) + q.d; if (q.slip > .06 && e.fum.r() < .9) e.fum.solta(x + k.traseiro[0] - .1, y, q.v, limita(q.slip * 3), o + 6); return { id, x, y, o, v: q.v, giro: q.giro / k.raioRodaM, borra: Math.min(1.4, q.vr / k.raioRodaM * ds), empina: q.tp * .13, balanco: Math.round(Math.sin(t * 60 + y)), fumaca: limita(q.slip * 3), q }; };
  const riv = faz('mavericao_v8', PUX.mavericao, 1, 12), eu = faz('opalao_4100', PUX.opalao, -1, 52); e.fum.anda(ds || dt);
  const meio = (riv.x + eu.x) / 2, corre = t >= CORTE_P, z = corre ? suave((t - CORTE_P - 2.1) / .7) : 0, tr = (1 - z) * limita(eu.v / 30) * .02 + (t < .4 ? .04 * (1 - t / .4) : 0);
  const s = corre ? mistura(v ? 168 : 118, v ? 200 : 172, z) : mistura(v ? 130 : 190, v ? 172 : 126, suave(t / 1)), x0 = v ? 2.7 : 3.1;
  const x = corre ? meio + mistura(v ? .3 : 1.6, v ? .3 : .6, z) : mistura(x0, meio + (v ? .5 : 1.8), suave(t / .75));
  cena(g, c, { W, H, s, x: x + Math.sin(t * 77) * tr, y: mistura(v ? 1.7 : 1.15, v ? 1.5 : 1.3, corre ? 1 : suave(t)) + Math.sin(t * 91) * tr }, t, { torcida: 1, dt, fumaca: e.fum, luzes: { pre: true, alinhado: true, verde: true }, carros: [riv, eu] });
  brilho(g, W, H, .2); if (corre) riscos(g, W, H * .5, t * W * 2.2, 14, 4, .5 * (1 - z));
  vinheta(g, W, H, .45);
  if (!corre && t > .12) { const q = t - .12, a = 1 - passo(t, 1.5, 1.75); degrade(g, 0, 0, 0, H * .4, W, H, [0, .7 * a], [1, 0]); titulo(g, 'JÁ!', v ? W / 2 : 90, v ? 480 : 250, v ? 330 : 240, { alinha: v ? 'center' : 'left', cor: '#4dff7a', escala: batida(q), a }); }
  if (corre) { const u = t - CORTE_P, chega = U_CHEGA, a = 1 - passo(u, 1.9, 2.1); degrade(g, 0, 0, 0, H * .42, W, H, [0, .78], [1, 0]);
    if (u < 2.1) { if (v) { titulo(g, '201 m', W / 2, 460, 300, { alinha: 'center', escala: batida(u), a }); etiqueta(g, 'ou 402 m, você escolhe', W / 2, 510, 56, 'ciano', 'center', a); } else { const w = titulo(g, '201 m', 90, 230, 210, { escala: batida(u), a }); etiqueta(g, 'ou 402 m, você escolhe', 90 + w + 60, 138, 56, 'ciano', 'left', a); } }
    const q = u - chega; if (q > 0) { if (v) { titulo(g, '0,06 s', W / 2, 460, 330, { alinha: 'center', cor: COR.dourado, escala: batida(q) }); etiqueta(g, 'separam os dois', W / 2, 510, 60, 'ciano', 'center'); } else { const w = titulo(g, '0,06 s', 90, 240, 230, { cor: COR.dourado, escala: batida(q) }); etiqueta(g, 'separam os dois', 90 + w + 60, 146, 60, 'ciano'); } clarao(g, W, H, .55 * (1 - passo(q, 0, .12))); }
    clarao(g, W, H, .5 * (1 - passo(u, 0, .08))); }
  aviso(g, W, H);
} };

const cLogo = { dura: 3 * COMPASSO, f(g, W, H, t) {
  const v = ehV(W, H); posto(g, W, H, t + 9, { s: (v ? 196 : 150) * mistura(1.06, 1, t / this.dura), x: mistura(-.6, .4, t / this.dura), y: v ? 1.6 : 1.4 }); g.fillStyle = 'rgba(6,9,18,.66)'; g.fillRect(0, 0, W, H); vinheta(g, W, H, .8);
  riscos(g, W, H, t * W * .55, 16, 8, .55 * passo(t, 0, .4)); const w = v ? 980 : 1240, esc = batida(t, .22), alto = w * esc * Kit.logo.height / Kit.logo.width, cy = v ? H * .42 : H * .42; logo(g, W / 2, cy - alto / 2, w * esc);
  const q = t - COMPASSO; if (q > 0) etiqueta(g, 'EM BREVE PARA ANDROID', W / 2, v ? H * .56 : H * .68, v ? 76 : 68, 'ciano', 'center', passo(q, 0, .12));
  const r = t - COMPASSO * 1.5; if (r > 0) { g.save(); g.globalAlpha = passo(r, 0, .3); g.font = `600 ${v ? 32 : 28}px Texto`; g.textAlign = 'center'; g.fillStyle = 'rgba(237,245,255,.85)'; if (v) { g.fillText('Carros, nomes e marcas fictícios.', W / 2, H * .66); g.fillText('Acelere só em pista fechada e evento autorizado.', W / 2, H * .66 + 46); } else g.fillText('Carros, nomes e marcas fictícios. Acelere só em pista fechada e evento autorizado.', W / 2, H * .87); g.restore(); }
  clarao(g, W, H, .8 * (1 - passo(t, 0, .14))); aviso(g, W, H); const f = passo(t, this.dura - .45, this.dura - .03); if (f > 0) { g.fillStyle = `rgba(4,6,14,${f})`; g.fillRect(0, 0, W, H); }
} };

// ------------------------------------------------------------------ vinhetas
const cAbertura = { dura: 4, f(g, W, H, t) { // as luzes do posto acendem uma a uma e o logo entra
  const v = ehV(W, H), n = Math.floor((t - .2) / .12), liga = i => n >= i, bate = t - 1.55, s = v ? 170 : 112, x = (v ? -.4 : .2) + t * .12, y = v ? 1.7 : 2.55;
  posto(g, W, H, t, { s, x, y }, { esconde: (k, p) => k === 'posto_led#0' ? !liga(Math.round((p.x + 11) / 2.75)) : k.startsWith('posto_patio_luz') ? !liga(4) : k.startsWith('posto_loja_luz') ? !liga(6) : false });
  const luz = limita(n / 9); g.fillStyle = `rgba(4,6,14,${mistura(.93, .06, luz)})`; g.fillRect(0, 0, W, H);
  for (let i = 0; i < 9; i++) if (liga(i)) { const d = t - .2 - i * .12, X = (-11 + i * 2.75 - x) * s + W / 2, Y = H / 2 - (5.445 - y) * s, R = s * 2.1, a = (d < .05 ? 1 : d < .09 ? .25 : .5), q = g.createRadialGradient(X, Y, 0, X, Y, R); q.addColorStop(0, `rgba(226,236,255,${a})`); q.addColorStop(1, 'rgba(226,236,255,0)'); g.save(); g.globalCompositeOperation = 'screen'; g.fillStyle = q; g.fillRect(X - R, Y - R, 2 * R, 2 * R); g.restore(); }
  brilho(g, W, H, .4); vinheta(g, W, H, .55);
  if (bate > 0) { const p = sai(bate / .25); g.fillStyle = `rgba(6,9,18,${.6 * p})`; g.fillRect(0, 0, W, H); riscos(g, W, H, t * W * .7, 18, 8, .7 * p); const w = (v ? 980 : 1240) * batida(bate, .2) * mistura(1, 1.025, bate / 2.4), h = w * Kit.logo.height / Kit.logo.width; logo(g, W / 2, H * .5 - h / 2, w); clarao(g, W, H, .85 * (1 - passo(bate, 0, .16))); }
  cortina(g, W, H, sai(passo(t, 3.72, 3.98)), COR.dourado, COR.ciano);
} };
const cEncerra = { dura: 5, f(g, W, H, t) { // espaço livre para os elementos da tela final do YouTube
  g.fillStyle = COR.dourado; g.fillRect(0, 0, W, H); const p = sai(t / .35);
  g.save(); g.translate(W / 2, H * .8 + (1 - p) * 300); g.rotate(-.03); g.fillStyle = COR.noite; g.fillRect(-W, 0, 2 * W, H); g.restore();
  titulo(g, 'ATÉ A PRÓXIMA PUXADA', 96, 176, 150, { limpo: 1, cor: COR.noite, escala: batida(t) });
  const a = passo(t, .15, .4); g.save(); g.globalAlpha = a; g.translate(0, (1 - sai(passo(t, .15, .5))) * 60);
  g.fillStyle = '#05070f'; g.fillRect(96, 230, 984, 562); g.fillStyle = '#101a33'; g.fillRect(108, 242, 960, 538);
  g.beginPath(); g.fillStyle = '#05070f'; g.arc(1500, 410, 174, 0, 7); g.fill(); g.beginPath(); g.fillStyle = '#101a33'; g.arc(1500, 410, 162, 0, 7); g.fill();
  g.textAlign = 'center'; g.fillStyle = 'rgba(237,245,255,.5)'; g.font = '600 34px Texto'; g.fillText('Próximo vídeo', 588, 522); g.fillText('Inscreva-se', 1500, 422); g.restore();
  const w = 620; logo(g, 1500, 616 + (1 - p) * 40, w, a);
  const id = 'fusqueta_1600', s = 144, x = mistura(-400, W + 400, passo(t, .25, 4.7)); carro(g, id, x, H - 46, s, { sombra: .6, farol: .7, giro: x / s / Kit.carros[id].raioRodaM, borra: .35, balanco: Math.round(Math.sin(t * 40) * .6) });
} };

const PECAS = {
  trailer: { carros: CARTAS.map(c => c[0]), cenas: ['posto_noite', 'velopark'], lista: [cPosto, cCartas, cOficina, cLargada, cPuxada, cLogo] },
  abertura: { carros: [], cenas: ['posto_noite'], lista: [cAbertura] },
  encerramento: { carros: ['fusqueta_1600'], cenas: [], lista: [cEncerra] }
};
async function abre(peca, i, W, H) {
  PECA = PECAS[peca]; CENA = PECA.lista[i]; QUADRO = 0;
  const f = new FontFace('Preta', 'url(/arte/fontes/barlow-condensed-latin-900-italic.woff2)', { weight: '900' }); await f.load(); document.fonts.add(f);
  await carrega({ carros: PECA.carros, cenas: PECA.cenas });
  if (peca === 'trailer') { PUX = await (await fetch('/dados/puxada.json')).json(); preparaTraj(PUX.opalao); preparaTraj(PUX.mavericao); const id = 'golzera_quadrado_ap'; ARTE[id] = { corpo: await imagem(`/arte/carros/${id}_body_linha.png`), roda: await imagem(`/arte/carros/${id}_wheel_linha.png`) }; }
  T_.width = W; T_.height = H; G_ = T_.getContext('2d'); EST_ = CENA.ini ? CENA.ini() : {}; return CENA.dura;
}
const inicios = peca => { let a = 0; return PECAS[peca].lista.map(c => { const i = a; a += c.dura; return [i, a]; }); };
/** Desenha os próximos n quadros e devolve o último em JPEG. */
async function quadros(n, dt) {
  const W = T_.width, H = T_.height; for (let i = 0; i < n; i++) { G_.setTransform(1, 0, 0, 1, 0, 0); G_.globalAlpha = 1; CENA.f(G_, W, H, QUADRO * dt, dt, EST_); QUADRO++; }
  const b = await new Promise(r => T_.toBlob(r, 'image/jpeg', .95)), a = new Uint8Array(await b.arrayBuffer()); let s = ''; for (let i = 0; i < a.length; i += 32768) s += String.fromCharCode.apply(null, a.subarray(i, i + 32768)); return btoa(s);
}
