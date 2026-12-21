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

## O que as preparações precisam (listas de `BuildPresets`)

1. **Bólido: `wastegate_60`** — feito. A `turbina_grande_roletada` (68 mm) e as encomendadas de 82 a 88 mm não
   têm válvula interna. Sem ela o Bólido ia de ~8,3–9,1 s para 12,6–14,0 s.
2. **Turbo Forte: `wastegate_60`** — feito. As turbinas encomendadas (66 a 78 mm) também passam de 60 mm; sem a
   válvula o preparador recusava a encomenda (o Lancer e o Mareão perdiam 0,7 a 0,9 s).
3. **Bicos e bomba do tamanho da potência** — feito. O kit de injeção (`bicos_80`, `bomba_alta`) alimenta ~430 cv na
   gasolina com turbo, ~300 no etanol, e só os turbo de fábrica (que nunca andam sem a turbina, nem no "aspirado
   forte") passavam disso. Do Aspirado forte em diante, `BuildPresets.EnoughFuel` sobe bicos e bomba, um degrau
   de prateleira por vez, até o motor não ficar pobre com 10% de folga (conferido de novo depois da encomenda).
   Nenhuma preparação pronta fica pobre. Antes o BMW, o Porschão e o Godzilla andavam mais devagar no Aspirado
   forte que no Mexido (o kit segurava ~475 cv); agora, 402 m: BMW 11,50 → 10,47 s, Audi RS3 11,00 → 10,68,
   Porschão 10,99 → 9,25, Godzilla 11,38 → 10,07, Lancer 11,88 → 11,75 (Turbo de rua 12,12 → 12,12).
4. **Encomenda do Temprão Bólido** — feito. A conta rápida da largada em `OrderSpecialParts` só testava a pressão
   de largada a 75%, 50% e 30% da do mapa; o stroker de 6 mm anda melhor a 60% (9,39 contra 9,58 s), parecia pior
   que as peças de prateleira e era recusado (Bólido 9,02 → 9,48 s). Agora testa 90, 75, 60, 50, 40 e 30%: o
   Temprão volta a 8,990 s. Nos 61 carros, mudaram mais de 0,02 s: Temprão Bólido −0,49, Corcel II TdR −0,18,
   Opala Diplomata Bólido −0,16, BMW TF −0,14, Miura e Golf Bólido −0,07 a −0,09, Audi RS3 AspF −0,07, Porschão
   Bólido −0,03. Usar na conta rápida a mesma margem de segurança do acerto completo foi testado e piorou de 0,3 a
   0,6 s vários Bólidos pequenos.
5. **Largada presa depois de baixar a pressão** — feito. O Corollão Bólido piorava 0,22 s com o comando de 316°:
   o `TuneForTrack` baixava o mapa de 4,2 para 3,6 bar, mas a embreagem deslizante e a largada continuavam
   acertadas uma para a outra com a pressão antiga, e a largada ficava na pressão cheia (60 pés 1,63 s). Agora,
   quando baixa a pressão, ele acerta a largada também a partir da embreagem e da largada padrão e fica com a
   melhor, se o motor continuar dentro da margem (`RetuneLaunchFromScratch`). Corollão Bólido 9,185 → 8,927 s
   (era 8,962 antes da mudança da encomenda); Monza SR e Classic Bólido −0,03.
6. **Encomenda conferida com o pacote pronto** — feito. Os componentes da encomenda são escolhidos um depois do
   outro, cada um com o que os outros tinham naquela hora. No Godzilla e no Temprão Turbo Forte o pistão forjado
   sob medida de taxa baixa (cr −1) entrava por 0,007 s com a turbina de prateleira e, com a turbina encomendada
   depois, custava 0,07 s (27 cv). No fim de `OrderSpecialParts`, cada peça sob medida é tirada de novo; se o carro
   não perde o mínimo sem ela (`SpecialOrderMinGainSec`) e o risco cabe, volta a de prateleira. Godzilla TF
   9,318 → 9,244 s e Temprão TF 12,328 → 12,251 (os de antes), Mareão TF 12,258 → 12,125. Nos 61 carros nenhuma
   preparação ficou pior que antes da mudança da encomenda.

Com as válvulas nas listas (402 m Velopark): Turbo Forte Astra 11,499, Opala 10,993, Golzera 11,833, Chevettão
13,675, Mavericão 11,031, Kadettão 11,538, Mareão 12,258, Lancerão 11,047; Bólido Astra 8,879, Opala 8,298,
Golzera 8,938, Chevettão 10,711, Mavericão 8,586, Kadettão 8,933, Mareão 9,064, Lancerão 8,563.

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
- **Testes** (`dotnet test Tools/CoreTests`: 442 de 442; 14 testes novos em `HoldingPartsPhysicsTests`):
  `TestGarage.Preset` monta a preparação com a wastegate que a turbina pede; com a `wastegate_60` já nas listas
  do Bólido e do Turbo Forte ele é o próprio `Create`, e pode sair na junção.
