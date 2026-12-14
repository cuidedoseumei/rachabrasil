# EngineAudio

Experimentos para trocar o som de motor sintetizado do jogo (`SoundSynth.CreateEngineLoop`) por laços
gerados ou gravados. O jogo usa 6 laços por motor: faixas de 1500, 3500 e 7000 rpm, cada uma com pé
embaixo (`carga`) e pé fora (`solto`). Os scripts geram esses mesmos 6 laços, no mesmo giro e duração.

Primeiro teste (2026-12-14): Fusqueta 1600 com o [enginesound](https://github.com/DasEtwas/enginesound) (MIT).

## Como refazer

```bash
# enginesound sem janela (Linux precisa de libasound2-dev)
git clone --depth 1 https://github.com/DasEtwas/enginesound /tmp/enginesound
cargo build --release --no-default-features --manifest-path /tmp/enginesound/Cargo.toml

python3 -m venv /tmp/ea && /tmp/ea/bin/pip install numpy scipy soundfile librosa

# 1. laços atuais do jogo (referência de volume e comparação)
dotnet run -c Release --project Tools/EngineAudio/SynthDump -- /tmp/ea_out/synth 4
# 2. configs do Fusca (variantes "original" e "esportivo", carga e solto)
python3 Tools/EngineAudio/fusca_esc.py /tmp/ea_esc
# 3. laços do enginesound
/tmp/ea/bin/python Tools/EngineAudio/make_loops.py /tmp/enginesound/target/release/enginesound /tmp/ea_esc /tmp/ea_out/es_original original /tmp/ea_out/synth
# 4. arrancada simulada com a mesma mistura do GameAudio
/tmp/ea/bin/python Tools/EngineAudio/render_run.py /tmp/ea_out/es_original /tmp/arrancada.wav
# conferência: emenda, volume e picos do espectro
/tmp/ea/bin/python Tools/EngineAudio/check.py /tmp/ea_out/synth /tmp/ea_out/es_original
```

(Crie as pastas de saída antes: `mkdir -p /tmp/ea_out/synth /tmp/ea_out/es_original`.)

## Limites conhecidos do enginesound

- Não tem parâmetro de carga: o laço `solto` sai com explosão mais fraca e um passa-baixa de 1600 Hz.
- Não faz ventoinha nem batida de válvulas (parte importante do som do motor a ar).
- Cada laço é normalizado para o mesmo RMS do laço sintetizado correspondente, para encaixar na mistura atual.

## Levar para o jogo

O jogo lê os laços de `Assets/_RachaBrasil/Resources/Audio/Motores/<id do carro>/<original|esportivo>/`,
com os nomes `b0_carga.bytes`, `b0_solto.bytes` ... `b2_solto.bytes`: são os WAV de 16 bits que o
`make_loops.py` grava, só com a extensão trocada para `.bytes` (cada um com o seu `.meta` de
`TextScriptImporter`). O `esportivo` toca quando o carro tem cabeçote, injeção ou turbina preparados.
O teste `RecordedEngineSoundTests` confere que todos os arquivos estão lá, no giro certo e sem estalo.
