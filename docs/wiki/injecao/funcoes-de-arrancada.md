---
titulo: Funções de arrancada
secao: injecao
ordem: 3
resumo: 2-step, tempo depois da largada e controle de tração.
---

# Funções de arrancada

São as funções que só existem para largar. A primeira vem na FT-300. As outras, só na **FT-600**.

## 2-step

Escolhe o giro de largada, o atraso de ponto (até 25°), o enriquecimento (até 50%) e a pressão de largada. Mais atraso e mais combustível enchem a turbina mais cedo, mas esquentam e gastam a turbina. Veja [2-step](../conceitos/two-step.md).

## Compensações por tempo (FT-600)

São tabelas com 8 instantes depois da largada: 0; 0,25; 0,5; 0,75; 1; 1,5; 2 e 3 segundos.

| Função | O que faz |
|---|---|
| Avanço / atraso por tempo | Tira até 25° de ponto nos primeiros instantes. Menos força quando o pneu não segura |
| Rotação por tempo | Um teto de giro que sobe com os segundos. Se a roda dispara, o corte segura |

## Controle de tração (FT-600)

O módulo compara a roda com o carro. Quando a roda patina mais que o alvo, ele age em ordem: atrasa o ponto, corta ignição e tira pressão.

| Ajuste | Faixa | Padrão |
|---|---|---|
| Alvo de patinação | 2 a 50% | 12% |
| Patinação mínima | a partir de 2% | 8% |
| Reação | 1 a 10 | 5 |
| Atraso máximo | até 30° | 15° |
| Corte máximo | até 90% | 50% |
| Pressão tirada | até 1,5 bar | 0 |

O pneu rende o máximo patinando 10% (rua), 12% (Semi-Slick e Drag Radial) ou 15% (slick). Use esse número como alvo.

> **Dica:** controle de tração é remendo. Se ele trabalha a puxada inteira, o carro está pedindo mais pneu ou menos pressão de largada.
