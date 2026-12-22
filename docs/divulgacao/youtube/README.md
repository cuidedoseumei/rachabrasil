# YouTube do Racha Brasil

Identidade escolhida pelo dono: banner e foto da opção A (Encontro no posto) e thumbnail da opção C (Catálogo dourado).
Nada aqui foi publicado no YouTube.

| Caminho | O que é |
|---|---|
| `ESTRUTURA_DO_CANAL.md` | Nome, descrição, playlists, seções, linha editorial e primeiros vídeos |
| `final/` | Banner 2560x1440 e foto 800x800 |
| `thumbnails/` | 8 thumbnails 1280x720 e, em `moldes/`, os 3 formatos em branco |
| `vinhetas/` | Abertura (4 s) e encerramento (5 s, com espaço para a tela final do YouTube) |
| `trailer/` | **Rascunho** do trailer de anúncio, horizontal e vertical. É animação da arte do jogo, não gravação |
| `roteiros/` | 6 vídeos e 8 Shorts: cenas, tempo, narração, título, descrição, capítulos e tags |
| `revisao/` | Páginas privadas de revisão: `opcoes.html` (escolha da identidade) e `pecas.html` (peças finais) |
| `opcoes/` | As 3 opções de identidade mostradas antes da escolha |
| `fontes/` | O que gera as peças |

## Como refazer as peças

O kit (carros e cenários do jogo em PNG) sai de `Tools/MidiaStudio`, que está no branch `claude/conteudo-midia`.
Precisa de .NET 8, Node com Playwright, Python com numpy e ffmpeg. Rode na raiz do repositório:

```bash
Y=docs/divulgacao/youtube/fontes
dotnet run -c Release --project Tools/MidiaStudio -- /tmp/kit        # cenas e carros
dotnet run -c Release --project $Y/dados -- /tmp/dados               # números, puxada simulada e efeitos sonoros
node $Y/final.js /tmp/kit                                            # banner, foto, thumbnails e moldes
python3 $Y/video/som.py /tmp/dados /tmp/som                          # trilha do trailer e das vinhetas
node $Y/video/gravar.mjs /tmp/kit /tmp/dados trailer 1920x1080 trailer.mp4 /tmp/som/trailer.wav
python3 $Y/confere_roteiros.py                                       # tempo da narração, capítulos e limites
python3 $Y/monta_revisao.py                                          # roteiros.json da página de revisão
```

`gravar.mjs` também faz `abertura` e `encerramento`, e aceita `--prova 0.5,3,12` para tirar só alguns quadros. `CRF=20`
aumenta a qualidade (os trailers do repositório usam `CRF=23`).

- Textos e carros das thumbnails: lista `THUMBS` em `fontes/thumb/thumb.js`.
- `fontes/video/motor.js` é cópia do motor do MidiaStudio. Mudança no motor se faz lá.
- Carros e rodas em `fontes/arte/carros` vieram de `Tools/CarStudio`. As versões `_linha` são o contorno do mesmo desenho.
- As opções de identidade usam `fontes/cenas`, `pecas.html` e `opcoes.js`.
- As fontes Barlow seguem a licença SIL OFL (`fontes/arte/fontes/OFL.txt`).
