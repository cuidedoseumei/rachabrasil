# Racha Brasil — Arquitetura (Etapas 1 e 2)

Este documento descreve a organização do projeto Unity, os modelos de dados, o motor de física e
penalidades (Etapa 1) e a corrida com suas câmeras (Etapa 2). O que está marcado com *(Etapa 3)* ainda
não existe: é o lugar reservado para o que vem depois.

## 1. Princípios

1. **Núcleo sem Unity "vivo".** Toda a regra de jogo (dados, oficina, física, quebra) fica em
   `Scripts/Core`, sem MonoBehaviour, sem cena e sem `Time.deltaTime`. A corrida, as câmeras e a UI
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
│  │  │  ├─ Tuning/                    (Etapa 3) TuningManager (compra, instalação, acerto)
│  │  │  ├─ Career/                    (Etapa 3) CareerManager, EconomyRules, eventos
│  │  │  ├─ Save/                      (Etapa 3) SaveData, SaveSystem (JSON por IDs)
│  │  │  └─ Network/                   (Etapa 3) INetworkRaceService, GhostRun, serviço offline de exemplo
│  │  ├─ Game/                         RachaBrasil.Game.asmdef → Core (+ Input System, se instalado)
│  │  │  ├─ Race/                      DragRaceManager, RaceDemoBootstrap
│  │  │  ├─ Cameras/                   CameraManager, SideViewRig, RearViewRig (pseudo-3D), fumaça, pinheirinho
│  │  │  ├─ Input/                     RaceInput (toque + teclado)
│  │  │  ├─ UI/                        RaceHud (HUD da corrida; o resto da UI é da Etapa 3)
│  │  │  └─ Art/                       PixelCanvas, PlaceholderArt (pixel art provisória por código)
│  │  └─ Editor/                       RachaBrasil.Editor.asmdef (só no editor)
│  ├─ Data/                            assets gerados: Cars/, Parts/, Tracks/
│  ├─ Resources/                       GameDatabase.asset (gerado)
│  ├─ Scenes/                          CorridaDemo.unity (gerada pelo menu Racha Brasil)
│  ├─ Art/  Audio/  Prefabs/           (arte e som definitivos)
│  └─ Tests/EditMode/                  RachaBrasil.Tests.EditMode.asmdef
├─ Tools/
│  ├─ BalanceSim/                      simulador de balanceamento no terminal
│  └─ CoreTests/                       roda os testes EditMode com `dotnet test`
└─ docs/ARQUITETURA.md
```

`Tools/` fica fora de `Assets/`, então o Unity ignora. Os dois projetos compilam os **mesmos arquivos**
de `Scripts/Core` e `Tests/EditMode` (não há cópia), usando um stub mínimo de `UnityEngine`
(`Tools/BalanceSim/UnityStubs.cs`).

## 3. Scripts

### 3.1 Dados — `Scripts/Core/Data` (namespace `RachaBrasil.Data`)

| Arquivo | Responsabilidade |
|---------|------------------|
| `GameEnums.cs` | `DrivetrainType`, `PartSlot` (7 slots), `TireType`, `RaceCategory`, `RaceDistance`, `FailureType`, `GameMode`... e os rótulos em pt-BR (`ToLabel()`). |
| `CarData.cs` | ScriptableObject do carro de fábrica: `EngineSpec` (curva base, corte, limites do miolo original), `GearboxSpec` (relações, capacidade de torque), `ChassisSpec` (tração, peso, distribuição, entre-eixos, CG, Cx, área frontal, pneu). |
| `PartData.cs` | ScriptableObject de peça. Uma classe para os 7 slots (Miolo, Cabeçote, Turbina, Injeção, Câmbio, Suspensão, Pneus); cada slot usa o seu bloco de campos. Preço por carro e custo de reparo. |
| `TrackData.cs` | ScriptableObject de pista: aderência, tratamento, irregularidade, altitude, temperatura, distâncias, área de escape, se exige categoria, se queimar largada desclassifica, velocidade que obriga paraquedas, inscrição e prêmio. |
| `FuelType.cs` | Enum + tabela fixa `FuelDatabase` dos 4 combustíveis. |
| `CategoryRules.cs` | Regras de DA/TA/DTR/TTR/DTS/TTS/Livre: classificar e validar inscrição. |
| `GameDatabase.cs` | Registro central (listas + busca por ID). O save guarda só IDs. |
| `StarterCatalog.cs` | Catálogo inicial em código: 17 carros, 24 peças, 7 pistas. |

### 3.2 Garagem — `Scripts/Core/Garage` (namespace `RachaBrasil.Garage`)

| Arquivo | Responsabilidade |
|---------|------------------|
| `CarBuild.cs` | O carro **do jogador**: carro base + peça instalada por slot com durabilidade (0–1) + combustível + acerto. Instalar/remover peça, aplicar desgaste e quebra, custo e execução de reparo, clonar (para "testar antes de comprar"). |
| `TuneSetup.cs` | Acerto fino (Nível 2): pressão de turbo, corte de giro, two-step, ponto, relações, diferencial, calibragem. `TuningRules` diz o que cada peça libera e os limites (`GetLimits`, `ClampTune`). |

### 3.3 Física — `Scripts/Core/Physics` (namespace `RachaBrasil.Physics`)

`CarPhysicsCalculator` é uma classe estática, sem estado, dividida em arquivos por assunto:

| Arquivo | Conteúdo |
|---------|----------|
| `CarPhysicsCalculator.cs` | `BuildSpec` (montagem → números), curva de torque, combustível, ponto, detonação, turbo (pressão em regime e lag), `ComputeDyno`, pontos de troca. |
| `CarPhysicsCalculator.Traction.cs` | Atrito do pneu, temperatura (burnout), transferência de peso, limite de tração, frenagem e paraquedas. |
| `CarPhysicsCalculator.Simulation.cs` | `CreateRunState` + `Step` (um passo da puxada, usado em tempo real), piloto automático, `SimulateRun` (puxada inteira: IA, previsão, fantasma). |
| `CarPhysicsCalculator.Reliability.cs` | Risco de quebra por causa, sorteio determinístico, `EstimateBreakdown`, `ComputeWear`. |
| `CarPhysicsCalculator.Diagnostics.cs` | `Diagnose` (avisos da oficina em pt-BR) e `Evaluate` (resumo completo para a UI). |
| `PhysicsTypes.cs` | `VehicleSpec`, `DriverInput`, `RunState`, `RunResult`, `DynoResult`, `BreakdownReport`, `WearReport`, `BuildWarning`, `PerformanceSummary`, `DriverProfile`, `RunOptions`. |
| `PhysicsConstants.cs` | Todos os números de balanceamento em um só lugar. |

Fluxo:

```
CarBuild + TrackData ──BuildSpec──▶ VehicleSpec ──ComputeDyno──▶ DynoResult (cv e kgfm por rpm)
                                        │
        tempo real (Etapa 2)            ├─ CreateRunState ─▶ Step(spec, state, input, dt) a cada 1/120 s
        IA / previsão / fantasma        ├─ SimulateRun(spec, distância, piloto, opções) ─▶ RunResult
        oficina (Etapa 3)               ├─ EstimateBreakdown ─▶ chance de quebra por causa
        fim da puxada (carreira)        └─ ComputeWear(spec, run) ─▶ CarBuild.ApplyWear(...)

