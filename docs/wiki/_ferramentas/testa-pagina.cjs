// Abre todos os artigos da página pronta em três larguras e acusa erro, imagem que falta e texto que estoura a tela.
// Uso: node docs/wiki/_ferramentas/testa-pagina.cjs <pasta da página>
const {chromium}=require('playwright'),fs=require('fs'),path=require('path');
(async()=>{
 const P=path.resolve(process.argv[2]),html=fs.readFileSync(P+'/index.html','utf8');
 const rotas=[...html.match(/const A=(\[.*?\]),SEC=/s)[1].matchAll(/"s":"([a-z0-9_-]+)","d"/g)].map(m=>m[1]).concat([...html.matchAll(/class="lona" href="#([a-z-]+)"/g)].map(m=>m[1]),'inicio');
 const b=await chromium.launch();let ruins=0;const erro=(...a)=>{ruins++;console.log(...a)};
 await Promise.all([1200,700,390].map(async w=>{
  const p=await b.newPage({viewport:{width:w,height:900}});
  p.on('pageerror',e=>erro('ERRO',w,e.message));p.on('requestfailed',r=>{if(!/fonts/.test(r.url()))erro('FALHOU',r.url())});
  await p.goto('file://'+P+'/index.html');
  for(const s of rotas){await p.evaluate(s=>{location.hash=s},s);await p.waitForTimeout(25);const o=await p.evaluate(()=>document.documentElement.scrollWidth-innerWidth);if(o>0)erro('ESTOURO',w,s,o+' px')}
 }));
 await b.close();console.log(rotas.length+' páginas em 3 larguras, '+ruins+' problemas');process.exit(ruins?1:0);
})();
