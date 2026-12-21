# Análise da progressão e da categorização das peças

Pedido: analisar as tabelas de peças do Astrinha GSi 2003 e do Opalão 4100, apontar onde a progressão
e a categorização estão ruins e propor **3 opções** de melhoria, com base no que se vende de verdade
para carro modificado. **Nada foi implementado**: este documento é só a análise.

## 1. Resumo

O catálogo tem 184 peças (146 à venda, 38 originais) em 39 componentes e 8 grupos. Os números gerais
estão bons: o limite do motor original, os preços de turbina roletada, gaiola, slick e câmbio
sequencial batem com o mercado. Os problemas são de **escada**, não de base:

1. **A oficina mede a peça nova com o acerto velho.** No Opala Turbo de Rua, cabeçote CNC aparece como
   +0,13 s (mais lento); com o acerto refeito ele dá −0,46 s. Quase todo "ganho negativo" das tabelas
   é isso.
2. **O comando carrega o ganho sozinho.** Um comando de R$ 3.800 dá +29% de potência num Astra
   original; o cabeçote CNC de R$ 12.000 dá +12%. Em dinamômetro real, comando sozinho dá de 8% a 20%.
3. **Há degraus mortos ou fora de ordem**: escape aberto mais barato e melhor que o coletor com 3",
   bloco de competição, bomba de óleo de 3 e 4 estágios iguais, as três maiores turbinas sem ganho
   nos três motores que medi, sequencial R$ 14.500 mais caro que o engate rápido por 0,02 s.
4. **Peças que só rendem em conjunto não avisam**: turbina pede módulo, bicos, bomba, ignição, junta,
   embreagem e pneu; comando bravo pede molas; automático pede conversor.
5. **Faltam degraus onde o mercado tem**: turbina grande de bucha (barata, enche tarde), embreagem
   bi-disco, bomba de 450 L/h, coletor de escape separado do escapamento.
6. **Os grupos misturam coisas diferentes** (resistência do motor com polias; injeção com nitro) e as
   categorias de corrida têm 2 níveis de turbo por tração, contra 3 a 4 na arrancada brasileira.

As três opções:

| | A. Arrumar a escada | B. Escada por estágio | C. Oficina de verdade |
|---|---|---|---|
| O que é | Corrige números, ordem, preços, avisos e a prévia | A + grupos novos, selo de estágio, kits e 23 peças novas | B + física nova e categorias por nível (C/B/A/Força Livre) |
| Peças à venda | 146 (as mesmas) | ~158 | ~230 |
| Componentes / grupos | 39 / 8 | 39 / 10 | ~42 / 10 |
| Esforço | 3 a 5 dias | 2 a 3 semanas | 6 a 10 semanas |
| Risco para o save | Nenhum (IDs iguais) | Médio (11 IDs saem; já existe mapa de peça antiga) | Alto |
| Risco para a carreira | Baixo | Médio | Alto |

**Recomendo a B**, feita em duas entregas (a primeira é a própria A), trazendo da C só um item de
física: o comando render conforme o cabeçote respira. A decisão é sua; os pontos a decidir estão na
seção 7.

## 2. De onde vêm os números

- **Tabelas**: `tabela_astrinha_gsi_2003.md` e `tabela_opalao_4100.md` desta pasta (commit 64af948).
- **Catálogo**: `StarterCatalog.cs`, `PartData.cs`, `GameEnums.cs`, `SpecialOrders.cs`,
  `CategoryRules.cs`, `BuildPresets.cs`, `TuningManager.cs`.
- **Simulador**: rodei `ganho astrinha_gsi opalao_4100` e `lista-pecas mavericao_v8` no
  `Tools/BalanceSim`.
- **Experimento do acerto**: um programa descartável, fora do repositório, que monta cada peça numa
  preparação pronta e mede de dois jeitos: com o acerto que estava e depois de `TuneForTrack`. Não
  mexi em nenhum arquivo do jogo. O acerto automático tem um ruído de uns ±0,05 s.
- **Pesquisa de mercado**: três buscas na web (mercado brasileiro, arrancada, referências técnicas).
  **Limite importante**: a rede desta sessão só deixou ler os trechos devolvidos pela busca, não
  abrir as páginas. Os preços são de anúncio, sem data confirmada; potências de turbina são as do
  título do anúncio. Onde a fonte é fórum, está dito. Vale conferir os números antes de fixar preço.
- **"Alvo"** nas tabelas das opções é estimativa minha por proporção. Só vira número depois de rodar
  no BalanceSim.

## 3. Diagnóstico

### 3.1 A oficina mede a peça nova com o acerto velho

`TuningManager.Preview` monta a peça numa cópia do carro e simula. Só refaz a largada quando a peça
traz two-step, pressão de largada ou embreagem deslizante pela primeira vez. Ponto, pressão,
calibragem e burnout ficam os da peça anterior. O resultado é que a peça melhor parece pior:

| Peça (402 m, Velopark) | Opala Turbo de Rua, como a oficina mostra | Com o acerto refeito |
|---|---|---|
| Cabeçote CNC | +0,13 s | **−0,46 s** |
| Comando 284° | −0,06 s | **−0,82 s** |
| Intercooler ar-água | +0,15 s | **−0,25 s** |
| Bomba d'água elétrica | +0,24 s | **−0,23 s** |
| Alívio estágio 1 | +0,37 s | **−0,15 s** |
| Alívio estágio 3 | +0,17 s | **−0,41 s** |
| Rodas forjadas | +0,22 s | **−0,11 s** |
| Slick estreito | +0,03 s | **−0,19 s** |
| Multidisco deslizante | +0,51 s | −0,06 s |

No Astra Turbo Forte (402 cv) o slick de arrancada vai de −0,11 s para **−0,49 s**, e a turbina .70 de
+0,41 s para +0,05 s. A prévia também é desigual: a multidisco ganha largada acertada na hora (por isso
dá −0,52 s num Astra **original** de 134 cv), e as outras embreagens não.

O jogador vê uma loja em que comprar peça cara piora o carro. É o maior ruído da progressão, e não é
defeito das peças.

### 3.2 O comando carrega o ganho sozinho

Ganho de cada peça sozinha no carro original, e o custo por cavalo:

| Peça | Astra: ganho | R$ por cv | Opala: ganho |
|---|---|---|---|
| Comando 260° / 272° / 284° / 296° / 310° | +6% / +12% / +22% / +29% / +31% | 150 / 113 / 90 / 97 / 183 | +7% / +14% / +26% / +30% / +28% |
| Cabeçote polido / válvulas / CNC / billet | +4% / +7% / +12% / +16% | 440 / 556 / 750 / 1.364 | +4% / +7% / +13% / +19% |
| Admissão: borboleta / coletor / individuais | +1% / +4% / +9% | 900 / 400 / 542 | +1% / +5% / +10% |
| Escape 2,5" / coletor + 3" / aberto | +1% / +3% / +4% | 600 / 750 / 360 | +1% / +3% / +4% |
| Polias (3 degraus) | +1% / +3% / +4% | 350 / 375 / 433 | igual |

No Turbo de Rua o comando rende ainda mais: +41% no Astra e **+53% no Opala** com o 310°.

A causa está nos dados: o comando tem pouco fluxo (+2% a +8,5%), mas sobe a faixa de potência em até
2.000 rpm, e nenhuma outra peça sobe mais de 300 rpm. Como potência é torque vezes giro, o
deslocamento de faixa vale muito mais que o fluxo. A régua da PME não pega isso, porque mede torque:
o Astra aspirado no topo fica em 17,5 bar (dentro da régua, com metanol, ponto e polias), mas quem
leva o motor de 5.400 para 7.600 rpm é o comando sozinho.

O que se mede de verdade:

- Opala 6 cilindros, matéria antiga com dinamômetro: 166 → 183 hp com o comando do 250-S e tuchos
  mecânicos, **+10%** [B33].
