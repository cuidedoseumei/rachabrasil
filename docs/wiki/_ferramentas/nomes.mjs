// Nomes aprovados para os carros (nomes.json: identificador no jogo -> nome e arquivo na wiki).
// Os identificadores do jogo não mudaram; aqui eles viram o nome e o arquivo de cada ficha da wiki.
import {readFileSync} from 'node:fs';
export const NOMES=JSON.parse(readFileSync(new URL('./nomes.json',import.meta.url)));
export function le(n){
 const d=JSON.parse(readFileSync(new URL('./dados/'+n+'.json',import.meta.url)),(k,v)=>typeof v=='string'&&Object.hasOwn(NOMES,v)?NOMES[v].arquivo:v);
 if(n=='carros'){const por=Object.fromEntries(Object.values(NOMES).map(m=>[m.arquivo,m.nome]));for(const c of d){if(!por[c.id])throw Error('Carro sem nome aprovado: '+c.id);c.name=por[c.id]}}
 return d;
}
