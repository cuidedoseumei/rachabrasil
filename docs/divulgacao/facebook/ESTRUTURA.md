# Estrutura da página (proposta)

## Identidade

| Campo | Proposta |
|---|---|
| Nome | **Racha Brasil - Jogo de Arrancada** |
| Endereço | `@rachabrasil`; reserva: `@rachabrasiljogo` (disponibilidade não verificada) |
| Categoria | **Videogame** (conferir o nome exato na lista do Facebook ao criar) |
| Foto de perfil | ícone RB, com folga para o recorte em círculo |

O "Jogo de Arrancada" no nome deixa claro que é jogo: "racha" sozinho também é o nome da corrida ilegal
de rua, e a página não pode ser confundida com isso.

**Descrição curta** (até 101 caracteres)

> Jogo de arrancada com os clássicos nacionais. Do carro de rua à lenda das pistas.

**Descrição longa**

> Lembra do carro que seu pai lavava todo domingo? Aqui ele alinha no pinheirinho.
>
> Racha Brasil é um jogo de arrancada 2D em pixel art, feito para quem gosta de carro nacional e de cheiro
> de pneu queimado. Compre um clássico usado, faça o burnout, segure no freio, solte no verde e troque a
> marcha na hora certa. Depois volte para a oficina: carburador ou injeção, aspirado ou turbo, câmbio,
> pneu, calibragem. Peça errada quebra, como na vida real.
>
> São mais de 60 carros, do Fusqueta 1600 ao Opalão 4100, e provas de 201 e 402 metros em pista tratada e
> sem preparo. Na carreira, você sai de Estreante e corre até virar Lenda.
>
> Em breve para Android. Racha, só no jogo: na rua, respeite o limite e quem está do lado.
>
> Todos os nomes de carros, marcas e produtos do jogo são fictícios.

## Botão de ação

| Quando | Botão | Leva para |
|---|---|---|
| Antes do lançamento | Enviar mensagem | conversa da página, com resposta automática: "O jogo ainda não saiu. Avisamos aqui no dia." |
| Se houver pré-registro na Play Store | Saiba mais | página da loja |
| Lançamento em diante | Usar aplicativo | página da loja |

Os nomes dos botões mudam de conta para conta: use o equivalente que aparecer.

## Tom

Conversa de porta de oficina: frase curta, sem gíria de adolescente, sem inglês à toa. O carro vem antes do
jogo. Cada post termina com algo que a pessoa consegue responder de memória ("quem ensinou você a dirigir?").

| Tema | Por que funciona aqui | O que sai do jogo |
|---|---|---|
| Carro de família | memória de pai, tio, vizinho | Fusqueta, Brasilinha, Chevettão, Opalão |
| Escola de arrancada | quem viveu quer contar | burnout, pinheirinho, two-step, troca de marcha |
| Oficina | todo mundo tem opinião | carburador contra injeção, aspirado contra turbo, peça que quebra |
| Encontro no posto | a cena que a turma conhece | posto do menu, a turma e os carros |
| Bastidor do jogo | gente que gosta de ver nascer | desenho dos carros, evolução, pedidos |

Não prometer ainda: corrida online em tempo real (o jogo só tem desafio contra tempos gravados, num serviço
de exemplo), versão para iPhone e data de lançamento.

## Grupo de comunidade

**Vale criar, mas só na semana do lançamento.** Grupo vazio parece abandonado, e grupo de carro sem alguém
moderando vira venda e vídeo de racha de rua em poucos dias. Até lá, a conversa fica nos comentários da
página, e quem mais comenta vira convidado fundador.

- **Nome:** Garagem Racha Brasil
- **Tipo:** privado e visível na busca, com aprovação de membros
- **Pergunta de entrada:** "Qual foi o primeiro carro nacional que você dirigiu?"
- **Moderação:** no mínimo duas pessoas, com aprovação de post ligada no primeiro mês

### Regras

1. **Racha, só no jogo.** Nada de vídeo, convite ou elogio a corrida em rua. Arrancada de verdade é em pista.
2. **Respeito.** Brinque com o carro, não com o dono.
3. **Cubra a placa** e o rosto de quem não autorizou.
4. **Compra e venda só no tópico fixo da semana.** Fora dele, sai.
5. **Sem aposta valendo dinheiro.** No jogo a aposta é de mentira.
6. **Jogo só pela loja oficial.** Nada de APK de terceiro.
7. **Achou defeito no jogo?** Use o tópico de defeitos: aparelho, o que fez e o que aconteceu.

### Tópicos iniciais

1. Apresente-se: seu nome, sua cidade e o primeiro carro nacional que dirigiu
2. Mostre a sua garagem (de verdade ou do jogo)
3. Qual carro falta no jogo?
4. Dicas de acerto: largada, calibragem e troca de marcha
5. Seu melhor tempo em 201 e 402 metros
6. Defeitos e sugestões
7. Compra, venda e troca da semana

## Carros liberados para a divulgação

Fusqueta 1600, Chevettão Tubarão, Brasilinha 1600, Opalão 4100, Mavericão V8, Golzera Quadrado AP,
Golzera G4, Uninho Bota, Uninho Turbo, Karmanguinha TC, Espezão Dois e Puminha GTE.

Ficam de fora os que levam nome de modelo real no nome fictício (Dodjão **Charger**, Opalão **Diplomata**,
Passatão GTS **Pointer**, **Escort**ão, **Kadett**ão, **Civic**zão, **Voyage**ira...) e os de marca
estrangeira de luxo.

## Para o dono conferir no jogo

Encontrado ao separar material, sem alterar nada no jogo:

- Uma faixa da torcida (`TrackScenery.cs:57`) diz **"FUSCA É VIDA"**: é nome real de modelo. Aparece na pista
  de Piracicaba, que por isso ficou fora das peças.
- As descrições de vários carros em `StarterCatalog.cs` citam marcas reais (Ford, GM, VW, Porsche, Puma...).
- As pistas oficiais usam nomes de autódromos reais. Nas peças, uso só a Reta 011 e o Aeroporto Abandonado,
  ou digo "pista tratada", até haver uma decisão.
- A placa "Guincho Já" traz um telefone (41 3333-0911) que pode existir. Ficou coberta nas peças.
