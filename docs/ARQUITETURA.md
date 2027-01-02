# Racha Brasil — Arquitetura (Etapas 1 a 3)

Este documento descreve a organização do projeto Unity, os modelos de dados, o motor de física e
penalidades (Etapa 1), a corrida e sua câmera (Etapa 2) e o jogo em volta dela: menus, oficina,
dinamômetro, carreira, save e multiplayer (Etapa 3, seções 8 a 12).

## 1. Princípios

1. **Núcleo sem Unity "vivo".** Toda a regra de jogo (dados, oficina, física, quebra) fica em
   `Scripts/Core`, sem MonoBehaviour, sem cena e sem `Time.deltaTime`. A corrida, a câmera e a UI
   apenas leem e alimentam esse núcleo. Consequências: testável no terminal, igual em PC/Android/iOS.
2. **Determinismo.** A simulação anda em passo fixo de 1/120 s e a quebra é sorteada a partir de uma
   semente. Mesma montagem + mesmas entradas + mesma semente = mesma puxada. É a base do PvP
   assíncrono por fantasma: o servidor (ou o outro aparelho) pode refazer a puxada e conferir o tempo.
3. **Peça errada se pune pela física, não por tabela.** Não existe "se turbina grande e motor 1.0 então
   −30%". A turbina grande tem um fluxo de escape mínimo para encher; o motor 1.0 não gera esse fluxo;
   a pressão não vem; o carro sai morto. Todos os casos do design saem assim (seção 5).
4. **Dados editáveis.** Carros, peças e pistas são ScriptableObjects. O catálogo inicial vive em código
   (`StarterCatalog`) e vira assets pelo menu **Racha Brasil > Gerar Banco de Dados Inicial**.
5. **Idioma.** Identificadores em inglês; comentários, tooltips e textos ao jogador em pt-BR.

## 2. Pastas

```
rachabrasil/
├─ Assets/_RachaBrasil/
│  ├─ Scripts/
│  │  ├─ Core/                         RachaBrasil.Core.asmdef (sem dependências)
│  │  │  ├─ Data/                      modelos de dados e regras fixas
│  │  │  ├─ Garage/                    o carro do jogador: peças, acerto, desgaste
│  │  │  ├─ Physics/                   motor de física e penalidades
│  │  │  ├─ Race/                      as regras da corrida: fases, pinheirinho, IA, resultado
│  │  │  ├─ Tuning/                    TuningManager (oficina: compra, instalação, acerto, conserto)
│  │  │  ├─ Career/                    PlayerProfile, CareerManager, CareerEvents, EconomyRules, BuildPresets
│  │  │  ├─ Save/                      SaveData, SaveMapper, SaveSystem (JSON por IDs)
│  │  │  ├─ Audio/                     SoundSynth (síntese dos sons), EngineSoundModel (mistura do motor), CrowdSoundModel (plateia), NitroSoundModel (nitro), TurboSoundModel (turbina), RecordedEngineSound (laços gerados por carro)
│  │  │  └─ Network/                   INetworkRaceService, GhostRun, OfflineRaceService (serviço local de exemplo)
│  │  ├─ Game/                         RachaBrasil.Game.asmdef → Core (+ Input System, se instalado)
│  │  │  ├─ App/                       GameApp (raiz do jogo e pilha de telas), GameScreen
│  │  │  ├─ Race/                      DragRaceManager, RaceDemoBootstrap
│  │  │  ├─ Cameras/                   CameraManager, SideViewRig (visão lateral), fumaça, pinheirinho
│  │  │  ├─ Input/                     RaceInput (pilotagem: toque + teclado), UiPointer (ponteiro dos menus)
│  │  │  ├─ Audio/                     GameAudio (todo o som do jogo, sem arquivos de áudio)
│  │  │  ├─ Feel/                      GameFeel (pulo da marcha, clarões, resultado), Ease (curvas)
│  │  │  ├─ UI/                        Ui (caixa de ferramentas dos menus), UiWidgets, RaceHud
│  │  │  │  └─ Screens/                as telas: menu, carreira, oficina, dinamômetro, corrida, multiplayer
│  │  │  └─ Art/                       PixelCanvas, PlaceholderArt (pixel art provisória por código)
│  │  │     ├─ CarBlueprint.cs         projeto de um carro em metros (CarBlueprints, BlueprintPainter)
│  │  │     └─ Cars/                   um arquivo por carro com projeto (FusquetaArt, ChevettaoTubaraoArt, OpalaoArt, MavericaoArt, DodjaoChargerArt, KadettaoGsiArt, GolzeraQuadradoArt, UninhoBotaArt, CiviczaoVtiArt, LanceraoEvoArt...)
│  │  └─ Editor/                       RachaBrasil.Editor.asmdef (só no editor)
│  ├─ Data/                            assets gerados: Cars/, Parts/, Tracks/
│  ├─ Resources/                       GameDatabase.asset (gerado)
│  ├─ Scenes/                          Jogo.unity e CorridaDemo.unity (geradas pelo menu Racha Brasil)
│  ├─ Art/  Audio/  Prefabs/           (arte e som definitivos)
│  └─ Tests/EditMode/                  RachaBrasil.Tests.EditMode.asmdef
├─ Tools/
│  ├─ BalanceSim/                      simulador de balanceamento no terminal
│  ├─ RivalGarage/                     gera a garagem dos adversários (carros prontos por pista)
│  ├─ CarStudio/                       desenha os carros em PNG para conferir contra as fotos
│  └─ CoreTests/                       roda os testes EditMode com `dotnet test`
└─ docs/                               ARQUITETURA.md e previa/ (capturas das telas)
```

`Tools/` fica fora de `Assets/`, então o Unity ignora. Os projetos compilam os **mesmos arquivos**
de `Scripts/Core` e `Tests/EditMode` (não há cópia), usando um stub mínimo de `UnityEngine`
(`Tools/BalanceSim/UnityStubs.cs`). O `CarStudio` compila também `Scripts/Game/Art`, com os stubs a
mais de `Tools/CarStudio/ArtStubs.cs`.

## 3. Scripts

### 3.1 Dados — `Scripts/Core/Data` (namespace `RachaBrasil.Data`)

| Arquivo | Responsabilidade |
|---------|------------------|
| `GameEnums.cs` | `DrivetrainType`, `PartSlot` (7 slots), `TireType`, `RaceCategory`, `RaceDistance`, `FailureType`, `GameMode`... e os rótulos em pt-BR (`ToLabel()`). |
| `CarData.cs` | ScriptableObject do carro de fábrica: `EngineSpec` (curva base, corte, limites do miolo original, geometria interna: diâmetro, curso, biela e taxa de compressão), `GearboxSpec` (relações, capacidade de torque), `ChassisSpec` (tração, peso, distribuição, entre-eixos, CG, Cx, área frontal, pneu). |
| `PartData.cs` | ScriptableObject de peça. Uma classe para os 7 slots (Miolo, Cabeçote, Turbina, Injeção, Câmbio, Suspensão, Pneus); cada slot usa o seu bloco de campos. Preço por carro e custo de reparo. O nome é o mesmo em qualquer carro ("Bicos 60 lb", "Comando 272°"), sem o motor. |
| `TrackData.cs` | ScriptableObject de pista: aderência, tratamento, irregularidade, altitude, temperatura, distâncias, área de escape, se exige categoria, se queimar largada desclassifica, velocidade que obriga paraquedas, inscrição e prêmio. |
| `FuelType.cs` | Enum + tabela fixa `FuelDatabase` dos 4 combustíveis. |
| `CategoryRules.cs` | Regras das categorias por nível (seção 4.5): aspirada (DA/TA), Turbo C (DTC/TTC), Turbo B (DTB/TTB), Turbo A (DTA/TTA) e Livre. `Classify` devolve a mais restrita em que o carro cabe; `PartsFit`, `IsEligible` e `CanEnter` validam a inscrição e dizem o motivo em pt-BR. |
| `GameDatabase.cs` | Registro central (listas + busca por ID). O save guarda só IDs. As variações se refazem pelo ID: pneu na largura escolhida (`pneu_slick~w:255`) e peça sob medida (`virabrequim_billet~so:stroke=6`; o formato antigo `comando_272~so:6:0` ainda abre). |
| `SpecialOrders.cs` | Special order: uma por componente (pistões, bielas, virabrequim, bloco, cabeçote, comando, turbina, bicos e o alívio de peso), a última opção da lista. O alívio sob medida é painel por painel (interior 5%, capô 2%, vidros 2,5%, portas 3%, teto 1,5%, para-lamas 1,5%, porta-malas 1% do peso de fábrica; todos = o estágio 3) e custa os painéis escolhidos + 40%. O jogador escolhe o material (forjado em toda categoria; billet onde o catálogo tem billet, que só vale na Turbo A e no No Prep), configura as medidas e paga a peça anterior (a melhor do catálogo naquele material) + 40%; sai na hora. A turbina é feita do zero: uma ou duas, rotor do compressor e carcaça fria (A/R), rotor da turbina e carcaça quente (A/R), e eixo (bucha, roletado ou cerâmico). A vazão é a do lado que segura menos (compressor ou lado quente); a montagem recusa rotor de turbina fora de 0,78–1,10× o do compressor e carcaça fria apertada demais para o rotor (surge), e avisa eixo de bucha com rotor de 70 mm ou mais. O eixo muda pressão máxima (−0,3 / 0 / +0,3 bar), resposta e desgaste. Encomendas antigas abrem com o rotor da turbina casado com o do compressor. |
| `StarterCatalog.cs` | Catálogo inicial em código: 17 carros, 27 peças, 7 pistas. Só os carros de `CarsWithEngineSound` (com som de motor próprio) ficam liberados; os outros ficam bloqueados (`CarData.locked`): fora das listas e trocados nos adversários pelo liberado mais parecido. |

### 3.2 Garagem — `Scripts/Core/Garage` (namespace `RachaBrasil.Garage`)

| Arquivo | Responsabilidade |
|---------|------------------|
| `CarBuild.cs` | O carro **do jogador**: carro base + peça instalada por slot com durabilidade (0–1) + combustível + acerto. Instalar/remover peça, aplicar desgaste e quebra, custo e execução de reparo, clonar (para "testar antes de comprar"). |
| `TuneSetup.cs` | Acerto fino (Nível 2): pressão de turbo, corte de giro, two-step, pressão de largada, ponto, relações, diferencial, calibragem, e os mapas da injeção (`ecu`). `TuningRules` diz o que cada peça libera e os limites (`GetLimits`, `ClampTune`, `ClampEcu`). |
| `EngineAssembly.cs` | A montagem do motor com as peças do carro: diâmetro, curso, biela, altura do pino, deck, folga do pistão, taxa de compressão real, cilindrada e relação biela/curso, e se as peças cabem juntas (pistão batendo no cabeçote, biela curta para o curso, sobremedida que o bloco não aceita, curso maior que o bloco, válvula maior que o cilindro, comando com mais levante que as molas, taxa acima de 15:1). A física tira daqui a cilindrada e a taxa; o giro seguro, a aceleração do pistão. A oficina não deixa montar peça que cria um problema novo (desfazer um kit sempre tem uma ordem que funciona). |
| `EcuMap.cs` | Os mapas da injeção programável (seção 5.8): injeção e ignição por rotação e por pressão, 2-step (ponto e enriquecimento), ponto e rotação por tempo depois da largada, pressão por marcha, shift light por marcha. Eixos (`RpmAxis`, `BoostAxis`), limites, `Sanitize`, mapa padrão e o nível do módulo (`Tier`). |

### 3.3 Física — `Scripts/Core/Physics` (namespace `RachaBrasil.Physics`)

`CarPhysicsCalculator` é uma classe estática, sem estado, dividida em arquivos por assunto:

| Arquivo | Conteúdo |
|---------|----------|
| `CarPhysicsCalculator.cs` | `BuildSpec` (montagem → números), `SafeBoostBar` (pressão segura: original × a peça mais fraca entre junta, pistões, bloco e cabeçote, mas nunca abaixo do piso `boostFloorBar` das quatro; com as quatro do topo — junta o-ring, pistões Pro, bloco e cabeçote billet — o piso é 5,5 bar, `TopEngineBoostFloorBar`, para motor fraco de fábrica também chegar lá), curva de torque, combustível, ponto, detonação, turbo (pressão em regime e lag), `ComputeDyno`, pontos de troca. |
| `CarPhysicsCalculator.Traction.cs` | Atrito do pneu, temperatura (burnout), transferência de peso, limite de tração, frenagem e paraquedas. |
| `CarPhysicsCalculator.Simulation.cs` | `CreateRunState` + `Step` (um passo da puxada, usado em tempo real), piloto automático, `SimulateRun` (puxada inteira: IA, previsão, fantasma). |
| `CarPhysicsCalculator.Reliability.cs` | Risco de quebra por causa, sorteio determinístico, `EstimateBreakdown`, `ComputeWear`. |
| `CarPhysicsCalculator.Ecu.cs` | Os mapas da injeção programável (seção 5.8): mistura (lambda), ponto total, compensações por tempo, corte progressivo, controle de tração ativo (`UpdateTractionControl`), calor do 2-step, `ReadEcu` (a leitura que a tela dos mapas mostra). |
| `CarPhysicsCalculator.Preparer.cs` | O mapa do preparador (seção 5.10): `GeneratePreparerEcuMap` (96% do mapa acertado com o preparador novato, 98% com o experiente, com mais folga até a detonação), `PreparerSignature` e `HasCurrentPreparerMap`/`HasOutdatedPreparerMap`. O acerto completo do preparador fica em `Career/PreparerTuner.cs`. |
| `CarPhysicsCalculator.Datalog.cs` | O datalogger (seção 5.9): `ReadLogSample` (os canais de um instante da puxada) e `SimulateRunLog` (puxada simulada já gravada). |
| `RunLog.cs` | `RunLog` (a gravação: amostras, marcas, resultado), `RunLogger` (grava durante a puxada, 50 vezes por segundo), `RunLogAnalysis` (as leituras em pt-BR: pobre, rico, detonação, bicos, patinou, corte, empinou) e `RunLogBook` (as últimas 6 gravações de cada carro, só enquanto o jogo está aberto). |
| `CarPhysicsCalculator.Diagnostics.cs` | `Diagnose` (avisos da oficina em pt-BR) e `Evaluate` (resumo completo para a UI). |
| `TuneSafety.cs` | Margem de segurança de todo acerto automático: risco de quebra que o acerto controla (motor sem o risco próprio do combustível, e câmbio) até 0,5% por puxada, embreagem deslizante com no máximo 35% do calor que aguenta, ponto a 1,5° da detonação. O acerto que passa da margem leva multa em segundos (`Score`), então o mais rápido dentro da margem ganha e, se nada cabe, o mais seguro. `Review` diz qual peça não deixou acertar com margem (aviso `AcertoSemMargem`). `SafeLaunchRunTime`, `FindBestLaunchRpm` e o acerto da largada/embreagem/ponto usam essa margem. |
| `PhysicsTypes.cs` | `VehicleSpec`, `DriverInput`, `RunState`, `RunResult`, `DynoResult`, `BreakdownReport`, `WearReport`, `BuildWarning`, `PerformanceSummary`, `DriverProfile`, `RunOptions`. |
| `PhysicsConstants.cs` | Todos os números de balanceamento em um só lugar. |

Fluxo:

```
CarBuild + TrackData ──BuildSpec──▶ VehicleSpec ──ComputeDyno──▶ DynoResult (cv e kgfm por rpm)
                                        │
        tempo real (Etapa 2)            ├─ CreateRunState ─▶ Step(spec, state, input, dt) a cada 1/120 s
        IA / previsão / fantasma        ├─ SimulateRun(spec, distância, piloto, opções) ─▶ RunResult
        oficina                         ├─ EstimateBreakdown ─▶ chance de quebra por causa
        fim da puxada (carreira)        └─ ComputeWear(spec, run) ─▶ CarBuild.ApplyWear(...)

CarBuild + TrackData + distância ──Evaluate──▶ PerformanceSummary (dyno + previsão + riscos + avisos)
```

Quem usa isso:

- **`DragRaceSession` (Etapa 2, seção 6)** mantém um `RunState` por pista e chama `Step` a cada 1/120 s
  com o `DriverInput` montado a partir dos comandos do jogador. O burnout usa `UpdateBurnoutTemp`; a
  temperatura do pneu na largada entra no atrito. O adversário usa `ComputeAutoInput`.
- **`CameraManager` (Etapa 2, seção 7)** só lê o estado: posição, velocidade, patinação (fumaça),
  aceleração e `frontLifting` (squat/empinada), `parachuteDeployed`, giro, pressão e marcha.
- **`TuningManager` e Dinamômetro (seções 9 e 10)** trabalham sobre um `CarBuild.Clone()`, chamam
  `Evaluate` e mostram `dyno`, `predictedRun`, `breakdown` e `warnings` antes de o jogador gastar dinheiro.
- **`INetworkRaceService` (seção 12)**: no assíncrono troca um `GhostRun` (o carro por IDs + a
  telemetria gravada da puxada), que o outro aparelho só reproduz; no x1 ao vivo (`LiveRoom`)
  a mesma telemetria vai chegando durante a corrida.

### 3.4 Corrida — `Scripts/Core/Race` (namespace `RachaBrasil.Race`)

As regras da corrida, sem cena e sem MonoBehaviour (seção 6).

| Arquivo | Responsabilidade |
|---------|------------------|
| `RaceTypes.cs` | `RacePhase`, `TreeMode`, `LaneStage`, `LaneFoul`, `RaceEvent`, `PlayerCommand` (o que o jogador aperta em um passo), `RaceSetup` (tudo que define a corrida, com `Validate`), `LaneResult`, `RaceResult`, `RaceConstants` (números do ritual). |
| `ChristmasTree.cs` | O pinheirinho: luzes de Pre-Stage/Stage por pista, âmbares, verde e vermelho; contagem Completa, Pro e largada na Lanterna. |
| `RaceLane.cs` | Um carro na corrida: montagem, `VehicleSpec`, `RunState`, etapa do ritual, temperatura do pneu e as leituras para a tela (posição, giro, marcha, fumaça, luz de troca). |
| `DragRaceSession.cs` | A máquina de estados: `Tick(PlayerCommand)` anda um passo fixo; `PhaseChanged` e `EventRaised` avisam a tela; IA do adversário; faltas; vencedor; `Result`. Grava a telemetria de cada raia (`GetGhost`) e aceita um fantasma no lugar do adversário (`RaceSetup.opponentGhost`). Grava o datalogger da raia do jogador (`PlayerLog`). |
| `GhostTrace.cs` | `GhostTrace` (a puxada gravada a 20 amostras por segundo, em inteiros: distância, velocidade, giro, marcha, pressão, patinação) e `GhostRecorder`. Reproduzir é só interpolar as amostras. |

