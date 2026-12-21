"""Ajusta o timbre dos 6 laços de uma variante para o de gravações reais do motor.

Compara o espectro médio dos trechos altos (motor acelerando) da gravação real com o de uma
arrancada feita com os laços (render_run.py), em bandas de 1/3 de oitava, e aplica a diferença
(suavizada e limitada a ±max_db) como equalização em cada laço. A equalização é feita na FFT do
tamanho do laço (circular), então o laço continua emendando sem estalo, e cada laço sai com o mesmo
volume médio (RMS) de antes.

Uso: eq_match.py <laços de entrada> <saída> <arrancada.wav> <gravação real> [mais gravações...]
     [--max-db 9] [--amount 0.8]
A gravação real pode ser qualquer formato que o ffmpeg leia (.opus, .ogg...). Com várias, usa a média.
--save-real <arq.npy> grava o espectro médio das gravações; um .npy no lugar de uma gravação usa esse
espectro (assim um carro sem gravação própria pode usar a média de gravações de outros carros).
"""
import os, sys, shutil, subprocess, tempfile
import numpy as np, soundfile as sf

SR = 44100
NAMES = [f"b{b}_{t}" for b in range(3) for t in ("carga", "solto")]
CENTERS = 50 * 2 ** (np.arange(0, 25) / 3)          # 50 Hz .. 12,8 kHz


def load(path):
    with tempfile.NamedTemporaryFile(suffix=".wav") as t:
        subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", path, "-ac", "1", "-ar", str(SR), t.name], check=True)
        y, _ = sf.read(t.name)
    return y


def bands(y):
    """Espectro médio (dB por banda de 1/3 de oitava) dos 40% de quadros mais altos, sem a média."""
    n, hop = 8192, 4096
    w = np.hanning(n)
    frames = np.array([y[i:i + n] * w for i in range(0, len(y) - n, hop)])
    spec = np.abs(np.fft.rfft(frames, axis=1)) ** 2
    f = np.fft.rfftfreq(n, 1 / SR)
    e = spec.sum(1)
    p = spec[e >= np.quantile(e, 0.6)].mean(0)
    out = np.array([10 * np.log10(p[(f >= c / 2 ** (1 / 6)) & (f < c * 2 ** (1 / 6))].mean() + 1e-20) for c in CENTERS])
    return out - out.mean()


def main():
    argv = sys.argv[1:]
    opts = {argv[i]: argv[i + 1] for i in range(len(argv) - 1) if argv[i].startswith("--")}
    args = [a for i, a in enumerate(argv) if not a.startswith("--") and (i == 0 or not argv[i - 1].startswith("--"))]
    max_db = float(opts.get("--max-db", 9))
    amount = float(opts.get("--amount", 0.8))
    src, out, run, refs = args[0], args[1], args[2], args[3:]
    real = np.mean([np.load(r) if r.endswith(".npy") else bands(load(r)) for r in refs], axis=0)
    if "--save-real" in opts:
        np.save(opts["--save-real"], real)
    ours = bands(load(run))
    diff = real - ours
    diff = np.convolve(np.pad(diff, 1, mode="edge"), [0.25, 0.5, 0.25], mode="valid")   # suaviza
    diff = np.clip(diff * amount, -max_db, max_db)
    # Abaixo de 100 Hz as gravações de celular/YouTube trazem vento e ronco do microfone: só corta, nunca reforça.
    low = CENTERS < 100
    diff[low] = np.minimum(diff[low], 0)
    print("bandas (Hz):", " ".join(f"{int(c)}" for c in CENTERS[::3]))
    print("correção dB:", " ".join(f"{d:+.1f}" for d in diff[::3]))
    os.makedirs(out, exist_ok=True)
    for name in NAMES:
        x, _ = sf.read(os.path.join(src, name + ".wav"))
        n = len(x)
        f = np.fft.rfftfreq(n, 1 / SR)
        g_db = np.interp(np.log(np.maximum(f, CENTERS[0])), np.log(CENTERS), diff)
        y = np.fft.irfft(np.fft.rfft(x) * 10 ** (g_db / 20), n)
        y *= np.sqrt(np.mean(x ** 2)) / np.sqrt(np.mean(y ** 2))
        peak = np.max(np.abs(y))
        if peak > 0.98:
            y *= 0.98 / peak
        sf.write(os.path.join(out, name + ".wav"), y.astype(np.float32), SR, subtype="PCM_16")
    shutil.copy(os.path.join(src, "rpms.tsv"), os.path.join(out, "rpms.tsv"))


if __name__ == "__main__":
    main()
