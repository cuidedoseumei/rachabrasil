// Diz se o jogo mudou desde a última atualização da wiki e quais artigos conferir.
// Uso, na raiz do repositório:
//   node docs/wiki/_ferramentas/confere.mjs [ramo]          (padrão: origin/main)
//   node docs/wiki/_ferramentas/confere.mjs marcar [ramo]   (grava que a wiki está em dia com o ramo)
import {execFileSync} from 'node:child_process';import {readFileSync,writeFileSync} from 'node:fs';
const MARCO=new URL('./em-dia-com.txt',import.meta.url),git=(...a)=>execFileSync('git',a,{encoding:'utf8',maxBuffer:1<<28}).trim();
const marcar=process.argv[2]=='marcar',ramo=process.argv[marcar?3:2]||'origin/main',ponta=git('rev-parse',ramo);
if(marcar){writeFileSync(MARCO,ponta+'\n');console.log('Wiki em dia com',ponta.slice(0,7));process.exit()}
const base=readFileSync(MARCO,'utf8').trim(),J='Assets/_RachaBrasil/Scripts/',DADOS='REFAZER OS NÚMEROS (extrator, gerar.mjs) e reler ';
// Primeira regra que casa vence; o que não casa aparece como "sem regra", para olhar à mão.
const REGRAS=[
 [/Core\/Data\/CategoryRules/,'carreira/categorias, oficina, glossario, faq'],
 [/Core\/Data\/(PartStage|PartStages|InductionRules|Part)/,DADOS+'oficina, conceitos, guias, faq, glossario'],
 [/Core\/Data\/Track/,DADOS+'pistas, guias/no-prep'],
 [/Core\/Data\//,DADOS+'carros, pistas, oficina, guias'],
 [/Core\/(Audio|Save)/,'quase nunca afeta a wiki: conferir por alto'],
 [/Core\/(Physics|Tuning|Race|Garage)/,DADOS+'corrida, numeros, conceitos, injecao, guias'],
 [/Core\/Career\/RivalGarage/,'tabela de adversários prontos: só conferir o ritmo das etapas (extrator, modo rapido)'],
 [/Core\/Career\/MoneyStore/,'carreira/dinheiro, faq'],
 [/Core\/Career\/UsedCar/,'carreira/usados'],
 [/Core\/Career\/(SpecialEvent|Tournament)/,'carreira/eventos-especiais'],
 [/Core\/(Career|Economy)/,DADOS+'carreira, guias/evoluindo-o-primeiro-carro'],
 [/Core\/Network/,'carreira/multiplayer, primeiros-passos/modos-de-jogo'],
 [/Core\//,DADOS+'todos os guias e conceitos'],
 [/Game\/Art\/Scenery/,'imagens das pistas (Tools/TrackStudio) e a capa'],
 [/Game\/Art\//,'imagens dos carros (Tools/CarStudio)'],
 [/Game\/UI\//,'nomes de botões e avisos citados nos artigos (primeiros-passos, corrida, oficina, injecao, carreira)'],
 [/Game\/(Audio|Feel|Cameras|App)/,'quase nunca afeta a wiki: conferir por alto'],
 [/Game\/(Input|Race)/,'primeiros-passos/controles, primeiros-passos/primeira-corrida, corrida'],
];
const arq=git('diff','--name-only',base,ponta,'--',J).split('\n').filter(f=>f.endsWith('.cs'));
if(!arq.length){console.log(`EM DIA: nada do jogo mudou entre ${base.slice(0,7)} e ${ponta.slice(0,7)}.`);process.exit()}
console.log(`O JOGO MUDOU entre ${base.slice(0,7)} e ${ponta.slice(0,7)}: ${arq.length} arquivos.\n\nCommits:`);
console.log(git('log','--no-merges','--format=  %h %s',base+'..'+ponta,'--',J));
const grupos=new Map();
for(const f of arq){const c=f.slice(J.length),r=REGRAS.find(([x])=>x.test(c)),k=r?r[1]:'sem regra: olhar à mão';grupos.set(k,[...(grupos.get(k)||[]),c])}
for(const [k,l] of grupos)console.log(`\n${k}\n${l.map(x=>'  '+x).join('\n')}`);