- V8 LS3 com comando leve: +39 hp num motor de ~460 hp, **+8%**, pico 200 rpm mais alto [T3].
- V8 5.3 com comando bravo: +74 hp no pico [T4]. A matéria não dá a base no trecho que li; sobre um
  5.3 original estimo algo perto de **+20%**.
- Cabeçote CNC: de +4% a +13% conforme o motor [T5].
- Fóruns brasileiros falam em 15 a 60 cv de comando num AP, sempre com carburação e taxa junto [B40].

O cabeçote do jogo está na faixa real. O comando bravo sozinho está acima dela, e é por isso que ele
é a compra óbvia: R$ 3.800 valem mais que R$ 30.000 de cabeçote billet.

### 3.3 Degraus sem ganho, dominados ou fora de ordem

| Onde | O que acontece | Evidência |
|---|---|---|
| Escape | "Escape Aberto" (nível 3, R$ 1.800) é mais barato e melhor que "Coletor Dimensionado + Escape 3"" (nível 2, R$ 3.000) | +5 cv contra +4 cv nos dois carros |
| Bloco | "Bloco de Competição" (R$ 18.000) quase não passa do "Encamisado" (R$ 8.000) | Astra: 133 kgfm nos dois, 3,8 → 4,0 bar. Fora das categorias Slick o cabeçote segura em 4× a pressão original, então no Opala não muda nada |
| Bomba de óleo | 5 degraus de R$ 1.800 a R$ 7.000 para +2 cv; 3 e 4 estágios são iguais | +1 cv / +1 cv; no Turbo Forte, 1 → 5 estágios vale −0,01 a −0,05 s |
| Turbina | .82 e .96 dão a mesma potência no topo; o biturbo dá igual ou menos | Astra 1.090 / 1.087 / 431 cv; Opala 1.179 / 1.179 / 1.178; Maverick V8 1.232 / 1.232 / 1.232. Quem limita é o motor (5,5 bar), não a turbina |
| Câmbio | Sequencial (R$ 38.000) e Pro Mod (R$ 52.000) não andam mais que o engate rápido (R$ 23.500) | Astra Turbo Forte: −0,46 / −0,45 contra −0,44 s. A diferença é torque que aguenta, e a loja não mostra |
| Wastegate | Três degraus (R$ 1.500 a R$ 4.200) sem efeito medido | 0,00 a +0,01 s no Turbo de Rua e no Turbo Forte |
| Amortecedores e barras | R$ 1.400 a R$ 8.600 para −0,01 a −0,09 s, com acerto refeito | Dentro do ruído do acerto |
| Pneus | "Slick Estreito" (nível 4, R$ 6.200) custa menos que "Drag Radial" (nível 3, R$ 6.400) | Ordem de preço invertida |
| Pneus | "Fino/Largo" e "Estreito" repetem a largura, que já se escolhe de 10 em 10 mm | Dois pares de peças com o mesmo composto |
| Bicos | 9 degraus; no Opala o primeiro (42 lb) já sobra | Do 60 lb para cima é tudo "0 cv" nos dois carros no Turbo de Rua |
| Virabrequim e bielas | O billet custa quase 3× o forjado para +10% de torque | 133 → 147 kgfm (Astra), R$ 6.500 → R$ 19.000 |

### 3.4 Caro que perde para barato

- **Embreagem**: reforçada e cerâmica deixam o Astra original 0,15 s **mais lento** que a embreagem de
  fábrica, e a multidisco de R$ 9.500 o deixa 0,52 s mais rápido (0,91 s no Opala). Parte é a prévia
  desigual (3.1). O resto é a deslizante servindo de controle de largada num carro de 134 cv, o que
  não acontece na vida real.
- **Pneus no carro original**: cada pneu mais caro é mais lento que o anterior (−0,81 / −0,78 / −0,73
  / −0,70 / −0,59 s no Astra). Faz sentido físico (mais peso, sem potência para usar), mas a loja não
  diz "sobra pneu".
- **Automáticos**: TH400 e Powerglide deixam o Opala original 0,30 a 0,50 s mais lento, porque vêm com
  o conversor de 2.400 rpm.
- **Comando 310°** dá menos cavalo que o 296° no Opala original (+38 contra +40) e custa o dobro: sem
  molas, o motor não chega no giro dele.
- **Turbina maior** é sempre mais lenta na pressão de mola. É correto, mas o preço sobe de R$ 3.800 a
  R$ 52.000 sem a loja dizer a partir de que potência cada uma compensa.

### 3.5 Peças que só rendem combinadas

| Peça | Precisa de | A descrição avisa? |
|---|---|---|
| Qualquer turbina | Módulo com controle de pressão (sem ele todas ficam na mola, +42 cv) | Não |
| Turbina acima de ~0,5 bar | Bicos e bomba (os originais tiram 128 cv), junta, pistões | Em parte |
| Turbina acima de 1 bar | Ignição (a original tira 16 cv), embreagem (+1,7 s no Astra, +5,2 s no Opala), pneu (+1,6 s e +5,3 s) | Só na ignição |
| Comando 284° para cima | Molas (giro) e, acima de 115% do corte, bomba de óleo | Não |
| Cárter seco | Bomba de óleo externa de 2 estágios ou mais (sem ela o acerto automático derruba o Turbo Forte de 425 para 211 cv) | Sim |
| Câmbio automático | Conversor de estol mais alto | Em parte |
| Peças billet e do topo | As quatro juntas: o piso de torque e de pressão só vale quando todas têm | Sim |
| Nitro seco | Bicos com vazão sobrando | Sim |
| Metanol e nitrometano | Injeção programável acertada, bicos e bomba maiores | Em parte |
| Slick | Burnout e calibragem diferentes | Não |

A tabela do conversor de torque também não informa nada: foi medida com câmbio manual, então todas as
linhas dão "0 cv".

### 3.6 Degraus grandes demais e grupos curtos

- **Pistões**: 34 → 44 → 61 → **133** → 147 kgfm no Astra. O salto do forjado para o de competição é
  de 2,2×; o seguinte, de 1,1×.
- **Bielas**: a "em H" aguenta 2,2× a "em I". Na prática as duas forjadas em aço 4340 são parecidas, e
  a em I boa aguenta até mais [T19]. O degrau real é o material e os parafusos.
- **Bomba de combustível**: 650 → 1.300 → 4.500 → 16.000 cv. Falta a de 450 L/h, a mais vendida depois
  da 255 [B22][B23].
- **Embreagem**: da cerâmica (2,6× o torque) pula direto para a deslizante de R$ 9.500. O mercado tem
  bi-disco de cerâmica (R$ 1.760) e multidisco comum (R$ 3.229) no meio [B42][B43].
- **Preparações prontas**: do Turbo Forte (R$ 80.000, 11,9 s) para o Bólido (R$ 171.000, 9,3 s) o
  Astra dá um salto de 2,6 s. Os outros degraus são de 1,2 a 1,3 s. Falta um nível no meio.
- **Grupos curtos**: Admissão e Escape têm 3 degraus cada (e um do escape é dominado); Virabrequim tem
  2; Paraquedas, 1.

### 3.7 Nomes e preços contra o mercado

O que **bate** com o mercado (bom sinal, não mexer):

