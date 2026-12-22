# YouTube do Racha Brasil

| Caminho | O que é |
|---|---|
| `ESTRUTURA_DO_CANAL.md` | Nome, descrição, playlists, seções, linha editorial e primeiros vídeos (proposta) |
| `opcoes/` | As 3 opções de identidade: banner 2560x1440, foto 800x800 e 3 thumbnails 1280x720 de cada |
| `revisao/opcoes.html` | Página de revisão das opções (usa as imagens de `opcoes/` na mesma pasta quando publicada) |
| `fontes/` | O que gera as peças |

## Como refazer as peças

```bash
dotnet run --project docs/divulgacao/youtube/fontes/cenas -- /tmp/cenas   # cenários de pista e posto, sem carros
node docs/divulgacao/youtube/fontes/opcoes.js /tmp/opcoes                 # banners, fotos e thumbnails (Playwright)
```

Carros e rodas em `fontes/arte/carros` vieram de `Tools/CarStudio` (`dyno-web`). As versões `_linha` são o
contorno extraído do mesmo desenho. As fontes Barlow seguem a licença SIL OFL (`fontes/arte/fontes/OFL.txt`).
