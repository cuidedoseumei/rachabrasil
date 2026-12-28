---
titulo: Mistura e lambda
secao: conceitos
ordem: 6
resumo: Rica, pobre e o número 0,87.
---

# Mistura e lambda

O motor queima ar com combustível. A proporção entre os dois se chama **mistura**. O número que a mede é o **lambda**.

- Lambda **1,00**: a proporção exata da química.
- Abaixo de 1,00: mistura **rica**, com combustível sobrando.
- Acima de 1,00: mistura **pobre**, com combustível faltando.

## O número do jogo

Em carga total, a maior potência está em **lambda 0,87**.

![Potência conforme a mistura (lambda)](../img/graficos/lambda.svg)

| Lambda | O que acontece |
|---|---|
| 0,70 | Mapa padrão da injeção: seguro e fraco, perde uns 9% |
| 0,78 | Referência dos motores turbo |
| 0,85 | Referência dos aspirados |
| 0,87 | Potência máxima |
| 0,92 ou mais | O datalogger acusa mistura pobre |

## Por que não deixar sempre em 0,87

O combustível a mais **esfria** a câmara e afasta a [detonação](ponto-e-detonacao.md). A perda de potência é pequena: em 0,80 ela é de 1,5%. Com muito turbo, vale andar um pouco rico e usar a folga para ter mais pressão ou mais ponto.

O lado pobre é o perigoso. Faltou combustível, a temperatura sobe e o motor detona. É a causa clássica de pistão furado.

## Quando falta combustível de verdade

Às vezes o mapa pede e os bicos não entregam. No jogo isso aparece como "Os bicos não dão conta". Acontece bastante em carro carburado: o Golzera com comando 272° e turbina .42 passa do que o carburador original entrega, e o risco de furar pistão vai a 12,6% por puxada. Nenhum mapa resolve. O caminho é aumentar o combustível, com [bicos e bomba](../oficina/alimentacao.md) depois da [conversão para injeção](../oficina/carburador.md), ou baixar a pressão.

Quem ajusta a mistura é a injeção programável: veja [Mapas de injeção](../injecao/mapas-de-injecao.md).
