"""Sintetizador das músicas do Racha Brasil, no espírito das trilhas de corrida dos 16 bits.

Tudo é feito por código, sem amostras de terceiros: osciladores (dente de serra e quadrada com
polyBLEP, para não "chiar"), envelopes, filtros, bateria sintetizada e um eco estéreo parecido com o
do chip de som do Super Nintendo. As músicas ficam em songs.py; render.py gera os arquivos.

Unidade de tempo das partituras: a semicolcheia (16 por compasso, sempre 4/4).
"""
import math
import re

import numpy as np
import scipy.signal as sg

SR = 32000                     # taxa do chip de som do Super Nintendo

SCALES = {
    "major":  [0, 2, 4, 5, 7, 9, 11],
    "minor":  [0, 2, 3, 5, 7, 8, 10],
    "dorian": [0, 2, 3, 5, 7, 9, 10],
}
MAJOR = SCALES["major"]
KEYS = {"C": 0, "C#": 1, "Db": 1, "D": 2, "Eb": 3, "E": 4, "F": 5, "F#": 6, "Gb": 6, "G": 7,
        "Ab": 8, "A": 9, "Bb": 10, "B": 11}


def mtof(m):
    return 440.0 * 2.0 ** ((m - 69) / 12.0)


def db(x):
    return 10.0 ** (x / 20.0)


# ------------------------------------------------------------------------------------ filtros
_sos = {}


def lp(x, fc, order=2):
    fc = min(fc, SR * 0.45)
    key = ("lp", int(fc), order)
    if key not in _sos:
        _sos[key] = sg.butter(order, fc, "low", fs=SR, output="sos")
    return sg.sosfilt(_sos[key], x)


def hp(x, fc, order=2):
    key = ("hp", int(fc), order)
    if key not in _sos:
        _sos[key] = sg.butter(order, fc, "high", fs=SR, output="sos")
    return sg.sosfilt(_sos[key], x)


def bp(x, lo, hi, order=2):
    key = ("bp", int(lo), int(hi), order)
    if key not in _sos:
        _sos[key] = sg.butter(order, [lo, min(hi, SR * 0.45)], "band", fs=SR, output="sos")
    return sg.sosfilt(_sos[key], x)


# ---------------------------------------------------------------------------------- osciladores
def _blep(t, dt):
    y = np.zeros_like(t)
    a = t < dt
    x = t[a] / dt[a]
    y[a] = 2 * x - x * x - 1
    b = t > 1 - dt
    x = (t[b] - 1) / dt[b]
    y[b] = x * x + 2 * x + 1
    return y


def saw(freq, phase0=0.0):
    """Dente de serra com polyBLEP. freq: vetor (Hz por amostra)."""
    dt = np.minimum(freq / SR, 0.5)
    t = (phase0 + np.cumsum(dt)) % 1.0
    return 2 * t - 1 - _blep(t, dt)


def pulse(freq, width=0.5, phase0=0.0):
    dt = np.minimum(freq / SR, 0.5)
    t = (phase0 + np.cumsum(dt)) % 1.0
    t2 = (t + width) % 1.0
    s1 = 2 * t - 1 - _blep(t, dt)
    s2 = 2 * t2 - 1 - _blep(t2, dt)
    return (s1 - s2) * 0.5


def sine(freq, phase0=0.0):
    return np.sin(2 * np.pi * (phase0 + np.cumsum(freq / SR)))


def adsr(n_hold, a, d, s, r):
    """Envelope de nota segurada por n_hold amostras e solta em r segundos."""
    na, nd, nr = max(1, int(a * SR)), max(1, int(d * SR)), max(1, int(r * SR))
    n = n_hold + nr
    e = np.full(n, s, dtype=float)
    k = min(na, n_hold)
    e[:k] = np.linspace(0, 1, na)[:k]
    if n_hold > na:
        m = min(nd, n_hold - na)
        e[na:na + m] = (1 + (s - 1) * (1 - np.exp(-np.arange(m) / (nd / 3))))[:m]
    level = e[n_hold - 1] if n_hold > 0 else 0.0
    e[n_hold:] = level * np.exp(-np.arange(nr) / (nr / 5))
    return e


