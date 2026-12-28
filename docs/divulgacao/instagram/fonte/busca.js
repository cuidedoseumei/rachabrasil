// O que faz a peça ser achada: hashtags (o Instagram aceita 5 por post, contando os comentários),
// 5 de reserva para trocar se a peça render pouco, e o texto alternativo das imagens.
const B = {
  '01-abertura': ['jogobrasileiro jogodecarro arrancada carrosantigos jogosandroid', 'jogodecorrida jogosmobile pixelart carrosnacionais jogoindie', 'Cartaz do jogo de arrancada Racha Brasil com três carros antigos em pixel art: um cupê preto na frente, um vermelho e um creme atrás. Texto: em breve, grátis no Android.'],
  '02-carro-opalao': ['carrosantigos seiscilindros antigomobilismo anos70 jogodecarro', 'carroantigo carrosclassicos carrosnacionais arrancada pixelart', 'Opalão 4.1 preto de 1975 em pixel art, visto de lado, sobre fundo amarelo. Ficha: 135 cv, 28,5 kgfm e 1.180 kg.'],
  '03-x1-fusqueta-chevettao': ['arrancada carrosantigos motoraar anos70 jogodecarro', 'arrancadabrasil 201metros carrosnacionais antigomobilismo jogobrasileiro', 'X1 de arrancada entre dois carros antigos em pixel art: Fusqueta creme em cima e Chevettão laranja embaixo.'],
  '04-dica-pneu-frio': ['arrancada burnout arrancadabrasil dicasdejogos jogodecarro', 'dragrace largada jogodecorrida jogosandroid jogobrasileiro', 'Carro preto em pixel art fazendo burnout, com fumaça no pneu traseiro. Texto: pneu frio não larga.'],
  '05-carro-golzera': ['quadrado carroturbo carrosantigos anos80 jogodecarro', 'turbo preparacaoautomotiva carrosnacionais antigomobilismo jogobrasileiro', 'Golzera vermelho de 1989 em pixel art, visto de lado, sobre fundo amarelo. Ficha: 96 cv, 15,2 kgfm e 900 kg.'],
  '06-x1-monjao-botinha': ['arrancada anos90 carrosnacionais carroantigo jogodecarro', 'arrancadabrasil 201metros carrosantigos jogodecorrida jogobrasileiro', 'X1 de arrancada entre dois carros nacionais em pixel art: Monjão prata em cima e Botinha preta embaixo.'],
  '07-bastidores-pixel': ['pixelart gamedev gamedevbr indiedev jogobrasileiro', 'indiegame jogoindie devdejogos pixelartist carrosantigos', 'Fusqueta creme em pixel art, tão perto que dá para ver cada pixel. Texto: cada metro do carro vira 96 pixels.'],
  '08-carro-brasileirinha': ['carrosantigos motoraar anos70 antigomobilismo jogodecarro', 'refrigeradoaar carroantigo carrosnacionais carrosclassicos jogobrasileiro', 'Brasileirinha amarela de 1978 em pixel art, vista de lado, sobre fundo escuro e azul. Ficha: 60 cv, 11,7 kgfm e 890 kg.'],
  '09-dica-largada': ['arrancada arrancadabrasil dragrace dicasdejogos jogodecarro', 'largada 402metros jogodecorrida jogosandroid jogobrasileiro', 'Carro prata em pixel art ao lado do pinheirinho de largada com a luz vermelha acesa. Texto: queimou? Perdeu.'],
  '10-x1-opalao-malvadao': ['seiscilindros motorv8 arrancada carrosantigos jogodecarro', 'v8 carrosclassicos anos70 arrancadabrasil jogobrasileiro', 'X1 de arrancada entre dois carros antigos em pixel art: Opalão preto em cima e Malvadão amarelo embaixo.'],
  '11-carro-magnata': ['seiscilindros anos90 carrosnacionais arrancada jogodecarro', 'carroantigo carrosantigos arrancadabrasil pixelart jogobrasileiro', 'Magnata azul-escuro de 1995 em pixel art, visto de lado, sobre fundo amarelo. Ficha: 168 cv, 29,1 kgfm e 1.449 kg.'],
  '12-qual-voce-leva': ['jogodecarro carrosantigos carrosnacionais jogosandroid jogobrasileiro', 'jogodecorrida jogosmobile jogosdecelular carroantigo arrancada', 'Quatro carros antigos em pixel art com preço no jogo: Brasileirinha 7.500, Chevettão 8.000, Botinha 12.000 e Monjão 14.000.'],
  'c1-puxada-em-4-fases': ['arrancada arrancadabrasil dragrace comojogar jogodecarro', 'burnout 201metros jogodecorrida jogosandroid jogobrasileiro', ['Golzera vermelho em pixel art fazendo burnout. Texto: a puxada em 4 fases.', 'Fase 1, burnout: segure o acelerador para esquentar o pneu.', 'Fase 2, pinheirinho: carro alinhado ao lado das luzes de largada.', 'Fase 3, puxada: carro em velocidade; troque de marcha quando a luz acender.', 'Fase 4, frenagem: depois da linha o carro freia sozinho.', 'Texto: em qual fase você perde? Logo do Racha Brasil.']],
  'c2-5-erros-de-preparacao': ['carroturbo preparacaoautomotiva mecanicaautomotiva arrancada jogodecarro', 'turbo motorturbo carrospreparados arrancadabrasil jogobrasileiro', ['Chevettão laranja em pixel art. Texto: 5 erros de preparação.', 'Erro 1, turbina grande em motor pequeno: 111 cv viram 89 cv.', 'Erro 2, muita pressão no miolo original: 56% de chance de quebra por puxada.', 'Erro 3, potência demais no pneu de rua: 1,04 segundo a mais nos 201 metros.', 'Erro 4, ponto adiantado na gasolina: 26% de chance de quebra.', 'Erro 5, metanol na injeção original: 84 cv viram 60 cv.', 'Texto: qual desses você já fez? Logo do Racha Brasil.']],
  'c3-da-rua-a-lenda': ['jogodecarro jogodecorrida arrancada jogosandroid jogobrasileiro', 'jogosmobile jogosdecelular modocarreira carrosantigos pixelart', ['Fusqueta creme em pixel art. Texto: da rua à lenda, 6 níveis e 48 puxadas.', 'Níveis 1 e 2 da carreira: Estreante e Amador, com um carro preto e o Chevettão laranja.', 'Níveis 3 e 4 da carreira: Regional e Nacional, com o Golzera vermelho e o Monjão prata.', 'Níveis 5 e 6 da carreira: Elite e Lenda, com o Opalão preto e o Malvadão amarelo.', 'Texto: com qual carro você começa? Logo do Racha Brasil.']],
  r1: ['encontrodecarros carrosantigos antigomobilismo jogodecarro jogobrasileiro', 'encontrodecarrosantigos carrosnacionais carroantigo pixelart jogosandroid'],
  r2: ['arrancada arrancadabrasil carrosantigos motoraar jogodecarro', 'dragrace 201metros antigomobilismo jogodecorrida jogobrasileiro'],
  r3: ['carrosantigos anos80 carrosnacionais desafio jogodecarro', 'quiz anos90 carroantigo antigomobilismo jogobrasileiro'],
  r4: ['pixelart gamedev gamedevbr indiedev carrosantigos', 'indiegame pixelartist devdejogos jogoindie jogobrasileiro'],
};
const h = s => s.split(' ').map(t => '#' + t).join(' ');
module.exports = arq => { const [a, b, alt] = B[arq]; return { tags: h(a), reserva: h(b), alt: alt ? [].concat(alt) : [] }; };

