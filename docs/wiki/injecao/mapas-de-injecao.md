---
titulo: Mapas de injeção
secao: injecao
ordem: 1
resumo: Quanto combustível em cada giro e em cada pressão.
---

# Mapas de injeção

A injeção programável abre com os módulos **FuelTéqui FT-300** (R$ 4.300) e **FT-600** (R$ 11.000). Carro carburado precisa antes da [conversão para injeção](../oficina/carburador.md). O mapa de injeção diz quanto combustível o motor recebe.

## O mapa principal

É uma tabela com 10 pontos de rotação. Em cada ponto você põe um número de −40% a +40%, sempre em relação ao mapa padrão. Menos é mais pobre, mais é mais rico. A tela mostra a **lambda** que vai resultar e o uso dos bicos.

## Compensação por pressão

Uma segunda tabela, com 6 pontos de pressão, soma combustível conforme o turbo sopra. É o lugar certo para enriquecer só quando há pressão.

## O mapa padrão

Quando você monta o módulo, ele cria um mapa sozinho, rico (lambda 0,70) e com ponto atrasado. É seguro e fraco: rende no máximo 80%. O botão **GERAR MAPA PADRÃO** volta para ele a qualquer hora.

## Passo a passo para acertar

1. Meça no [dinamômetro](../numeros/dinamometro.md) e fixe como referência.
2. Abra o mapa principal. Tire combustível aos poucos, 5% de cada vez, em todos os pontos.
3. Pare quando a lambda estiver perto de **0,87** no aspirado, ou de **0,80** com turbo.
4. Confira os bicos. Se passarem de 95%, pare: falta vazão, não mapa.
5. Meça de novo e **salve**. Sair sem salvar descarta tudo.

> **Atenção:** trocou turbina, bicos, combustível ou comando? O mapa antigo não serve mais. Refaça.

Teoria em [Mistura e lambda](../conceitos/mistura-e-lambda.md). Se preferir pagar, veja [Mapa do preparador](preparador.md).
