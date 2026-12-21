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

Geradas de novo depois da frente 4 da opção C (coletor de escape separado, admissão em cinco degraus, carro
carburado, pneus por composto, peças novas no meio das escadas; ver `FRENTE4_PECAS_NOVAS.md`):

```bash
cd Tools/BalanceSim && dotnet build -c Release
dotnet run -c Release --no-build -- lista-pecas astrinha_gsi lista_astrinha.tsv
dotnet run -c Release --no-build -- lista-pecas opalao_4100 lista_opala.tsv
python3 tsv2md.py lista_astrinha.tsv ../../docs/analise-pecas/tabela_astrinha_gsi_2003.md fwd Astrinha 0
python3 tsv2md.py lista_opala.tsv ../../docs/analise-pecas/tabela_opalao_4100.md rwd Opalão 1
```

O `.tsv` vira a tabela em Markdown com `Tools/BalanceSim/tsv2md.py` (tração, nome curto e se o carro é
carburado de fábrica entram na linha de comando; os textos de cada componente ficam no script); os números são
os do `.tsv`.

- O Opalão é carburado de fábrica: na coluna Original, bicos, injeção programável e admissões de injeção
  aparecem como "não monta" (pedem a Conversão para Injeção); no Turbo de Rua, que já vem convertido, são os
  carburadores que não montam.
- Pneus: cada composto aparece na largura padrão dele; na loja a largura se escolhe na compra.

**Atenção:** as frentes 2 (física de diferencial, wastegate, combustível, amortecedores e barras), 1 (categorias
Turbo C/B/A) e 3 (grupos e estágios da oficina) ainda não entraram. As tabelas serão geradas de novo depois da
junção.
