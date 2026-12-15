# EngineAudio

Experimentos para trocar o som de motor sintetizado do jogo (`SoundSynth.CreateEngineLoop`) por laços
gerados ou gravados. O jogo usa 6 laços por motor: faixas de 1500, 3500 e 7000 rpm, cada uma com pé
embaixo (`carga`) e pé fora (`solto`). Os scripts geram esses mesmos 6 laços, no mesmo giro e duração.

Carros feitos com o [enginesound](https://github.com/DasEtwas/enginesound) (MIT): Fusqueta 1600, Chevettão Tubarão, Opalão 4100, Mavericão V8, Dodjão Charger, Golzera Quadrado AP, Uninho Bota e Kadettão GSi,
cada um nas variantes `original` e `esportivo`. As medidas de cada motor estão em `esc_configs.py`.

## Como refazer

```bash
# enginesound sem janela (Linux precisa de libasound2-dev)
git clone --depth 1 https://github.com/DasEtwas/enginesound /tmp/enginesound
cargo build --release --no-default-features --manifest-path /tmp/enginesound/Cargo.toml

python3 -m venv /tmp/ea && /tmp/ea/bin/pip install numpy scipy soundfile librosa

# 1. laços atuais do jogo (referência de volume e comparação)
# (último número: cilindros do carro; 4 no Fusca, no Chevette, no Gol, no Uno e no Kadett, 6 no Opala, 8 no Maverick e no Dodge)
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

## Limites conhecidos do enginesound

- Não tem parâmetro de carga: o laço `solto` sai com explosão mais fraca e um passa-baixa de 1600 Hz.
- Não faz ruído mecânico: ventoinha e válvulas (parte importante do som do motor a ar do Fusca), correia e comando.
- Cada laço é normalizado para o mesmo RMS do laço sintetizado correspondente, para encaixar na mistura atual.

## Levar para o jogo

O jogo lê os laços de `Assets/_RachaBrasil/Resources/Audio/Motores/<id do carro>/<original|esportivo>/`,
com os nomes `b0_carga.bytes`, `b0_solto.bytes` ... `b2_solto.bytes`: são os WAV de 16 bits que o
`make_loops.py` grava, só com a extensão trocada para `.bytes` (cada um com o seu `.meta` de
`TextScriptImporter`). O `esportivo` toca quando o carro tem cabeçote, injeção ou turbina preparados.
O teste `RecordedEngineSoundTests` confere que todos os arquivos estão lá, no giro certo e sem estalo.
