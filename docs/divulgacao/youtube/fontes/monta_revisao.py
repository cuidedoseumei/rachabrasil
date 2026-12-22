"""Junta os roteiros em revisao/roteiros.json, lido pela página revisao/pecas.html."""
import re, json, glob, os
Y = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); saida = []
linhas = lambda s: [list(map(str.strip, l)) for l in re.findall(r'^\| (\d+:\d\d a \d+:\d\d) \| (.*?) \| (.*?) ?\| (.*?) \|$', s, re.M)]
for f in sorted(glob.glob(Y + '/roteiros/0*.md')):
    s = open(f).read(); sec = lambda n: (re.search(r'\n## ' + n + r'\n\n(.*?)(?=\n## |\Z)', s, re.S) or [0, ''])[1].strip()
    meta = re.findall(r'^\| ([^|\-\d][^|]*?) \| (.*?) \|$', s.split('\n## ')[0], re.M); rot = re.search(r'\n## Roteiro[^\n]*\n(.*?)(?=\n## )', s, re.S)[1]
    desc = re.search(r'```\n(.*?)\n```(.*)', sec('Descrição'), re.S)
    saida.append(dict(tipo='video', nome=re.match(r'# (.*)', s)[1], meta=[m for m in meta if m[0] != 'Thumbnail'], thumb=re.search(r'thumbnails/(\S+?\.png)', s)[1], linhas=linhas(rot), nota=' '.join(l for l in rot.splitlines() if l.strip() and l[0] != '|'), titulo=sec('Título'), desc=desc[1], tags=sec('Tags')))
s = open(Y + '/roteiros/shorts.md').read(); fim = re.search(r'```\n(.*?)\n```', s, re.S)[1]
for b in s.split('\n## ')[1:]:
    item = lambda n: re.search(r'\*\*' + n + r':\*\* (.*)', b)[1]; info = b.splitlines()[2].replace('**', '')
    saida.append(dict(tipo='short', nome=b.splitlines()[0], meta=[p.split(': ', 1) if ': ' in p else ['Duração', p.split()[-1]] for p in info.split(' · ')], linhas=linhas(b), nota=' '.join(l for l in b.splitlines()[3:] if l.strip() and l[0] not in '|-'), titulo=item('Título'), desc=item('Descrição') + '\n\n' + fim, tags=item('Tags')))
json.dump(saida, open(Y + '/revisao/roteiros.json', 'w'), ensure_ascii=False, indent=0); print(len(saida), 'roteiros')
