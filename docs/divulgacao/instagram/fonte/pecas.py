"""Recorta do kit do MidiaStudio as peças de cenário usadas soltas. Uso: python3 pecas.py <kit> <saida>"""
import json, os, sys
from PIL import Image
kit, saida = sys.argv[1:3]
os.makedirs(saida, exist_ok=True)
for cena, chave, nome in [('velopark', 'arvore', 'pinheirinho'), ('velopark', 'dist_201#0', 'placa_201'),
                          ('velopark', 'faixa_chegada#0', 'faixa_chegada'), ('reta_011', 'largador', 'lanterna')]:
    x, y, w, h = json.load(open(f'{kit}/cena_{cena}.json'))['pecas'][chave]
    Image.open(f'{kit}/cena_{cena}.png').convert('RGBA').crop((x, y, x + w, y + h)).save(f'{saida}/{nome}.png')
