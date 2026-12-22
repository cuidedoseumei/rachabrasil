# Instagram do Racha Brasil: estratégia do perfil

Estratégia aprovada pelo dono em linhas gerais; nada foi publicado. **Linha visual escolhida por ele: C (Cartaz de
arrancada) no feed, A (Noite de racha) nos stories e Reels.** Peças em `pecas/`, textos em `legendas.md`, roteiros em
`reels.md`, datas em `calendario.md`. Os números vêm do catálogo e do
simulador do jogo (`dotnet run --project Tools/BalanceSim`), com os carros originais.

## Perfil

| Campo | Proposta |
|---|---|
| Nome de usuário | **@rachabrasil.jogo** (reservas: @jogorachabrasil, @rachabrasil.oficial) |
| Nome exibido | Racha Brasil · Jogo de arrancada |
| Categoria | Videogame |
| Link | Página do jogo na Play Store, quando existir. Até lá, sem link |
| Foto | Ícone "RB" já aprovado, com folga para o corte redondo |

A disponibilidade dos nomes de usuário não foi conferida: isso só dá para ver na hora de criar a conta.

**Bio (limite de 150 caracteres)**

Antes do lançamento:

> Jogo de arrancada com os carros do Brasil 🏁
> Prepare, alinhe e acelere: 201 e 402 m
> Do carro de rua à lenda das pistas
> Em breve, grátis no Android

O jogo será grátis (confirmado pelo dono). Depois do lançamento, a última linha vira "Baixe grátis na Play Store".

## Destaques

1. **Garagem**: carros do jogo, um por story
2. **X1**: enquetes e resultados
3. **Dicas**: burnout, largada, troca, pneu, turbo
4. **Pistas**: Reta 011 e Aeroporto Abandonado
5. **Bastidores**: como a pixel art e o som são feitos
6. **Novidades**: testes, lançamento e atualizações

## Pilares

| Pilar | O que é | De onde vem no jogo | Objetivo |
|---|---|---|---|
| Carro da semana | Um nacional com ficha: cv, kgfm, peso, ano | 61 carros do catálogo | Memória afetiva, "tive um desses" |
| X1 da rua | Dois carros, uma pergunta. Resposta no story, dois dias depois | Tempos do simulador | Comentário e volta ao perfil |
| Dica de pista e de preparação | Um conceito por post | Burnout, pinheirinho, two-step, pneu, turbo, miolo | Salvamento |
| Bastidores | Pixel art, posto, plateia, som criado por código | Ferramentas do repositório | Confiança em quem faz |
| Lançamento | Testes, Play Store, novidades | Decisões do dono | Instalação |

## Frequência

- Segunda: carro da semana. Quarta: dica ou carrossel. Sexta: X1.
- Quinta: Reel. Sábado, semana sim, semana não: bastidores ou carrossel.
- Stories: resultado do X1 no domingo e um story de apoio no meio da semana.
- Dá 4 a 5 publicações por semana no lançamento; depois, 3 por semana já mantém o perfil vivo.

## Formato

- Feed em 1080x1080. A grade do perfil hoje mostra as miniaturas em 3:4 e corta cerca de 135 px de
  cada lado do quadrado, por isso todo texto fica nos 780 px do meio.
- Legenda curta: gancho na primeira linha, um dado real, uma pergunta no fim.
- 5 hashtags específicas por post, sem nome de montadora.

## Cuidados

- **Números.** Usar só o que `fonte/telemetria` mede: parte dos valores de `docs/ARQUITETURA.md` (erros de preparação,
  degraus da carreira) ficou para trás em relação ao código. Hoje a carreira tem 6 níveis de 8 etapas.
- **Racha é só no jogo.** O nome do jogo pode ser lido como incentivo a corrida de rua. Toda legenda de
  X1 e de pista de rua fecha com "No jogo é racha. Na vida real, só em pista fechada".
- **Nomes de carros.** Usar só os que não contêm nome de modelo real: Fusqueta, Chevettão, Opalão,
  Golzera, Uninho, Brasilinha, Monzão, Omegão, Mavericão, Corsinha, Santanão, Veronão, Vectrão, Calibrão.
  Ficam de fora Dodjão Charger, Voyageira, Kadettão, Passatão, Corcelão, Escortão, Paliozinho, Golfão,
  Landauzão, Civiczão e os importados de luxo.
- **Siglas de versão** (GSi, GTI, XR3, AP) também ficam fora das peças.
- **Pistas.** O catálogo tem cinco pistas com nome de autódromo real. As peças citam só as duas
  fictícias, Reta 011 e Aeroporto Abandonado; as outras aparecem sem nome.
- **Telas do jogo.** Menus, painel e corrida só com captura real, quando houver build.
