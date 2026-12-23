// Uso: node render.js <arquivo.html> <pasta com a arte gerada por fonte/arte> <pasta de saída> [ids...]
const {chromium}=require('playwright'),fs=require('fs'),path=require('path');
(async()=>{const [,,html,arte,out,...ids]=process.argv;
const logo=path.resolve(__dirname,'../../racha-brasil-logo.png');
const src=fs.readFileSync(path.join(__dirname,html),'utf8').replaceAll('ARTE/','file://'+path.resolve(arte)+'/').replaceAll('LOGO','file://'+logo);
const tmp=path.join(__dirname,'.render.html');fs.writeFileSync(tmp,src);fs.mkdirSync(out,{recursive:true});
const b=await chromium.launch(),p=await b.newPage({viewport:{width:1700,height:1400}});
await p.goto('file://'+tmp,{waitUntil:'load'});await p.evaluate(()=>document.fonts.ready);await p.waitForTimeout(400);
for(const e of await p.$$('.p')){const id=await e.getAttribute('id');if(ids.length&&!ids.includes(id))continue;await e.screenshot({path:path.join(out,id+'.png')});console.log(id)}
await b.close();fs.unlinkSync(tmp)})();
