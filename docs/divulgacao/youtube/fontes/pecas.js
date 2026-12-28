// Monta uma peça: pecas.html?op=a|b|c&peca=banner|foto|thumb&n=0..2
const q=new URLSearchParams(location.search),op=q.get('op')||'a',peca=q.get('peca')||'banner',n=+(q.get('n')||0);
const P=document.getElementById('p');
const T={banner:[2560,1440],foto:[800,800],thumb:[1280,720]}[peca];
P.style.width=T[0]+'px';P.style.height=T[1]+'px';
const h=s=>P.insertAdjacentHTML('beforeend',s);
// carro: centro x, chão y, escala (inteira = pixel nítido). o: {vira,linha,sombra,filtro}
function carro(id,x,y,k,o={}){const c=CARROS[id],s=o.linha?'_linha':'',m=96*k,W=c.w*k,H=c.h*k,R=c.wh*k,px=c.pivot[0]*k;
 const roda=a=>`<img class="abs" src="arte/carros/${id}_wheel${s}.png" style="width:${R}px;left:${px+a[0]*m-R/2}px;top:${H-a[1]*m-R/2}px">`;
 return `<div class="abs" style="left:${x-px}px;top:${y-H}px;width:${W}px;height:${H}px;transform-origin:${px}px 50%;${o.vira?'transform:scaleX(-1);':''}${o.filtro?'filter:'+o.filtro+';':''}${o.css||''}">
 ${o.sombra===0?'':`<div class="abs" style="left:4%;right:4%;bottom:${-7*k}px;height:${14*k}px;border-radius:50%;background:rgba(0,0,0,${o.sombra||.5})"></div>`}
 <img class="abs" src="arte/carros/${id}_body${s}.png" style="width:${W}px;left:0;top:0;max-width:none">${roda(c.rear)}${roda(c.front)}</div>`}
