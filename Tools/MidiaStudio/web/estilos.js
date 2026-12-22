// Estilos da divulgação. O dono escolheu em 22/12/2026: imagens no C, vídeos no B. O A ficou como registro.
// Cada estilo tem compo(g,W,H,o); quadro(g,W,H,sim) desenha a simulação (Corrida, Desfile ou Passeio).
'use strict';
/** Nome em maiúsculas, sem estragar injeção e tração: "2.0i" e "4x4" ficam como são. */
const caixaAlta = k => k.nome.toUpperCase().replace(/(\d)I\b/g, '$1i').replace(/(\d)X(\d)/g, '$1x$2');
const formato = (W, H) => W > H * 1.2 ? 'h' : H > W * 1.2 ? 'v' : 'q';

/** Pintura puxada para o amarelo ou laranja: some na faixa dourada, então a faixa vira ciano. */
function amarelo(k) { if (k.amarelo !== undefined) return k.amarelo; const x = tela(k.corpo.width, k.corpo.height); x.drawImage(k.corpo, 0, 0); const d = x.getImageData(0, 0, k.corpo.width, k.corpo.height).data; let n = 0, a = 0; for (let i = 0; i < d.length; i += 4) if (d[i + 3] > 200) { n++; if (d[i] > 170 && d[i + 1] > 95 && d[i + 2] < 90) a++; } return (k.amarelo = a / n > .2); }

/** Corrida simulada para as animações: alinha, luzes, arranca. Verde em VERDE s. */
const VERDE = 3.9, FIM = 6.35, TOTAL = 8;
class Corrida {
  constructor(eu, rival, onde = 'velopark') {
    this.cena = onde; this.total = TOTAL; const faz = (id, y, o, atraso, a) => ({ id, y, o, atraso, a, x: -9, v: 0, giro: 0, empina: 0, fumaca: 0 });
    this.eu = faz(eu, -1, 52, .1, 9.2); this.rival = faz(rival, 1, 12, .2, 8.3); this.carros = [this.rival, this.eu]; this.fum = new Fumaca(); this.t = 0;
  }
  anda(dt) {
    const t = (this.t += dt); this.dt = dt;
    for (const c of this.carros) {
      const k = Kit.carros[c.id], para = -k.comprimentoM / 2 - .25, antes = c.x, l = t - VERDE - c.atraso;
      if (l <= 0) { c.x = para - 6.5 * (1 - sai((t - .2 - c.atraso) / 2.3)); c.v = (c.x - antes) / dt; if (t <= dt) c.v = 0; c.patina = 0; c.empina = 0; c.fumaca = 0; }
      else { const acel = c.a * (l < .35 ? .7 : 1) * Math.max(.45, 1 - l * .14); c.v = (l < dt * 1.5 ? 0 : c.v) + acel * dt; c.x += c.v * dt; c.patina = Math.max(0, 1 - l / 1.5); c.fumaca = c.patina; c.empina = .026 * sai(l / .18) * Math.max(.25, 1 - l / 2.6); }
      const w = c.v / k.raioRodaM + (c.patina || 0) * 55; c.giro += w * dt; c.borra = Math.min(1.4, w * dt); c.balanco = l <= 0 && t > 2.3 ? Math.round(Math.sin(t * 38 + c.y) * .6) : 0;
      if (c.patina > .05) if (this.fum.r() < .85) this.fum.solta(c.x + k.traseiro[0] - .1, c.y, c.v, c.patina, c.o + 6);
    }
    this.fum.anda(dt);
    this.luzes = { pre: t > 2, alinhado: t > 2.4, amarelo: t < VERDE - 1.2 ? 0 : t >= VERDE ? 0 : 1 + Math.floor((t - VERDE + 1.2) / .4), verde: t >= VERDE };
    this.torcida = t < 2.4 ? .25 : t < VERDE ? .55 : 1;
  }
  camera(frente = 1.6, base = -.4) { // segura na largada e corre atrás
    const m = (this.eu.x + this.rival.x) / 2 + frente, l = this.t - VERDE, parado = -2.4 + frente, ini = mistura(base, parado, .25);
    return l < 0 ? ini : mistura(ini, m, suave(l / 1.1));
  }
}
/** Desfile: os carros passam em fila pela pista de perto e a câmera anda mais devagar que eles. */
class Desfile {
  constructor(ids, onde = 'velopark') {
    this.cena = onde; this.t = 0; this.vao = 8.6; this.vel = 7; this.cam = 2.4; this.x0 = 26; this.ritmo = this.vao / (this.vel - this.cam); this.torcida = .7; this.fum = null; this.luzes = {};
    this.carros = ids.map((id, i) => ({ id, y: -1, o: 52, v: this.vel, giro: 0, empina: 0, i })); this.fim = .9 + this.ritmo * (ids.length - .35); this.total = this.fim + 1.8; this.anda(0);
  }
  anda(dt) { this.t += dt; this.dt = dt; this.camx = this.x0 + this.cam * this.t; for (const c of this.carros) { c.x = this.x0 + this.vel * (this.t - .95) - this.vao * c.i + this.cam * .95; c.giro += c.v / Kit.carros[c.id].raioRodaM * dt; c.borra = .06; c.balanco = Math.round(Math.sin(this.t * 21 + c.i) * .55); } }
}
/** Passeio: a câmera atravessa o posto e as tarjas apresentam os carros da frente. */
class Passeio {
  constructor(onde = 'posto_noite') { this.cena = onde; this.t = 0; this.fim = 11.6; this.total = 13.4; this.carros = []; this.vagas = [[-17.4, 'calibrao_16v'], [-8.6, 'mavericao_v8'], [0, 'fusqueta_1600'], [8.7, 'golzera_quadrado_ap'], [19.6, 'brasilinha_1600']]; }
  anda(dt) { this.t += dt; this.dt = dt; const u = limita(this.t / this.fim); this.camx = mistura(-20.2, 18.2, mistura(u, suave(u), .35)); }
}
const op = (sim, extra) => ({ carros: sim.carros, torcida: sim.torcida, fumaca: sim.fum, luzes: sim.luzes, dt: sim.dt, ...extra });
const tranco = (t, a = 1) => { const l = t - VERDE; return l > 0 && l < .5 ? Math.sin(l * 70) * (1 - l / .5) * a : 0; };

