"""Apaga o telefone da placa "Guincho Já" nos quadros da pista (o número pode existir de verdade).
Uso: limpar_cena.py <pasta com os quadros>"""
import sys, glob, numpy as np
from PIL import Image
for f in glob.glob(sys.argv[1] + '/*.png'):
    a = np.asarray(Image.open(f).convert('RGB')).copy()
    laranja = (a[..., 0] > 235) & (abs(a[..., 1].astype(int) - 134) < 22) & (a[..., 2] < 50)
    # colunas da placa: laranja na faixa livre logo abaixo da borda de cima
    col = laranja[268:276].mean(0) > .8
    xs = np.flatnonzero(col)
    if len(xs) < 20: continue
    cor = np.median(a[268:276][laranja[268:276]], axis=0)
    # cada placa é um trecho seguido, com pequenas falhas de textura no meio
    for placa in np.split(xs, np.flatnonzero(np.diff(xs) > 40) + 1):
        # os 70 px da esquerda são o desenho da placa; o telefone vem depois
        ini = placa[0] + (70 if placa[0] > 0 else 0)
        a[300:319, ini:placa[-1] + 1] = cor
    Image.fromarray(a).save(f)
