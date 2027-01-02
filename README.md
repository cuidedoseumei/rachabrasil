# Racha Brasil

Jogo de **arrancada brasileira** (201 m e 402 m) em **Unity (C#)** com **Pixel Art 2D**, para PC, Android e iOS.
Controles simples (toque e teclado), mecânica de pista de verdade: burnout, pinheirinho, two-step, troca manual,
paraquedas, preparação de motor e peça que quebra quando o acerto está errado.

> Todos os nomes de carros, marcas e produtos são paródias fictícias.

## Estado do projeto

| Etapa | Conteúdo | Estado |
|-------|----------|--------|
| **1** | Arquitetura, modelos de dados (carros, peças, pistas, combustíveis, categorias) e motor de física/penalidades | **Entregue** |
| **2** | Controlador da corrida (`DragRaceManager`), pinheirinho, burnout, câmera lateral (`CameraManager`), cena de demonstração jogável | **Entregue** |
| **3** | Menus, oficina (`TuningManager`), dinamômetro, carreira, save e a aba Multiplayer (`INetworkRaceService`) | **Entregue** |
| **4** | Som sintetizado por código (`GameAudio`: motor, pneus, pinheirinho, menus, vitória), volumes nas Opções e animações de resposta (`GameFeel`) | **Entregue** |

O projeto já foi aberto no **Unity 6000.6.12f1** em modo batch (sem janela): compila sem erros nem
avisos, os 106 testes EditMode passam dentro do editor e o jogo roda em Play mode (menus, corrida e
som conferidos lendo o estado do jogo). **O que ainda falta é olhar e ouvir**: em modo batch o Unity
não desenha a interface, então as telas, o painel da corrida e o som ainda não foram vistos nem
ouvidos num editor com janela (seção 15 de `docs/ARQUITETURA.md`).

A documentação completa (pastas, scripts, fórmulas e números de balanceamento) está em
[`docs/ARQUITETURA.md`](docs/ARQUITETURA.md).

## Abrindo no Unity

O projeto Unity é **a pasta raiz deste repositório** (a que contém `Assets/` e `ProjectSettings/`).
Versão do editor: **Unity 6.6 (6000.6.12f1)**.

1. No Unity Hub: **Adicionar > Adicionar projeto do disco** e escolha a pasta `rachabrasil`
   (a raiz do repositório, não uma subpasta).
2. Abra o projeto. `Packages/`, `ProjectSettings/` e os arquivos `.meta` já estão no repositório
   (gerados pelo Unity 6000.6.12f1); a pasta `Library/` é recriada na primeira abertura.

Não crie um projeto novo dentro da pasta do repositório: os scripts do jogo ficariam fora dele.

## Conferindo a Etapa 1 no editor

1. **Console** (`Window > General > Console`): não pode haver nenhum erro vermelho de compilação.
2. Menu **Racha Brasil > Gerar Banco de Dados Inicial**: o Console mostra
   `Banco de dados gerado: 17 carros, 24 peças, 7 pistas` e aparecem os assets em
   `Assets/_RachaBrasil/Data/` e `Assets/_RachaBrasil/Resources/GameDatabase`.
3. Menu **Racha Brasil > Validar Banco de Dados**: o Console mostra `Banco de dados OK`.
4. Menu **Racha Brasil > Relatório de Balanceamento (Console)**: lista potência e tempos dos 17 carros.
5. **Window > General > Test Runner > EditMode > Run All**: os 106 testes ficam verdes
   (45 da Etapa 1, 22 da corrida, 27 de oficina, carreira, save e multiplayer e 12 de som).

Sem gerar os assets o jogo também funciona: `GameDatabase.LoadOrCreateDefault()` monta o catálogo
inicial em memória.

## Jogando o jogo completo (Etapa 3)

1. Abra `Assets/_RachaBrasil/Scenes/Jogo.unity` (já está no repositório e é a primeira cena do
   build). Ela tem um único objeto, `Racha Brasil` (componente `GameApp`). O menu
   **Racha Brasil > Criar Cena do Jogo** recria a cena se for preciso.
2. Aperte **Play**. Abre o menu principal; menus, pista, carros e HUD são montados por código.

| Menu principal | Garagem da carreira |
|---|---|
| ![Menu](docs/previa/5_menu.png) | ![Carreira](docs/previa/6_carreira.png) |
| **Provas (aposta e acordo na No Prep)** | **Oficina: peças** |
| ![Provas](docs/previa/7_provas.png) | ![Oficina](docs/previa/8_oficina_pecas.png) |
| **Oficina: acerto** | **Dinamômetro** |
| ![Acerto](docs/previa/9_oficina_acerto.png) | ![Dinamômetro](docs/previa/10_dinamometro.png) |
| **Corrida Rápida** | **Multiplayer** |
| ![Corrida Rápida](docs/previa/11_corrida_rapida.png) | ![Multiplayer](docs/previa/12_multiplayer.png) |

| Modo | O que é |
|------|---------|
| **Carreira** | Na primeira vez, antes de escolher o apelido, abre o **tutorial**: uma corrida guiada (Fusqueta contra um novato no Tchê Park, 201 m, sem gastar nada) que para em cada fase para explicar burnout, alinhamento, largada no verde e troca de marcha, com as teclas e os símbolos da etapa acesos. Pode ser pulado a qualquer momento e revisto em **Opções › VER O TUTORIAL**. Começa com R$ 14.000: compre um nacional antigo, corra, ganhe prêmio, conserte o que gastou e suba seis degraus até os importados. Tudo custa e tudo gasta. Em **EVENTOS ESPECIAIS** ficam o Apocalipse e a Meia Milha, com inscrição e prêmio que acompanham o degrau (não liberam degrau, valem dinheiro). No **TREINO LIVRE** o carro da garagem corre sozinho na pista e na distância que você escolher (201, 402 ou 804 m no Aeroporto), sem inscrição, sem combustível e sem desgaste: é para testar o acerto antes de pagar uma etapa. |
| **Corrida Rápida** | Qualquer carro, pista, distância e adversário, com sete preparações prontas ou a oficina livre. Nada custa, nada gasta. O botão **APOCALIPSE** abre o torneio: mata-mata de 16 pilotos em pista tratada, com todo tipo de tração, tomada de tempo, chave pela classificação (1º × 16º...) e baterias até o campeão. Do começo ao fim não há conserto nem troca de peças, só acerto. O botão **MEIA MILHA** abre o evento de velocidade: 804 m no Aeroporto Abandonado, sem mata-mata, três passadas sozinho valendo a maior velocidade na chegada, com classificação por tração (dianteira, traseira e 4x4) e geral. Para só treinar a meia milha, escolha o Aeroporto Abandonado e aperte o botão da distância até **804 m** (vale também na pista de referência da oficina e no dinamômetro). |
| **Dinamômetro** | Oficina livre + curva de potência (cv) e torque (kgfm). Dá para fixar uma curva e comparar depois de mexer no carro. |
| **Multiplayer** | Corre com os carros da garagem da carreira em uso (sem carreira, os do modo livre), escolhidos ao abrir. Dois jogadores correm pela internet com código de sala (Unity Relay; precisa ligar o projeto a uma conta da Unity, ver seção 12.2 de `docs/ARQUITETURA.md`). Desafios contra fantasmas e ranking ficam numa tela à parte, num serviço local de exemplo atrás de `INetworkRaceService`. |
| **Opções** | Câmbio automático, dica do giro de largada, pinheirinho Pro, botões de toque no computador, apagar o save. |

Nos menus: clique ou toque; listas rolam com a rodinha ou arrastando; `Esc` (o botão de voltar do
Android) volta uma tela e, na corrida, pausa; `Enter` confirma o botão principal.

O progresso é gravado sozinho em `racha_brasil_save.json`, na pasta `Application.persistentDataPath`
(a tela de Opções mostra o caminho completo).

O que conferir no editor:

- Carreira nova: escolher o apelido, comprar um carro na concessionária e ver o dinheiro cair.
- Concessionária › USADOS: carros de até um degrau acima (um Kadett já no começo), cada um com o que o
  dono anterior montou e um desgaste sorteado para andar na faixa de tempo dos carros novos do degrau
  (às vezes parado, com uma peça quebrada). A primeira vaga é sempre um carro de cima que cabe no
  dinheiro inicial. Na oficina, o conserto devolve o tempo "consertado" do anúncio; depois, a preparação
  é a mesma de qualquer carro. A loja troca os carros a cada 3 corridas (`Core/Career/UsedCarLot.cs`).
- Concessionária › DINHEIRO: loja de dinheiro do jogo por dinheiro de verdade (R$ 10,00 = R$ 100.000 do jogo, até R$ 100,00 = R$ 1.000.000; `MoneyStore`). Quem cobra entra por `IPaymentProvider`: nos builds de teste a compra é de mentira e não cobra; no Android de loja cobra o Google Play (`GooglePlayPaymentProvider`, Unity IAP 5: só compila com o pacote `com.unity.purchasing` instalado, que ainda não está no `manifest.json`; os produtos consumíveis `dinheiro_100k`, `dinheiro_250k`, `dinheiro_500k` e `dinheiro_1m` precisam existir no Play Console); no computador cobra o Steam (`SteamPaymentProvider`, Steam Inventory Service: só compila com o Steamworks.NET instalado, também fora do `manifest.json`; os itens consumíveis 1001 a 1004 precisam existir no Steamworks com preço); nos outros builds a aba mostra os pacotes sem vender. Cada compra fica gravada no save (`SaveData.purchases`) e o mesmo pagamento nunca rende duas vezes.
- Oficina: cada peça mostra a diferença de cv, kgfm, tempo e risco **antes** da compra; montar turbina
  grande em motor 1.0 ou subir a pressão com miolo original faz aparecerem os avisos e o risco.
- Dinamômetro: "Fixar como referência", trocar uma peça e ver as duas curvas.
- Provas: em pista oficial o carro precisa caber na categoria; na Reta 011 dá para apostar e combinar
  a puxada (igual, pedir luz, dar luz).
- Depois da corrida: prêmio, inscrição, combustível, desgaste e peça quebrada no "caixa da corrida".
- Fechar o Play e abrir de novo: dinheiro, carros, acerto e opções voltam como estavam.
- No celular (ou no Device Simulator): os botões ficam dentro da área segura, fora do entalhe.

## Jogando só a corrida (cena de demonstração da Etapa 2)

1. Menu **Racha Brasil > Criar Cena de Corrida (Demo)**. Ele cria e abre
   `Assets/_RachaBrasil/Scenes/CorridaDemo.unity` com um único objeto, `Corrida (Demo)`.
2. Aperte **Play**. Pista, carros, câmera, pinheirinho e HUD são montados por código; não há prefab
   nem sprite para importar (a arte é pixel art provisória desenhada em tempo de execução).
3. No objeto `Corrida (Demo)` (componente `RaceDemoBootstrap`) dá para escolher no Inspector o carro,
   o adversário, a pista, a distância e a preparação.

Prévia da corrida (imagens geradas fora do Unity, rodando o mesmo código de cena em um
simulador; no editor a fonte do HUD e a filtragem podem mudar um pouco):

| Burnout | Pinheirinho | Resultado |
|---|---|---|
| ![Burnout](docs/previa/1_burnout_lateral.png) | ![Pinheirinho](docs/previa/2_pinheirinho_lateral.png) | ![Resultado](docs/previa/4_resultado.png) |

A corrida tem quatro fases, e a caixa no alto da tela diz o que fazer em cada uma:

| Fase | O que fazer | Teclado | Toque |
|------|-------------|---------|-------|
| 1 · Burnout | Segure o acelerador até a barra do pneu entrar na **Zona Ideal** (verde) e vá alinhar. Frio perde tração; passado gasta pneu. | `W` ou `↑` acelera · `Enter` alinha | ACELERA · ALINHAR |
| 2 · Pinheirinho | O carro rola até o Pre-Stage. **Segure** o freio/embreagem para acender o Stage, suba o giro e **solte no verde**. Com **two-step** (injeção programável) o carro segura sozinho o giro do acerto: é só soltar no verde. | `Espaço` segura e solta · `W` giro · `T` two-step | FREIO · ACELERA · 2-STEP |
| 3 · Puxada | O acelerador vai a **100% sozinho**: você só troca de marcha quando a luz acender. Carro forte com pouco pneu fica queimando pneu — o remédio é na oficina (pneu, largura, calibragem, suspensão, pressão do turbo). | `E`, `→` ou `Shift` troca | TROCA |
| 4 · Frenagem | Automática: depois da linha o carro freia sozinho e, se tiver **paraquedas instalado**, ele abre sozinho. | — | — |

Outros comandos: `Enter` (botão PULAR) vai direto para o resultado depois que você parou; `R` corre de
novo. No toque, o mouse também vale como dedo, então dá para testar os botões no editor.

Atalhos só da demonstração: `B` carro · `G` preparação (original, turbo de rua, bólido) · `V` adversário ·
`N` pista · `M` 201/402 m · `K` câmbio automático · `O` puxada solo.

O que conferir:

- Queimar a largada desclassifica em qualquer pista, tanto no pinheirinho quanto na lanterna (Reta 011 e Aeroporto).
- Carro de tração integral só entra nas pistas No Prep; em pista oficial a tela mostra o motivo.
- Com o bólido no Aeroporto Abandonado (402 m) o paraquedas é obrigatório (a preparação bólido já vem
  com um; sem ele a puxada é invalidada).
- Carro fraco não ganha nada com pneu grudento: slick e pneu largo só aumentam o arrasto e o peso da
  roda, e um pneu um pouco mais cheio rola mais solto. Carro forte precisa da aderência.
- Desistir pelo menu de pausa (carreira) é derrota sempre, e perde a aposta.
- Alinhado sem two-step, o pedal é progressivo: segurar `W` sobe o giro aos poucos e soltar desce. O
  painel mostra o giro bom para largar ("Largar a ~N rpm").
- Com injeção programável, o giro de largada (two-step) e, se o carro tiver turbina, a **pressão de
  largada** ficam fixos no Acerto da oficina. A pressão de largada vale no two-step e na 1ª marcha (da
  2ª em diante vale a do mapa) e serve para o carro forte patinar menos na saída. "Acertar a largada
  sozinho" procura os dois.
- Ainda com injeção programável, **Acerto > ABRIR OS MAPAS** abre a tela da injeção: mapas de injeção
  e de ignição por rotação e por pressão, ponto e enriquecimento do 2-step, shift light por marcha e,
  na FT-600, ponto e rotação por tempo depois da largada, pressão por marcha e **controle de tração
  ativo** (alvo de patinação por tempo; primeiro atrasa o ponto, depois corta ignição, com nível de
  reação de 1 a 10 e pressão tirada do turbo). Mistura pobre dá
  potência e detonação, rica protege e perde força. "Gerar mapa padrão" volta tudo ao começo, que anda
  igual ao carro sem mexer nos mapas.
- **ACERTO DO PREPARADOR** (na aba Acerto e no menu da tela da injeção): o preparador analisa as
  peças montadas e acerta o carro inteiro para o menor tempo na pista de referência, sem passar de
  0,5% de risco de quebra por puxada: mapas de injeção e ignição com 99% do que o motor dá (com folga
  até a detonação), pressão do turbo, corte, largada, 2-step, shift light de cada marcha e, na FT-600,
  pressão por marcha, compensações por tempo e controle de tração; o que não ganha tempo fica no
  automático. Ele trabalha
  numa tela de espera e depois mostra o que mudou e o ganho antes de você pagar. Custa de R$ 1.000 a
  R$ 20.000 pela potência e pela complexidade (turbo, metanol/nitrometano, módulo completo, peças sob
  medida); no modo livre é de graça. Trocar peça, combustível, pressão ou corte depois pede um acerto
  novo.
- O bloco **DATALOGGER** da tela da injeção (e o botão DATALOGGER no resultado da corrida) mostra
  a puxada gravada: rotação, pressão, lambda, ponto, detonação, bicos, patinação e mais, desde o
  2-step até a chegada. Arraste no gráfico para ler os valores, compare duas puxadas e use "Simular
  puxada com o mapa atual" para testar o mapa sem ir à pista. As leituras ao lado apontam mistura
  pobre, detonação, bicos no limite e patinada, e levam o cursor até o ponto.

## Builds de teste: PC, Android e navegador

Uma base de código só, três builds. Cada um tem o seu script em `Assets/_RachaBrasil/Scripts/Editor`,
sai na sua pasta dentro de `Builds/` (fora do Git) e devolve as opções do projeto ao que eram quando
termina, então gerar um não altera os outros. Todos levam o mesmo carimbo de versão (data + commit do
Git, por exemplo `teste-2026.12.16-0ce3fc4`), que aparece no rodapé do menu principal junto com a
plataforma: com ele dá para conferir se o `.exe` e o `.apk` em teste saíram do mesmo código.

| Plataforma | Menu `Racha Brasil >` | Módulo do editor | Sai em |
|---|---|---|---|
| Windows | Build de Teste Windows | Windows Build Support (Mono) | `Builds/WindowsTeste/Racha Brasil.exe` |
| Android | Build de Teste Android | Android Build Support (com SDK, NDK e OpenJDK) | `Builds/AndroidTeste/RachaBrasil-teste.apk` |
| Navegador | Build de Teste Web | Web Build Support | `Builds/WebTeste` |
| Linux | Build de Teste Linux | Linux Build Support (Mono) | `Builds/LinuxTeste/RachaBrasil.x86_64` |

No celular a interface usa letras e botões maiores (tela virtual de 540 de altura em vez de 720). Para ver
esse mesmo tamanho no computador, ligue "Interface grande" em Opções ou abra o jogo com `-rbInterfaceGrande`.

Pelo terminal, com a CLI da Unity:

```bash
unity build . --target StandaloneWindows64 --execute-method RachaBrasil.EditorTools.WindowsTestBuild.Build --output Builds/WindowsTeste
```

```bash
unity build . --target Android --execute-method RachaBrasil.EditorTools.AndroidTestBuild.Build --output Builds/AndroidTeste
```

```bash
unity build . --target WebGL --execute-method RachaBrasil.EditorTools.WebTestBuild.Build --output Builds/WebTeste
```

Regras para as versões não se misturarem:

- Código de plataforma não se espalha: o jogo lê teclado, mouse e toque nos mesmos dois arquivos
  (`RaceInput`, `UiPointer`) e desenha tudo dentro da área segura; o que muda por plataforma fica nos
  scripts de build. Mac entra do mesmo jeito: mais um script de build, sem mexer no jogo.
- Gere os builds de todas as plataformas do mesmo commit, e confira o carimbo no menu.
- O save é de cada aparelho (pasta de dados do jogo); PC e celular não compartilham progresso.

### Builds de loja (Steam e Google Play)

`Assets/_RachaBrasil/Scripts/Editor/StoreBuild.cs`, menus **Racha Brasil › Build de Loja Windows (Steam)** e
**Build de Loja Android (Google Play)**. Só estes vão para as lojas; build de teste nunca.

- Não levam o símbolo `RB_TEST_BUILD` (que os scripts de build de teste põem): sem ele a compra de mentira
  não existe no jogo e o save é lacrado com a chave de loja (save de build de teste não abre no jogo de loja).
- IL2CPP também no Windows (módulo "Windows Build Support (IL2CPP)", gerado num Windows): o código fica
  bem mais difícil de ler e alterar do que no Mono.
- A versão é a de Player › Version; o script recusa versão vazia ou começando com "teste".
- Android sai em `.aab`. Antes: preencher `StoreBuild.AndroidPackageName`, colar a chave de licenciamento do
  Play Console em `GooglePlayPaymentProvider.LicenseKey` (sem ela a loja de dinheiro não abre) e pôr a chave de
  lançamento nas variáveis de ambiente `RB_KEYSTORE`, `RB_KEYSTORE_PASS`, `RB_KEY_ALIAS` e `RB_KEY_PASS`
  (a chave e as senhas ficam fora do Git).
- Segurança do dinheiro (save lacrado em `SaveSeal`, recibo do Google em `GooglePlayReceipt`, saldo embaralhado
  na memória em `PlayerProfile.money`): barra edição de arquivo, apps de fraude e editor de memória comuns.
  Sem servidor não barra quem desmonta o jogo nem quem restaura uma cópia antiga do próprio save.

### Android

- Instalar: copie o `.apk` para o celular, abra-o e permita "instalar apps desconhecidos". Android 8
  ou mais novo.
- O pacote de teste é `com.rachabrasil.teste`, assinado com a chave de teste do repositório
  (`Tools/AndroidTeste/racha-teste.keystore`, senha `rachateste`). Como a chave é sempre a mesma, um
  `.apk` novo instala por cima do antigo e o save continua. Essa chave é pública de propósito e **não
  serve para a loja**: o build de lançamento terá outro pacote e outra chave, guardada fora do Git.
- A tela fica sempre deitada e não apaga durante o jogo; o botão de voltar do Android volta uma tela
  e pausa a corrida.

### Android pela nuvem (sem PC)

O Unity Build Automation (cloud.unity.com) gera o `.apk` a partir do GitHub. No alvo Android do painel:
Bundle ID `com.rachabrasil.online`, chave "Auto-generated debug keystore" e, em Advanced settings, o método
de pré-exportação `RachaBrasil.EditorTools.CloudTestBuild.PreExport` (`Scripts/Editor/CloudTestBuild.cs`),
que escolhe a cena e as opções do build. O app instala ao lado do teste local, com save separado, e só roda
em celular de 64 bits.

### Navegador

O build web sai sem compressão e sem cache em IndexedDB, para abrir em qualquer hospedagem estática. Não é o
build de lançamento: as opções do projeto voltam ao que eram quando ele termina. Abrir o `index.html` direto
do disco não funciona; sirva a pasta por HTTP (por exemplo `python3 -m http.server` dentro dela).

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
(avisos da oficina para os carros originais), `floor` (telemetria de um turbo patinando), `launch`
(pressão de largada cheia contra a acertada, em pista com e sem preparo), `grip`
(cada pneu e calibragem em carros fracos e fortes, com o acelerador a 100%), `trace <id_do_carro>`
(telemetria passo a passo), `catalog` (tabela de carros e peças) e `career` (eventos, adversários,
prêmios e custo por puxada da carreira). Exemplo: `dotnet run --project Tools/BalanceSim -- trace opalao_4100`.

## Estúdio de carros (semelhança com os carros reais)

Cada carro pode ter um **projeto** próprio, desenhado com as medidas do carro de verdade a partir de
fotos de referência (`Assets/_RachaBrasil/Scripts/Game/Art/Cars/`). Carro sem projeto usa a silhueta
genérica. O estúdio desenha todos os carros como o jogo desenha e grava em PNG, sem abrir o Unity:

```bash
dotnet run --project Tools/CarStudio -- car-studio
```

Sai um PNG por carro (perfil original e perfil com slick) e `todos.png` com o perfil de todos.
O terminal lista quais carros já têm projeto. O passo a passo para fazer um carro está na seção 14.1 de
`docs/ARQUITETURA.md`.

| Fusqueta 1600 (1974) | Chevettão Tubarão (1974) |
|---|---|
| ![Fusqueta](docs/previa/14_fusqueta_projeto.png) | ![Chevettão](docs/previa/13_chevettao_projeto.png) |

| Opalão 4.1 (1975) | Malvadão V8 (1974) |
|---|---|
| ![Opalão](docs/previa/15_opalao_projeto.png) | ![Malvadão](docs/previa/16_mavericao_projeto.png) |

| Coronel V8 (1975) | Calango 2.0 (1992) |
|---|---|
| ![Coronel](docs/previa/17_dodjao_projeto.png) | ![Calango](docs/previa/18_kadettao_projeto.png) |

| Golzera Quadrado 1.8 (1989) | Botinha 1.5 (1990) |
|---|---|
| ![Golzera](docs/previa/19_golzera_projeto.png) | ![Botinha](docs/previa/20_uninho_projeto.png) |

| Marimbondo 1.6 (1994) | Lobo-Guará Turbo (2006) |
|---|---|
| ![Marimbondo](docs/previa/21_civic_projeto.png) | ![Lobo-Guará](docs/previa/22_lancer_projeto.png) |

## Exemplo de uso do motor de física

```csharp
GameDatabase db = GameDatabase.LoadOrCreateDefault();
CarBuild carro = CarBuild.CreateStock(db.GetCar("golzera_quadrado_ap"), db);
carro.Install(db.GetPart("conversao_injecao")); // o Golzera é carburado: sem ela, a injeção não monta
carro.Install(db.GetPart("modulo_ft300"));
carro.Install(db.GetPart("bicos_80"));
carro.Install(db.GetPart("bomba_alta"));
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
