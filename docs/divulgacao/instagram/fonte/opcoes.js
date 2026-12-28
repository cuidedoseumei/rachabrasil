// Gera as amostras das 3 linhas visuais. Uso: node opcoes.js <pasta de saída> [a|b|c]
const { chromium } = require('playwright'), fs = require('fs'), path = require('path'), { execFileSync } = require('child_process');
const S = path.resolve(process.argv[2]), so = process.argv[3];
const D = {
  carro: ['carro', { id: 'opalao_4100', nome: 'Opalão 4100', frase: 'Seis cilindros em linha. Torque de trator e bloco que aguenta desaforo.', eixo: '2,67 m', dados: [['135', 'cv', ' cv'], ['28,5', 'kgfm', ' kgfm'], ['1.180', 'kg', ' kg'], ['1975', 'ano']] }],
  x1: ['x1', { a: 'fusqueta_1600', b: 'chevettao_tubarao', na: 'Fusqueta', nb: 'Chevettão', da: '54 cv, 780 kg<br>motor a ar, atrás', db: '62 cv, 870 kg<br>motor na frente' }],
  dica: ['dica', { t1: 'Pneu frio', t2: 'não larga', texto: 'Segure o burnout até a Zona Ideal e vá alinhar. Frio perde tração, passado gasta pneu.', id: 'chevettinho_sr', graf: 'zona' }],
  bast: ['bast', { t1: 'Pixel por pixel', texto: 'Cada metro do carro vira 96 pixels. Entre-eixos, roda e teto saem em escala.', id: 'fusqueta_1600' }],
  c1: ['c1', { t1: 'A puxada', t2: 'em 4 fases' }],
  c2: ['c2', { n: 1, t: 'Burnout', texto: 'Acelere parado para esquentar o pneu. Entrou na Zona Ideal, vá para a linha.' }],
  c3: ['c3', { t1: 'Em qual fase', t2: 'você perde?', texto: 'Conte nos comentários: burnout, pinheirinho, troca de marcha ou freada.' }],
  carro2: ['carro', { id: 'golzera_quadrado_ap', nome: 'Golzera', frase: 'O quadrado que é a base favorita de quem prepara. Aceita turbina como ninguém.', eixo: '2,36 m', pista: 'aeroporto_abandonado_largada.png', dados: [['96', 'cv', ' cv'], ['15,2', 'kgfm', ' kgfm'], ['900', 'kg', ' kg'], ['1989', 'ano']] }],
  x12: ['x1', { a: 'monzao_sr', b: 'uninho_bota', na: 'Monzão', nb: 'Uninho', da: '110 cv, 1.055 kg<br>2.0 a álcool', db: '85 cv, 830 kg<br>1.5, bem leve' }],
  dica2: ['dica', { t1: 'Troque', t2: 'na luz', texto: 'Na puxada o acelerador é automático. Seu trabalho é trocar de marcha quando a luz acender.', id: 'brasilinha_1600', graf: 'luz' }],
};
(async () => {
  const b = await chromium.launch(), tmp = fs.mkdtempSync('/tmp/rb-');
  await Promise.all(['a', 'b', 'c'].filter(l => !so || l === so).map(async l => {
    const L = require('./linhas/' + l), p = await b.newPage({ viewport: { width: 1080, height: 1080 }, deviceScaleFactor: 2 });
    fs.mkdirSync(path.join(S, l), { recursive: true });
    for (const [n, [tipo, d]] of Object.entries(D)) {
      const f = path.join(tmp, l + n + '.html'); fs.writeFileSync(f, L[tipo](d));
      await p.goto('file://' + f); await p.evaluate(() => document.fonts.ready);
      await p.evaluate(() => { for (const e of document.querySelectorAll('[data-fit]')) { const [w, m] = e.dataset.fit.split(',').map(Number); e.style.fontSize = '100px'; e.style.fontSize = Math.min(m || 999, 100 * w / e.offsetWidth) + 'px'; } });
      const g = path.join(tmp, l + n + '.png'); await p.screenshot({ path: g });
      execFileSync('ffmpeg', ['-v', 'error', '-y', '-i', g, '-vf', 'scale=1080:-1:flags=area', path.join(S, l, n + '.png')]);
    }
  }));
  await b.close();
})();
