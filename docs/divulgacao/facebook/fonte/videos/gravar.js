// Uso: node gravar.js <roteiro.js> <id> <pasta base com carros/ e corrida/> <som.wav ou -> <saída.mp4> [t único para um quadro .jpg]
const {chromium}=require('playwright'),fs=require('fs'),path=require('path'),{spawnSync}=require('child_process');
const [,,rot,id,base,som,saida,unico]=process.argv,F=path.resolve(__dirname,'../fontes'),FPS=30;
const mapa=u=>u=='/logo.png'?path.resolve(__dirname,'../../../racha-brasil-logo.png'):u.startsWith('/f/')?F+u.slice(2):u.startsWith('/js/')?__dirname+u.slice(3):path.join(path.resolve(base),u);
const html=`<!doctype html><meta charset=utf-8><style>@font-face{font-family:BC;font-weight:900;font-style:italic;src:url(/f/barlow-condensed-latin-900-italic.woff2)}@font-face{font-family:BS;font-weight:600;src:url(/f/barlow-semi-condensed-latin-600-normal.woff2)}</style><canvas width=1080 height=1920></canvas><script src="/js/palco.js"></script><script src="/js/${rot}"></script>`;
(async()=>{const b=await chromium.launch();const N=unico?1:3,tmp=fs.mkdtempSync(path.join(require('os').tmpdir(),'vid-'));let prox=0,total=1;
const abre=async()=>{const p=await b.newPage();p.on('pageerror',e=>{console.error(e.message);process.exit(1)});await p.route('**/*',r=>{const u=new URL(r.request().url()).pathname;if(u=='/')return r.fulfill({contentType:'text/html',body:html});const f=mapa(u);return fs.existsSync(f)?r.fulfill({path:f}):r.abort()});await p.goto('http://palco.local/');await p.evaluate(()=>pronto());return p};
const pint=(p,t)=>p.evaluate(async([id,t])=>{g.setTransform(1,0,0,1,0,0);g.globalAlpha=1;await quadro[id][1](t);return cv.toDataURL('image/jpeg',.93).slice(23)},[id,t]);
const ps=await Promise.all(Array.from({length:N},abre));
if(unico){for(const t of unico.split(','))fs.writeFileSync(saida.replace('.mp4',`-${t}.jpg`),Buffer.from(await pint(ps[0],+t),'base64'));return b.close()}
total=Math.round(FPS*await ps[0].evaluate(id=>quadro[id][0],id));
await Promise.all(ps.map(async p=>{for(let i;(i=prox++)<total;)fs.writeFileSync(`${tmp}/${String(i).padStart(4,'0')}.jpg`,Buffer.from(await pint(p,i/FPS),'base64'))}));await b.close();
const a=som&&som!='-'?['-i',som]:[];
const r=spawnSync('ffmpeg',['-y','-loglevel','error','-framerate',FPS,'-i',tmp+'/%04d.jpg',...a,'-c:v','libx264','-preset','medium','-crf','20','-pix_fmt','yuv420p',...(a.length?['-c:a','aac','-b:a','160k','-shortest']:[]),'-movflags','+faststart',saida],{stdio:'inherit'});
fs.rmSync(tmp,{recursive:true});console.log(saida,total,r.status)})();
