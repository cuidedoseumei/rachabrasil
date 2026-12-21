# Frente 2: física das peças que só "aguentavam"

Branch `claude/opcao-c-fisica`, saído da base da opção C. Medido no Velopark, 402 m, com o acerto automático
(`BuildPresets.Create` + `TuneForTrack`), antes e depois.

## O que mudou

| Peça | Física nova | Onde |
|---|---|---|
| Diferencial | O aberto dá às duas rodas o torque da que tem menos chão. A diferença de peso entre as rodas vem da pista (3% numa pista boa, mais na irregular), do eixo pulando na largada e, no eixo rígido, da reação do cardã. Autoblocante (bias 1,6), blocante (6) e spool corrigem em degraus. **Referência**: o carro de rua (diferencial aberto, sem barras, amortecedor original, pista boa) tem a tração de hoje, porque foi nele que o atrito dos pneus foi medido. | `CarPhysicsCalculator.Traction.cs` (`AxleGripFactor`, `AxleShare`), `PartData.diffBiasRatio`, peça nova `diferencial_autoblocante` |
| Wastegate | Turbina com vazão de 900 cv ou mais por turbina (60 mm) não tem válvula interna. A válvula alivia uma vazão (`PartData.wastegateValveCv`: 38 mm 600 cv, 44 mm 900, 60 mm 2000); o resto do escape empurra a turbina acima do mapa ("boost creep"), com a turbina cheia e o giro subindo. A injeção não baixa a pressão abaixo disso, nem na largada; o que passa do mapa entra sem combustível (não rende, empobrece e detona). | `CarPhysicsCalculator.cs` (`WastegateCreepBar`, `CreepBoostBar`, `SteadyBoostBar`, `UpdateBoost`, `EngineTorqueKgfm`), aviso `WastegatePequena` |
| Bicos e bomba | Manual da FuelTech: 1,6 cv por lb/h no aspirado (consumo 0,5, 80% de abertura); com turbo 0,6 (o mesmo bico alimenta ÷ 1,2); etanol 1,4× e metanol 2,1× a vazão da gasolina. A bomba de 255 L/h alimenta ~500 cv na gasolina com turbo (600 no aspirado); duas em paralelo, ~1000. O bico e a bomba originais de um turbo de fábrica já vêm do tamanho do turbo. | `CarPhysicsCalculator.cs` (`InjectorFlowCv`, `FuelPumpCapacityCv`, `FuelConsumptionFactor`, `FuelFlowFactor`), `PartData.CvPerInjectorLbPerHour = 1,6` |
| Barras e amortecedores | Na largada, com pneu que agarra (atrito de pico de 0,9 a 2,0), o eixo sem barras pula (wheel hop): as duas rodas perdem chão e uma alivia, o que pesa ainda mais no diferencial aberto. O pulo some em ~0,6 s. Barras (`launchHopControl`: 0,6 / four-link 0,85 / de competição 1) e amortecedores (`damperLaunchControl`: 0,3 / 0,6 / 0,8, mais a regulagem do acerto) seguram o pulo. Na tração dianteira o amortecedor de arrancada ainda atrasa a saída do peso do eixo de tração. A referência do slick é o carro de arrancada (barras + amortecedor de arrancada), onde ele foi calibrado: slick sem barras perde. | `CarPhysicsCalculator.Traction.cs` (`ResolveDifferentialAndLaunch`, `LaunchHopAt`, `TractionLimitN` com o tempo da largada) |

Patinar continua sendo o que mais faz perder tempo: tudo isso só mexe no limite de tração; a pressão que sobe
sozinha nunca rende (entra sem combustível) e só pode deixar o carro patinar mais.

## Números: preparações prontas (402 m, s)

