// Gráficos da wiki. O mesmo desenho serve para o SVG do Markdown e para o gráfico da página.
import {readFileSync} from 'node:fs';
const D=n=>JSON.parse(readFileSync(new URL('./dados/'+n+'.json',import.meta.url)));
const r2=(v,d=3)=>+v.toFixed(d);
export const CORES=['#0b63b5','#c91f26','#1f8a43','#5b2476'];
export function specs(){
 const ac=D('acerto'),cu=D('curvas'),bu=D('burnout'),ca=D('carros');
 const linha=(arr,f)=>arr.map(p=>[p.x,r2(f(p.r))]);
 const curva=(c,campo,passo=1)=>c.rpm.map((x,i)=>[x,r2(c[campo][i],2)]).filter((_,i)=>i%passo==0);
 const lam=[];for(let l=.66;l<=1.081;l+=.02)lam.push([r2(l,2),r2(100*(1-3*(l-.87)**2),2)]);
 return {
  burnout:{titulo:'Tempo nos 201 m conforme o calor do pneu',nota:'Chevettão Tubarão original, pneu de rua, Velopark.',x:{nome:'Temperatura do pneu na largada',un:'%',d:0},y:{nome:'Tempo',un:' s',d:2,dd:3},zona:[15,45,'Zona Ideal'],series:[{nome:'201 m',p:bu.t201.map((v,i)=>[i*5,v])}]},
  potencia:{titulo:'Potência do Chevettão em cada preparação',nota:'Potência no motor, medida no dinamômetro.',x:{nome:'Giro',un:' rpm',d:0},y:{nome:'Potência',un:' cv',d:0},series:cu.preparos.map(p=>({nome:p.nome,p:curva(p.c,'cv')}))},
  comando:{titulo:'Torque do Golzera Quadrado AP com três comandos',nota:'Quanto mais graus, mais tarde vem a força.',x:{nome:'Giro',un:' rpm',d:0},y:{nome:'Torque',un:' kgfm',d:0,dd:1},series:cu.comandos.map(p=>({nome:p.nome,p:curva(p.c,'kgfm')}))},
  turbinas:{titulo:'Quando cada turbina enche num motor 1.8',nota:'Golzera Quadrado AP, turbo forte, alvo de 1,5 bar.',x:{nome:'Giro',un:' rpm',d:0},y:{nome:'Pressão',un:' bar',d:1,dd:2},series:cu.turbinas.map(p=>({nome:p.nome.replace('Turbina ',''),p:curva(p.c,'bar')}))},
  pressao:{titulo:'Tempo nos 201 m conforme a pressão do turbo',nota:'Golzera Quadrado AP, turbo de rua, álcool, Velopark.',x:{nome:'Pressão do turbo',un:' bar',d:1},y:{nome:'Tempo',un:' s',d:1,dd:2},series:[{nome:'201 m',p:linha(ac.pressao_turbo,r=>r.t201)}]},
  risco:{titulo:'Risco de quebra conforme a pressão do turbo',nota:'O mesmo Golzera: por puxada de 201 m.',x:{nome:'Pressão do turbo',un:' bar',d:1},y:{nome:'Risco',un:'%',d:0,dd:1},series:[{nome:'Risco',p:linha(ac.pressao_turbo,r=>r.risco*100)}]},
  ponto:{titulo:'Potência conforme o ponto de ignição',nota:'Golzera Quadrado AP, turbo de rua, 1,0 bar, álcool.',x:{nome:'Ponto em relação ao padrão',un:'°',d:0,sinal:1},y:{nome:'Potência',un:' cv',d:0},series:[{nome:'Potência',p:linha(ac.ponto,r=>r.cv)}]},
  lambda:{titulo:'Potência conforme a mistura (lambda)',nota:'Conta do jogo: o melhor é lambda 0,87.',x:{nome:'Lambda',un:'',d:2},y:{nome:'Potência',un:'%',d:0,dd:1},series:[{nome:'Potência',p:lam}]},
  diferencial:{titulo:'Tempo nos 201 m conforme o diferencial',nota:'Chevettão Tubarão, turbo forte, Velopark.',x:{nome:'Relação do diferencial',un:'',d:1},y:{nome:'Tempo',un:' s',d:1,dd:3},series:[{nome:'201 m',p:linha(ac.diferencial_turbo,r=>r.t201)}]},
  calibragem:{titulo:'Tempo nos 201 m conforme a calibragem',nota:'Golzera Quadrado AP, turbo forte, radial largo (ideal: 16 psi).',x:{nome:'Calibragem',un:' psi',d:0},y:{nome:'Tempo',un:' s',d:1,dd:3},series:[{nome:'201 m',p:linha(ac.calibragem_mexido,r=>r.t201)}]},
  corte:{titulo:'Tempo nos 201 m conforme o corte de giro',nota:'Chevettão Tubarão, aspirado forte, Velopark.',x:{nome:'Corte de giro',un:' rpm',d:0},y:{nome:'Tempo',un:' s',d:1,dd:3},series:[{nome:'201 m',p:linha(ac.corte,r=>r.t201)}]},
  twostep:{titulo:'Tempo nos 60 pés conforme o giro do two-step',nota:'Chevettão Tubarão, turbo forte, radial largo, Velopark.',x:{nome:'Giro do two-step',un:' rpm',d:0},y:{nome:'60 pés',un:' s',d:2,dd:3},series:[{nome:'60 pés',p:linha(ac.twostep,r=>r.t60)}]},
  carros:{tipo:'pontos',log:1,titulo:'Preço e tempo dos 61 carros originais',nota:'201 m no Velopark, com piloto ideal.',x:{nome:'Preço (R$)',un:'',d:0,marcas:[7000,15000,40000,100000,300000,1000000]},y:{nome:'201 m',un:' s',d:0,dd:2},
   series:[['FWD','Dianteira'],['RWD','Traseira'],['AWD','Integral']].map(([k,n])=>({nome:n,p:ca.filter(c=>c.drive==k).map(c=>[c.price,r2(c.t201,3),c.name,c.id])}))}};
}
// Sem dependências: roda igual no Node e no navegador.
export function desenha(s,W,H,C,sel){
 const f=(v,d)=>v.toLocaleString('pt-BR',{minimumFractionDigits:d,maximumFractionDigits:d}),lg=v=>s.log?Math.log10(v):v;
 const xs=s.series.flatMap(q=>q.p.map(p=>p[0])),ys=s.series.flatMap(q=>q.p.map(p=>p[1]));
 let x0=Math.min(...xs),x1=Math.max(...xs),lo=Math.min(...ys),hi=Math.max(...ys);
 const passo=(a,n)=>{const e=a/n,b=10**Math.floor(Math.log10(e)),m=e/b;return b*(m<=1?1:m<=2?2:m<=2.5?2.5:m<=5?5:10)};
 const sy=passo(hi-lo,4);lo=Math.floor(lo/sy+1e-9)*sy;hi=Math.ceil(hi/sy-1e-9)*sy;
 if(s.log){x0*=.9;x1*=1.12}
 const l=58,r=16,t=14,b=46,X=v=>l+(W-l-r)*(lg(v)-lg(x0))/(lg(x1)-lg(x0)),Y=v=>t+(H-t-b)*(hi-v)/(hi-lo);
 const T=(x,y,a,v,o='')=>`<text x="${x.toFixed(1)}" y="${y.toFixed(1)}" text-anchor="${a}" font-size="13" fill="#4c4f57"${o}>${v}</text>`;
 let h='';
 if(s.zona)h+=`<rect x="${X(s.zona[0])}" y="${t}" width="${X(s.zona[1])-X(s.zona[0])}" height="${H-t-b}" fill="#ffd21f" opacity=".35"/><text x="${(X(s.zona[0])+X(s.zona[1]))/2}" y="${t+18}" text-anchor="middle" font-size="14" font-weight="600" fill="#14161a">${s.zona[2]}</text>`;
 const dy=Math.max(s.y.d,sy%1?String(+sy.toFixed(4)).split('.')[1].length:0);
 for(let v=lo;v<=hi+sy/9;v+=sy)h+=`<line x1="${l}" x2="${W-r}" y1="${Y(v)}" y2="${Y(v)}" stroke="#dfe2e6"/>`+T(l-7,Y(v)+4.5,'end',f(v,dy)+(s.y.un.length<3?s.y.un:''));
 let mx=s.x.marcas;if(!mx){const p=passo(x1-x0,W<480?4:6);mx=[];for(let v=Math.ceil(x0/p-1e-9)*p;v<=x1+p/99;v+=p)mx.push(+v.toFixed(6))}
 const dx=s.x.marcas?0:Math.max(...mx.map(v=>(String(v).split('.')[1]||'').length));
 for(const v of mx)if(!s.log||W>480||mx.indexOf(v)%2==0)h+=T(X(v),H-25,'middle',(s.x.sinal&&v>0?'+':'')+(s.log?(v>=1e6?f(v/1e6,0)+' mi':f(v/1e3,0)+' mil'):f(v,dx))+(s.x.un.length<2?s.x.un:''));
 h+=T((l+W-r)/2,H-5,'middle',s.x.nome+(s.x.un.trim().length>1?` (${s.x.un.trim()})`:''));
 s.series.forEach((q,i)=>{const c=C[i];
  if(s.tipo=='pontos')for(const p of q.p)h+=i==0?`<circle cx="${X(p[0]).toFixed(1)}" cy="${Y(p[1]).toFixed(1)}" r="5" fill="${c}" fill-opacity=".8" stroke="#fff"/>`:i==1?`<rect x="${(X(p[0])-4.5).toFixed(1)}" y="${(Y(p[1])-4.5).toFixed(1)}" width="9" height="9" fill="${c}" fill-opacity=".85" stroke="#fff"/>`:`<path d="M${X(p[0]).toFixed(1)} ${(Y(p[1])-6).toFixed(1)}l6 11h-12z" fill="${c}" fill-opacity=".9" stroke="#fff"/>`;
  else h+=`<polyline points="${q.p.map(p=>X(p[0]).toFixed(1)+','+Y(p[1]).toFixed(1)).join(' ')}" fill="none" stroke="${c}" stroke-width="2.5" stroke-linejoin="round"/>`});
 if(sel){const vx=sel.x;if(s.tipo!='pontos')h+=`<line x1="${X(vx)}" x2="${X(vx)}" y1="${t}" y2="${H-b}" stroke="#4c4f57"/>`;
  for(const p of sel.pts)h+=`<circle cx="${X(p[0])}" cy="${Y(p[1])}" r="${s.tipo=='pontos'?9:5}" fill="${s.tipo=='pontos'?'none':C[p[2]]}" stroke="${s.tipo=='pontos'?'#14161a':'#fff'}" stroke-width="2"/>`}
 return {h,X,Y,f};
}
