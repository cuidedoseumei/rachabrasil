"""Apaga os telefones das placas "Guincho Já" e "Turbão Peças" nos quadros da pista (os números podem existir de verdade).
Uso: limpar_cena.py <pasta com os quadros>. Pode rodar mais de uma vez."""
import sys, glob, numpy as np
from PIL import Image
LARGURA, DESENHO = 304, 70  # px da placa inteira e do desenho à esquerda, que fica
CORES = [((250, 140, 20), 24, 303), ((250, 200, 30), 26, 300)]  # cor da placa, tolerância, 1ª linha do telefone
def limpa(f):
    a = np.asarray(Image.open(f).convert('RGB')).copy(); mudou = 0
    for cor, tol, y in CORES:
        ig = (abs(a.astype(int) - cor) < tol).all(2)
        xs = np.flatnonzero(ig[268:276].mean(0) > .7)
        if not len(xs): continue
        for p in np.split(xs, np.flatnonzero(np.diff(xs) > 40) + 1):
            if len(p) < 8: continue
            ini, fim = p[0], p[-1] + 1
            if fim > a.shape[1] - 40: fim = a.shape[1]
            corta = max(0, fim - LARGURA + DESENHO) if ini < 6 else ini + DESENHO
            if fim <= corta: continue
            z = a[y:321, corta:fim]; mudou += 1
            # na amarela o número é vermelho e encosta no Ç: apaga só o vermelho
            so = (z[..., 0] > 170) & (z[..., 1] < 165) & (z[..., 2] < 90) if cor[1] == 200 else np.arange(len(z))[:, None] < 16 + 0 * z[..., 0]
            z[so] = np.median(a[268:276][ig[268:276]], axis=0)
    if mudou: Image.fromarray(a).save(f)
if __name__ == '__main__':
    for f in sorted(glob.glob(sys.argv[1] + '/*.png')): limpa(f)