CarBuild + TrackData + distância ──Evaluate──▶ PerformanceSummary (dyno + previsão + riscos + avisos)
```

Quem usa isso:

- **`DragRaceSession` (Etapa 2, seção 6)** mantém um `RunState` por pista e chama `Step` a cada 1/120 s
  com o `DriverInput` montado a partir dos comandos do jogador. O burnout usa `UpdateBurnoutTemp`; a
  temperatura do pneu na largada entra no atrito. O adversário usa `ComputeAutoInput`.
- **`CameraManager` (Etapa 2, seção 7)** só lê o estado: posição, velocidade, patinação (fumaça),
  aceleração e `frontLifting` (squat/empinada), `parachuteDeployed`, giro, pressão e marcha.
- **`TuningManager` e Dinamômetro (Etapa 3)** trabalham sobre um `CarBuild.Clone()`, chamam `Evaluate` e
  mostram `dyno`, `predictedRun`, `breakdown` e `warnings` antes de o jogador gastar dinheiro.
- **`INetworkRaceService` (Etapa 3)** troca `CarBuild` (IDs + acerto), semente e a lista de entradas;
  quem recebe refaz a puxada com `Step`. Para validar entre aparelhos diferentes use tolerância no
  tempo (ponto flutuante não é idêntico bit a bit entre processadores).

### 3.4 Corrida — `Scripts/Core/Race` (namespace `RachaBrasil.Race`)

As regras da corrida, sem cena e sem MonoBehaviour (seção 6).

| Arquivo | Responsabilidade |
|---------|------------------|
| `RaceTypes.cs` | `RacePhase`, `TreeMode`, `LaneStage`, `LaneFoul`, `RaceEvent`, `PlayerCommand` (o que o jogador aperta em um passo), `RaceSetup` (tudo que define a corrida, com `Validate`), `LaneResult`, `RaceResult`, `RaceConstants` (números do ritual). |
| `ChristmasTree.cs` | O pinheirinho: luzes de Pre-Stage/Stage por pista, âmbares, verde e vermelho; contagem Completa, Pro e largada na Lanterna. |
| `RaceLane.cs` | Um carro na corrida: montagem, `VehicleSpec`, `RunState`, etapa do ritual, temperatura do pneu e as leituras para a tela (posição, giro, marcha, fumaça, luz de troca). |
| `DragRaceSession.cs` | A máquina de estados: `Tick(PlayerCommand)` anda um passo fixo; `PhaseChanged` e `EventRaised` avisam a tela; IA do adversário; faltas; vencedor; `Result`. |

### 3.5 Camada Unity — `Scripts/Game` (namespace `RachaBrasil.Game`)

Tudo aqui é apresentação: lê o núcleo e desenha. Os objetos de cena são criados por código.

| Arquivo | Responsabilidade |
|---------|------------------|
| `Race/DragRaceManager.cs` | MonoBehaviour que possui a `DragRaceSession`: acumula o tempo do quadro, anda em passos fixos, entrega os comandos do `RaceInput`, repassa os eventos (`RaceStarted`, `PhaseChanged`, `RaceEventRaised`, `RaceFinished`) e interpola a posição para o desenho. |
| `Race/RaceDemoBootstrap.cs` | Monta uma Corrida Rápida jogável sem menus (carro, preparação, adversário, pista) e os atalhos de teste. A Etapa 3 troca este script pelo fluxo de menus. |
| `Input/RaceInput.cs` | Teclado e toque em uma leitura só (`RaceInputFrame`). Funciona com o Input System novo ou com o Input Manager antigo, conforme o projeto. `RaceTouchLayout` define as áreas dos botões. |
| `Cameras/CameraManager.cs` | Alterna as duas câmeras em tempo real, calcula os efeitos comuns (giro das rodas, squat, empinada, tremor, chama, fumaça) e desenha só a câmera ativa. |
| `Cameras/SideViewRig.cs` | Câmera lateral: os dois carros lado a lado, paralaxe, fumaça, pinheirinho, placas, linha de chegada. |
| `Cameras/RearViewRig.cs` + `RearRoadRenderer.cs` | Câmera traseira pseudo-3D: a pista é desenhada pixel a pixel em perspectiva e os sprites são projetados sobre ela. |
| `Cameras/RaceVisuals.cs` | `LaneVisual` (estado visual de um carro), `SmokeSystem`, `TreeView` (o pinheirinho na cena). |
| `Cameras/TrackLayout.cs` | Medidas da pista em metros (raias, muro, pinheirinho, caixa d'água do burnout). |
| `UI/RaceHud.cs` | HUD da corrida: instrução da fase, barra do pneu, conta-giros com luz de troca, turbo, pinheirinho, botões de toque, avisos e painel de resultado. |
| `Art/PixelCanvas.cs`, `Art/PlaceholderArt.cs` | Desenho de pixel art por código (carros por tipo de carroceria e cor, rodas, pista, arquibancada, fumaça, paraquedas). Cada `CarData` aceita sprites prontos que substituem o provisório. |

### 3.6 Editor e testes

| Arquivo | Responsabilidade |
|---------|------------------|
| `Scripts/Editor/DatabaseGenerator.cs` | Menu **Racha Brasil**: gerar os assets do catálogo, validar o banco, relatório de balanceamento no Console. Regerar mantém os GUIDs. |
| `Scripts/Editor/RaceSceneBuilder.cs` | Menu **Racha Brasil > Criar Cena de Corrida (Demo)**: cria a cena jogável da Etapa 2. |
| `Tests/EditMode/CarPhysicsCalculatorTests.cs` | 34 testes do motor de física: uma garantia de design por teste. |
| `Tests/EditMode/DataRulesTests.cs` | 11 testes de catálogo, categorias, acerto, preços. |
| `Tests/EditMode/DragRaceSessionTests.cs` | 22 testes da corrida: fases, pinheirinho, queimada, No Prep, paraquedas, área de escape, desgaste, determinismo. |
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
| Corsinha Wind | 1996 | dianteira | Milzinho 1.0 | 60 | 8,3 | 865 | 9.000 | 1 |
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

### 4.2 Peças (24) — Nível 1, hardware

| Slot | Opções | O que muda na física |
|------|--------|----------------------|
| **Miolo** | Original · Forjado · Forjado Pro | Torque que pistão/biela aguentam (1× / 2,2× / 4×), pressão segura (1× / 2,4× / 4×), giro seguro (+0 / +600 / +1200 rpm). |
| **Cabeçote/Comando** | Original · Comando Bravo · Trabalhado · Competição | Fluxo (+10% / +22% / +34%), desloca a faixa de potência para cima (+500 / +1000 / +1500 rpm), perde torque em baixa, sobe o giro seguro. |
| **Turbina** | Original (só carro turbo de fábrica) · Pequena · Média · Grande Roletada | Pressão máxima (1,6 / 2,4 / 3,6 bar), vazão máxima em cv (300 / 560 / 1150), fluxo de escape para encher (5000 / 8000 / 11500), tempo de resposta. |
| **Injeção** | Original · Programável "FuelTéqui FT-300" · Programável Pro | Libera pressão, ponto, corte e two-step; vazão dos bicos (≈135% da potência original / 520 cv / 2600 cv). |
| **Câmbio** | Original · Forjado · Engate Rápido | Torque que aguenta (1× / 2,6× / 4,5×), tempo de troca (original / 0,32 s / 0,09 s sem tirar o pé), libera editar relações. |
| **Suspensão** | Original · Rosca · Drag com Wheelie Bar | Uso da transferência de peso, o quanto copia pista irregular, barra anti-empinada. |
| **Pneus** | Rua · Radial · Radial Largo · Slick | Atrito base (rua = do carro / 1,50 / 1,50 / 2,30), dependência do tratamento da pista, largura, pressão ideal, janela de temperatura do burnout, perda ao patinar. |

Nível 2 (acerto fino, `TuneSetup`): pressão de turbo, corte de giro e two-step, ponto de ignição
(±10°), relações de marcha e diferencial, calibragem dos pneus. `TuningRules.GetLimits` informa o que
está liberado: sem injeção programável a pressão fica na mola da wastegate e não há two-step; sem
câmbio forjado as relações são as de fábrica.

### 4.3 Combustíveis

| Combustível | Potência | Margem contra detonação | Volume de combustível | Desgaste | Risco próprio por puxada | Exige |
|-------------|----------|-------------------------|-----------------------|----------|--------------------------|-------|
| Gasolina Premium | base | 4° | 1,0× | 1,0× | 0 | — |
| Etanol | +12% | 9° | 1,45× | 1,25× | 0 | — |
| Metanol | +25% | 14° | 2,2× | 2,2× | ≈ 1% | injeção programável e bicos de alta vazão |
| Nitrometano | +45% | 7° | 4,5× | 7,0× | ≈ 13% | injeção programável e bicos de altíssima vazão |

Em motor turbo o álcool ainda rende um pouco mais que o percentual base, porque resfria a carga
(expoente de pressão maior). Combustível é tabela fixa em código (`FuelDatabase`), não asset: são só 4
e as regras de categoria dependem deles.

### 4.4 Pistas (7)

| Pista | Aderência | Irregularidade | Altitude | Distâncias | Categoria | Queimar a largada |
|-------|-----------|----------------|----------|------------|-----------|-------------------|
| Velopark (Nova Santa Rita - RS) | 1,00 | 0,04 | 30 m | 201 e 402 | obrigatória | desclassifica |
| Autódromo de Curitiba (AIC) (Pinhais - PR) | 0,96 | 0,08 | 900 m | 201 e 402 | obrigatória | desclassifica |
| Interlagos (São Paulo - SP) | 0,90 | 0,12 | 760 m | 201 e 402 | obrigatória | desclassifica |
| ECPA Piracicaba (Piracicaba - SP) | 0,84 | 0,15 | 540 m | 201 e 402 | obrigatória | desclassifica |
| Autódromo de Londrina (Londrina - PR) | 0,82 | 0,16 | 580 m | 201 e 402 | obrigatória | desclassifica |
| Reta 011 (Zona Leste - SP) | 0,62 | 0,45 | 760 m | 201 | livre | vale o acordo |
| Aeroporto Abandonado (Interior - GO) | 0,66 | 0,35 | 800 m | 201 e 402 | livre | vale o acordo |

Nas pistas No Prep a categoria é livre e queimar a largada não desclassifica: "vale o acordo da puxada".
A Reta 011 só tem 201 m e área de escape curta. A altitude de Curitiba tira cerca de 9% de um motor
aspirado e só 3% de um turbo. Paraquedas obrigatório acima de 240 km/h em todas.

### 4.5 Categorias (`CategoryRules`)

| Categoria | Tração | Motor | Pneu | Nitrometano |
|-----------|--------|-------|------|-------------|
| DA — Dianteira Aspirado | dianteira | aspirado | qualquer | não |
| TA — Traseira Aspirado | traseira | aspirado | qualquer | não |
| DTR — Dianteira Turbo Radial | dianteira | turbo | rua ou radial | não |
| TTR — Traseira Turbo Radial | traseira | turbo | rua ou radial | não |
| DTS — Dianteira Turbo Slick | dianteira | turbo | qualquer | sim |
| TTS — Traseira Turbo Slick | traseira | turbo | qualquer | sim |
| Livre | — | — | — | sim |

- Pistas oficiais (`enforcesCategories`) só aceitam as 6 categorias e o carro precisa se enquadrar;
  `CanEnter` devolve o motivo em pt-BR quando recusa. Pistas No Prep aceitam qualquer coisa.
- `Classify` devolve a categoria natural do carro (a UI usa para sugerir a inscrição).
- **Tração integral não tem categoria oficial**: Lancerão Evo, Audizão RS-Três, Porschão Nove-Onze
  Turbo e Godzilla GT-Erre só correm nas pistas No Prep (categoria Livre). `Classify` devolve `Livre`
  para eles e `CanEnter` recusa qualquer pista oficial explicando o motivo.
- Carro com peça quebrada (durabilidade 0) não pode se inscrever em lugar nenhum.

### 4.6 Durabilidade

- Cada peça instalada tem **durabilidade de 1,0 (nova) a 0,0 (quebrada)**.
- A cada puxada da carreira: `ComputeWear` → `CarBuild.ApplyWear`. Corrida Rápida e Dinamômetro não
  aplicam o relatório, então nada gasta.
- Desgaste = desgaste base da peça × o que ela sofreu:

| Peça | Multiplicadores |
|------|-----------------|
| Miolo | combustível × esforço acima de 60% da capacidade × tempo detonando × tempo no corte |
| Cabeçote | √combustível × giro acima do seguro × tempo no corte |
| Turbina | √combustível × pressão acima de 70% do máximo da turbina |
| Injeção | combustível corrosivo (metanol, nitrometano) |
| Câmbio | esforço acima de 60% × número de trocas |
| Suspensão | pista irregular × empinada |
| Pneus | tempo patinando × burnout passado do ponto × pista No Prep |

- Peça gasta **rende menos e quebra mais**: capacidade × (0,70 + 0,30 × durabilidade) e risco ×
  (1 + 3 × (1 − durabilidade)²); motor gasto perde potência; pneu gasto perde até 25% de atrito.
  Abaixo de 35% a oficina avisa.
- Quebra zera a peça culpada e causa dano colateral (biela quebrada leva 35% do cabeçote e 20% da turbina).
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
| Cabeçote/comando | × fluxo, e a curva inteira desloca para cima em rpm |
| Atmosfera | pressão pela altitude (atmosfera padrão) × √(293 K / temperatura) |
| Combustível | × 1,00 / 1,12 / 1,25 / 1,45 |
| Turbo | × (pressão absoluta / pressão ambiente)^expoente do combustível × 0,94 (contrapressão) |
| Ponto | +0,6% por grau até +6°; −1,2% por grau de atraso |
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

Resultado medido (Corsinha 1.0, etanol, 1,2 bar, 201 m): turbina pequena enche a 4500 rpm, 129 cv,
10,39 s; média não enche, 108 cv, 11,91 s; grande roletada 68 cv, 12,68 s. As mesmas três turbinas no
Opalão 4.1 enchem a 1250 / 1750 / 2750 rpm e dão praticamente o mesmo tempo.

### 5.3 Aderência

```
μ = μ do pneu × aderência da pista ^ sensibilidade × (largura / 205 mm)^0,3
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

