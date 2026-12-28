# Racha Brasil no Facebook

Situação: **imagens, textos e vídeos 1 e 2 aprovados pelo dono em 22/12/2026**, prontos para usar. Linha escolhida: capa A (encontro no posto) e molde 3 (álbum de
figurinhas). Nada foi publicado.

| Arquivo | O que é |
|---|---|
| [`ESTRUTURA.md`](ESTRUTURA.md) | nome, textos, botão e grupo |
| [`CALENDARIO.md`](CALENDARIO.md) | as 4 primeiras semanas |
| [`POSTS.md`](POSTS.md) | 12 posts, 4 enquetes e evento, com os textos prontos |
| [`VIDEOS.md`](VIDEOS.md) | vídeos 1 e 2 produzidos e roteiro do 3 |
| `pecas/` | imagens finais: `capa`, `perfil`, `evento-capa`, `post-*`, `enquete-*` e `video-1`, `video-2` |
| `fonte/` | o que gera tudo (textos em `conteudo.js`, desenho em `pecas.js`) |

Em 28/12/2026 as peças foram refeitas com os nomes novos dos carros e das pistas e as potências corrigidas do PR 22, sem mudar o visual aprovado.

**Falta captura real do jogo:** post 4 (burnout, pinheirinho, puxada e chegada, com o painel), post 10 (tela de
carreira) e vídeo 3 (uma puxada inteira). Até lá, os posts 4 e 10 usam a arte do jogo. O último build de teste no
navegador é de 23/12/2026, antes da regra nova da queimada e do relógio que dispara na largada. Na capa do evento é opcional.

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

Situação: **aprovados pelo dono em 22/12/2026** e refeitos em 28/12/2026 com os nomes novos e as potências corrigidas (`pecas/video-1.mp4`, 20 s, e `pecas/video-2.mp4`, 30 s;
1080 × 1920, 30 quadros por segundo, com som). Estilo escolhido por ele: B, a figurinha vira pista. As opções das
primeiras rodadas (capas, moldes e amostras) ficaram só no histórico do git, no branch `claude/conteudo-facebook`.

O movimento é animado para o vídeo, com a arte e os sons do jogo; não é captura do jogo rodando. Para refazer:

```bash
B=<pasta base>; V=docs/divulgacao/facebook/fonte/videos; mkdir -p $B
dotnet run --project docs/divulgacao/facebook/fonte/arte -- $B/arte
dotnet run --project docs/divulgacao/facebook/fonte/arte -- $B/corrida corrida velopark 8 240 17
dotnet run --project Tools/CarStudio -- $B/carros dyno-web fusqueta_1600 chevettao_tubarao opalao_4100 mavericao_v8
python3 $V/som.py $B
node $V/gravar.js videos.js v1 $B $B/v1.wav docs/divulgacao/facebook/pecas/video-1.mp4   # idem v2 e video-2
```

`palco.js` tem o desenho comum e `videos.js` as cenas. `roteiro.json` guarda o giro de cada motor no tempo: dele saem
o ronco e o tremor da imagem. `som.py` monta o ronco (sons do jogo com as contas de `EngineSoundModel`), a música do
jogo e os efeitos. `amostras.js` é o desenho das 3 amostras.
