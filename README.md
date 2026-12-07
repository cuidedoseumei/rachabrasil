# Racha Brasil

Jogo de **arrancada brasileira** (201 m e 402 m) em **Unity (C#)** com **Pixel Art 2D**, para PC, Android e iOS.
Controles simples (toque e teclado), mecânica de pista de verdade: burnout, pinheirinho, two-step, troca manual,
paraquedas, preparação de motor e peça que quebra quando o acerto está errado.

> Todos os nomes de carros, marcas e produtos são paródias fictícias.

## Estado do projeto

| Etapa | Conteúdo | Estado |
|-------|----------|--------|
| **1** | Arquitetura, modelos de dados (carros, peças, pistas, combustíveis, categorias) e motor de física/penalidades | **Entregue** |
| 2 | Controlador da corrida (`DragRaceManager`), pinheirinho, burnout, câmeras lateral/traseira (`CameraManager`) | A fazer |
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
5. **Window > General > Test Runner > EditMode > Run All**: os 45 testes ficam verdes.

Sem gerar os assets o jogo também funciona: `GameDatabase.LoadOrCreateDefault()` monta o catálogo
inicial em memória.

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