| Carro | Original | Mexido | Aspirado forte | Turbo de rua | Turbo forte | Bólido |
|---|---|---|---|---|---|---|
| Astrinha GSi | 16,963 → 16,972 | 15,654 → 15,654 | 14,224 → 14,224 | 13,188 → 13,181 | 11,517 → 11,505 | 9,084 → 12,912 (com wastegate 60: 8,879) |
| Opalão 4100 | 18,125 → 18,144 | 15,792 → 15,792 | 13,087 → 13,111 | 13,026 → 13,028 | 11,032 → 10,991 | 8,279 → 12,617 (com wastegate 60: 8,298) |
| Golzera AP | 17,913 → 17,923 | 16,275 → 16,279 | 14,352 → 14,352 | 13,734 → 13,752 | 11,859 → 11,839 | 8,904 → 13,456 (8,938) |
| Chevettão | 20,001 → 20,005 | 19,198 → 19,198 | 16,192 → 16,192 | 15,465 → 15,465 | 13,706 → 13,665 | 10,703 → 10,703 |
| Mavericão V8 | 17,229 → 17,272 | 16,197 → 16,197 | 13,525 → 13,525 | 13,196 → 13,228 | 11,061 → 11,021 | 8,554 → 12,631 (8,586) |
| Kadettão GSi | 17,381 → 17,390 | 15,728 → 15,728 | 13,804 → 13,850 | 13,237 → 13,238 | 11,569 → 11,544 | 8,805 → 13,052 (8,933) |
| Mareão Turbo | 15,838 → 15,848 | 14,667 → 14,667 | 13,212 → 13,212 | 13,688 → 13,688 | 12,273 → 13,192 (com wastegate 60: 12,258) | 9,069 → 13,993 (9,064) |
| Lancerão Evo | 13,250 → 13,250 | 12,899 → 12,899 | 11,883 → 12,528 (bicos 120 + bomba dupla: 11,750) | 12,117 → 12,219 (bomba dupla: 12,225) | 11,046 → 11,740 (wastegate 60: 11,047) | 8,618 → 8,584 |

## O que as preparações precisam (listas de `BuildPresets`, outra sessão)

1. **Bólido: `wastegate_60`.** A `turbina_grande_roletada` (68 mm) e as encomendadas de 82 a 88 mm não têm
   válvula interna. Sem ela o Bólido vai de ~8,3–9,1 s para 12,6–14,0 s. (O Chevettão, de motor abaixo de 1,5 L,
   usa a turbina de 47 mm e não precisa.)
2. **Turbo Forte: `wastegate_60`.** As turbinas encomendadas (66 a 78 mm) também passam de 60 mm; sem a válvula o
   preparador recusa a encomenda e fica na turbina de prateleira (o Lancer e o Mareão perdem 0,7 a 0,9 s).
3. **Kit de injeção do Aspirado forte e do Turbo de rua (`modulo_ft300`, `bicos_80`, `bomba_alta`)**: alimenta
   ~430 cv na gasolina com turbo, ~300 no etanol. Nos turbo de fábrica fortes (Lancer e parecidos) pede
   `bicos_120` e `bomba_dupla`.

Com isso, as preparações voltam aos tempos de hoje (tabela acima, entre parênteses).

## Peças, uma a uma (variação no tempo dos 402 m, acerto refeito)

| Peça | Astra original | Astra turbo de rua | Astra turbo forte | Opala original | Opala turbo de rua | Opala turbo forte |
|---|---|---|---|---|---|---|
| Diferencial autoblocante (novo) | −0,12 | −0,08 | −0,09 | −0,37 | −0,22 | −0,32 |
| Diferencial blocante | −0,12 | −0,08 | −0,08 | −0,38 | −0,21 | −0,32 |
| Spool Pro Mod | −0,35* | −0,05 | −0,08 | −0,43 | −0,18 | −0,39 |
| Barras de tração | −0,05 | −0,07 | −0,04 | −0,02 | −0,10 | −0,16 |
| Four-link | — | — | — | −0,01 | −0,20 | −0,22 |
| Four-link de competição | — | — | — | −0,01 | −0,21 | −0,28 |
| Amortecedores esportivos | −0,04 | −0,03 | montada | +0,03 | −0,05 | montada |
| Amortecedores de arrancada | −0,08 | −0,07 | −0,04 | +0,02 | −0,10 | −0,09 |
| Amortecedores duplo-reguláveis | −0,16 | −0,10 | −0,07 | −0,05 | −0,11 | −0,13 |