def vibrato(n, f0, depth_cents=15, rate=5.6, delay=0.18, rng=None):
    t = np.arange(n) / SR
    ramp = np.clip((t - delay) / 0.25, 0, 1)
    ph = rng.random() * 6.28 if rng is not None else 0.0
    return f0 * 2 ** (depth_cents / 1200 * ramp * np.sin(2 * np.pi * rate * t + ph))


# --------------------------------------------------------------------------------- instrumentos
def inst_saw_lead(f0, hold, vel, rng):
    env = adsr(hold, 0.004, 0.25, 0.7, 0.09)
    n = len(env)
    f = vibrato(n, f0, 16, 5.8, 0.16, rng)
    x = 0.5 * saw(f * 2 ** (6 / 1200), rng.random()) + 0.5 * saw(f * 2 ** (-6 / 1200), rng.random())
    x += 0.25 * pulse(f * 0.5, 0.5, rng.random())
    dark, bright = lp(x, 1600), lp(x, 6500)
    b = 0.45 + 0.55 * np.exp(-np.arange(n) / (0.18 * SR))
    return (dark + (bright - dark) * b) * env * vel


def inst_square_lead(f0, hold, vel, rng):
    env = adsr(hold, 0.003, 0.2, 0.75, 0.08)
    n = len(env)
    f = vibrato(n, f0, 14, 5.5, 0.2, rng)
    x = pulse(f, 0.25, rng.random()) + 0.3 * pulse(f * 2, 0.5, rng.random())
    return lp(x, 5200) * env * vel * 0.9


def inst_brass(f0, hold, vel, rng):
    env = adsr(hold, 0.025, 0.3, 0.8, 0.12)
    n = len(env)
    f = vibrato(n, f0, 10, 5.0, 0.3, rng)
    x = sum(saw(f * 2 ** (c / 1200), rng.random()) for c in (-9, 0, 8)) / 3
    t = np.arange(n) / SR
    b = np.clip(t / 0.05, 0, 1) * (0.55 + 0.45 * np.exp(-t / 0.25))
    dark, bright = lp(x, 900), lp(x, 4800)
    return (dark + (bright - dark) * b) * env * vel * 1.1


def inst_guitar_lead(f0, hold, vel, rng):
    env = adsr(hold, 0.003, 0.4, 0.85, 0.12)
    n = len(env)
    f = vibrato(n, f0, 28, 6.0, 0.12, rng)
    x = 0.5 * saw(f * 2 ** (7 / 1200), rng.random()) + 0.5 * saw(f * 2 ** (-7 / 1200), rng.random())
    x = np.tanh(hp(x, 200) * 5.0)
    x = lp(x, 3600)
    return x * env * vel * 0.75


def inst_bell(f0, hold, vel, rng):
    n = hold + int(1.2 * SR)
    t = np.arange(n) / SR
    idx = 2.2 * np.exp(-t / 0.25)
    mod = np.sin(2 * np.pi * f0 * 3.5 * t) * idx
    x = np.sin(2 * np.pi * f0 * t + mod) + 0.25 * np.sin(2 * np.pi * f0 * 2 * t)
    env = np.exp(-t / 0.55) * np.clip(t / 0.002, 0, 1)
    rel = np.ones(n)
    rel[hold:] = np.exp(-np.arange(n - hold) / (0.15 * SR))
    return x * env * rel * vel * 0.8


def inst_flute(f0, hold, vel, rng):
    env = adsr(hold, 0.05, 0.2, 0.85, 0.12)
    n = len(env)
    f = vibrato(n, f0, 18, 5.2, 0.2, rng)
    x = sine(f, rng.random()) + 0.18 * sine(f * 2) + 0.06 * sine(f * 3)
    breath = lp(hp(rng.standard_normal(n), 1500), 6000) * 0.03
    return (x + breath) * env * vel


def inst_epiano(f0, hold, vel, rng):
    n = hold + int(0.8 * SR)
    t = np.arange(n) / SR
    idx = 1.2 * np.exp(-t / 0.12) * vel
    x = np.sin(2 * np.pi * f0 * t + idx * np.sin(2 * np.pi * f0 * t))
    x += 0.15 * np.sin(2 * np.pi * f0 * 4 * t) * np.exp(-t / 0.05)
    env = np.exp(-t / 1.4) * np.clip(t / 0.003, 0, 1)
    rel = np.ones(n)
    rel[hold:] = np.exp(-np.arange(n - hold) / (0.1 * SR))
    return x * env * rel * vel * 0.8


