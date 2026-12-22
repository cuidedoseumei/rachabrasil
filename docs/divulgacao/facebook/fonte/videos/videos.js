// Vídeos 1 e 2, no estilo "a figurinha vira pista". A pista é uma sequência única de quadros: 8 m/s² até 17 m/s.
const VEL=17,ACE=8;let RT;
const _p=pronto;pronto=async()=>{await _p();RT=await (await fetch('/js/roteiro.json')).json()};
const vel=u=>u<=0?0:Math.min(VEL,ACE*u),dist=u=>u<=0?0:u<VEL/ACE?ACE*u*u/2:VEL*VEL/ACE/2+VEL*(u-VEL/ACE);
const linha=(ch,t,i)=>{if(t<=ch[0][0]||t>=ch.at(-1)[0])return 0;let k=1;while(ch[k][0]<t)k++;return mix(ch[k-1][i],ch[k][i],pr(t,ch[k-1][0],ch[k][0]))};
const treme=(ch,t)=>{const v=linha(ch,t,3);return v?Math.sin(t*61)*(.8+.9*Math.max(0,linha(ch,t,1)))*v:0};
const fundoOuro=(z=1)=>{g.fillStyle=K.d;g.fillRect(0,0,W,H);g.save();g.translate(W/2,1005);g.scale(z,z);g.translate(-W/2,-1005);g.strokeStyle='#a86a00';g.lineWidth=7;g.setLineDash([26,18]);for(const [x,y] of [[80,560],[-890,560],[1050,560],[80,1510],[80,-640]])g.strokeRect(x,y,920,890);g.setLineDash([]);g.restore()};
// pista numa janela w x h; k 0 = dentro da figurinha, 1 = tela cheia; u = segundos desde a largada
async function pista(w,h,k,u,desenha){const e=h/mix(435,883,k),q=Math.min(239,Math.max(0,Math.round(u*30))),f=await img(`/corrida/${String(q).padStart(3,'0')}.png`),y0=mix(285,0,k),x=w/2-785*e;
 // borrão de movimento: meio quadro de exposição
 const d=vel(u)/30*96*.5,n=d>3?14:1;g.imageSmoothingEnabled=false;for(let i=0;i<n;i++){g.globalAlpha=1/(i+1);g.drawImage(f,x-(n>1?(i/(n-1)-.5)*d*e:0),-y0*e,1570*e,883*e)}g.globalAlpha=1;
 await desenha(e,(883-249.6-y0)*e)}
const nome=(s,t,a,b)=>txt(s,W/2,400,138,'#fff',{al:'center',borda:K.n,max:960,a:pr(t,a,a+.15)*(1-pr(t,b-.15,b))});
const fala=(s,t,a,b,o={})=>{const k=pr(t,a,a+.18)*(1-pr(t,b-.15,b));if(k>0)txt(s,W/2,o.y||390,o.f||118,o.cor||K.p,{al:'center',max:940,a:k})};
async function carta(id,x,y,s,rot,f,cena,o={}){const w=o.w||900,h=o.h||860;g.save();g.translate(x,y);g.rotate(rot);g.scale(s*Math.max(.02,Math.abs(f)),s);g.save();sombra(o.alto?64:34,o.alto?46:20,o.som||'#6b430088');g.fillStyle='#fff';g.fillRect(-w/2,-h/2,w,h);g.restore();if(f>0)await verso(w,h);else await frente(id,w,h,cena,o);g.restore()}

// ---- pacote de figurinha
const denteado=(x0,x1,y,n,a)=>{for(let i=0;i<=n;i++)g.lineTo(mix(x0,x1,i/n),y+(i%2?a:0))};
async function pacote(corte,abre){const w=700,h=980,x=-w/2,y=-h/2,linhaY=y+150,cor=()=>{const q=g.createLinearGradient(x,0,x+w,0);q.addColorStop(0,'#1583bd');q.addColorStop(.18,'#5fd6ff');q.addColorStop(.5,K.c);q.addColorStop(.85,'#1c93cf');q.addColorStop(1,'#0f6796');return q};
 // corpo
 g.save();sombra(50,34,'#6b430099');g.fillStyle=cor();g.beginPath();denteado(x,x+w,linhaY,28,16);denteado(x+w,x,y+h,28,16);g.closePath();g.fill();g.restore();
 g.save();g.beginPath();g.rect(x,linhaY+16,w,h-166);g.clip();g.fillStyle=K.n;g.transform(1,-.12,0,1,0,0);g.fillRect(x,-150,w,330);g.fillStyle=K.d;g.fillRect(x,-172,w,14);g.fillRect(x,188,w,14);g.restore();
 const l=await img('/logo.png'),lw=600;g.save();g.rotate(-.12);g.drawImage(l,-lw/2,-lw*l.height/l.width/2+14,lw,lw*l.height/l.width);g.restore();txt('Figurinhas da arrancada',0,330,62,K.n,{al:'center',max:620});
 g.fillStyle='#ffffff40';for(let i=0;i<26;i++)g.fillRect(x+14+i*27,y+h-52,8,40);
 // tira de cima: solta pela esquerda e voa
 g.save();g.translate(x+w,linhaY);g.rotate(corte*.12+abre*1.1);g.translate(-x-w+abre*900,-linhaY-abre*330);g.globalAlpha*=1-pr(abre,.7,1);g.fillStyle=cor();g.beginPath();denteado(x,x+w,y,28,16);g.lineTo(x+w,linhaY);denteado(x+w,x,linhaY,28,14);g.closePath();g.fill();g.fillStyle='#ffffff40';for(let i=0;i<26;i++)g.fillRect(x+14+i*27,y+26,8,44);g.restore()}

