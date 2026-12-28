// Gera POSTS.md, VIDEOS.md, CALENDARIO.md e a página de revisão a partir de conteudo.js.
// Uso: node paginas.js <pasta da página de revisão>
const fs=require('fs'),path=require('path');const D=require('./conteudo.js');const R=path.resolve(__dirname,'..'),out=process.argv[2];
const dias=['Segunda','Terça','Quarta','Quinta','Sexta','Sábado','Domingo'];
const tudo=[...D.posts.map((x,i)=>({...x,tipo:'Post',rot:`Post ${i+1}`})),...D.enquetes.map((x,i)=>({...x,tipo:'Enquete',rot:`Enquete ${i+1}`})),...D.videos.map((x,i)=>({...x,tipo:'Vídeo',rot:`Vídeo ${i+1}`}))]
 .sort((a,b)=>a.semana-b.semana||dias.indexOf(a.dia)-dias.indexOf(b.dia));
const cit=t=>t.split('\n').map(l=>('> '+l).trimEnd()).join('\n');
const bloco=x=>`### ${x.rot}: ${x.titulo}\n\nSemana ${x.semana}, ${x.dia.toLowerCase()}, ${x.hora}. ${x.imgs.length>1?`Álbum de ${x.imgs.length} imagens`:'Imagem'}: ${x.imgs.map(i=>`[\`${i}.png\`](pecas/${i}.png)`).join(', ')}\n${x.opcoes?`\nOpções: ${x.opcoes}.\n`:''}${x.refazer?`\n**REFAZER COM CAPTURA REAL.** ${x.refazer}\n`:''}\n${cit(x.texto)}\n\nTexto alternativo: ${x.alt}\n`;
const por=t=>tudo.filter(x=>x.tipo===t).sort((a,b)=>a.id<b.id?-1:1).map(bloco).join('\n');
fs.writeFileSync(R+'/POSTS.md',`# Posts, enquetes e evento

