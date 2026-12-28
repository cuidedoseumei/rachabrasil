#!/bin/bash
# Junta vídeo mudo e trilha. Uso: bash juntar.sh <pasta com rN_mudo.mp4 e rN.wav> <saída>
um() { ffmpeg -v error -y -i "$1/$3_mudo.mp4" -i "$1/$3.wav" -map 0:v -map 1:a -c:v libx264 -preset medium -crf 24 -maxrate 6M -bufsize 10M -pix_fmt yuv420p -colorspace bt709 -color_primaries bt709 -color_trc bt709 -af "loudnorm=I=-14:TP=-1.5:LRA=11,aresample=44100" -c:a aac -b:a 192k -movflags +faststart \
  -metadata title="Racha Brasil - animação de divulgação" -metadata comment="Animação feita com a arte e o som do jogo. Não é gravação do jogo." "$2/$3.mp4"; }
mkdir -p "$2"; for r in r1 r2 r3 r4; do um "$1" "$2" $r & done; wait
# Capas: um quadro de cada Reel, 90 px mais baixo para o título não ser cortado na grade 3:4 do perfil
capa() { ffmpeg -v error -y -ss $2 -i "$1/$3.mp4" -frames:v 1 -vf "crop=1080:1830:0:0,pad=1080:1920:0:90:0x05080f" -q:v 2 "$1/$3_capa.jpg"; }
capa "$2" 10.5 r1; capa "$2" 2.6 r2; capa "$2" 7.9 r3; capa "$2" 13 r4
