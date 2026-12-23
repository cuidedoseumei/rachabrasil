// Desenho dos vídeos num canvas 1080 x 1920. Tudo é função do tempo t (s), então cada quadro sai sempre igual.
const W=1080,H=1920,K={n:'#090e1b',d:'#ffc430',c:'#38c7ff',t:'#edf5ff',p:'#1a1300'};
const cv=document.querySelector('canvas'),g=cv.getContext('2d');
const _i={};const img=u=>_i[u]??=new Promise((ok,no)=>{const i=new Image();i.onload=()=>ok(i);i.onerror=()=>no(Error(u));i.src=u});
const cl=(x,a=0,b=1)=>Math.min(b,Math.max(a,x)),pr=(t,a,b)=>cl((t-a)/(b-a)),mix=(a,b,k)=>a+(b-a)*k;
const out3=k=>1-(1-k)**3,in2=k=>k*k,io=k=>k<.5?2*k*k:1-(2-2*k)**2/2,back=k=>1+2.7*(k-1)**3+1.7*(k-1)**2;
const CARROS={
 fusqueta_1600:{n:1,nome:'Fusqueta 1600',sub:'1974 · motor a ar · 1.6 · 54 cv',ceu:['#38c7ff','#bfeaff']},
 chevettao_tubarao:{n:2,nome:'Chevettão Tubarão',sub:'1974 · tração traseira · 1.4 · 62 cv',ceu:['#2a4fa0','#7fa4ea']},
 opalao_4100:{n:3,nome:'Opalão 4100',sub:'1975 · 6 cilindros em linha · 4.1 · 135 cv',ceu:['#38c7ff','#bfeaff']},
 mavericao_v8:{n:5,nome:'Mavericão V8',sub:'1974 · 8 cilindros em V · 5.0 · 142 cv',ceu:['#0d1a3c','#2f4f96']}};
let PECAS;
async function pronto(){await Promise.all([document.fonts.load('italic 900 50px BC'),document.fonts.load('600 50px BS')]);PECAS=Object.fromEntries((await (await fetch('/carros/cars.json')).json()).map(c=>[c.id,c]))}
// carro em pé sobre (x,y), escala s, ang = metros andados, tremor em px do desenho, empina em rad
async function carro(id,x,y,s,{m=0,tremor=0,empina=0}={}){const c=PECAS[id],b=await img(`/carros/${id}_body.png`),r=await img(`/carros/${id}_wheel.png`),u=c.ppu;
 g.save();g.translate(x,y);g.scale(s,s);g.imageSmoothingEnabled=s<1.1;
 g.save();g.translate(c.rear[0]*u,-c.rear[1]*u);g.rotate(-empina);g.translate(-c.rear[0]*u,c.rear[1]*u);
 g.drawImage(b,-c.pivot[0],-b.height+c.pivot[1]+tremor);g.restore();
 for(const [k,e] of [['r',c.rear],['f',c.front]]){g.save();g.translate(c.rear[0]*u,-c.rear[1]*u);if(k=='f')g.rotate(-empina);g.translate((e[0]-c.rear[0])*u,-(e[1]-c.rear[1])*u);g.rotate(m/c.rear[1]);g.drawImage(r,-r.width/2,-r.height/2);g.restore()}
 g.restore()}
function txt(s,x,y,f,cor,o={}){g.save();g.font=o.bs?`600 ${f}px BS`:`italic 900 ${f}px BC`;g.textAlign=o.al||'left';g.textBaseline='alphabetic';g.globalAlpha*=o.a??1;if(!o.bs)s=s.toUpperCase();
 if(o.max){const w=g.measureText(s).width;if(w>o.max)g.font=g.font.replace(/[\d.]+px/,f*o.max/w+'px')}
 if(o.borda){g.lineJoin='round';g.lineWidth=f*.2;g.strokeStyle=o.borda;g.strokeText(s,x,y)}g.fillStyle=cor;g.fillText(s,x,y);g.restore()}
