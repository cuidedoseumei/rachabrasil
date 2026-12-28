// Uso: node pecas.js <pasta da arte gerada por fonte/arte> <pasta de saída> [ids...]
const {chromium}=require('playwright'),fs=require('fs'),path=require('path');
const [,,arteDir,out,...ids]=process.argv;
const ARTE='file://'+path.resolve(arteDir)+'/', LOGO='file://'+path.resolve(__dirname,'../../racha-brasil-logo.png'), ICONE='file://'+path.resolve(__dirname,'../../racha-brasil-icone-512.png');
const DIA='#38c7ff,#bfeaff 62%', TARDE='#ff8f3d,#ffd98a 62%', AZUL='#2a4fa0,#7fa4ea 62%', NOITE='#0d1a3c,#2f4f96 62%';
const C={
 1:['fusqueta_1600','Fusqueta 1600','1974 · motor a ar · 1.6 · 54 cv',DIA],
 2:['chevettao_tubarao','Chevettão Tubarão','1974 · tração traseira · 1.4 · 62 cv',AZUL],
 3:['opalao_4100','Opalão 4100','1975 · 6 cilindros em linha · 4.1 · 135 cv',DIA],
 4:['brasilinha_1600','Brasilinha 1600','1978 · motor a ar · 1.6 · 60 cv',AZUL],
 5:['mavericao_v8','Mavericão V8','1974 · 8 cilindros em V · 5.0 · 142 cv',NOITE],
 6:['golzera_quadrado_ap','Golzera Quadrado AP','1989 · tração dianteira · 1.8 · 96 cv',DIA],
 7:['uninho_bota','Uninho Bota','1990',TARDE], 8:['karmanguinha_tc','Karmanguinha TC','1972',TARDE],
 9:['espezao_dois','Espezão Dois','1973 · motor a ar · 1.7 · 66 cv',TARDE],10:['puminha_gte','Puminha GTE','1976',AZUL],
 11:['uninho_turbo','Uninho Turbo','1994',AZUL],12:['golzera_g4','Golzera G4','2006',DIA]};
