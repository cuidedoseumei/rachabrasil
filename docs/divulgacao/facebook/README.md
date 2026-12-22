# Racha Brasil no Facebook

Situação: **aguardando a escolha do dono** (capa A, B ou C e molde de post 1, 2 ou 3). Nada foi publicado.

- [`ESTRUTURA.md`](ESTRUTURA.md): nome, textos, botão e grupo propostos para a página.
- `opcoes/`: as 3 capas (`capa-a/b/c`) e os 3 moldes (`m1/m2/m3`), cada molde em dois usos.
- `fonte/`: tudo o que gera as imagens.

Depois da escolha entram aqui: capa e perfil finais, 12 posts, 4 enquetes, capa do evento, 3 roteiros
de vídeo e o calendário de 4 semanas.

## Gerar as imagens de novo

```bash
dotnet run --project docs/divulgacao/facebook/fonte/arte -- /tmp/arte-fb
```

```bash
node docs/divulgacao/facebook/fonte/render.js opcoes.html /tmp/arte-fb /tmp/pecas-fb
```

O primeiro comando desenha carros e cenários com o mesmo código do jogo; o segundo monta as peças
(precisa de Playwright com Chromium). As fontes Barlow estão em `fonte/fontes` (licença OFL).

## Medidas usadas

| Peça | Arquivo | O que aparece |
|---|---|---|
| Capa da página | 1640 × 720 | computador mostra 1640 × 624 (corta 48 px em cima e embaixo); celular mostra 1280 × 720 (corta 180 px de cada lado) |
| Área segura da capa | 1280 × 624, no centro | logo e texto só aqui, longe do canto inferior esquerdo, onde fica a foto de perfil |
| Post | 1080 × 1350 (4:5) | inteiro no feed do celular |
| Capa do evento | 1920 × 1005 | a produzir |

Os números de recorte vêm de guias de terceiros de 2026 (820 × 312 no computador e 640 × 360 no celular),
não da ajuda oficial do Facebook. Confira a capa nos dois aparelhos antes de tornar a página pública.