Antes: diferenciais de −0,02 a +0,04 s, barras −0,02 a −0,06, amortecedores −0,01 a −0,11.
\* Os 15 kg do spool ficam sobre o eixo de tração, que no Astra é o da frente.

No Bólido de slick o Opala é limitado pela frente que levanta (sem wheelie bar), e os diferenciais quase não
mudam o tempo; no Astra de slick, o autoblocante e o spool tiram 0,03 a 0,05 s. Tirar as barras do Bólido custa
+0,04 s (Astra) e +0,07 s (Opala); tirar o amortecedor de arrancada, +0,03 s (Astra).

Bicos e bomba (Astra turbo de rua, 263 cv no etanol): bicos de 42 lb −92 cv, de 60 lb −19 cv (antes, tudo acima
de 60 lb dava 0); no Turbo Forte (471 cv), os bicos de 80 lb faltam (+0,83 s) e a bomba de 255 L/h falta (+0,41 s).

Wastegate: no Turbo de rua (turbina de 47 mm, com válvula interna) as externas mudam pouco (−0,05 a +0,01 s,
o enchimento mais rápido), como na vida real. No Bólido (68 mm, 4,2 bar) a falta dela custa +4,1 a +4,3 s.
Com pressão baixa numa turbina grande a válvula pequena não segura: Opala turbo de rua (1,2 bar) com a turbina
de 68 mm faz 13,14 s com a de 60 mm, 13,27 com a de 44 mm (abre a 0,98 bar), 15,59 com a de 38 mm (2,15 bar: o
acerto tem de baixar o mapa) e 16,39 sem válvula. No Astra 2.0 com a mesma turbina não muda nada: o motor
pequeno não sopra escape suficiente para a pressão subir sozinha.

## Para as outras frentes

- **Loja e oficina (frente 3)**: `CarPhysicsCalculator.InjectorFlowCv(build)` e `FuelPumpCapacityCv(build)`
  já devolvem "cv na gasolina neste motor" (com turbo, ÷ 1,2): servem direto para o "sobra X%". Para a linha
  "Precisa de": turbina sem válvula interna (`CarPhysicsCalculator.HasInternalWastegate(turbina) == false`) pede
  wastegate externa; a vazão de cada válvula está em `PartData.wastegateValveCv`. O diagnóstico ganhou o aviso
  `BuildWarningType.WastegatePequena`. A peça nova `diferencial_autoblocante` precisa de estágio em `PartStages`
  (sugestão: Pista).
- **Junção**: `FuelDatabase.flowFactor` (1,45 e 2,20) já não entra na física (que usa 1,4 e 2,1 de
  `PhysicsConstants`); dá para alinhar o `FuelType.cs` depois.
- **BalanceSim `ganho`**: a linha ".63 + cabeçote + 272" usa a turbina de 60 mm sem wastegate e caiu de 366 para
  291 cv no Astra (383 → 194 no Opala); com `wastegate_60` na lista, 321 e 375 cv (o bico de 160 lb fica justo no
  metanol com turbo e mapa rico).
  A linha ".42 0,5 bar gasolina" caiu de 179 para 153 cv: o bico original não alimenta o turbo.
- **Testes** (`dotnet test Tools/CoreTests`: 441 de 442; 14 testes novos em `HoldingPartsPhysicsTests`):
  `TestGarage.Preset` monta a preparação com a wastegate que a turbina pede (vira o próprio `Create` quando a
  lista do Bólido trouxer a válvula). Os testes de carreira usam o Bólido pronto por dentro do `RivalMatcher`
  (ritmo da etapa e rivais) e dependem da `wastegate_60` na lista: hoje falha
  `CareerAndSaveTests.StockCar_WinsTheStart_ButNotTheAmador_WithoutParts` (e, conforme o ajuste,
  `Rival_IsUsuallyAnotherCar…`). Conferido pondo a válvula no Bólido e no Turbo Forte numa cópia local (não
  enviada): os dois passam, junto com os do Bólido (o Omegão rival cansado em 8,801 s contra alvo de 8,811 s no
  n5_e8).