Tração traseira sem wheelie bar é limitada antes de usar 100% do peso (a frente levanta).

**Patinação.** O carro e o conjunto rodas+motor são dois corpos. Se a força pedida passa do limite, a
roda dispara (o giro sobe até o corte), o atrito cai para o cinético (`spinLoss` do pneu) e o carro
anda menos. Dosar o acelerador recupera. Medido no Golzera turbo de 256 cv com pneu de rua: 60 pés de
2,50 s dosando e 2,88 s com o pé no fundo (patinando 79% do tempo nas 3 primeiras marchas); com
radial 2,07 s; com slick 1,82 s.

### 5.4 Cronometragem

Como na pista: o relógio só dispara quando o pneu sai do feixe de Stage (rollout de 30 cm). São
registrados reação, 60 pés, 201 m, 402 m e velocidade final. Para decidir o vencedor usa-se o tempo
desde o verde (`finishTimeFromLaunch`), que inclui a reação.

### 5.5 Quebra

Cada causa gera um risco por segundo (λ). A chance na puxada é `P = 1 − e^(−∫λ dt)`.

| Causa | λ por segundo | Falha |
|-------|---------------|-------|
| Torque acima do miolo | 3,5 × max(0, torque/capacidade − 0,85)^2,62 | biela quebrada |
| Giro acima do seguro | 1,5 × (rpm/seguro − 1)² | válvula flutuou |
| Detonação | 0,006 × índice² × acelerador | pistão furado |
| Pressão acima da segura | 0,30 × (pressão/segura − 1)² | junta queimada |
| Combustível | risco próprio (metanol 0,0008; nitrometano 0,020) | motor explodiu |
| Torque acima do câmbio | 2,0 × max(0, torque × tranco/capacidade − 0,90)^2,6 | câmbio quebrado |

