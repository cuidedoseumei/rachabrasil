# MusicStudio

Gera as músicas do jogo (menus e pistas): composições originais no estilo das
trilhas de corrida do SNES do começo dos anos 90 (rock/synth de 8 canais,
batida rápida, baixo em oitavas, lead "chiptune" com eco).

As melodias são escritas em graus da escala em `songs.py`; nada é copiado de
nenhum jogo.

```bash
python3 render.py /tmp/mu            # renderiza as 13 músicas em WAV (32 kHz)
python3 render.py /tmp/mu menu opcoes # só algumas
```

Depois converta para OGG e coloque em `Assets/_RachaBrasil/Resources/Audio/Musica/`:

```bash
for f in /tmp/mu/*.wav; do ffmpeg -y -loglevel error -i "$f" -c:a libvorbis -q:a 3 "Assets/_RachaBrasil/Resources/Audio/Musica/$(basename "${f%.wav}").ogg"; done
```

Cada música é um loop sem emenda (a cauda do eco volta para o começo).
O id do arquivo precisa bater com `MusicCatalog` (`Scripts/Core/Audio/MusicCatalog.cs`).

- `synth.py`: osciladores, instrumentos, bateria, parser de graus/acordes, eco.
- `render.py`: arranjo (bateria, baixo, acompanhamento, lead, harmonia) e mixagem.
- `songs.py`: as 13 músicas (tom, BPM, progressões, melodias, estilo).

Requer numpy, scipy e soundfile.
