# Racha Brasil

Jogo de **arrancada brasileira** (201 m e 402 m) em **Unity (C#)** com **Pixel Art 2D**, para PC, Android e iOS.
Controles simples (toque e teclado), mecânica de pista de verdade: burnout, pinheirinho, two-step, troca manual,
paraquedas, preparação de motor e peça que quebra quando o acerto está errado.

> Todos os nomes de carros, marcas e produtos são paródias fictícias.

## Estado do projeto

| Etapa | Conteúdo | Estado |
|-------|----------|--------|
| **1** | Arquitetura, modelos de dados (carros, peças, pistas, combustíveis, categorias) e motor de física/penalidades | **Entregue** |
| **2** | Controlador da corrida (`DragRaceManager`), pinheirinho, burnout, câmeras lateral/traseira (`CameraManager`), cena de demonstração jogável | **Entregue** |
| 3 | UI, oficina (`TuningManager`), dinamômetro, carreira, save e a aba Multiplayer (`INetworkRaceService`) | A fazer |

A documentação completa (pastas, scripts, fórmulas e números de balanceamento) está em
[`docs/ARQUITETURA.md`](docs/ARQUITETURA.md).

## Abrindo no Unity

O projeto Unity é **a pasta raiz deste repositório** (a que contém `Assets/` e `ProjectSettings/`).
Versão do editor: **Unity 6.6 (6000.6.12f1)**.

1. No Unity Hub: **Adicionar > Adicionar projeto do disco** e escolha a pasta `rachabrasil`
   (a raiz do repositório, não uma subpasta).
2. Abra o projeto. Na primeira vez o Unity cria `Packages/`, o resto de `ProjectSettings/` e os
   arquivos `.meta`. Faça o commit e o push desses arquivos.

Não crie um projeto novo dentro da pasta do repositório: os scripts do jogo ficariam fora dele.

## Conferindo a Etapa 1 no editor

1. **Console** (`Window > General > Console`): não pode haver nenhum erro vermelho de compilação.
2. Menu **Racha Brasil > Gerar Banco de Dados Inicial**: o Console mostra
   `Banco de dados gerado: 17 carros, 24 peças, 7 pistas` e aparecem os assets em
   `Assets/_RachaBrasil/Data/` e `Assets/_RachaBrasil/Resources/GameDatabase`.
3. Menu **Racha Brasil > Validar Banco de Dados**: o Console mostra `Banco de dados OK`.
4. Menu **Racha Brasil > Relatório de Balanceamento (Console)**: lista potência e tempos dos 17 carros.
5. **Window > General > Test Runner > EditMode > Run All**: os 67 testes ficam verdes
   (45 da Etapa 1 + 22 da corrida).

Sem gerar os assets o jogo também funciona: `GameDatabase.LoadOrCreateDefault()` monta o catálogo
inicial em memória.

## Jogando a Etapa 2 (cena de demonstração)

1. Menu **Racha Brasil > Criar Cena de Corrida (Demo)**. Ele cria e abre
   `Assets/_RachaBrasil/Scenes/CorridaDemo.unity` com um único objeto, `Corrida (Demo)`.
2. Aperte **Play**. Pista, carros, câmeras, pinheirinho e HUD são montados por código; não há prefab
   nem sprite para importar (a arte é pixel art provisória desenhada em tempo de execução).
3. No objeto `Corrida (Demo)` (componente `RaceDemoBootstrap`) dá para escolher no Inspector o carro,
   o adversário, a pista, a distância, a preparação e a câmera inicial.

Prévia das duas câmeras (imagens geradas fora do Unity, rodando o mesmo código de cena em um
simulador; no editor a fonte do HUD e a filtragem podem mudar um pouco):

| Burnout, câmera lateral | Pinheirinho, câmera lateral |
|---|---|
| ![Burnout](docs/previa/1_burnout_lateral.png) | ![Pinheirinho](docs/previa/2_pinheirinho_lateral.png) |
| **Puxada, câmera traseira (No Prep)** | **Resultado** |
| ![Puxada](docs/previa/3_puxada_traseira.png) | ![Resultado](docs/previa/4_resultado.png) |

A corrida tem quatro fases, e a caixa no alto da tela diz o que fazer em cada uma:

| Fase | O que fazer | Teclado | Toque |
|------|-------------|---------|-------|
| 1 · Burnout | Segure o acelerador até a barra do pneu entrar na **Zona Ideal** (verde) e vá alinhar. Frio perde tração; passado gasta pneu. | `W` ou `↑` acelera · `Enter` alinha | ACELERA · ALINHAR |
| 2 · Pinheirinho | O carro rola até o Pre-Stage. **Segure** o freio/embreagem para acender o Stage, suba o giro e **solte no verde**. | `Espaço` segura e solta · `W` giro · `T` two-step | FREIO · ACELERA · 2-STEP |
| 3 · Puxada | Troque de marcha quando a luz de troca acender. Se patinar, alivie o pé. | `E`, `→` ou `Shift` troca | TROCA |
| 4 · Frenagem | Freie depois da linha. Se o aviso aparecer, abra o paraquedas. | `Espaço` freia · `P` paraquedas | FREIO · PARAQUEDAS |

Outros comandos: `C` ou `Tab` (botão CAM) troca a câmera lateral / traseira a qualquer momento; `Enter`
(botão PULAR) vai direto para o resultado depois que você parou; `R` corre de novo. No toque, o mouse
também vale como dedo, então dá para testar os botões no editor.

Atalhos só da demonstração: `B` carro · `G` preparação (original, turbo de rua, bólido) · `V` adversário ·
`N` pista · `M` 201/402 m · `K` câmbio automático · `O` puxada solo.

O que conferir:

- Queimar a largada no Velopark desclassifica; na Reta 011 (largada na lanterna) vale quem chega na frente.
- Carro de tração integral só entra nas pistas No Prep; em pista oficial a tela mostra o motivo.
- Com o bólido no Aeroporto Abandonado (402 m) o paraquedas é obrigatório.
- Alinhado, o pedal é progressivo: segurar `W` sobe o giro aos poucos e soltar desce. O painel mostra
  o giro bom para largar ("Largar a ~N rpm") quando o carro não tem two-step.

## Testando e balanceando sem abrir o Unity

O núcleo (`Assets/_RachaBrasil/Scripts/Core`) não depende de cena nem de MonoBehaviour, então compila e roda
no terminal com o .NET SDK 8:

```bash
dotnet test Tools/CoreTests
```

```bash
dotnet run --project Tools/BalanceSim
```

`BalanceSim` aceita os comandos `scen` (cenários de peças erradas, combustíveis, pistas), `stockwarn`
(avisos da oficina para os carros originais), `floor` (pé no fundo x dosando) e `trace <id_do_carro>`
(telemetria passo a passo). Exemplo: `dotnet run --project Tools/BalanceSim -- trace opalao_4100`.

## Exemplo de uso do motor de física

```csharp
GameDatabase db = GameDatabase.LoadOrCreateDefault();
CarBuild carro = CarBuild.CreateStock(db.GetCar("golzera_quadrado_ap"), db);
carro.Install(db.GetPart("injecao_programavel"));
carro.Install(db.GetPart("turbina_media"));
carro.fuel = FuelType.Etanol;
carro.tune.boostBar = 1.4f;

TrackData pista = db.GetTrack("velopark");
PerformanceSummary resumo = CarPhysicsCalculator.Evaluate(carro, pista, RaceDistance.M201);

// resumo.dyno            -> curva de potência (cv) e torque (kgfm) do dinamômetro
// resumo.predictedRun    -> 60 pés, tempo e velocidade final previstos
// resumo.breakdown       -> chance de quebra por causa (biela, junta, detonação, câmbio...)
// resumo.warnings        -> avisos da oficina ("miolo original não aguenta 1,4 bar", etc.)
```