```
índice de detonação (graus) = ponto + tendência do motor − margem do combustível
                              + 4° por bar de turbo + 25° × mistura pobre
```

O "tranco" é a largada com pneu que gruda: até +35% de esforço no câmbio nos primeiros 0,6 s. Pneu
de rua patinando protege o câmbio; slick em pista tratada o destrói.

O sorteio é determinístico: a semente gera um limite para o motor e outro para o câmbio; quando o
risco acumulado passa do limite, a peça quebra naquele ponto da pista e a puxada vira DNF.
`EstimateBreakdown` devolve a mesma probabilidade sem sortear (é o que a oficina mostra). Em 2000
puxadas simuladas, a frequência de quebra bate com a estimativa (3,3% contra 3,3%).

Referência (Golzera AP turbo, etanol, 201 m):

| Pressão | Miolo original | Miolo forjado |
|---------|----------------|---------------|
| 0,6 bar — 154 cv | 0% | 0% |
| 1,0 bar — 188 cv | 0% | 0% |
| 1,4 bar — 223 cv | 3% | 0% |
| 1,8 bar — 256 cv | 35% | 0% |
| 2,2 bar — 290 cv | 74% | 0% |

### 5.6 "Peças erradas" — resumo do que acontece

| Erro do jogador | Mecanismo | Efeito medido |
|-----------------|-----------|---------------|
| Turbina grande em motor pequeno | fluxo de escape insuficiente | não enche; 2,3 s mais lento que a turbina pequena nos 201 m |
| Turbina pequena em motor grande com muita pressão | passa da vazão da turbina | perde potência em alta ("afogou") |
| Potência demais em miolo original | risco de biela e de junta | 35% de quebra a 1,8 bar; 74% a 2,2 bar |
| Gasolina com pressão e ponto | detonação | 69% de risco de furar pistão (1,4 bar, +4°) |
| Metanol com injeção original | faltam bicos | de 95 para 74 cv, mistura pobre |
| Potência demais em pneu de rua | patina nas 3 primeiras marchas | 60 pés 0,7 s piores que com slick |
| Slick em pista sem tratamento | slick depende 100% do tratamento | 60 pés de 1,59 s (Velopark) para 1,96 s (Reta 011) |
| Câmbio longo demais nos 201 m | não chega na faixa de potência | 0,5 s mais lento; aviso "Câmbio longo" |
| Torque de turbo em câmbio original com slick | tranco de largada | mais de 30% de quebra de câmbio |
| Corte de giro acima do seguro | flutuação de válvula | risco cresce com o quadrado do excesso |

