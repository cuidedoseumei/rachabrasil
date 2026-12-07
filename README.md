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

1. Instale o **Unity 2022.3 LTS** (ou Unity 6) com os módulos Android e iOS.
2. No Unity Hub: **Add > Add project from disk** e escolha a pasta deste repositório.
   Na primeira abertura o Unity cria `Packages/`, `ProjectSettings/` e os arquivos `.meta` —
   faça o commit deles.
3. Confirme no **Package Manager** que o pacote **Test Framework** está instalado (vem por padrão).
4. Menu **Racha Brasil > Gerar Banco de Dados Inicial**: cria um asset editável por carro, peça e pista em
   `Assets/_RachaBrasil/Data/` e o `GameDatabase` em `Assets/_RachaBrasil/Resources/`.
5. **Window > General > Test Runner > EditMode > Run All** roda os testes de física e de regras.

Sem gerar os assets o jogo também funciona: `GameDatabase.LoadOrCreateDefault()` monta o catálogo inicial em memória.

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
