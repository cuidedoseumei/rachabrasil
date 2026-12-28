// Fonte única de legendas, roteiros e calendário. `node textos.js` escreve os .md; a página de revisão lê daqui.
const busca = require('./busca');
const PISTA = 'No jogo é racha. Na vida real, só em pista fechada.';
// real: '' = vale como está; texto = o que trocar quando houver build para capturar
const posts = [
  ['01-abertura', 'Abertura', `Os carros que marcaram a rua brasileira, alinhados para a arrancada.

Racha Brasil é um jogo brasileiro de arrancada, em pixel art: você escolhe o carro, prepara, alinha e acelera por 201 ou 402 metros. São 61 carros, 7 pistas e uma carreira que vai da rua até a lenda.

Jogo de carro para celular, grátis no Android. Em breve.

Qual carro antigo não pode faltar? Mande para quem vai querer responder junto.`, 'Opcional: carrossel com 3 capturas da corrida depois deste cartaz.'],
  ['02-carro-opalao', 'Carro da semana: Opalão 4.1', `Seis cilindros em linha não pedem licença.

Opalão 4.1, 1975: 135 cv, 28,5 kgfm e 1.180 kg. No Racha Brasil, jogo de arrancada, ele custa R$ 38.000, então não é o primeiro carro de ninguém. É o que você junta dinheiro para comprar.

Mande para quem, na sua família, já teve um carro antigo desses.`, ''],
  ['03-x1-fusqueta-chevettao', 'X1: Fusqueta x Chevettão', `Dois carros antigos de 1974, 201 metros de arrancada e uma pergunta.

Fusqueta: 54 cv, 780 kg, motor lá atrás.
Chevettão: 62 cv, 870 kg, motor na frente.

Quem passa primeiro? Comente antes de ver a resposta, que sai domingo nos stories, e mande para o amigo que vai discordar.

${PISTA}`, ''],
  ['04-dica-pneu-frio', 'Dica: pneu frio não larga', `Largou patinando na arrancada? Olhe para o burnout, não para o motor.

No Racha Brasil, você segura o acelerador até o pneu entrar na Zona Ideal e só então vai alinhar. Saiu cedo, o pneu frio não segura. Passou do ponto, gastou pneu à toa.

Salve para lembrar na primeira corrida.`, 'Trocar o carro pela captura do burnout, com a barra de temperatura na Zona Ideal.'],
  ['05-carro-golzera', 'Carro da semana: Golzera', `O quadrado que todo mundo quis preparar.

Golzera, 1989: 96 cv, 15,2 kgfm e só 900 kg. Original já anda bem. Vira carro turbo, vira outra conversa.

Qual seria a primeira peça do seu? Mande para quem começou com "só uma turbininha".`, ''],
  ['06-x1-monjao-botinha', 'X1: Monjão x Botinha', `Potência ou leveza: o que ganha uma arrancada de 201 metros?

Monjão: 110 cv e 1.055 kg.
Botinha: 85 cv e 830 kg.

São 25 cv de diferença contra 225 kg de diferença. Vote nos comentários e mande para quem votaria no outro. A resposta sai domingo nos stories.

${PISTA}`, ''],
  ['07-bastidores-pixel', 'Bastidores: pixel por pixel', `Carro antigo em pixel art também tem régua: aqui, cada metro vira 96 pixels.

É por isso que o Fusqueta parece pequeno ao lado do Opalão. Entre-eixos, roda e altura do teto saem em escala, em todos os carros deste jogo brasileiro.

Qual detalhe de carro antigo você sempre procura primeiro?`, ''],
  ['08-carro-brasileirinha', 'Carro da semana: Brasileirinha', `Cabia a família, a feira e o cachorro.

Brasileirinha, 1978: 60 cv, 11,7 kgfm e 890 kg, com o motor a ar atrás ajudando a tracionar. No jogo custa R$ 7.500 e cabe no bolso de quem está começando a carreira.

Conte uma viagem que você fez num carro antigo desses e mande para quem estava no banco de trás.`, ''],
  ['09-dica-largada', 'Dica: queimou a largada?', `Queimar a largada acaba com a arrancada antes de ela começar.

Saiu antes do verde, está fora, em qualquer pista. Na Reta 011 também: lá a largada é na lanterna, que acende de surpresa.

Você espera o verde ou arrisca? Mande para o amigo que sempre queima.

${PISTA}`, 'Trocar o fundo pela captura da largada, com o pinheirinho em vermelho.'],
  ['10-x1-opalao-malvadao', 'X1: Opalão x Malvadão', `Seis cilindros ou V8? Essa divide família.

Opalão: seis em linha, 135 cv, 1.180 kg.
Malvadão: V8, 142 cv, 1.390 kg.

Escolha o seu e mande para quem está do outro lado. Resposta no domingo, nos stories.

${PISTA}`, ''],
  ['11-carro-magnata', 'Carro da semana: Magnata', `Terno por fora, arrancada por dentro.

Magnata, 1995: 168 cv, 29,1 kgfm e tração traseira. O seis cilindros do Opalão ganhou injeção e foi morar num sedã de luxo dos anos 90.

Mande para quem já andou no banco de trás de um.`, ''],
  ['12-qual-voce-leva', 'Qual você leva com R$ 14.000?', `Qual carro antigo você leva com R$ 14.000 e uma garagem vazia?

Brasileirinha por 7.500 e sobra para peça.
Chevettão por 8.000, a escola da tração traseira.
Botinha por 12.000, leve e valente.
Monjão por 14.000, o mais forte, e zerou o caixa.

É assim que a carreira do jogo começa. Comente o seu e mande para um amigo escolher o dele.`, 'Refazer com a captura da concessionária do jogo.'],
].map(([arq, nome, legenda, real]) => ({ arq, nome, legenda, real, ...busca(arq) }));