function sombra(b,y,c='#0008'){g.shadowBlur=b;g.shadowOffsetY=y;g.shadowColor=c}
function ouro(x,y,w,h){const q=g.createLinearGradient(0,y,0,y+h);q.addColorStop(0,'#ffe07a');q.addColorStop(.45,K.d);q.addColorStop(1,'#f28f1c');g.fillStyle=q;g.fillRect(x,y,w,h)}
async function logo(y,w=820,a=1){const l=await img('/logo.png');g.save();g.globalAlpha*=a;sombra(26,8,'#000a');g.drawImage(l,(W-w)/2,y,w,w*l.height/l.width);g.restore()}
// verso da figurinha
async function verso(w,h){g.fillStyle='#fff';g.fillRect(-w/2,-h/2,w,h);g.fillStyle='#0f1a36';g.fillRect(-w/2+22,-h/2+22,w-44,h-44);g.save();g.beginPath();g.rect(-w/2+22,-h/2+22,w-44,h-44);g.clip();g.strokeStyle='#1b2c58';g.lineWidth=36;for(let i=-w-h;i<w+h;i+=96){g.beginPath();g.moveTo(i,-h/2);g.lineTo(i-h*.4,h/2);g.stroke()}g.restore();
 const l=await img('/logo.png'),lw=w*.74;g.drawImage(l,-lw/2,-lw*l.height/l.width/2,lw,lw*l.height/l.width)}
// frente: cena(w,h) desenha dentro da janela com a origem no canto de cima
async function frente(id,w,h,cena,o={}){const c=CARROS[id],b=Math.round(w*.03),rod=Math.round(h*.2),jw=w-2*b,jh=h-2*b-rod;
 g.fillStyle='#fff';g.fillRect(-w/2,-h/2,w,h);g.save();g.translate(-w/2+b,-h/2+b);g.beginPath();g.rect(0,0,jw,jh);g.clip();await cena(jw,jh);if(!o.semNum)txt('Nº '+c.n,22,74,w*.076,'#fff');g.restore();
 const nome=o.nome??c.nome,sub=o.sub??c.sub;txt(nome,-w/2+b,h/2-rod+rod*.52-b*.4,w*.13,'#10182c',{max:jw});txt(sub,-w/2+b,h/2-b-rod*.1,w*.042,'#10182c',{bs:1,max:jw})}
function ceu(id,w,h,m=0,linhas=0){const c=CARROS[id].ceu,q=g.createLinearGradient(0,0,0,h*.62);q.addColorStop(0,c[0]);q.addColorStop(1,c[1]);g.fillStyle=q;g.fillRect(0,0,w,h);
 g.fillStyle='#3a4152';g.fillRect(0,h*.62,w,h*.38);
 if(linhas){g.save();g.globalAlpha*=linhas;for(let i=0;i<9;i++){const L=120+(i*67)%180,x=w-((m*150*(1+i%3*.35)+i*311)%(w+L));g.fillStyle='#ffffffb0';g.fillRect(x,h*(.08+.058*i),L,5)}g.restore()}
 g.fillStyle=K.d;for(let i=-1;i<6;i++){const x=i*260-(m*190)%260;g.fillRect(x,h*.9,130,12)}}
function fumaca(x,y,t,ini,f=1){for(let i=0;i<16;i++){const n=t-ini-i*.045;if(n<0||n>1.1)continue;const k=n/1.1;g.save();g.globalAlpha=.5*(1-k);g.fillStyle=i%2?'#f2f5fa':'#d3dae6';const r=(16+70*k)*f,q=10*f;const X=x-(60+330*k)*f+Math.sin(i*7)*16*f,Y=y-(18+120*k+((i*37)%30))*f;for(let a=-r;a<r;a+=q)for(let b=-r;b<r;b+=q)if(a*a+b*b<r*r)g.fillRect(Math.round((X+a)/q)*q,Math.round((Y+b)/q)*q,q,q);g.restore()}}
