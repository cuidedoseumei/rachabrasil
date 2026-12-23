// Monta a wiki navegável (uma página só) a partir dos arquivos .md.
// Uso: node docs/wiki/_ferramentas/pagina.mjs <pasta de saída>   → <pasta>/wiki.html + <pasta>/img + arquivos.json
import {readFileSync,writeFileSync,readdirSync,mkdirSync,cpSync,existsSync} from 'node:fs';
import {join,dirname,normalize,basename} from 'node:path';
import {fileURLToPath} from 'node:url';
import {specs,desenha,CORES} from './graficos.mjs';import {le} from './nomes.mjs';
const W=join(dirname(fileURLToPath(import.meta.url)),'..'),OUT=process.argv[2];
if(!OUT){console.error('Diga a pasta de saída.');process.exit(1)}
// slug, nome, cor, texto escuro sobre a cor?, descrição
const SEC=[['primeiros-passos','Primeiros passos','#1f8a43',0,'O que é o jogo, os modos, os botões e a primeira corrida.'],['corrida','A corrida','#c91f26',0,'Do burnout ao freio, fase por fase.'],['numeros','Lendo os números','#ffd21f',1,'Papeleta, datalogger e dinamômetro.'],['conceitos','Conceitos de preparação','#0b63b5',0,'Potência, peso, pneu, turbo, mistura e ponto.'],['oficina','Oficina','#f08a1a',1,'Todas as peças, com preço e efeito.'],['injecao','Injeção programável','#5b2476',0,'Mapas, largada, pressão e preparador.'],['guias','Guias práticos','#1f8a43',0,'O que comprar primeiro e como não errar.'],['carreira','Carreira e economia','#c91f26',0,'Níveis, prêmios, usados, categorias e eventos.'],['carros','Carros','#0b63b5',0,'Os 61 carros, com ficha e desenho.'],['pistas','Pistas','#f08a1a',1,'As sete pistas e como acertar em cada uma.'],['glossario','Glossário','#ffd21f',1,'Termos e gírias de A a Z.'],['faq','Perguntas frequentes','#5b2476',0,'Respostas curtas e solução de problemas.']];
const esc=s=>s.replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;').replace(/"/g,'&quot;');
const slug=s=>s.normalize('NFD').replace(/[\u0300-\u036f]/g,'').toLowerCase().replace(/[^a-z0-9]+/g,'-').replace(/^-|-$/g,'');
const imgs=new Set(),G=specs(),erros=[];
function inl(s,dir){
 s=s.replace(/<br>/g,'\u0001');s=esc(s).replace(/\u0001/g,'<br>');
 const cod=[];s=s.replace(/`([^`]+)`/g,(_,c)=>{cod.push(c);return '\u0002'+(cod.length-1)+'\u0002'});
 s=s.replace(/!\[([^\]]*)\]\(([^)]+)\)/g,(_,a,u)=>figura(a,u,dir));
 s=s.replace(/\[([^\]]+)\]\(([^)]+)\)/g,(_,t,u)=>{if(/^https?:/.test(u))return `<a href="${u}">${t}</a>`;const f=normalize(join(dir,u));if(!existsSync(join(W,f)))erros.push(dir+' → '+u);return `<a href="#${basename(f,'.md')}">${t}</a>`});
 s=s.replace(/\*\*([^*]+(?:\*(?!\*)[^*]*)*)\*\*/g,'<strong>$1</strong>').replace(/(^|[^*\w])\*([^*\s][^*]*)\*(?!\*)/g,'$1<em>$2</em>');
 return s.replace(/\u0002(\d+)\u0002/g,(_,i)=>`<code>${cod[i]}</code>`);
}
function figura(alt,u,dir){
 const f=normalize(join(dir,u)),g=/^img\/graficos\/(\w+)\.svg$/.exec(f);
 if(g){if(!G[g[1]])erros.push('gráfico '+g[1]);return `<figure class="graf" data-g="${g[1]}"></figure>`}
 if(!existsSync(join(W,f)))erros.push('imagem '+f);imgs.add(f);
 return `<img src="${f}" alt="${alt}" loading="lazy"${/carros\//.test(f)?' class="px"':''}>`;
}
function converte(md,dir){
 const L=md.split('\n');let h='',quadro='',alvo=0,i=0;const sub=[];
 const put=x=>{if(alvo)quadro+=x;else h+=x};
 const cel=l=>l.trim().replace(/^\||\|$/g,'').split('|').map(c=>c.trim());
 const ini=/^(#{1,4} |- |\d+\. |> |\||!\[|<!--)/;
 while(i<L.length){const l=L[i];let m;
  if(!l.trim()){i++;continue}
  if(m=/^<!-- quadro: (.*) -->/.exec(l)){alvo=1;quadro+=`<h2>${inl(m[1],dir)}</h2>`;i++;continue}
  if(/^<!-- \/quadro/.test(l)){alvo=0;i++;continue}
  if(/^<!--/.test(l)){i++;continue}
  if(m=/^(#{1,4}) (.*)/.exec(l)){const n=m[1].length;if(n>1){const id=slug(m[2]);sub.push([n,id,m[2].replace(/\*/g,'')]);put(`<h${n} data-h="${id}">${inl(m[2],dir)}</h${n}>`)}i++;continue}
  if(/^\|/.test(l)){const r=[];while(/^\|/.test(L[i]||''))r.push(cel(L[i++]));const c=r[0],b=r.slice(2),vaz=c.every(x=>!x);
   const num=c.map((_,k)=>k>0&&b.length&&b.every(x=>/^[\s−–+\-R$]*(\d|$|zero|grátis|–)/.test(x[k]||'')&&(x[k]||'').length<24));
   put(`<div class="tab"><table>${vaz?'':'<thead><tr>'+c.map((x,k)=>`<th${num[k]?' class="n"':''}>${inl(x,dir)}</th>`).join('')+'</tr></thead>'}<tbody>${b.map(x=>'<tr>'+x.map((y,k)=>k==0&&vaz?`<th scope="row">${inl(y,dir)}</th>`:`<td${num[k]&&!vaz?' class="n"':''}>${inl(y,dir)}</td>`).join('')+'</tr>').join('')}</tbody></table></div>`);continue}
  if(/^> /.test(l)){const r=[];while(/^>/.test(L[i]||''))r.push(L[i++].replace(/^> ?/,''));put(`<div class="dica"><p>${inl(r.join(' '),dir)}</p></div>`);continue}
  if(/^(- |\d+\. )/.test(l)){const o=/^\d/.test(l),r=[];while(i<L.length&&(o?/^\d+\. /:/^- /).test(L[i])){let t=L[i++].replace(/^(- |\d+\. )/,'');while(/^ {2,}\S/.test(L[i]||''))t+=' '+L[i++].trim();r.push(t)}const T=o?'ol':'ul';put(`<${T}>${r.map(t=>`<li>${inl(t,dir)}</li>`).join('')}</${T}>`);continue}
  if(m=/^!\[([^\]]*)\]\(([^)]+)\)\s*$/.exec(l)){const f=figura(esc(m[1]),m[2],dir);put(/^<figure/.test(f)?f:alvo?f:`<figure>${f}<figcaption>${esc(m[1])}</figcaption></figure>`);i++;continue}
  const r=[l];i++;while(i<L.length&&L[i].trim()&&!ini.test(L[i]))r.push(L[i++]);put(`<p>${inl(r.join(' '),dir)}</p>`);
 }
 return {h,quadro,sub};
}
const arts=[];
for(const [d] of SEC)for(const f of readdirSync(join(W,d)).filter(f=>f.endsWith('.md'))){
 const s=readFileSync(join(W,d,f),'utf8'),m=/^---\n([\s\S]*?)\n---\n/.exec(s),v=k=>new RegExp('^'+k+': (.*)$','m').exec(m[1])[1];
 const c=converte(s.slice(m[0].length),d);
 arts.push({s:basename(f,'.md'),d,t:v('titulo'),r:v('resumo'),o:+v('ordem'),...c});
}
arts.sort((a,b)=>SEC.findIndex(s=>s[0]==a.d)-SEC.findIndex(s=>s[0]==b.d)||a.o-b.o||a.t.localeCompare(b.t));
const ids=[...arts.map(a=>a.s),...SEC.map(s=>s[0])],dup=ids.filter((x,i)=>ids.indexOf(x)!=i);if(dup.length)erros.push('nome repetido: '+dup);
const DR={FWD:'Dianteira',RWD:'Traseira',AWD:'Integral'},NV=['','Estreante','Amador','Regional','Nacional','Elite','Lenda'];
const carros=le('carros').map(c=>[c.id,c.name,c.price,c.tier,DR[c.drive],Math.round(c.cv),+c.t201.toFixed(2)]);
['img/capa.webp'].forEach(x=>imgs.add(x));
if(erros.length){console.error('ERROS\n'+erros.join('\n'));process.exit(1)}
const js=o=>JSON.stringify(o).replace(/</g,'\\u003c');
const molde=readFileSync(new URL('./pagina-molde.html',import.meta.url),'utf8');
const tile=s=>`<a class="lona" href="#${s[0]}" style="--c:${s[2]};--t:${s[3]?'#14161a':'#fff'}"><strong>${s[1]}</strong><span>${s[4]}</span></a>`;
const html=molde.replace('/*DADOS*/',()=>`const A=${js(arts)},SEC=${js(SEC)},CARROS=${js(carros)},NV=${js(NV)},G=${js(G)},CORES=${js(CORES)};\n${desenha.toString()}`).replace('<!--LONAS-->',()=>SEC.map(tile).join(''));
// Página completa: o molde começa no <title> e no <style>; aqui ganha cabeçalho e corpo.
const corte=html.indexOf('</style>')+8,cabeca='<!DOCTYPE html>\n<html lang="pt-BR"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1,viewport-fit=cover">\n<style>html{padding-top:env(safe-area-inset-top,0px);padding-bottom:env(safe-area-inset-bottom,0px)}img{max-width:100%}</style>\n';
mkdirSync(OUT,{recursive:true});writeFileSync(join(OUT,'index.html'),cabeca+html.slice(0,corte)+'</head><body>'+html.slice(corte)+'</body></html>');
for(const f of imgs){mkdirSync(dirname(join(OUT,f)),{recursive:true});cpSync(join(W,f),join(OUT,f))}
writeFileSync(join(OUT,'arquivos.json'),JSON.stringify(Object.fromEntries([...imgs].map(f=>[f,f]))));
console.log(arts.length+' artigos, '+imgs.size+' imagens, '+(html.length/1024|0)+' KB');