const carrosseis = [
  ['c1-puxada-em-4-fases', 'A puxada em 4 fases', 6, `Como funciona uma corrida de arrancada, em 4 fases. São uns 13 segundos, e muita coisa se decide antes deles.

1. Burnout: esquente o pneu.
2. Pinheirinho: alinhe, suba o giro, solte no verde.
3. Puxada: troque de marcha quando a luz acender.
4. Frenagem: essa o carro faz sozinho.

Salve para a sua primeira corrida. Em qual fase você acha que vai perder?`, 'Principal peça a refazer: uma captura real em cada uma das 4 fases.'],
  ['c2-5-erros-de-preparacao', '5 erros de preparação', 7, `5 erros de preparação que jogam dinheiro fora.

Turbina grande demais, pressão no miolo original, potência sobrando no pneu de rua, ponto adiantado e metanol na injeção de fábrica.

Todos os números saíram do simulador do próprio jogo: mesmo carro, mesma pista, uma peça de diferença. Na oficina você pode errar igual, e o jogo avisa antes.

Salve para a próxima montagem e mande para o amigo que já quer pôr turbo.`, 'Opcional: último quadro com a captura do aviso da oficina.'],
  ['c3-da-rua-a-lenda', 'Da rua à lenda', 5, `48 puxadas separam o Estreante da Lenda.

É a carreira do Racha Brasil, jogo de arrancada com os carros do Brasil. São 6 níveis. Em cada um, 4 etapas na rua e 4 em pista oficial, e o adversário fica mais rápido a cada etapa. Carro original leva só o começo.

Com qual carro você sai da rua?

${PISTA}`, 'Quadros 2 a 4: trocar os carros pela captura da tela de carreira.'],
].map(([arq, nome, quadros, legenda, real]) => ({ arq, nome, quadros, legenda, real, ...busca(arq) }));

const stories = [
  ['1-abertura', 'Abertura do perfil', 'Sem figurinha.', 'Novidades', ''],
  ['2-quiz-do-pneu', 'Quiz do pneu', 'Figurinha de teste na área livre de baixo: "Frio", "Na Zona Ideal" (certa), "Quanto mais quente, melhor".', 'Dicas', ''],
  ['3-enquete-x1', 'Enquete do X1', 'Figurinha de enquete na área livre de baixo: "Fusqueta" e "Chevettão".', 'X1', ''],
  ['4-resultado-fusqueta-chevettao', 'Resultado do X1', 'Link para o post do X1 correspondente.', 'X1', ''],
  ['5-carro-da-semana-opalao', 'Carro da semana', 'Figurinha de pergunta: "Já teve um? Conte aqui".', 'Garagem', ''],
  ['6-em-breve', 'Em breve, grátis no Android', 'Figurinha de contagem no meio, sobre o posto, quando houver data. No lançamento, figurinha de link para a Play Store.', 'Novidades', 'No lançamento, trocar o fundo por uma captura da corrida.'],
].map(([arq, nome, figurinha, destaque, real]) => ({ arq, nome, figurinha, destaque, real }));
const extras = ['4b-resultado-monjao-botinha', '4c-resultado-opalao-malvadao'];

