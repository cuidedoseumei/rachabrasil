# Fonte das peças do Instagram

Tudo sai de código, com a arte, os motores, as músicas e o simulador do próprio jogo. Precisa de .NET 8,
Node com Playwright, ffmpeg e Python com Pillow, numpy e soundfile. Rodar nesta pasta.

O motor de cenas (`MidiaStudio`) é da frente de mídia e vive no branch `claude/conteudo-midia`. Copiar para
uma pasta temporária, com os scripts do jogo que ele compila:

```bash
export NODE_PATH=$(npm root -g) T=/tmp/rb && mkdir -p $T
git fetch origin claude/conteudo-midia
git -C ../../../.. archive FETCH_HEAD Tools Assets/_RachaBrasil/Scripts | tar x -C $T
dotnet run -c Release --project $T/Tools/MidiaStudio -- $T/kit   # carros, pistas e posto

dotnet run --project arte-export -- arte                         # carros para as peças do feed
dotnet run --project telemetria -- arte/telemetria               # tempos, erros de preparação e telemetria
python3 pecas.py $T/kit arte/pecas

node cenas.js $T/Tools/MidiaStudio $T/kit $T/pecas/fundos fundos # fundos dos stories
node gerar.js $T/pecas                                           # feed, carrosséis, stories, perfil, destaques

for r in r1 r2 r3 r4; do node cenas.js $T/Tools/MidiaStudio $T/kit $T/vid $r & python3 som.py $r $T/vid/$r.wav & done; wait
bash juntar.sh $T/vid $T/pecas/reels                             # vídeo com som e capa
node textos.js                                                   # legendas.md, reels.md e calendario.md
node pagina.js $T/pecas                                          # página de revisão
```

| Arquivo | O que tem |
|---|---|
| `feed.js` | Moldes e textos dos 12 posts e 3 carrosséis (linha C, Cartaz de arrancada) |
| `stories.js` | Letreiros dos stories (linha A, Noite de racha) |
| `perfil.js` | Foto de perfil e capas de destaques |
| `web/roteiros.js` | Direção dos 4 Reels e fundos dos stories |
| `som.py` | Trilha dos Reels: motores no giro do simulador, música e turma |
| `textos.js` | Legendas, roteiros e calendário |
| `busca.js` | Hashtags, reserva, texto alternativo e medidas. `node busca.js` confere quantidade e nomes proibidos |
| `opcoes.js`, `linhas/` | As três linhas visuais mostradas para escolha |

Para conferir um Reel sem renderizar tudo: `node cenas.js ... r2 4.4,12,18.9` grava só esses segundos em JPG.
A pasta `arte/` não vai para o Git porque sai toda dos comandos acima. Fontes Barlow: licença OFL em
`fontes/LICENSE-OFL.txt`. Se os números do jogo mudarem, rodar a telemetria e rever `feed.js`, `stories.js`,
`web/roteiros.js` e `textos.js`.