Todos viram **avisos na oficina** (`Diagnose`), com o número e a sugestão de correção, por exemplo:
*"O motor faz 39,1 kgfm para um miolo dimensionado para 34,0 kgfm. Chance de quebrar biela/pistão:
16% por puxada. Monte pistões e bielas forjados ou baixe a pressão."*

### 5.7 Frenagem e paraquedas

Depois da linha, `Step` continua simulando com freio e paraquedas (Cx × área = 3,0 m², abre em 0,5 s).
`IsParachuteRequired` obriga o paraquedas quando a velocidade final passa do limite da pista ou quando,
só no freio, o carro não para em 85% da área de escape.

## 6. A corrida (Etapa 2)

### 6.1 Quem faz o quê

```
RaceInput ──RaceInputFrame──▶ DragRaceManager ──PlayerCommand, 120 vezes por segundo──▶ DragRaceSession
 (teclado/toque)               (MonoBehaviour)                                          (regras, núcleo)
                                     │ eventos                                               │ estado
                                     ▼                                                       ▼
                         RaceHud (avisos, resultado)              CameraManager ─▶ SideViewRig | RearViewRig
```

`DragRaceManager` não decide nada: junta o tempo do quadro, chama `Tick` quantas vezes couberem
(no máximo 16 por quadro, para um engasgo não virar câmera lenta infinita) e guarda os pulsos
(trocar, paraquedas, alinhar) até o próximo passo, para nenhum toque se perder. Como as regras estão
no núcleo, a mesma corrida roda no terminal e nos testes, e pode ser refeita a partir da semente.

