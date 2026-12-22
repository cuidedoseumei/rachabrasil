# Banco de mídia

Imagens e animações de divulgação do Racha Brasil, montadas com a arte do próprio jogo, para as
frentes de Instagram, YouTube e Facebook reutilizarem.

**Situação: esperando o dono escolher o estilo.** Só existem as três opções em `opcoes/`; o acervo
completo (carros recortados, cenários, composições e vídeos) sai depois da escolha. Nada aqui foi
aprovado para publicar.

> Os vídeos são **animações de divulgação, não gravação do jogo**. Ao usar, não os apresente como
> jogabilidade. Eles não têm som.

## O que existe hoje

| Arquivo | O que é |
|---|---|
| `opcoes/comp_<A,B,C>_<h,q,v>.jpg` | A mesma composição nos três estilos: `h` 1920x1080, `q` 1080x1080, `v` 1080x1920 |
| `opcoes/video_<A,B,C>_<h,v>.mp4` | A mesma largada nos três estilos, horizontal e vertical, 8 s. São prévias em 720p, 30 quadros por segundo; os vídeos finais saem em 1080p e 60 |

- **A, Noite de racha:** posto e pista à noite, faróis acesos, clima de cinema.
- **B, Dia de arrancada:** a arte do jogo de dia, com tarjas para os nomes dos carros.
- **C, Cartaz em movimento:** carro grande, nome gigante, faixas diagonais e cenário em azul.

## Quais carros usar

`carros.json`, gerado pela ferramenta, marca cada carro no campo `divulgacao`:

- `livre`: pode usar.
- `revisar`: o apelido contém por inteiro o nome de um modelo real. Não use sem o dono liberar.
- `evitar`: o nome traz um modelo ou versão real, ou remete a esportivo ou marca de luxo estrangeira.

A lista e os motivos ficam em `Tools/MidiaStudio/Uso.cs`.

## O que muda em relação ao jogo

Só na divulgação, sem alterar o jogo, a ferramenta troca estes textos do cenário:

- a faixa "FUSCA É VIDA" vira "FUSQUETA É VIDA";
- a testeira "AIC PINHAIS" vira "RACHA BRASIL";
- os telefones das placas "Guincho Já" e "Turbão Peças" saem.

Carros marcados como `evitar` ou `revisar` também não aparecem estacionados no posto nem nas pistas
noturnas. As saídas do `TrackStudio` ainda trazem os textos originais: para divulgação, use as daqui.

## Como regenerar

Precisa de .NET 8, Node com Playwright e ffmpeg.

```bash
# 1. exporta as peças do jogo: carros, pistas e posto (cerca de 10 s)
dotnet run -c Release --project Tools/MidiaStudio -- /tmp/kit
# 2. monta as imagens e os vídeos pedidos num JSON
node Tools/MidiaStudio/gerar.mjs /tmp/kit /tmp/saida pedidos.json
```

Exemplo de `pedidos.json`:

```json
[
  {"tipo": "imagem", "arquivo": "teste.png", "estilo": "C", "car": "chevettao_tubarao", "rival": "opalao_4100", "W": 1080, "H": 1080},
  {"tipo": "video", "arquivo": "teste.mp4", "estilo": "B", "car": "fusqueta_1600", "rival": "chevettao_tubarao", "W": 1080, "H": 1920}
]
```

Num vídeo, `"em": [2, 4.5]` grava só esses instantes, para conferir sem renderizar tudo. Os estilos
ficam em `Tools/MidiaStudio/web/estilos.js` e o motor das cenas em `Tools/MidiaStudio/web/motor.js`.
