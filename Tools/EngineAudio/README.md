# EngineAudio

Experimentos para trocar o som de motor sintetizado do jogo (`SoundSynth.CreateEngineLoop`) por laços
gerados ou gravados. O jogo usa 6 laços por motor: faixas de 1500, 3500 e 7000 rpm, cada uma com pé
embaixo (`carga`) e pé fora (`solto`). Os scripts geram esses mesmos 6 laços, no mesmo giro e duração.

Carros feitos com o [enginesound](https://github.com/DasEtwas/enginesound) (MIT): Fusqueta 1600, Chevettão Tubarão, Opalão 4100, Mavericão V8, Dodjão Charger, Golzera Quadrado AP, Uninho Bota, Kadettão GSi, Civiczão VTi e Lancerão Evo,
cada um nas variantes `original` e `esportivo`. As medidas de cada motor estão em `esc_configs.py`.

## Como refazer

```bash
# enginesound sem janela (Linux precisa de libasound2-dev)
git clone --depth 1 https://github.com/DasEtwas/enginesound /tmp/enginesound
cargo build --release --no-default-features --manifest-path /tmp/enginesound/Cargo.toml

python3 -m venv /tmp/ea && /tmp/ea/bin/pip install numpy scipy soundfile librosa

# 1. laços atuais do jogo (referência de volume e comparação)
# (último número: cilindros do carro; 4 no Fusca, no Chevette, no Gol, no Uno, no Kadett, no Civic e no Lancer, 6 no Opala, 8 no Maverick e no Dodge)
dotnet run -c Release --project Tools/EngineAudio/SynthDump -- /tmp/ea_out/synth 4
# 2. configs .esc (todos os carros de esc_configs.py, ou só os ids passados)
python3 Tools/EngineAudio/esc_configs.py /tmp/ea_esc chevettao_tubarao
# 3. laços do enginesound
/tmp/ea/bin/python Tools/EngineAudio/make_loops.py /tmp/enginesound/target/release/enginesound /tmp/ea_esc /tmp/ea_out/es_original chevettao_tubarao original /tmp/ea_out/synth
# 4. arrancada simulada com a mesma mistura do GameAudio
# (corte de giro e relações das marchas do carro; sem eles vale o Fusca)
/tmp/ea/bin/python Tools/EngineAudio/render_run.py /tmp/ea_out/es_original /tmp/arrancada.wav 6000 3.75,2.16,1.38,1.00
# conferência: emenda, volume e picos do espectro
/tmp/ea/bin/python Tools/EngineAudio/check.py /tmp/ea_out/synth /tmp/ea_out/es_original
```

(Crie as pastas de saída antes: `mkdir -p /tmp/ea_out/synth /tmp/ea_out/es_original`.)

## Comando de alta (VTEC)

Um carro de `esc_configs.py` pode ter `high_cam`: a partir da faixa `from_band`, os laços usam outra
config, com a admissão mais aberta e o tempo das válvulas do comando de alta. O `esc_configs.py`
grava essas configs como `<id>_<variante>_<carga|solto>_b<faixa>.esc`, e o `make_loops.py` usa a da
faixa quando ela existe. Hoje só o Civiczão VTi (VTEC na faixa de 7000 rpm).

## Limites conhecidos do enginesound

- Não tem parâmetro de carga: o laço `solto` sai com explosão mais fraca e um passa-baixa de 1600 Hz.
- Não faz ruído mecânico: ventoinha e válvulas (parte importante do som do motor a ar do Fusca), correia e comando.
- Cada laço é normalizado para o mesmo RMS do laço sintetizado correspondente, para encaixar na mistura atual.

## Sons característicos por cima do enginesound

O `char_layers.py` soma aos 6 laços de uma variante o que o enginesound não faz: ventoinha e capa de
chapa, tique de válvulas, assobio das ponteiras do silencioso original e, no preparado, dupla
carburação e comando bravo (lenta irregular). Tudo preso ao giro e periódico no tamanho do laço, e
cada laço sai com o mesmo RMS de antes. As medidas e as fontes ficam no dicionário `CHARS`.
Por enquanto só o Fusqueta.

```bash
/tmp/ea/bin/python Tools/EngineAudio/char_layers.py <laços de entrada> /tmp/ea_out/fusca_novo fusqueta_1600 original
```

A entrada pode ser a pasta do jogo (`Assets/_RachaBrasil/Resources/Audio/Motores/fusqueta_1600/original`,
com os `.bytes`); não rode duas vezes por cima da própria saída, senão as camadas somam de novo.

## Levar para o jogo

O jogo lê os laços de `Assets/_RachaBrasil/Resources/Audio/Motores/<id do carro>/<original|esportivo>/`,
com os nomes `b0_carga.bytes`, `b0_solto.bytes` ... `b2_solto.bytes`: são os WAV de 16 bits que o
`make_loops.py` grava, só com a extensão trocada para `.bytes` (cada um com o seu `.meta` de
`TextScriptImporter`). O `esportivo` toca quando o carro tem cabeçote, injeção ou turbina preparados.
O teste `RecordedEngineSoundTests` confere que todos os arquivos estão lá, no giro certo e sem estalo.