const reels = [
  { arq: 'r1', nome: 'Sexta à noite no posto', dur: 16, legenda: `Sexta à noite, encontro de carros antigos no posto e todo mundo encostado no próprio carro.

É ali que começa o Racha Brasil, jogo de arrancada para celular. Qual é o seu? Mande para a turma do posto.

Animação com a arte do jogo.`, som: 'Música do menu, conversa ao fundo, o Golzera passando e o Fusqueta chegando com duas aceleradas.', real: 'Trocar o plano 3 pela captura do menu do jogo, que é este mesmo posto.',
    cenas: [['0 a 4,2 s', 'O pátio passa devagar e o Golzera cruza na frente.', 'Sexta à noite no posto'], ['4,2 a 8,4 s', 'Perto da turma encostada nos carros.', 'Todo mundo tem um carro favorito'], ['8,4 a 13 s', 'O Fusqueta chega, para e pisca o farol.', 'Qual é o seu?'], ['13 a 16 s', 'Logo.', 'Em breve, grátis no Android']] },
  { arq: 'r2', nome: 'X1 de verdade: Fusqueta x Chevettão', dur: 24, legenda: `Tem 8 cv a menos e ganhou a arrancada por quase 1 segundo.

A corrida deste vídeo é a do simulador do jogo, inteira e em tempo real: 13,53 s contra 14,44 s nos 201 metros. O motor atrás põe peso no pneu que empurra, e o Fusqueta larga muito melhor.

Mande para quem apostou no Chevettão. Quem você quer ver no próximo X1?

${PISTA}`, som: 'Os motores tocam no giro exato que o simulador gravou, com as trocas de marcha no lugar certo. Música da Reta 011 ao fundo.', real: 'Primeira a refazer: gravar a mesma corrida dentro do jogo, com painel e câmeras.',
    cenas: [['0 a 3 s', 'Os dois carros alinham.', 'Fusqueta x Chevettão'], ['3 a 4,2 s', 'Giro subindo.', 'Já escolheu?'], ['4,2 a 8,8 s', 'Largada: o Fusqueta abre na saída.', 'Valendo! / 201 metros, carros originais'], ['8,8 a 11,6 s', 'Câmera no líder.', 'Motor atrás, peso no pneu que empurra'], ['11,6 a 14,6 s', 'Câmera em quem ficou.', 'O Chevettão, 17 m atrás'], ['14,6 a 16,4 s', 'De volta ao líder.', 'Falta pouco!'], ['16,4 a 21 s', 'Câmera parada na linha: passam os dois.', 'Deu Fusqueta, 13,53 s x 14,44 s'], ['21 a 24 s', 'Logo.', 'No jogo é racha. Na rua, não.']] },
  { arq: 'r3', nome: 'Quantos você reconhece?', dur: 21, legenda: `8 silhuetas de carros antigos. Quem viveu os anos 80 e 90 acerta todas.

Conte quantas você matou antes de o nome aparecer. Vale voltar o vídeo, mas a gente não vai saber.

Mande para quem se acha entendido de carro.

Animação com a arte do jogo.`, som: 'Cada carro passa com o próprio motor. Batida quando o nome aparece.', real: '',
    cenas: [['0 a 2 s', 'Pista vazia no aeroporto.', 'Quantos você reconhece?'], ['2 a 16 s', 'Oito carros passam como silhueta e se revelam: Fusqueta, Botinha, Opalão, Golzera, Chevettão, Monjão, Brasileirinha, Magnata.', '? e depois o nome'], ['16 a 18,5 s', 'Pista vazia.', 'Acertou quantos? Conte nos comentários'], ['18,5 a 21 s', 'Logo.', 'Em breve, grátis no Android']] },
  { arq: 'r4', nome: 'Do pixel à pista', dur: 18, legenda: `Começa com um pixel. Termina com fumaça.

É assim que nasce um carro em pixel art neste jogo brasileiro: todos na mesma escala, 96 pixels por metro. O Opalão tem 2,67 m de entre-eixos no jogo também.

Qual carro você quer ver sendo montado?

Animação com a arte do jogo.`, som: 'Um toque por linha de pixel, batida nas rodas e o seis em linha largando.', real: 'Trocar os últimos 4,6 s pela largada gravada no jogo.',
    cenas: [['0 a 2,4 s', 'O contorno se desenha na malha.', 'Todo carro começa num pixel'], ['2,4 a 6,2 s', 'A pintura entra linha a linha.', '96 pixels para cada metro'], ['6,2 a 7,8 s', 'As rodas caem no lugar.', 'Roda no lugar'], ['7,8 a 10,4 s', 'A cota do entre-eixos aparece.', 'Medida em escala: 2,67 m'], ['10,4 a 15 s', 'Corte para a Reta 011 e o Opalão larga.', 'E termina na reta'], ['15 a 18 s', 'Logo.', 'Em breve, grátis no Android']] },
].map(r => ({ ...r, ...busca(r.arq) }));