const GO1=9.5,F='fusqueta_1600';
async function V1(t){const M=RT.v1.motores;
 if(t<GO1+.45){const k=io(pr(t,GO1-.35,GO1+.35)),z=mix(1,1.1,io(pr(t,7.6,GO1)));fundoOuro(z);
  if(t<3.6)await logo(1580,520,1-pr(t,3.1,3.5));else if(k<.6)await logo(1580,520,pr(t,3.7,4)*(1-k*1.7));
  const corte=pr(t,.9,1.35),abre=in2(pr(t,1.35,1.95)),sobe=out3(pr(t,1.75,2.7)),some=in2(pr(t,2.5,3.1)),vira=pr(t,3.5,4.05),cola=Math.sin(pr(t,4.5,4.8)*Math.PI);
  const entra=out3(pr(t,-.5,.3)),treme0=corte>0&&corte<1?Math.sin(t*90)*6:0;
  const pac=async()=>{if(some>=1)return;g.save();g.translate(W/2+treme0,mix(H+700,1010,entra)+some*1500);g.rotate(-.03+.02*Math.sin(t*2));await pacote(corte,abre);g.restore()};
  const cy=t<3?mix(1130,1005,sobe)-Math.sin(sobe*Math.PI)*330:1005,cs=mix(.74,1.08,pr(t,2.3,3))*(t<3?1:1);
  const s=t<4.5?cs:mix(1.08,1,out3(pr(t,4.5,4.68)))*(1-.03*cola);
  const cena=async(w,h)=>pista(w,h,k,t-GO1,async(e,chao)=>{const x=w/2+mix(0,30,k);if(t>GO1)fumaca(x-1.1*96*e,chao,t,GO1,e*.8);await carro(F,x,chao,e,{m:dist(t-GO1),tremor:treme(M[0].chaves,t),empina:.035*Math.sin(pr(t,GO1,GO1+1)*Math.PI)})});
  const c=()=>t>1.6&&carta(F,W/2,mix(cy,H*.615,k),mix(s*z,1,k),mix(t<3?-.03:-.03,0,k),Math.cos(Math.PI*io(vira)),cena,{w:mix(900,W*1.08,k),h:mix(860,H*1.46,k),semNum:k>.5,alto:t<4.55});
  if(t<2.3){await c();await pac()}else{await pac();await c()}
  fala('Lembra dessa sensação?',t,-.2,3.4);fala('Fusqueta 1600',t,4.7,7.3,{f:138});fala('E se ele andasse?',t,7.6,9.2);return}
 if(t<17){await pista(W,H,1,t-GO1,async(e,chao)=>{
   const passa=[[0,GO1,13.2],[1,13,14.55],[2,14.3,15.85],[3,15.6,17.2]];
   for(const [i,a,b] of passa){if(t<a||t>b)continue;const id=M[i].carro,ent=i?out3(pr(t,a,a+.45)):1,sai=in2(pr(t,b-.5,b)),x=W/2+30-(1-ent)*1150+sai*1250,m=dist(t-GO1)+(x-W/2)/(96*e);if(t<GO1+2.2)fumaca(x-1.1*96*e,chao,t,GO1,e*.8);
    await carro(id,x,chao,e,{m,tremor:treme(M[i].chaves,t-M[i].t0),empina:i?0:.035*Math.sin(pr(t,GO1,GO1+1)*Math.PI)})}});
  nome('E ele anda!',t,10.0,12.95);nome('Chevettão Tubarão',t,13.05,14.25);nome('Opalão 4100',t,14.35,15.55);nome('Mavericão V8',t,15.65,16.95);
  if(t<12.95)await logo(1500,640,pr(t,10,10.3)*(1-pr(t,12.8,12.95)));if(t>16.82){g.fillStyle='#fff';g.globalAlpha=pr(t,16.82,17);g.fillRect(0,0,W,H);g.globalAlpha=1}return}
 await posto(t-17);g.fillStyle='#fff';g.globalAlpha=1-pr(t,17,17.25);g.fillRect(0,0,W,H);g.globalAlpha=1}