def inst_pluck(f0, hold, vel, rng):
    """Corda dedilhada (viola, cavaquinho): brilho que apaga rápido."""
    n = hold + int(0.5 * SR)
    t = np.arange(n) / SR
    x = 0.6 * saw(np.full(n, f0), rng.random()) + 0.4 * pulse(np.full(n, f0), 0.3, rng.random())
    dark, bright = lp(x, 700), lp(x, 5000)
    b = np.exp(-t / 0.05)
    env = np.exp(-t / 0.45) * np.clip(t / 0.001, 0, 1)
    rel = np.ones(n)
    rel[hold:] = np.exp(-np.arange(n - hold) / (0.06 * SR))
    return (dark + (bright - dark) * b) * env * rel * vel * 0.9


def inst_pad(f0, hold, vel, rng):
    env = adsr(hold, 0.25, 0.5, 0.8, 0.45)
    n = len(env)
    f = vibrato(n, f0, 6, 4.5, 0.0, rng)
    x = sum(saw(f * 2 ** (c / 1200), rng.random()) for c in (-11, -4, 5, 12)) / 4
    return lp(x, 2200) * env * vel * 0.6


def inst_organ(f0, hold, vel, rng):
    env = adsr(hold, 0.01, 0.1, 1.0, 0.08)
    n = len(env)
    f = np.full(n, f0)
    x = sine(f) + 0.6 * sine(f * 2) + 0.35 * sine(f * 3) + 0.2 * sine(f * 4)
    return x * env * vel * 0.4


def inst_bass(f0, hold, vel, rng):
    env = adsr(hold, 0.002, 0.35, 0.55, 0.05)
    n = len(env)
    f = np.full(n, f0)
    x = 0.6 * saw(f, rng.random()) + 0.6 * pulse(f, 0.5, rng.random())
    t = np.arange(n) / SR
    b = np.exp(-t / 0.06)
    dark, bright = lp(x, 420), lp(x, 2600)
    return (dark + (bright - dark) * b * vel) * env * vel


def inst_slap(f0, hold, vel, rng):
    """Baixo estalado: ataque metálico e corpo curto."""
    env = adsr(hold, 0.001, 0.18, 0.4, 0.04)
    n = len(env)
    f = np.full(n, f0)
    x = saw(f, rng.random()) + 0.5 * pulse(f, 0.3, rng.random())
    t = np.arange(n) / SR
    b = np.exp(-t / 0.035)
    dark, bright = lp(x, 500), lp(x, 4200)
    click = hp(rng.standard_normal(n), 2500) * np.exp(-t / 0.004) * 0.5
    return ((dark + (bright - dark) * b) + click) * env * vel


def inst_power(f0, hold, vel, rng, mute=False):
    """Acorde de quinta de guitarra distorcida (fundamental, quinta e oitava)."""
    rel = 0.03 if mute else 0.15
    env = adsr(hold, 0.002, 0.12 if mute else 0.6, 0.35 if mute else 0.8, rel)
    n = len(env)
    x = np.zeros(n)
    for m, a in ((1.0, 1.0), (1.4983, 0.8), (2.0, 0.6)):
        for c in (-8, 8):
            x += a * saw(np.full(n, f0 * m * 2 ** (c / 1200)), rng.random())
    x = np.tanh(hp(x, 110) * 2.2)
    x = lp(x, 2100 if mute else 3200)
    return x * env * vel * 0.45


INSTRUMENTS = {
    "saw": inst_saw_lead, "square": inst_square_lead, "brass": inst_brass,
    "guitar": inst_guitar_lead, "bell": inst_bell, "flute": inst_flute, "epiano": inst_epiano,
    "pluck": inst_pluck, "pad": inst_pad, "organ": inst_organ, "bass": inst_bass, "slap": inst_slap,
}