| Item | Jogo | Mercado |
|---|---|---|
| Miolo original do 2.0 16V | 34 kgfm, ~250 cv | C20XE original aguenta 220 a 250 cv, a biela é o limite (fórum) [B31] |
| Miolo original do 4100 | 56 kgfm, ~310 cv | 300 a 350 cv (fórum) [B35] |
| Gaiola completa: aço / cromo-molibdênio | 62 / 46 kg | 59 a 61 / 41 a 43 kg [A21] |
| Gaiola por tempo | 11,5 / 10,0 / 8,5 s | NHRA: santo antônio de 11,49 a 11,00 s, gaiola em 9,99 s ou 135 mph, paraquedas a 150 mph [A10][A11]. O limite de 8,5 s não foi confirmado na pesquisa |
| Alívio estágio 1 (interior) | 5% do peso (~55 kg no Astra) | Carpete e isolamento, 23 a 32 kg; banco traseiro, ~16 kg (fórum) [A22] |
| Conversores | Estol de 3.500 a 6.500 rpm | 3.800 a 6.300 rpm, US$ 1.300 a 1.515 [A18] |
| Par de slick | R$ 7.800 | R$ 3.600 a 4.200 cada [A13] |
| Multidisco deslizante | R$ 9.500 | R$ 9.250 a 9.930 [B44] |
| Câmbio sequencial | R$ 38.000 | R$ 40.000 (importado, 600 a 800 hp) [B46] |
| Powerglide | R$ 9.500 e R$ 26.000 | R$ 11.000 usado; R$ 31.500 a 35.000 novo [B47] |
| Módulo de corte e controlador de pressão | R$ 900 e R$ 1.800 | R$ 520 a 1.200 e R$ 1.190 a 1.630 [B14][B15] |
| Comando | R$ 1.200 a 7.500 | Opala 278°: R$ 1.260 a 5.800 conforme a marca [B37][B38] |

O que **não bate**:

| Item | Jogo | Mercado | Fonte |
|---|---|---|---|
| Turbina ".70" | 1.150 cv, roletada, R$ 19.000 | A .70 de balcão (65 mm) é de bucha, vai de 410 a 750 hp e custa R$ 2.400 a 4.000 | [B6] |
| Turbina ".50" e ".57" | 560 e 720 cv | Na faixa real, 430 a 600 hp ficam com rotores de 49 a 54 mm | [B1][B7] |
| Turbinas pequenas | R$ 3.800 a 10.500 | De bucha: R$ 2.360 a 5.290, até a de 1.000 hp | [B1][B5] |
| Roletada | "Roletada" só a partir da .63 | Existe roletada de todos os tamanhos; custa 2 a 2,5× a de bucha e enche uns 15% antes | [B8][T12] |
| Turbinas grandes | Nome pelo A/R (".82", ".96") | Vendidas pelo rotor em mm: 76, 88, 98, 106 mm; 1.650 a 2.500 hp | [T11] |
| FT-600 | R$ 7.000 | A FT600 custa R$ 11.000 a 13.200; R$ 7.000 é a FT550 | [B12] |
| Embreagem de cerâmica | R$ 2.800 | R$ 790 a 1.130 | [B42] |
| Câmbio de dentes retos | R$ 15.000 | Kit de engrenagens: R$ 5.000 a 6.400 | [B45] |
| Junta de aço | R$ 1.400 | R$ 120 a 400; os prisioneiros é que custam R$ 1.400 a 1.900 | [B29][B30] |
| Bomba de 255 L/h | 650 cv na gasolina | 300 a 550 hp | [B22] |
| Bomba mecânica | R$ 3.500 | R$ 3.700 (nacional) a R$ 7.400 a 12.000 (importada) | [B25] |
| Bicos com turbo | 1,62 cv por lb/h para tudo | Manual da FuelTech: com turbo o consumo é 0,6, o que dá 1,33 cv por lb/h na gasolina, 0,95 no etanol e 0,63 no metanol | [B21] |
| Intercooler ar-ar | Esfria 35% | 60% a 70%; ar-água, 75% a 95% | [T14] |
| Blow-off | 3 degraus | Não dá potência; só evita o engasgo do compressor | [T15] |
| "Bomba Mecânica de Nitro", "Injeção Mecânica de Nitro" | "Nitro" quer dizer nitrometano | Confunde com o grupo "Nitro" (óxido nitroso) | — |

O Opala original é carburado, e a loja lhe vende "Corpo de Borboleta Maior" e "Bicos 42 lb". É efeito
da regra das peças universais; a opção C trata disso.

### 3.8 Grupos da oficina e categorias de corrida

**Grupos.** "Motor" junta o que dá resistência (pistões, bielas, virabrequim, bloco) com o que dá
eficiência (volante, polias, cárter, bomba de óleo). "Alimentação" junta injeção com ignição, nitro e
água-metanol. A junta, que é resistência, está em "Cabeçote". "Chassi" tem 7 componentes, do pneu ao
paraquedas. O campo `tier` existe, mas não é comparável entre componentes: vai até 9 nos bicos e é o
número de estágios na bomba de óleo. Não há um "nível de preparação" que o jogador possa ler de uma
ponta à outra da loja.

**Categorias.** O jogo tem, por tração: aspirado, turbo radial e turbo slick. O Brasileiro de
Arrancada tem mais degraus [A1]:

| Nível real | Dianteira | Traseira | O que a regra limita |
|---|---|---|---|
| Rua, aspirado | ST, DS | STT | Pneu homologado para rua, peso mínimo por motor [A23][A24] |
| Turbo de entrada | DT-C | TST | Radial nacional de 165 a 215 mm (TST: 185 a 225, drag radial proibido), câmbio manual nacional, TST com uma turbina de bucha [A2][A5] |
| Turbo intermediário | DT-B | TT-B | Pneu homologado ou drag radial até 275 mm, uma turbina, nitro proibido, sequencial e automático proibidos na DT-B [A3][A6] |
| Turbo de ponta | DT-A | TT-A | DT-A: slick até 25" × 9", uma turbina; TT-A: radial até 275 mm, embreagem livre [A4][A7] |
| Força livre | FLD | FLT, Pro Mod | Slick livre, turbo com ou sem nitro, peso mínimo de 720 a 800 kg na FLD [A8] |

Recordes em 201 m, para dar a escala: DT-B 6,665 s, FLD 5,352 s, Pro Mod 4,072 s [A12]. A CBA exige
gaiola e paraquedas por velocidade (210 km/h nos 402 m, 170 km/h nos 201 m) ou por tempo abaixo de
7,5 s [A9].

A regra real separa os níveis por **peça**: tipo e largura do pneu, turbina de bucha ou roletada,
câmbio em H ou sequencial, nitro. O jogo já tem todas essas peças; só não as usa para separar níveis.
As regras atuais do jogo (nitro e billet só no Slick e na Livre; peso mínimo de 90%, 88% e 80%)
ficam de pé em qualquer das opções.

## 4. O que o mercado vende

Resumo da pesquisa, para servir de base às escadas novas.

**Turbinas** (Master Power, as mais comuns no Brasil; o código é rotor do compressor × rotor da
turbina em mm):

| Apelido de balcão | Modelo | Faixa de potência | De bucha | Roletada |
|---|---|---|---|---|
| .42 | R4449 (44 mm) | 145 a 360 hp | R$ 2.360 | R$ 5.390 a 5.700 |
| .48 / .50 | R494 (49 mm) | 200 a 430 hp | R$ 2.845 | R$ 5.840 a 6.670 |
| — | R545 (54 mm) | 270 a 600 hp | R$ 3.485 | R$ 8.320 a 8.750 |
| — | R6164 (61 mm) | 390 a 700 hp | R$ 2.900 a 3.790 | não encontrado |
| .70 | R6568 (65 mm) | 410 a 750 hp | R$ 2.370 a 3.970 | não encontrado |
| T4 | R6777 (67 mm) | 440 a 800 hp | R$ 3.985 a 4.550 | não encontrado |
| T4 | R7677 (76 mm) | 500 a 1.000 hp | R$ 3.985 a 5.290 | não encontrado |
| Importada | Garrett G30-770, G35-1050, GTX3582R | 770 a 1.050 hp | — | R$ 21.000 a 24.300 |
| Pro Mod | Precision 88 / 98 / 106 mm | 1.650 a 2.500 hp | — | não encontrado em R$ |

Fontes: [B1] a [B11], [T10], [T11]. Regra de bolso: 10 lb/min de ar valem uns 100 hp [T9]. Wastegate
de 44 a 45 mm atende turbina única de rua em motor de 2,0 a 3,0 L [T13].

**Injeção**: FT450 R$ 3.690 a 4.390; FT550 R$ 6.990 a 8.350; FT600 R$ 10.990 a 13.190; FT700
R$ 20.990 [B12]. A FT550 soma controle de câmbio e acelerômetro à FT450 [B13]. Marcas de entrada (Injepro S3000, Pandoo) de R$ 1.770 a 3.390 [B16][B17].