### 3.5 Oficina — `Scripts/Core/Tuning` (namespace `RachaBrasil.Tuning`)

| Arquivo | Responsabilidade |
|---------|------------------|
| `PartInsight.cs` | O painel técnico de cada categoria na oficina: a ficha da peça montada (medidas, taxa, cilindrada, vazão, capacidade...) e barras de quanto o carro usa dela (torque no miolo, pressão no motor, bicos, bomba, turbina, transmissão, corte × giro seguro). |
| `TuningManager.cs` | Uma sessão de oficina sobre um `CarBuild`. Com `PlayerProfile` é a carreira (cobra, guarda a peça tirada, vende usada, conserta); sem perfil é o modo livre (tudo de graça, nada gasta). `GetOffers(slot)` lista as peças com preço e motivo de bloqueio (`GetOffer(peça)` uma só); `GetTireWidths`/`GetTireSize` dão as larguras de pneu à venda e o pneu na largura escolhida; `CanFit` confere a montagem do motor antes de montar; `AllowsSpecialOrder`/`GetSpecialOrder`/`SimulateSpecialOrder`/`BuySpecialOrder` são a encomenda sob medida (com a simulação da montagem); `Preview(peça ou combustível)` devolve um `BuildComparison` (cv, kgfm, tempo e risco antes/depois) sem mexer no carro; `Set*` são o acerto (Nível 2), sempre dentro de `Limits`; `AutoTuneLaunch` acerta o giro do two-step e, com turbina e injeção programável, a pressão de largada e a rampa (e diz se largar sem two-step é melhor); montar a peça que traz o two-step, a pressão de largada ou a embreagem deslizante já acerta a largada; todo acerto automático tem a margem de `TuneSafety`, e o que ficou sem margem vai em `AutoTuneIssues` (e no topo dos avisos de `Summary`) até a próxima mudança no carro; `Ecu`/`ApplyEcu`/`ResetEcu` editam os mapas da injeção; `PreparerQuote`/`StartPreparer`/`HirePreparer` são o acerto do preparador (orçamento rápido, o `PreparerJob` que acerta uma cópia do carro aos pedaços e mostra o que mudou e o antes e depois, e a cobrança) e `SnapshotTune`/`RestoreTune` dão o "cancelar" da tela dos mapas; `Repair`/`RepairAll`; `Summary` é o `PerformanceSummary` do carro na pista de referência; o evento `Changed` avisa a tela. |

### 3.6 Carreira — `Scripts/Core/Career` (namespace `RachaBrasil.Career`)

| Arquivo | Responsabilidade |
|---------|------------------|
| `PlayerProfile.cs` | O estado da carreira: dinheiro, garagem (`CarBuild`), carro ativo, peças guardadas, progresso por evento, recordes e estatísticas. |
| `EconomyRules.cs` | Todos os números de dinheiro em um lugar: dinheiro inicial, revenda de carro e peça, prêmio de revanche, bico, conserto fiado e o "acordo da puxada". |
| `CareerEvents.cs` | As 48 etapas: 6 níveis × 8 etapas (1 a 4 na rua, 5 a 8 em pista tratada), com o ritmo, a folga, o piloto e o dinheiro de cada nível, e a classe que o ritmo do nível pede (`LevelClass`: aspirados até o Regional, Turbo C no Nacional, Turbo B na Elite, Turbo A na Lenda). Seção 11.2. |
| `BuildPresets.cs` | Monta carros preparados de exemplo (`CarPrep`: original, mexido, aspirado forte, turbo de rua, turbo forte, bólido) respeitando a classe do evento (`EventClass`: Livre, Aspirado, Turbo C, Turbo B, Turbo A). `FitClass` troca só o que a regra da classe proíbe: na Turbo C pneu até 215 mm sem drag radial, câmbio em H (dentes retos) e turbina de bucha; na Turbo B drag radial até 275 mm no lugar do slick ou do pneu mais largo (e no lugar do semi-slick, se o carro ainda cabe na C) e engate rápido no lugar do sequencial. É de onde saem os adversários, os pilotos da casa do multiplayer e as preparações prontas da Corrida Rápida. Os adversários (`Create` com pista) ainda encomendam peças sob medida como um preparador (`OrderSpecialParts`, sempre forjadas): para cada componente do plano da preparação (aspirado: comando, válvulas, pistões de taxa alta; turbo: pistões de taxa baixa, turbina sob medida, bicos; bólido: também o kit stroker, virabrequim de curso longo com pistões de pino mais alto) testam as opções que fecham a montagem na pista e ficam com a de menor tempo + 1,5 s × risco de quebra, desde que o risco não suba mais de 1 ponto percentual no total e, numa classe oficial, que a encomenda não tire o carro da categoria (na Turbo C a turbina sob medida sai de bucha). As preparações prontas do jogador (`Apply`) continuam só com peças de prateleira. `TuneForTrack` é o acerto automático completo de carro pronto (rival e Corrida Rápida): largada, ponto (a 1,5° da detonação) e `LimitBoost`, que baixa a pressão do pacote até o risco do motor caber na margem de 0,5%; devolve o que não deu para acertar com margem. A embreagem comum do pacote sobe (original → reforçada → cerâmica) até segurar 1,4× o torque do motor. |
| `PreparerTuner.cs` | O acerto completo do preparador (seção 5.10): pressão, mapa de 96% (novato) ou 98% (experiente, 50% mais caro), corte, largada, 2-step, shift light, pressão por marcha, compensações por tempo e controle de tração para o menor tempo na pista dentro da margem de `TuneSafety`; `Steps` aos pedaços, `SafeBoost` para o orçamento e `Describe` com o que mudou. |
| `CareerManager.cs` | As regras: `EnterEvent` (confere degrau, dinheiro, peças inteiras e categoria; cobra inscrição, combustível e aposta; devolve a `CareerRace` com o `RaceSetup`), `CompleteRace` (prêmio, aposta, desgaste, quebra, recorde, degrau novo; devolve o `RaceOutcome` que a tela mostra), compra e venda de carro, bico e conserto fiado. |

### 3.7 Save — `Scripts/Core/Save` (namespace `RachaBrasil.Save`)

| Arquivo | Responsabilidade |
|---------|------------------|
| `SaveData.cs` | O formato do arquivo: só campos públicos, listas e tipos simples (o que o `JsonUtility` grava). Carros e peças entram **por ID**, nunca por referência a asset. |
| `SaveMapper.cs` | Converte `PlayerProfile`/`CarBuild` para o formato salvo e de volta. Item que saiu do catálogo é pulado com um aviso, sem perder o resto do save. |
| `SaveSystem.cs` | Lê e grava o arquivo (seção 11.4): escrita em arquivo temporário, cópia de segurança `.bak`, versão do formato e o ponto de conversão de saves antigos (`Upgrade`). |

### 3.8 Multiplayer — `Scripts/Core/Network` (namespace `RachaBrasil.Network`)

| Arquivo | Responsabilidade |
|---------|------------------|
| `INetworkRaceService.cs` | O contrato do multiplayer (seção 12): entrar, buscar desafios, publicar fantasma, informar resultado e ranking. O x1 ao vivo fica em `LiveRoom` (seção 12.2). Tudo responde por callback com `NetworkResult<T>`. |
| `NetworkTypes.cs` | `OnlinePlayer`, `GhostRun` (dono, pista, distância, categoria, carro por IDs, telemetria e tempos), `GhostChallenge`, `ChallengeOutcome`, `LeaderboardEntry`, `MatchRequest`, `MatchInfo`, `RealtimeMessage`. |
| `OfflineRaceService.cs` | Implementação local de exemplo: guarda o melhor fantasma do jogador por pista e distância, gera "pilotos da casa" simulando carros do `BuildPresets`, mantém o placar e responde com um pequeno atraso para a tela exercitar o fluxo assíncrono. |

### 3.9 Camada Unity — `Scripts/Game` (namespace `RachaBrasil.Game`)

Tudo aqui é apresentação: lê o núcleo e desenha. Os objetos de cena são criados por código.