// ================================================================== A · Noite de racha
const A = {
  nome: 'Noite de racha', cenas: ['posto_noite', 'aeroporto_abandonado'],
  enquadra(f, o) { return { s: f === 'v' ? 206 : f === 'q' ? 172 : 164, y: f === 'v' ? 1.75 : f === 'q' ? .72 : .95, x: o.x ?? (f === 'h' ? -1.7 : .1) }; },
  posto(g, W, H, t, o) {
    const f = formato(W, H), { s, y, x } = this.enquadra(f, o);
    const c = Kit.cenas[o.cena || 'posto_noite'];
    cena(g, c, { W, H, s, x, y }, t, { semLargada: true, esconde: (k, p) => p.g === 'encostado' || k.includes('carro_fusqueta_1600_') || k.includes('carro_' + o.car + '_'),
      carros: [{ id: o.car, x: 0, y: -1.55, o: 49, v: 0, farol: o.farol ?? 1 }] });
  },
  compo(g, W, H, o) {
    const f = formato(W, H); this.posto(g, W, H, 2.4, o); brilho(g, W, H, .42);
    if (f === 'h') { degrade(g, 0, 0, W, 0, W, H, [0, .93], [.3, .74], [.55, .05], [1, .15]); } else degrade(g, 0, 0, 0, H, W, H, [0, .95], [f === 'v' ? .2 : .16, .82], [f === 'v' ? .42 : .42, 0], [.8, 0], [1, .9]);
    vinheta(g, W, H, .6);
    // carro de novo por cima, sem o escurecido
    const { s, y, x } = this.enquadra(f, o);
    carro(g, o.car, (0 - x) * s + W / 2, H / 2 + (1.55 + y) * s, s, { farol: 1, sombra: 0 });
    const k = Kit.carros[o.car], m = Math.min(W, H) * .06;
    if (f === 'h') { logo(g, W * .2, H * .1, W * .33); this.rotulo(g, m, H - m * 1.0, W * .036, k); }
    else { logo(g, W / 2, f === 'v' ? H * .1 : H * .035, W * (f === 'v' ? .88 : .66)); this.rotulo(g, m, H - m * (f === 'v' ? 2.6 : .95), W * .062, k); }
  },
  rotulo(g, x, y, tam, k) { g.fillStyle = COR.ciano; faixa(g, x, y - tam * .74, tam * .12, tam * .78, COR.ciano); const r = letra(g, caixaAlta(k), x + tam * .42, y, tam, { cor: COR.texto }); letra(g, String(k.ano), x + tam * .6 + r.w, y, tam, { cor: COR.dourado }); },
  quadro(g, W, H, sim) {
    const f = formato(W, H), t = sim.t, corte = 1.75;
    if (t < corte) {
      this.posto(g, W, H, t, { car: sim.eu.id, x: mistura(f === 'v' ? 2.3 : 3.6, f === 'v' ? .5 : .6, suave(t / 2)), farol: t > .75 ? (t < .85 || t > .95 ? 1 : .2) : 0 });
    } else {
      const zoom = mistura(1, 1.16, suave((t - corte) / 2.1)) * (t > VERDE ? mistura(1, .86, suave((t - VERDE) / 1.2)) : 1), s = (f === 'v' ? 176 : 130) * zoom;
      for (const c of sim.carros) c.farol = 1;
      cena(g, Kit.cenas.aeroporto_abandonado, { W, H, s, x: sim.camera(f === 'v' ? .5 : 1.6, f === 'v' ? -1.7 : -.4) + tranco(t, .03), y: (f === 'v' ? .75 : .98) + tranco(t + .02, .03) }, t, op(sim));
    }
    brilho(g, W, H, .45); g.save(); g.globalCompositeOperation = 'soft-light'; g.fillStyle = 'rgba(30,60,150,.45)'; g.fillRect(0, 0, W, H); g.restore(); vinheta(g, W, H, .78);
    if (f === 'h') { g.fillStyle = COR.fundo; g.fillRect(0, 0, W, H * .075); g.fillRect(0, H * .925, W, H * .075); }
    const corta = Math.max(1 - passo(t, 0, .5), 1 - passo(Math.abs(t - corte), 0, .16), passo(t, FIM - .3, FIM + .35) * .9);
    g.fillStyle = `rgba(6,9,18,${corta})`; g.fillRect(0, 0, W, H);
    if (t > FIM) { const p = sai((t - FIM - .1) / .6), w = W * (f === 'v' ? .9 : .56) * mistura(1.06, 1, p); logo(g, W / 2, H / 2 - w * .155, w, p); }
  }
};