Gerado por \`fonte/paginas.js\`: edite os textos em \`fonte/conteudo.js\`. Nada foi publicado.

## 12 posts

${por('Post')}
## 4 enquetes

São posts comuns, com resposta nos comentários. Para votar com botão, repita a mesma imagem nos Stories com a
figurinha de enquete. Não peça "curta para A, ame para B": o Facebook reduz o alcance de quem pede reação.

${por('Enquete')}
## Evento de lançamento

Capa: [\`evento-capa.png\`](pecas/evento-capa.png) (1920 × 1005), sem data na arte para não precisar refazer. Nome: **${D.evento.titulo}**. Tipo: on-line.
Criar só com a data confirmada, cerca de duas semanas antes. ${D.evento.refazer}

${cit(D.evento.texto)}
`);
fs.writeFileSync(R+'/VIDEOS.md',`# 3 vídeos curtos

Os vídeos 1 e 2 estão produzidos; o 3 é só roteiro e depende do jogo rodando.

Formato: vertical 9:16 (1080 × 1920), com legenda na tela, para funcionar sem som. Texto e logo no meio do quadro,
longe do rodapé e da lateral direita, onde ficam os botões do Reels.

${D.videos.map((x,i)=>`## Vídeo ${i+1}: ${x.titulo} (${x.dur})\n\nSemana ${x.semana}, ${x.dia.toLowerCase()}, ${x.hora}. ${x.refazer?'**PRECISA DE CAPTURA REAL.** '+x.refazer:`Arquivo: [\`${x.arquivo}\`](pecas/${x.arquivo}). ${x.pronto}`}\n\n| Tempo | Imagem | Texto na tela | Som |\n|---|---|---|---|\n${x.cenas.map(c=>`| ${c.join(' | ')} |`).join('\n')}\n\nLegenda do post:\n\n${cit(x.texto)}\n`).join('\n')}`);
fs.writeFileSync(R+'/CALENDARIO.md',`# Calendário das 4 primeiras semanas

A semana 1 começa quando a página abrir ao público. Não há data de lançamento definida, então nada aqui depende dela.
Os horários são ponto de partida: depois de duas semanas, ajuste pelos horários de maior audiência nas estatísticas da página.

${[1,2,3,4].map(s=>`## Semana ${s}\n\n| Dia | Hora | Peça | Tipo | Situação |\n|---|---|---|---|---|\n${tudo.filter(x=>x.semana===s).map(x=>`| ${x.dia} | ${x.hora} | ${x.rot}: ${x.titulo} | ${x.tipo==='Vídeo'?`vídeo de ${x.dur}`:x.imgs.length>1?`álbum de ${x.imgs.length}`:x.tipo==='Enquete'?'pergunta com imagem':'imagem'} | ${x.tipo==='Vídeo'?(x.refazer?'**esperar captura real**':'pronto'):x.refazer?'**refazer com captura real**':'pronta'} |`).join('\n')}`).join('\n\n')}

## O que fazer junto

- **Antes da semana 1:** subir capa e perfil, preencher os textos de \`ESTRUTURA.md\`, configurar a resposta automática
  e deixar o post 1 fixado.
- **Todo dia:** responder os comentários da primeira hora com outra pergunta. É aí que saem as histórias.
- **Toda semana:** anotar os carros mais pedidos (enquete 4) e quem mais participa, para convidar ao grupo.

## Se algo atrasar

- **Sem build até a semana 2:** o post 4 pode sair com a arte atual, que é do jogo mas não mostra o painel da corrida.
- **Sem build até a semana 4:** o vídeo 3 não sai. Repita a ideia do vídeo 2 com outros três carros.

## Quando houver data de lançamento

| Quando | O que fazer |
|---|---|
| 14 dias antes | criar o evento com \`evento-capa.png\` e fixar no topo |
| 7 dias antes | abrir o grupo Garagem Racha Brasil e convidar quem mais comentou |
| No dia | trocar o botão para "Usar aplicativo", publicar o link da loja e responder no evento |
`);
if(!out)process.exit();
const e=s=>s.replace(/&/g,'&amp;').replace(/</g,'&lt;');
const card=x=>`<article id="${x.id}"><header><p class="q">${x.dia}, ${x.hora}</p><h3>${x.rot}: ${e(x.titulo)}</h3>${x.refazer?`<p class="selo">${x.tipo==='Vídeo'?'Precisa de captura real':'Refazer com captura real'}. <span>${e(x.refazer)}</span></p>`:''}</header>
${x.cenas?`${x.arquivo?`<video src="v/${x.arquivo}" poster="v/${x.id}.jpg" controls playsinline preload="metadata" aria-label="${e(x.titulo)}"></video>`:''}<div class="rot">${x.pronto?`<p class="dim">${e(x.pronto)}</p>`:''}<table class="stack"><thead><tr><th>Tempo</th><th>Imagem</th><th>Texto na tela</th><th>Som</th></tr></thead><tbody>${x.cenas.map(c=>`<tr>${c.map(v=>`<td>${e(v)}</td>`).join('')}</tr>`).join('')}</tbody></table></div>`
:`<div class="fotos${x.imgs.length>1?' alb':''}"${x.imgs.length>1?' tabindex="0"':''}>${x.imgs.map((i,k)=>`<img loading="lazy" src="img/${i}.jpg" alt="${k?'':e(x.alt)}">`).join('')}</div>${x.imgs.length>1?`<p class="dim peq">Álbum de ${x.imgs.length} imagens: deslize para o lado.</p>`:''}`}
<div class="leg">${x.texto.split('\n\n').map(t=>`<p>${e(t).replace(/\n/g,'<br>')}</p>`).join('')}<button type="button">Copiar texto</button></div></article>`;
const css=fs.readFileSync(__dirname+'/revisao.css','utf8');
fs.writeFileSync(path.join(out,'index.html'),`<title>Racha Brasil no Facebook</title>
<meta name="claude:search" content="Página de revisão do conteúdo do Racha Brasil para o Facebook: capa, foto de perfil, 12 posts em figurinhas, 4 enquetes, capa do evento, 2 vídeos prontos com som, 1 roteiro de vídeo e calendário de 4 semanas, com botão para copiar cada texto. Fundo azul-noite e dourado com arte em pixel. Também: plano de conteúdo, calendário editorial, aprovação de posts.">
<meta name="claude:viewport-fit-sides" content="cover">
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Barlow+Condensed:ital,wght@1,900&family=Barlow+Semi+Condensed:wght@500;600;700&display=swap">
<style>${css}</style>
<div class="band"><div class="in"><h1>Racha Brasil no Facebook</h1><p>Imagens, textos e os vídeos <a href="#video-1">1</a> e <a href="#video-2">2</a> aprovados em 22/12/2026 e refeitos em 28/12/2026 com os nomes novos dos carros e as potências corrigidas do Opalão e do Chevettão, sem mudar o visual. Vale uma olhada rápida. Nada foi publicado. Para pedir mudança, diga no chat o nome da peça, por exemplo “post 5”.</p>
<div class="vistas"><figure><div class="tela pc"><img src="img/capa.jpg" alt="Capa no recorte do computador"><img class="perfil" src="img/perfil.jpg" alt="Foto de perfil RB"></div><figcaption>No computador</figcaption></figure><figure><div class="tela cel"><img src="img/capa.jpg" alt="Capa no recorte do celular"><img class="perfil" src="img/perfil.jpg" alt=""></div><figcaption>No celular</figcaption></figure></div></div></div>
<div class="band rec"><div class="in"><h2>Três peças dependem do jogo rodando</h2><p>O <a href="#post-04">post 4</a> e o <a href="#post-10">post 10</a> têm versão provisória com a arte do jogo e devem ser refeitos com captura. O <a href="#video-3">vídeo 3</a> só pode ser gravado com o build.</p></div></div>
<div class="band"><div class="in"><h2>Calendário de 4 semanas</h2><p class="dim">A semana 1 começa quando a página abrir ao público. Os horários são ponto de partida.</p><div class="cal">${[1,2,3,4].map(s=>`<section><h3>Semana ${s}</h3><ul>${tudo.filter(x=>x.semana===s).map(x=>`<li><a href="#${x.id}"><b>${x.dia}</b> ${e(x.titulo)}</a>${x.refazer?' <i>captura</i>':''}</li>`).join('')}</ul></section>`).join('')}</div></div></div>
${[1,2,3,4].map(s=>`<div class="band${s%2?' alt':''}"><div class="in"><h2>Semana ${s}</h2><div class="pecas">${tudo.filter(x=>x.semana===s).map(card).join('')}</div></div></div>`).join('\n')}
<div class="band alt"><div class="in"><h2>Evento de lançamento</h2><p class="dim">A capa não traz data, então vale para qualquer dia. Criar o evento só com a data confirmada, cerca de duas semanas antes.</p><div class="ev"><img src="img/evento-capa.jpg" alt="${D.evento.alt}"><div class="leg">${D.evento.texto.split('\n\n').map(t=>`<p>${t}</p>`).join('')}<button type="button">Copiar texto</button></div></div></div></div>
<div class="band"><div class="in"><h2>Sobre as enquetes</h2><p>São posts com pergunta, respondidos nos comentários. Para votar com botão, use a mesma imagem nos Stories com a figurinha de enquete. Evite pedir “curta para um, ame para o outro”: o Facebook reduz o alcance de quem pede reação.</p></div></div>
<script>{for(const b of document.querySelectorAll('button'))b.onclick=async()=>{const t=[...b.parentNode.querySelectorAll('p')].map(p=>p.innerText).join('\\n\\n');try{await navigator.clipboard.writeText(t);b.textContent='Texto copiado'}catch{b.textContent='Selecione o texto e copie'}setTimeout(()=>b.textContent='Copiar texto',2500)}}</script>
<script>{const f=()=>{for(const c of document.querySelectorAll('.stack td'))c.dataset.l=c.closest('table').rows[0].cells[c.cellIndex].textContent};f()}</script>`);
