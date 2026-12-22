# Fonte das peças do Instagram

1. Gerar a arte real do jogo (carros com fundo transparente e cenários sem carro), nesta pasta:
   `dotnet run --project arte-export -- arte`
2. Gerar o posto do menu, na raiz do repositório:
   `dotnet run --project Tools/TrackStudio -- docs/divulgacao/instagram/fonte/arte/posto posto`
3. Gerar as amostras das três linhas (precisa de Playwright e ffmpeg):
   `NODE_PATH=$(npm root -g) node opcoes.js <pasta de saída>`

`linhas/a.js`, `b.js` e `c.js` são os moldes; `comum.js` monta carro, cenário e logo.
A pasta `arte/` não vai para o Git porque sai toda dos comandos acima.
Fontes Barlow: licença OFL em `fontes/LICENSE-OFL.txt`.
