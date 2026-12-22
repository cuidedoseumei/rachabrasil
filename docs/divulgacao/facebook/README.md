# Racha Brasil no Facebook

Situação: **peças aprovadas pelo dono em 22/12/2026**, prontas para usar. Linha escolhida: capa A (encontro no posto) e molde 3 (álbum de
figurinhas). Nada foi publicado.

| Arquivo | O que é |
|---|---|
| [`ESTRUTURA.md`](ESTRUTURA.md) | nome, textos, botão e grupo |
| [`CALENDARIO.md`](CALENDARIO.md) | as 4 primeiras semanas |
| [`POSTS.md`](POSTS.md) | 12 posts, 4 enquetes e evento, com os textos prontos |
| [`VIDEOS.md`](VIDEOS.md) | 3 roteiros de vídeo curto |
| `pecas/` | imagens finais: `capa`, `perfil`, `evento-capa`, `post-*` e `enquete-*` |
| `opcoes/` | as 3 capas e os 3 moldes da primeira rodada |
| `fonte/` | o que gera tudo (textos em `conteudo.js`, desenho em `pecas.js`) |

**Refazer com captura real, quando houver build:** post 4 (4 imagens) e post 10. O vídeo 3 só pode ser gravado
com o jogo rodando. Na capa do evento é opcional.

## Gerar as imagens de novo

```bash
dotnet run --project docs/divulgacao/facebook/fonte/arte -- /tmp/arte-fb
```

```bash
node docs/divulgacao/facebook/fonte/pecas.js /tmp/arte-fb docs/divulgacao/facebook/pecas
```

O primeiro comando desenha carros e cenários com o mesmo código do jogo; o segundo monta as peças
(dá para passar só alguns ids no fim, como `post-05`; precisa de Playwright com Chromium). `node fonte/paginas.js` refaz os `.md`. As fontes Barlow estão em `fonte/fontes` (licença OFL).

## Medidas usadas

| Peça | Arquivo | O que aparece |
|---|---|---|
| Capa da página | 1640 × 720 | computador mostra 1640 × 624 (corta 48 px em cima e embaixo); celular mostra 1280 × 720 (corta 180 px de cada lado) |
| Área segura da capa | 1280 × 624, no centro | logo e texto só aqui, longe do canto inferior esquerdo, onde fica a foto de perfil |
| Post | 1080 × 1350 (4:5) | inteiro no feed do celular |
| Foto de perfil | 720 × 720 | o círculo não corta o RB nem a faixa |
| Capa do evento | 1920 × 1005 | logo e título no centro |

Os números de recorte vêm de guias de terceiros de 2026 (820 × 312 no computador e 640 × 360 no celular),
não da ajuda oficial do Facebook. Confira a capa nos dois aparelhos antes de tornar a página pública.

## Vídeos 1 e 2

Situação: **esperando o dono escolher o estilo** entre as 3 amostras de `opcoes/videos/` (A álbum vivo, B a figurinha
vira pista, C salto na noite). Os vídeos inteiros ainda não foram feitos.

O movimento é animado para o vídeo, com a arte e os sons do jogo; não é captura do jogo rodando. Para refazer:

```bash
B=<pasta base>; mkdir -p $B
dotnet run --project docs/divulgacao/facebook/fonte/arte -- $B/corrida corrida velopark 8 100
python3 docs/divulgacao/facebook/fonte/videos/limpar_cena.py $B/corrida   # uma vez só; apaga o telefone da placa
dotnet run --project Tools/CarStudio -- $B/carros dyno-web fusqueta_1600 chevettao_tubarao opalao_4100 mavericao_v8
python3 docs/divulgacao/facebook/fonte/videos/som.py $B
node docs/divulgacao/facebook/fonte/videos/gravar.js amostras.js amostra-a $B $B/a.wav $B/a.mp4   # idem b e c
```

`palco.js` tem o desenho comum, `amostras.js` as 3 amostras, `som.py` o ronco (laços do jogo com as contas de
`EngineSoundModel`), a música e os efeitos.
