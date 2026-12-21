# Tabelas de peças por carro

Cada peça do catálogo montada sozinha e medida como a oficina mostra (`TuningManager.Preview`):
diferença de potência e torque no dinamômetro e de tempo nos 402 m do Velopark (piloto ideal).

- **Original**: o carro de fábrica.
- **Turbo de Rua**: a preparação pronta `CarPrep.TurboDeRua` (`BuildPresets.Apply` + `TuneForTrack`).
- **Limite do motor com ela** (pistões, bielas, virabrequim, bloco, cabeçote, molas, junta): com todo o
  resto do motor no topo, o torque, a pressão e o giro seguros com essa peça; ela vira o elo mais fraco.
- **Até onde cada turbina leva**: motor no topo, metanol, injeção mecânica 4× 400 lb, pressão até o
  máximo da turbina ou do motor (5,5 bar), no dinamômetro ao nível do mar.
- O nitro não aparece no dinamômetro: o ganho é o jato do kit enquanto está aberto.

Gerado no commit 64af948 (física do ganho realista + patinação e temperatura do pneu):

```bash
cd Tools/BalanceSim && dotnet build -c Release
dotnet run -c Release --no-build -- lista-pecas astrinha_gsi lista_astrinha.tsv
dotnet run -c Release --no-build -- lista-pecas opalao_4100 lista_opala.tsv
```

O `.tsv` é convertido nas tabelas em Markdown por um script fora do repositório; os números são os do `.tsv`.

**Atenção:** as duas tabelas são de antes da revisão da escada de peças (opção C, ver `PLANO_OPCAO_C.md`):
nomes de turbina, lubrificação, preços e o ganho do comando mudaram. Serão geradas de novo no fim da revisão.