async function posto(u){const p=await img('/arte/posto_noite_largo.png'),e=1.163*mix(1.05,1,out3(pr(u,0,3)));g.fillStyle='#06091a';g.fillRect(0,0,W,H);g.imageSmoothingEnabled=true;g.drawImage(p,W/2-1470*e+mix(50,-20,u/3),H-1651*e+340,p.width*e,p.height*e);
 const q=g.createLinearGradient(0,0,0,820);q.addColorStop(0,'#06091a');q.addColorStop(.72,'#06091ae0');q.addColorStop(1,'#06091a00');g.fillStyle=q;g.fillRect(0,0,W,820);
 const k=back(pr(u,.1,.55));g.save();g.translate(W/2,430);g.scale(k,k);g.translate(-W/2,-430);await logo(270,900);g.restore();txt('Em breve para Android',W/2,650,96,K.d,{al:'center',max:900,a:pr(u,.5,.75)})}

// ---- vídeo 2
const folha=()=>{g.fillStyle=K.d;g.fillRect(0,0,W,H);g.strokeStyle='#a86a00';g.lineWidth=6;g.setLineDash([20,14]);for(const x of [215,540,865])g.strokeRect(x-157,828,314,304);g.setLineDash([])};
const ORD=['Primeiro ronco','Segundo ronco','Terceiro ronco'],MX=[215,540,865],MS=.34;
async function V2(t){const R=RT.v2,parado=id=>async(w,h)=>pista(w,h,0,0,(e,c)=>carro(id,w/2,c,e));
 if(t>=R.fim){folha();const u=t-R.fim;for(let i=0;i<3;i++){const k=back(pr(u,i*.12,i*.12+.4)),id=R.carros[i];await carta(id,mix(i*W-W/2+W*0,MX[i],k),980,MS,(i-1)*.04,-1,parado(id),{semNum:true})}
  fala('Acertou quantos?',t,R.fim+.1,99,{f:138,y:600});fala('Conte nos comentários',t,R.fim+.6,99,{f:88,y:1350});await logo(1500,640);return}
 const n=R.revela.findLastIndex(a=>t>=a);
 if(n>=0){const a=R.revela[n],u=t-a,id=R.carros[n],base=2.2+n*2;
  if(n===0)folha();else await pista(W,H,1,base+u,async(e,c)=>{const x=W/2+30+in2(pr(u,0,.45))*1250;await carro(R.carros[n-1],x,c,e,{m:dist(base+u)+x/(96*e)})});
  const ent=out3(pr(u,0,.3)),vira=io(pr(u,.2,.5)),k=io(pr(u,.5,.85));
  const cena=(w,h)=>pista(w,h,k,base+u,(e,c)=>carro(id,w/2+30*k,c,e,{m:dist(base+u),tremor:treme(R.resposta,u)}));
  if(k<1)await carta(id,W/2,mix(mix(H+500,1005,ent),H*.615,k),1,mix(-.03,0,k),Math.cos(Math.PI*vira),cena,{w:mix(900,W*1.08,k),h:mix(860,H*1.46,k),semNum:true,som:n?'#000a':0});
  else{await cena(W,H)}
  if(k>.6){nome(CARROS[id].nome,t,a+.75,a+2.4);txt(ORD[n].replace('ronco','era o'),W/2,250,72,K.d,{al:'center',borda:K.n,a:pr(u,.75,.9)})}return}
 folha();const i=R.inicio.findLastIndex(a=>t>=a),u=i<0?0:t-R.inicio[i],sel=i<0?0:io(pr(u,0,.35))*(1-io(pr(u,5.9,6.2)));
 const mini=async j=>{const s=j===i?sel:0,ch=R.palpite,tr=j===i?treme(ch,u):0,e=t<2.8?out3(pr(t,-.6+j*.12,.1+j*.12)):1;
  await carta(R.carros[j],mix(MX[j],W/2,s)+tr*5,mix(mix(H+300,980,e),980,s)+Math.sin(u*47)*Math.abs(tr)*3,mix(MS,.93,s),mix((j-1)*.04,-.02,s)+tr*.006,1,null,{alto:s>0});if(s<.3){const f=1-s/.3;if(sel<.3)txt(`${j+1}º`,MX[j],1215,90,K.p,{al:'center',a:f*pr(t,.7,1)*(1-sel/.3)})}};
 for(let j=0;j<3;j++)if(j!==i)await mini(j);if(i>=0)await mini(i);
 fala('Feche os olhos.',t,-.2,2.7,{f:128,y:480});fala('Só o ronco.',t,.9,2.7,{f:128,y:610});fala('Ligue o som',t,.6,2.7,{f:84,y:1420});
 if(i>=0){const a=R.inicio[i];fala(ORD[i]+'?',t,a+.2,a+6.1,{f:138,y:470});const c=u-2.9;if(c<0){fala('Que carro é esse?',t,a+.6,a+2.9,{f:96,y:1560})}else if(c<3){const d=c%1,s=mix(1.35,1,out3(pr(d,0,.25)));g.save();g.translate(W/2,1590);g.scale(s,s);txt(String(3-Math.floor(c)),0,75,260,K.p,{al:'center',a:1-.8*pr(d,.75,1)});g.restore()}}
 if(i<0)await logo(1560,560)}
window.quadro={v1:[20,V1],v2:[30,V2]};