// ================================================================== B · Dia de arrancada
const B = {
  nome: 'Dia de arrancada', cenas: ['velopark'],
  tarja(g, W, H, x, y, tam, k, cor, p = 1) {
    g.save(); g.font = `700 ${tam}px Titulo`; const w1 = g.measureText(caixaAlta(k)).width, w2 = g.measureText(String(k.ano)).width, h = tam * 1.22, L = w1 + tam * 1.1;
    g.translate(-(1 - p) * (L + w2 + W * .2), 0);
    faixa(g, x + tam * .09, y + tam * .1, L + w2 + tam * .8, h, 'rgba(6,9,18,.55)'); faixa(g, x, y, L, h, cor === 'ouro' ? ouro(g, y, h) : COR.ciano); faixa(g, x + L, y, w2 + tam * .8, h, COR.noite);
    letra(g, caixaAlta(k), x + tam * .62, y + h * .815, tam, { cor: COR.escuro }); letra(g, String(k.ano), x + L + tam * .52, y + h * .815, tam, { cor: COR.texto }); g.restore();
  },
  compo(g, W, H, o) {
    const f = formato(W, H), c = Kit.cenas[o.cena || 'velopark'], s = f === 'v' ? 205 : f === 'q' ? 170 : 150;
    const sim = new Corrida(o.car, o.rival); while (sim.t < VERDE + .62) sim.anda(1 / 60);
    const x = f === 'h' ? sim.eu.x + 2.1 : sim.eu.x + .25, y = f === 'v' ? 1.72 : f === 'q' ? .98 : 1.0;
    cena(g, c, { W, H, s, x, y }, 3.1, op(sim, { torcida: 1 }));
    const k = Kit.carros[o.car], tam = W * (f === 'h' ? .04 : .07);
    const m = W * .04;
    if (f === 'h') { degrade(g, 0, 0, 0, H, W, H, [0, .6], [.26, 0], [1, 0]); logo(g, W * .165, H * .03, W * .28); this.tarja(g, W, H, m, H - m - tam * 1.2, tam, k, 'ouro'); }
    else if (f === 'q') { degrade(g, 0, 0, 0, H, W, H, [0, .72], [.24, 0], [1, 0]); logo(g, W / 2, H * .025, W * .56); this.tarja(g, W, H, m, H - m - tam * 1.2, tam, k, 'ouro'); }
    else { degrade(g, 0, 0, 0, H, W, H, [0, .55], [.3, 0], [1, 0]); logo(g, W / 2, H * .1, W * .88); this.tarja(g, W, H, m, H * .845, tam * 1.1, k, 'ouro'); }
  },
  quadro(g, W, H, sim) {
    const f = formato(W, H), v = f === 'v', t = sim.t, tam = W * (v ? .062 : .033), x0 = W * .04;
    if (sim instanceof Passeio) {
      cena(g, Kit.cenas[sim.cena], { W, H, s: v ? 178 : 146, x: sim.camx, y: v ? 1.75 : 1.2 }, t, { semLargada: true, dt: sim.dt, esconde: (k, p) => p.g === 'encostado' });
      const meia = v ? 2.7 : 3.4; for (const [x, id] of sim.vagas) { const d = sim.camx - x, p = suave((meia + d) / .7) - suave((d - meia + .7) / .7); if (p > 0) this.tarja(g, W, H, x0, v ? H * .845 : H * .87, tam, Kit.carros[id], 'ouro', p); }
      return this.cartao(g, W, H, t, sim.fim);
    }
    if (sim instanceof Desfile) {
      cena(g, Kit.cenas[sim.cena], { W, H, s: v ? 186 : 160, x: sim.camx, y: v ? 1.25 : .82 }, t, op(sim, { semLargada: true }));
      for (const c of sim.carros) { const u = (t - .95 - c.i * sim.ritmo) / sim.ritmo, p = suave((u + .42) / .14) - suave((u - .36) / .14); if (p > 0) this.tarja(g, W, H, x0, v ? H * .78 : H * .82, tam * 1.15, Kit.carros[c.id], c.i % 2 ? 'ciano' : 'ouro', p); }
      return this.cartao(g, W, H, t, sim.fim);
    }
    const c = Kit.cenas[sim.cena], s = v ? 178 : 138; for (const q of sim.carros) q.farol = c.noite ? 1 : 0;
    cena(g, c, { W, H, s, x: sim.camera(v ? .5 : 1.6, v ? -1.7 : -.4) + (v ? 0 : 1.5) + tranco(t, .025), y: v ? .95 : .85 }, t, op(sim));
    const p = i => suave(passo(t, .7 + i * .25, 1.15 + i * .25)) - suave(passo(t, 3.2, 3.5));
    if (t < 3.6) { const y0 = v ? H * .78 : H * .76; this.tarja(g, W, H, x0, y0, tam, Kit.carros[sim.rival.id], 'ciano', p(0)); this.tarja(g, W, H, x0, y0 + tam * 1.5, tam, Kit.carros[sim.eu.id], 'ouro', p(1)); }
    this.cartao(g, W, H, t, FIM);
  },
  /** Cartão final com o logo, entrando da esquerda. */
  cartao(g, W, H, t, fim) {
    if (t <= fim - .15) return;
    const v = H > W, q = sai((t - fim + .15) / .45), h = v ? H * .22 : H * .44, y = H / 2 - h / 2, L = v ? W * 1.4 : W * .72, x = W / 2 - L / 2 - h * .12, fora = W * 1.6;
    faixa(g, x - (1 - q) * fora - W * .012, y - H * .014, L + W * .024, h + H * .028, ouro(g, y, h)); faixa(g, x + L + W * .022 - (1 - q) * fora, y - H * .014, W * .02, h + H * .028, COR.ciano); faixa(g, x - (1 - q) * fora * 1.15, y, L, h, COR.noite);
    const w = W * (v ? .88 : .58); logo(g, W / 2 - (1 - sai((t - fim - .05) / .5)) * W * .3, H / 2 - w * .155, w, passo(t, fim + .05, fim + .35));
  }
};

