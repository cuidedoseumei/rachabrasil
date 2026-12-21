# Frente 4 da opção C: peças novas e carro carburado

Branch `claude/opcao-c-pecas`. Medido com `Tools/BalanceSim` (`preparacoes`, `ganho`, `lista-pecas`, `etapas`).

## O que entrou

| Item | Peças (ID) | Observação |
|---|---|---|
| Coletor de escape (`PartSlot.ColetorEscape` = 39, `PartSlotCount` = 40) | `coletor_escape_original`, `coletor_4x2x1` (R$ 1.400, +2,5%), `coletor_4x1_inox` (R$ 2.800, +4%), `coletor_turbo_reforcado` (R$ 1.200, +1%, enche 4% antes), `coletor_turbo_tubular` (R$ 3.500, +2%, enche 8% antes) | O do aspirado não trabalha com turbina e o da turbina não trabalha sem ela (`InductionRules.ManifoldWorks`). Fica no grupo "Admissão e escape" |
| Escapamento | `escape_2_5` (R$ 900, +1%), `escape_3` (R$ 1.600, +2%), `escape_aberto` (R$ 600, +2,5%, perde em baixa) | `escape_dimensionado_3` saiu: vira `escape_3` + `coletor_4x1_inox` |
| Admissão (5 degraus de injeção) | `admissao_filtro` (R$ 400, +1%), borboleta maior (+1,5%), coletor de alta (+2,5%), `admissao_coletor_alta_borboleta` (R$ 3.800, +3,2%), borboletas individuais (+4%) | O topo ficou em +4% (e não +5,5%) para o fluxo do topo aspirado não subir mais que 2% |
| Carro carburado (`CarData.carbureted`, lista em `StarterCatalog.CarburetedCars`) | `carburador_corpo_duplo` (R$ 1.600), `carburador_trio_40` (R$ 4.800), `carburador_quadrijet` (R$ 5.600), `conversao_injecao` (R$ 3.800) | Ficam no componente Admissão. O carburador dá o fluxo e o combustível (`fuelPumpCapacityCv`: 240 / 340 / 460 cv). Bicos, programável e admissões de injeção só depois da conversão (`CarBuild.CanInstall`). Save antigo com injeção num carburado ganha a conversão ao abrir |
| Bomba de 450 L/h | `bomba_450` (R$ 1.600, 1.000 cv na escala de hoje) | Entre a de 255 L/h e as duas em paralelo; a frente 2 refaz as capacidades |
| Bi-disco de cerâmica | `embreagem_bidisco` (R$ 3.200, 3,4×, sem ser deslizante) | Entre a cerâmica e a multidisco |
| Intercooler | `intercooler_ar_ar_grande` (R$ 3.200, 65%); ar-ar 55%, ar-água 78%, gelo 92% | |
| Miolo | `virabrequim_nitretado` (R$ 2.500, 2,8×), `bloco_cinta` (R$ 3.500, 2,8×; pressão segura igual à do original) | IDs base da encomenda sob medida não mudaram |
| Pneus por composto | `pneu_esportivo` (Esportivo de Rua, R$ 1.800, tipo Rua, com largura), `pneu_radial` (Semi-Slick, R$ 3.800), drag radial, slick, `pneu_slick_pro` (R$ 10.500) | `pneu_radial_largo` e `pneu_slick_estreito` saíram: abrem como semi-slick e slick na mesma largura de antes (`StarterCatalog.LegacyTires`, `GameDatabase.GetLegacyTire`) |
| Preparação "Turbo de Pista" (`CarPrep.TurboDePista` = 5; `Bolido` virou 6) | drag radial (slick na classe Slick), 2,3 bar (2,4 no motor de 3 L ou mais), turbina de 60 mm de bucha no 2.0 e de 68 mm no 4.1, pistões e bielas de competição, virabrequim nitretado, bloco encamisado, metanol | Entrou em `RivalMatcher.AllPreps` e na Corrida Rápida |

Reembolso: `RevisedPrices` ganhou `escape_dimensionado_3`, `escape_2_5`, `pneu_radial_largo` e `pneu_slick_estreito`
(`CatalogVersion` continua 2). O reembolso agora soma os dois componentes de uma peça que virou duas, e o pneu
numa largura conta o preço da base.

## Números (402 m do Velopark, de prateleira, largada acertada)

| Preparação | Astrinha GSi | Opalão 4100 |
|---|---|---|
| Turbo forte | 403 cv, 11,88 s, R$ 80.700 | 425 cv, 11,50 s, R$ 112.190 |
| **Turbo de pista** | **596 cv, 10,71 s, R$ 122.200** | **650 cv, 10,19 s, R$ 164.840** |
| Bólido | 762 cv, 9,10 s, R$ 173.700 | 818 cv, 8,62 s, R$ 234.910 |