**Bicos**: Bosch 80 lb a R$ 370 a 550 cada [B18][B19]; linha FuelTech de 85, 125, 175 e 240 lb de
R$ 970 a 1.200 cada, e de 320, 520 e 820 lb de R$ 1.460 a 2.075 cada [B20].

**Bombas**: 255 L/h, 300 a 550 hp; 450 L/h, 550 a 850 hp, R$ 1.520 a 1.600; 525 L/h, 650 a 985 hp,
R$ 1.550; Bosch 044, R$ 1.300 a 1.690 [B22][B23][B24].

**Miolo do AP** (o motor de referência do mercado): original até uns 300 cv e 1,8 bar (fórum) [B26];
com pistão e biela forjados, 350 cv a 1,5 bar na rua e 500 cv a 2,8 bar na pista [B27]. Kit de
pistões e bielas forjados: R$ 4.200 a 6.000 [B28]. No 2.0 16V da GM, acima de 350 cv já se pede biela
forjada e prisioneiros [B32]. Pistão em liga 4032 para rua, 2618 para muita
pressão ou nitro [T21]. Virabrequim fundido até 500 a 550 hp; forjado, 600 a 1.200; billet, de 1.800
para cima [T20].

**Opala 4100**: turbo de baixa pressão levou de 124 para 209 cv num teste de 1978 [B34]; há carros de
1.000 cv [B36]. Cabeçote preparado, R$ 4.500 a 7.500; só o serviço, uns R$ 1.800 [B39].

**Transmissão**: blocante de 80% para AP, R$ 450 a 690; spool, R$ 860 a 1.000; par de semieixos
forjados, R$ 4.200 a 5.150 [B48][B49][B50]. Semieixos por estrias: 28 até 400 hp, 31 até 500, 35 até
1.000, 40 acima [A19]. Semieixos de tração dianteira: 500 hp no nível de entrada, 850 hp no de
competição [A20]. Drag radial 275/60R15: US$ 290 a 330 cada [A14]. TH400 de 400 a 2.000 hp conforme
o nível [A17]. Powerglide original até 500 hp; com engrenagens e eixo especiais, 1.100 a
1.200; no topo, 1.600 a 2.500 [A15][A16].

**Nitro**: placa molhada com giclês de 75 a 150 hp, até 250; fogger por cilindro, 250 a 400 hp [T16].
Motor original aguenta uns 50 hp (4 cilindros), 75 (6) e 100 (V8) [T16]. O jogo está nessa faixa.

**Combustível e água-metanol**: etanol dá uns 5% [T17]; água-metanol em turbo, +30 a +60 hp num V8 de
~850 hp [T18]. O jogo está nessa faixa.

**Estágios**: não existe padrão entre preparadoras [T22]. O costume é: estágio 1, acerto e escape;
estágio 2, intercooler e escape completo; estágio 3, turbina maior e miolo.

**PME real**, para conferir a régua: aspirado de rua até ~13 bar; Fórmula 1 aspirada, 15,2 bar no pico
de torque; NASCAR, acima de 15,6 bar [T1][T2]. O teto de 14 a 15 bar do jogo está nessa faixa.

**Ganhos pequenos**: polias, 3 a 6 hp em teste independente [T7]; coletor de escape, 10 a 25 hp num V8
[T6] e uns 8 cv num quatro cilindros (fórum) [B41]; bomba de vácuo no cárter, 2% a 4% [T8]. O jogo está na faixa nas polias, baixo no escape (até
+4%) e baixo na bomba de óleo (até +1,5%).

## 5. As três opções

### Opção A — Arrumar a escada

Mexe só em números, ordem, preços, textos e na prévia. Nenhum ID muda, nenhuma peça entra ou sai.

**O que muda**

1. **Prévia com dois números**: "como está" e "com o acerto refeito" (largada, pressão, calibragem e
   burnout). O mapa da injeção continua como o jogador deixou, então a regra dos 80% do mapa padrão
   fica igual. O mesmo vale para o modo `lista-pecas`.
2. **Loja mostra capacidade**: "aguenta X kgfm" em câmbio, embreagem, cardã e diferencial; "sobra X%"
   em bicos e bomba; "a partir de X cv" nas turbinas.