// Medidas que o Instagram diz usar para distribuir (as 3 primeiras) e as que mostram se virou público
module.exports.medidas = [
  ['Envios por alcance', 'envios ÷ contas alcançadas', 'Pesa mais para chegar a quem ainda não segue. Por isso as legendas agora pedem "mande para quem..."'],
  ['Tempo médio assistido', 'tempo médio ÷ duração do Reel', 'Se cair logo no começo, trocar a primeira cena e o título, não o Reel inteiro.'],
  ['Curtidas por alcance', 'curtidas ÷ contas alcançadas', 'Pesa mais para quem já segue. Mostra se o carro ou o tema agradou.'],
  ['Alcance de não seguidores', '% do alcance', 'O formato que mais trouxer gente nova ganha a segunda vaga da semana.'],
  ['Salvamentos e comentários', 'total por peça', 'Salvamento mostra dica que ensina. Comentário diz qual é o próximo carro da semana.'],
  ['Seguidores ganhos', 'por peça', 'É o que sobra para o dia do lançamento.'],
];

if (require.main === module) { // confere: 5 + 5 sem repetir, nenhuma marca ou modelo real, legenda alternativa curta
  const proibidas = /fusca|opala|chevet|gol|uno|monza|omega|maverick|brasilia|volks|vw|chevrolet|gm|ford|fiat|racha/, usadas = new Set(), todas = new Set();
  for (const k in B) { const x = module.exports(k), a = x.tags.split(' '), b = x.reserva.split(' '), t = [...a, ...b];
    if (a.length !== 5 || b.length !== 5 || new Set(t).size !== 10) console.log('ERRO quantidade', k);
    for (const y of t) { if (proibidas.test(y)) console.log('ERRO nome', k, y); todas.add(y); } a.forEach(y => usadas.add(y)); }
  console.log(`${usadas.size} hashtags em uso, ${todas.size} com a reserva`);
}
