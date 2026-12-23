---
titulo: Ponto de ignição e detonação
secao: conceitos
ordem: 7
resumo: Adiantar dá potência, adiantar demais fura pistão.
---

# Ponto de ignição e detonação

A vela solta a faísca um pouco antes de o pistão chegar em cima. Esse adiantamento, em graus, é o **ponto**. No jogo o ajuste é relativo: zero é o ponto padrão do motor, + é adiantado, − é atrasado.

## O quanto vale

![Potência conforme o ponto de ignição](../img/graficos/ponto.svg)

Adiantar rende até **+8°**, que dá 10% a mais de torque. Depois disso a força cai. Os primeiros graus são os que mais rendem: +1° já dá uns 2,3% e +4° dá 7,5%.

## Detonação

**Detonação**, ou batida de pino, é quando a mistura explode sozinha antes da hora. A pancada fura pistão. O que aproxima dela:

- pressão de turbo: cada bar gasta uns 4° de folga;
- mistura pobre;
- combustível fraco;
- ar quente.

O que afasta: álcool ou metanol, mistura rica, [intercooler](../oficina/pecas-do-turbo.md), velas frias e água-metanol.

## Quanta folga cada combustível dá

| Combustível | Margem contra detonação |
|---|---|
| Gasolina Premium | 4° |
| Álcool | 9° |
| Metanol | 14° |
| Nitrometano | 7° |

## O exemplo que resume tudo

Golzera Quadrado turbo de rua, 1,0 bar, álcool:

| Ponto | Potência | 201 m | Risco |
|---|---|---|---|
| 0° | 188 cv | 8,90 s | zero |
| +4° | 203 cv | 8,59 s | zero |
| +7° | 207 cv | 8,55 s | zero |
| +8° | 207 cv | 8,55 s | 6,3% |
| +10° | 203 cv | 8,59 s | 31% |

De +7° para +8° você não ganha nada e passa a quebrar uma puxada em cada dezesseis. **Pare antes do pico.** O acerto automático do jogo guarda 1,5° de folga.

> **Regra prática:** detonação de até 1,5° só gasta o motor. Acima disso, o pistão pode furar na hora.