// figurinha: x,y,w,h, rotação; o carro fica preso nela
function fig(n,x,y,w,h,r,o={}){const [id,nome,sub,ceu]=C[n]||[];const rod=o.rod??Math.round(h*.19),b=Math.round(w*.03);
 const cw=(w-2*b)*(o.carro||.95), base=b+(h-2*b-rod)*(o.base||.76);
 return `<div class="fig" style="left:${x}px;top:${y}px;width:${w}px;height:${h}px;padding:${b}px;transform:rotate(${r}deg)">
 <div class="cena" style="height:${h-2*b-rod}px;background:${o.fundo||`linear-gradient(${ceu},#3a4152 62%)`}">${o.cena||''}${n&&!o.semNum?`<b class="nu" style="font-size:${o.num||64}px">Nº ${n}</b>`:''}</div>
 <h2 style="font-size:${o.f||104}px">${o.nome??nome}</h2>${o.sub===''?'':`<p style="font-size:${o.fs||36}px">${o.sub??sub}</p>`}
 ${id&&!o.cena?`<img class="carro" data-w="${cw}" data-x="${w/2}" data-y="${base}" src="${ARTE}carros/${id}.png" style="${o.sombra?'filter:brightness(0)':''}">`:''}</div>`}
const vaga=(x,y,w,h,t='',f=150)=>`<div class="vaga" style="left:${x}px;top:${y}px;width:${w}px;height:${h}px;font-size:${f}px">${t}</div>`;
const pag=(id,tit,corpo,dir='',ft=116)=>`<div class="p post" id="${id}"><h1 style="font-size:${ft}px">${tit}</h1>${corpo}<img class="lg" src="${LOGO}"><p class="dir">${dir}</p></div>`;
const ficha=(id,n,r=-2)=>pag(id,'Álbum da arrancada',vaga(-560,240,500,880)+vaga(1010,240,500,880)+fig(n,110,236,860,900,r,{f:n==6?92:n==2?100:118}),`Figurinha ${n} de 12`);
const duelo=(id,tit,a,b,o={})=>pag(id,tit,fig(a,50,200,680,520,-3,{f:66,sub:'',num:56,rod:92,...o.a})+fig(b,370,726,660,474,2.5,{f:74,sub:'',num:56,rod:92,...o.b}),'',o.ft||116);
// passo: recorte 1:1 da cena; cx,cy = canto do recorte na cena de 1570 px
const passo=(id,k,num,tit,sub,cx,cy,z=1,extra='')=>pag(id,'Uma puxada em 4 passos',vaga(-560,240,500,880)+vaga(1010,240,500,880)+
 fig(0,110,236,860,900,num%2?-2:2,{nome:tit,sub,f:112,fs:34,cena:`<div style="position:absolute;transform-origin:0 0;transform:scale(${z}) translate(${-cx}px,${-cy}px)"><img src="${ARTE}passo_${k}.png" style="max-width:none">${extra}</div><b class="nu" style="font-size:120px;-webkit-text-stroke:14px #090e1b;paint-order:stroke fill;color:#ffc430">${num}</b>`}),`Passo ${num} de 4`,101);
const grade=(id,tit,ns,f,ft)=>pag(id,tit,ns.map((n,i)=>fig(n,46+i%2*506,190+(i/2|0)*336,482,312,[-1.5,1.2,1,-1.4,-.8,1.6][i],f(n))).join(''),'',ft);
const niveis=['Estreante','Amador','Regional','Nacional','Elite','Lenda'];
const P=[
`<div class="p" id="capa" style="width:1640px;height:720px"><img class="a" src="${ARTE}posto_noite_largo.png" style="width:2201px;left:-300px;top:-262px"><div class="a" style="inset:0;background:linear-gradient(#070b16f5 0,#070b16e0 200px,#070b1680 300px,#070b1600 400px)"></div><img class="a sm" src="${LOGO}" style="width:860px;left:390px;top:46px"></div>`,
`<div class="p" id="perfil" style="width:720px;height:720px;background:linear-gradient(#18213d,#0c1326 62%,#060912)"><img class="a" src="${ICONE}" style="width:570px;left:75px;top:75px;-webkit-mask:linear-gradient(90deg,#0000,#000 5%,#000 95%,#0000),linear-gradient(#0000,#000 5%,#000 95%,#0000);-webkit-mask-composite:source-in"></div>`,
`<div class="p" id="evento-capa" style="width:1920px;height:1005px"><img class="a" src="${ARTE}posto_noite_largo.png" style="width:2480px;left:-290px;top:-230px"><div class="a" style="inset:0;background:linear-gradient(#070b16fa 0,#070b16e6 330px,#070b1666 470px,#070b1600 580px)"></div><img class="a sm" src="${LOGO}" style="width:1020px;left:450px;top:40px"><h2 class="a" style="left:0;right:0;top:372px;text-align:center;font-size:92px;color:#edf5ff;text-shadow:0 5px 0 #060912,0 0 26px #060912">É dia de lançamento</h2></div>`,
pag('post-01','O álbum começou',fig(1,46,200,482,470,-2,{f:58,sub:'',num:48,rod:84})+vaga(566,206,464,452,'2')+vaga(56,706,464,452,'3')+vaga(566,706,464,452,'4'),'Qual vem agora?',140),
ficha('post-02',1),ficha('post-03',2,1.8),
passo('post-04a','burnout',1,'Burnout','Esquente o pneu na medida certa',500,425,1.5),
passo('post-04b','largada',2,'Pinheirinho','Segure no freio e solte no verde',240,0,.77,`<div style="position:absolute;left:470px;top:301px;width:190px;height:22px;background:#f98613"></div>`),
passo('post-04c','puxada',3,'Puxada','Troque a marcha na hora certa',170,90,.86),
passo('post-04d','chegada',4,'Chegada','201 ou 402 metros, quem cruzar leva',200,0,.9),
ficha('post-05',3),ficha('post-06',4,1.8),
pag('post-07a','Que carro é esse?',fig(9,110,236,860,900,-2,{nome:'Nº ?',sub:'Resposta na próxima imagem',f:118,semNum:1,cena:`<img src="${ARTE}carros/espezao_dois.png" style="position:absolute;max-width:none;image-rendering:pixelated;width:3180px;left:-230px;top:60px">`}),'Passe para o lado',132),
pag('post-07b','É o Espezão Dois!',vaga(-560,240,500,880)+vaga(1010,240,500,880)+fig(9,110,236,860,900,1.8,{f:118}),'Figurinha 9 de 12',132),
pag('post-08','Encontro no posto',fig(0,60,216,960,930,-1.5,{nome:'Sábado, 22h',sub:'Figurinha especial: a turma do posto',f:112,cena:`<img src="${ARTE}posto_noite_largo.png" style="position:absolute;max-width:none;width:2495px;left:-1130px;top:-385px">`}),'Qual era o seu ponto?',128),
ficha('post-09',5),
`<div class="p post" id="post-10"><h1 style="font-size:180px">Ninguém<br>começa lenda</h1>${niveis.map((n,i)=>`<div class="a deg" style="left:${i?234+i*138:40}px;width:${i?130:324}px;top:${1120-i*112}px;height:${70+i*112}px;background:${i==5?'#fff':'#0f1a36'};color:${i==5?'#0f1a36':'#fff'}"><span>${n}</span></div>`).join('')}<img class="carro" data-w="310" data-x="202" data-y="1121" src="${ARTE}carros/fusqueta_1600.png"><img class="lg" src="${LOGO}"><p class="dir">6 níveis, 48 etapas</p></div>`,
ficha('post-11',6,1.8),
grade('post-12a','Primeira página completa',[1,2,3,4,5,6],n=>({f:n==6?40:44,sub:'',num:38,rod:58,carro:.74,base:.84,nome:C[n][1].replace(' AP','')}),95),
grade('post-12b','Quem são os que faltam?',[7,8,9,10,11,12],n=>[8,10,12].includes(n)?{f:44,sub:'',num:38,rod:58,carro:.74,base:.84,nome:'?',sombra:1}:{f:44,sub:'',num:38,rod:58,carro:.74,base:.84},100),
duelo('enquete-01','Qual foi a sua escola?',1,2,{ft:107,a:{nome:'Fusqueta'},b:{nome:'Chevettão'}}),
duelo('enquete-02','Aspirado ou turbo?',7,11,{ft:128,a:{carro:.8},b:{carro:.8}}),
duelo('enquete-03','Seis em linha ou V8?',3,5,{ft:118}),
pag('enquete-04','Que carro falta?',fig(0,110,236,860,900,-2,{nome:'Carro, ano e cor',sub:'Escreva nos comentários',f:104,cena:'<b class="int">?</b>',fundo:'repeating-linear-gradient(-45deg,#0f1a36 0 40px,#15264d 40px 80px)'}),'Vaga aberta',140),
];
const css=`@font-face{font-family:BC;src:url(file://${__dirname}/fontes/barlow-condensed-latin-900-italic.woff2)}@font-face{font-family:BS;src:url(file://${__dirname}/fontes/barlow-semi-condensed-latin-600-normal.woff2)}
*{box-sizing:border-box;margin:0}body{font-family:BS}.p{position:relative;overflow:hidden;background:#090e1b;margin:20px}.post{width:1080px;height:1350px;background:#ffc430;color:#1a1300}
.a,.fig,.vaga,.carro,.lg,.dir{position:absolute}.sm{filter:drop-shadow(0 6px 18px #000a)}
h1,h2,b,.vaga,.deg{font-family:BC;font-weight:400;text-transform:uppercase;line-height:.88;white-space:nowrap}
.post>h1{position:absolute;left:60px;top:56px}.lg{width:350px;left:44px;top:1204px}.dir{right:60px;top:1240px;font-size:40px}
.vaga{border:6px dashed #a86a00;color:#a86a00;display:grid;place-items:center}
.fig{background:#fff;color:#10182c;box-shadow:0 22px 40px #6b430066}.cena{position:relative;overflow:hidden}.fig h2{margin-top:.17em}.fig p{margin-top:6px}
.nu{position:absolute;left:20px;top:14px;color:#fff}.int{position:absolute;inset:0;display:grid;place-items:center;font-size:560px;color:#ffc430}
.deg{display:flex;justify-content:center;padding-top:14px;font-size:33px}`;
(async()=>{fs.mkdirSync(out,{recursive:true});const tmp=path.join(path.resolve(out),'.pecas.html');
fs.writeFileSync(tmp,`<!doctype html><meta charset=utf-8><style>${css}</style>${P.join('\n')}<script>onload=()=>{for(const i of document.querySelectorAll('.carro')){const w=+i.dataset.w,s=w/i.naturalWidth;i.style.width=w+'px';i.style.left=i.dataset.x-w/2+'px';i.style.top=i.dataset.y-(i.naturalHeight-2)*s+'px';if(s>1.2)i.style.imageRendering='pixelated'}}</script>`);
const b=await chromium.launch(),g=await b.newPage({viewport:{width:1960,height:1400}});await g.goto('file://'+tmp);await g.evaluate(()=>document.fonts.ready);await g.waitForTimeout(500);
for(const e of await g.$$('.p')){const id=await e.getAttribute('id');if(ids.length&&!ids.includes(id))continue;await e.screenshot({path:path.join(out,id+'.png')})}
await b.close();fs.unlinkSync(tmp)})();
