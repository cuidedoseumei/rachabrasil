// Amostras de estilo do vídeo 1: o mesmo trecho de 8,5 s em três tratamentos.
const ID='fusqueta_1600',LIGA=3.3,LARGA=5,A=8;
const andou=t=>t<LARGA?0:.5*A*(t-LARGA)**2;
const treme=t=>t<LIGA?0:Math.sin(t*61)*(t<LARGA?1.4:.8);
function chegada(t){const k=pr(t,0,.45);return{s:mix(1.7,1,out3(k)),a:pr(t,0,.15),flip:Math.cos(Math.PI*io(pr(t,.95,1.45))),cola:Math.sin(pr(t,1.75,2.05)*Math.PI)}}
async function cartao(t,x,y,w,h,rot,cena,o={}){const c=chegada(t);g.save();g.globalAlpha=c.a;g.translate(x,y);g.rotate(rot);const s=c.s*(1-.05*c.cola)*(o.z||1);
 const f=o.flip??c.flip;g.scale(s*Math.max(.02,Math.abs(f)),s);g.save();sombra(t<1.8?60:34,t<1.8?46:20,o.som||'#6b430088');g.fillStyle='#fff';g.fillRect(-w/2,-h/2,w,h);g.restore();
 if(f>0)await verso(w,h);else await frente(ID,w,h,cena,o);g.restore()}
const falas=(t,cor,o={},fim=5.2)=>{const f=(s,a,b,y)=>{const k=pr(t,a,a+.18)*(1-pr(t,b-.15,b));if(k>0)txt(s,W/2,y,118,cor,{al:'center',a:k,max:940,...o})};
 f('Lembra dessa sensação?',.25,2.9,390);f('E se ele andasse?',3.1,fim,390)};
const CENA=(t,mult=1)=>async(w,h)=>{const m=andou(t)*mult;ceu(ID,w,h,m,pr(t,LARGA,LARGA+.6));const s=w*.93/PECAS[ID].ppu/3.96;const x=w/2+mix(0,18,pr(t,LARGA,8.5));
 if(t>LARGA)fumaca(x-1.1*96*s,h*.8,t,LARGA,s*.7);await carro(ID,x,h*.8,s,{m:andou(t),tremor:treme(t),empina:.035*Math.sin(pr(t,LARGA,LARGA+1)*Math.PI)})};

// A: tudo acontece dentro da página do álbum
async function A1(t){g.fillStyle=K.d;g.fillRect(0,0,W,H);const z=mix(1,1.13,io(pr(t,LIGA,LARGA+.8)));g.save();g.translate(W/2,1010);g.scale(z,z);g.translate(-W/2,-1010);
 g.strokeStyle='#a86a00';g.lineWidth=7;g.setLineDash([26,18]);for(const [x,y] of [[70,560],[-900,560],[1040,560],[70,1510],[70,-640]])g.strokeRect(x+10,y,920,890);g.setLineDash([]);
 await cartao(t,W/2,1005,900,860,-.03,CENA(t));g.restore();falas(t,K.p);if(t>5.3)txt('Álbum da arrancada',W/2,390,128,K.p,{al:'center',max:940,a:pr(t,5.3,5.5)});await logo(1560,560)}

// B: a moldura abre e a figurinha vira a pista do jogo, em tela cheia
async function B1(t){const k=io(pr(t,LARGA-.35,LARGA+.35));const q=Math.min(99,Math.max(0,Math.round((t-LARGA)*30)));
 const pista=async(w,h)=>{ // janela centrada no carro; esc = px por px do cenário
  const e=h/mix(435,883,k),f=await img(`/corrida/${String(q).padStart(3,'0')}.png`),cx=mix(785,785,k),y0=mix(285,0,k);g.imageSmoothingEnabled=false;g.drawImage(f,w/2-cx*e,-y0*e,1570*e,883*e);
  const chao=(883-249.6-y0)*e,x=w/2+mix(0,30,k);if(t>LARGA)fumaca(x-1.1*96*e,chao,t,LARGA,e*.8);await carro(ID,x,chao,e*mix(1,1,k),{m:andou(t),tremor:treme(t),empina:.035*Math.sin(pr(t,LARGA,LARGA+1)*Math.PI)})};
 g.fillStyle=K.d;g.fillRect(0,0,W,H);const w=mix(900,W*1.08,k),h=mix(860,H*1.46,k);
 await cartao(t,W/2,mix(1005,H*.615,k),w,h,mix(-.03,0,k),pista,{semNum:k>.5});falas(t,K.p,{},4.72);
 if(k>.9)txt('Fusqueta 1600',W/2,400,138,'#fff',{al:'center',borda:K.n,max:960,a:pr(t,5.4,5.6)});if(k<.6)await logo(1560,560,1-k*1.7);else await logo(1500,640,pr(t,5.4,5.7))}

// C: noite, figurinha girando no foco de luz; o carro salta dela para a faixa dourada
async function C1(t){const q=g.createRadialGradient(W/2,980,60,W/2,980,1050);q.addColorStop(0,'#24468c');q.addColorStop(.55,'#101c3b');q.addColorStop(1,K.n);g.fillStyle=q;g.fillRect(0,0,W,H);
 const v=pr(t,LARGA,LARGA+.5),m=andou(t);for(let i=0;i<26;i++){const L=160+(i*97)%420,sp=(.35+i%4*.2),x=W-((t*260*sp+m*170*sp+i*397)%(W+L*2));g.globalAlpha=.1+.4*v*(i%3?0.6:1);g.fillStyle=i%5?K.c:K.d;g.fillRect(x,500+(i*173)%980,L*(1+v),i%3?5:9)}g.globalAlpha=1;
 if(t>LARGA+.15){g.save();g.globalAlpha=.9*pr(t,LARGA+.15,LARGA+.5);const x=W/2-((t-LARGA)*22);txt('Fusqueta',x+25,960,270,'#ffffff',{al:'center'});txt('1974',x+25,730,230,K.c,{al:'center'});g.restore()}
 const yb=1300;g.save();g.translate(mix(W+200,0,out3(pr(t,LARGA-.5,LARGA))),0);g.transform(1,0,-.25,1,325,0);ouro(-80,yb-16,W+500,120);g.fillStyle='#1a130044';for(let i=0;i<9;i++)g.fillRect(i*220-(m*190)%220,yb+40,110,12);g.restore();
 const giro=t<LARGA-.4?-Math.cos(Math.PI*2*in2(1-pr(t,0,1.7))*1.5):-1,sai=in2(pr(t,LARGA-.05,LARGA+.55));
 const salto=pr(t,LARGA-.35,LARGA),dentro=salto<=0;
 if(sai<1){g.save();g.translate(-sai*1300,0);const c=CENA(t);await cartao(t,W/2,980,860,840,.03,dentro?c:async(w,h)=>ceu(ID,w,h),{flip:giro,som:'#000c'});g.restore()}
 if(!dentro){const s=mix(2.03,2.35,out3(salto)),y=mix(1190,yb+8,in2(salto))-Math.sin(salto*Math.PI)*70;if(t>LARGA)fumaca(W/2-1.1*96*s,yb,t,LARGA,s*.8);await carro(ID,W/2+20*v,y,s,{m,tremor:treme(t),empina:.04*Math.sin(pr(t,LARGA,LARGA+1)*Math.PI)})}
 falas(t,'#fff');await logo(1560,600)}
window.quadro={'amostra-a':[8.5,A1],'amostra-b':[8.3,B1],'amostra-c':[8.5,C1]};