### 6.2 As quatro fases

| Fase | `RacePhase` | O que acontece |
|------|-------------|----------------|
| 1 | `Burnout` | Carro na caixa d'água (12 m antes da linha). Acelerar esquenta o pneu; parado ele esfria. A barra tem a **Zona Ideal** do composto. Termina quando o jogador manda alinhar, ou sozinho em 15 s. |
| 2 | `Staging` → `Tree` | O carro rola sozinho até o **Pre-Stage**. Segurar o freio/embreagem avança até o **Stage**. Com os dois alinhados o pinheirinho arma, espera um tempo sorteado e conta. **Soltar** o freio/embreagem é largar. |
| 3 | `Running` | Acelerador e troca de marcha (manual ou automática). Conta-giros, luz de troca, turbo. |
| 4 | `Shutdown` | Depois da linha: freio e paraquedas até parar dentro da área de escape. |

Detalhes que valem a pena saber:

- **Burnout.** Abaixo da Zona Ideal o pneu larga com menos atrito (slick frio perde muito, pneu de rua
  quase nada). Acima, perde atrito e gasta mais pneu. O pneu esfria devagar enquanto o carro espera
  alinhado, então demorar no Stage tem custo.
- **Pedal antes da largada.** Alinhado, o botão de acelerar é progressivo: segurar sobe o pedal em
  cerca de 2 s e soltar desce. É o que permite escolher o giro de largada com um botão digital.
  Depois da largada o pedal é imediato. Largar com o giro no corte faz patinar; o painel sugere o
  giro (`FindBestLaunchRpm`) quando o carro não tem two-step.
