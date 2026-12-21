"""Toca uma arrancada com os laços de uma pasta, misturados como o GameAudio faz no jogo
(3 faixas afinadas pelo giro, passagem pé fora/pé embaixo).

Uso: render_run.py <pasta dos laços> <saída.wav> [corte rpm] [relações das marchas, ex. 3.80,2.06,1.32,0.89]
O padrão é o Fusqueta 1600 (corte 4800)."""
import sys, math, numpy as np, soundfile as sf

SR = 44100
BANDS = [1500.0, 3500.0, 7000.0]
IDLE = 900.0
LIMIT = float(sys.argv[3]) if len(sys.argv) > 3 else 4800.0
GEARS = [float(g) for g in sys.argv[4].split(",")] if len(sys.argv) > 4 else [3.80, 2.06, 1.32, 0.89]

def profile():
    """(rpm, acelerador) a cada amostra: lenta, duas aceleradas, largada, 4 marchas, tirar o pé."""
    keys = [  # tempo (s), rpm, acelerador
        (0.0, 900, 0), (1.8, 900, 0), (2.3, 3000, 1), (2.6, 2600, 0), (3.6, 950, 0),
        (4.1, 950, 0), (4.6, LIMIT * 0.875, 1), (4.9, LIMIT * 0.79, 0), (6.0, 950, 0), (6.6, 950, 0),
        (7.2, LIMIT * 0.69, 1), (8.2, LIMIT * 0.69, 1)]  # segura o giro para largar
    t = 8.2
    keys.append((t + 0.25, LIMIT * 0.54, 1)); t += 0.25  # embreagem: o giro cai na largada
    for g, ratio in enumerate(GEARS):
        pull = [1.7, 2.3, 3.0, 4.0][g]
        keys.append((t + pull, LIMIT, 1)); t += pull
        if g < len(GEARS) - 1:
            keys.append((t + 0.06, LIMIT * 0.97, 0))
            nxt = LIMIT * GEARS[g + 1] / ratio
            keys.append((t + 0.22, nxt, 0)); t += 0.22
            keys.append((t + 0.04, nxt, 1)); t += 0.04
    keys.append((t + 0.5, LIMIT, 1)); t += 0.5   # bate no corte antes da chegada
    keys.append((t + 0.1, LIMIT * 0.95, 0)); t += 0.1
    keys.append((t + 3.5, 1400, 0)); t += 3.5     # tirou o pé: o motor vai caindo
    keys.append((t + 1.5, 900, 0)); t += 1.5
    ts = np.arange(int(t * SR)) / SR
    kt = np.array([k[0] for k in keys])
    return np.interp(ts, kt, [k[1] for k in keys]), np.interp(ts, kt, [k[2] for k in keys])

def evaluate(rpm, throttle):
    """Mesmas contas de EngineSoundModel.Evaluate (sem turbo nem corte)."""
    rpm = min(max(rpm, IDLE * 0.6), LIMIT * 1.1)
    vols = [0.0, 0.0, 0.0]
    if rpm <= BANDS[0]: vols[0] = 1
    elif rpm < BANDS[1]:
        t = math.log(rpm / BANDS[0]) / math.log(BANDS[1] / BANDS[0]); vols[0], vols[1] = math.cos(t * math.pi / 2), math.sin(t * math.pi / 2)
    elif rpm < BANDS[2]:
        t = math.log(rpm / BANDS[1]) / math.log(BANDS[2] / BANDS[1]); vols[1], vols[2] = math.cos(t * math.pi / 2), math.sin(t * math.pi / 2)
    else: vols[2] = 1
    revs = min(max((rpm - IDLE) / (LIMIT - IDLE), 0), 1)
    volume = (0.34 + 0.38 * throttle + 0.28 * revs) * (0.75 + 0.25 * throttle)
    return vols, volume

def main(folder, out):
    rpm, thr = profile()
    loops, rec = {}, {}
    for line in open(f"{folder}/rpms.tsv"):
        name, r = line.split(); rec[name] = float(r)
        loops[name] = sf.read(f"{folder}/{name}.wav")[0]
    n = len(rpm); y = np.zeros(n)
    block = 128
    phase = {k: 0.0 for k in loops}
    load01 = 0.0
    for start in range(0, n, block):
        end = min(n, start + block)
        r, th = float(rpm[start]), float(thr[start])
        vols, volume = evaluate(r, th)
        load01 += max(-14 * block / SR, min(14 * block / SR, th - load01))
        gains = {"carga": math.sin(load01 * math.pi / 2), "solto": math.cos(load01 * math.pi / 2)}
        for b in range(3):
            for kind in ("carga", "solto"):
                k = f"b{b}_{kind}"; loop = loops[k]; L = len(loop)
                pitch = r / rec[k]
                pos = phase[k] + pitch * np.arange(end - start)
                i0 = np.floor(pos).astype(int); frac = pos - i0
                s = loop[i0 % L] * (1 - frac) + loop[(i0 + 1) % L] * frac
                phase[k] = (phase[k] + pitch * (end - start)) % L
                y[start:end] += s * vols[b] * gains[kind] * volume * 0.8
    y *= 0.16 / max(1e-9, float(np.sqrt(np.mean(y ** 2))))  # mesma intensidade média nos três
    if np.max(np.abs(y)) > 0.97: y *= 0.97 / np.max(np.abs(y))
    sf.write(out, y.astype(np.float32), SR, subtype="PCM_16")
    print(out, f"{n / SR:.1f}s")

main(sys.argv[1], sys.argv[2])