3. **Linha "Precisa de"** na descrição das peças da tabela 3.5.
4. **Comando**: o deslocamento de faixa cai uns 25% (de 250 / 500 / 1.000 / 1.500 / 2.000 rpm para
   150 / 350 / 700 / 1.100 / 1.500) e parte vai para o cabeçote (+100 / +250 / +400 rpm do "válvulas
   maiores" ao billet) e para as borboletas individuais.
5. **Ordem e degraus mortos**:
   - Escape: "Coletor Dimensionado + 3"" vira o topo (+4,5% de fluxo, R$ 3.000); "Escape Aberto" desce
     (+3%, R$ 1.400, perde mais em baixa).
   - Pneus: slick estreito a R$ 6.900, acima do drag radial.
   - Bomba de óleo: ganho por estágio de 0 / 1% / 2% / 2,5% / 3%, no lugar de até 1,5%.
   - Wastegate: cada turbina perde 0,6 bar de pressão máxima com a válvula interna, e as externas
     devolvem 0,3 / 0,6 / 0,9 bar. Sem wastegate externa a turbina grande não chega no fim da escala.
     As preparações prontas do topo passam a levar wastegate externa.
   - Bloco de competição: R$ 18.000 → R$ 13.000, com a descrição dizendo para que serve (mais folga
     de diâmetro e de curso na encomenda).
6. **Preços pelo mercado**: cerâmica R$ 2.800 → 1.400; dentes retos R$ 15.000 → 10.000; engate rápido
   R$ 23.500 → 18.000; junta de aço R$ 1.400 → 600; FT-600 R$ 7.000 → 11.000; bomba mecânica
   R$ 3.500 → 5.000; turbinas .42 a .57 uns 30% mais baratas.
7. **Nomes**: "de Nitro" vira "de Nitrometano" na bomba e na injeção mecânica; bielas "em I" e "em H"
   viram "Forjadas" e "Forjadas Pro (Parafusos Especiais)". Só o nome exibido; o ID fica.

**Progressão esperada** (alvo; o resto das escadas fica igual, mas a loja passa a mostrar o ganho certo)

| Peça sozinha no carro original | Astra hoje | Astra alvo | Opala hoje | Opala alvo | Preço Astra / Opala |
|---|---|---|---|---|---|
| Comando 260° | +8 cv | +5 cv | +10 cv | +7 cv | R$ 1.200 / 1.560 |
| Comando 272° | +16 cv | +13 cv | +19 cv | +16 cv | R$ 1.800 / 2.340 |
| Comando 284° | +29 cv | +22 cv | +35 cv | +27 cv | R$ 2.600 / 3.380 |
| Comando 296° | +39 cv | +30 cv | +40 cv | +34 cv | R$ 3.800 / 4.940 |
| Comando 310° roletado | +41 cv | +33 cv | +38 cv | +36 cv | R$ 7.500 / 9.750 |
| Cabeçote válvulas maiores | +9 cv | +12 cv | +9 cv | +12 cv | R$ 5.000 / 6.500 |
| Cabeçote CNC | +16 cv | +20 cv | +17 cv | +21 cv | R$ 12.000 / 15.600 |
| Coletor de escape + 3" | +4 cv | +6 cv | +4 cv | +6 cv | R$ 3.000 / 3.900 |
| Escape aberto | +5 cv | +4 cv | +5 cv | +4 cv | R$ 1.400 / 1.820 |

O comando sozinho fica entre +4% e +25% (hoje, +6% a +31%). O topo aspirado quase não muda: uns −2%
(Astra de 281 para ~275 cv; Opala de 329 para ~322 cv). As preparações prontas ficam a ±3% do que
são hoje:

| Preparação | Astra hoje | Opala hoje | Com a opção A |
|---|---|---|---|
| Original | 134 cv, 16,96 s | 134 cv, 18,13 s | Igual |
| Mexido | 150 cv, 15,66 s, R$ 11.300 | 153 cv, 15,78 s, R$ 14.690 | ~3 cv a menos |
| Aspirado forte | 188 cv, 14,42 s, R$ 39.200 | 197 cv, 14,25 s, R$ 53.300 | ~4 cv a menos, uns R$ 3.000 mais barato |
| Turbo de rua | 263 cv, 13,19 s, R$ 51.400 | 260 cv, 13,03 s, R$ 58.110 | Igual, uns R$ 4.000 mais barato |
| Turbo forte | 402 cv, 11,89 s, R$ 80.000 | 425 cv, 11,49 s, R$ 104.000 | ~10 cv a menos |
| Bólido | 761 cv, 9,31 s, R$ 170.900 | 818 cv, 8,58 s, R$ 226.330 | ~15 cv a menos |

**Esforço**: 3 a 5 dias. Uns 60 números no catálogo, a prévia em `TuningManager`, três colunas na
tela da oficina, e rodar de novo `ganho`, `lista-pecas`, `etapas` e os testes do modo de edição.

**Risco para o save**: nenhum. IDs iguais; só muda o valor de revenda das peças que mudam de preço.

**Risco para a carreira**: baixo. O rival é montado para o tempo do jogador, então a carreira se
ajusta. Quem já tem comando bravo perde alguns cavalos.

**Prós**: rápido; resolve o maior ruído (a prévia); não quebra nada; já deixa a loja coerente.
**Contras**: o comando continua sendo a melhor compra, só que por menos; não cria degrau novo nem
resolve os saltos de 2,2×; os grupos e as categorias ficam como estão; as três turbinas do topo
continuam iguais.

### Opção B — Escada por estágio

Tudo da opção A, mais reorganização da loja e as peças que faltam. Sem subsistema novo de física.

**O que muda**

1. **Selo de estágio em toda peça**, igual para a loja inteira: **Rua**, **Forte**, **Pista**,
   **Competição** e **Pro**. É um campo novo em `PartData` que a loja usa para filtrar e colorir. O
   `tier` continua sendo a ordem dentro do componente.
2. **Kits de estágio**: um botão que mostra o conjunto que anda junto (por exemplo, "Turbo de Rua":
   turbina, módulo com pressão, bicos, bomba, velas, junta de aço e embreagem), marca o que o carro
   já tem e soma o que falta. Compra-se peça por peça ou tudo de uma vez. É a resposta para a tabela
   3.5.
3. **Dez grupos no lugar de oito**:

| Grupo novo | Componentes |
|---|---|
| Motor (resistência) | Pistões, bielas, virabrequim, bloco, junta e prisioneiros |
| Cabeçote e comando | Cabeçote, comando, molas e válvulas |
| Lubrificação e acessórios | Lubrificação (cárter + bomba de óleo), polias, volante |
| Alimentação e ignição | Módulo, bicos, bomba de combustível, ignição |
| Admissão e escape | Admissão, coletor de escape, escapamento |
| Turbo | Turbina, wastegate, intercooler, blow-off |
| Nitro e água-metanol | Nitro, água-metanol |
| Transmissão | Câmbio, conversor, embreagem, cardã, diferencial e semieixos |
| Suspensão e pneus | Suspensão, amortecedores, barras, rodas, pneus, pneus da frente |
| Carroceria e segurança | Alívio, lastro, gaiola, paraquedas |

4. **Componentes que se dividem ou se juntam**:
   - **Escape** vira **Coletor de escape** e **Escapamento**. É como se vende, e é onde o aspirado e o
     turbo se separam.
   - **Cárter** e **Bomba de óleo** viram **Lubrificação**. Some a armadilha do cárter seco sem bomba
     e os degraus iguais.
   - **Pneus** passam a ser só o composto; a largura já é escolha na compra.
5. **Peças que entram, saem ou mudam** (preço base; no Opala, 1,3×):

| Componente | Hoje | Opção B | Alvo |
|---|---|---|---|
| Pistões (4) | 1,3× / 1,8× / 4,0× / topo | Hipereutéticos / Forjados 4032 / Forjados 2618 / Pro: 1,3× / 2,0× / 3,0× / topo | Astra: 44 / 68 / 100 / 147 kgfm |
| Bielas (3) | I 1,8× / H 4,0× / billet | Forjadas 2,0× / Forjadas Pro 3,0× / billet | Acompanham os pistões |
| Virabrequim (2 → 3) | Forjado / billet | + **Original Nitretado e Balanceado** (R$ 2.500, 2,8×) | Astra: 68 → 95 → 133 → 147 kgfm |
| Bloco (3 → 4) | Encamisado / competição / billet | + **Bloco com Cinta nos Mancais** (R$ 3.500, 2,8×); competição passa a aguentar 4,6× a pressão com cabeçote CNC a 4,6× | Dá uso ao bloco de competição fora do billet |
| Lubrificação (8 → 5) | 3 cárteres + 5 bombas | Cárter com Defletores (R$ 900) / Cárter de Arrancada + Bomba de Alto Volume (R$ 2.800) / Bomba Externa de 1 Estágio (R$ 4.200) / Cárter Seco de 3 Estágios (R$ 8.500) / Cárter Seco de 5 Estágios (R$ 12.500) | 0 / 0 / +1% / +2% / +3% |
| Admissão (3 → 5) | Borboleta / coletor / individuais | + **Filtro Esportivo e Duto Frio** (R$ 400, +1%) e **Coletor de Alta com Borboleta Grande** (R$ 3.800) | +1% / +1,5% / +3% / +4,5% / +5,5% |
| Coletor de escape (novo, 4) | — | Aspirado: **Coletor 4×2×1** (R$ 1.400, +2,5%) / **Coletor 4×1 de Inox** (R$ 2.800, +4%). Turbo: **Coletor de Turbo Reforçado** (R$ 1.200) / **Coletor de Turbo Tubular** (R$ 3.500, turbina enche 8% antes) | No seis cilindros e no V8 o nome é o mesmo; o texto diz "tubos por cilindro" |
| Escapamento (3) | 2,5" / coletor + 3" / aberto | 2,5" (R$ 900, +1%) / 3" (R$ 1.600, +2%) / Aberto (R$ 600, +2,5%, perde em baixa) | Escape completo chega a +6,5% |
| Bomba de combustível (4 → 5) | 650 / 1.300 / 4.500 / 16.000 cv | 255 L/h 500 cv (R$ 900) / **450 L/h 800 cv (R$ 1.600)** / Duas de 450 L/h 1.600 cv (R$ 3.200) / Mecânica 3.000 cv (R$ 5.000) / Mecânica de Nitrometano (R$ 10.000) | Capacidades pelo mercado |
| Turbina (9 → 14) | .42 a .96 e biturbo | De bucha: **.42 (44 mm)** R$ 2.400 / **.50 (49 mm)** R$ 2.900 / **54 mm** R$ 3.500 / **61 mm** R$ 3.800 / **.70 (65 mm)** R$ 4.000 / **67 mm** R$ 4.500 / **76 mm** R$ 5.300. Roletadas: **54 mm** R$ 8.500 / **61 mm** R$ 11.000 / **67 mm** R$ 15.000 / **76 mm** R$ 22.000 / **88 mm** R$ 30.000 / **98 mm** R$ 38.000 / **Biturbo 76 mm** R$ 52.000 | A de bucha grande é barata e enche tarde; a roletada enche 15% antes. Vazão de 300 a 3.000 cv como hoje |
| Intercooler (3 → 4) | 35% / 60% / 85% | Ar-Ar Frontal 55% / **Ar-Ar Grande de Competição 65% (R$ 3.200)** / Ar-Água 78% / Gelo 92% | Pelo mercado |
| Blow-off (3 → 2) | Simples / dupla / eletrônica | Simples / de Competição | Sai o degrau sem efeito |
| Embreagem (4 → 5) | Reforçada / cerâmica / multidisco / Pro | Reforçada (R$ 900) / Cerâmica (R$ 1.400) / **Bi-disco de Cerâmica (R$ 3.200, 3,4× o torque)** / Deslizante / Deslizante Pro | Fecha o buraco entre a cerâmica e a deslizante |
| Pneus (5) | Radial fino / largo / drag radial / slick estreito / slick | **Esportivo de Rua** (R$ 1.800) / Semi-Slick (R$ 3.800) / Drag Radial (R$ 6.400) / Slick (R$ 7.800) / **Slick Pro de Parede Mole** (R$ 10.500) | Um composto por degrau; largura na compra |

   Os demais componentes ficam com as peças de hoje, com os ajustes da opção A.

6. **Uma preparação pronta a mais**, entre o Turbo Forte e o Bólido: **Turbo de Pista** (drag radial
   ou slick, ~2,3 bar, turbina de 61 a 67 mm, miolo forjado 2618).

**Totais**: 146 → ~158 peças à venda (23 entram, 11 saem); 39 componentes (sai um, entra um);
8 → 10 grupos.

**Progressão esperada por estágio** (alvo, com o custo acumulado das peças)

| Estágio | Astra GSi (dianteira) | Opala 4100 (traseira) |
|---|---|---|
| Original | 134 cv, 17,0 s | 134 cv, 18,1 s |
| Rua (aspirado) | ~147 cv, 15,7 s, R$ 9.000 a 11.000 | ~150 cv, 15,8 s, R$ 12.000 a 14.500 |
| Forte (aspirado, etanol) | ~185 cv, 14,4 s, R$ 32.000 a 36.000 | ~195 cv, 14,2 s, R$ 42.000 a 48.000 |
| Forte (turbo de rua, bucha, 1,2 bar) | ~260 cv, 13,2 s, R$ 40.000 a 45.000 | ~260 cv, 13,0 s, R$ 48.000 a 55.000 |
| Pista (turbo forte, radial) | ~400 cv, 11,9 s, R$ 72.000 a 80.000 | ~420 cv, 11,5 s, R$ 94.000 a 104.000 |
| **Competição (turbo de pista, novo)** | ~560 a 600 cv, 10,5 a 10,8 s, R$ 115.000 a 125.000 | ~600 a 650 cv, 9,9 a 10,2 s, R$ 150.000 a 165.000 |
| Pro (bólido) | ~750 cv, 9,3 s, R$ 170.000 a 180.000 | ~810 cv, 8,6 s, R$ 225.000 a 235.000 |

No Astra os degraus passam a ser de 1,2 a 1,4 s cada, sem o salto de 2,6 s do fim. No Opala o salto
final, hoje de 2,9 s, vira dois de ~1,5 s. O turbo de rua fica uns
R$ 8.000 mais barato com a turbina de bucha, a cerâmica e a junta no preço de mercado, o que é fiel
ao Brasil: a entrada no turbo é barata, o caro é segurar a potência.

**Esforço**: 2 a 3 semanas. Catálogo (23 peças novas com peso instalado), campo de estágio, tela da
oficina (grupos, filtro, kits), `BuildPresets` reescrito para os IDs novos e com a preparação a mais,
mapa de peças antigas, BalanceSim e testes (18 arquivos do jogo e dos testes citam peças por ID).

**Risco para o save**: médio. Saem 11 IDs (8 de cárter e bomba de óleo, 1 blow-off, 2 pneus). O jogo já tem `StarterCatalog.LegacyParts`, que troca um
ID antigo por uma ou mais peças novas ao ler saves e carros online; a maior parte entra ali. Dois
casos pedem código novo: dois componentes que viram um (cárter + bomba de óleo: fica o conjunto
equivalente ao melhor dos dois) e pneus "fino/largo" que viram largura. Onde a peça nova vale menos
que a antiga, o jogador recebe a diferença em dinheiro. As peças base da encomenda sob medida
(`bielas_forjadas_h`, `virabrequim_forjado`, `bloco_competicao`, `cabecote_cnc`,
`comando_310_roletado`, as billet e a turbina base) **têm de manter o ID**, porque o ID da encomenda
é montado em cima dele. Estoque e carros do multiplayer passam pelo mesmo mapa.

**Risco para a carreira**: médio. Mudam os custos de cada preparação (hoje R$ 11.300 a R$ 226.000) e
entra um nível; o teto de pressão sem billet sobe de 4,0× para 4,6× a original (Astra: de 4,0 para
4,6 bar), o que mexe no topo das categorias Radial; prêmios e preços dos rivais precisam de uma rodada de `etapas`. A encomenda sob
medida segue a regra: última da lista, 40% sobre a anterior. Se a anterior mudar de preço, a
encomenda muda junto.

**Prós**: resolve os seis problemas do diagnóstico, menos a causa de fundo do comando; a loja fica
legível de ponta a ponta; as peças novas são as que o mercado brasileiro vende; os kits ensinam o
que anda junto; abre caminho para as categorias da opção C sem obrigar a fazê-las.
**Contras**: mexe em save; exige reequilibrar a carreira; mais tela para fazer; a turbina de bucha
grande e barata pode virar a compra óbvia se o atraso dela não pesar o bastante (tem de ser medido).

### Opção C — Oficina de verdade

Tudo da opção B, mais física nova, categorias por nível e identidade para o carro carburado.

**O que muda**

1. **Física nova**, cada item respeitando a regra de que patinar nunca é mais rápido:
   - **Respiração**: o comando só sobe a faixa de potência até onde cabeçote, admissão e escape deixam.
     Comando 310° em cabeçote original rende como um 272° e ainda perde em baixa. É a correção de
     fundo do item 3.2.
   - **Diferencial com efeito na tração**: o aberto perde tração quando uma roda patina; autoblocante,
     blocante e spool corrigem em degraus. Hoje o diferencial é só torque que aguenta.
   - **Wastegate de verdade**: válvula pequena em turbina grande não segura pressão baixa.
   - **Combustível pelo consumo real**: bicos e bomba dimensionados com o consumo de turbo (0,6) e os
     fatores de etanol (1,4) e metanol (2,1) do manual da FuelTech [B21].
   - **Amortecedores e barras** com efeito medido na largada, no lugar de um bônus pequeno.
2. **Categorias por nível**, como na arrancada brasileira. As seis de hoje viram dez:

| Nível | Dianteira | Traseira | Regra | Peso mínimo |
|---|---|---|---|---|
| Aspirado | DA | TA | Como hoje | 90% |
| Turbo C | DTC | TTC | Pneu de rua ou semi-slick até 215 mm, câmbio em H, uma turbina de bucha | 88% |
| Turbo B | DTB | TTB | Drag radial até 275 mm, uma turbina, sem sequencial, sem nitro, sem billet | 88% |
| Turbo A | DTA | TTA | Slick, nitro e billet liberados (as regras de hoje da Slick) | 80% |
| Força Livre | — | — | A "Livre" de hoje, também em pista oficial no fim da carreira | livre |

   **Isto muda uma regra existente**: a "Turbo Radial" se divide em C e B. Nitro, billet e pesos
   mínimos ficam como estão. A carreira (6 níveis × 8 etapas) ganha degraus de categoria.
3. **Carro carburado tem escada própria** de alimentação, com nomes sem o motor: "Carburador de Corpo
   Duplo", "Trio de Carburadores 40", "Quadrijet", até a "Conversão para Injeção", que libera bicos e
   módulo programável. Vale para Opala, Maverick, Chevette e os outros carburados de fábrica.
4. **Mais umas 70 peças**: downpipe e tubulação de pressão, segundo estágio de nitro, transbrake e
   níveis de Powerglide e TH400, semieixos por estrias (28 / 31 / 35 / 40), autoblocante e spool
   separados dos semieixos, amortecedores 90/10 e 50/50, célula de combustível, bancos e vidros como
   itens de alívio.

**Progressão esperada** (alvo)

| Nível | Astra GSi | Opala 4100 |
|---|---|---|
| Aspirado (DA / TA) | até 14,4 s (o aspirado forte de hoje) | até 14,2 s |
| Turbo C | 13,2 a 12,4 s, 260 a 330 cv, até ~R$ 60.000 | 13,0 a 12,0 s, 260 a 360 cv, até ~R$ 75.000 |
| Turbo B | 11,9 a 10,8 s, 400 a 560 cv, até ~R$ 120.000 | 11,5 a 10,2 s, 420 a 620 cv, até ~R$ 160.000 |
| Turbo A | 10,5 a 9,3 s, 600 a 760 cv, até ~R$ 180.000 | 9,9 a 8,6 s, 650 a 820 cv, até ~R$ 235.000 |
| Força Livre | abaixo de 9,3 s; sem teto | abaixo de 8,6 s; sem teto |

O custo por estágio é o da opção B; o que muda é que cada faixa passa a ter uma categoria onde ela é
competitiva, e o comando deixa de ser compra obrigatória antes do cabeçote.

**Esforço**: 6 a 10 semanas. Cinco mudanças de física com testes, `RaceCategory` e `CategoryRules`
novos, eventos e rivais da carreira, telas, multiplayer e recalibrar tudo no BalanceSim.

**Risco para o save**: alto. Além das peças, muda a lista de categorias: progresso de carreira,
recordes e salas online por categoria precisam de conversão. Não achei a categoria gravada em
`SaveData.cs`, mas recordes e multiplayer precisam ser conferidos antes.

**Risco para a carreira**: alto. A física nova muda o tempo de todos os carros; diferencial e
respiração mexem justamente nos pontos que a última calibração (patinação e ganho realista) acabou
de assentar.

**Prós**: é a mais fiel à arrancada brasileira; resolve a causa do problema do comando; cada peça
passa a ter função própria; as categorias dão objetivo para cada faixa de preparação.
**Contras**: cara e arriscada; reabre a calibração recém-feita; muita peça nova de uma vez dificulta
achar erro de equilíbrio; pede decisão sua sobre mudar a "Turbo Radial".

## 6. Comparação e recomendação

| Problema do diagnóstico | A | B | C |
|---|---|---|---|
| 3.1 Prévia com acerto velho | Resolve | Resolve | Resolve |
| 3.2 Comando carrega o ganho | Alivia (+31% → +25%) | Alivia | Resolve |
| 3.3 Degraus mortos e fora de ordem | Resolve a maioria | Resolve | Resolve |
| 3.4 Caro que perde para barato | Resolve o que é da prévia | Resolve | Resolve |
| 3.5 Peças que só rendem juntas | Avisa no texto | Kits de estágio | Kits de estágio |
| 3.6 Saltos e grupos curtos | Não | Resolve | Resolve |
| 3.7 Nomes e preços | Preços e dois nomes | Resolve | Resolve |
| 3.8 Grupos | Não | Resolve | Resolve |
| 3.8 Categorias de corrida | Não | Prepara | Resolve |

**Recomendação: opção B, em duas entregas.**

1. **Primeira entrega = opção A inteira.** Não tem risco de save e já tira o maior ruído. Dá para
   jogar e sentir antes de mexer na loja.
2. **Segunda entrega = o resto da B**: grupos, selo de estágio, kits, peças novas e a preparação
   "Turbo de Pista".
3. **Da C, só a "respiração"** (o comando render conforme o cabeçote), junto da segunda entrega. É o
   único item que nenhum ajuste de número resolve de verdade, é uma mudança pequena e localizada, e
   reforça a regra do ganho realista.

Deixaria as categorias por nível para depois, como decisão separada: é a parte mais cara da C e a
única que muda uma regra que você já fixou. A B já deixa as peças prontas para ela (turbina de bucha
e roletada, pneus por composto, câmbio em H e sequencial).

## 7. O que fica para você decidir

1. **Qual opção**: A, B ou C, e se a "respiração" entra junto.
2. **Comando**: aceita que o comando sozinho renda menos (de até +31% para até +25% na A, ou
   dependente do cabeçote na C)? Quem já comprou comando bravo perde cavalos.
3. **Turbinas**: trocar os nomes para "apelido (rotor em mm)" e ter a versão de bucha barata e a
   roletada cara do mesmo tamanho?
4. **Reembolso**: nas peças que saem ou baixam de preço, devolver a diferença em dinheiro?
5. **Cárter e bomba de óleo num componente só**: é menos fiel ao balcão (vendem separado), mas tira a
   armadilha e os degraus iguais. A alternativa é manter os dois e só enxugar a bomba para 3 degraus.
6. **Categorias por nível** (só na C): topa dividir a Turbo Radial em C e B?
7. **Conferência de preços**: a pesquisa só leu trechos de busca. Antes de fixar preço, vale você (ou
   uma sessão com a rede liberada) conferir as lojas da seção 8.

## 8. Fontes

Preços e potências são os dos trechos de busca, sem abertura das páginas (ver seção 2).

**Mercado brasileiro**

- [B1] https://www.regisracing.com.br/master-power
- [B2] https://www.regisracing.com.br/turbinas/turbo-r4449-3-44-05-x-49-5-145360hp-t3-master-power
- [B3] https://www.regisracing.com.br/turbinas/master-power-turbo-r6164-4-390-700-hp-61-x-64-5
- [B4] http://www.regisracing.com.br/turbinas/turbo-r6777-1-67-x-77-5-440800hp-t4-master-power
- [B5] https://www.regisracing.com.br/turbinas/turbo-r7677-1-76-5-x-77-5-5001000hp-t4-master-power
- [B6] https://www.itaturbos.com.br/item/Turbo-.70-Master-Power-R6568.html
- [B7] https://produto.mercadolivre.com.br/MLB-2707057727-turbina-roletada-rb494-master-power-200-430-hp--_JM
- [B8] https://lista.mercadolivre.com.br/turbina-master-power-roletada
- [B9] https://www.garage19racing.com.br/fabricantes/zr-turbos/turbina-apl-zr-42-/-48-zrturbos.html
- [B10] https://www.spaturbo.com.br/turbina-42-t3-master-power-r4449-com-refluxo-eixo-49-5mm-rotor-44mm/p
- [B11] https://turbogarage.com.br/produto/turbina-garrett-gtx3582r-gen-ii/
- [B12] https://www.fueltech.com.br/collections/all-products
- [B13] https://www.fueltech.com.br/blogs/news/ft450-x-ft550-qual-usar-tres-dicas-para-voce-fazer-a-melhor-escolha
- [B14] https://www.fueltech.com.br/collections/sparkpro
- [B15] https://racerxshop.com.br/index.php?_route_=Injecao-e-Ignicao-Controles-FuelTech
- [B16] https://www.bravinhos.com.br/ignicao-e-injecao/injepro-s3000-v2-injecao-programavel
- [B17] https://www.lojapandoo.com.br/pandoo-proinject-sem-chicote/up/MLBU1970816919
- [B18] https://www.bravinhos.com.br/bico-injetor-bosch-80-lbs-h
- [B19] https://www.rsperformance.com.br/kit-4-bicos-injetores-bosch-80-lbsh-sem-conector/p
- [B20] https://www.fueltech.com.br/collections/ft-injectors
- [B21] https://files.fueltech.com.br/manual/Portugues/TurboPRO.pdf
- [B22] https://onefastshop.com/blogs/blog/walbro-255-vs-350-vs-450-vs-525-which-walbro-fuel-pump
- [B23] https://www.karparts.com.br/produto/bomba-de-combustivel-externa-walbro-450lph-f90000267.html
- [B24] https://lista.mercadolivre.com.br/bomba-bosch-044
- [B25] https://lista.mercadolivre.com.br/acessorios-veiculos/bomba-aeromotive
- [B26] http://forum.oktaneclub.com/topic/31024-qual-o-limite-do-ap/ (fórum)
- [B27] https://www.fueltech.com.br/blogs/news/chevette-ap-turbo-detalhes-desempenho
- [B28] https://lista.mercadolivre.com.br/kit-forjado-ap-2.0
- [B29] https://www.regisracing.com.br/cabecote/prisioneiro-de-cabecote-vw-ap-8v-120mm-arp
- [B30] https://lista.mercadolivre.com.br/junta-cabecote-ap-turbo
- [B31] https://www.clubedovectra.com.br/forum/viewtopic.php?t=18691 (fórum)
- [B32] https://motordinamico.com/motores-opel-c20xe-y-c20let-2-0/
- [B33] https://pdfcoffee.com/preparacoes-motor-opala-6-cil-pdf-free.html (atribuição incerta)
- [B34] https://www.carnow.com.br/2026/10/05/a-historia-esquecida-dos-primeiros-opala-turbo/
- [B35] http://clubedoopalamarilia.blogspot.com/p/dicas.html (fórum)
- [B36] https://revistafullpower.com.br/ultimo-opala-roda-com-1-000-cv-no-4-1s/
- [B37] https://www.marcelinhospecialparts.com.br/comando_valvulas_opala_6cc_278%C2%BA_nitratado_KUIR
- [B38] https://lista.mercadolivre.com.br/comando-de-valvulas-278-opala
- [B39] https://classicracingparts.com.br/niveis-de-cabecotes-opala/opala-6-cil/
- [B40] http://carmaniacs.com.br/forummm/index.php?showtopic=6245 (fórum)
- [B41] https://preparados.com.br/topic/15721/ganhos-com-escapamento-4x1 (fórum)
- [B42] https://www.piramidparts.com.br/produto-categorias/embreagem/ceramic-power/
- [B43] https://www.displatec.com.br/index.php/pt-br/a-loja
- [B44] https://www.displatec.com.br/categoria-produto/embreagemmultidisco/?products-per-page=all
- [B45] https://www.jeffracing.com.br/produto/conjunto-7/
- [B46] https://driftforu.com/products/cambio-elite-sequencial
- [B47] https://lista.mercadolivre.com.br/cambio-powerglide e https://www.sterdicustom.com.br/cambio-automatico-tci-powerglide-712182-tci.html
- [B48] https://www.torettodragrace.com/blocantevwappara500cvestria8v-allforge/prod-7686285/
- [B49] https://ancona.app.br/diferencial/spool-blocante-100-cambio-vw-agua-ap-16v/
- [B50] https://lista.mercadolivre.com.br/semi-eixo-forjado-ap

**Arrancada: categorias, segurança, chassi**

- [A1] https://www.cba.org.br/upload/downloads//869/brasiliero-de-arrancada-regulamento-desportivo-2026-.pdf
- [A2] http://cba.org.br/upload/downloads//793/4-categoria-dianteira-turbo-c-dtc-.pdf
- [A3] https://cba.org.br/upload/downloads//869/3-dtb-nacional-regulamento-2026-.pdf
- [A4] https://autodromofueltech.com.br/wp-content/uploads/2026/07/CATEGORIA-DIANTEIRA-TURBO-A-DT-A.pdf
- [A5] https://autodromofueltech.com.br/wp-content/uploads/2026/07/CATEGORIA-TRASEIRA-STREET-TURBO-TST.pdf
- [A6] https://cba.org.br/upload/downloads//869/9-ttb-nacional-regulamento-2026-.pdf
- [A7] https://www.cba.org.br/upload/downloads/657/8-turbo-traseira-a-tt-a-2023-.pdf
- [A8] https://www.cba.org.br/upload/downloads//793/7-categoria-forca-livre-dianteira-fld-.pdf
- [A9] https://cba.org.br/upload/downloads//869/22-regras-gerais-nacional-2026-.pdf
- [A10] https://raceirp.com/wp-content/uploads/2024/04/2024-NHRA-Rulebook.pdf
- [A11] https://nationaldragster.s3.amazonaws.com/Rulebooks/2021%20NHRA%20Rulebook_21_01_28.pdf
- [A12] https://pascoaldragster.com/recordes.php
- [A13] https://lista.mercadolivre.com.br/pneus-slick-mickey-thompson-arrancada
- [A14] https://www.summitracing.com/parts/mtt-3453
- [A15] https://www.dynamicracetrans.com/Racing-Transmissions/Powerglide-Transmission
- [A16] https://www.atiracing.com/products/trans/pg/straight-cut-proglide.htm
- [A17] https://gearstar.com/transmissions/gm-performance-transmissions/th400-transmission/
- [A18] https://www.tciauto.com/products/torque-converters/drag-race/8-inch.html
- [A19] https://totalcontrolproducts.com/media/mageplaza/product_attachments/attachment_file/DataSheets/Axles_DS_WEB.pdf
- [A20] https://hybrid-racing.com/products/driveshaft-shop-level-5-9-850-hp-performance-axles-dc5-rsx-ep3-civic-si
- [A21] https://midwestchassis.com/pages/the-chromoly-confusion e https://www.chevelles.com/threads/chrome-moly-vs-mild-steel-cage.355793/ (fórum)
- [A22] https://www.thirdgen.org/forums/body/727982-weight-reduction.html (fórum)
- [A23] https://cba.org.br/upload/downloads//869/11-stt-nacional-regulamento-2026-.pdf
- [A24] https://cba.org.br/upload/downloads/638/5-standard-st-2022-.pdf

**Referências técnicas**

- [T1] https://en.wikipedia.org/wiki/Mean_effective_pressure
- [T2] https://epi-eng.com/piston_engine_technology/bmep_performance_yardstick.htm
- [T3] https://www.lsxmag.com/?p=6954
- [T4] https://www.streetmusclemag.com/?p=6598
- [T5] https://www.enginelabs.com/?p=296749 , https://www.enginelabs.com/?p=12837 e https://www.enginelabs.com/?p=6211
- [T6] https://www.jegs.com/tech-articles/how-much-horsepower-do-long-tube-headers-add/
- [T7] https://www.jegs.com/tech-articles/how-much-power-do-underdrive-pulleys-actually-add/
- [T8] https://automotivetechinfo.com/wp-content/uploads/2017/05/Vacuum-Pumps-and-Power.pdf
- [T9] https://www.garrettmotion.com/wp-content/uploads/2018/06/Turbo-Tech-103.pdf
- [T10] https://www.garrettmotion.com/racing-and-performance/performance-catalog/turbo/g-series-g35-1050/ e https://www.garrettmotion.com/racing-and-performance/garrett-g-series-g55-turbochargers/
- [T11] https://www.turbokits.com/precision-pro-mod-88-billet-turbo-cea-gen2-1650hp.html , https://www.precisionturbo.com/p378352-gen-2-pt9803-pro-mod e https://www.dragzine.com/features/pri-2016-precision-turbo-unveils-gen-pro-mod-turbo-lineup/
- [T12] https://www.garrettmotion.com/wp-content/uploads/2019/10/GAM_Turbo-Tech-101_BASIC.pdf
- [T13] https://nzperformance.co.nz/blogs/tech-guides/external-wastegate-size-guide
- [T14] https://www.hpacademy.com/blog/air-to-air-vs-water-to-air-intercoolers/ e https://www.crossfireforum.org/forum/archive/index.php/t-59061.html
- [T15] https://waltonmotorsport.com/blogs/latest-news/top-10-blow-off-valve-myths-explained
- [T16] https://www.jegs.com/i/nos-741-05218nos-wet-nitrous-plate-system , https://jegs.com/p/NOS/NOS-Wet-EFI-Nitrous-Fogger-Systems/751926/10002/-1 e https://performanceracing.com/magazine/featured/05-01-2023/squeeze-play
- [T17] https://www.hpacademy.com/technical-articles/ethanol-explained/
- [T18] https://www.holley.com/blog/post/the_science_behind_why_water_methanol_injection_works_so_well/
- [T19] https://speedmaster79.com/product-overview/connecting-rods
- [T20] https://www.enginelabs.com/?p=170840 e https://www.enginelabs.com/?p=283495
- [T21] https://www.dragzine.com/?p=44810
- [T22] https://jalopnik.com/2154296/stage-1-2-3-engine-tuning-standards/ e https://8020automotive.com/tuning-stages-stage-1-2-3-tunes/