- **Two-step.** Com injeção programável, o two-step segura o giro no valor do acerto com o pé no
  fundo e enche a turbina parado.
- **Tipos de largada (`TreeMode`).** Completo: três âmbares, um a cada 0,5 s, e o verde. Pro: os três
  âmbares juntos e o verde 0,4 s depois. Lanterna (No Prep): sem contagem, a luz acende entre 1,0 e
  3,5 s depois de os dois alinharem.
- **Reação.** Tempo do verde até o jogador soltar. Negativo = saiu antes do verde.
- **Adversário.** Usa o mesmo motor de física com um `DriverProfile` (habilidade de 0 a 1): reação,
  giro de largada, controle de patinação e ponto de troca. Em pista oficial ele queima a largada em
  4% das vezes.

### 6.3 Faltas e vencedor

| Regra | Pista oficial | No Prep |
|-------|---------------|---------|
| Queimar a largada | desclassifica na hora | **vale o acordo da puxada**: a corrida segue |
| Não completar (quebrou, não largou, parou no meio) | perde para quem completou | igual |
| Paraquedas obrigatório e não aberto | desclassifica | fica registrado, não muda o vencedor |
| Passar do fim da área de escape acima de 30 km/h | desclassifica | fica registrado, não muda o vencedor |
| Dois carros válidos | ganha quem cruza a linha primeiro (reação + tempo de pista) | igual |

- O "acordo da puxada" também pode dar metros de vantagem a um dos lados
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

## 7. Câmeras (Etapa 2)

Convenção de mundo: 1 unidade = 1 metro. A posição de um carro é a do bico; a raia do jogador fica
2 m para um lado do eixo da pista e a do adversário 2 m para o outro.

| | Lateral (`SideViewRig`) | Traseira (`RearViewRig`) |
|---|---|---|
| Projeção | ortográfica 2D, 24 pixels por metro | pseudo-3D desenhado em uma textura de 180 linhas e ampliado sem filtro |
| Mostra | os dois carros lado a lado, pinheirinho, placas de 100/201/402 m, chegada | o carro do jogador por trás, a pista em perspectiva, o adversário ao lado |
| Fundo | céu, prédios e arquibancada em paralaxe (camadas com velocidades diferentes) | muros, arquibancada ou árvores e o horizonte, com neblina de dia e farol à noite |
| Efeitos | rodas girando, squat/empinada em torno do eixo traseiro, fumaça do burnout, chama na troca, paraquedas | escala dinâmica (o campo de visão abre com aceleração e velocidade), carroceria que afunda a traseira, tremor, paraquedas abrindo |
| Enquadramento | abre o zoom para caber os dois carros; quando a diferença passa de ~20 m segue só o jogador | segue 3,4 m atrás e 1,15 m acima do carro do jogador |

