"""Gera as músicas do Racha Brasil.

Uso: python3 render.py <pasta de saída> [id da música ...]
Sem ids, gera todas (também as opções de options.py). Para cada música sai <id>.wav (32 kHz, estéreo) pronta para tocar em laço:
o fim emenda no começo (o eco que passa do fim volta para o começo do arquivo).
"""
import os
import sys
import zlib

import numpy as np
import soundfile as sf

import synth as S
from songs import SONGS
from options import OPTIONS

STEP_COMP = {
    # passo, duração (semicolcheias), força
    "power8":  [(i * 2, 2, 1.0 if i % 4 == 0 else 0.8) for i in range(8)],
    "power_half": [(0, 8, 1.0), (8, 8, 0.9)],
    "stabs":   [(0, 2, 1.0), (6, 2, 0.85), (10, 2, 0.9)],
    "skank":   [(2, 1, 0.8), (6, 1, 0.8), (10, 1, 0.8), (14, 1, 0.8)],
    "epiano":  [(0, 6, 0.8), (6, 4, 0.6), (12, 4, 0.55)],
    "pad":     [(0, 16, 0.7)],
    "organ":   [(0, 16, 0.7)],
    "strum":   [(0, 3, 0.9), (4, 2, 0.6), (6, 2, 0.75), (8, 3, 0.85), (12, 2, 0.6), (14, 2, 0.75)],
    "cavaco":  [(0, 1, 0.8), (2, 1, 0.6), (3, 1, 0.75), (5, 1, 0.7), (7, 1, 0.75), (8, 1, 0.6),
                (10, 1, 0.75), (11, 1, 0.6), (13, 1, 0.75), (15, 1, 0.6)],
}
# barramento de cada parte: (pan, ganho dB, eco, largura)
BUS = {
    "drums": (0.0, -3.0, 0.05, 0.0), "bass": (0.0, -4.0, 0.0, 0.0),
    "power8": (-0.35, -6.0, 0.05, 0.6), "power_half": (0.35, -9.0, 0.08, 0.6),
    "stabs": (0.3, -7.0, 0.2, 0.3), "skank": (0.35, -12.0, 0.15, 0.3), "epiano": (-0.25, -9.0, 0.15, 0.4),
    "pad": (0.0, -5.0, 0.1, 0.7), "organ": (-0.2, -14.0, 0.1, 0.5), "strum": (-0.3, -10.0, 0.1, 0.4),
    "cavaco": (0.35, -8.0, 0.12, 0.3), "arp": (0.4, -12.0, 0.3, 0.3),
    "lead": (0.0, -4.0, 0.28, 0.15), "harmony": (-0.3, -9.0, 0.28, 0.15),
}
COMP_INST = {"power8": "power", "power_half": "power", "stabs": "brass", "skank": "epiano",
             "epiano": "epiano", "pad": "pad", "organ": "organ", "strum": "pluck", "cavaco": "pluck"}


class Song:
    def __init__(self, spec):
        self.spec = spec
        self.scale = S.SCALES[spec["mode"]]
        self.key = S.KEYS[spec["key"]]
        self.tonic = 60 + self.key - (12 if self.key > 7 else 0) + spec.get("lead_shift", 0)
        self.step = 60.0 / spec["bpm"] / 4 * S.SR       # amostras por semicolcheia
        self.swing = spec.get("swing", 0.0)
        self.rng = np.random.default_rng(zlib.crc32(spec["id"].encode()))

    def t(self, bar, step):
        """Amostra onde cai uma semicolcheia (com suingue nas semicolcheias pares de cada colcheia)."""
        s = bar * 16 + step
        off = self.swing * self.step if (step % 2 == 1) else 0.0
        return s * self.step + off

    def bass_midi(self, root_pc):
        m = 36 + root_pc
        return m if m <= 45 else m - 12

    def voicing(self, root_pc, ivs, center=62):
        notes = []
        for iv in ivs:
            m = 48 + (root_pc + iv) % 12
            while m < center - 6:
                m += 12
            notes.append(m)
        return sorted(notes)