# -------------------------------------------------------------------------------------- bateria
def _drum_kit():
    rng = np.random.default_rng(7)
    k = {}

    def t_(s):
        return np.arange(int(s * SR)) / SR

    t = t_(0.45)
    f = 44 + 120 * np.exp(-t / 0.03)
    click = hp(rng.standard_normal(len(t)), 1800) * np.exp(-t / 0.003) * 0.4
    k["K"] = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t / 0.26) + click

    t = t_(0.32)
    tone = (np.sin(2 * np.pi * 185 * t) + 0.5 * np.sin(2 * np.pi * 330 * t)) * np.exp(-t / 0.05)
    noise = bp(rng.standard_normal(len(t)), 1200, 9000) * np.exp(-t / 0.12)
    k["S"] = 0.6 * tone + 0.9 * noise

    t = t_(0.08)
    k["H"] = hp(rng.standard_normal(len(t)), 7000, 4) * np.exp(-t / 0.018) * 0.6
    t = t_(0.4)
    k["O"] = hp(rng.standard_normal(len(t)), 6500, 4) * np.exp(-t / 0.16) * 0.5

    t = t_(2.2)
    cr = hp(rng.standard_normal(len(t)), 3500, 2) + 0.4 * bp(rng.standard_normal(len(t)), 5000, 9000)
    k["C"] = cr * np.exp(-t / 0.8) * 0.55

    for name, f0 in (("T", 190.0), ("M", 140.0), ("L", 100.0), ("U", 68.0)):
        t = t_(0.6 if name != "U" else 0.9)
        f = f0 * (1 + 0.6 * np.exp(-t / 0.04))
        decay = 0.22 if name != "U" else 0.4
        k[name] = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t / decay)

    t = t_(0.06)
    k["R"] = (bp(rng.standard_normal(len(t)), 1800, 6000) * 0.8 + np.sin(2 * np.pi * 820 * t)) * np.exp(-t / 0.01)

    t = t_(0.07)
    shaped = np.clip(t / 0.008, 0, 1) * np.exp(-t / 0.03)
    k["G"] = bp(rng.standard_normal(len(t)), 5000, 12000) * shaped * 0.5      # ganzá

    t = t_(0.12)
    k["B"] = (np.sin(2 * np.pi * 690 * t) + 0.3 * bp(rng.standard_normal(len(t)), 2000, 8000)) * np.exp(-t / 0.04)  # tamborim
    for key in k:
        k[key] = k[key] / np.max(np.abs(k[key]))
    return k


KIT = _drum_kit()
KIT_GAIN = {"K": 1.0, "S": 0.8, "H": 0.32, "O": 0.3, "C": 0.42, "T": 0.6, "M": 0.6, "L": 0.6, "U": 0.75,
            "R": 0.42, "G": 0.22, "B": 0.33}
KIT_PAN = {"K": 0.0, "S": 0.05, "H": 0.3, "O": 0.3, "C": -0.25, "T": 0.35, "M": 0.0, "L": -0.35, "U": -0.1,
           "R": 0.2, "G": 0.4, "B": -0.35}

# Ritmos por compasso. X forte, x normal, o fantasma. Peças: K bumbo, S caixa, H chimbal fechado,
# O chimbal aberto, R aro, U surdo, G ganzá, B tamborim.
GROOVES = {
    "rock":    {"K": "X.....x.X.x.....", "S": "....X.......X...", "H": "x.x.x.x.x.x.x.x."},
    "rock2":   {"K": "X.....xxX.x...x.", "S": "....X.......X...", "H": "x.x.x.x.x.x.x.x."},
    "fast":    {"K": "X...X...X...X...", "S": "....X.......X...", "H": "xoxoxoxoxoxoxoxo", "O": "..x...x...x...x."},
    "funk":    {"K": "X..x..x...X..x..", "S": "....X..o.o..X..o", "H": "xoxoxoxoxoxoxoxo"},
    "samba":   {"U": "o.......X.......", "K": "x..x....x..x....", "R": "x.ox.xo.x.ox.xo.",
                "G": "XxxxXxxxXxxxXxxx", "B": "x.x.xx.x.x.xx.x."},
    "shuffle": {"K": "X.......X.x.....", "S": "....X.......X...", "H": "x.xxx.xxx.xxx.xx"},
    "half":    {"K": "X.........x.....", "S": "........X.......", "H": "x.x.x.x.x.x.x.x."},
    "light":   {"K": "x.....o...x.....", "R": "....x.......x...", "H": "x.xox.xox.xox.xo"},
    "bossa":   {"K": "X..x....X..x....", "R": "x..x..x...x..x..", "H": "o.o.o.o.o.o.o.o.", "G": "oxoooxoooxoooxoo"},
    "milonga": {"K": "X..x..x.X..x..x.", "S": "....o.......o...", "H": "x.x.x.x.x.x.x.x.", "M": "......x.......x."},
    "none":    {},
}
VEL = {"X": 1.0, "x": 0.78, "o": 0.35}


