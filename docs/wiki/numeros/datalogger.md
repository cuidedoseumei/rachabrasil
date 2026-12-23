---
titulo: Lendo o datalogger
secao: numeros
ordem: 2
resumo: Os 12 canais da gravação e as mensagens que ele dá.
---

# Lendo o datalogger

O **datalogger** grava a puxada inteira, 50 vezes por segundo: de 2 segundos antes da largada até 1 segundo depois da chegada. Ele guarda as últimas 6 gravações de cada carro. Elas somem quando você fecha o jogo.

## Os canais

| Canal | O que procurar |
|---|---|
| Rotação | Quedas grandes na troca e o ponteiro parado no corte |
| Velocidade | A linha deve subir sem degraus |
| Pressão | Se a turbina enche cedo e se cai na troca |
| Lambda | Perto de 0,87 em carga total |
| Ponto | Quantos graus a ignição usou |
| Detonação | Qualquer valor acima de zero é alerta |
| Bicos | Acima de 95% estão no limite |
| Patinação | Quanto a roda gira a mais que o carro |
| Torque | Onde está a força |
| Marcha | O instante de cada troca |
| Aceleração | A maior é logo depois da largada |
| Temp. do pneu | Se saiu dentro da Zona Ideal |

## As mensagens

O jogo lê a gravação para você e escreve o que achou.

| Mensagem | Quando aparece | O que fazer |
|---|---|---|
| Risco de furar pistão | Detonação acima de 1,5° | Atrasar o ponto ou enriquecer naquela faixa de giro |
| Detonação leve | Entre zero e 1,5° | Atrasar um pouco: não quebra, mas gasta o motor |
| Mistura pobre | Lambda de 0,92 para cima | Enriquecer o mapa naquele giro |
| Mistura rica | Lambda de 0,72 para baixo | Empobrecer, buscando 0,87 |
| Bicos no limite | 95% ou mais | Bicos maiores ou menos pressão |
| Patinou nos 60 pés | 0,15 s ou mais patinando | Menos pressão ou menos giro na largada |
| Bateu no corte | 0,1 s ou mais no corte | Trocar antes ou subir o corte |
| A frente levantou | Roda dianteira no ar | Barra anti-empinada ou largada mais mansa |

## Compare duas puxadas

Dá para pôr duas gravações uma em cima da outra. Mude **uma coisa só** no carro, corra de novo e compare. Também existe a **Simulação**: a puxada do seu carro com piloto ideal. É a melhor régua para saber se o erro foi seu ou do acerto.