- `CameraManager.Toggle()` (tecla `C`, botão CAM) troca na hora, em qualquer fase. As duas montagens
  existem ao mesmo tempo, em lugares separados do mundo; trocar é ligar uma câmera e desligar a outra,
  e só a ativa é atualizada.
- Os efeitos comuns são calculados uma vez em `LaneVisual` e as duas câmeras desenham o mesmo estado,
  então a troca não tem salto.
- Pistas No Prep são noturnas e sem arquibancada; as oficiais são de dia.
- A traseira é desenhada por software (um raio por pixel contra chão, muro e fundo). Em 180 linhas o
  custo é baixo, mas é o primeiro lugar a medir em celular antigo; a altura da textura é uma constante
  (`RearViewRig.ViewHeight`).

## 8. Números de referência (carros originais, 402 m)

Velopark, piloto ideal (larga no giro certo, dosa o acelerador e troca no ponto).

| Carro | 60 pés | 402 m | km/h |
|-------|--------|-------|------|
| Fusqueta 1600 | 2,70 | 20,02 | 106 |
| Chevettão Tubarão | 2,89 | 20,05 | 111 |
| Opalão 4100 | 2,64 | 16,86 | 133 |
| Mavericão V8 | 2,63 | 17,00 | 132 |
| Dodjão Charger | 2,64 | 16,82 | 134 |
| Golzera Quadrado AP | 2,58 | 17,27 | 128 |
| Voyageira GL | 2,70 | 18,45 | 121 |
| Uninho Bota | 2,63 | 17,69 | 126 |
| Kadettão GSi | 2,53 | 16,66 | 136 |
| Civiczão VTi | 2,61 | 16,11 | 143 |
| Golzera G4 | 2,52 | 17,10 | 130 |
| Corsinha Wind | 2,84 | 20,12 | 111 |
| Lancerão Evo | 1,89 | 13,34 | 168 |
| Bêeme M-Três | 2,03 | 12,05 | 195 |
| Audizão RS-Três | 1,72 | 12,09 | 184 |
| Porschão Nove-Onze Turbo | 1,54 | 10,36 | 215 |
| Godzilla GT-Erre | 1,66 | 11,34 | 201 |

Bólidos de exemplo (Velopark): Golzera AP dianteira slick a metanol, 690 cv — 6,06 s nos 201 m a
207 km/h; Opalão traseira slick a metanol, 957 cv — 5,19 s a 220 km/h; Godzilla a etanol, 1273 cv —
8,82 s nos 402 m a 253 km/h (paraquedas obrigatório).

## 9. Como adicionar conteúdo

- **Carro novo:** `Create > Racha Brasil > Carro`, preencha a ficha, adicione na lista `cars` do
  `GameDatabase` e rode **Racha Brasil > Validar Banco de Dados** (confere se o dinamômetro bate com
  a ficha). O ID nunca muda depois de publicado: o save depende dele.
- **Peça nova:** `Create > Racha Brasil > Peça`, escolha o slot e preencha só o bloco daquele slot.
- **Pista nova:** `Create > Racha Brasil > Pista`.
- **Arte de um carro:** preencha `sideSprite`, `wheelSprite` e `rearSprite` no `CarData`. Sem eles o
  jogo desenha o carro a partir de `bodyStyle` e `paintColor`.
- **Rebalancear:** altere `PhysicsConstants.cs` ou os assets, rode `dotnet test Tools/CoreTests` e
  `dotnet run --project Tools/BalanceSim -- scen`.

## 10. Limites conhecidos

- O código foi compilado e testado **fora do Unity**. O núcleo roda em .NET 8 com um stub mínimo de
  `UnityEngine`. A camada `Game` e os scripts de editor foram compilados contra as DLLs reais de
  `UnityEngine`/`UnityEditor` (versão 2021, a disponível fora do editor) e o código de cena foi
  executado em um simulador de `UnityEngine` feito para isso, com corridas roteirizadas nas duas
  câmeras. **Nada disso substitui abrir no Unity 6.6**: a conferência no editor segue o roteiro do
  `README.md`.
- O ramo do Input System novo de `RaceInput` foi compilado contra um stub da API do pacote, não
  contra o pacote real.
- A arte é provisória (desenhada por código) e não há som.
- O HUD da corrida usa IMGUI por ser o único que não depende de prefab; a Etapa 3 refaz a interface.
- Os tempos dos carros originais são plausíveis, não uma reprodução de testes de revista.