| Arquivo | Responsabilidade |
|---------|------------------|
| `Race/DragRaceManager.cs` | MonoBehaviour que possui a `DragRaceSession`: acumula o tempo do quadro, anda em passos fixos, entrega os comandos do `RaceInput`, repassa os eventos (`RaceStarted`, `PhaseChanged`, `RaceEventRaised`, `RaceFinished`) e interpola a posição para o desenho. |
| `App/GameApp.cs` | A raiz do jogo completo (seção 8): carrega catálogo e save, cria o serviço de multiplayer e os componentes da corrida, mantém a pilha de telas, o cabeçalho, os avisos, os diálogos, a tela de espera de trabalho pesado (`RunBusy`: ~30 ms por quadro, com CANCELAR) e o salvamento automático. |
| `App/GameScreen.cs` | Classe base das telas (`OnShow`, `OnHide`, `Update`, `Draw`, `OnBack`, `OnConfirm`). |
| `Race/RaceDemoBootstrap.cs` | A demonstração da Etapa 2: uma Corrida Rápida jogável sem menus, com atalhos de teclado. Continua útil para testar só a corrida. |
| `Input/RaceInput.cs` | Pilotagem: teclado e toque em uma leitura só (`RaceInputFrame`). Funciona com o Input System novo ou com o Input Manager antigo, conforme o projeto. `RaceTouchLayout` define as áreas dos botões, medidas dentro da área segura da tela. |
| `Input/UiPointer.cs` | O ponteiro dos menus: primeiro toque ou mouse, rodinha, Voltar (Esc, o botão de voltar do Android) e Confirmar (Enter), nos dois sistemas de entrada. |
| `UI/Ui.cs` | Caixa de ferramentas dos menus em modo imediato (seção 8.2): botão, chave, seletor, controle deslizante, abas, área com rolagem, painéis e texto. `UiTheme` tem as cores. |
| `UI/UiWidgets.cs` | Pedaços repetidos entre telas: desenho do carro, linha de ficha técnica, barras de condição das peças. |
| `UI/Screens/MenuScreens.cs` | `MainMenuScreen`, `NewCareerScreen`, `SettingsScreen`. |
| `UI/Screens/CareerScreens.cs` | `CareerHubScreen` (garagem), `DealershipScreen`, `GarageScreen`, `EventsScreen`, `PostRaceScreen`. |
| `UI/Screens/WorkshopScreen.cs` | A oficina: peças, acerto, combustível e reparos, com o resumo do carro ao lado. Na aba de peças, cada categoria abre com o painel técnico da peça montada (`PartInsight`) e termina com a encomenda sob medida: material, medidas e a simulação da montagem ao lado. Serve à carreira e ao modo livre. |
| `UI/Screens/EcuScreen.cs` | A tela da injeção programável (seção 9.1), aberta pelo acerto: menu de mapas, tabelas com gráfico de barras, parâmetros, salvar/cancelar. |
| `UI/Screens/DynoScreen.cs` | O dinamômetro (seção 10). |
| `UI/Screens/DataloggerScreen.cs` | O datalogger (seção 5.9): três gráficos empilhados com o canal escolhido, comparação com outra gravação, marcas, faixas do que estava ligado, cursor de arrastar, zoom na largada, resultado e leituras. Abre pelo menu da injeção e pelo resultado da corrida. |
| `UI/Screens/RaceScreens.cs` | `QuickRaceScreen` (montar a Corrida Rápida) e `RaceScreen` (a corrida em si para carreira, corrida rápida e desafio: pausa, resultado e o que acontece depois). |
| `UI/Screens/MultiplayerScreen.cs` | O multiplayer: o carro escolhido (`CarPickScreen.cs`), criar sala ou entrar com código (`LiveRoomScreens.cs`) e a porta para desafios e ranking (`ChallengesScreen.cs`). |
| `App/PhotoTour.cs` | Só nos builds de teste: `-rbFotos pasta` fotografa as telas do multiplayer com save próprio e fecha. |
| `Cameras/CameraManager.cs` | Liga a câmera à corrida e calcula os efeitos de cada carro (giro das rodas, squat, empinada, tremor, chama, fumaça) antes de o `SideViewRig` desenhar. |
| `Cameras/SideViewRig.cs` | Câmera lateral: os dois carros lado a lado, paralaxe, fumaça, pinheirinho, placas, linha de chegada. |
| `Cameras/RaceVisuals.cs` | `LaneVisual` (estado visual de um carro), `SmokeSystem` (fumaça com cor), `TreeView` (o pinheirinho na cena). |
| `Cameras/WreckFx.cs` | O que sobra de uma quebra na pista: fogo no cofre, peças voando e paradas, faíscas, pingos e a poça (seção 5.5). |
| `Cameras/TrackLayout.cs` | Medidas da pista em metros (raias, muro, pinheirinho, caixa d'água do burnout). |
| `UI/RaceHud.cs`, `UI/TachometerArt.cs` | HUD da corrida: instrução da fase, barra do pneu, conta-giros redondo de arrancada (mostrador branco, ponteiro vermelho, escala até um pouco além do corte, faixa vermelha a partir dele, marca verde do giro de largada e shift light na haste), turbo, pinheirinho, botões de toque, avisos e painel de resultado. Respeita a área segura (entalhe). |
| `Audio/GameAudio.cs` | Todo o som (seção 16): motores em três faixas de giro, pneus, vento, ambiente, efeitos da corrida e cliques dos menus, com os dois volumes das Opções. |
| `Feel/GameFeel.cs`, `Feel/Ease.cs` | As animações de resposta e os seus ajustes (seção 16.3): pulo da marcha, clarões, manchete e números do resultado, dinheiro contando. |
| `Art/PixelCanvas.cs`, `Art/PlaceholderArt.cs` | Desenho de pixel art por código (carros por tipo de carroceria e cor, rodas, pista, arquibancada, fumaça, paraquedas). Cada `CarData` aceita sprites prontos que substituem o provisório. |
| `Art/CarBlueprint.cs`, `Art/Cars/*.cs` | Projeto de um carro específico, desenhado em **metros** com as medidas do carro de verdade (perfil e roda). Tem prioridade sobre a silhueta genérica de `bodyStyle`. Ver seção 14.1. |

### 3.10 Editor e testes

| Arquivo | Responsabilidade |
|---------|------------------|
| `Scripts/Editor/DatabaseGenerator.cs` | Menu **Racha Brasil**: gerar os assets do catálogo, validar o banco, relatório de balanceamento no Console. Regerar mantém os GUIDs. |
| `Scripts/Editor/RaceSceneBuilder.cs` | Menu **Racha Brasil > Criar Cena do Jogo** (cria `Jogo.unity` com o `GameApp` e a coloca como primeira cena do build) e **Criar Cena de Corrida (Demo)** (a cena da Etapa 2). |
| `Tests/EditMode/CarPhysicsCalculatorTests.cs` | 65 testes do motor de física: uma garantia de design por teste. |
| `Tests/EditMode/DataRulesTests.cs` | 11 testes de catálogo, categorias, acerto, preços. |
| `Tests/EditMode/CategoryLevelTests.cs` | 14 testes das categorias por nível: números antigos mantidos, a regra da Turbo C (pneu, câmbio, turbina de bucha), da Turbo B (sem sequencial, uma turbina) e da Turbo A, a classificação na mais restrita, as preparações dos rivais em cada classe e o adversário da carreira na mesma Turbo C. |
| `Tests/EditMode/DragRaceSessionTests.cs` | Testes da corrida: fases, pinheirinho, queimada, No Prep, acelerador/freio/paraquedas automáticos, desistência, sintomas de quebra e tirar o pé, desgaste, determinismo. |
| `Tests/EditMode/CareerAndSaveTests.cs` | 28 testes da Etapa 3: oficina (8), carreira (10), save (7), fantasma e multiplayer (3). |
| `Tests/EditMode/BreakdownEffectsTests.cs` | Roteiro das quebras: cada uma com som próprio e sinal na pista, som e câmera sorteando o mesmo fogo, fogo e poça no tempo certo, sintomas afinados pelo giro ou pela roda. |
| `Tests/EditMode/NitroSoundModelTests.cs` | Nitro fechado não muda o motor; aberto, o motor fica mais alto e sopra, mais com dose maior; purga uma vez só, rolando para a linha ou no pré-estágio. |
| `Tests/EditMode/TurboSoundModelTests.cs` | O apito sobe com o giro na mesma pressão e com a pressão; turbina grande mais grave; o eixo desce devagar (mais rápido sem válvula); válvula → blow-off, sem válvula → flutter, sem pressão nada; a válvula vem da física do carro; flutter abafa os laços; blow-off e flutter de cada tamanho são efeitos válidos e o flutter bate em golpes; o laço do apito está no tom. |
| `Tests/EditMode/CrowdSoundModelTests.cs` | A plateia se cala ao alinhar no pinheirinho, grita no verde e na chegada, sobe rápido e desce devagar. |
| `Tests/EditMode/SoundSynthTests.cs` | 12 testes do som: duração, pico e volume de cada efeito, laços sem estalo na emenda, motor com número inteiro de ciclos, faixa de frequência audível em alto-falante pequeno, mistura do motor. |
| `Tests/EditMode/RecordedEngineSoundTests.cs` | Laços de motor gerados por carro: escolha entre som original e esportivo, leitura do WAV, e cada arquivo de `Resources/Audio/Motores` presente, no giro certo e sem estalo na emenda. |
| `Tests/EditMode/EcuMapTests.cs` | 17 testes dos mapas da injeção: mapa padrão não muda nada, injeção original ignora os mapas, mistura pobre/rica, ponto por rotação e por pressão, calor do 2-step, compensações por tempo, pressão por marcha, shift light, save. |
| `Tests/EditMode/PreparerTests.cs` | 18 testes do preparador: 96% (novato) ou 98% (experiente) do acertado em cada giro sem detonar, mais folga que o mapa no limite, mais rápido que o mapa padrão, o mapa sozinho não mexe no resto, o acerto completo desfaz um acerto ruim em pressão, corte, 2-step, shift light e ponto por tempo e fica dentro da margem, nunca mais lento que mapa + largada, módulo básico sem compensações por tempo nem controle de tração, enriquecimento do 2-step, o trabalho aos pedaços numa cópia (recusado se o carro mudou), bólidos mais rápidos e dentro da margem, preço de R$ 1.000 a R$ 20.000, cobrança na carreira, grátis no modo livre, mapa desatualizado quando o carro muda, save. |
| `Tests/EditMode/TractionControlTests.cs` | 7 testes do controle de tração: atrasa primeiro e depois corta, devolve mais rápido do que tira, congela na troca, tira pressão; espera a patinação mínima e o tempo de início; na pista lisa segura a patinação e ganha tempo (com a faixa e o atraso no datalogger); módulo básico ou desligado não muda nada; save antigo e limites; save e cópia; o preparador liga onde ganha tempo e descreve. |
| `Tests/EditMode/DataloggerTests.cs` | 13 testes do datalogger: gravar não muda a puxada, 50 amostras por segundo desde o 2-step, marcas, canais iguais à leitura da injeção, atraso do 2-step, mapa pobre, carro original, livro de gravações e as leituras. |
| `Tests/EditMode/TestGarage.cs` | Atalhos para montar carros nos testes. |

## 4. Modelos de dados e regras

### 4.1 Carros (17)

| Carro | Ano | Tração | Motor | cv | kgfm | kg | Preço (R$) | Degrau da carreira |
|-------|-----|--------|-------|----|------|----|-----------:|:---:|
| Fusqueta 1600 | 1974 | traseira | Boxer 1600 a ar | 54 | 10,8 | 780 | 6.500 | 1 |
| Chevettão Tubarão | 1974 | traseira | 1.4 Carburado | 62 | 9,8 | 870 | 8.000 | 1 |
| Opalão 4100 | 1975 | traseira | Seis-em-linha 4100 | 135 | 28,5 | 1180 | 38.000 | 3 |
| Mavericão V8 | 1974 | traseira | V8 302 | 142 | 32,0 | 1390 | 85.000 | 3 |
| Dodjão Charger | 1975 | traseira | V8 318 | 165 | 36,0 | 1560 | 110.000 | 3 |
| Golzera Quadrado AP | 1989 | dianteira | APzão 1.8 | 96 | 15,2 | 900 | 16.000 | 2 |
| Voyageira GL | 1987 | dianteira | APzão 1.6 | 80 | 12,5 | 920 | 11.000 | 1 |
| Uninho Bota | 1990 | dianteira | Sevelzinho 1.5 | 85 | 12,9 | 830 | 12.000 | 1 |
| Kadettão GSi | 1992 | dianteira | Família Dois 2.0 | 121 | 17,6 | 1040 | 24.000 | 2 |
| Civiczão VTi | 1994 | dianteira | Vetequi 1.6 16V | 160 | 15,3 | 1070 | 55.000 | 3 |
| Golzera G4 | 2006 | dianteira | APzão 1.8 Flex | 103 | 15,5 | 950 | 22.000 | 2 |
| Lancerão Evo | 2006 | integral | Quatro-G 2.0 Turbo (turbo) | 286 | 40,0 | 1400 | 260.000 | 4 |
| Bêeme M-Três | 2022 | traseira | Seis-em-linha 3.0 Biturbo (turbo) | 510 | 66,3 | 1730 | 620.000 | 5 |
| Audizão RS-Três | 2022 | integral | Cinco-em-linha 2.5 Turbo (turbo) | 400 | 51,0 | 1570 | 480.000 | 5 |
| Porschão Nove-Onze Turbo | 2023 | integral | Boxer 3.7 Biturbo (turbo) | 650 | 81,6 | 1640 | 1.600.000 | 6 |
| Godzilla GT-Erre | 2020 | integral | V6 3.8 Biturbo (turbo) | 570 | 65,0 | 1750 | 950.000 | 6 |

Relações de marcha, Cx, distribuição de peso e demais números estão em `StarterCatalog.cs` (e nos assets
gerados). Potência e torque são os da ficha, ao nível do mar.
As quatro marcas importadas também receberam nomes paródia, como o restante do catálogo.

Para carro turbo de fábrica, `StarterCatalog` calcula o "equivalente aspirado" do motor de trás para
frente, de modo que motor base + turbina original + pressão de fábrica reproduzam a ficha técnica.
O teste `Dyno_EveryStockCar_MatchesFactorySheet` garante isso para os 17 carros (tolerância de 2%).

### 4.2 Peças (27) — Nível 1, hardware

| Slot | Opções | O que muda na física |
|------|--------|----------------------|
| **Miolo** | Original · Forjado · Forjado Pro | Torque que pistão/biela aguentam (1× / 1,8× / 4×), pressão segura (1× / 2,4× / 4×), giro seguro (+0 / +600 / +1200 rpm). |
| **Cabeçote/Comando** | Original · Comando Bravo · Trabalhado · Competição | Fluxo (+10% / +22% / +34%), desloca a faixa de potência para cima (+500 / +1000 / +1500 rpm), perde torque em baixa, sobe o giro seguro. |
| **Turbina** | Original (só carro turbo de fábrica) · Pequena · Média · Grande Roletada | Pressão máxima (1,6 / 2,4 / 3,6 bar), vazão máxima em cv (300 / 560 / 1150), fluxo de escape para encher (5000 / 8000 / 11500), tempo de resposta. |
| **Injeção** | Original · Programável "FuelTéqui FT-300" · Programável Pro "FT-600" | Libera pressão (inclusive a de largada), ponto, corte, two-step e os mapas (seção 5.8); a Pro soma as compensações por tempo e a pressão por marcha; vazão dos bicos (≈135% da potência original / 520 cv / 2600 cv). |
| **Embreagem** | Original · Cerâmica + Platô Reforçado · Multidisco Deslizante de Arrancada | Quanto torque segura (1,5× / 2,6× o torque de fábrica do motor; a deslizante, pressão base + contrapesos, até ~8×), como pega na largada (seção 5.2), o tranco que passa ao câmbio e quanto aguenta de calor. A deslizante é regulada no acerto. Gasta com a energia que patinou. |
| **Câmbio** | Original · Forjado · Engate Rápido | Torque que aguenta (1,3× / 2,6× / 4,5× a capacidade de projeto do carro; o original segura turbo leve até ~0,8 bar), tempo de troca (original / 0,32 s / 0,09 s sem tirar o pé), libera editar relações. |
| **Suspensão** | Original · Rosca · Drag com Wheelie Bar | Uso da transferência de peso, o quanto copia pista irregular, barra anti-empinada. |
| **Pneus** | Rua · Radial · Radial Largo · Slick | Atrito base (rua = do carro / 1,50 / 1,50 / 2,30), dependência do tratamento da pista, largura, pressão ideal, janela de temperatura do burnout, perda ao patinar. Radial e slick são vendidos na largura que o jogador escolher (`TireSizes`: de 10 em 10 mm, da original do carro até a maior que cabe na caixa de roda, mesmo preço; o ID carrega a medida, ex. `pneu_slick~w:255`). O slick vai até 10" (255 mm) em qualquer carro, mesmo onde a caixa de roda original é menor (roda e caixa trabalhadas, como na arrancada), e a largura pesa mais nele (expoente 0,6 contra 0,3 dos outros). Mais largo segura mais, mas rola mais duro e a roda pesa mais para girar. |

#### 4.2.1 Peças acrescentadas depois da divisão por componente (`StarterCatalog.AddLaterParts`)

Cada lugar novo tem uma peça original (nível 0) que não muda nada: save antigo abre com ela.

| Grupo | Lugar | Opções | O que muda |
|-------|-------|--------|------------|
| Motor | Volante | original · aliviado · aço leve · alumínio | Inércia do motor (55% dela é o volante): sobe giro mais rápido, segura menos o tranco. |
| Motor | Polias e acessórios | originais · aliviadas · sem acessórios · bomba d'água elétrica | +1,5% a +4,5% de potência, menos peso. |
| Motor | Cárter | original (1,1 g) · com defletor (1,6 g) · de arrancada (2,4 g) · seco (4,5 g) | Até quantos g o óleo fica no pescador. Acima disso a bronzina fica seca: λ = 0,6 × (g / limite − 1)² por segundo (quebra `BronzinaFundida`). Cárter seco precisa de bomba com estágio de retorno. |
| Motor | Bomba de óleo | original · externa de 1 a 5 estágios | A original segura até 1,15× o corte de fábrica (o giro seguro passa a ser o menor entre cabeçote/miolo e bomba). A externa tira o limite; cada estágio de retorno (até 4) faz vácuo no cárter: +0,3% de potência (+0,8% no cárter seco) e −4% de desgaste do miolo. |
| Alimentação | Ignição | original · velas e cabos (1,8 bar) · bobinas individuais (3,5 bar) · capacitiva (9 bar) | A original acende 1,0 bar de carga (turbo de fábrica: a pressão de fábrica + 0,5). Acima disso falha: perde 30% do torque por bar a mais, até 60%. O nitro conta como carga (cv do nitro / cv do motor aspirado). |
| Alimentação | Nitro | sem · seco 75 cv · molhado 150 · placa 250 · fogger 400 | cv a mais depois do atraso do acerto, acima do giro mínimo do kit e com o pé no fundo; o seco usa os bicos (pode empobrecer). Detona (0,03°/cv/L; 30% disso com injeção programável), ajuda a turbina a encher. Recarga por puxada = preço do kit × abertura. Só na Turbo A e na Livre. |
| Alimentação | Água-metanol | sem · simples · progressivo · competição | Menos detonação e ar mais frio; rende menos no etanol (50%), metanol (25%) e nitrometano (15%). |
| Turbo | Blow-off | sem · simples · dupla · eletrônica | Quanto a turbina fica cheia nas trocas sem engate rápido (sem: 15%; turbo de fábrica 35%; até 85%); sem ela o compressor engasga e gasta. |
| Transmissão | Câmbio automático | Pauerglaide (2 marchas) · Turbo-Hidra 400 (3) · Pauerglaide de competição | Só tração traseira. Não tem embreagem: o conversor de torque acopla. Traz relações próprias (o diferencial de partida é recalculado). |
| Transmissão | Conversor | original (2400 rpm) · 3500 · 4500 · 5500 · 6500 | Giro de estol e multiplicação de torque (2,2× a 1,8×) no automático. Torque da bomba = (giro/K)², K calibrado para o estol nominal. |
| Transmissão | Cardã | original · reforçado · alumínio · carbono | Entra no elo mais fraco da transmissão (quebra `CardanQuebrado`) e na inércia girante. Tração dianteira não tem. |
| Chassi | Rodas | originais · liga leve · forjadas · beadlock | Inércia e peso; a beadlock roda o pneu de arrancada 20% mais vazio e segura 5% a mais. |
| Chassi | Pneus da frente | originais · estreitos · de competição | Só tração traseira: rolam mais solto e giram mais leve. |
| Chassi | Barras de tração | originais · barras · four-link · four-link de competição | Controle da transferência de peso; o four-link tem anti-squat no acerto (ideal = 70% + 30% pela aderência − 30% pela irregularidade da pista). |
| Chassi | Amortecedores | originais · esportivos · de arrancada (reguláveis) · dupla regulagem | Controle e o quanto copiam o piso; os reguláveis têm frente e traseira no acerto (na tração dianteira o efeito é o contrário). |
| Carroceria | Alívio de peso | sem · estágio 1 (−5%) · 2 (−10%) · 3 (−16,5%) · sob medida | Tira peso de fábrica e baixa o centro de gravidade. |
| Carroceria | Gaiola | sem · santo antônio · 6 pontos · completa (aço) · completa (cromo-molibdênio) | Rigidez: sem gaiola, muita potência por tonelada torce o monobloco e tira até 8% da tração. Exigida por tempo nas pistas oficiais (seção 4.5). |
| Carroceria | Lastro e bateria | sem · bateria no porta-malas · 25 · 50 · 100 kg | Peso sobre o eixo de tração, para chegar ao peso mínimo da categoria. |

Nível 2 (acerto fino, `TuneSetup`): pressão de turbo, corte de giro e two-step, pressão de largada,
ponto de ignição (±10°), relações de marcha e diferencial, calibragem dos pneus, abertura e atraso do
nitro, anti-squat do four-link e amortecedores dianteiro e traseiro. `TuningRules.GetLimits`
informa o que está liberado: sem injeção programável a pressão fica na mola da wastegate e não há
two-step nem pressão de largada (carro com launch control de fábrica tem two-step, mas não fixa a
pressão); sem câmbio forjado as relações são as de fábrica. Com injeção programável o acerto também
leva os mapas (`EcuMap`, seção 5.8).

### 4.3 Combustíveis

| Combustível | Potência | Margem contra detonação | Volume de combustível | Desgaste | Risco próprio por puxada | Exige |
|-------------|----------|-------------------------|-----------------------|----------|--------------------------|-------|
| Gasolina Premium | base | 4° | 1,0× | 1,0× | 0 | — |
| Etanol | +5% | 9° | 1,45× | 1,25× | 0 | — |
| Metanol | +10% | 14° | 2,2× | 2,2× | ≈ 0,5% | injeção programável e bicos de alta vazão |
| Nitrometano | +45% | 7° | 4,5× | 7,0× | ≈ 7% | injeção programável e bicos de altíssima vazão |

O percentual é o que o combustível rende a mais com o mesmo ar. Em motor turbo o álcool ainda tira parte
do calor da compressão (gasolina 10%, etanol 30%, nitrometano 40%, metanol 50%), e a margem contra
detonação é o que deixa usar mais pressão, ponto e taxa. Combustível é tabela fixa em código (`FuelDatabase`), não asset: são só 4
e as regras de categoria dependem deles.

### 4.4 Pistas (7)

| Pista | Aderência | Irregularidade | Altitude | Distâncias | Categoria | Queimar a largada |
|-------|-----------|----------------|----------|------------|-----------|-------------------|
| Tchê Park (Campanha gaúcha - RS) | 1,00 | 0,04 | 30 m | 201 e 402 | obrigatória | desclassifica |
| Autódromo Gralha Azul (Serra paranaense - PR) | 0,96 | 0,08 | 900 m | 201 e 402 | obrigatória | desclassifica |
| Autódromo da Garoa (Capital - SP) | 0,90 | 0,12 | 760 m | 201 e 402 | obrigatória | desclassifica |
| Pista do Canavial (Interior - SP) | 0,84 | 0,15 | 540 m | 201 e 402 | obrigatória | desclassifica |
| Autódromo Pé-Vermelho (Norte do Paraná - PR) | 0,82 | 0,16 | 580 m | 201 e 402 | obrigatória | desclassifica |
| Reta 011 (Zona Leste - SP) | 0,62 | 0,45 | 760 m | 201 | livre | desclassifica |
| Aeroporto Abandonado (Interior - GO) | 0,66 | 0,35 | 800 m | 201 e 402 | livre | desclassifica |

Nas pistas No Prep a categoria é livre, mas queimar a largada desclassifica como nas oficiais.
A Reta 011 só tem 201 m e área de escape curta. A altitude do Gralha Azul tira cerca de 9% de um motor
aspirado e só 3% de um turbo. Paraquedas obrigatório acima de 240 km/h em todas.

### 4.5 Categorias (`CategoryRules`)

Por nível, como na arrancada brasileira: aspirada, Turbo C (entrada), Turbo B (intermediária) e Turbo A
(ponta). A Turbo B é a antiga Turbo Radial (DTR/TTR) e a Turbo A, a antiga Turbo Slick (DTS/TTS), com os
mesmos números no `RaceCategory` (2 a 5): fantasmas e recordes gravados abrem no nível certo. A Turbo C
entrou com os números 7 e 8.

| Categoria | Tração | Motor | Pneu | Câmbio | Turbina | Nitrometano, nitro e billet | Peso mínimo (sem piloto) |
|-----------|--------|-------|------|--------|---------|-----------------------------|--------------------------|
| DA — Dianteira Aspirada | dianteira | aspirado | qualquer | qualquer | — | não | 90% do de fábrica |
| TA — Traseira Aspirada | traseira | aspirado | qualquer | qualquer | — | não | 90% |
| DTC — Dianteira Turbo C | dianteira | turbo | rua ou semi-slick, até 215 mm (drag radial não) | em H (sem engate rápido, sequencial ou automático) | uma, de bucha (a de fábrica vale) | não | 88% |
| TTC — Traseira Turbo C | traseira | turbo | rua ou semi-slick, até 215 mm (drag radial não) | em H | uma, de bucha | não | 88% |
| DTB — Dianteira Turbo B | dianteira | turbo | rua, semi-slick ou drag radial, até 275 mm (slick não) | sem sequencial | uma | não | 88% |
| TTB — Traseira Turbo B | traseira | turbo | rua, semi-slick ou drag radial, até 275 mm (slick não) | sem sequencial | uma | não | 88% |
| DTA — Dianteira Turbo A | dianteira | turbo | qualquer | qualquer | qualquer (biturbo) | sim | 80% |
| TTA — Traseira Turbo A | traseira | turbo | qualquer | qualquer | qualquer (biturbo) | sim | 80% |
| Livre | — | — | — | — | — | sim | livre |

- O drag radial é o pneu marcado com `PartData.dragRadial` (só o `pneu_drag_radial`, em qualquer
  largura). A largura é a escolhida na compra (`TireSizes.WidthMm`); carro com pneu original mais largo
  que 215 mm não tem Turbo C, e mais largo que 275 mm (o Bêeme M-Três, 285 mm) não tem Turbo B.
- Câmbio em H é o original ou um manual sem `powerShift`; sequencial é o `cambio_sequencial`, o
  `cambio_pro_mod` ou qualquer manual com "Sequencial" no nome (`IsSequentialGearbox`).
- Turbina de bucha é a de `turboShaft` 0 ou a original de fábrica (`isFactoryMatchedTurbo`); a roletada
  e a cerâmica vão para a Turbo B. O biturbo (`turboCount` 2) só na Turbo A.

- **Gaiola por tempo** nas pistas oficiais: abaixo de 11,75 s nos 402 m (7,6 s nos 201 m) pede santo
  antônio; abaixo de 10,2 s (6,6 s) gaiola de 6 pontos; abaixo de 8,7 s (5,7 s) gaiola completa. Quem
  anda abaixo do tempo sem a gaiola do nível é desclassificado (`LaneFoul.SemGaiola`); o diagnóstico
  avisa antes e os rivais saem da oficina com a gaiola que o tempo deles pede (`BuildPresets.FitRequiredCage`).

- Pistas oficiais (`enforcesCategories`) só aceitam as 8 categorias e o carro precisa se enquadrar;
  `CanEnter` devolve o motivo em pt-BR quando recusa. Pistas No Prep aceitam qualquer coisa.
- `Classify` devolve a categoria mais restrita em que o carro cabe do jeito que está montado (no turbo,
  a Turbo C, depois a B, depois a A); a UI usa para sugerir a inscrição. Quem cabe num nível pode correr
  nos de cima. O peso não entra: abaixo do mínimo o carro continua na categoria e precisa de lastro.
- **Tração integral não tem categoria oficial**: Lancerão Evo, Audizão RS-Três, Porschão Nove-Onze
  Turbo e Godzilla GT-Erre só correm nas pistas No Prep (categoria Livre). `Classify` devolve `Livre`
  para eles e `CanEnter` recusa qualquer pista oficial explicando o motivo. Na etapa de pista tratada da
  carreira e nos eventos especiais, o carro sem categoria corre pela regra livre (seção 11.2).
- Carro com peça quebrada (durabilidade 0) não pode se inscrever em lugar nenhum.

### 4.6 Durabilidade

- Cada peça instalada tem **durabilidade de 1,0 (nova) a 0,0 (quebrada)**.
- A cada puxada da carreira: `ComputeWear` → `CarBuild.ApplyWear`. Corrida Rápida e Dinamômetro não
  aplicam o relatório, então nada gasta.
- Desgaste = desgaste base da peça × o que ela sofreu × 0,5 (`PhysicsConstants.WearScale`, metade do
  desgaste original para o jogador não viver na oficina; o dano colateral de uma quebra não é escalado):

| Peça | Multiplicadores |
|------|-----------------|
| Miolo | combustível × esforço acima de 60% da capacidade × (1 + 0,05 × grau·s de detonação) × tempo no corte; os pistões ainda × (1 + 0,12 × grau·s de detonação) |
| Cabeçote | √combustível × giro acima do seguro × tempo no corte |
| Turbina | √combustível × pressão acima de 70% do máximo da turbina |
| Injeção | combustível corrosivo (metanol, nitrometano) |
| Embreagem | 1 + energia dissipada patinando (largada e marchas) / 60 kJ |
| Câmbio | esforço acima de 60% × número de trocas |
| Suspensão | pista irregular × empinada |
| Pneus | tempo patinando × burnout passado do ponto × pista No Prep |

- Peça gasta **rende menos e quebra mais**: capacidade × (0,70 + 0,30 × durabilidade) e risco ×
  (1 + 3 × (1 − durabilidade)²); motor gasto perde potência; pneu gasto perde até 25% de atrito.
  Abaixo de 35% a oficina avisa.
- **Fadiga**: miolo e câmbio gastos quebram mesmo sem abuso, λ = 0,02 × (1 − durabilidade)² × esforço².
  Por isso nem o forjado é eterno: sem manutenção ele acaba quebrando.
- Toda peça gasta tem efeito na pista:

| Peça gasta | Efeito |
|------------|--------|
| Miolo / cabeçote | menos potência (até −12%), menos capacidade, mais risco e fadiga |
| Turbina | vazão × (0,75 + 0,25d), enche até 60% mais devagar, pode **estourar**: λ = 0,075 × (1 − d)³ × (pressão / pressão máxima)² |
| Injeção | vazão × (0,80 + 0,20d) e um cilindro sempre pobre (até 0,08 → +2° de detonação, −4% de torque) |
| Câmbio | menos capacidade, mais risco e fadiga |
| Suspensão | controle da transferência de peso × (0,5 + 0,5d), cópia do piso × (0,7 + 0,3d) |
| Pneus | até −25% de atrito |

- Quebra zera a peça culpada e causa dano colateral (biela quebrada leva 35% do cabeçote e 20% da turbina;
  turbina estourada leva 15% do miolo e 10% do cabeçote).
- Reparo custa `preço × fator de reparo × (1 − durabilidade)`; peça de importado custa mais
  (`partsCostMultiplier`).

## 5. Motor de física e penalidades

Unidades: torque em **kgfm**, potência em **cv**, pressão de turbo em **bar** (acima da atmosférica).

### 5.1 Potência e torque

```
cv = kgfm × rpm / 716,2
```

Curva aspirada, passando exatamente pelos dois pontos da ficha (torque máximo e potência máxima):

```
acima do giro de torque máximo:   T(rpm) = Tmax × (1 − b × xⁿ)
        x = (rpm − rpmT) / (rpmP − rpmT)
        b = 1 − Tp / Tmax              (Tp = torque no giro de potência máxima)
        n = (1 − b)(rpmP − rpmT) / (b × rpmP)     ← faz a potência ter o pico exatamente em rpmP

abaixo:                           T(rpm) = Tmax × (1 − déficit × (1 − rpm/rpmT)²)
        déficit = 0,28 + perda de baixa do comando
```

Correções multiplicadas sobre a curva:

| Fator | Fórmula |
|-------|---------|
| Cabeçote/comando/admissão/escape | os fluxos das peças se multiplicam, mas o torque só sobe até o teto de enchimento do aspirado: ganho = folga × tanh((fluxo − 1) / folga), folga = teto ÷ PME de fábrica − 1, teto de 14 bar de pressão média efetiva (2 válvulas por cilindro) ou 15 bar (4 válvulas). A curva inteira desloca para cima em rpm; o comando ganha mais pelo giro que pelo enchimento |
| Atrito pelo giro | levar a potência para giro mais alto (ou aumentar o curso) custa o atrito a mais da velocidade do pistão: 0,09·v + 0,0009·v² bar (Chen-Flynn), só a diferença para o motor de fábrica |
| Atmosfera | pressão pela altitude (atmosfera padrão) × √(293 K / temperatura) |
| Combustível | × 1,00 / 1,05 / 1,10 / 1,45 |
| Turbo | × razão de pressão ÷ √(aquecimento do ar): o compressor (rendimento 0,72) esquenta o ar, T2/T1 = 1 + (RP^0,2857 − 1)/0,72, e intercooler, água-metanol e combustível tiram cada um a sua parte desse calor; × contrapressão de escape (5% + 1,2% por bar) |
| Ponto | até +3,5% no MBT (+8° sobre o mapa padrão), numa curva 1 + 0,035·(1 − (1 − avanço/8)²): +1° ≈ +0,8%, +4° ≈ +2,6%; passar do MBT ou atrasar perde 1,2% por grau |
| Vazão da turbina | se o motor pede mais ar que a turbina entrega, o torque é cortado ("afogou") |
| Vazão dos bicos | se falta combustível: mistura pobre → perde torque **e** detona |
| Desgaste | motor gasto rende menos |

`ComputeDyno` varre o giro com pressão em regime e devolve as curvas de cv e kgfm, os picos e o giro
em que a turbina enche — é o gráfico do Dinamômetro.

### 5.2 Turbo lag

```
fluxo de escape = cilindrada (L) × rpm × fluxo do cabeçote
pressão em regime = alvo × S( (fluxo − 45% do fluxo cheio) / (55% do fluxo cheio) )
pressão real: atraso de 1ª ordem com o tempo de resposta da turbina (cai devagar ao tirar o pé)
```

O two-step aumenta o fluxo em 35% com o carro parado (ponto atrasado joga calor no escape), então dá
para largar com pressão. Sem two-step, acelerando parado, o fluxo vale só 40%.

**Pressão de largada** (`TuneSetup.launchBoostBar`, turbina + injeção programável): alinhado, a
injeção segura a turbina nessa pressão; depois de soltar o two-step, na 1ª marcha, o teto sobe em
linha reta até a pressão do mapa em `launchBoostRampSec` segundos (pressão por tempo; padrão 1,5 s;
de 0,5 s até "segura a 1ª inteira", 6 s; `LaunchBoostCap`). Da 2ª em diante vale a do mapa (ou a
pressão por marcha). 0 quer dizer "cheia" (a do mapa, e acompanha o mapa); a mínima é 0,05 bar
(quase a turbina vazia). A rampa só conta quando o carro larga soltando o two-step
(`RunState.launchedOnTwoStep`), como as compensações por tempo da injeção: largando sem two-step a
turbina enche livre. Serve para o carro forte não virar fumaça na saída, já que depois da largada o
acelerador é sempre 100%.

Por que a rampa: antes o teto valia a 1ª marcha inteira. Nos carros que patinam, qualquer pressão na
saída levava o pneu ao corte (o Golzera de miolo original a 1,6 bar ficava 2,3 s patinando a 6.380
rpm), e o giro do two-step não mudava nada entre 2.000 rpm e o corte. Largar sem two-step (turbina
vazia, enchendo no meio da 1ª) ganhava de qualquer acerto do two-step em 12 de 20 preparos turbo, por
até 0,24 s, e baixar a pressão de largada não resolvia, porque deixava o carro fraco até a 2ª.

`FindBestLaunchBoost` procura, da pressão cheia até 0,05 bar (passo de 0,1 bar), a pressão e o giro
do two-step de cada uma com a rampa padrão; depois testa as outras rampas (0,5, 1, 2,5, 4 s e a 1ª
inteira) e refina o giro com a puxada inteira, não só os 60 m. Só baixa a pressão ou muda a rampa se
ganhar tempo. Leva ~0,1 s no .NET. Medido nos 201 m do Tchê Park (presets da Corrida Rápida e dois
Golzera montados), tempo da largada à chegada:

| Carro | Two-step padrão (65% do corte, pressão cheia) | Sem two-step | Largada acertada |
|-------|------|------|------|
| Dodjão turbo forte | 7,84 s | 7,63 s | 7,42 s (3.750 rpm, 0,60 bar) |
| Mavericão turbo forte | 7,85 s | 7,66 s | 7,43 s (3.500 rpm, 0,60 bar) |
| Opalão turbo forte | 7,88 s | 7,71 s | 7,51 s (3.000 rpm, 0,30 bar) |
| Civiczão turbo forte | 8,48 s | 8,26 s | 8,06 s (8.000 rpm, 0,05 bar) |
| Golzera turbo forte | 8,80 s | 8,56 s | 8,46 s (2.000 rpm, 0,10 bar) |
| Kadettão turbo forte | 8,65 s | 8,41 s | 8,33 s (2.250 rpm, 0,05 bar) |
| Fusqueta turbo de rua | 11,12 s | 11,25 s | 10,84 s (5.000 rpm, cheia) |
| Chevettão turbo de rua | 11,07 s | 11,25 s | 10,81 s (6.250 rpm, cheia) |
| Uninho turbo de rua | 9,69 s | 9,50 s | 9,54 s (3.250 rpm, 0,05 bar) |
| Golzera miolo original 1,6 bar | 9,32 s | 9,16 s | 9,17 s (2.500 rpm, 0,05 bar) |

Com a largada acertada o two-step empata ou ganha de largar sem ele em 18 de 20 preparos. A exceção é
tração dianteira forte (Uninho, Golzera de radial largo): perto de 2.000 rpm há um fio da navalha em
que só a turbina totalmente vazia agarra, e qualquer pressão (até 0,01 bar) faz o pneu disparar.
Nesses, "Acertar a largada sozinho" avisa quando largar sem two-step ganha 0,02 s ou mais
(`CarPhysicsCalculator.LaunchesBetterWithoutTwoStep`).

Quem acerta a largada: o botão da oficina (`TuningManager.AutoTuneLaunch`); a oficina sozinha quando
a peça montada traz o two-step ou a pressão de largada (`TuneLaunchIfNew`, em vez do giro genérico de
65% do corte); os adversários (`BuildPresets.TuneLaunch`), que na corrida ainda escolhem entre o giro
do acerto e o da busca rápida com o pneu do burnout e desligam o two-step se largar sem ele for melhor
(`DragRaceSession.ChooseAiLaunch`). Com isso os 19 adversários turbo da carreira ficaram de 0,01 a
0,59 s mais rápidos; nenhum ficou mais lento.

> A tabela acima foi medida antes do modelo de embreagem abaixo. Com ele o two-step acertado ganha de
> largar sem two-step nos 19 presets da Corrida Rápida (Uninho incluído), por 0,02 a 0,36 s.

**Embreagem e força de largada.** Ao soltar o two-step na 1ª, a embreagem patina enquanto o motor
gira acima do giro da roda. Com pedal (original e cerâmica) o torque que ela passa é

```
Tc = mín(capacidade, pega × torque do motor no giro e na pressão da largada × (giro / giro da largada)^2 × (1 + fechamento × t))
```

As rodas recebem `Tc`; o motor recebe o que sobra (`I × dω/dt = torque − Tc`). Por isso a pressão do
two-step vira força: com mais pressão o motor tem mais torque no giro da largada, a embreagem passa
mais e, havendo pneu, o carro sai mais forte (Opalão turbo de rua no slick a 3.000 rpm: 0,4 → 0,5 →
0,8 bar dá 60 pés cada vez melhores). E o motor fica no giro da largada em vez de cair para a lenta
(antes o giro mínimo decaía exponencialmente e o Opalão ia de 3.100 a 1.640 rpm em 0,6 s). A embreagem
casa quando a roda alcança o motor, na troca de marcha ou se quebrar.

**Capacidade.** Como na vida real (nº de faces × atrito × força do platô × raio), cada embreagem segura um
torque máximo; o disco é do tamanho do motor de fábrica, então a capacidade é dada em vezes o torque
nominal do carro e cai com o desgaste (× (0,7 + 0,3·d)). Casada, se o motor fizer mais torque do que ela
segura, ela solta e patina em qualquer marcha: o giro sobe sem o carro, passa só a capacidade e volta a
casar quando o motor cai para o giro da roda (`ClutchCapacityKgfm`, `RunState.clutchOverloadTime`).
Patinando ela esquenta: capacidade ÷ (1 + (energia / E½)²). Uma largada normal (20–100 kJ) quase não
pesa; patinar a puxada toda (300–1.000 kJ) queima. Medido nos presets: Mexido ≈ 1,1×, Aspirado Forte
≈ 1,4×, Turbo de Rua 1,5–2,0×, Turbo Forte ≈ 3,2× e Bólido ≈ 5,1× o torque de fábrica.

**Deslizante.** A multidisco de arrancada não tem pedal na largada: aperta pela pressão base das molas
(20–100%, `TuneSetup.clutchBasePct`) mais os contrapesos (0–60 g, `clutchCounterweightG`), que apertam com
o quadrado do giro (referência: o corte de fábrica). Base demais derruba o motor na saída; de menos, ela
patina, esquenta e perde capacidade; contrapeso trava a embreagem conforme o giro sobe e segura o motor
forte nas marchas. O ajuste de fábrica (50%, 20 g) é um meio-termo que não rende: ela precisa ser
acertada para o carro e a pista (Acerto; `BuildPresets.TuneClutch` faz uma grade de 10% × 6 g e refina
com 5% × 2 g, e o "Acertar a largada sozinho" acerta a embreagem antes e depois do two-step). A oficina
avisa com `EmbreagemSemAcerto` e, quando qualquer embreagem patina fora da largada, `EmbreagemPatinando`.

| Embreagem | Capacidade | Pega / fechamento/s | Tranco | Calor (E½) | Preço |
|---|---|---|---|---|---|
| Original (orgânico) | 1,5× | 1,0 / 1,0 | 1,0 | 200 kJ | de fábrica |
| Cerâmica + Platô Reforçado | 2,6× | 1,25 / 3,0 (gruda seco) | 1,5 | 500 kJ | R$ 2.800 |
| Multidisco Deslizante | 2,5× × base + 6× × (contrapeso/60 g) × (giro/corte)² | sem pedal | pela capacidade | 300 kJ | R$ 9.500 |

Medido com a largada acertada (Tchê Park 201 m, presets):

- **Turbo de rua de tração traseira:** a cerâmica ganha ou empata com a deslizante acertada (Opalão 8,51 ×
  8,52 s; Chevettão 10,27 × 10,40 s). Com a deslizante no ajuste de fábrica, ela perde (8,62 e 10,69 s).
- **Tração dianteira:** a deslizante acertada ganha (Golzera turbo de rua 9,14 × 9,31 s com cerâmica).
- **Turbo forte:** a cerâmica (2,6×) patina nas marchas, mas perde pouco (Opalão 7,44 × 7,43 s).
- **Bólido:** só a deslizante acertada segura (Opalão 5,37 s; cerâmica 6,49 s; deslizante de fábrica
  6,67 s, queimando 777 kJ).
- **Embreagem original:** patina em qualquer turbo (Opalão turbo de rua 8,75 s, patinando 6,4 s).

Nos presets (`BuildPresets.ClutchFor`): turbo de rua de tração traseira leva a cerâmica; turbo de rua
dianteiro, turbo forte e bólido levam a deslizante, acertada junto com a largada; mexido e aspirado forte, a
reforçada (ou a cerâmica, se a reforçada não segurar 1,4× o torque); o original, a original.
Os adversários da carreira ficaram em média 0,05 a 0,32 s mais rápidos por categoria do que antes das
embreagens. Saves antigos voltam com a embreagem original nova e a deslizante no ajuste de fábrica.

Resultado medido quando o teste usava o Corsinha Wind 1.0, que saiu do jogo (etanol, 1,2 bar, 201 m): turbina pequena enche a 4500 rpm, 129 cv,
10,39 s; média não enche, 108 cv, 11,91 s; grande roletada 68 cv, 12,68 s. As mesmas três turbinas no
Opalão 4.1 enchem a 1250 / 1750 / 2750 rpm e dão praticamente o mesmo tempo.

### 5.3 Aderência

```
μ = μ do pneu × aderência da pista ^ sensibilidade × (largura / 205 mm)^0,3 (slick: ^0,6)
      × calibragem × piso irregular × desgaste × temperatura (burnout)
```

- **Sensibilidade ao tratamento:** slick 1,0 (depende totalmente da pista), pneu de rua 0,25.
- **Calibragem:** perde até 35% longe da pressão ideal do composto (slick ≈ 9 psi; em No Prep o ideal
  cai 10%).
- **Piso:** `1 − irregularidade × (1 − suspensão) × 0,40`.
- **Temperatura:** dentro da "Zona Ideal" do burnout = 1; frio ou passado perde aderência conforme o
  composto (slick frio perde muito, pneu de rua quase nada).

Força máxima de tração, já com a transferência de peso (h = altura do CG, L = entre-eixos, k = quanto a
suspensão aproveita/evita a transferência):

```
Traseira:   F = μ × peso traseiro  / (1 − μ × k × h/L)     o peso vai para o eixo de tração
Dianteira:  F = μ × peso dianteiro / (1 + μ × k × h/L)     o peso sai do eixo de tração
Integral:   F = μ × peso total × eficiência
```

Tração traseira sem wheelie bar é limitada antes de usar 100% do peso (a frente levanta). Na dianteira,
k vai de 1 (suspensão original) a 0 (suspensão drag no máximo: a traseira travada não deixa o carro
sentar, e a frente não perde peso), em `FwdTransferUseStock`/`FwdTransferUseDrag`.

**Patinação.** O carro e o conjunto rodas+motor são dois corpos. Se a força pedida passa do limite, a
roda dispara (o giro sobe até o corte), o atrito cai para o cinético (`spinLoss` do pneu) e o carro
anda menos. A queda não é imediata: até 10% de escorregamento o pneu segura a força toda
(`TireOptimalSlip`, o pneu de arrancada trabalha escorregando um pouco) e depois cai em linha até o
cinético aos 50% (`SlipSaturation`). Assim, passar um pouco do limite custa pouco; destracionar de vez
custa muito. Ninguém dosa o acelerador: depois da largada ele fica a 100% (jogador, IA e previsões da
oficina), então quem tem potência demais para o pneu patina, e o remédio é de oficina. Patinando, o pneu
também **esquenta** (`UpdateRunningTireTemp`, taxa do burnout × `SpinHeatFactor` × escorregamento);
passando da zona ideal ele perde aderência e patina mais: o carro forte com pouco pneu fica queimando
pneu a puxada inteira.

O outro lado da aderência: pneu mais largo que o original e calibragem baixa aumentam a resistência ao
rolamento (`RollingWidthExponent`, `RollingPressureExponent`), e roda larga pesa mais
(`WheelInertiaWidthExponent`). Carro forte troca isso por tração; carro fraco, que não patina nem com
pneu de rua, só perde velocidade — e para ele um pneu um pouco mais cheio que o ideal rola mais solto.
Medido nos 201 m do Tchê Park (`dotnet run -- grip` no BalanceSim): Fusqueta original 12,72 s com pneu
de rua, 12,79 s com radial, 12,84 s com radial largo e 12,99 s com slick; Golzera turbo de 1,8 bar
11,39 s com pneu de rua (patinando 85% da puxada), 8,93 s com radial largo e 8,29 s com slick.

### 5.4 Cronometragem

O relógio de cada pista dispara na largada, quando o carro sai da inércia. São registrados reação,
60 pés, 201 m, 402 m e velocidade final, em milésimos. O vencedor sai do tempo desde o verde
(`LaneResult.totalTime`) = reação + tempo de pista, e a diferença do veredito sai dos mesmos totais: os
números do painel e da papeleta fecham na soma. Saves da versão 1 contavam só depois dos primeiros
30 cm; `SaveSystem.Upgrade` converte os fantasmas e os recordes. Os tempos medidos citados neste
documento antes dessa mudança são do relógio antigo (0,17 a 0,43 s menores).

### 5.5 Quebra

Cada causa gera um risco por segundo (λ). A chance na puxada é `P = 1 − e^(−∫λ dt)`.

| Causa | λ por segundo | Falha |
|-------|---------------|-------|
| Torque acima do miolo | 1,78 × max(0, torque/capacidade − 0,70)^4,1 + fadiga | biela quebrada |
| Giro acima do seguro | 0,75 × (rpm/seguro − 1)² | válvula flutuou |
| Detonação | 0,003 × (índice² − 1,5²) × acelerador, só com índice acima de 1,5° | pistão furado |
| Pressão acima da segura | 0,15 × (pressão/segura − 1)² | junta queimada |
| Combustível | risco próprio (metanol 0,0004; nitrometano 0,010) | motor explodiu |
| Turbina gasta | 0,075 × (1 − durabilidade)³ × (pressão / pressão máxima da turbina)² | turbina estourou |
| Torque acima do câmbio | 1,0 × max(0, (torque na caixa + tranco)/capacidade − 0,90)^2,6 + fadiga | câmbio quebrado |

```
índice de detonação (graus) = ponto + tendência do motor − margem do combustível
                              + 4° por bar de turbo + 25° × mistura pobre
```

Faixa de detonação leve (`PhysicsConstants.KnockLightBandDeg` = 1,5°): até 1,5° além do limite o motor
detona sem risco de furar pistão, só gasta o miolo (`KnockWearMult`/`KnockPistonWearMult`, pela detonação
acumulada em grau·s com o pé no fundo). Acima da faixa o risco volta pela curva 0,003 × (índice² − 1,5²),
contínua na borda e perto da antiga (0,003 × índice²) com muita detonação. Golzera turbo gasolina 1,0 bar
forjado no topo da faixa (+1,5°): 0,15 s mais rápido que 1° antes da detonação, pistão gasta 2,75×
(dura ~104 puxadas em vez de ~286), bielas 1,4×; a +2° volta o risco (1,9%). A oficina mostra
"Detonação leve: X° de 1,5°, só gasta o miolo" no ponto, o diagnóstico dá o aviso `DetonacaoLeve`
(atenção, com o desgaste a mais) e o datalogger separa "detonação leve" de "risco de furar pistão".

O "tranco" é a largada com pneu que gruda: a inércia do motor girando no giro da largada parando
contra o câmbio. Na 1ª, nos primeiros 0,6 s e sem patinar, soma ao torque da caixa

```
tranco = 0,3 × tranco da embreagem × I_motor × ω_largada / 0,15 s × e^(−t / 0,15 s)
         limitado ao que o pneu e a embreagem seguram acima do torque da caixa
```

Então ele cresce com o giro da largada e com o atrito: pneu de rua patinando protege o câmbio; slick
em pista tratada o castiga, e a embreagem de cerâmica (1,5×, pega seca) mais ainda. A deslizante com
pouca pressão base solta antes de passar o tranco. "Torque na caixa" é o que a
embreagem passa enquanto patina e o do motor depois que ela fecha.

O sorteio é determinístico: a semente gera um limite para o motor e outro para o câmbio; quando o
risco acumulado passa do limite, a peça quebra naquele ponto da pista e a puxada vira DNF.
`EstimateBreakdown` devolve a mesma probabilidade sem sortear (é o que a oficina mostra). Em 4000
puxadas simuladas (Golzera, miolo original, 1,6 bar), a frequência de quebra bate com a estimativa
(12,8% contra 12,8%). Todas as constantes de risco foram cortadas pela metade em relação à primeira
versão, para o jogo ter menos conserto.

**Sintomas antes da quebra.** Como o limite é sorteado na largada, a simulação sabe quanto dele já foi
consumido (`RunState.Distress`). Aos 60% o carro dá um aviso (batida de pino, fumaça azul da turbina,
câmbio rangendo… conforme a causa que mais acumulou) e aos 85% fica crítico: o HUD mostra a barra de
saúde, o escape solta fumaça e a carroceria vibra. Tirar o pé zera torque e pressão, e com eles o risco,
então salvar o motor (e perder a puxada) vira decisão do piloto: com o sintoma na tela, o FREIO
(espaço, S, seta para baixo ou o botão "TIRAR O PÉ") tira o pé e a puxada conta como desistência. Previsões não têm sintoma.
Ainda no alinhamento, se o two-step (ou o pé) encher a turbina acima da pressão segura do miolo, o jogo
avisa uma vez (`RaceEventType.LaunchBoostOverSafe`): a junta já corre risco parada e logo na largada,
onde mal dá tempo de tirar o pé. O HUD mostra a pressão em laranja, marca a pressão segura na barra do
turbo e lembra que desligar o two-step ([T] ou o botão 2-STEP) alivia. Em 4000
puxadas do Golzera de miolo original a 1,6 bar, toda quebra teve aviso antes (mediana de 2,4 s / 57 m);
quem tira o pé 0,4 s depois do aviso quebra 1,9% em vez de 12,8%, e quem espera o crítico, 4,4%.

**Como cada quebra aparece e soa.** `BreakdownEffects` (núcleo, `Core/Race`) é o roteiro de cada
`FailureType`: o som do instante, o que fica soando, o que vaza no chão, a cor da fumaça, a chance de
fogo, as peças e as faíscas. O som (`GameAudio`) e a câmera (`CameraManager`) sorteiam o fogo com a
mesma semente (`SeedFor(pista, metro da quebra)`), então os dois concordam.

| Quebra | Som do instante | Chão | Fumaça (escape / cofre) | Fogo | Outros |
|--------|-----------------|------|--------------------------|------|--------|
| Biela | estouro, bloco tocando, ferro chovendo, motor moendo | óleo, o cárter todo | azul / cinza | 35% | 7 peças, faíscas, peças batendo |
| Pistão furado | baque abafado, pipoco, respiro soprando | pouco óleo | azul forte / azul | 5% | |
| Pistão quebrado | (o mesmo) | óleo | azul / azul (blow-by) | 10% | peças batendo |
| Junta | estalo e "psssh" de vapor | água verde | branca / vapor | não | vapor chiando |
| Válvula | clanque e três pipocos com fogo no escape | pouco óleo | azul / — | 8% | bola de fogo no escape |
| Nitrometano | estrondo, rugido do fogo, muito ferro | óleo | preta / preta | 90%, na hora | 12 peças, bola de fogo |
| Câmbio | engrenagem moendo, estalo, lascas | óleo de câmbio no meio do carro | — / pouca | não | faíscas arrastando |
| Semieixo | "crá!" seco, baque, raspado | óleo do diferencial | — | não | faíscas arrastando |
| Turbina | grito do rotor despencando, raspado, sopro | óleo | azul, um fumaceiro / azul | 25% | |
| Virabrequim | baque grave, motor rangendo até travar | óleo | cinza / cinza | 12% | peças batendo |
| Bloco | dois trincos, água e óleo borbulhando | borra (óleo com água) | branca / vapor | 10% | vapor chiando |
| Cabeçote | estalo agudo e vapor | água verde | branca / vapor | não | vapor chiando |

- **Antes de quebrar**, o sintoma também soa (laço afinado pelo giro, ou pela roda no câmbio): biela,
  pistão, virabrequim e nitro batem (`SymptomKnock`); a detonação "grila" (`SymptomPing`); a válvula
  falha (os estouros do corte); junta, cabeçote e bloco chiam (`SymptomHiss`); a turbina apita e raspa
  (`SymptomTurboScreech`); câmbio e semieixo uivam e estalam (`SymptomGearWhine`). A fumaça do escape do
  aviso já sai na cor da causa (branca, azul, cinza; câmbio não fumaça).
- **Depois de quebrar**: o carro dá um tranco, o óleo pinga em riscos enquanto ele rola (o vazamento
  cai pela metade a cada 3,5 s) e vira poça quando ele para; peças voam, quicam e ficam na pista; o
  fogo pega 0,4 a 1,8 s depois (o óleo chegando no coletor), cresce em 1 s, o vento da corrida deita as
  chamas, a lataria vai chamuscando, e parado ele queima 7 s e apaga em 2,5 s (sobra fumaça). A
  plateia faz "ôôô". Com o carro rolando, os pedaços soltos batem (`BrokenRattle`); fogo e vapor
  continuam soando sob o resultado.
- Os desenhos (fogo, peças, faísca, pingo e poça) estão em `Art/WreckArt.cs`, a 96 px/m; as partículas,
  em `Cameras/WreckFx.cs`. `Tools/WreckStudio` grava os sons em WAV e desenha cenas de exemplo fora do
  Unity.

Referência (Golzera AP turbo, etanol, 201 m):

| Pressão | Miolo original | Miolo forjado |
|---------|----------------|---------------|
| 0,6 bar — 154 cv | 0% | 0% |
| 1,0 bar — 188 cv | 0% | 0% |
| 1,2 bar — 206 cv | 0,4% | 0% |
| 1,4 bar — 223 cv | 4% | 0% |
| 1,8 bar — 256 cv | 28% | 0% |
| 2,2 bar — 290 cv | 65% | 0% (com o miolo a 10%: risco volta) |

### 5.6 "Peças erradas" — resumo do que acontece

| Erro do jogador | Mecanismo | Efeito medido |
|-----------------|-----------|---------------|
| Turbina grande em motor pequeno | fluxo de escape insuficiente | não enche; 2,3 s mais lento que a turbina pequena nos 201 m |
| Turbina pequena em motor grande com muita pressão | passa da vazão da turbina | perde potência em alta ("afogou") |
| Potência demais em miolo original | risco de biela e de junta | 28% de quebra a 1,8 bar; 65% a 2,2 bar |
| Gasolina com pressão e ponto | detonação | 44% de risco de furar pistão (1,4 bar, +4°) |
| Metanol com injeção original | faltam bicos | de 95 para 74 cv, mistura pobre |
| Potência demais em pneu de rua | patina nas 3 primeiras marchas | 60 pés 0,7 s piores que com slick |
| Slick em pista sem tratamento | slick depende 100% do tratamento | 60 pés de 1,59 s (Tchê Park) para 1,96 s (Reta 011) |
| Câmbio longo demais nos 201 m | não chega na faixa de potência | 0,5 s mais lento; aviso "Câmbio longo" |
| Turbo forte em câmbio original | torque e tranco de largada | aguenta turbo leve (0,3% a 1,0 bar); 13% a 1,6 bar e 24% a 1,8 bar com slick |
| Corte de giro acima do seguro | flutuação de válvula | risco cresce com o quadrado do excesso |

Todos viram **avisos na oficina** (`Diagnose`), com o número e a sugestão de correção, por exemplo:
*"O motor faz 39,1 kgfm para um miolo dimensionado para 34,0 kgfm. Chance de quebrar biela/pistão:
16% por puxada. Monte pistões e bielas forjados ou baixe a pressão."*

### 5.7 Frenagem e paraquedas

Depois da linha, `Step` continua simulando com freio e paraquedas (Cx × área = 3,0 m², abre em 0,5 s).
Os dois são automáticos: o carro freia sozinho depois de cruzar (ou quebrar), e o paraquedas abre
sozinho 0,35 s depois — mas só se houver um instalado. O paraquedas é uma peça opcional
(`PartSlot.Paraquedas`, sem original de fábrica; a preparação "turbo forte" e a "bólido" já vêm com
um). Sem ele, carro rápido demais não tem como abrir e leva a falta.
`IsParachuteRequired` obriga o paraquedas quando a velocidade final passa do limite da pista ou quando,
só no freio, o carro não para em 85% da área de escape.

### 5.8 Mapas da injeção programável (`EcuMap`, `CarPhysicsCalculator.Ecu.cs`)

Modelado a partir do manual de uma injeção programável de verdade (mapa principal por rotação com
compensação por pressão, mapa de ignição por rotação com compensação por pressão, 2-step, compensações
por tempo, controle de pressão por marcha, controle de tração ativo e shift light). Os nomes no jogo
continuam paródia. Só vale com injeção programável instalada (`EcuMap.Tier`): a "FT-300" (nível 1)
tem os mapas, o 2-step e o shift light; a "FT-600" (nível 2) soma ponto e rotação por tempo, pressão
por marcha e controle de tração (vem com os sensores de roda). **O mapa padrão
não muda nada**: com ele a física dá exatamente os mesmos números de antes (testado).

Eixos: 10 pontos de rotação, de 1500 rpm até o corte arredondado para cima (mínimo 4500); 6 pontos de
pressão, de 0 até a pressão máxima da turbina. Os valores entre pontos são interpolados.

- **Injeção (% sobre o mapa base).** Lambda = λ base ÷ (1 + %/100), com λ base 0,85 no aspirado e 0,78
  no turbo. Potência × (1 − 3 (λ − 0,87)²), ou seja, o melhor fica perto de λ 0,87. Mistura pobre soma
  detonação (25° para cada 100% pobre); rica esfria (0,15° por %, até 3°) mas gasta mais bico (a vazão
  pedida sobe na mesma proporção, e passar dos bicos continua sendo o aviso de combustível). Avisos
  novos: "mistura pobre no mapa" (≤ −6%, crítico ≤ −15%) e "mistura rica no mapa" (≥ +15% e perda > 3%).
- **Ignição.** Ponto total = ajuste rápido (o antigo "ponto") + tabela por rotação + compensação por
  pressão + ponto por tempo, limitado a −30°..+16°. O avanço rende pela curva do MBT (até +10% em +8°),
  cada grau atrasado (ou além do MBT) perde 1,2%, e o avanço soma detonação como antes. Os carros prontos e
  os rivais escolhem o ponto (`BuildPresets.TuneTiming`): o avanço mais rápido na pista que ainda deixa
  1,5° até a detonação (`TuneSafety.KnockMarginDeg`).
- **2-step.** Ponto atrasado (0–25°, padrão 10°) e enriquecimento (0–50%, padrão 20%). Bônus de fluxo
  parado = 1 + 0,035 × atraso (o padrão dá os mesmos 35% de antes). Calor = atraso ÷ 10 × (1 − metade do
  enriquecimento até 40%); acima do padrão, o desgaste da turbina sobe 30% por segundo de 2-step por
  unidade de calor a mais.
- **Ponto por tempo** (FT-600): atraso de 0 a −25° nos primeiros 3 s depois de soltar o freio. Tira
  torque e detonação e também baixa o giro em que a embreagem patina na saída.
- **Rotação por tempo** (FT-600): um teto de giro que sobe com o tempo depois da largada. O corte é
  progressivo (200 rpm) e também segura o giro da embreagem. Serve para domar o carro forte nos
  primeiros 60 pés sem baixar a pressão.
- **Pressão por marcha** (FT-600): teto de pressão da 2ª marcha em diante (0 = cheia). Junta-se à
  pressão de largada, que vale no 2-step e sobe na rampa da 1ª (seção do turbo).
- **Controle de tração ativo** (FT-600; `UpdateTractionControl`): como no módulo de verdade, compara
  a roda de tração com a roda livre (`RunState.slip` do passo anterior) e mira um **alvo de
  patinação** por tempo depois da largada (tabela de 8 pontos, 2–50%, padrão 12%; o pneu do jogo dá o
  máximo até 10%). Entra quando a patinação passa do alvo e da **patinação mínima** (padrão 8%). Um
  nível de 0 a 2 sobe com o erro × o **nível de reação** (1 a 10; 1,5/s por ponto a cada 10% de erro)
  e desce 4 vezes mais rápido quando o pneu volta a tracionar. De 0 a 1 ele **atrasa o ponto** até o
  máximo (0–30°, padrão 15°; tira torque e detonação); de 1 a 2 **corta ignição** até o máximo
  (0–90%, padrão 50%). Sem atraso, vai direto ao corte. No turbo pode **tirar pressão** (0–1,5 bar)
  enquanto atua (`TractionBoostCap`). Fica parado na troca de marcha e antes do **tempo de início**
  (0–2 s depois da largada). Vem desligado. Ganha pouco na pista para a qual o carro foi acertado e
  muito numa pista mais lisa (Golzera turbo forte acertado no Tchê Park, na Reta 011: 9,85 → 9,29 s).
- **Shift light por marcha**: giro de troca escolhido (0 = automático, o ponto ideal calculado). O
  piloto automático e a luz do conta-giros passam a usar esse giro.

`ReadEcu(spec, rpm, pressão)` devolve lambda, ponto total, uso dos bicos, detonação e fator de potência
para a tela mostrar o efeito de cada célula.

### 5.9 Datalogger (`RunLog`, `CarPhysicsCalculator.Datalog.cs`)

Grava a puxada como o datalogger de uma injeção programável: rotação, velocidade, pressão, lambda,
ponto, detonação (graus além do limite; negativo é margem), uso dos bicos, patinação, torque do motor,
marcha, aceleração e temperatura do pneu, 50 vezes por segundo, e as faixas do que estava ligado
(2-step, embreagem patinando, pneu patinando, troca, corte, controle de tração atuando, frente
levantada). O atraso do controle de tração aparece no canal de ponto e o corte no de torque.

- `RunLogger.Record(state, dt)` anda junto com o `Step`; só lê, então gravar não muda a puxada.
  Guarda os 2 s antes da largada (o tempo fica negativo: alinhado no 2-step) e 1 s depois da chegada.
- Marcas: largada, cada troca, 60 pés, 201 m (na puxada de 402 m), chegada, sintoma e quebra.
- `DragRaceSession` grava a raia do jogador (`PlayerLog`); a `RaceScreen` guarda a gravação no
  `RunLogBook` do `GameApp` e, com injeção programável, mostra o botão DATALOGGER no resultado.
- `SimulateRunLog` faz uma puxada com piloto ideal e o mapa atual, para testar sem ir à pista.
- `RunLogAnalysis.Findings` aponta o que corrigir e em que instante (a tela leva o cursor até lá). As
  amostras de troca de marcha não contam para mistura, ponto e bicos.
- O ponto do canal é o ponto total aproximado (`EcuMap.ReferenceIgnitionDeg` + mapa); a tela dos mapas
  usa a mesma referência no gráfico de ignição.

### 5.10 Acerto do preparador (`CarPhysicsCalculator.Preparer.cs`, `PreparerTuner`, `TuningManager.HirePreparer`)

Serviço pago da oficina para quem tem injeção programável e não quer acertar os mapas sozinho.

- **O mapa.** Em cada giro do eixo, o preparador parte do mapa acertado (`BestEcuTorqueKgfm`) e
  procura, entre as misturas um pouco mais ricas e os pontos um pouco mais atrasados, o que rende pelo
  menos 96% com o novato ou 98% com o experiente (`EcuMap.PreparerPerformance`) com a maior folga até a detonação. Grava isso nos mapas
  de injeção e ignição por rotação, como diferença sobre o mapa padrão (que continua por baixo), e
  zera as compensações por pressão. O que segura a detonação é o risco de quebra da puxada.
- **Novato ou experiente** (`PreparerLevel`, marca em `EcuMap.preparerExperienced`): o jogador
  escolhe o preparador. O novato entrega 96% do potencial; o experiente, 98%, e cobra 50% a mais
  (`EconomyRules.PreparerExperienteFactor`). Os dois acertam com no máximo 1% de chance de quebrar
  motor ou câmbio por puxada (`PreparerTuner.MaxRisk`). Não existe mais a opção "sem garantia".
- **O acerto completo** (`Career/PreparerTuner.cs`): o preparador procura o menor tempo na pista de
  referência (`SafeLaunchRunTime` com o risco do motor, a multa de `TuneSafety`) mexendo em tudo
  que as peças deixam, e o que não ganha pelo menos 0,002 s fica no automático:
  1. pressão do turbo (com controle de pressão): a maior com risco do motor ≤ 0,5% por puxada
     (`SafeBoost`, busca binária com o mapa refeito para cada pressão) e, se for mais rápido, menos
     (carro que patina), com o mapa e a largada (`BuildPresets.TuneLaunch`) refeitos para cada uma;
  2. duas voltas de: corte de giro (de 250 em 250 rpm e refino de 50), 2-step (atraso de 0 a 15°
     com o enriquecimento que segura o calor da turbina no do 2-step de fábrica,
     `TwoStepEnrichFor`), shift light de cada marcha (em volta do giro ideal), pressão por marcha
     (FT-600 com turbo; para depois de duas marchas seguidas com pressão cheia), ponto por tempo
     (atraso na largada que some numa rampa) e rotação por tempo (teto de giro que sobe da largada
     até o corte), e a largada de novo;
  3. na segunda volta, por último, o controle de tração (FT-600): alvo de 8 a 20% × reação 3, 5 ou
     8; depois o tempo de início (0,2 ou 0,4 s), o atraso (10–30°) × o corte (0–90%) e, no turbo, a
     pressão tirada (0,3 ou 0,6 bar). Fica desligado se não ganhar tempo.
  `Steps` faz isso aos pedaços (`PreparerStep`: etapa e progresso) para o jogo não travar;
  `Describe` lista o que mudou, em pt-BR. Leva ~0,1–1 s num aspirado e 2–4,5 s num turbo com FT-600
  no .NET; no navegador o jogo mostra a tela de espera (`GameApp.RunBusy`).
- **O preço** (`EconomyRules.PreparerTunePrice`): R$ 1.000 + R$ 12 por cv acima de 100 (potência com
  o mapa do preparador), vezes a complexidade (turbo ×1,25, biturbo ×1,10 a mais, metanol ×1,15,
  nitrometano ×1,40, módulo completo ×1,10, ×1,05 por peça sob medida), arredondado a R$ 100, entre
  R$ 1.000 e R$ 20.000. No modo livre é de graça (o orçamento mostra o preço da carreira).
- **O orçamento** (`PreparerQuote`) é a conta rápida do botão: a potência do mapa do preparador na
  maior pressão com margem (`PreparerTuner.SafeBoost`). Ao chamar o preparador, `StartPreparer` cria
  um `PreparerJob` que acerta uma cópia do carro; no fim o diálogo mostra o que mudou, cv e tempo
  antes e depois, e só ao pagar (`HirePreparer(job)`) o acerto vai para o carro. Se o carro mudou no
  meio, o pagamento é recusado.
- **Mapa desatualizado.** `EcuMap.preparerSignature` guarda as peças, o combustível, a pressão e o
  corte para os quais o mapa foi feito. Se algum muda, a oficina avisa ("PREPARADOR: CARRO MUDOU") e o
  botão vira REFAZER ACERTO. Com o mapa em dia, o botão fica desligado (MAPA DO PREPARADOR OK).
  Gerar o mapa padrão tira o mapa do preparador.

## 6. A corrida (Etapa 2)

### 6.1 Quem faz o quê

```
RaceInput ──RaceInputFrame──▶ DragRaceManager ──PlayerCommand, 120 vezes por segundo──▶ DragRaceSession
 (teclado/toque)               (MonoBehaviour)                                          (regras, núcleo)
                                     │ eventos                                               │ estado
                                     ▼                                                       ▼
                         RaceHud (avisos, resultado)              CameraManager ─▶ SideViewRig
```

`DragRaceManager` não decide nada: junta o tempo do quadro, chama `Tick` quantas vezes couberem
(no máximo 16 por quadro, para um engasgo não virar câmera lenta infinita) e guarda os pulsos
(trocar, alinhar) até o próximo passo, para nenhum toque se perder. Como as regras estão
no núcleo, a mesma corrida roda no terminal e nos testes, e pode ser refeita a partir da semente.

### 6.2 As quatro fases

| Fase | `RacePhase` | O que acontece |
|------|-------------|----------------|
| 1 | `Burnout` | Carro na caixa d'água (12 m antes da linha). Acelerar esquenta o pneu; parado ele esfria. A barra tem a **Zona Ideal** do composto. Termina quando o jogador manda alinhar, ou sozinho em 15 s. |
| 2 | `Staging` → `Tree` | O carro rola sozinho até o **Pre-Stage**. Segurar o freio/embreagem avança até o **Stage**. Com os dois alinhados o pinheirinho arma, espera um tempo sorteado e conta. **Soltar** o freio/embreagem é largar. |
| 3 | `Running` | Acelerador a 100% sozinho; o jogador só troca de marcha (ou liga o câmbio automático). Conta-giros, luz de troca, turbo. |
| 4 | `Shutdown` | Depois da linha: freio e paraquedas (se instalado) automáticos até parar dentro da área de escape. |

Detalhes que valem a pena saber:

- **Burnout.** Abaixo da Zona Ideal o pneu larga com menos atrito (slick frio perde muito, pneu de rua
  quase nada). Acima, perde atrito e gasta mais pneu. O pneu esfria devagar enquanto o carro espera
  alinhado, então demorar no Stage tem custo.
- **Pedal antes da largada.** Alinhado, o botão de acelerar é progressivo: segurar sobe o pedal em
  cerca de 2 s e soltar desce. É o que permite escolher o giro de largada com um botão digital.
  Depois da largada o pedal é imediato. Largar com o giro no corte faz patinar; o painel sugere o
  giro (`FindBestLaunchRpm`) quando o carro não tem two-step.
- **Two-step.** Com injeção programável (ou launch control de fábrica), o giro de largada fica fixo no
  acerto: alinhado e com o two-step ligado (`T`), o carro segura esse giro sozinho, sem o jogador
  pisar, e enche a turbina parado. O jogador só solta o freio no verde. Desligado, o giro volta a ser
  no pé.
- **Tipos de largada (`TreeMode`).** Completo: três âmbares, um a cada 0,5 s, e o verde. Pro: os três
  âmbares juntos e o verde 0,4 s depois. Lanterna (No Prep): sem contagem, a luz acende entre 1,0 e
  3,5 s depois de os dois alinharem.
- **Reação.** Tempo do verde até o jogador soltar. Negativo = saiu antes do verde.
- **Adversário.** Usa o mesmo motor de física com um `DriverProfile` (habilidade de 0 a 1): reação,
  giro de largada e ponto de troca (depois da largada o acelerador dele também é 100%). Ele queima a largada em
  4% das vezes, em qualquer pista.

### 6.3 Faltas e vencedor

| Regra | Pista oficial | No Prep |
|-------|---------------|---------|
| Queimar a largada (se os dois queimarem, só o primeiro) | desclassifica na hora | igual |
| Não completar (quebrou, não largou, parou no meio) | perde para quem completou | igual |
| Paraquedas obrigatório e não aberto | desclassifica | fica registrado, não muda o vencedor |
| Passar do fim da área de escape acima de 30 km/h | desclassifica | fica registrado, não muda o vencedor |
| Andar abaixo do tempo que exige gaiola sem ela (seção 4.5) | desclassifica | não vale |
| Dois carros válidos | ganha quem cruza a linha primeiro (reação + tempo de pista) | igual |

- O "acordo da puxada" pode dar metros de vantagem a um dos lados
  (`RaceSetup.playerHeadStartM` / `opponentHeadStartM`); só vale em pista sem categoria.
- Passar da área de escape é acidente em qualquer pista: tira 25% da suspensão e 15% dos pneus
  (aplicado só na carreira).
- O paraquedas é obrigatório quando a velocidade final passa do limite da pista ou quando só o freio
  não para o carro em 85% da área de escape (`IsParachuteRequired`, seção 5.7).
- Quem não larga em 12 s depois do verde perde a puxada.
- `RaceSetup.Validate` recusa a corrida antes de começar (categoria, peça quebrada, distância que a
  pista não tem) e devolve o motivo em pt-BR.
- `RaceResult` traz, por carro: reação, 60 pés, parcial dos 201 m, tempo de pista, velocidade final,
  falta, temperatura do pneu na largada e o `WearReport`. Só a carreira aplica o desgaste
  (`RaceSetup.AppliesWear`); Corrida Rápida e Dinamômetro não gastam nada.

## 7. Câmera (Etapa 2)

Convenção de mundo: 1 unidade = 1 metro. A posição de um carro é a do bico; a raia do jogador fica
2 m para um lado do eixo da pista e a do adversário 2 m para o outro.

A corrida tem uma câmera só, a lateral (`SideViewRig`):

| | |
|---|---|
| Projeção | ortográfica 2D, 24 pixels por metro |
| Mostra | os dois carros lado a lado, pinheirinho, placas de 100/201/402 m, chegada |
| Fundo | céu, prédios e arquibancada em paralaxe (camadas com velocidades diferentes) |
| Efeitos | rodas girando, squat/empinada em torno do eixo traseiro, fumaça do burnout, chama na troca, paraquedas |
| Enquadramento | abre o zoom para caber os dois carros; quando a diferença passa de ~20 m segue só o jogador |

- Os efeitos de cada carro são calculados uma vez por quadro em `LaneVisual` pelo `CameraManager`.
- Pistas No Prep são noturnas e sem arquibancada; as oficiais são de dia.
- A visão traseira (pseudo-3D) existiu até dezembro de 2026 e foi retirada do jogo; está no
  histórico do git se um dia for útil.

## 8. Jogo completo: `GameApp`, telas e interface (Etapa 3)

### 8.1 Um objeto só na cena

A cena `Jogo.unity` tem um GameObject com `GameApp`. No `Awake` ele:

1. carrega o catálogo (`GameDatabase.LoadOrCreateDefault`) e o save (`SaveSystem`);
2. cria o serviço de multiplayer (`OfflineRaceService`, atrás de `INetworkRaceService`);
3. cria os componentes da corrida da Etapa 2 (`RaceInput`, `DragRaceManager`, `CameraManager`,
   `RaceHud`), que ficam desligados enquanto o jogador está nos menus;
4. abre o `MainMenuScreen`.

As telas são classes comuns (`GameScreen`), não MonoBehaviours nem cenas. O `GameApp` guarda uma pilha:
`Push` abre uma tela por cima, `Back` fecha, `Replace` troca, `GoHome` volta ao menu. A navegação pedida
durante um quadro só acontece no começo do quadro seguinte, então uma tela nunca é trocada no meio do
próprio desenho. Só a tela do topo é atualizada e desenhada.

```
MainMenuScreen
├─ NewCareerScreen ─▶ CareerHubScreen ─┬─ EventsScreen ─▶ RaceScreen ─▶ PostRaceScreen
│   (ou direto, se já há carreira)     ├─ WorkshopScreen ─▶ DynoScreen
│                                      ├─ DynoScreen
│                                      ├─ GarageScreen ─▶ WorkshopScreen
│                                      └─ DealershipScreen
├─ QuickRaceScreen ─┬─ RaceScreen
│                   └─ WorkshopScreen (modo livre) ─▶ DynoScreen
├─ WorkshopScreen (modo livre) + DynoScreen        ◀─ botão "Dinamômetro" do menu
├─ MultiplayerScreen ─┬─ RaceScreen (contra fantasma)
│                     └─ WorkshopScreen (modo livre)
└─ SettingsScreen
```

O `GameApp` também oferece o que toda tela usa: `Header` (voltar, título, dinheiro), `Toast` (aviso
curto que ocupa o lugar do título por um instante, para não tapar os botões do pé da tela), `Confirm` e
`Alert` (diálogos), `MarkDirty` (grava sozinho 0,75 s depois) e `SaveNow`.

### 8.2 Como a interface é desenhada

A interface é em **modo imediato**, feita em cima do IMGUI do Unity, mas só como "pincel": o jogo usa
`GUI.DrawTexture`, `GUI.Label` e `GUI.BeginGroup` no evento de pintura e **não usa os eventos de
entrada do IMGUI**. O motivo: com o Input System novo ativo, o IMGUI não recebe cliques no jogo
compilado. Então:

- `UiPointer` lê o mouse ou o primeiro toque direto do dispositivo (nos dois sistemas de entrada);
- `Ui` faz o teste de clique: um botão dispara quando o ponteiro é **solto** dentro dele, tendo sido
  apertado dentro dele e sem ter arrastado. O clique é gasto pelo primeiro controle que o recebe;
- listas rolam com a rodinha ou arrastando com o dedo (arrastar não conta como clique);
- com um diálogo aberto, a tela de baixo é desenhada com `Ui.Enabled = false` e não reage.

Tudo é medido numa tela virtual de **720 de altura** (no celular, ou com a opção "Interface grande", a altura cai
para até **540** — ver `UiScale` — e tudo fica cerca de 1,33× maior; os ícones dos botões vêm de `UiIcons`); a largura acompanha a proporção do aparelho
(1280 em 16:9, 960 em 4:3, mais de 1500 em celulares compridos). As telas se ajustam à largura e à área
segura (`Screen.safeArea`), inclusive o HUD e os botões de toque da corrida.

Para criar uma tela: herde de `GameScreen`, desenhe em `Draw()` com `Ui` e abra com `App.Push(...)`.

```csharp
public sealed class ExemploScreen : GameScreen
{
    public override void Draw()
    {
        App.Header("EXEMPLO");
        Rect area = ContentArea;
        if (Ui.Button(new Rect(area.x, area.y, 240f, 50f), "DIZER OI", ButtonKind.Primary))
            App.Toast("Oi!");
    }
}
```

Trocar essa interface por uGUI ou UI Toolkit quando houver arte definitiva não mexe em regra nenhuma:
as telas só chamam `CareerManager`, `TuningManager`, `SaveSystem` e `INetworkRaceService`.

### 8.3 Modos de jogo

| Modo | Tela | Dinheiro e desgaste |
|------|------|---------------------|
| Carreira | `CareerHubScreen` e as que saem dela | Tudo custa e tudo gasta (seção 11). |
| Corrida Rápida | `QuickRaceScreen` | Nada custa, nada gasta. Qualquer carro, pista e adversário; sete preparações prontas ou a oficina livre. O resultado mostra o desgaste "que teria na carreira". |
| Dinamômetro | `WorkshopScreen` (livre) + `DynoScreen` | Nada custa. Cada modelo guarda a sua preparação do modo livre no save. |
| Multiplayer | `MultiplayerScreen` | Nada custa. Usa os carros do modo livre (seção 12). |

Regras que valem em qualquer modo: categoria obrigatória nas pistas oficiais, livre na No Prep; tração
integral só entra na No Prep; queimar a largada desclassifica em qualquer pista.
As opções (câmbio automático, dica do giro de largada, pinheirinho Pro, botões de
toque no computador) ficam em `SettingsScreen` e no save.

## 9. Oficina (`TuningManager` e `WorkshopScreen`)

| Aba | O que faz |
|-----|-----------|
| **Peças** (Nível 1) | Sete slots: miolo, cabeçote, turbina, injeção, câmbio, suspensão, pneus. Cada oferta mostra o preço e, antes de comprar, a diferença que ela faz **neste carro**: cv, kgfm, tempo na pista de referência e risco. Comprar monta na hora; a peça que sai fica guardada e pode ser remontada de graça ou vendida usada. "Tirar a turbina" devolve o carro às categorias de aspirado. Nos pneus radial e slick, um seletor "LARGURA" escolhe a medida antes de comprar. A peça do topo de cada componente nunca é o gargalo de um carro todo preparado (bicos e bomba de nitro, pistões Pro, câmbio e diferencial Pro Mod, multidisco Pro, biturbo): `TopPartsTests` confere isso em todos os carros e combustíveis. |
| **Acerto** (Nível 2) | Pressão do turbo, corte de giro, two-step, ponto de ignição, pressão dos pneus, diferencial e cada marcha. Cada controle só aparece ativo se o carro tem a peça que o permite (injeção programável para pressão, ponto e two-step; câmbio que aceite engrenagens sob medida para as relações). A pressão de largada e a rampa dela aparecem com turbina e injeção programável. "Acertar a largada sozinho" procura o giro do two-step, a pressão de largada e a rampa, e avisa quando o carro larga melhor sem two-step. |
| **Combustível** | Gasolina, álcool, metanol e nitrometano, com o ganho previsto e o custo por puxada. Metanol e nitrometano exigem injeção programável. |
| **Reparos** | Condição de cada peça e o preço do conserto; "Revisão completa" conserta tudo. |

O painel da direita mostra o carro como ele está: potência, torque, peso, categoria, tempo previsto na
pista de referência (dá para trocar a pista e a distância), risco de quebra por puxada e os avisos do
motor de física (seção 5.6) em linguagem de oficina. É aí que a "peça errada" aparece antes da pista:
turbina grande em motor 1.0, pressão acima do miolo, slick em suspensão original, câmbio original com
torque demais.

Regras de dinheiro: peça usada vende por 50% do preço vezes a condição; o conserto custa conforme o
preço da peça e o quanto ela gastou; no modo livre tudo é de graça.

### 9.1 Injeção programável (`EcuScreen`)

O acerto mostra no topo um bloco "INJEÇÃO PROGRAMÁVEL" com o botão **ABRIR OS MAPAS** (sem a peça,
explica o que ela libera). A tela imita o jeito de um módulo de verdade:

- **Menu** com seis blocos: Mapas de injeção, Mapas de ignição, Funções de arrancada, Controle de
  pressão, Limitador e shift, Dinamômetro; mais **Gerar mapa padrão** (pede confirmação).
- **Tabelas** em gráfico de barras: a célula selecionada fica em vermelho e um marcador amarelo mostra
  onde o motor trabalha (pico de potência ou pressão do mapa). Botões `<` `−` valor `+` `>`, e
  "− tudo / + tudo". Embaixo, a leitura da célula: lambda, uso dos bicos, diferença para o padrão,
  detonação. A ignição aparece em graus absolutos.
- **Parâmetros**: ajuste rápido de ignição, 2-step (giro, ponto, enriquecimento, pressão de largada e rampa),
  pressão do mapa, limitador, atuação do controle de tração (reação, patinação mínima, atraso, corte,
  pressão tirada e início).
- **Controle de tração** (Funções de arrancada, FT-600): a tabela do alvo de patinação por tempo, com
  a chave "Controle de tração ligado", e a tela de atuação.
- Funções que o módulo não tem aparecem travadas com o motivo (aspirado, FT-300).
- **SALVAR** grava; **CANCELAR** volta ao que estava ao abrir. Sair com mudança pede "Sair sem salvar?".
  A barra de status mostra o módulo, onde se está, SALVO/NÃO SALVO e MAPA PADRÃO/PRÓPRIO; o painel da
  direita mostra cv, tempo e risco e a diferença desde que a tela abriu.

Os mapas vão no save (`SavedCar.ecu`); save antigo, sem mapas, recebe o mapa padrão.

## 10. Dinamômetro (`DynoScreen`)

`CarPhysicsCalculator.ComputeDyno(spec, 100)` devolve a curva de giro em giro. A tela anima a puxada
(2,4 s) e desenha num `Texture2D`: potência no motor (cv), potência na roda, torque (kgfm), o giro em
que a turbina enche e os picos. Ao lado: potência e torque máximos com os giros, pressão máxima, corte,
peso/potência e a previsão de 201 m e 402 m na pista de referência.

"Fixar como referência" guarda a curva atual; depois de mexer no carro na oficina, a curva fixada
aparece por baixo da nova, com a diferença em cv e kgfm. Medir não gasta peça nem dinheiro, na carreira
ou no modo livre.

## 11. Carreira e save

### 11.1 Economia (`EconomyRules`)

| Regra | Valor |
|-------|-------|
| Dinheiro inicial | R$ 14.000 (um nacional antigo do degrau 1 custa de R$ 6.500 a R$ 12.000) |
| Revenda de carro | 60% do preço de tabela, menos o estado das peças, mais as peças montadas como usadas |
| Revenda de peça | 50% do preço × condição |
| Revanche de evento já vencido | 40% do prêmio |
| Bico na oficina | R$ 400, só com menos de R$ 800 no bolso |
| Conserto fiado | De graça quando o carro está quebrado e o dinheiro não paga o conserto; a peça volta com 36% |

Cada puxada cobra a inscrição da pista, o combustível e a recarga do nitro (`RunConsumablesCost`: o
preço da recarga do kit × a abertura do acerto), e depois aplica o desgaste e a quebra calculados
pelo motor de física (seções 4.6 e 5.5). Carro com peça quebrada não se inscreve.

**Acordo da puxada (só No Prep):** dá para apostar por fora até o teto do evento, em três acordos:
igual (paga 1,0×), pedir luz (você larga 5 m na frente e a aposta paga 0,5×) ou dar luz (o adversário
larga 5 m na frente e paga 1,8×). Queimar a largada desclassifica, como nas oficiais.

### 11.2 Níveis e etapas (`CareerEvents`)

Seis níveis de oito etapas, corridas em ordem: as etapas 1 a 4 na rua (No Prep, sem categoria: entra
qualquer carro inteiro, inclusive tração integral) e as 5 a 8 em pista tratada, na categoria do carro do
jogador. A 4 e a 8 são de 402 m, e vencer a 8 fecha o nível. O adversário não é fixo: `RivalMatcher`
monta outro carro da mesma tração (e, na pista tratada, da mesma categoria) com a preparação de
`BuildPresets` na classe da categoria (`RivalMatcher.ClassFor`), um pouco mais lento que o do jogador,
mas nunca abaixo do ritmo da etapa.

O ritmo de cada nível sobe de uma preparação para a outra, e cada faixa tem a sua categoria
(`CareerEvents.LevelClass`, que a tela da etapa mostra como "Ritmo do nível"):

| Nível | Ritmo (0 = original típico, 1 = bólido típico) | Classe que o ritmo pede |
|-------|-----------------------------------------------|-------------------------|
| 1 · Estreante | −0,38 a −0,15 (original) | Aspirados (DA/TA) |
| 2 · Amador | −0,12 a 0,05 (mexido) | Aspirados (DA/TA) |
| 3 · Regional | 0,06 a 0,20 (aspirado forte) | Aspirados (DA/TA) |
| 4 · Nacional | 0,22 a 0,50 (turbo de rua a turbo forte) | Turbo C (DTC/TTC) |
| 5 · Elite | 0,53 a 0,92 (mais que o turbo forte) | Turbo B (DTB/TTB) |
| 6 · Lenda | 0,94 a 1,14 (bólido) | Turbo A (DTA/TTA) |

Os carros dos adversários saem prontos da garagem dos adversários (`RivalGarage`, tabela gerada em
`RivalGarageData.cs` por `Tools/RivalGarage`): para cada pista e distância da carreira, cada modelo em
cada preparação e classe já montado (peças sob medida escolhidas) e acertado, com o tempo previsto. A
procura só escolhe pelo tempo de pista, remonta o escolhido e confere a puxada dele com a física de agora
(`RivalMatcher.Qualifies`): o tempo que vale é o conferido, não o da tabela. Da mesma tabela saem o carro
do teto de cada modelo (`CarCeilingTime`) e os carros do meio de cada tração (o ritmo da etapa). Sem a
pista na tabela, ou com `RivalGarage.Enabled` desligado, a procura monta e acerta os carros na hora, aos
pedaços (`BuildPresets.StartCreate`), que é o caminho lento. Quando gerar a tabela de novo está em
`Tools/RivalGarage/LEIAME.md`.

A classe do nível é só referência: o jogador corre a pista tratada na categoria em que o carro dele se
enquadra, e o adversário vem nessa mesma categoria. Carro sem categoria oficial (tração integral,
aspirado com nitrometano) corre a pista tratada pela regra livre (`CareerManager.RunsOpenRules`, com
`RaceSetup.openClass`), o mesmo caminho do torneio Apocalipse e da meia milha (`CategoryRules.CanEnterOpen`).
O `Tools/BalanceSim` mostra a progressão com `-- etapas` e, com `-- categorias ritmo`, o ritmo das
preparações turbo montadas em cada classe.

### 11.3 Fluxo de uma corrida da carreira

```
EventsScreen ── CareerManager.EnterEvent ──▶ cobra inscrição + combustível + aposta, grava o save
     │                                        devolve CareerRace (RaceSetup pronto)
     ▼
RaceScreen ── DragRaceManager ──▶ corrida da Etapa 2 (desistir = o carro fica sem piloto até o fim)
     │
     ▼ RaceResult
CareerManager.CompleteRace ──▶ prêmio, aposta, desgaste, quebra, recorde, degrau ──▶ RaceOutcome
     │                          grava o save
     ▼
PostRaceScreen (caixa da corrida e o que a puxada gastou)
```

A inscrição é cobrada e gravada **antes** da largada: fechar o jogo no meio da corrida não devolve o
dinheiro.

### 11.4 Save (`SaveSystem`)

- Um arquivo JSON, `racha_brasil_save.json`, em `Application.persistentDataPath`
  (no Windows: `%USERPROFILE%\AppData\LocalLow\<empresa>\<produto>`; no Android e no iOS, a pasta de
  dados do aplicativo). A tela de Opções mostra o caminho.
- Conteúdo (`SaveData`): versão do formato, carreira (dinheiro, carros com peças, acerto e condição,
  peças guardadas, progresso dos eventos, recordes, estatísticas), carros do modo livre, opções, a
  última Corrida Rápida, os fantasmas do jogador e o placar do multiplayer.
- Carros, peças e pistas são gravados por **ID**. Se um item sair do catálogo numa atualização, ele é
  pulado com um aviso no menu e o resto do save continua valendo. Por isso um ID publicado nunca muda.
- Gravação segura: escreve num arquivo temporário, copia o save anterior para `.bak` e só então troca.
  Se o arquivo principal estiver ilegível, o jogo abre a cópia e avisa.
- O jogo grava sozinho: logo depois de qualquer mudança (0,75 s), ao entrar e ao terminar uma corrida,
  ao comprar ou vender carro, quando o aplicativo vai para segundo plano e ao fechar.
- `SaveData.version` e `SaveSystem.Upgrade` são o lugar de converter saves antigos quando o formato
  mudar. Save de uma versão mais nova que o jogo é recusado para não ser estragado.

## 12. Multiplayer (`INetworkRaceService`)

A aba Multiplayer já funciona de ponta a ponta contra um serviço **local de exemplo**
(`OfflineRaceService`). Ligar um servidor de verdade é escrever outra classe com a mesma interface e
trocar uma linha em `GameApp.LoadGame`.

### 12.1 Assíncrono (fantasmas e tempos)

1. `FetchChallenges(pista, distância)` devolve a lista de `GhostChallenge` (o seu melhor tempo e os de
   outros pilotos; no serviço local, "pilotos da casa" gerados por simulação).
2. O jogador escolhe um e corre: o `GhostRun` do desafio entra em `RaceSetup.opponentGhost` e a raia do
   adversário reproduz a telemetria gravada, com a mesma reação de largada do dono.
3. `SubmitChallengeResult` informa o resultado e `UploadGhost` publica a puxada do jogador. O serviço
   guarda a melhor de cada pista e distância ("do verde à chegada" = reação + pista).
4. `FetchLeaderboard` devolve o ranking da pista.

Um `GhostRun` tem o dono, a pista, a distância, a categoria, o carro (IDs das peças e acerto, para
desenhar e conferir a categoria) e o `GhostTrace`. Um fantasma de 402 m ocupa poucos kB em JSON. Num
servidor de verdade, a conferência anti-trapaça é refazer a puxada com `CarPhysicsCalculator` a partir
do carro informado e comparar o tempo com uma tolerância (ponto flutuante não é idêntico bit a bit
entre processadores); `GhostRun.rulesVersion` identifica a versão das regras de física.

### 12.2 X1 ao vivo (sala por código)

Um jogador cria a sala e passa o código; o outro entra com ele. Não há servidor nosso: os pacotes passam pelo
Unity Relay, que tem ponto em São Paulo.

**O desenho.** Os carros não se tocam, então cada aparelho simula só o carro do seu jogador e mede a reação
contra o verde da própria tela. O que viaja é a puxada pronta, em pedaços (um `GhostTrace` que vai crescendo), e
no fim o resultado. Ganha a menor soma de reação e tempo de pista. O atraso da rede só mexe no desenho do carro
do outro, nunca no resultado, e uma corrida inteira gasta cerca de 10 kB por jogador.

| Peça | O que faz |
|------|-----------|
| `LiveRoom` | A sala: apresentação e conferência de versão, pista, carros, "pronto", placar, revanche, quedas. |
| `LiveProtocol` | O formato binário das mensagens, a divisão em pacotes e a conferência do que chega. |
| `ILiveLink` / `ILiveConnector` | O cano entre os aparelhos e quem o abre. Trocar de serviço é só isto. |
| `LiveOpponent` | O adversário numa corrida (`RaceSetup.liveOpponent`): o que chegou dele e o que sai daqui. |
| `DragRaceSession.Live.cs` | Publica a puxada do jogador e anda a pista do outro. |
| `UnityRelayConnector` | A ligação com o Unity Relay (`RB_UNITY_RELAY`, com o pacote `com.unity.services.multiplayer`). |
| `LiveRoomScreen`, `JoinRoomScreen` | As telas. |

- **Largada:** quem criou a sala dispara o pinheirinho quando os dois estão alinhados e manda o atraso sorteado.
  Se o outro soltou o freio com a ordem no caminho, ele segura de novo: não é queimada.
- **Carro do outro:** aparece na posição certa pelo relógio desta tela; quando falta telemetria, segue no embalo
  por até 0,4 s e depois alcança.
- **Queimada e empate:** decididos no fim com os números exatos dos dois, pela mesma conta nos dois aparelhos. Se
  os dois queimam, perde quem saiu primeiro.
- **Queda:** 12 s sem notícia, ou a conexão caída, fecham a sala. Quem já largou termina a puxada, mas a corrida
  não entra no placar.
- **Versões:** a ficha de carros, peças e pistas vira uma marca (`CatalogMark`), com os números comparados com folga para o arredondamento de cada aparelho; jogos diferentes não correm juntos.
- **Trapaça:** cada aparelho informa o próprio tempo. Entre amigos basta; um ranking público ou busca automática
  precisa refazer a puxada num servidor (seção 12.1).

**Para ligar a internet:** em **Project Settings > Services**, ligue o projeto a uma conta da Unity, e ative o
Relay no painel da Unity. Sem isso a aba avisa e os botões ficam apagados.

## 13. Números de referência (carros originais, 402 m)

Pista padrão de aderência 0,90, piloto ideal (larga no giro certo e troca no ponto), acelerador a 100%
depois da largada. Os originais de mais potência patinam no pneu de rua.

| Carro | 60 pés | 402 m | km/h |
|-------|--------|-------|------|
| Fusqueta 1600 | 2,68 | 19,94 | 107 |
| Chevettão Tubarão | 3,00 | 20,12 | 111 |
| Opalão 4100 | 3,16 | 18,11 | 132 |
| Mavericão V8 | 3,07 | 18,17 | 131 |
| Dodjão Charger | 3,06 | 17,99 | 133 |
| Golzera Quadrado AP | 3,03 | 17,99 | 128 |
| Voyageira GL | 3,08 | 18,96 | 121 |
| Uninho Bota | 3,07 | 18,38 | 126 |
| Kadettão GSi | 2,98 | 17,46 | 136 |
| Civiczão VTi | 2,70 | 16,18 | 144 |
| Golzera G4 | 2,96 | 17,76 | 130 |
| Lancerão Evo | 1,88 | 13,30 | 168 |
| Bêeme M-Três | 2,39 | 12,90 | 194 |
| Audizão RS-Três | 1,80 | 12,16 | 184 |
| Porschão Nove-Onze Turbo | 1,69 | 10,52 | 215 |
| Godzilla GT-Erre | 1,76 | 11,46 | 201 |

Bólido de exemplo (Tchê Park): Opalão traseira slick a metanol, 2,5 bar — 5,29 s nos 201 m a 219 km/h;
com radial largo o mesmo carro patina 89% da puxada e faz 7,22 s.

## 14. Como adicionar conteúdo

- **Carro novo:** `Create > Racha Brasil > Carro`, preencha a ficha, adicione na lista `cars` do
  `GameDatabase` e rode **Racha Brasil > Validar Banco de Dados** (confere se o dinamômetro bate com
  a ficha). O ID nunca muda depois de publicado: o save depende dele.
- **Peça nova:** `Create > Racha Brasil > Peça`, escolha o slot e preencha só o bloco daquele slot.
- **Pista nova:** `Create > Racha Brasil > Pista`.
- **Arte de um carro:** crie o projeto do carro (seção 14.1). Quem preferir desenhar à mão preenche
  `sideSprite` e `wheelSprite` no `CarData`. Sem nenhum dos dois o jogo desenha a
  silhueta genérica de `bodyStyle` com a cor de `paintColor`.
- **Etapa da carreira:** as tabelas de `CareerEvents.cs` (pistas tratadas, ritmo, folga, piloto, dinheiro e classe de cada nível).
- **Tela nova:** herde de `GameScreen` (seção 8.2).
- **Campo novo no save:** acrescente o campo público em `SaveData.cs` com um valor padrão; saves
  antigos abrem com o padrão. Mudança que quebra o formato pede um passo em `SaveSystem.Upgrade`.
- **Servidor de multiplayer:** implemente `INetworkRaceService` e troque a criação em `GameApp.LoadGame`.
- **Rebalancear:** altere `PhysicsConstants.cs` ou os assets, rode `dotnet test Tools/CoreTests` e
  `dotnet run --project Tools/BalanceSim -- scen` (física), `-- career` (economia e adversários), `-- etapas`
  (a progressão etapa a etapa) ou `-- categorias` (em que categoria cai cada preparação pronta em cada classe).
  Depois de mexer bastante na física, nas peças ou nas preparações, confira a garagem dos adversários
  (`dotnet run -c Release --project Tools/RivalGarage -- conferir`) e gere de novo se ela envelheceu
  (`Tools/RivalGarage/LEIAME.md`).

### 14.1 Projeto de um carro (semelhança com o carro real)

A ordem de escolha da arte em `PlaceholderArt.CreateCarSide` é: sprite pronto no
`CarData`, depois o projeto em `CarBlueprints`, depois a silhueta genérica.

Um projeto (`CarBlueprint`) descreve um único carro em metros: largura, altura, entre-eixos, balanços
e duas funções de desenho (perfil e roda). No perfil, x = 0 é a ponta do para-choque traseiro e
y = 0 é o chão. O `BlueprintPainter` converte metros
em pixels, então o mesmo projeto serve em qualquer resolução. Os carros com projeto são rasterizados a
`CarBlueprints.SidePpu` (48 px/m), o dobro da arte genérica, para caber farol,
maçaneta, frisos e calota. Enquanto houver carro sem projeto, os dois níveis de detalhe aparecem
juntos na pista.

Para fazer um carro:

1. Junte as referências: foto de perfil (a que mais importa), traseira e três-quartos, mais a ficha
   de fábrica (comprimento, largura, altura, entre-eixos, medida do pneu).
2. Tire as medidas da foto de perfil usando o entre-eixos como régua e escreva o contorno em
   `Art/Cars/<Carro>Art.cs`, seguindo `ChevettaoTubaraoArt.cs`: contorno da lataria, `SealBody()`,
   luz e detalhes, `ClipToBody()`, e por fim o que passa da lataria (para-choques, retrovisor,
   escapamento).
3. Registre em `CarBlueprints.Loaded`.
4. Rode `dotnet run --project Tools/CarStudio -- <pasta>` e compare o PNG do carro com as fotos.
   Repita até bater.

Os nomes continuam paródias: o projeto copia proporção e desenho, não emblema nem logotipo.

## 15. Limites conhecidos

- O projeto foi aberto no **Unity 6000.6.12f1 em modo batch** (sem janela): compila sem erros nem
  avisos, os 106 testes EditMode passam dentro do editor e o jogo foi executado em Play mode a partir
  de `Jogo.unity` (menu principal, uma Corrida Rápida até o resultado e a tela de Opções), com o
  console limpo. O som foi conferido lendo o estado das fontes de áudio (o que toca, em que volume e
  afinação, e a resposta aos dois volumes). **Em modo batch o Unity não desenha a interface**: o
  código de desenho (`OnGUI` das telas e do painel da corrida, inclusive as animações do `GameFeel`)
  e as câmeras não foram vistos num editor com janela, e o som não foi ouvido.
- Antes disso o código foi compilado e testado **fora do Unity**. O núcleo roda em .NET 8 com um stub
  mínimo de `UnityEngine`. A camada `Game` e os scripts de editor foram compilados contra as DLLs
  reais de `UnityEngine`/`UnityEditor` e o código de cena foi executado em um simulador de
  `UnityEngine` feito para isso, com corridas roteirizadas nas duas câmeras.
- O Mono do Unity faz contas de `float` com precisão diferente do .NET 8: um teste que comparava um
  valor truncado na casa da unidade passava fora e falhava dentro do editor (corrigido). Vale rodar
  os testes nos dois lugares.
- As telas da Etapa 3 passaram pelo mesmo simulador com um roteiro que clica nos botões pelo rótulo:
  carreira nova, compra de carro, oficina (peças, acerto, combustível, conserto), dinamômetro, corridas
  de carreira com vitória, derrota e largada queimada, carro quebrado e socorro, Corrida Rápida,
  desafio contra fantasma, opções, fechar e reabrir com o save, apagar o save. O roteiro roda em
  quatro formatos de tela (16:9, 4:3, 5:3 e celular comprido com entalhe) e acusa texto que não cabe
  na caixa. As capturas de `docs/previa` saem daí.
- No simulador o `JsonUtility` é imitado com `System.Text.Json`. Os tipos do save foram conferidos
  para usar só o que o `JsonUtility` grava (classes `[Serializable]`, campos públicos, listas e
  vetores simples). No editor, um save com carreira nova, opções e um carro do modo livre foi gravado
  e relido pelo `JsonUtility` de verdade, com os valores conferidos; um save cheio (garagem, peças,
  fantasmas) ainda não.
- O ramo do Input System novo de `RaceInput` e de `UiPointer` foi compilado contra um stub da API do
  pacote, não contra o pacote real.
- A arte é provisória (desenhada por código). O som também: é sintetizado por código (seção 16) e
  foi conferido por medição (níveis, emendas dos laços e espectro), **não por ouvido**. Os volumes de
  cada som estão expostos no componente `GameAudio` para ajustar ouvindo no editor. Não há música.
- A interface usa o IMGUI como pincel (seção 8.2) por não depender de prefab nem de arte. A fonte é a
  padrão do Unity. Não há campo de texto: o apelido do piloto é escolhido numa lista.
- O multiplayer roda contra o serviço local de exemplo: não há servidor, conta nem anti-trapaça.
- Os tempos dos carros originais são plausíveis, não uma reprodução de testes de revista.

## 16. Som e sensação (Etapa 4)

### 16.1 De onde vem o som

Quase todo som é sintetizado: a exceção são os motores com laços gerados (16.3). `SoundSynth` (núcleo, C# puro) gera cada som como um vetor de
amostras a 44,1 kHz, sempre igual (gerador de números próprio, com semente fixa), e o `GameAudio`
transforma o vetor em `AudioClip` na primeira vez em que o som é pedido.

| Grupo | Sons |
|-------|------|
| Menus (`Sfx`) | clique, confirmar, voltar, chave, "não deu" e caixa registradora |
| Corrida (`Sfx`) | feixe do alinhamento, âmbar, verde, queimada, troca de marcha, blow-off da turbina, largada, chegada, quebra do motor, paraquedas, batida, vitória e derrota |
| Quebras (`Sfx`, `SoundSynth.Breakdown.cs`) | um som para cada tipo de quebra (biela, pistão, junta, válvula, nitrometano, câmbio, semieixo, turbina, virabrequim, bloco, cabeçote), o "ôôô" da plateia e o fogo pegando |
| Laços (`SoundLoop`) | ambiente da oficina, ambiente da pista, cantada de pneu, vento, estouros do corte de giro, apito e sopro da turbina e a plateia (conversa e torcida) |
| Turbina (`SoundSynth.Turbo.cs`) | blow-off e flutter em três tamanhos (`CreateBlowOff`, `CreateTurboFlutter`), gerados por carro na largada |
| Laços das quebras | sintomas (batida, detonação, chiado, turbina, câmbio) e o que fica depois (fogo, vapor, peças soltas batendo) |
| Motor | `CreateEngineLoop(cilindros, rpm, carga)`: a soma dos pulsos de escape de cada cilindro, com número inteiro de ciclos para o laço fechar sem estalo |

Os testes garantem que todo efeito começa e termina em zero, que os laços não estalam na emenda, que
nada estoura o pico e que nenhum som fica só no subgrave (some em alto-falante de celular) nem vira
chiado.

### 16.2 Como o `GameAudio` toca

- **Motor**: cada carro tem três laços, sintetizados a 1.500, 3.500 e 7.000 rpm. `EngineSoundModel`
  decide, pelo giro, quanto de cada um se ouve (passagem de potência constante em escala logarítmica)
  e a afinação (giro de verdade ÷ giro do laço). O carro do jogador tem duas versões de cada laço, pé
  embaixo e pé fora, misturadas pelo acelerador. Corte de giro e two-step ligam os estouros do escape.
- **Adversário**: o volume cai com a distância entre os carros (`DistanceGain`) e o som vai para o lado
  de quem está na frente.
- **Pneus e vento**: a cantada segue a fumaça (`RaceLane.Smoke`); o vento, a velocidade.
- **Plateia**: duas camadas, conversa (`CrowdMurmur`, vozes falando sílabas curtas) e torcida
  (`CrowdCheer`, gritos, palmas e assobios), feitas de vozes sintetizadas (dente de serra passando por
  dois formantes de vogal). `CrowdSoundModel` dá o volume de cada uma pelo ritual do carro do jogador:
  agitada no burnout, vai se calando enquanto ele alinha no pinheirinho (rolando, Pre-Stage, Stage),
  quase muda nas amarelas, explode no verde, grita na chegada e volta a conversar com o resultado na
  tela. Sobe rápido e desce devagar. Segue o controle de som ambiente. Os dois laços são gerados nos
  menus, um por quadro, para a largada não engasgar.
- **Nitro** (`NitroSoundModel`, sons em `SoundSynth.Nitro.cs`): carro com kit purga uma vez por
  puxada ao chegar ao alinhamento (`Sfx.NitroPurge`, `PurgeDue`: Pre-Stage ou Stage, ainda sem largar;
  rearma no burnout), com a mesma regra e a mesma duração do esguicho desenhado (jato de 0,22 s, "psst" curto e seco). Na puxada,
  quando `RunState.nitroCv` abre, estalam os solenoides (`Sfx.NitroOn`); enquanto aberto, o motor sobe
  de volume (até +2,3 dB) com timbre de pé embaixo e o sopro do gás (`SoundLoop.NitroFlow`) fica por
  baixo dele; ao fechar (troca sem engate rápido, tirar o pé, chegada) o sopro corta em ~40 ms e estala
  `Sfx.NitroOff`. A dose conta em relação ao motor aspirado (`naReferencePowerCv`). Vale para os dois
  carros e para o dinamômetro (`SetDyno(..., nitro01)`). Os sons foram montados pela física (jato de gás
  por bico pequeno, êmbolo do solenoide), sem gravação real para comparar.
- **Turbina** (`TurboSoundModel`, sons em `SoundSynth.Turbo.cs`; opção B com o "Flutter 2", escolhida
  pelo usuário em 2026-12-22): o som segue a rotação do eixo, não só a pressão. A velocidade da ponta
  da roda vem do trabalho de compressão (razão de pressão) e da vazão (giro × razão de pressão ×
  motor aspirado ÷ tamanho da turbina): com a mesma pressão, mais giro apita mais agudo. O tamanho da
  roda sai de `turboFlowCapCv` (300 cv ≈ 35 mm, 1.500 cv ≈ 78 mm): roda grande apita mais grave e sopra
  mais. O eixo tem inércia (sobe em ~0,12 s; ao tirar o pé desce em 0,45 s sem válvula, 0,8 s com a de
  fábrica e 1,1 s com blow-off montada, mais com roda grande). Dois laços tocam juntos: o apito da roda
  (`SoundLoop.TurboWhistle`, gerado a 3 kHz e afinado pelo eixo) e o sopro do ar no compressor
  (`SoundLoop.TurboWhoosh`). Quanto mais pressão, mais alto (até +3 dB a 2 bar). Ao tirar o pé com mais de
  0,3 bar (pé caindo de acima de 0,8 para abaixo de 0,3, ou a troca sem engate rápido): com válvula
  (`blowOffRetention` acima do piso `NoBlowOffRetention`: a de fábrica ou uma blow-off) toca o "psssh"
  da blow-off; sem válvula, o flutter (surge do compressor: golpes de ar de 8 para 4,5 por segundo com
  o apito picotado descendo), 3 a 4 dB acima do motor, e os laços abafam enquanto ele toca. O tamanho
  dos dois (duração e volume) segue a pressão no instante. Vale para os dois carros e para o dinamômetro.
  Montado por medições publicadas de ruído de turbina (o YouTube não abre deste ambiente), sem
  gravação real para comparar.
- **Quebras**: o som do instante é o do tipo de quebra, a plateia reage 0,3 s depois e cada carro tem
  quatro fontes a mais (sintoma, fogo, vapor, peças soltas) guiadas por `BreakdownEffects` (seção 5.5).
  Os sons das quebras são gerados nos menus, um por quadro, depois dos da plateia.
- **Acontecimentos**: `GameAudio` escuta `DragRaceManager.RaceEventRaised` (alinhou, verde, queimou,
  largou, trocou, cruzou, quebrou, paraquedas, passou da área de escape) e acompanha as lâmpadas
  âmbar do pinheirinho. Ao pular para o resultado (`DragRaceManager.Skipping`) esses sons não tocam.
- **Menus**: `Ui` avisa cada clique por `Ui.Sound`; aviso vermelho toca "não deu" e aviso verde, a
  caixa registradora.
- **Volume**: toda fonte multiplica o seu volume por `GameAudio.SfxGain` ou `GameAudio.AmbienceGain`.
  São os dois controles de **Opções > Som**, gravados em `GameSettings.sfxVolume` e
  `ambienceVolume`. Na pausa os sons da pista calam; com o resultado na tela, baixam.
- Para o jogo não engasgar, no máximo um laço de motor é sintetizado por quadro.

Para trocar mais sons por arquivos, o lugar é `GameAudio.GetClip`/`GetEngineClip`; um
`AudioMixer` com as mesmas duas vias substitui os dois multiplicadores.

### 16.3 Motores com laços gerados

Um carro pode ter os seus 6 laços de motor (3 faixas × pé embaixo/pé fora) gerados fora do jogo,
com o [enginesound](https://github.com/DasEtwas/enginesound) (scripts em `Tools/EngineAudio`). Ficam em
`Assets/_RachaBrasil/Resources/Audio/Motores/<id do carro>/<variante>/b0_carga.bytes` (WAV PCM de 16 bits
renomeado para `.bytes`, lido como `TextAsset` e virado em `AudioClip` pelo mesmo caminho dos sons
sintetizados: sem compressão, o laço fecha sem falha também no WebGL).

- **Variantes**: `original` com o motor de fábrica e `esportivo` com cabeçote, injeção ou turbina
  acima da peça de fábrica (`RecordedEngineSound.VariantOf`). Miolo, câmbio, suspensão e pneus não
  mudam o ronco.
- O laço tem um número inteiro de ciclos do motor, e a rotação em que foi gerado sai do tamanho dele
  (`RecordedEngineSound.LoopRpm`); por isso o `EngineSoundModel` mistura e afina igual ao sintetizado.
- Carro sem laços (ou com arquivo faltando) continua com o som sintetizado.
- Hoje têm laços gerados o Fusqueta 1600, o Chevettão Tubarão, o Opalão 4100, o Mavericão V8, o Dodjão Charger, o Golzera Quadrado AP, o Uninho Bota, o Kadettão GSi, o Civiczão VTi (com o comando de alta do VTEC no laço de 7000 rpm) e o Lancerão Evo (escape abafado pela turbina; o assobio dela e a válvula de alívio continuam sintetizados à parte).

### 16.3 Sensação (`GameFeel`)

Regra: toda mudança que o jogador provoca ou sofre tem uma resposta visível e uma audível na hora.

| Momento | Resposta | Ajuste em `GameFeel` |
|---------|----------|----------------------|
| Troca de marcha | o número da marcha salta para 1,25× e assenta em 0,15 s; som de troca (e o alívio da turbina, blow-off ou flutter, se o piloto tira o pé com pressão) | `gearPopScale`, `gearPopSeconds` |
| Verde / queimada | clarão verde ou vermelho de 0,1 s e o som do pinheirinho | `greenFlashAlpha`, `redLightFlashAlpha`, `flashSeconds` |
| Resultado | clarão na cor do resultado, manchete que cresce de 0 a 1 em 0,35 s passando um pouco do ponto, tempo e velocidade contando de zero, vinheta de vitória ou derrota | `resultFlashAlpha`, `bannerSeconds`, `countSeconds` |
| Dinheiro | o saldo do cabeçalho e o saldo da corrida contam até o valor novo | `moneyCountSeconds` |

As curvas (`OutCubic`, `OutBack`, `OutElastic`) estão em `Ease`; as animações usam o relógio que não
para na pausa.
