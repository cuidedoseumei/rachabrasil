# Banco de mídia

Imagens e animações de divulgação do Racha Brasil, montadas com a arte do próprio jogo, para as
frentes de Instagram, YouTube e Facebook reutilizarem.

O dono escolheu o estilo **C, Cartaz em movimento**, para as imagens e o **B, Dia de arrancada**,
para os vídeos. **As peças prontas ainda esperam a aprovação dele: não publique nada antes disso.**

> Os vídeos são **animações de divulgação, não gravação do jogo**. Ao usar, não os apresente como
> jogabilidade. Eles não têm som.

## O que existe

| Pasta | Arquivos | O que é |
|---|---|---|
| `carros/` | 61 PNG, `carros.json`, `carros.csv` | Cada carro recortado, de lado, com fundo transparente |
| `cenarios/` | 69 PNG | As 7 pistas e o posto, sem carro de corrida na frente |
| `composicoes/` | 99 JPG | Os 33 carros liberados sobre cenário, com nome e logo, em três formatos |
| `videos/` | 14 MP4 | 7 animações, cada uma na horizontal e na vertical, 1080p a 60 quadros por segundo |

### Carros

`carros/<id>.png`, com o id do catálogo do jogo. A arte é em pixel: para ampliar, use múltiplos
inteiros e sem suavização. O nome para mostrar ao público é o `nome` (ou `nomeComAno`) de
`carros.json`; `carros.csv` traz os mesmos dados, separados por ponto e vírgula, para abrir como
planilha. `comprimentoM` e `alturaM` servem para manter a proporção entre dois carros.

**Antes de usar um carro, olhe o campo `divulgacao`:**

| Valor | Carros | Regra |
|---|---|---|
| `livre` | 33 | Pode usar |
| `revisar` | 18 | O apelido contém por inteiro o nome de um modelo real. Não use sem o dono liberar |
| `evitar` | 10 | O nome traz um modelo ou versão real, ou remete a esportivo ou marca de luxo estrangeira |

O campo `motivo` explica cada caso. A lista fica em `Tools/MidiaStudio/Uso.cs`.

### Cenários

`cenarios/<cena>_<ponto>_<largura>x<altura>.png`, em 1920x1080 e 1080x1920.

- Pistas: `velopark`, `curitiba_aic`, `interlagos`, `ecpa_piracicaba`, `londrina`, `reta_011` e
  `aeroporto_abandonado`, nos pontos `largada`, `meio` e `chegada`. As duas últimas são noturnas.
- Posto: `posto_noite`, `posto_fimdetarde` e `posto_dia`, nos pontos `loja`, `totem`, `oleo`, `vaga`
  (espaço livre para colocar um carro) e `geral` (só na horizontal). Há carros estacionados ao fundo,
  todos `livre`.

Esses ids são internos, e alguns lembram autódromos reais. Não os escreva nas peças.

### Composições

`composicoes/<id do carro>_<formato>.jpg`, em `1080x1080`, `1080x1920` e `1920x1080`.

### Vídeos

`videos/<nome>_<1920x1080 ou 1080x1920>.mp4`

| Nome | Duração | O que mostra |
|---|---|---|
| `largada_golzera-x-mavericao` | 8 s | Alinhamento, pinheirinho e arrancada, de dia |
| `largada_fusqueta-x-chevettao` | 8 s | O mesmo, com os dois clássicos |
| `largada-noturna_calibrao-x-monzao` | 8 s | O mesmo, à noite |
| `desfile_classicos` | 11,4 s | Fusqueta, Chevettão, Brasilinha, Puminha e Opalão passam pela pista |
| `desfile_anos-80-e-90` | 11,4 s | Uninho, Monzão, Golzera, Corsinha e Calibrão passam pela pista |
| `posto_noite` | 13,4 s | Passeio pelo posto à noite |
| `posto_fim-de-tarde` | 13,4 s | Passeio pelo posto no fim da tarde |

## O que não existe

Capturas do jogo rodando (menus, painel, corrida). Elas dependem de o dono enviar uma versão web do
jogo; até lá, não simule telas.

## O que muda em relação ao jogo

Só na divulgação, sem alterar o jogo, a ferramenta troca estes textos do cenário:

- a faixa "FUSCA É VIDA" vira "FUSQUETA É VIDA";
- a testeira "AIC PINHAIS" vira "RACHA BRASIL";
- os telefones das placas "Guincho Já" e "Turbão Peças" saem;
- na placa "Açaí do Pistão", "leite Ninho", que é marca real, vira "leite em pó".

Carros marcados como `evitar` ou `revisar` também não aparecem estacionados no posto nem nas pistas
noturnas. As saídas do `TrackStudio` ainda trazem os textos originais: para divulgação, use as daqui.

## Como regenerar

Precisa de .NET 8, Node com Playwright, ffmpeg e Python com Pillow. Na raiz do repositório:

```bash
python3 Tools/MidiaStudio/acervo.py                      # tudo; só os vídeos levam uns 6 minutos
python3 Tools/MidiaStudio/acervo.py carros composicoes   # só algumas pastas
python3 Tools/MidiaStudio/acervo.py composicoes --so opalao_4100
python3 Tools/MidiaStudio/acervo.py videos --so posto_noite --em 1,4.5 --saida /tmp/prova
```

`--so` filtra pelo nome do arquivo. `--em` grava só esses instantes do vídeo, em segundos, para
conferir sem renderizar tudo. O script regrava os arquivos, mas não apaga os que deixaram de existir.

Onde mexer:

- duplas, desfiles e cenas dos vídeos: lista `VIDEOS` em `Tools/MidiaStudio/acervo.py`;
- aparência: `Tools/MidiaStudio/web/estilos.js`;
- quais carros podem ser usados e textos trocados: `Tools/MidiaStudio/Uso.cs` e `Program.cs`.

As prévias dos três estilos (A, B e C) foram retiradas para ninguém usar por engano o que não foi
escolhido. Elas continuam no histórico do git, na pasta `opcoes/`.
