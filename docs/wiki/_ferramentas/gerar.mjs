// Preenche as partes da wiki que são só número: tabelas de peças, etapas, fichas de carro e de pista, gráficos.
// Uso: node docs/wiki/_ferramentas/gerar.mjs   (depois de atualizar os arquivos de dados/ com o Extrator)
// O texto escrito à mão fica fora dos blocos <!-- gerado:... --> e <!-- /gerado --> e nunca é tocado.
import {readFileSync as rd,writeFileSync as wr,readdirSync,mkdirSync,existsSync} from 'node:fs';
import {fileURLToPath} from 'node:url';import {join,dirname} from 'node:path';
import {specs,desenha,CORES} from './graficos.mjs';import {le} from './nomes.mjs';
const T=dirname(fileURLToPath(import.meta.url)),W=dirname(T),D=le;
const f=(v,d=0)=>v.toLocaleString('pt-BR',{minimumFractionDigits:d,maximumFractionDigits:d}),R=v=>'R$ '+f(v);
const pecas=D('pecas'),grupos=D('grupos'),carros=D('carros'),fichas=D('fichas'),pistas=D('pistas'),etapas=D('etapas'),prim=D('primeira'),primR=D('primeira_reta'),kits=D('kits'),pneus=D('pneus'),seqs=D('sequencias');
const DR={FWD:'Dianteira',RWD:'Traseira',AWD:'Integral'},NV=['','Estreante','Amador','Regional','Nacional','Elite','Lenda'];
const pc=v=>(v>0?'+':'−')+f(Math.abs(v)*100,Math.abs(v*100)%1>.05?1:0)+'%',kg=v=>v?(v>0?'+':'−')+f(Math.abs(v),v%1?1:0)+' kg':'';
const EF={
 Pistoes:p=>[f(p.torqueCapacityMult??1,1)+'× o torque',f(p.boostToleranceMult??1,1)+'× a pressão',p.revLimitBonusRpm&&'+'+f(p.revLimitBonusRpm)+' rpm'],
 Bielas:p=>[f(p.torqueCapacityMult??1,1)+'× o torque',p.revLimitBonusRpm&&'+'+f(p.revLimitBonusRpm)+' rpm'],
 Virabrequim:p=>[f(p.torqueCapacityMult??1,1)+'× o torque',p.revLimitBonusRpm&&'+'+f(p.revLimitBonusRpm)+' rpm'],
 Bloco:p=>[f(p.torqueCapacityMult??1,1)+'× o torque',f(p.boostToleranceMult??1,1)+'× a pressão',kg(p.weightDeltaKg)],
 Cabecote:p=>[p.airflowMult?pc(p.airflowMult-1)+' de fluxo':'fluxo de fábrica',p.boostToleranceMult&&f(p.boostToleranceMult,1)+'× a pressão'],
 Comando:p=>[p.airflowMult?pc(p.airflowMult-1)+' de fluxo':'fluxo de fábrica',p.powerbandShiftRpm&&'potência '+f(p.powerbandShiftRpm)+' rpm mais alta'],
 Molas:p=>[p.revLimitBonusRpm?'+'+f(p.revLimitBonusRpm)+' rpm de giro seguro':'giro de fábrica'],
 Junta:p=>[f(p.boostToleranceMult??1,1)+'× a pressão'],
 Modulo:p=>[p.hasTwoStep?'2-step':'sem 2-step',p.hasBoostControl&&'controle de pressão',p.isProgrammable&&'mapas de injeção e ignição',p.ecuTier==2&&'pressão por marcha, tempo e tração'],
 Bicos:p=>[p.injectorLbPerHour?`${p.injectorsPerCylinder>1?p.injectorsPerCylinder+'× ':''}${f(p.injectorLbPerHour)} lb/h por cilindro`:'vazão de fábrica'],
 Bomba:p=>[p.fuelPumpCapacityCv?'até '+f(p.fuelPumpCapacityCv)+' cv na gasolina':'vazão de fábrica'],
 Admissao:p=>[p.airflowMult?pc(p.airflowMult-1)+' de fluxo':'fluxo de fábrica',p.powerbandShiftRpm&&'potência '+f(p.powerbandShiftRpm)+' rpm mais alta',p.fuelPumpCapacityCv&&'combustível para '+f(p.fuelPumpCapacityCv)+' cv na gasolina'],
 ColetorEscape:p=>[p.airflowMult?pc(p.airflowMult-1)+' de fluxo':'fluxo de fábrica',p.spoolFlowMult&&'turbina enche '+f((1-p.spoolFlowMult)*100)+'% mais cedo',p.tier&&(p.spoolFlowMult?'só com turbina':'só no aspirado'),kg(p.weightDeltaKg)],
 Escape:p=>[p.airflowMult?pc(p.airflowMult-1)+' de fluxo':'fluxo de fábrica',p.spoolFlowMult&&'turbo enche '+f((1-p.spoolFlowMult)*100)+'% mais cedo',kg(p.weightDeltaKg)],
 Turbina:p=>p.isFactoryMatchedTurbo?['casada com o motor de fábrica']:['até '+f(p.turboMaxBoostBar,1)+' bar','até '+f(p.turboFlowCapacityCv)+' cv',p.turboShaft?'roletada':'de bucha',p.turboFlowCapacityCv/(p.turboCount||1)>=900&&'sem válvula interna',kg(p.weightDeltaKg)],
 Wastegate:p=>p.wastegateExtraBoostBar?['+'+f(p.wastegateExtraBoostBar,1)+' bar','turbina enche '+f((1-p.spoolTimeMult)*100)+'% mais rápido',p.wastegateValveCv&&'para turbina de até '+f(p.wastegateValveCv)+' cv']:['válvula interna, só em turbina menor que 60 mm'],
 Intercooler:p=>p.intercoolerEfficiency?['resfria '+f(p.intercoolerEfficiency*100)+'%',kg(p.weightDeltaKg)]:['sem ganho'],
 Cambio:p=>[f(p.gearboxCapacityMult??1,1)+'× o torque',p.shiftTimeSec&&'troca em '+f(p.shiftTimeSec,2)+' s',p.allowsCustomRatios&&'relações livres',p.isAutomatic&&p.automaticGearRatios.length+' marchas',p.weightDeltaKg&&kg(p.weightDeltaKg)],
 Conversor:p=>['estol '+f(p.converterStallRpm||2400)+' rpm'],
 Embreagem:p=>['segura '+f(p.clutchCapacityX??1.5,1)+'× o torque de fábrica',p.clutchSlipper?'regulável':''],
 Diferencial:p=>[f(p.gearboxCapacityMult??1,1)+'× o torque do câmbio',p.diffBiasRatio?(p.diffBiasRatio>=100?'as duas rodas sempre juntas':p.diffBiasRatio>=6?'trava as duas rodas sob carga':'manda até '+f(p.diffBiasRatio,1)+'× para a roda que agarra'):'aberto',kg(p.weightDeltaKg)],
 Cardan:p=>[f(p.gearboxCapacityMult??1,1)+'× o torque do câmbio',p.rotatingInertiaMult&&(p.rotatingInertiaMult>1?'mais pesado de girar':'mais leve de girar')],
 Suspensao:p=>['segura '+f((p.weightTransferControl??0)*100)+'% da transferência de peso','copia '+f((p.bumpCompliance??.5)*100)+'% do piso',p.hasWheelieBar&&'barra anti-empinada'],
 Amortecedores:p=>[p.tractionControlBonus&&'+'+f(p.tractionControlBonus*100)+' pontos de controle',p.damperLaunchControl&&'assenta '+f(p.damperLaunchControl*100)+'% do pulo da largada',p.adjustableDampers&&'regulável no acerto'],
 BarrasTracao:p=>[p.tractionControlBonus&&'+'+f(p.tractionControlBonus*100)+' pontos de controle',p.launchHopControl&&'segura '+f(p.launchHopControl*100)+'% do pulo do eixo',p.adjustableAntiSquat&&'anti-squat regulável'],
 Rodas:p=>[kg(p.weightDeltaKg),p.rotatingInertiaMult&&'giro '+f((1-p.rotatingInertiaMult)*100)+'% mais leve',p.beadlock&&'segura o pneu no aro'],
 Pneus:p=>[p.usesCarStockCompound?'aderência do pneu do carro':'aderência '+f(p.baseMu,2),'ideal '+f(p.optimalPressurePsi??26)+' psi','zona '+f((p.optimalTempMin??.15)*100)+' a '+f((p.optimalTempMax??.45)*100)+'%'],
 PneusDianteiros:p=>[p.frontRollingMult&&'rola com '+f((1-p.frontRollingMult)*100)+'% menos arrasto',kg(p.weightDeltaKg)],
 Paraquedas:p=>['abre sozinho na chegada',kg(p.weightDeltaKg)],
 Volante:p=>[p.flywheelInertiaMult&&f((1-p.flywheelInertiaMult)*100)+'% menos inércia',kg(p.weightDeltaKg)],
 Polias:p=>[p.accessoryPowerMult&&pc(p.accessoryPowerMult-1)+' de potência',kg(p.weightDeltaKg)],
 Carter:p=>[p.drySump?'óleo nunca falta':'segura o óleo até '+f(Math.min(p.oilControlG??1.1,9),1)+' g',p.oilPumpStages?'bomba de '+p.oilPumpStages+(p.oilPumpStages>1?' estágios':' estágio'):'bomba até 115% do giro de fábrica',kg(p.weightDeltaKg)],
 Ignicao:p=>[p.ignitionMaxLoadBar?'faísca até '+f(p.ignitionMaxLoadBar,1)+' bar':'faísca até 1,0 bar',p.ignitionKnockReliefDeg&&f(p.ignitionKnockReliefDeg,1)+'° a menos de detonação'],
 Nitro:p=>p.nitroShotCv?['+'+f(p.nitroShotCv)+' cv','recarga '+R(p.nitroRefillBRL)+' por puxada',kg(p.weightDeltaKg)]:['nenhum kit'],
 AguaMetanol:p=>p.waterMethCooling?['esfria '+f(p.waterMethCooling*100)+'%','alivia '+f(p.waterMethKnockRelief*100)+'% da detonação',kg(p.weightDeltaKg)]:['nenhuma'],
 BlowOff:p=>[p.blowOffRetention?'guarda '+f(p.blowOffRetention*100)+'% da rotação na troca':'guarda 15% (35% no turbo de fábrica)'],
 Gaiola:p=>[p.cageLevel?'nível '+p.cageLevel:'sem proteção',p.chassisStiffness&&f(p.chassisStiffness*100)+'% mais rígido',kg(p.weightDeltaKg)],
 Alivio:p=>[p.curbWeightDeltaFraction?pc(p.curbWeightDeltaFraction)+' de peso':'peso de fábrica'],
 Lastro:p=>[p.weightDeltaKg?kg(p.weightDeltaKg)+' sobre a tração':'nada a mais'],
};
const nomeSlot={};grupos.forEach(g=>g.slots.forEach(s=>nomeSlot[s.slot]=s.nome));
const linhaPeca=p=>`| **${p.displayName}**<br>${p.description} | ${p.basePriceBRL?R(p.basePriceBRL):'de fábrica'} | ${p.selo=='Original'?'–':p.selo} | ${EF[p.slot](p).filter(Boolean).join('<br>')||'sem ganho'} |`;
const tab=(c,l)=>`| ${c.join(' | ')} |\n|${c.map(()=>'---|').join('')}\n${l.join('\n')}`;
const lk=c=>`[${c.name}](${c.id}.md)`,lkf=c=>`[${c.name}](../carros/${c.id}.md)`;
const PN={};pistas.forEach(p=>PN[p.id]=p.nome);
const G={
 pecas:(...s)=>s.map(x=>(s.length>1?`### ${nomeSlot[x]}\n\n`:'')+tab(['Peça','Preço base','Selo','Efeito'],pecas.filter(p=>p.slot==x).map(linhaPeca))).join('\n\n'),
 etapas:n=>tab(['Etapa','Pista','Distância','Inscrição','Prêmio','Adversário','Ritmo (dianteira / traseira)'],etapas.filter(e=>e.nivel==n).map(e=>`| ${e.etapa}. ${e.nome} | [${PN[e.pista]}](../pistas/${e.pista}.md) | ${e.dist?402:201} m | ${e.entrada?R(e.entrada):'grátis'} | ${R(e.premio)} | ${e.piloto} | ${f(e.ritmo[0],2)} / ${f(e.ritmo[1],2)} s |`)),
 compras:(id,n,pista,nitro)=>{const c=(pista=='reta'?primR:prim).find(c=>c.carro==id),b=c.original;return tab(['Peça','Preço','201 m','Ganho','Ganho por R$ 1.000'],c.pecas.filter(p=>p.r&&p.r.risco<=.0101&&(nitro||p.slot!='Nitro')).map(p=>({...p,g:b.t201-p.r.t201})).sort((a,z)=>z.g/z.preco-a.g/a.preco).slice(0,+n).map(p=>`| ${p.nome} | ${R(p.preco)} | ${f(p.r.t201,2)} s | ${f(p.g,2)} s | ${f(1e3*p.g/p.preco,2)} s |`))},
 passos:(pista,id,k,cols='201')=>{const s=seqs.filter(s=>s.pista==pista&&s.s.carro==id)[+k].s.passos.filter(p=>p.r);if(seqs.filter(s=>s.pista==pista&&s.s.carro==id)[+k].s.passos.some(p=>p.erro))throw Error('estudo com peça recusada');return tab(['Compra','Preço','Gasto total','Potência','60 pés',...(cols.includes('201')?['201 m']:[]),...(cols.includes('402')?['402 m']:[]),'Risco'],s.map(p=>`| ${p.nome} | ${p.preco?R(p.preco):'–'} | ${R(p.total)} | ${f(p.r.cv)} cv | ${f(p.r.t60,2)} s |${cols.includes('201')?` ${f(p.r.t201,2)} s |`:''}${cols.includes('402')?` ${f(p.r.t402,2)} s |`:''} ${p.r.risco<.0005?'zero':f(p.r.risco*100,1)+'%'} |`))},
 preparos:id=>tab(['Preparação','Potência','60 pés','201 m','402 m'],fichas.find(x=>x.id==id).preparos.map(p=>`| ${p.nome} | ${f(p.r.cv)} cv | ${f(p.r.t60,2)} s | ${f(p.r.t201,2)} s a ${f(p.r.v201)} km/h | ${f(p.r.t402,2)} s a ${f(p.r.v402)} km/h |`)),
 kits:()=>[].concat(tab(['Kit','Selo','Peças','Preço de tabela'],kits.map(k=>`| **${k.nome}** | ${k.selo} | ${k.pecas.length} | ${R(k.pecas.reduce((a,p)=>a+p.preco,0))} |`)),'','O que vem em cada um:','',kits.map(k=>`- **${k.nome}:** ${k.pecas.map(p=>p.nome).join(', ')}.`)).join('\n'),
 pneus:id=>{const g=t=>pneus.find(p=>p.pista==t).carros.find(c=>c.carro==id).linhas,v=g('tche_park'),q=g('reta_011'),n=[...new Set(v.map(l=>l.nome))];return tab(['Pneu','Preço','Largura','Tchê Park, 201 m','Reta 011, 201 m'],n.flatMap(x=>v.map((l,i)=>[l,q[i]]).filter(([l])=>l.nome==x).map(([a,b])=>`| ${x} | ${a.preco?R(a.preco):'de fábrica'} | ${a.mm?f(a.mm)+' mm':'original'} | ${f(a.r.t201,2)} s | ${f(b.r.t201,2)} s |`)))},
 catalogo:n=>tab(['Carro','Ano','Preço','Tração','Potência','Peso','201 m','402 m'],carros.filter(c=>c.tier==n).sort((a,b)=>a.price-b.price).map(c=>`| ${lk(c)} | ${c.year} | ${R(c.price)} | ${DR[c.drive]} | ${f(c.cv)} cv${c.turbo?' turbo':''} | ${f(c.kg)} kg | ${f(c.t201,2)} s | ${f(c.t402,2)} s |`)),
 rapidos:(d,n)=>tab(['Carro','Nível','Preço','Potência','201 m','402 m'],carros.filter(c=>c.drive==d).sort((a,b)=>a.t201-b.t201).slice(0,+n).map(c=>`| ${lk(c)} | ${c.tier} | ${R(c.price)} | ${f(c.cv)} cv | ${f(c.t201,2)} s | ${f(c.t402,2)} s |`)),
 iniciais:n=>tab(['Carro','Preço','Sobra dos R$ 14.000','Tração','Potência','201 m original','201 m mexido'],carros.filter(c=>c.tier==1&&c.price<=14000).sort((a,b)=>a.t201-b.t201).slice(0,+n).map(c=>`| ${lkf(c)} | ${R(c.price)} | ${R(14000-c.price)} | ${DR[c.drive]} | ${f(c.cv)} cv | ${f(c.t201,2)} s | ${f(fichas.find(x=>x.id==c.id).preparos[1].r.t201,2)} s |`)),
 pistas:()=>tab(['Pista','Piso','Aderência','Irregularidade','Altitude','Temperatura','Distâncias'],pistas.map(p=>`| [${p.nome}](${p.id}.md) | ${PR[p.prep]} | ${f(p.gripCoefficient,2)} | ${f(p.bumpiness*100)}% | ${f(p.altitudeM)} m | ${p.ambientTempC} °C | ${dist(p)} |`)),
 tempospistas:()=>tab(['Pista','Chevettão original','Chevettão turbo forte','Golzera original','Golzera turbo forte'],pistas.map(p=>{const g=(c,r)=>f(p.tempos.find(t=>t.carro==c&&t.prep==r).t201,2)+' s';return `| [${p.nome}](${p.id}.md) | ${g('chevettao_tubarao','Original')} | ${g('chevettao_tubarao','Turbo forte')} | ${g('golzera_quadrado_1_8','Original')} | ${g('golzera_quadrado_1_8','Turbo forte')} |`})),
};
const PR={VHT:'Tratado, máximo',Alto:'Tratado, alto',Medio:'Tratado, médio',NoPrep:'No Prep'},dist=p=>[p.supports201&&'201',p.supports402&&'402',p.supports804&&'804'].filter(Boolean).join(', ').replace(/, (\d+)$/,' e $1')+' m';
const cab=(t,s,o,r)=>`---\ntitulo: ${t}\nsecao: ${s}\nordem: ${o}\nresumo: ${r}\n---\n`;
// ---------------------------------------------------------------- fichas dos carros
const era={Classicos50a70:'clássico',Anos80e90:'anos 80 e 90',Anos2000Atuais:'anos 2000 em diante'};
mkdirSync(join(W,'carros'),{recursive:true});mkdirSync(join(W,'pistas'),{recursive:true});mkdirSync(join(W,'img/graficos'),{recursive:true});
const ordT=[...carros].sort((a,b)=>a.t201-b.t201).map(c=>c.id);
const DICA={FWD:'A tração dianteira perde peso na frente quando arranca, bem no eixo que puxa. Por isso o pneu costuma vir antes do motor. Veja [Tração e pneus](../conceitos/tracao-e-pneus.md).',RWD:'A tração traseira ganha peso no eixo de trás quando arranca. Peso bem colocado e pneu melhor ajudam muito na saída. Veja [Suspensão e transferência de peso](../conceitos/suspensao.md).',AWD:'A tração integral larga com as quatro rodas, mas não tem categoria oficial: nas pistas tratadas da carreira ela corre pela regra livre. Veja [Categorias e regras](../carreira/categorias.md).'};
carros.forEach((c,i)=>{
 const F=fichas.find(x=>x.id==c.id),pares=carros.filter(x=>x.tier==c.tier),pos=pares.sort((a,b)=>a.t201-b.t201).findIndex(x=>x.id==c.id)+1;
 const cv=c.cv,kgcv=c.kg/cv,vis=new Set(),comp=F.compras.filter(p=>!vis.has(p.slot)&&vis.add(p.slot)).slice(0,4);
 const viz=carros.filter(x=>x.id!=c.id&&x.drive==c.drive).sort((a,b)=>Math.abs(a.t201-c.t201)-Math.abs(b.t201-c.t201)).slice(0,3);
 const orig=F.preparos[0].r,m=F.preparos[1].r;
 const md=cab(c.name,'carros',100+i,`${c.year}, tração ${DR[c.drive].toLowerCase()}, ${f(cv)} cv, ${R(c.price)}. 201 m em ${f(c.t201,2)} s.`)+`
# ${c.name}

<!-- quadro: Ficha técnica -->

![${c.name} visto de lado](../img/carros/${c.id}.png)

| | |
|---|---|
| Ano | ${c.year} |
| Preço | ${R(c.price)} |
| Nível na carreira | ${c.tier}, ${NV[c.tier]} |
| Motor | ${c.engine} |
| Cilindrada | ${f(c.cc)} cm³, ${c.cyl} cilindros |
| Alimentação | ${c.carb?'carburador':'injeção de fábrica'} |
| Potência | ${f(cv)} cv${c.turbo?', turbo de fábrica':''} |
| Torque | ${f(c.kgfm,1)} kgfm |
${c.turbo?`| Pressão de fábrica | ${f(c.bar,2)} bar |\n`:''}| Corte de giro | ${f(c.red)} rpm |
| Tração | ${DR[c.drive]} |
| Peso | ${f(c.kg)} kg, ${f(c.front*100)}% na frente |
| Marchas | ${c.gears.length} (${c.gears.map(g=>f(g,2)).join(' / ')}) |
| Diferencial | ${f(c.fd,2)} |
| Pneu | ${c.tw} mm, cabe até ${c.twm} mm |
| Miolo aguenta | ${f(c.lim)} kgfm e ${f(c.safe,1)} bar |
| Câmbio aguenta | ${f(c.gbx)} kgfm |

<!-- /quadro -->

**${c.name}** é um carro de ${c.year}, da turma ${c.era=='Classicos50a70'?'dos clássicos':c.era=='Anos80e90'?'dos anos 80 e 90':'dos anos 2000 em diante'}, com motor ${c.engine} e tração ${DR[c.drive].toLowerCase()}. Na carreira ele aparece na loja no [nível ${c.tier}, ${NV[c.tier]}](../carreira/niveis.md)${c.tier==1?', ou seja, desde o começo':''}, por ${R(c.price)}. ${c.tier==1?(c.price<=14000?`Você começa com R$ 14.000: comprando este, ${c.price==14000?'não sobra nada para peças':'sobram '+R(14000-c.price)+' para peças e inscrições'}.`:`Com os R$ 14.000 do começo ele ainda não cabe no bolso.`):`Cada peça custa ${c.mult==1?'o preço de tabela':f(c.mult,1)+'× o preço de tabela'}.`}

Original, ele faz os 201 m em **${f(c.t201,2)} s** a ${f(c.v201)} km/h e os 402 m em **${f(c.t402,2)} s** a ${f(c.v402)} km/h. É o ${ordT.indexOf(c.id)+1}º mais rápido dos 61 carros originais e ${pares.length==1?'o único':`o ${pos}º entre os ${pares.length}`} do seu nível. São ${f(kgcv,1)} kg para cada cavalo.${c.turbo?` O turbo já vem de fábrica: dá para subir até 0,6 bar acima da pressão original sem trocar a turbina, se o motor aguentar.`:''}${c.carb?`\n\nEle sai de fábrica com **carburador**. Para usar bicos maiores e injeção programável, precisa antes da **Conversão para Injeção**. Veja [Carburador ou injeção](../oficina/carburador.md).`:''}

## O que comprar primeiro

Cada peça abaixo foi montada sozinha no carro original e medida nos 201 m do Tchê Park, com a largada acertada antes e depois. A ordem é pelo ganho por real gasto.

${tab(['Peça','Preço','Ganho nos 201 m'],comp.map(p=>`| ${p.nome} | ${R(p.preco)} | ${f(p.ganho,2)} s |`))}

> **Atenção:** os ganhos não se somam certinho. ${comp.some(p=>p.slot=='Turbina')?'A turbina também pede embreagem, combustível e, mais tarde, injeção: veja [Do aspirado ao turbo](../guias/aspirado-ao-turbo.md).':'Uma peça muda o quanto a outra rende. Meça no dinamômetro antes de comprar a próxima.'}

${DICA[c.drive]}

## Até onde ele vai

São as preparações prontas da Corrida Rápida, já com o acerto automático, no Tchê Park. O câmbio, o pneu e a turbina mudam junto com a potência.

${G.preparos(c.id)}

${m.t201<orig.t201?`Só a preparação **Mexido** já tira ${f(orig.t201-m.t201,2)} s dos 201 m.`:''}

## Carros parecidos

Com a mesma tração e tempo próximo: ${viz.map(x=>`${lk(x)} (${f(x.t201,2)} s)`).join(', ')}.

Veja também: [Catálogo de carros](catalogo.md) e [Comparação de carros](comparacao-carros.md).
`;
 wr(join(W,'carros',c.id+'.md'),md);
});
// ---------------------------------------------------------------- fichas das pistas
const TXT=JSON.parse(rd(join(T,'pistas-texto.json')));
pistas.forEach((p,i)=>{
 const et=etapas.filter(e=>e.pista==p.id),d=(t,k)=>t[k]?f(t[k],2)+' s':'–';
 wr(join(W,'pistas',p.id+'.md'),cab(p.nome,'pistas',10+i,`${PR[p.prep]}. Aderência ${f(p.gripCoefficient,2)}, ${dist(p)}.`)+`
# ${p.nome}

<!-- quadro: Dados da pista -->

![Vista da pista ${p.nome} no jogo](../img/pistas/${p.id}-aberto.webp)

| | |
|---|---|
| Local | ${p.local} |
| Piso | ${PR[p.prep]} |
| Aderência | ${f(p.gripCoefficient,2)} |
| Irregularidade | ${f(p.bumpiness*100)}% |
| Altitude | ${f(p.altitudeM)} m |
| Temperatura | ${p.ambientTempC} °C |
| Distâncias | ${dist(p)} |
| Área de freio | ${[p.supports201&&`${f(p.freio201)} m (201)`,p.supports402&&`${f(p.freio402)} m (402)`,p.supports804&&`${f(p.freio804)} m (804)`].filter(Boolean).join(', ')} |
| Categorias | ${p.enforcesCategories?'obrigatórias':'não tem'} |
| Queimar a largada | ${p.redLightDisqualifies?'desclassifica':'não desclassifica'} |

<!-- /quadro -->

${TXT[p.id].texto}

![Largada: ${p.nome}, na arte do jogo](../img/pistas/${p.id}-largada.webp)
${p.isNoPrep?'':`
![${p.nome} à noite, com os postes acesos](../img/pistas/${p.id}-noite.webp)
`}
## Como acertar o carro aqui

${TXT[p.id].acerto.map(x=>'- '+x).join('\n')}

## Tempos de referência

Dois carros de tração diferente, com piloto ideal: o Chevettão Tubarão (traseira) e o Golzera Quadrado (dianteira).

${tab(['Carro','Preparação','60 pés','201 m','402 m'],p.tempos.map(t=>`| ${t.carro=='chevettao_tubarao'?'Chevettão':'Golzera'} | ${t.prep} | ${f(t.t60,2)} s | ${d(t,'t201')} | ${d(t,'t402')} |`))}

## Na carreira

${tab(['Nível','Etapa','Distância','Prêmio'],et.map(e=>`| ${e.nivel}, ${NV[e.nivel]} | ${e.etapa}. ${e.nome} | ${e.dist?402:201} m | ${R(e.premio)} |`))}

Veja também: [Comparação das pistas](comparacao-pistas.md)${p.isNoPrep?' e [Correndo em pista No Prep](../guias/no-prep.md)':' e [Categorias e regras](../carreira/categorias.md)'}.
`);
});
// ---------------------------------------------------------------- gráficos
const S=specs();
for(const k in S){const s=S[k],w=720,h=s.tipo=='pontos'?400:300,top=s.series.length>1?56:34;
 const leg=s.series.length>1?s.series.map((q,i)=>{const x=58+i*((w-70)/s.series.length);return `<rect x="${x}" y="40" width="14" height="${s.tipo=='pontos'?12:4}" fill="${CORES[i]}"/><text x="${x+20}" y="${s.tipo=='pontos'?51:47}" font-size="13" fill="#14161a">${q.nome}</text>`}).join(''):'';
 wr(join(W,'img/graficos',k+'.svg'),`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${w} ${h+top}" font-family="Arial,sans-serif"><rect width="100%" height="100%" fill="#fff"/><text x="12" y="22" font-size="16" font-weight="700" fill="#14161a">${s.titulo}</text>${leg}<g transform="translate(0 ${top})">${desenha(s,w,h,CORES).h}</g></svg>\n`)}
// ---------------------------------------------------------------- blocos gerados dentro dos artigos
let n=0;const erros=[];
for(const s of readdirSync(W,{withFileTypes:true}).filter(d=>d.isDirectory()&&!/^(_|img)/.test(d.name)))for(const a of readdirSync(join(W,s.name)).filter(a=>a.endsWith('.md'))){
 const p=join(W,s.name,a),o=rd(p,'utf8');
 const t=o.replace(/<!-- gerado:(\w+)([^>]*?) -->[\s\S]*?<!-- \/gerado -->/g,(m,g,args)=>{n++;try{return `<!-- gerado:${g}${args} -->\n\n${G[g](...args.trim().split(/\s+/).filter(Boolean))}\n\n<!-- /gerado -->`}catch(e){erros.push(a+' '+g+': '+e.message);return m}});
 if(t!=o)wr(p,t);
}
console.log('carros',carros.length,'pistas',pistas.length,'gráficos',Object.keys(S).length,'blocos',n,erros.join('\n'));