const S = (d, dia, tipo, peca, nota = '') => ({ d, dia, tipo, peca, nota });
const semanas = [
  ['Semana 1: apresentar', [S(1, 'Seg', 'Post', '01-abertura', 'Fixar no topo'), S(1, 'Seg', 'Story', '1-abertura'), S(2, 'Ter', 'Post', '02-carro-opalao'), S(2, 'Ter', 'Story', '5-carro-da-semana-opalao'), S(3, 'Qua', 'Post', '04-dica-pneu-frio'), S(3, 'Qua', 'Story', '2-quiz-do-pneu'), S(4, 'Qui', 'Reel', 'r1'), S(5, 'Sex', 'Post', '03-x1-fusqueta-chevettao'), S(5, 'Sex', 'Story', '3-enquete-x1'), S(7, 'Dom', 'Story', '4-resultado-fusqueta-chevettao')]],
  ['Semana 2: ensinar', [S(8, 'Seg', 'Post', '05-carro-golzera'), S(10, 'Qua', 'Carrossel', 'c1-puxada-em-4-fases', 'Fixar no topo'), S(11, 'Qui', 'Reel', 'r2', 'A corrida completa do X1 da semana 1'), S(12, 'Sex', 'Post', '06-x1-monjao-botinha'), S(13, 'Sáb', 'Post', '07-bastidores-pixel'), S(14, 'Dom', 'Story', '4b-resultado-monjao-botinha')]],
  ['Semana 3: brincar', [S(15, 'Seg', 'Post', '08-carro-brasileirinha'), S(17, 'Qua', 'Post', '09-dica-largada'), S(18, 'Qui', 'Reel', 'r3'), S(19, 'Sex', 'Post', '10-x1-opalao-malvadao'), S(21, 'Dom', 'Story', '4c-resultado-opalao-malvadao')]],
  ['Semana 4: preparar o lançamento', [S(22, 'Seg', 'Post', '11-carro-magnata'), S(24, 'Qua', 'Carrossel', 'c2-5-erros-de-preparacao'), S(25, 'Qui', 'Reel', 'r4'), S(26, 'Sex', 'Post', '12-qual-voce-leva'), S(27, 'Sáb', 'Carrossel', 'c3-da-rua-a-lenda', 'Fixar no topo'), S(28, 'Dom', 'Story', '6-em-breve', 'Com contagem, se houver data')]],
];
const nome = p => ([...posts, ...carrosseis, ...stories, ...reels].find(x => x.arq === p) || { nome: p.startsWith('4b') ? 'Resultado do X1: Monjão x Botinha' : 'Resultado do X1: Opalão x Malvadão' }).nome;
module.exports = { posts, carrosseis, stories, extras, reels, semanas, nome, medidas: busca.medidas };

