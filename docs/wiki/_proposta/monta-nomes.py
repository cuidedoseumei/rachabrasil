# Lê nomes-dos-carros.txt e gera a página de escolha e a tabela em Markdown. Uso: python3 monta-nomes.py <pasta da página>
import json,os,sys,shutil
D=os.path.dirname(os.path.abspath(__file__));W=os.path.dirname(D);O=sys.argv[1]
C={c['id']:c for c in json.load(open(W+'/_ferramentas/dados/carros.json'))}
A=json.load(open(W+'/_ferramentas/nomes.json'))
L=[l.strip().split('|') for l in open(D+'/nomes-dos-carros.txt') if l.strip()]
ids=[l[0] for l in L];assert sorted(ids)==sorted(C),(set(C)-set(ids),[i for i in ids if ids.count(i)>1])
for k,n in((1,'A'),(2,'B')):
    v=[l[k] for l in L];assert len(set(v))==len(v),[x for x in v if v.count(x)>1]
at={C[i]['name'] for i in C}
for l in L:
    assert l[3] in 'ABM'
    for x in l[1:3]: assert x not in at or x==C[l[0]]['name'],x
G=[(1,'Trocar primeiro','Trazem o nome real quase inteiro, uma versão famosa ou uma marca registrada.'),(2,'Trocar também','São variações próximas do nome real, quase todas com uma sigla de versão.'),(3,'Tirar só a sigla','Fusqueta, Chevettão, Opalão e Golzera são os nomes que você citou como fictícios. Sugiro manter a base.')]
dados=[[l[0],C[l[0]]['name'],l[1],l[2],l[3],int(l[4]),l[5],C[l[0]]['year']] for l in L]
h=open(D+'/nomes-molde.html').read().replace('/*D*/','const D='+json.dumps(dados,ensure_ascii=False)+',G='+json.dumps(G,ensure_ascii=False)+';')
os.makedirs(O+'/img/carros',exist_ok=True);open(O+'/nomes.html','w').write(h)
for i in ids:shutil.copy(W+f'/img/carros/{A[i]["arquivo"]}.png',O+f'/img/carros/{i}.png')
m=['# Sugestões de nomes para os 61 carros\n','Nada disto está no jogo ainda. A: parecido com o nome atual. B: nome totalmente novo. Em negrito, a sugestão recomendada.\n']
for g,t,x in G:
    m+=[f'\n## {t}\n',x+'\n','| Nome atual | A | B | Por que trocar |','|---|---|---|---|']
    for l in L:
        if int(l[4])==g:
            f=lambda s,k:f'**{s}**' if l[3]==k else s
            m.append(f"| {f(C[l[0]]['name'],'M')} | {f(l[1],'A')} | {f(l[2],'B')} | {l[5]} |")
open(D+'/nomes-dos-carros.md','w').write('\n'.join(m)+'\n')
from collections import Counter;print(Counter(l[3] for l in L),Counter(l[4] for l in L))
