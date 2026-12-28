"""Confere os roteiros: tempo contínuo, narração que cabe no tempo (até 2,7 palavras/s) e limites do YouTube."""
import re, sys, glob, os
erros = 0; aqui = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'roteiros'); seg = lambda t: int(t.split(':')[0]) * 60 + int(t.split(':')[1])
def ruim(*a):
    global erros; erros += 1; print('!', *a)
for f in sorted(glob.glob(aqui + '/*.md')):
    s = open(f).read(); nome = os.path.basename(f)
    for bloco in re.split(r'\n## Short ', s):
        ant = 0; tot = pal = 0
        for a, b, cena, nar, mat in re.findall(r'^\| (\d+:\d\d) a (\d+:\d\d) \| (.*?) \| (.*?) ?\| (.*?) \|$', bloco, re.M):
            d = seg(b) - seg(a); n = len(nar.split())
            if seg(a) != ant: ruim(nome, a, 'não continua de', ant)
            if 'trailer' not in nome and n / d > 2.75: ruim(nome, a, f'{n} palavras em {d} s = {n/d:.1f}/s')
            if not re.search('ARTE|GRAVAÇÃO', mat): ruim(nome, a, 'sem material')
            ant = seg(b); pal += n
        m = re.search(r'Duração(?: \|)? (\d+:\d\d)', bloco)
        if ant and (not m or seg(m[1]) != ant): ruim(nome, bloco[:30], 'duração', m and m[1], '!=', ant)
        if ant: print(f'{nome[:28]:28} {bloco[:1] if "shorts" in nome else "":2} {ant:4} s {pal:4} palavras')
    for t in re.findall(r'## Título\n\n(.*)', s) + re.findall(r'\*\*Título:\*\* (.*)', s):
        if len(t) > 100: ruim(nome, 'título com', len(t))
    for t in re.findall(r'## Tags\n\n(.*)', s) + re.findall(r'\*\*Tags:\*\* (.*)', s):
        if len(t) > 500: ruim(nome, 'tags com', len(t))
    cap = re.search(r'Capítulos\n((?:\d+:\d\d .*\n)+)', s)
    if cap:
        c = [seg(l.split()[0]) for l in cap[1].splitlines()]; ini = {seg(a) for a in re.findall(r'^\| (\d+:\d\d) a', s, re.M)}
        if c[0] or len(c) < 3 or any(y - x < 10 for x, y in zip(c, c[1:])): ruim(nome, 'capítulos', c)
        if not set(c) <= ini: ruim(nome, 'capítulo fora de cena', sorted(set(c) - ini))
        if [l.strip() for l in cap[1].splitlines()] != [l.strip() for l in re.search(r'## Capítulos\n\n(.*)', s)[1].split('·')]: ruim(nome, 'capítulos diferentes')
sys.exit(1 if erros else 0)