// ================================================================== C · Cartaz
const C = {
  nome: 'Cartaz em movimento', cenas: ['interlagos'],
  fundo(g, W, H, x, t, s, o = {}) { cena(g, Kit.cenas[o.cena || 'interlagos'], { W, H, s, x, y: o.y ?? 1.6 }, t, { semLargada: true, torcida: 1, ...o }); duotom(g, W, H, o.forca); },
  /** Pôster de um carro: diagonal dourada, nome gigante atrás e o carro grande na frente. e = entrada 0..1 */
  poster(g, W, H, id, o = {}) {
    const f = formato(W, H), e = o.e ?? 1, k = Kit.carros[id], d = o.lado || 1, cor = o.cor || (amarelo(k) ? 'ciano' : 'ouro'), t = o.t || 0;
    this.fundo(g, W, H, 24 + t * 14 * d, 2 + t, f === 'v' ? 150 : 120, { cena: o.cena, y: f === 'v' ? 2.6 : f === 'q' ? 2.2 : 1.9 });
    degrade(g, 0, 0, 0, H, W, H, [0, .8], [.45, .3], [1, .92]);
    const cy = H * (f === 'v' ? .57 : f === 'q' ? .66 : .66), esp = f === 'v' ? H * .17 : H * .3;
    g.save(); g.translate(W / 2, cy); g.rotate(-.1); g.fillStyle = cor === 'ouro' ? ouro(g, -esp / 2, esp) : COR.ciano; g.fillRect(-W * 1.2 * e, -esp / 2, W * 2.4 * e, esp); g.fillStyle = cor === 'ouro' ? COR.ciano : COR.dourado; g.fillRect(-W * 1.2, esp / 2 + H * .012, W * 2.4 * e, H * .011); g.restore();
    riscos(g, W, H, 300 + t * W * 1.4, 22, 5, .8);
    // nome gigante
    const partes = caixaAlta(k).split(' '), n = { cento_quarentinha_rallye: 3, santa_matildona: 2 }[k.id] || 1, primeira = partes.slice(0, n).join(' '), resto = partes.slice(n).join(' ');
    const w = W * (f === 'h' ? .62 : .92), y1 = f === 'v' ? H * .4 : f === 'q' ? H * .385 : H * .46; const des = (1 - sai(e)) * W * .5 * -d;
    const x0 = f === 'h' ? W * .045 : W * .04;
    const r = letra(g, primeira, x0 + des, y1, Math.min(W * .5, (y1 - H * .035) / 1.24), { larg: w, cor: COR.texto, contorno: W * .012 });
    const tam2 = Math.max(r.tam * .4, W * (f === 'h' ? .034 : .058)); letra(g, `${resto ? resto + ' · ' : ''}${k.ano}`, x0 + r.tam * .1 + des, y1 - r.tam * (k.nome.match(/^[^ ]*[ãõáéíóúâêô]/i) ? .92 : .84), tam2, { cor: COR.dourado, contorno: W * .008, larg: w - r.tam * .1 - W * .02 });
    // carro
    const s = W * (f === 'h' ? .58 : .9) / k.comprimentoM, cx = W * (f === 'h' ? .62 : .5) + (1 - sai(e)) * -W * 1.1 * d + (o.deriva || 0) * W * d;
    const chao = cy + k.alturaM * s * .5; carro(g, id, cx, chao, s, { sombra: .75, giro: cx / (k.raioRodaM * s) * d, borra: e < .9 ? .7 : 0, espelha: d < 0 });
  },
  compo(g, W, H, o) {
    const f = formato(W, H); this.poster(g, W, H, o.car, { cena: o.cena });
    if (f === 'h') logo(g, W * .845, H * .05, W * .25); else if (f === 'q') logo(g, W / 2, H * .855, W * .4); else logo(g, W / 2, H * .775, W * .8);
  },
  quadro(g, W, H, sim) {
    const f = formato(W, H), t = sim.t, v = f === 'v';
    if (t < 1.3) this.poster(g, W, H, sim.eu.id, { e: passo(t, .05, .5), t, deriva: t * .025 });
    else if (t < 2.6) this.poster(g, W, H, sim.rival.id, { e: passo(t, 1.3, 1.75), t, lado: -1, cor: amarelo(Kit.carros[sim.eu.id]) ? undefined : 'ciano', deriva: (t - 1.3) * .025 });
    else if (t < VERDE) { // tela dividida na diagonal, com as luzes
      const inc = v ? H * .07 : H * .2, p = sai((t - 2.6) / .3);
      [[sim.rival, 0], [sim.eu, 1]].forEach(([c, i]) => { g.save(); g.beginPath(); if (!i) { g.moveTo(0, 0); g.lineTo(W, 0); g.lineTo(W, H / 2 - inc); g.lineTo(0, H / 2 + inc); } else { g.moveTo(0, H / 2 + inc); g.lineTo(W, H / 2 - inc); g.lineTo(W, H); g.lineTo(0, H); } g.clip();
        const des = (1 - p) * W * (i ? -.7 : .7); g.translate(des, 0); const k = Kit.carros[c.id], s = (v ? 1 : .5) * W / k.comprimentoM * (1 + (t - 2.6) * .05);
        this.fundo(g, W, H, 10 + i * 9, t, v ? 190 : 200, { y: i ? 1.8 : .2 }); if (i) { g.save(); g.globalCompositeOperation = 'color'; g.fillStyle = '#c07a10'; g.fillRect(0, 0, W, H); g.restore(); } g.fillStyle = i ? 'rgba(255,170,30,.3)' : 'rgba(56,199,255,.18)'; g.fillRect(0, 0, W, H);
        carro(g, c.id, W * (v ? .5 : i ? .69 : .3), H * (i ? (v ? .84 : .93) : (v ? .36 : .5)), s, { balanco: Math.round(Math.sin(t * 40 + i) * .8), farol: .8 }); g.restore(); });
      g.save(); g.strokeStyle = COR.texto; g.lineWidth = H * .008; g.beginPath(); g.moveTo(0, H / 2 + inc); g.lineTo(W, H / 2 - inc); g.stroke(); g.restore();
      const R = Math.min(W, H) * .075; [0, 1, 2].forEach(i => { const x = W / 2 + (i - 1) * R * 2.7, y = H / 2 - (i - 1) * R * 2.7 * (2 * inc / W), on = sim.luzes.amarelo > i; g.fillStyle = COR.fundo; g.beginPath(); g.arc(x, y, R * 1.2, 0, 7); g.fill(); g.fillStyle = on ? COR.dourado : '#3a2c0c'; g.beginPath(); g.arc(x, y, R, 0, 7); g.fill(); if (on) { g.save(); g.globalCompositeOperation = 'screen'; const q = g.createRadialGradient(x, y, R * .4, x, y, R * 2.4); q.addColorStop(0, 'rgba(255,196,48,.8)'); q.addColorStop(1, 'rgba(255,196,48,0)'); g.fillStyle = q; g.fillRect(x - R * 3, y - R * 3, R * 6, R * 6); g.restore(); } });
    } else {
      const s = v ? 205 : 172, y = v ? .7 : .45, l = t - VERDE, x = sim.camera(v ? .3 : .8, v ? -2 : -.6) + tranco(t, .05); for (const c of sim.carros) c.farol = 0;
      cena(g, Kit.cenas.interlagos, { W, H, s, x, y }, t, op(sim, { semLargada: true, carros: [], fumaca: null })); duotom(g, W, H, .55);
      riscos(g, W, H, l * l * W * .5, 34, 9, limita(l));
      // carros e fumaça em cor cheia
      const X = q => (q - x) * s + W / 2, Y = q => H / 2 - (q - y) * s;
      for (const c of sim.carros) { carro(g, c.id, X(c.x), Y(c.y), s, c); for (const q of sim.fum.p) if (q.o === c.o + 6) { const a = q.idade / q.vida, L = q.tam * s; g.globalAlpha = limita(a * 8) * (1 - a) * .42; g.drawImage(tufo(), X(q.x) - L / 2, Y(q.y + q.h) - L / 2, L, L); g.globalAlpha = 1; } }
      if (l > .1 && l < 1.1) { const q = sai((l - .1) / .2), z = passo(l, .8, 1.1); g.save(); g.globalAlpha = 1 - z; letra(g, 'ACELERA!', W / 2 + z * W * .3, H * (v ? .24 : .26), W * (v ? .26 : .15) * mistura(1.5, 1, q), { alinha: 'center', cor: COR.dourado, contorno: W * .014 }); g.restore(); }
      if (l < .22) { g.fillStyle = `rgba(150,255,180,${.85 * (1 - l / .22)})`; g.fillRect(0, 0, W, H); }
    }
    const lampejo = Math.max(1 - Math.abs(t - 1.3) / .07, 1 - Math.abs(t - 2.6) / .07); if (lampejo > 0) { g.fillStyle = `rgba(237,245,255,${lampejo * .8})`; g.fillRect(0, 0, W, H); }
    if (t > FIM - .25) { const q = suave((t - FIM + .25) / .45), L = W + H * .24 + 4; const varre = (at, cor) => faixa(g, -H * .24 - 2 - (L + H * .1) * (1 - suave((t - FIM + .25 - at) / .45)), 0, L, H, cor, .24); varre(0, COR.ciano); varre(.07, ouro(g, 0, H)); varre(.15, COR.noite);
      if (t > FIM + .1) { g.save(); g.globalAlpha = passo(t, FIM + .1, FIM + .4); riscos(g, W, H, t * W * .5, 18, 4, .5); g.restore(); const z = sai((t - FIM - .12) / .35), w = W * (v ? .9 : .6) * mistura(1.35, 1, z); logo(g, W / 2, H / 2 - w * .155, w, z); } }
  }
};
const ESTILOS = { A, B, C };