Topo aspirado (metanol): Astra 282 → 283 cv, Opala 331 → 336 cv (comparado com o melhor escape de antes, o
coletor + 3"). Fluxo de peças do topo: +2,0%.

## Carreira (`etapas`, antes e depois da frente 4)

Prêmios e inscrições não mudaram (308.750 no total das 48 etapas). Folga = dinheiro antes da etapa (R$ 14.000
iniciais + prêmios − inscrições, sem reparo, revenda, aposta nem revanche) − carro − peças da preparação que a
etapa pede:

| Trecho | Antes | Depois | Por quê |
|---|---|---|---|
| Estreante 6 a Nacional 8, carburados (Chevettão, Golzera Quadrado, Opalão) | — | R$ 1.000 a 3.900 menos de folga | Semi-slick de R$ 3.800 (era R$ 2.800 o fino) e Conversão para Injeção (R$ 3.800) do aspirado forte para cima |
| Mesmo trecho, Astrinha (injeção) | — | igual (±R$ 1.000) | O semi-slick largo ficou R$ 800 mais barato |
| Elite 4 a 7, Chevettão, Golzera e Astrinha | bólido: −R$ 5 mil a −R$ 42 mil | Turbo de Pista: −R$ 2 mil a +R$ 29 mil | O degrau novo cobre o buraco entre o Turbo Forte e o Bólido |
| Elite 7 e 8, Golzera e Astrinha | bólido: −R$ 14 mil a −R$ 25 mil | igual | Ali o ritmo já pede bólido |
| Lenda 1 a 5, Opalão | bólido: −R$ 75 mil a −R$ 8 mil | −R$ 80 mil a −R$ 13 mil | Conversão e preços (×1,3); Lenda 6 e 8 passam a aceitar o Turbo de Pista (+R$ 60 mil e +R$ 88 mil) |

**Ajuste de prêmios** (`CareerEvents.LevelMoney`): Amador 0,8 → 1,0 e Regional 2,0 → 2,2, prêmio e inscrição
(também escala os eventos especiais desses níveis). Nacional, Elite e Lenda não mudam. A carreira inteira passa
de R$ 308.750 para R$ 314.150 (+1,7%). Folga dos carburados contra antes da frente 4:

| Trecho | Chevettão | Golzera Quadrado | Opalão | Astrinha |
|---|---|---|---|---|
| Amador 1 a 4 | −R$ 2 mil a −R$ 1 mil | −R$ 1 mil a 0 | −R$ 1 mil a 0 | igual a +R$ 1 mil |
| Amador 5 a Regional 8 | −R$ 2 mil a +R$ 1 mil | −R$ 1 mil a +R$ 2 mil | igual a +R$ 4 mil | +R$ 1 mil a +R$ 6 mil |
| Nacional | +R$ 2 mil a +R$ 3 mil | +R$ 2 mil a +R$ 3 mil | +R$ 1 mil a +R$ 4 mil | +R$ 5 mil a +R$ 7 mil |

O começo do Amador ainda fica uns R$ 1 mil a 2 mil abaixo no Chevettão (o semi-slick do mexido custa R$ 1.000 a mais).
O `CareerEvents.cs` é da frente 1: na junção, manter estes dois números. Conferir de novo depois da junção.

## Para a junção

- Arquivos fora da lista da frente, com mudança de uma ou duas linhas: `CarPhysicsCalculator.cs` (coletor nos
  componentes de respiração, enchimento da turbina, combustível do carburador em `InjectorFlowCv`),
  `CarPhysicsCalculator.Reliability.cs` (desgaste do coletor), `PartInsight.cs` e `TuningManager.GetOffers`
  (frente 3: coletor na ficha e carburador fora da loja do carro de injeção), `UsedCarLot.cs`, `RivalMatcher.cs`
  (frente 1: `TurboDePista` em `AllPreps`), `RaceScreens.cs`, `RecordedEngineSound.cs`, `CarBuild.CanInstall`,
  `GameDatabase.cs`, `TireSizes.cs`, `SaveMapper.cs`.
- Tiers mudaram em bomba, embreagem, intercooler, virabrequim, bloco, admissão e pneus (as peças novas entraram
  no meio). A frente 2 mexe nas capacidades das bombas: a de 450 L/h está em 1.000 cv na escala de hoje.
- O Golzera Quadrado AP é carburado de fábrica: testes que compram injeção nele fazem a conversão antes.