if (require.main === module) {
  const fs = require('fs'), dir = __dirname + '/../', aviso = '<!-- Gerado por fonte/textos.js: edite lá e rode `node textos.js`. -->\n';
  const q = s => s.split('\n').map(l => l ? '> ' + l : '>').join('\n');
  const alt = l => !l.length ? '' : `\n**Texto alternativo:** ${l.length === 1 ? l[0] : '\n\n' + l.map((t, i) => `${i + 1}. ${t}`).join('\n')}\n`;
  const item = (x, arq) => `### ${x.nome}\n\nArquivo: \`${arq}\`\n\n${q(x.legenda)}\n>\n> ${x.tags}\n\n**Reserva:** ${x.reserva}\n${alt(x.alt)}${x.real ? `\n**Com captura real:** ${x.real}\n` : ''}`;
  fs.writeFileSync(dir + 'legendas.md', `${aviso}# Legendas e hashtags

Nada foi publicado. Tempos e números medidos no simulador do jogo, com carros originais (\`fonte/telemetria\`).

O Instagram aceita 5 hashtags por post, somando legenda e comentários. As 5 de baixo da legenda vão no post; as da
**reserva** substituem, nunca somam. O porquê está em \`estrategia.md\`, em "Busca e alcance".

## 12 posts de feed

${posts.map(p => item(p, `pecas/feed/${p.arq}.png`)).join('\n')}
## 3 carrosséis

${carrosseis.map(p => item(p, `pecas/carrosseis/${p.arq}/1.png a ${p.quadros}.png`)).join('\n')}
## 6 stories

${stories.map(s => `### ${s.nome}\n\nArquivo: \`pecas/stories/${s.arq}.jpg\`\n\n- Figurinha: ${s.figurinha}\n- Guardar no destaque: ${s.destaque}\n${s.real ? `- **Com captura real:** ${s.real}\n` : ''}`).join('\n')}
Variações prontas do resultado para os outros dois X1: ${extras.map(e => `\`${e}.jpg\``).join(' e ')}.

## 4 Reels

${reels.map(r => item(r, `pecas/reels/${r.arq}.mp4`)).join('\n')}`);
  fs.writeFileSync(dir + 'reels.md', `${aviso}# Roteiros dos 4 Reels

Animações com a arte, os motores e as músicas do próprio jogo, em 1080x1920. Não são gravação do jogo e
trazem esse aviso na tela. Não simulam painel nem botões.

${reels.map(r => `## ${r.nome} (${r.dur} s)

Arquivo: \`pecas/reels/${r.arq}.mp4\`

| Tempo | Imagem | Texto na tela |
|---|---|---|
${r.cenas.map(c => `| ${c.join(' | ')} |`).join('\n')}

**Som:** ${r.som}
${r.real ? `\n**Com captura real:** ${r.real}\n` : '\nVale como está, sem captura.\n'}`).join('\n')}`);
  fs.writeFileSync(dir + 'calendario.md', `${aviso}# Calendário das 4 primeiras semanas

O dia 1 é uma segunda-feira, na data que o dono escolher. Nada entra no ar sem a aprovação dele.
Horário para começar: 19h, com o X1 de sexta às 18h. É um ponto de partida: depois da semana 2, seguir o
horário que o próprio Instagram mostrar como melhor em "Seu público".

**Antes do dia 1:** criar a conta, foto de perfil, bio, os 6 destaques com as capas e deixar o Reel 1 no rascunho.

${semanas.map(([t, l]) => `## ${t}

| Dia | | Formato | Peça | Observação |
|---|---|---|---|---|
${l.map(s => `| ${s.d} | ${s.dia} | ${s.tipo} | ${nome(s.peca)} (\`${s.peca}\`) | ${s.nota} |`).join('\n')}
`).join('\n')}
## O que olhar no fim de cada semana

Tudo sai dos Insights do próprio Instagram. Anotar por peça, uma vez por semana, e comparar com a média do
próprio perfil: perfil novo não tem outra régua confiável.

| Medida | Conta | Para que serve |
|---|---|---|
${busca.medidas.map(m => `| **${m[0]}** | ${m[1]} | ${m[2]} |`).join('\n')}

**Trocar as hashtags:** a partir da semana 3, nas peças que ficarem abaixo da média, editar a legenda e pôr as 5 da reserva.
Trocar só isso, para saber o que mudou o resultado.

## Na hora de postar

- Hashtags na legenda, nunca no comentário.
- Colar o texto alternativo em Configurações avançadas (um por quadro, nos carrosséis).
- Subir o arquivo original, sem passar por outro aplicativo: marca-d'água e vídeo repostado perdem distribuição.
- Nos Reels, se o aplicativo oferecer a escolha de assuntos, marcar carros e jogos.

## Se a build chegar no meio do caminho

Trocar primeiro o Reel "${reels[1].nome}" e o carrossel "${carrosseis[0].nome}": são as peças que mais ganham com o jogo na tela.
`);
}
