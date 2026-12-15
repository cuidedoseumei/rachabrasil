"""Gera os 6 laços do motor (3 faixas x carga/solto) com o enginesound, no mesmo formato do jogo."""
import math, subprocess, sys, os
import numpy as np, soundfile as sf
from scipy.signal import butter, sosfiltfilt

SR = 44100
BANDS = [1500.0, 3500.0, 7000.0]
E, ESC, OUT, CAR, VARIANT, SYNTH = sys.argv[1:7]
os.makedirs(OUT, exist_ok=True)  # o enginesound trava (não falha) se a pasta de saída não existe

def synth_rms(band, load):
    d, _ = sf.read(f"{SYNTH}/b{band}_{'carga' if load else 'solto'}.wav")
    return float(np.sqrt(np.mean(d ** 2)))

rows = []
for b, rpm in enumerate(BANDS):
    cycle = 120.0 / rpm
    cycles = max(4, math.ceil(0.7 / cycle))          # mesma regra do SoundSynth.CreateEngineLoop
    n = int(round(cycles * cycle * SR))
    actual = cycles * 120.0 * SR / n
    x = int(round(cycle * SR))                       # emenda de um ciclo inteiro
    for load in (True, False):
        tag = 'carga' if load else 'solto'
        tmp = f"{OUT}/_raw.wav"
        esc = f"{ESC}/{CAR}_{VARIANT}_{tag}_b{b}.esc"           # config própria da faixa (ex.: VTEC)
        if not os.path.exists(esc): esc = f"{ESC}/{CAR}_{VARIANT}_{tag}.esc"
        subprocess.run([E, "-h", "-c", esc, "-o", tmp, "-r", f"{actual:.4f}",
                        "-l", "2.5", "-w", "1.5", "-q", str(SR), "-v", "0.25"], check=True, capture_output=True)
        raw, _ = sf.read(tmp)
        raw = raw - np.mean(raw)
        if not load:  # pé fora: escape abafado, sem o chiado de admissão do pé embaixo
            raw = sosfiltfilt(butter(1, 1600, 'low', fs=SR, output='sos'), raw)
        seg = raw[SR // 2: SR // 2 + n + x]
        fade = np.sin(np.linspace(0, np.pi / 2, x)) ** 2
        loop = seg[:n].copy()
        loop[:x] = seg[:x] * fade + seg[n:n + x] * (1 - fade)   # o fim do laço emenda no começo
        loop *= synth_rms(b, load) / float(np.sqrt(np.mean(loop ** 2)))
        peak = float(np.max(np.abs(loop)))
        if peak > 0.98: loop *= 0.98 / peak
        sf.write(f"{OUT}/b{b}_{tag}.wav", loop.astype(np.float32), SR, subtype="PCM_16")
        rows.append(f"b{b}_{tag}\t{actual:.2f}")
        os.remove(tmp)
with open(f"{OUT}/rpms.tsv", "w") as f: f.write("\n".join(rows) + "\n")
print("\n".join(rows))