def render_song(spec, stats=None):
    song = Song(spec)
    rng = song.rng
    sections = spec["sections"]
    order = spec["order"]
    total_bars = sum(len(S.parse_progression(sections[o]["chords"], song.scale)) for o in order)
    loop_len = int(total_bars * 16 * song.step)
    n = loop_len + int(4 * S.SR)
    buses = {k: S.Bus(n, *v) for k, v in BUS.items()}
    drum_l = np.zeros(n)
    drum_r = np.zeros(n)

    def drum(piece, at, vel):
        x = S.KIT[piece] * S.KIT_GAIN[piece] * vel * (0.92 + 0.16 * rng.random())
        at = int(at + rng.normal(0, 0.0015 * S.SR))
        at = max(at, 0)
        m = min(len(x), n - at)
        l, r = S.pan_lr(x[:m], S.KIT_PAN[piece])
        drum_l[at:at + m] += l
        drum_r[at:at + m] += r

    def play(bus, inst, midi, at, steps, vel):
        hold = max(1, int(steps * song.step * 0.92))
        buses[bus].add(at, S.INSTRUMENTS[inst](S.mtof(midi), hold, vel, rng))

    bar0 = 0
    for si, name in enumerate(order):
        sec = sections[name]
        prog = S.parse_progression(sec["chords"], song.scale)
        nbars = len(prog)
        nxt = order[(si + 1) % len(order)]
        next_prog = S.parse_progression(sections[nxt]["chords"], song.scale)
        groove = S.GROOVES[sec.get("drums", "rock")]
        fill = sec.get("fill", "snare")

        for b in range(nbars):
            bar = bar0 + b
            last = b == nbars - 1
            # ---------------- bateria
            if b == 0 and sec.get("crash", True) and groove:
                drum("C", song.t(bar, 0), 1.0)
            for piece, pat in groove.items():
                for st, ch in enumerate(pat):
                    if ch == ".":
                        continue
                    if last and fill and st >= 12 and piece in ("S", "K", "H", "O", "R"):
                        continue
                    drum(piece, song.t(bar, st), S.VEL[ch])
            if last and fill and groove:
                if fill == "toms":
                    for k, p in enumerate("TTMMLLUU"[:4]):
                        drum(p, song.t(bar, 12 + k), 0.7 + 0.1 * k)
                else:
                    for k in range(4):
                        drum("S", song.t(bar, 12 + k), 0.45 + 0.15 * k)
                    drum("K", song.t(bar, 12), 0.8)

            # ---------------- baixo
            style = sec.get("bass", "octave8")
            for half_i, (root, ivs) in enumerate(prog[b]):
                span = 16 // len(prog[b])
                s0 = half_i * span
                r = song.bass_midi((song.key + root) % 12)
                fifth = r + ivs[2] if len(ivs) > 2 else r + 7
                inst = "slap" if style == "funk16" else "bass"
                if style == "octave8":
                    pat = [(s, 2, r + (12 if (s // 2) % 2 else 0), 0.9 if s % 4 == 0 else 0.75) for s in range(0, span, 2)]
                elif style == "drive8":
                    pat = [(s, 2, r, 0.95 if s % 8 == 0 else 0.75) for s in range(0, span, 2)]
                elif style == "funk16":
                    base = [(0, 2, r, 1.0), (3, 1, r + 12, 0.85), (6, 2, r, 0.7), (8, 2, fifth, 0.8),
                            (10, 1, r + 12, 0.95), (11, 1, r, 0.45), (14, 2, r + 10 if ivs[1] == 3 else fifth, 0.75)]
                    pat = [p for p in base if p[0] < span]
                elif style == "samba":
                    pat = []
                    for h in range(0, span, 8):
                        pat += [(h, 3, r, 0.85), (h + 3, 1, r, 0.5), (h + 4, 3, fifth - 12, 1.0)]
                elif style == "country":
                    pat = [(s, 3, r if (s // 4) % 2 == 0 else fifth - 12, 0.85) for s in range(0, span, 4)]
                elif style == "walk":
                    nroot = song.bass_midi((song.key + next_prog[0][0][0]) % 12) if last else \
                        song.bass_midi((song.key + prog[(b + 1) % nbars][0][0]) % 12)
                    tones = [r, r + ivs[1], fifth, nroot + (1 if nroot < r + 6 else -1)]
                    pat = [(s, 4, tones[(s // 4) % 4], 0.8) for s in range(0, span, 4)]
                elif style == "bossa":
                    pat = [p for p in [(0, 6, r, 0.9), (6, 2, fifth - 12, 0.7), (8, 6, fifth - 12, 0.85), (14, 2, r, 0.7)]
                           if p[0] < span]
                elif style == "milonga":
                    pat = []
                    for h in range(0, span, 8):
                        pat += [(h, 3, r, 1.0), (h + 3, 3, fifth - 12, 0.8), (h + 6, 2, r + 12, 0.7)]
                elif style == "sustain":
                    pat = [(0, span, r, 0.9)]
                else:
                    pat = []
                for st, ln, m, v in pat:
                    play("bass", inst, m, song.t(bar, s0 + st), ln, v)

            # ---------------- acompanhamento
            for comp in sec.get("comp", []):
                if comp == "arp":
                    for st in range(16):
                        root, ivs = S.chord_at(prog, b, st)
                        tones = song.voicing((song.key + root) % 12, ivs, center=76)
                        seq = tones + [tones[0] + 12] + tones[::-1][1:-1] if len(tones) > 2 else tones
                        m = seq[st % len(seq)]
                        play("arp", "bell", m, song.t(bar, st), 1, 0.55 if st % 4 else 0.75)
                    continue
                for st, ln, v in STEP_COMP[comp]:
                    root, ivs = S.chord_at(prog, b, st)
                    pc = (song.key + root) % 12
                    if comp in ("power8", "power_half"):
                        m = 40 + pc if pc < 8 else 28 + pc
                        mute = comp == "power8"
                        hold = max(1, int(ln * song.step * 0.92))
                        y = S.inst_power(S.mtof(m), hold, v, rng, mute=mute)
                        buses[comp].add(song.t(bar, st), y)
                    else:
                        center = 64 if comp != "cavaco" else 70
                        for k, m in enumerate(song.voicing(pc, ivs, center)):
                            strum = k * 0.012 * S.SR if comp in ("strum", "cavaco") else 0
                            play(comp, COMP_INST[comp], m, song.t(bar, st) + strum, ln, v * 0.7)

        # ---------------- melodia
        mel = sec.get("melody")
        if mel:
            lead = sec.get("lead", "saw")
            bars = S.parse_bars(mel)
            assert len(bars) == nbars, f"{spec['id']}/{name}: {len(bars)} compassos de melodia, {nbars} de acordes"
            for b, toks in enumerate(bars):
                st = 0
                for tok in toks:
                    deg, ln = tok.split(":")
                    ln = int(ln)
                    if deg != "r":
                        m = song.tonic + S.degree_semi(deg, song.scale) + sec.get("oct", 0)
                        acc = 1.0 if st % 4 == 0 else 0.85
                        play("lead", lead, m, song.t(bar0 + b, st), ln, acc)
                        if sec.get("harmony"):
                            mh = song.tonic + S.degree_semi(_third_below(deg), song.scale) + sec.get("oct", 0)
                            play("harmony", sec.get("harmony_lead", lead), mh, song.t(bar0 + b, st), ln, acc * 0.8)
                    st += ln
                assert st == 16, f"{spec['id']}/{name} compasso {b + 1}: {st} semicolcheias"
        bar0 += nbars

    # ---------------- mistura
    beat = 60.0 / spec["bpm"] * S.SR
    out_l = drum_l * S.db(BUS["drums"][1])
    out_r = drum_r * S.db(BUS["drums"][1])
    send_l = np.zeros(n)
    send_r = np.zeros(n)
    for name, bus in buses.items():
        x = bus.x * bus.gain * spec.get("mix", {}).get(name, 1.0)
        l, r = S.pan_lr(x, bus.pan, bus.width)
        if stats is not None:
            stats[name] = float(np.sqrt(np.mean(x ** 2)))
        out_l += l
        out_r += r
        send_l += l * bus.echo
        send_r += r * bus.echo
    if stats is not None:
        stats["drums"] = float(np.sqrt(np.mean((drum_l + drum_r) ** 2) / 2))
    el, er = S.echo(send_l, send_r, beat * 0.75, beat * 1.0, fb=0.35)
    out_l += el
    out_r += er

    # laço: o que passa do fim volta para o começo
    y = np.stack([out_l, out_r], axis=1)
    loop = y[:loop_len].copy()
    tail = y[loop_len:]
    loop[:len(tail)] += tail
    loop = S.hp(loop.T, 30).T
    loop = np.stack([S.lp(loop[:, 0], 12000), S.lp(loop[:, 1], 12000)], axis=1)   # brilho do SNES
    # nível: RMS alvo e limite de pico suave
    rms = np.sqrt(np.mean(loop ** 2))
    loop *= S.db(-16) / rms
    loop = np.tanh(loop * 1.15) / 1.15
    peak = np.max(np.abs(loop))
    if peak > 0.95:
        loop *= 0.95 / peak
    return loop, total_bars, loop_len / S.SR


def _third_below(deg):
    acc = deg[0] if deg[0] in "#b" else ""
    d = int(deg[len(acc):])
    return str(d - 2)


def main(out, ids):
    os.makedirs(out, exist_ok=True)
    for spec in SONGS + OPTIONS:
        if ids and spec["id"] not in ids:
            continue
        st = {}
        y, bars, secs = render_song(spec, st)
        ref = max(st.values())
        print("   ", "  ".join(f"{k} {20 * np.log10(v / ref):.0f}" for k, v in sorted(st.items(), key=lambda kv: -kv[1]) if v > 0))
        path = os.path.join(out, spec["id"] + ".wav")
        sf.write(path, y.astype(np.float32), S.SR, subtype="PCM_16")
        print(f"{spec['id']}: {bars} compassos, {secs:.1f} s, pico {np.max(np.abs(y)):.2f}")


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2:])
