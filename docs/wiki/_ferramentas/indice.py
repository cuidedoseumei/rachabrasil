# Refaz docs/wiki/README.md (o índice) e confere os links entre artigos. Uso: python3 docs/wiki/_ferramentas/indice.py
import glob,re,os
W=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))+'/'
sec=[('primeiros-passos','Primeiros passos'),('corrida','A corrida'),('numeros','Lendo os números'),('conceitos','Conceitos de preparação'),('oficina','Oficina'),('injecao','Injeção programável'),('guias','Guias práticos'),('carreira','Carreira e economia'),('carros','Carros'),('pistas','Pistas'),('glossario','Glossário'),('faq','Perguntas frequentes')]
velho=open(W+'README.md').read();out=[velho[:velho.index('\n## ')].rstrip()+'\n']
for d,n in sec:
    fs=[]
    for f in glob.glob(W+d+'/*.md'):
        s=open(f).read();g=lambda k:re.search(k+r': (.*)',s).group(1)
        fs.append((float(g('ordem')),g('titulo'),f[len(W):],g('resumo')))
    fich=[x for x in fs if d in('carros','pistas') and not re.search('/(comparacao|catalogo)',x[2])]
    out.append(f'\n## {n}\n');out+=[f'- [{t}]({p}): {r}' for _,t,p,r in sorted(x for x in fs if x not in fich)]
    if fich:out.append('- Fichas: '+', '.join(f'[{t}]({p})' for _,t,p,_ in sorted(fich,key=lambda x:x[1])))
open(W+'README.md','w').write('\n'.join(out)+'\n\n'+velho[velho.index('## Como manter'):])
bad=0
for f in [W+'README.md']+[f for d,_ in sec for f in glob.glob(W+d+'/*.md')]:
    for u in re.findall(r'\]\(([^)#]+)\)',open(f).read()):
        if not u.startswith('http') and not os.path.exists(os.path.join(os.path.dirname(f),u)):bad+=1;print('QUEBRADO',f[len(W):],u)
print('links quebrados:',bad)
