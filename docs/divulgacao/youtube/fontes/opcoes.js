// Gera as 3 opções de identidade: node opcoes.js <pasta de saída>
const {chromium}=require('playwright'),path=require('path'),fs=require('fs');
(async()=>{const out=process.argv[2];fs.mkdirSync(out,{recursive:true});const b=await chromium.launch();
 const jobs=[];for(const op of 'abc'){jobs.push([op,'banner',0],[op,'foto',0]);for(const n of [0,1,2])jobs.push([op,'thumb',n])}
 await Promise.all([0,1,2].map(async w=>{const p=await b.newPage({viewport:{width:2560,height:1440}});p.on('pageerror',e=>console.log('ERRO',e.message));
  for(let i=w;i<jobs.length;i+=3){const[op,peca,n]=jobs[i];await p.goto('file://'+path.join(__dirname,'pecas.html')+`?op=${op}&peca=${peca}&n=${n}`);await p.evaluate(()=>document.fonts.ready);
   await p.locator('#p').screenshot({path:`${out}/${op}_${peca}${peca=='thumb'?n+1:''}.png`})}}));await b.close()})();