# ------------------------------------------------------------------------------------- partitura
def parse_bars(text):
    return [b.split() for b in text.split("|")]


def degree_semi(tok, scale):
    m = re.match(r"^(#|b)?(-?\d+)$", tok)
    if not m:
        raise ValueError(f"grau inválido: {tok}")
    acc, d = m.group(1), int(m.group(2))
    i = d - 1
    semi = scale[i % 7] + 12 * (i // 7)
    if acc == "#":
        semi += 1
    elif acc == "b":
        semi -= 1
    return semi


def parse_chord(tok, scale):
    """Grau do acorde na tonalidade: '1', '6', '5M' (força maior), '4m', 'b7' (fora da escala,
    maior), '27' (com sétima), '1sus'. Devolve (fundamental em semitons, intervalos)."""
    m = re.match(r"^(b|#)?(\d)(M|m|sus|dim)?(7)?$", tok)
    if not m:
        raise ValueError(f"acorde inválido: {tok}")
    acc, d, q, seven = m.group(1), int(m.group(2)), m.group(3), m.group(4)
    i = d - 1
    if acc:
        root = MAJOR[i] + (-1 if acc == "b" else 1)
        third, fifth, sev = (3 if q == "m" else 4), 7, 10
    else:
        root = scale[i]
        third = (scale[(i + 2) % 7] - root) % 12
        fifth = (scale[(i + 4) % 7] - root) % 12
        sev = (scale[(i + 6) % 7] - root) % 12
        if q == "M":
            third, fifth = 4, 7
            if sev == 11 and d == 5:
                sev = 10
        elif q == "m":
            third = 3
    if q == "sus":
        third = 5
    if q == "dim":
        third, fifth = 3, 6
    ivs = [0, third, fifth] + ([sev] if seven else [])
    return root % 12, ivs


def parse_progression(text, scale):
    """Um acorde por compasso; 'a/b' divide o compasso em dois."""
    out = []
    for bar in text.replace("|", " ").split():
        parts = bar.split("/")
        out.append([parse_chord(p, scale) for p in parts])
    return out


def chord_at(prog, bar, step):
    parts = prog[bar % len(prog)]
    k = min(len(parts) - 1, step * len(parts) // 16)
    return parts[k]


# -------------------------------------------------------------------------------------- mistura
class Bus:
    def __init__(self, n, pan=0.0, gain_db=0.0, echo=0.0, width=0.0):
        self.x = np.zeros(n)
        self.pan, self.gain, self.echo, self.width = pan, db(gain_db), echo, width

    def add(self, at, y):
        at = int(at)
        if at >= len(self.x) or at < 0:
            return
        m = min(len(y), len(self.x) - at)
        self.x[at:at + m] += y[:m]


def pan_lr(x, pan, width=0.0):
    a = (pan + 1) * np.pi / 4
    l, r = np.cos(a) * x, np.sin(a) * x
    if width > 0:                                   # alarga com um atraso curto num dos lados
        d = int(0.013 * SR)
        r = (1 - width) * r + width * np.concatenate([np.zeros(d), r[:-d]])
    return l, r


def echo(send_l, send_r, delay_l, delay_r, fb=0.38, lp_fc=3200):
    """Eco estéreo com realimentação filtrada (como o eco do chip do Super Nintendo)."""
    outs = []
    for x, d in ((send_l, delay_l), (send_r, delay_r)):
        d = int(d)
        y = np.zeros(len(x) + d)
        y[d:] = x
        sos = sg.butter(1, lp_fc, "low", fs=SR, output="sos")
        zi = np.zeros((sos.shape[0], 2))
        for s in range(d, len(y), d):           # bloco a bloco: cada bloco depende do anterior
            prev = y[s - d:min(s, len(y) - d)]
            fbk, zi = sg.sosfilt(sos, prev, zi=zi)
            e = min(s + d, len(y))
            y[s:e] += fb * fbk[:e - s]
        outs.append(y[:len(x)])
    return outs
