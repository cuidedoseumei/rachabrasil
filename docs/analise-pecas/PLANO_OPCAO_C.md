# Opção C: o que já está feito e as frentes que faltam

Decisões do usuário (21/12): opção C; o comando depende do cabeçote; turbinas com nome novo; reembolso;
cárter e bomba de óleo juntos; Turbo Radial dividida. A análise está em `ANALISE_PROGRESSAO.md`.

## Base (feita neste branch, `claude/adoring-tesla-ig41ot`)

| Item | Onde |
|---|---|
| Prévia da oficina com a largada acertada dos dois lados | `TuningManager.Compare` |
| Comando só sobe a faixa até onde cabeçote, admissão e escape respiram | `CarPhysicsCalculator.CamBandShift`, `PhysicsConstants.CamBand*`, `VehicleSpec.camBandShift*` |
| Cárter + bomba de óleo = "Lubrificação" (componente `PartSlot.Carter`); `PartSlot.BombaOleo` fica só para save antigo e não aparece na oficina | `StarterCatalog`, `CarPhysicsCalculator.OilPumpStages`, `GameEnums` |
| Turbinas com apelido e rotor em mm, de bucha e roletadas (`turboShaft` 0 ou 1) | `StarterCatalog` |
| Escape em ordem (aberto no meio, coletor + 3" no topo), preços pelo mercado, "de Nitrometano", bielas "Forjadas" e "Forjadas Pro" | `StarterCatalog` |
| Reembolso ao abrir save antigo (`catalogVersion` < `StarterCatalog.CatalogVersion`) | `SaveMapper.CatalogRefund`, `StarterCatalog.RevisedPrices` |

Regras para quem continuar:

- **Não trocar o ID** das peças base da encomenda sob medida (`SpecialOrders.BaseId`).
- Peça que sai entra em `StarterCatalog.LegacyParts`; se sai ou baixa de preço, o preço antigo entra em
  `RevisedPrices` e `CatalogVersion` sobe (uma vez só para a opção C: fica em 2 até a entrega final).
- Regras fixas do jogo: ganho realista pela PME; patinar nunca é mais rápido; peças universais (nome sem
  o motor); encomenda sob medida por último e 40% acima; billet só no topo (Turbo A) e na Livre; mapa
  padrão da programável rende no máximo 80%; nitro só no topo e na Livre; gaiola por tempo.
- Conferir com `dotnet test Tools/CoreTests` (uns 8 minutos) e com o `Tools/BalanceSim`
  (`ganho`, `lista-pecas`, `etapas`).

## Frentes que faltam

Cada frente trabalha num branch próprio, saído deste, e mexe nos arquivos da sua coluna. Onde duas
frentes tocam o mesmo arquivo, a região de cada uma está dita, para a junção não dar conflito.

### 1. Categorias por nível (Turbo C / B / A)

- `RaceCategory`: `DTR`/`TTR` viram Turbo B (`DTB`/`TTB`), `DTS`/`TTS` viram Turbo A (`DTA`/`TTA`), com os
  mesmos números; entram `DTC = 7` e `TTC = 8`.
- Turbo C: pneu de rua ou semi-slick (drag radial não), até 215 mm; câmbio em H (sem engate rápido,
  sequencial ou automático); uma turbina de bucha (a de fábrica vale); sem nitro, billet e nitrometano;
  peso mínimo de 88%.
- Turbo B: como a Radial de hoje, mais: uma turbina só, sem sequencial.
- Turbo A: como a Slick de hoje. Aspiradas e Livre não mudam.
- `EventClass` ganha a Turbo C; a carreira (`CareerEvents`), os rivais (`BuildPresets`, `RivalMatcher`)
  e as telas passam a usar os três níveis.
- Arquivos: `GameEnums.cs` (só `RaceCategory` e os rótulos dela), `CategoryRules.cs`, `Career/*`,
  telas de carreira, corrida e multiplayer, testes. No catálogo, só marcar o drag radial
  (campo novo `PartData.dragRadial`).

### 2. Física das peças que hoje só "aguentam"

- Diferencial: o aberto perde tração quando uma roda patina; autoblocante, blocante e spool corrigem em
  degraus. Nunca pode deixar patinar ser mais rápido.
- Wastegate: válvula pequena em turbina grande não segura pressão baixa; turbina de 60 mm para cima não
  tem válvula interna.
- Bicos e bomba pelo consumo real: turbo 0,6; etanol 1,4×; metanol 2,1× (manual da FuelTech).
- Amortecedores e barras com efeito medido na largada.
- Arquivos: `Physics/*`, campos novos em `PartData.cs`, e no catálogo só as peças de diferencial,
  wastegate, bicos, bomba de combustível, amortecedores e barras.

### 3. Oficina: grupos, estágio e kits

- Dez grupos (ver a análise, opção B, item 3); o paraquedas vai para "Carroceria e segurança" e a junta
  para "Motor".
- Selo de estágio em toda peça (Rua, Forte, Pista, Competição, Pro): campo `PartData.stage`, atribuído
  por uma tabela num arquivo novo (`Data/PartStages.cs`), para não disputar o `StarterCatalog`.
- Kits de estágio: o conjunto que anda junto, o que o carro já tem e o que falta.
- Loja mostra "aguenta X kgfm" (câmbio, embreagem, cardã, diferencial), "sobra X%" (bicos, bomba) e
  "a partir de X cv" (turbinas); linha "Precisa de" nas descrições.
- Arquivos: `GameEnums.cs` (só `PartGroup`), `Tuning/*`, `Game/UI/*`, `Data/PartStages.cs` (novo).

### 4. Peças novas e carro carburado

- Coletor de escape separado do escapamento (componente novo, `PartSlot` 39); admissão com 5 degraus;
  bomba de 450 L/h; bi-disco de cerâmica; intercooler ar-ar grande; virabrequim nitretado; bloco com
  cinta; pneus por composto (a largura já se escolhe na compra); preparação pronta "Turbo de Pista"
  entre o Turbo Forte e o Bólido.
- Carro carburado de fábrica com escada própria de alimentação (carburador duplo, trio de 40,
  quadrijet, conversão para injeção), com nomes sem o motor.
- Arquivos: `StarterCatalog.cs` (peças), `CarData.cs`, `GameEnums.cs` (só `PartSlot`),
  `BuildPresets.cs` (só as listas de peças das preparações), `LegacyParts`, `RevisedPrices`.

## Junção

As frentes voltam para este branch na ordem 4, 2, 1, 3. Depois: regenerar as tabelas desta pasta com
`lista-pecas`, rodar `etapas` e conferir prêmios e custos da carreira.

## Depois da junção (pedido do usuário em 21/12)

Reespaçar a escada de pistões e bielas, hoje com um salto de 2,2× no meio (Astra: 34 → 44 → 61 → 133 →
147 kgfm). Alvo da análise: pistões em 1,3× / 2,0× / 3,0× / topo e bielas em 2,0× / 3,0× / billet
(Astra: 44 / 68 / 100 / 147 kgfm). Fica para depois de juntar as quatro frentes porque mexe no limite
de todas as preparações prontas: cada uma tem de ser conferida de novo no BalanceSim.

**Feito em 21/12:** pistões e bielas reespaçados. Forjados de 1,8× para 2,0×; de competição (pistões 2618 e
bielas Pro) de 4,0× para 3,0×. Limite do motor, Astra: 34 / 44 / 67 / 100 / 147 kgfm; Opala: 56 / 71 / 107 /
157 / 226 kgfm. As preparações prontas ficaram iguais, menos o Bólido do Astra (762 → 755 cv, 9,09 → 9,12 s).