// ================================================================== cenários limpos (sem carro de corrida, sem logo)
const PONTOS = { largada: 3.2, meio: 62, chegada: 201.6 };
const POSTO = { geral: [-.2, 1.9], loja: [5.6, 1.35], totem: [17.6, 1.75], oleo: [-20, 1.35], vaga: [0, 1.05] };
/** o = {cena, ponto}. "vaga" é o posto com a vaga da frente vazia, para pôr um carro em x=0, y=-1,55. */
function limpo(g, W, H, o) {
  const v = H > W, c = Kit.cenas[o.cena];
  if (o.cena.startsWith('posto')) { const [x, y] = POSTO[o.ponto]; cena(g, c, { W, H, s: v ? 178 : o.ponto === 'geral' ? 112 : 146, x, y: v ? 1.75 : y }, 2.4, { semLargada: true, esconde: (k, p) => p.g === 'encostado' || (o.ponto === 'vaga' && (k.includes('carro_fusqueta_1600_') || (k.startsWith('posto_sombra') && p.x === 0))) }); }
  else cena(g, c, { W, H, s: v ? 178 : o.ponto === 'chegada' ? 122 : 138, x: PONTOS[o.ponto] - (v && o.ponto === 'largada' ? 1.2 : 0), y: v ? .95 : o.ponto === 'chegada' ? 1.15 : .85 }, 2.4, { torcida: o.ponto === 'chegada' ? 1 : .5, dt: 1 });
}
