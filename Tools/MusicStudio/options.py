"""Opções novas para as músicas que o usuário pediu para refazer (2026-12-18): três por música.
Mesma notação de songs.py. O id é <música>_a, _b ou _c; a escolhida troca a de songs.py.
"""
from songs import song

OPTIONS = [
    # ------------------------------------------------------------ Corrida Rápida
    song("corrida_rapida_a", "Corrida Rápida A: Turbo", "B", "major", 168, {
        "intro": {"chords": "1 1", "drums": "fast", "bass": "octave8", "comp": ["power8"]},
        "A": {"chords": "1 4 2 5 | 1 4 5 5", "drums": "fast", "bass": "octave8", "comp": ["power8"],
              "lead": "saw", "harmony_lead": "square",
              "melody": "8:2 r:2 8:2 9:2 10:4 8:4 | 11:2 r:2 10:2 9:2 8:4 6:4 | 9:2 r:2 9:2 10:2 11:4 9:4 | 12:8 r:4 12:2 13:2 |"
                        "15:2 r:2 15:2 14:2 13:4 12:4 | 13:2 r:2 12:2 11:2 10:4 8:4 | 9:4 10:4 11:4 12:4 | 12:12 r:4"},
        "B": {"chords": "6 4 1 5 | 2 4 5 5", "drums": "rock", "bass": "drive8", "comp": ["stabs", "pad"],
              "lead": "brass",
              "melody": "10:6 9:2 8:4 6:4 | 11:6 10:2 8:8 | 8:4 10:4 12:4 15:4 | 14:12 r:4 |"
                        "13:6 12:2 10:4 9:4 | 11:4 12:4 13:4 11:4 | 12:2 12:2 12:2 14:2 12:4 r:4 | 12:2 13:2 14:2 15:2 16:8"},
        "C": {"chords": "4 4 5 5 | 6 6 5 5", "drums": "fast", "bass": "octave8", "comp": ["power_half", "arp"],
              "lead": "square",
              "melody": "11:4 13:4 15:4 13:4 | 11:4 13:4 15:8 | 14:4 12:4 9:4 12:4 | 14:16 |"
                        "13:4 15:4 17:4 15:4 | 13:4 10:4 13:8 | 12:4 11:4 10:4 9:4 | 12:8 r:8"},
    }),

    song("corrida_rapida_b", "Corrida Rápida B: Neon", "G", "minor", 158, {
        "intro": {"chords": "1 1", "drums": "rock2", "bass": "drive8", "comp": ["arp"]},
        "A": {"chords": "1 3 7 4 | 1 3 7 5M", "drums": "rock2", "bass": "drive8", "comp": ["arp", "pad"],
              "lead": "square",
              "melody": "8:4 7:2 8:2 10:4 8:4 | 10:4 12:4 10:2 8:2 7:4 | 7:4 5:2 7:2 9:4 7:4 | 8:12 r:4 |"
                        "8:4 7:2 8:2 10:4 12:4 | 13:4 12:2 10:2 12:8 | 11:4 9:2 7:2 9:4 11:4 | #7:8 9:4 r:4"},
        "B": {"chords": "6 7 1 1 | 4 5M 1 1", "drums": "rock2", "bass": "octave8", "comp": ["arp", "power8"],
              "lead": "saw", "oct": -12,
              "melody": "13:2 12:2 10:4 13:4 15:4 | 14:2 12:2 11:4 14:4 16:4 | 15:8 12:8 | 15:12 r:4 |"
                        "11:4 13:4 15:4 13:4 | 12:4 #14:4 16:4 #14:4 | 15:16 | r:16"},
        "C": {"chords": "4 4 6 6 | 7 7 5M 5M", "drums": "half", "bass": "sustain", "comp": ["pad", "arp"],
              "lead": "saw", "oct": -12, "fill": "toms",
              "melody": "11:8 13:8 | 15:12 13:4 | 13:8 12:8 | 10:16 | 14:8 12:8 | 11:8 9:8 | #7:8 9:8 | 12:16"},
    }),

    song("corrida_rapida_c", "Corrida Rápida C: Fusion", "F", "major", 150, {
        "intro": {"chords": "47 37", "drums": "funk", "bass": "funk16", "comp": ["stabs"]},
        "A": {"chords": "47 37 27 17 | 47 37 27 57", "drums": "funk", "bass": "funk16", "comp": ["stabs", "epiano"],
              "lead": "brass", "harmony_lead": "square",
              "melody": "8:2 r:1 10:1 r:2 12:2 r:2 13:2 12:4 | 10:2 r:2 8:2 9:2 r:2 10:6 |"
                        "9:2 r:1 11:1 r:2 13:2 r:2 14:2 13:4 | 12:12 r:4 | 13:2 r:1 15:1 r:2 13:2 r:2 12:2 10:4 |"
                        "9:2 r:2 10:2 12:2 r:2 15:6 | 14:4 12:4 13:4 11:4 | 12:16"},
        "B": {"chords": "67 37 47 57 | 67 37 27 57", "drums": "funk", "bass": "funk16", "comp": ["epiano", "pad"],
              "lead": "saw",
              "melody": "10:4 13:4 12:2 10:2 9:4 | 8:4 10:4 12:8 | 11:4 13:4 15:2 13:2 11:4 | 12:12 r:4 |"
                        "10:4 13:4 15:2 16:2 17:4 | 15:4 13:4 12:8 | 11:2 12:2 13:2 14:2 15:4 13:4 | 12:16"},
        "C": {"chords": "1 1 b7 b7 | 4 4 5 5", "drums": "rock", "bass": "octave8", "comp": ["power_half", "pad"],
              "lead": "saw",
              "melody": "15:4 12:4 13:4 15:4 | 17:8 15:8 | b14:4 12:4 b14:4 15:4 | 12:16 |"
                        "11:4 13:4 15:4 18:4 | 17:4 15:4 13:8 | 12:4 14:4 16:4 19:4 | 19:8 r:8"},
    }, lead_shift=-12),

    # ------------------------------------------------------------ Opções
    song("opcoes_a", "Opções A: Bossa", "D", "major", 112, {
        "intro": {"chords": "17 17", "drums": "bossa", "bass": "bossa", "comp": ["epiano"], "crash": False},
        "A": {"chords": "17 17 27 57 | 37 67 27 57", "drums": "bossa", "bass": "bossa", "comp": ["epiano"],
              "lead": "flute", "crash": False, "fill": None,
              "melody": "5:6 3:2 5:4 6:4 | 5:12 r:4 | 6:4 5:2 4:2 6:4 8:4 | 7:12 r:4 |"
                        "3:6 2:2 3:4 5:4 | 6:6 5:2 6:4 8:4 | 9:4 8:2 6:2 5:4 4:4 | 5:12 r:4"},
        "B": {"chords": "47 47 37 67 | 27 57 17 17", "drums": "bossa", "bass": "bossa", "comp": ["epiano", "pad"],
              "lead": "flute", "crash": False, "fill": None,
              "melody": "8:6 7:2 6:4 5:4 | 6:12 r:4 | 7:6 6:2 5:4 3:4 | 5:12 r:4 |"
                        "6:4 8:4 10:4 9:4 | 8:4 6:4 4:8 | 3:4 5:4 2:8 | 1:12 r:4"},
        "C": {"chords": "67 27 57 17 | 47 37 27 57", "drums": "bossa", "bass": "bossa", "comp": ["pad"],
              "lead": "bell", "crash": False, "fill": None,
              "melody": "10:4 9:4 8:4 6:4 | 9:4 8:4 7:4 5:4 | 8:8 7:4 5:4 | 8:16 |"
                        "11:4 10:4 8:4 6:4 | 10:4 9:4 8:4 5:4 | 6:4 7:4 8:4 9:4 | 5:12 r:4"},
    }),

    song("opcoes_b", "Opções B: Garagem de noite", "A", "dorian", 92, {
        "intro": {"chords": "17 47", "drums": "half", "bass": "sustain", "comp": ["epiano"], "crash": False},
        "A": {"chords": "17 47 17 47 | 67 47 5M7 5M7", "drums": "half", "bass": "sustain", "comp": ["epiano", "pad"],
              "lead": "bell", "crash": False, "fill": None,
              "melody": "5:4 8:4 7:2 5:2 3:4 | 4:8 r:8 | 5:4 8:4 10:2 8:2 7:4 | 8:8 r:8 |"
                        "6:4 8:4 10:4 8:4 | 11:6 10:2 8:8 | 9:4 #7:4 5:4 #7:4 | 8:12 r:4"},
        "B": {"chords": "37 37 47 47 | 67 67 5M7 5M7", "drums": "half", "bass": "sustain", "comp": ["epiano", "pad"],
              "lead": "flute", "crash": False, "fill": None, "oct": -12,
              "melody": "10:8 9:4 8:4 | 7:12 r:4 | 11:8 10:4 8:4 | 9:12 r:4 |"
                        "13:4 12:4 10:4 8:4 | 9:4 10:4 11:8 | 12:4 #14:4 12:4 9:4 | #7:12 r:4"},
        "C": {"chords": "47 47 17 17 | 47 47 5M7 5M7", "drums": "half", "bass": "sustain", "comp": ["pad"],
              "lead": "epiano", "crash": False, "fill": None, "oct": -12,
              "melody": "8:2 10:2 12:4 11:4 10:4 | 8:16 | 8:2 10:2 12:4 13:4 12:4 | 10:16 |"
                        "11:4 12:4 13:4 15:4 | 13:16 | 12:4 #14:4 16:4 #14:4 | 12:16"},
    }, lead_shift=12),

    song("opcoes_c", "Opções C: Jazz no balcão", "G", "major", 118, {
        "intro": {"chords": "1 67", "drums": "light", "bass": "walk", "comp": ["organ"], "crash": False},
        "A": {"chords": "1 67 27 57 | 37 67 27 57", "drums": "light", "bass": "walk", "comp": ["organ"],
              "lead": "bell", "crash": False, "fill": None,
              "melody": "3:2 5:2 8:4 7:2 6:2 5:4 | 6:8 r:4 8:4 | 9:2 8:2 6:4 4:2 6:2 8:4 | 7:8 r:8 |"
                        "3:2 5:2 8:4 10:2 9:2 8:4 | 6:2 8:2 10:4 9:4 8:4 | 9:4 8:4 6:4 4:4 | 5:8 r:8"},
        "B": {"chords": "47 47 37 67 | 27 27 57 57", "drums": "light", "bass": "walk", "comp": ["organ", "epiano"],
              "lead": "square", "crash": False, "fill": None, "oct": -12,
              "melody": "8:4 10:4 12:4 10:4 | 13:8 12:8 | 10:4 12:4 10:2 8:2 7:4 | 8:12 r:4 |"
                        "9:4 11:4 13:4 11:4 | 12:4 11:4 9:4 7:4 | 6:2 7:2 9:2 11:2 12:4 r:4 | 12:12 r:4"},
        "C": {"chords": "67 67 27 27 | 37 67 27 57", "drums": "light", "bass": "walk", "comp": ["organ"],
              "lead": "flute", "crash": False, "fill": None, "oct": -12,
              "melody": "13:8 12:4 10:4 | 9:16 | 12:8 11:4 9:4 | 8:16 |"
                        "10:4 12:4 13:4 15:4 | 13:4 12:4 10:4 8:4 | 9:4 10:4 11:4 12:4 | 12:16"},
    }, swing=0.35),

    # ------------------------------------------------------------ Velopark
    song("pista_velopark_a", "Velopark A: Guitarras gêmeas", "E", "minor", 154, {
        "intro": {"chords": "1 1", "drums": "rock2", "bass": "octave8", "comp": ["power8"]},
        "A": {"chords": "1 6 7 1 | 1 6 4 5M", "drums": "rock2", "bass": "octave8", "comp": ["power8"],
              "lead": "guitar", "harmony": True,
              "melody": "8:2 7:2 8:2 10:2 8:4 5:4 | 6:2 5:2 6:2 8:2 6:4 3:4 | 7:2 6:2 7:2 9:2 7:4 5:4 | 8:12 r:4 |"
                        "8:2 7:2 8:2 10:2 12:4 10:4 | 13:2 12:2 10:2 8:2 10:4 13:4 | 11:4 10:4 9:4 8:4 | #7:8 9:4 r:4"},
        "B": {"chords": "6 7 3 6 | 4 7 5M 5M", "drums": "rock", "bass": "drive8", "comp": ["power8", "pad"],
              "lead": "guitar", "oct": -12,
              "melody": "13:6 12:2 10:4 8:4 | 14:6 12:2 11:4 9:4 | 12:4 10:4 8:4 12:4 | 13:12 r:4 |"
                        "11:4 13:4 15:4 13:4 | 14:4 12:4 9:4 7:4 | #7:4 9:4 12:4 #14:4 | 12:16"},
        "C": {"chords": "4 4 6 6 | 7 7 5M 5M", "drums": "fast", "bass": "octave8", "comp": ["power_half", "pad"],
              "lead": "saw", "oct": -12,
              "melody": "11:8 13:4 15:4 | 15:8 13:8 | 13:8 15:4 17:4 | 17:16 | 16:8 14:4 12:4 | 14:8 12:4 11:4 | #14:8 12:8 | #14:16"},
    }),

    song("pista_velopark_b", "Velopark B: Fliperama", "A", "major", 160, {
        "intro": {"chords": "1 1", "drums": "fast", "bass": "octave8", "comp": ["arp"]},
        "A": {"chords": "1 3 4 5 | 1 3 4 5", "drums": "fast", "bass": "octave8", "comp": ["power8", "arp"],
              "lead": "saw", "harmony_lead": "square",
              "melody": "5:2 8:2 10:2 12:2 10:4 8:4 | 7:2 10:2 12:2 14:2 12:4 10:4 | 8:2 11:2 13:2 15:2 13:4 11:4 | 12:12 r:4 |"
                        "5:2 8:2 10:2 12:2 15:4 12:4 | 14:2 12:2 10:2 7:2 10:4 12:4 | 13:4 15:4 13:4 11:4 | 12:8 r:8"},
        "B": {"chords": "4 5 3 6 | 2 4 5 5", "drums": "rock", "bass": "drive8", "comp": ["stabs", "pad"],
              "lead": "square",
              "melody": "11:4 10:4 8:4 6:4 | 9:8 7:8 | 10:4 9:4 7:4 5:4 | 6:12 r:4 |"
                        "9:4 11:4 13:4 11:4 | 10:4 11:4 13:4 15:4 | 14:2 14:2 14:2 13:2 12:4 10:4 | 12:16"},
        "C": {"chords": "6 6 4 4 | 2 2 5 5", "drums": "fast", "bass": "octave8", "comp": ["power_half", "arp"],
              "lead": "brass",
              "melody": "13:4 12:4 10:4 13:4 | 15:12 r:4 | 11:4 10:4 8:4 11:4 | 13:12 r:4 |"
                        "9:4 11:4 13:4 16:4 | 15:4 13:4 11:4 9:4 | 12:4 11:4 12:4 14:4 | 12:12 r:4"},
    }),

    song("pista_velopark_c", "Velopark C: Milonga", "D", "minor", 140, {
        "intro": {"chords": "1 1", "drums": "milonga", "bass": "milonga", "comp": ["strum"]},
        "A": {"chords": "1 4 5M 1 | 1 4 5M 1", "drums": "milonga", "bass": "milonga", "comp": ["strum"],
              "lead": "organ", "harmony": True,
              "melody": "8:3 7:3 6:2 5:4 3:4 | 4:3 6:3 8:2 6:8 | 5:3 #7:3 9:2 #7:4 5:4 | 3:12 r:4 |"
                        "8:3 7:3 6:2 5:4 8:4 | 11:3 13:3 11:2 9:4 11:4 | 12:3 11:3 9:2 #7:4 9:4 | 8:12 r:4"},
        "B": {"chords": "6 3 4 5M | 4 5M 1 1", "drums": "milonga", "bass": "milonga", "comp": ["strum", "pad"],
              "lead": "organ",
              "melody": "10:4 8:4 6:4 3:4 | 10:4 12:4 10:8 | 11:4 13:4 11:4 8:4 | 12:12 r:4 |"
                        "11:3 13:3 15:2 13:8 | 12:3 #14:3 16:2 #14:8 | 15:4 13:4 12:4 10:4 | 8:12 r:4"},
        "C": {"chords": "4 4 1 1 | 6 6 5M 5M", "drums": "milonga", "bass": "milonga", "comp": ["strum"],
              "lead": "pluck",
              "melody": "11:2 10:2 11:2 13:2 15:8 | 13:2 11:2 10:2 11:2 13:8 | 12:2 10:2 12:2 15:2 17:8 | 15:16 |"
                        "13:2 12:2 13:2 15:2 17:8 | 15:2 13:2 12:2 13:2 10:8 | 12:2 #14:2 16:2 #14:2 12:8 | #14:8 12:8"},
    }),

    # ------------------------------------------------------------ Curitiba
    song("pista_curitiba_a", "Curitiba A: Chuva", "F#", "minor", 146, {
        "intro": {"chords": "1 1", "drums": "rock", "bass": "drive8", "comp": ["power8"]},
        "A": {"chords": "1 4 7 3 | 6 4 5M 5M", "drums": "rock", "bass": "drive8", "comp": ["power8", "pad"],
              "lead": "brass",
              "melody": "5:4 8:4 7:2 5:2 3:4 | 4:4 6:4 8:4 6:4 | 7:4 9:4 11:4 9:4 | 10:12 r:4 |"
                        "10:4 8:4 6:4 8:4 | 11:4 10:4 8:4 6:4 | 5:4 #7:4 9:4 #7:4 | 5:12 r:4"},
        "B": {"chords": "6 7 3 6 | 6 7 5M 5M", "drums": "rock", "bass": "octave8", "comp": ["power8"],
              "lead": "saw",
              "melody": "13:6 12:2 10:8 | 14:6 12:2 11:8 | 12:4 10:4 8:4 10:4 | 13:12 r:4 |"
                        "13:4 15:4 17:4 15:4 | 14:4 16:4 18:4 16:4 | 16:4 #14:4 12:4 #14:4 | 12:16"},
        "C": {"chords": "4 4 5M 5M | 6 6 7 7", "drums": "half", "bass": "sustain", "comp": ["pad", "arp"],
              "lead": "guitar", "fill": "toms",
              "melody": "11:12 10:4 | 9:8 8:8 | 12:16 | #14:8 12:8 | 13:12 12:4 | 10:8 8:8 | 11:16 | 9:8 7:8"},
    }, lead_shift=-12),

    song("pista_curitiba_b", "Curitiba B: Rua XV", "Bb", "major", 156, {
        "intro": {"chords": "1 1", "drums": "fast", "bass": "octave8", "comp": ["arp"]},
        "A": {"chords": "1 6 4 5 | 1 6 2 5", "drums": "fast", "bass": "octave8", "comp": ["arp", "stabs"],
              "lead": "saw", "harmony_lead": "square",
              "melody": "8:4 10:2 12:2 13:4 12:4 | 10:4 8:2 10:2 13:8 | 11:4 13:2 11:2 10:4 8:4 | 9:12 r:4 |"
                        "8:4 10:2 12:2 15:4 13:4 | 12:4 10:2 12:2 13:8 | 9:4 11:2 13:2 16:4 15:4 | 14:12 r:4"},
        "B": {"chords": "4 5 3 6 | 4 5 1 1", "drums": "rock", "bass": "drive8", "comp": ["stabs", "pad"],
              "lead": "brass",
              "melody": "11:4 13:4 15:4 13:4 | 12:4 14:4 16:4 14:4 | 12:4 10:4 7:4 10:4 | 13:12 r:4 |"
                        "11:4 13:4 15:4 18:4 | 16:4 14:4 12:4 9:4 | 10:16 | r:8 5:2 6:2 7:2 8:2"},
        "C": {"chords": "6 6 4 4 | 2 2 5 5", "drums": "rock", "bass": "octave8", "comp": ["power_half", "pad"],
              "lead": "square", "oct": -12,
              "melody": "13:2 12:2 10:4 13:8 | 15:2 13:2 12:4 10:8 | 11:2 13:2 15:4 18:8 | 17:16 |"
                        "9:2 11:2 13:4 16:8 | 15:4 13:4 11:4 9:4 | 12:4 14:4 16:4 14:4 | 12:16"},
    }),

    song("pista_curitiba_c", "Curitiba C: Neblina", "D", "dorian", 128, {
        "intro": {"chords": "1 1", "drums": "funk", "bass": "funk16", "comp": ["skank"]},
        "A": {"chords": "1 7 4 4 | 1 7 3 4", "drums": "funk", "bass": "funk16", "comp": ["skank", "pad"],
              "lead": "saw",
              "melody": "8:2 r:2 8:2 10:2 r:2 12:2 10:2 8:2 | 7:4 9:2 7:2 5:8 | 11:2 r:2 11:2 13:2 r:2 11:2 10:2 9:2 | 8:12 r:4 |"
                        "8:2 r:2 8:2 10:2 r:2 12:2 15:2 13:2 | 14:4 12:2 10:2 9:8 | 10:2 r:2 10:2 12:2 r:2 13:2 12:2 10:2 | 11:12 r:4"},
        "B": {"chords": "3 3 4 4 | 2 2 5M 5M", "drums": "funk", "bass": "funk16", "comp": ["pad", "skank"],
              "lead": "brass",
              "melody": "12:4 10:4 8:4 10:4 | 10:8 12:8 | 11:4 13:4 15:4 13:4 | 15:12 r:4 |"
                        "9:4 11:4 13:4 11:4 | 12:4 11:4 9:4 7:4 | 12:4 #14:4 16:4 #14:4 | 12:16"},
        "C": {"chords": "1 1 1 1 | 4 4 5M 5M", "drums": "funk", "bass": "funk16", "comp": ["stabs"],
              "lead": "saw",
              "melody": "r:16 | r:16 | 8:2 10:2 12:2 15:2 r:8 | 15:2 12:2 10:2 8:2 r:8 |"
                        "11:4 13:4 15:4 13:4 | 11:4 13:4 15:8 | 12:4 #14:4 16:4 #14:4 | 12:16"},
    }, lead_shift=-12),

    # ------------------------------------------------------------ Interlagos
    song("pista_interlagos_a", "Interlagos A: Rock paulista", "C", "major", 158, {
        "intro": {"chords": "1 1", "drums": "fast", "bass": "octave8", "comp": ["power8"]},
        "A": {"chords": "1 5 6 3 | 4 1 4 5", "drums": "fast", "bass": "octave8", "comp": ["power8", "stabs"],
              "lead": "saw", "harmony_lead": "square",
              "melody": "10:4 12:4 13:2 12:2 10:4 | 12:4 14:4 12:2 9:2 7:4 | 10:4 13:4 12:2 10:2 8:4 | 10:12 r:4 |"
                        "11:4 13:4 15:4 13:4 | 12:4 10:4 8:4 10:4 | 11:4 13:4 15:2 13:2 11:4 | 12:12 r:4"},
        "B": {"chords": "6 4 1 5 | 6 4 5 5", "drums": "rock", "bass": "drive8", "comp": ["power8", "pad"],
              "lead": "brass", "oct": -12,
              "melody": "13:6 12:2 10:4 8:4 | 11:6 10:2 8:8 | 8:4 10:4 12:4 15:4 | 14:12 r:4 |"
                        "13:4 15:4 17:4 15:4 | 13:4 11:4 8:4 11:4 | 12:2 12:2 12:2 11:2 12:4 14:4 | 12:16"},
        "C": {"chords": "4 4 1 1 | 2 2 5 5", "drums": "rock2", "bass": "drive8", "comp": ["power_half", "arp"],
              "lead": "guitar", "oct": -12,
              "melody": "11:8 13:4 15:4 | 15:8 13:8 | 12:4 10:4 12:4 15:4 | 17:16 |"
                        "16:8 13:4 11:4 | 9:8 13:8 | 12:4 14:4 16:4 14:4 | 12:16"},
    }),

    song("pista_interlagos_b", "Interlagos B: Samba-funk", "D", "minor", 150, {
        "intro": {"chords": "1 1", "drums": "samba", "bass": "funk16", "comp": ["stabs"]},
        "A": {"chords": "1 4 1 4 | 6 7 5M 5M", "drums": "samba", "bass": "funk16", "comp": ["stabs", "pad"],
              "lead": "brass",
              "melody": "8:3 8:3 10:2 12:4 10:4 | 11:3 11:3 13:2 11:4 8:4 | 8:3 8:3 10:2 12:2 13:2 15:4 | 13:3 12:3 11:2 11:8 |"
                        "10:3 10:3 12:2 13:4 10:4 | 9:3 9:3 11:2 14:4 11:4 | #7:3 9:3 12:2 #14:4 12:4 | 9:12 r:4"},
        "B": {"chords": "6 3 7 1 | 6 3 5M 5M", "drums": "samba", "bass": "funk16", "comp": ["power8", "pad"],
              "lead": "square",
              "melody": "13:4 15:4 17:4 15:4 | 15:4 12:4 10:4 12:4 | 14:4 16:4 18:4 16:4 | 15:12 r:4 |"
                        "13:3 15:3 17:2 20:8 | 17:3 15:3 12:2 10:8 | 12:4 #14:4 16:4 19:4 | 16:16"},
        "C": {"chords": "1 1 1 1 | 6 7 5M 5M", "drums": "samba", "bass": "funk16", "comp": ["stabs"],
              "lead": "saw", "fill": None,
              "melody": "r:16 | r:16 | r:16 | r:16 | 13:4 15:4 17:4 15:4 | 14:4 16:4 18:4 16:4 | 16:4 #14:4 12:4 #14:4 | 12:16"},
    }, lead_shift=-12),

    song("pista_interlagos_c", "Interlagos C: Grande prêmio", "E", "minor", 160, {
        "intro": {"chords": "1 1", "drums": "fast", "bass": "drive8", "comp": ["arp"]},
        "A": {"chords": "1 3 6 7 | 1 3 4 5M", "drums": "fast", "bass": "drive8", "comp": ["arp", "power_half"],
              "lead": "guitar",
              "melody": "8:2 10:2 12:4 15:4 12:4 | 10:2 12:2 15:4 17:4 15:4 | 13:4 12:4 10:4 8:4 | 9:4 11:4 14:8 |"
                        "8:2 10:2 12:4 15:4 12:4 | 10:2 12:2 15:4 17:4 19:4 | 18:4 15:4 13:4 11:4 | #14:12 r:4"},
        "B": {"chords": "4 4 1 1 | 6 6 5M 5M", "drums": "rock", "bass": "octave8", "comp": ["power8", "pad"],
              "lead": "brass",
              "melody": "11:4 13:4 15:4 13:4 | 11:4 10:4 8:4 10:4 | 12:6 11:2 10:4 8:4 | 12:12 r:4 |"
                        "13:4 15:4 17:4 15:4 | 13:4 12:4 10:4 13:4 | 12:4 #14:4 16:4 #14:4 | 12:16"},
        "C": {"chords": "6 6 7 7 | 4 4 5M 5M", "drums": "half", "bass": "sustain", "comp": ["pad", "arp"],
              "lead": "saw", "fill": "toms",
              "melody": "13:8 15:8 | 17:16 | 14:8 16:8 | 18:16 | 15:8 13:8 | 11:8 15:8 | 16:8 #14:8 | 12:16"},
    }, lead_shift=-12),

    # ------------------------------------------------------------ Piracicaba
    song("pista_piracicaba_a", "Piracicaba A: Rock de estrada", "G", "major", 150, {
        "intro": {"chords": "1 1", "drums": "rock", "bass": "octave8", "comp": ["strum"]},
        "A": {"chords": "1 1 4 4 | 1 1 5 5", "drums": "rock", "bass": "octave8", "comp": ["strum", "power8"],
              "lead": "guitar", "harmony_lead": "guitar",
              "melody": "8:2 10:2 12:4 10:2 8:2 5:4 | 6:2 5:2 3:2 5:2 8:8 | 8:2 11:2 13:4 11:2 10:2 8:4 | 6:12 r:4 |"
                        "8:2 10:2 12:4 15:4 12:4 | 13:2 12:2 10:2 12:2 8:8 | 9:2 7:2 5:2 7:2 9:4 12:4 | 9:12 r:4"},
        "B": {"chords": "4 5 1 6 | 4 5 1 1", "drums": "rock", "bass": "drive8", "comp": ["power8", "strum"],
              "lead": "organ",
              "melody": "11:4 13:4 12:4 11:4 | 12:4 14:4 12:4 9:4 | 10:4 12:4 15:4 12:4 | 13:12 r:4 |"
                        "11:4 13:4 15:4 13:4 | 12:4 14:4 16:4 14:4 | 15:6 14:2 12:4 10:4 | 8:12 r:4"},
        "C": {"chords": "6 6 4 4 | 2 2 5 5", "drums": "fast", "bass": "octave8", "comp": ["power_half", "strum"],
              "lead": "guitar",
              "melody": "13:4 12:4 10:4 13:4 | 15:12 r:4 | 11:4 13:4 15:4 18:4 | 17:12 r:4 |"
                        "9:4 11:4 13:4 16:4 | 15:4 13:4 11:4 9:4 | 12:4 14:4 16:4 14:4 | 12:16"},
    }, lead_shift=-12),

    song("pista_piracicaba_b", "Piracicaba B: Beira-rio", "Eb", "major", 144, {
        "intro": {"chords": "1 1", "drums": "rock2", "bass": "drive8", "comp": ["arp"]},
        "A": {"chords": "1 4 6 5 | 1 4 2 5", "drums": "rock2", "bass": "drive8", "comp": ["pad", "arp"],
              "lead": "square",
              "melody": "5:4 8:4 10:4 8:4 | 11:4 10:2 8:2 6:8 | 6:4 8:4 10:4 13:4 | 12:12 r:4 |"
                        "5:4 8:4 10:4 12:4 | 13:4 11:2 13:2 15:8 | 16:4 13:4 11:4 9:4 | 12:12 r:4"},
        "B": {"chords": "6 6 4 4 | 2 2 5 5", "drums": "rock2", "bass": "octave8", "comp": ["power8", "pad"],
              "lead": "saw",
              "melody": "10:4 13:4 15:4 13:4 | 12:4 10:4 8:4 10:4 | 11:4 13:4 15:4 18:4 | 17:4 15:4 13:8 |"
                        "9:2 11:2 13:4 9:2 11:2 13:4 | 16:4 15:4 13:4 11:4 | 12:2 14:2 16:4 12:2 14:2 16:4 | 19:16"},
        "C": {"chords": "4 5 3 6 | 4 5 1 1", "drums": "half", "bass": "sustain", "comp": ["pad", "arp"],
              "lead": "brass", "fill": "toms",
              "melody": "11:8 12:8 | 14:8 12:8 | 10:8 12:8 | 13:16 | 11:8 13:8 | 14:8 16:8 | 15:16 | r:16"},
    }, lead_shift=-12),

    song("pista_piracicaba_c", "Piracicaba C: Moda acelerada", "A", "major", 160, {
        "intro": {"chords": "1 1", "drums": "fast", "bass": "country", "comp": ["strum"]},
        "A": {"chords": "1 1 5 5 | 5 5 1 1", "drums": "fast", "bass": "country", "comp": ["strum", "stabs"],
              "lead": "pluck", "harmony": True,
              "melody": "3:2 5:2 8:4 7:2 5:2 3:4 | 2:2 3:2 5:4 3:8 | 2:2 4:2 7:4 6:2 5:2 4:4 | 5:12 r:4 |"
                        "5:2 7:2 9:4 8:2 7:2 5:4 | 4:2 5:2 7:4 9:8 | 8:2 7:2 5:2 3:2 2:4 0:4 | 1:12 r:4"},
        "B": {"chords": "4 4 1 1 | 5 5 1 1", "drums": "fast", "bass": "country", "comp": ["strum", "organ"],
              "lead": "pluck", "harmony": True,
              "melody": "4:2 6:2 8:4 6:2 4:2 1:4 | 3:2 5:2 8:4 10:8 | 8:2 10:2 11:4 10:2 8:2 6:4 | 6:12 r:4 |"
                        "5:2 7:2 9:4 11:4 9:4 | 7:2 9:2 7:4 5:8 | 3:2 5:2 8:4 5:2 3:2 2:4 | 1:12 r:4"},
        "C": {"chords": "6 6 4 4 | 2 2 5 5", "drums": "rock2", "bass": "octave8", "comp": ["strum", "power_half"],
              "lead": "brass", "oct": -12,
              "melody": "6:4 8:4 10:4 8:4 | 13:12 r:4 | 4:4 6:4 8:4 11:4 | 10:12 r:4 |"
                        "2:4 4:4 6:4 9:4 | 8:4 6:4 4:4 2:4 | 5:4 7:4 9:4 11:4 | 12:16"},
    }, lead_shift=12),

    # ------------------------------------------------------------ Reta 011
    song("pista_reta011_a", "Reta 011 A: Marginal", "B", "minor", 162, {
        "intro": {"chords": "1 1", "drums": "fast", "bass": "octave8", "comp": ["power8"]},
        "A": {"chords": "1 7 6 5M | 1 7 6 5M", "drums": "fast", "bass": "octave8", "comp": ["power8"],
              "lead": "saw", "harmony_lead": "square",
              "melody": "8:2 8:2 10:2 8:2 12:4 10:4 | 7:2 7:2 9:2 7:2 11:4 9:4 | 6:2 6:2 8:2 6:2 10:4 8:4 | #7:8 5:4 #7:4 |"
                        "8:2 10:2 12:2 15:2 13:4 12:4 | 14:2 12:2 11:2 9:2 11:4 14:4 | 13:4 12:4 10:4 8:4 | #7:4 9:4 12:4 r:4"},
        "B": {"chords": "6 3 7 1 | 6 3 5M 5M", "drums": "fast", "bass": "drive8", "comp": ["power8", "pad"],
              "lead": "brass", "oct": -12,
              "melody": "13:6 12:2 10:8 | 12:6 10:2 8:8 | 14:6 12:2 11:8 | 15:12 r:4 |"
                        "13:4 15:4 17:4 15:4 | 12:4 15:4 17:4 19:4 | 19:8 #14:8 | 16:4 #14:4 12:4 9:4"},
        "C": {"chords": "4 4 6 6 | 4 4 5M 5M", "drums": "rock2", "bass": "drive8", "comp": ["power_half", "pad"],
              "lead": "guitar", "oct": -12,
              "melody": "11:4 13:4 15:4 13:4 | 11:4 10:4 8:4 11:4 | 13:4 15:4 17:4 15:4 | 20:12 r:4 |"
                        "18:4 15:4 13:4 11:4 | 15:4 13:4 11:4 8:4 | 12:4 #14:4 16:4 19:4 | 19:16"},
    }),

    song("pista_reta011_b", "Reta 011 B: Madrugada", "G", "minor", 136, {
        "intro": {"chords": "1 1", "drums": "funk", "bass": "funk16", "comp": ["stabs"]},
        "A": {"chords": "1 4 1 4 | 6 3 5M 5M", "drums": "funk", "bass": "funk16", "comp": ["stabs", "pad"],
              "lead": "brass",
              "melody": "5:2 r:2 5:2 8:2 r:2 7:2 5:4 | 4:2 r:2 4:2 6:2 r:2 8:2 6:4 | 5:2 r:2 5:2 8:2 r:2 10:2 12:4 | 11:12 r:4 |"
                        "13:2 r:2 13:2 12:2 r:2 10:2 8:4 | 10:2 r:2 10:2 12:2 r:2 15:2 12:4 | 12:4 #14:4 16:4 #14:4 | 12:12 r:4"},
        "B": {"chords": "6 7 3 6 | 6 7 5M 5M", "drums": "funk", "bass": "funk16", "comp": ["epiano", "pad"],
              "lead": "saw",
              "melody": "13:4 12:4 10:4 8:4 | 14:6 12:2 11:8 | 10:4 12:4 14:4 12:4 | 13:12 r:4 |"
                        "15:4 13:4 10:4 13:4 | 14:4 16:4 18:4 16:4 | 16:4 #14:4 12:4 9:4 | #7:12 r:4"},
        "C": {"chords": "1 1 1 1 | 4 4 5M 5M", "drums": "funk", "bass": "funk16", "comp": ["stabs"],
              "lead": "square",
              "melody": "r:16 | r:16 | 8:2 r:2 10:2 r:2 12:2 r:2 15:4 | 14:4 12:4 10:8 |"
                        "11:4 13:4 15:4 13:4 | 11:4 13:4 15:8 | 12:4 #14:4 16:4 #14:4 | 12:16"},
    }, lead_shift=-12),

    song("pista_reta011_c", "Reta 011 C: Avenida", "E", "major", 160, {
        "intro": {"chords": "1 1", "drums": "rock2", "bass": "octave8", "comp": ["power8"]},
        "A": {"chords": "1 1 6 6 | 4 4 5 5", "drums": "rock2", "bass": "octave8", "comp": ["power8", "arp"],
              "lead": "square", "harmony_lead": "saw",
              "melody": "8:4 10:4 12:4 15:4 | 14:4 12:2 10:2 12:8 | 13:4 12:4 10:4 8:4 | 10:12 r:4 |"
                        "11:4 13:4 15:4 13:4 | 15:4 13:2 11:2 8:8 | 9:4 12:4 14:4 16:4 | 14:12 r:4"},
        "B": {"chords": "6 4 1 5 | 6 4 5 5", "drums": "rock", "bass": "drive8", "comp": ["power8", "pad"],
              "lead": "brass",
              "melody": "13:2 13:2 13:2 12:2 13:4 15:4 | 15:2 13:2 11:2 13:2 11:8 | 12:2 12:2 12:2 10:2 12:4 15:4 | 14:12 r:4 |"
                        "13:2 13:2 13:2 15:2 17:4 15:4 | 15:2 13:2 11:2 15:2 18:8 | 16:4 14:4 12:4 14:4 | 16:16"},
        "C": {"chords": "4 5 6 6 | 4 5 1 1", "drums": "fast", "bass": "octave8", "comp": ["power_half", "pad"],
              "lead": "guitar",
              "melody": "11:4 13:4 15:4 13:4 | 12:4 14:4 16:4 14:4 | 13:8 15:8 | 17:12 r:4 |"
                        "18:4 17:4 15:4 13:4 | 16:4 14:4 12:4 9:4 | 10:16 | 8:8 r:8"},
    }, lead_shift=-12),
]