const fumaca=(x,y,k,qt,esp)=>{let r=7,s='';const f=()=>(r=(r*16807)%2147483647)/2147483647;for(let i=0;i<qt;i++){const z=(3+f()*6)*k*2;s+=`<img class="abs" src="arte/smoke.png" style="width:${z*16/8}px;left:${x-f()*esp*k}px;top:${y-z-f()*50*k}px;opacity:${.35+f()*.45}">`}return s};
const logo=(x,y,w)=>`<img src="../../racha-brasil-logo.png" style="left:${x}px;top:${y}px;width:${w}px;image-rendering:auto">`;
const tit=(x,y,sz,ls,o='')=>`<div class="t" style="left:${x}px;top:${y}px;font-size:${sz}px;${o}">${ls}</div>`;
const faixa=(x,y,sz,t,c='',o='')=>`<div class="fx ${c}" style="left:${x}px;top:${y}px;font-size:${sz}px;padding:.14em .55em .2em;line-height:1;${o}"><span>${t}</span></div>`;
const riscos=(x,y,w,k=1)=>[0,1,2].map(i=>`<div style="left:${x+[60,0,90][i]*k}px;top:${y+i*36*k}px;width:${w-[60,0,90][i]*k}px;height:${13*k}px;background:linear-gradient(90deg,transparent,#38c7ff)"></div>`).join('');
// pinheirinho grande: ac = quais acesas (0..3 âmbar/âmbar/âmbar/verde)
function pinheiro(x,y,k,ac,cols=2){const cor=['#ffb020','#ffb020','#ffb020','#39e07a'],ap=['#3b2a0c','#3b2a0c','#3b2a0c','#0c3319'];let s=`<div style="left:${x}px;top:${y}px;width:${(cols*34+14)*k}px;height:${(4*34+18)*k}px;background:#10141f;border:${3*k}px solid #05070f;box-shadow:inset 0 ${3*k}px 0 #ffc430">`;
 for(let i=0;i<4;i++)for(let c=0;c<cols;c++){const on=ac.includes(i);s+=`<div class="abs lamp" style="left:${(6+c*34)*k}px;top:${(9+i*34)*k}px;width:${26*k}px;height:${26*k}px;background:${on?`radial-gradient(circle at 42% 38%,#fff 0 12%,${cor[i]} 38%)`:ap[i]};border:${2.5*k}px solid #000;${on?`box-shadow:0 0 ${20*k}px ${6*k}px ${cor[i]}99`:''}"></div>`}return s+'</div>'}
const RB=(x,y,sz)=>riscos(x-sz*.36,y+sz*.12,sz*.62,sz/420)+`<div class="t" style="left:${x}px;top:${y}px;font-size:${sz}px;line-height:.8;letter-spacing:.012em"><span class="o">R</span><span class="b">B</span></div>`;

const TEMAS=[ // três formatos do canal, com dados do catálogo do jogo
 {tag:'Ficha da garagem',a:'Opalão',b:'4100',c:'135 cv · 28,5 kgfm',carro:'opalao_4100'},
 {tag:'Preparação',a:'Slick no',b:'Fusqueta?',c:'Ficou mais lento',carro:'fusqueta_1600'},
 {tag:'Devlog',a:'Do risco',b:'ao pixel',c:'Como nasce um carro',carro:'golzera_quadrado_ap'}];
const devlog=(id,x,y,k,cor,vira)=>{const c=CARROS[id];const W=c.w*k;return carro(id,x,y,k,{linha:1,sombra:0,vira,css:'clip-path:inset(-20% 50% -20% -10%);'})+carro(id,x,y,k,{vira,css:'clip-path:inset(-20% -10% -20% 50%);'})+`<div style="left:${x-4}px;top:${y-c.h*k-34}px;width:8px;height:${c.h*k+60}px;background:${cor}"></div>`};

const OP={
a:{ // Encontro no posto
 banner(){h(`<div class="fundo" style="background-image:url(arte/posto_aberto.png);background-size:2560px"></div>
  <div style="inset:0;background:radial-gradient(ellipse 760px 330px at 50% 50%,rgba(6,9,19,.97) 45%,rgba(6,9,19,.62) 75%,rgba(6,9,19,.12) 100%)"></div>`);h(logo(1280-560,540,1090))},
 foto(){h(`<div style="inset:0;background:linear-gradient(#17213d,#090e1b 60%,#05070f)"></div>`);h(RB(178,196,430));h(`<div class="fx" style="left:150px;top:566px;width:440px;height:42px"></div><div class="fx cy" style="left:606px;top:566px;width:26px;height:42px"></div>`)},
 thumb(){const t=TEMAS[n];h(`<div class="fundo" style="background-image:url(arte/posto_aberto.png);background-size:3840px;background-position:${[-1500,-300,-2350][n]}px -560px;filter:blur(3px) brightness(.62)"></div><div style="inset:0;background:linear-gradient(100deg,rgba(6,9,19,.94) 22%,rgba(6,9,19,.45) 62%,rgba(6,9,19,.1))"></div>`);
  if(n==2)h(devlog(t.carro,800,606,2.3,'#ffc430'));else h(carro(t.carro,[765,850][n],606,2.25,{sombra:.6}));
  h(tit(56,58,[178,150,158][n],`<span class="o">${t.a}</span><br><span class="b">${t.b}</span>`));h(faixa(1220,40,38,t.tag,'cy','transform:translateX(-100%) skewX(-10deg);'));h(faixa(62,630,46,t.c))}
},
b:{ // Largada
 banner(){h(`<div class="fundo" style="background-image:url(arte/velopark_banner.png);background-size:2560px;filter:brightness(1.35)"></div><div style="inset:0;background:linear-gradient(90deg,rgba(6,9,19,.96) 30%,rgba(6,9,19,.55) 50%,transparent 62%)"></div><div style="left:0;right:0;bottom:0;height:380px;background:linear-gradient(transparent,#060913 70%)"></div>`);
  h(fumaca(1385,690,1,16,110));h(carro('mavericao_v8',1545,672,1));h(fumaca(1365,900,1.1,22,190));h(carro('opalao_4100',1555,878,1));h(pinheiro(1840,560,1.45,[0,1]));h(`<div style="left:1897px;top:785px;width:14px;height:130px;background:#4a5163;border:3px solid #05070f"></div>`);h(logo(500,600,770))},
 foto(){h(`<div style="inset:0;background:radial-gradient(circle at 50% 74%,#0f4a2b,#0c1226 52%,#05070f)"></div>`);h(RB(178,170,430));['#ffb020','#ffb020','#ffb020','#39e07a'].forEach((c,i)=>h(`<div class="lamp" style="left:${170+i*122}px;top:545px;width:94px;height:94px;border:9px solid #05070f;background:radial-gradient(circle at 42% 38%,#fff 0 10%,${c} 36%);box-shadow:0 0 36px 8px ${c}88"></div>`))},
 thumb(){const t=TEMAS[n];h(`<div class="fundo" style="background-image:url(arte/velopark_largada.png);background-size:2560px;background-position:${[-300,-620,-60][n]}px -560px;filter:brightness(1.7)"></div><div style="inset:0;background:linear-gradient(rgba(6,9,19,.72) 30%,transparent 62%)"></div>`);
  if(n==1)h(fumaca(330,665,2.2,26,150));if(n==2)h(devlog(t.carro,560,650,2.4,'#38c7ff'));else h(carro(t.carro,[560,590][n],650,2.4));
  h(tit(50,46,150,`<span class="b">${t.a}</span> <span class="o">${t.b}</span>`));h(faixa(52,198,46,t.c,'cy'));h(pinheiro(1096,262,2.05,[[0,1,2],[3],[0]][n]));h(faixa(1232,198,38,t.tag,'','transform:translateX(-100%) skewX(-10deg);'));}
},
c:{ // Catálogo da oficina
 banner(){h(`<div style="inset:0;background:#ffc430"></div>`);
  h(`<div style="left:-100px;top:0;width:2760px;height:400px;background:#f29a1f"></div><div style="left:-100px;top:1040px;width:2760px;height:400px;background:#f29a1f"></div>`);
  [['brasilinha_1600',240,300],['chevettinho_sr',720,300],['monzao_sr',2010,300],['cento_quarentinha_rallye',2440,300],['mavericao_v8',150,1300],['uninho_bota',590,1300],['corcelao_gt',1820,1300],['uninho_turbo',2290,1300]].forEach(c=>h(carro(...c,1,{sombra:.2})));
  h(`<div style="left:905px;top:-40px;width:750px;height:1520px;background:#090e1b;transform:skewX(-10deg)"></div><div style="left:870px;top:-40px;width:18px;height:1520px;background:#090e1b;transform:skewX(-10deg)"></div><div style="left:1672px;top:-40px;width:18px;height:1520px;background:#38c7ff;transform:skewX(-10deg)"></div>`);
  h(carro('fusqueta_1600',640,800,1,{sombra:.3}));h(carro('miurao_saga',170,800,1,{sombra:.3}));h(carro('opalao_4100',1935,800,1,{sombra:.3}));h(carro('golzera_quadrado_ap',2400,800,1,{sombra:.3}));h(logo(935,610,700))},
 foto(){h(`<div style="inset:0;background:#ffc430"></div><div style="left:-100px;top:470px;width:1000px;height:400px;background:#090e1b;transform:rotate(-6deg)"></div>`);h(carro('fusqueta_1600',400,560,1.72,{sombra:0}))},
 thumb(){const t=TEMAS[n];h(`<div style="inset:0;background:#ffc430"></div><div style="left:-120px;top:430px;width:1520px;height:420px;background:#090e1b;transform:rotate(-3deg)"></div>`);
  if(n==2)h(devlog(t.carro,800,606,2.3,'#38c7ff'));else h(carro(t.carro,[765,850][n],606,2.25,{sombra:.7}));
  h(`<div style="left:52px;top:44px;font-size:${[182,152,160][n]}px;line-height:.84;color:#090e1b;text-transform:uppercase;white-space:nowrap">${t.a}<br>${t.b}</div>`);h(faixa(1232,40,38,t.tag,'esc','transform:translateX(-100%) skewX(-10deg);'));h(faixa(56,632,46,t.c,'cy'))}
}};
OP[op][peca]();
