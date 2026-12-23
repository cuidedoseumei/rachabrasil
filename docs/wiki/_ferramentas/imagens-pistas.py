# Converte as imagens do Tools/TrackStudio para a wiki.
# Uso: python3 docs/wiki/_ferramentas/imagens-pistas.py <pasta de dia> <pasta da noite (RACHA_NOITE=1)>
import json,os,sys
from PIL import Image
T=os.path.dirname(os.path.abspath(__file__));I=os.path.join(os.path.dirname(T),'img');dia,noite=sys.argv[1:3]
nome=json.load(open(T+'/pistas-arquivos.json'))
def grava(a,b):Image.open(a).convert('RGB').resize((1200,675),Image.LANCZOS).save(f'{I}/pistas/{b}.webp',quality=82,method=6)
for p in json.load(open(T+'/dados/pistas.json')):
    n=nome.get(p['id'],p['id'])
    for v in('aberto','largada','chegada'):grava(f"{dia}/{p['id']}_{v}.png",f'{n}-{v}')
    if not p['isNoPrep']:grava(f"{noite}/{p['id']}_aberto.png",n+'-noite')
Image.open(dia+'/velopark_aberto.png').convert('RGB').save(I+'/capa.webp',quality=78,method=6)
