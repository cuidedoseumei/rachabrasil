---
titulo: Turbo e pressão
secao: conceitos
ordem: 5
resumo: Como o turbo funciona, por que ele demora e até onde dá para subir.
---

# Turbo e pressão

O **turbo** usa o gás do escape para girar uma turbina, que empurra mais ar para dentro do motor. Mais ar, mais combustível, mais força. A **pressão** é medida em bar: 1 bar quer dizer mais ou menos o dobro do ar que o motor respiraria sozinho.

## O atraso

A turbina precisa de gás para girar. Em giro baixo ela sopra pouco. Esse atraso se chama *turbo lag*. Turbina grande sopra mais no alto e demora mais para acordar.

![Quando cada turbina enche num motor 1.8](../img/graficos/turbinas.svg)

No mesmo motor 1.8, a turbina .42 já dá 1,5 bar a 2.250 rpm. A .50 chega lá pelos 3.750 rpm. A .70 só enche perto de 5.250 rpm.

## Turbina maior não é sempre melhor

Os três casos acima, com o mesmo 1,5 bar:

| Turbina | 201 m | 402 m |
|---|---|---|
| Pequena .42 | 8,13 s | 12,32 s |
| Média .50 | 8,14 s | 12,33 s |
| Grande .70 roletada | 8,42 s | 12,63 s |

Com a mesma pressão, a pequena ganha: ela enche antes. A diferença é a **vazão máxima**: a .42 sopra até uns 300 cv, a .50 até 560 cv e a .70 até 1.150 cv. Compre pela potência que você quer ter, não pelo tamanho. Num Chevettão original, qualquer turbina de 60 mm para cima deixa o carro mais lento.

## Mais pressão, mais tempo ganho... até certo ponto

![Tempo nos 201 m conforme a pressão do turbo](../img/graficos/pressao.svg)

No Golzera Quadrado turbo de rua, cada degrau de pressão ajuda até 2,0 bar. Depois os bicos não dão conta: a potência cai de 228 para 219 cv, o tempo piora e, a partir de 2,2 bar, o [risco de quebra](../corrida/quebras.md) aparece.

## O que limita a pressão

1. **O miolo:** pistões, bielas, junta. A oficina mostra a pressão segura do elo mais fraco.
2. **O combustível:** bicos e bomba precisam alimentar o ar a mais.
3. **A detonação:** quanto mais pressão, menos ponto o motor aceita. Veja [Ponto de ignição](ponto-e-detonacao.md).
4. **A mola da válvula:** sem controle eletrônico, a pressão fica presa na mola, em 0,5 bar. Com controle, você escolhe.
5. **A wastegate:** turbina de 60 mm para cima não tem válvula interna. Sem [wastegate externa](../oficina/pecas-do-turbo.md) a pressão sobe sozinha, e a injeção não consegue baixar.

> **Dica:** carro turbo de fábrica aceita até 0,6 bar acima da pressão original com a mesma turbina. É o ganho mais barato que existe nesses carros, desde que o motor aguente.
