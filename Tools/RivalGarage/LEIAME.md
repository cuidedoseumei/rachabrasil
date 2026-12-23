# Garagem dos adversários

Gera `Assets/_RachaBrasil/Scripts/Core/Career/RivalGarageData.cs`: os carros prontos (peças sob medida
escolhidas e largada acertada) de cada modelo, preparação e classe em cada pista da carreira, com o
tempo previsto de cada um. É de onde a procura do adversário (`RivalMatcher`) tira o carro, sem montar
nem acertar nada na hora.

## Gerar

Na raiz do repositório:

```bash
dotnet run -c Release --project Tools/RivalGarage
```

Leva de 15 a 30 minutos (um processo por núcleo; uns 14 mil carros montados e acertados, 23 minutos em
4 núcleos). O arquivo só é trocado se todos os processos terminarem bem. Gerar duas vezes sem mudar nada
dá o mesmo arquivo.

## Conferir se envelheceu

```bash
dotnet run -c Release --project Tools/RivalGarage -- conferir
```

Remonta cada carro da tabela e compara a puxada de agora com o tempo guardado (uns 10 segundos).
Sai com erro se a tabela envelheceu. O teste `RivalGarageTests.TheReadyCars_StillRebuild_AndRunCloseToTheStoredTime`
faz a mesma conferência por amostra em `dotnet test Tools/CoreTests`.

## Quando gerar de novo

A tabela não é a verdade: o tempo guardado serve para escolher o carro, e o tempo que vale é o da puxada
que a procura confere na hora, com a física de agora. Por isso mexer na física, nas peças ou nas
preparações não quebra o jogo com a tabela velha; ele só escolhe um pouco pior. Gere de novo quando:

- o teste ou o `conferir` reclamar (mais de 10% dos carros a mais de 3% do tempo guardado, ou mais de 5%
  que não remontam ou não servem mais);
- entrar carro, pista ou etapa nova na carreira (sem a pista na tabela, a procura monta os carros na
  hora, que é o caminho lento);
- antes de um build de lançamento.

## O que entra

- Para cada pista e distância das etapas da carreira: classe Livre para todos os carros e, nas pistas
  tratadas, as classes Aspirado, Turbo C, Turbo B e Turbo A (só o carro que fica na categoria da classe).
  O carro é o de `BuildPresets.StartCreate` com o acerto grosso, o mesmo que a procura montaria.
- O carro do teto de cada modelo em cada pista (`RivalMatcher.CarCeilingTime`): a preparação pronta mais
  forte que completa a puxada, com o acerto fino que o jogador recebe.
- Os carros do meio de cada tração (o original e o bólido típicos), de onde sai o ritmo da etapa.

O formato de cada linha está em `RivalGarage.cs` (só o que o carro pronto tem de diferente do pacote da
preparação: peças trocadas, combustível e acerto).
