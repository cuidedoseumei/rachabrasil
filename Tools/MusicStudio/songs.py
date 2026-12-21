"""As músicas do Racha Brasil: composições próprias no estilo das trilhas de corrida dos 16 bits
(rock e fusion rápidos, baixo com oitavas, metais, guitarra e eco). Nenhuma melodia é copiada.

Melodias em graus da escala (1 = tônica; 8 = tônica uma oitava acima; 0 = sétimo grau abaixo;
'#'/'b' alteram), com a duração em semicolcheias: "5:4" é o quinto grau por uma semínima. Os
compassos são separados por '|' e cada um soma 16. Acordes em graus, um por compasso ("5M" força
maior, "b7" é o acorde maior um tom abaixo da tônica, "27" leva sétima).

Cada música: introdução de 2 compassos, A (8), B (8), A com segunda voz (8) e ponte C (8), em laço.
"""


def song(id_, title, key, mode, bpm, sections, **extra):
    sections = dict(sections)
    sections["A2"] = {**sections["A"], "harmony": True, **sections.pop("A2", {})}
    spec = {"id": id_, "title": title, "key": key, "mode": mode, "bpm": bpm, "sections": sections,
            "order": ["intro", "A", "B", "A2", "C"]}
    spec.update(extra)
    return spec


SONGS = [
    # ------------------------------------------------------------------------------- menus
    song("menu", "Racha Brasil (menu principal)", "E", "major", 152, {
        "intro": {"chords": "1 1", "drums": "rock", "bass": "octave8", "comp": ["power8"]},
        "A": {"chords": "1 5 6 4 | 1 5 4 5", "drums": "rock", "bass": "octave8", "comp": ["power8", "stabs"],
              "lead": "saw", "harmony_lead": "square",
              "melody": "5:4 8:4 7:2 8:2 9:4 | 9:6 7:2 5:8 | 6:4 8:4 10:4 9:2 8:2 | 8:6 6:2 4:8 |"
                        "5:4 8:4 7:2 8:2 9:4 | 9:4 10:4 11:4 12:4 | 13:6 12:2 10:4 8:4 | 9:12 r:4"},
        "B": {"chords": "6 4 1 5 | 6 4 2 5", "drums": "rock", "bass": "drive8", "comp": ["power_half", "pad"],
              "lead": "brass",
              "melody": "10:2 10:2 10:2 9:2 10:4 12:4 | 13:4 12:4 10:4 8:4 | 8:2 8:2 8:2 7:2 8:4 10:4 | 9:8 r:4 7:4 |"
                        "10:2 10:2 10:2 9:2 10:4 12:4 | 13:4 15:4 13:4 12:4 | 13:6 11:2 9:8 | 12:4 11:4 9:4 7:4"},
        "C": {"chords": "4 5 6 6 | 4 5 1 1", "drums": "fast", "bass": "octave8", "comp": ["power_half", "arp"],
              "lead": "guitar",
              "melody": "8:8 6:4 8:4 | 9:8 7:4 9:4 | 10:4 12:4 13:4 12:4 | 10:12 r:4 |"
                        "11:4 10:4 8:4 6:4 | 7:4 9:4 12:4 11:4 | 12:16 | r:8 5:2 6:2 7:2 8:2"},
    }),

    song("carreira", "Carreira", "A", "minor", 140, {
        "intro": {"chords": "1 7", "drums": "rock", "bass": "drive8", "comp": ["power8"]},
        "A": {"chords": "1 6 3 7 | 1 6 4 5M", "drums": "rock", "bass": "drive8", "comp": ["power8"],
              "lead": "square",
              "melody": "1:4 3:4 5:4 3:2 5:2 | 6:6 5:2 3:4 1:4 | 3:4 5:4 8:4 7:2 5:2 | 7:8 r:4 5:2 7:2 |"
                        "8:4 7:4 5:4 3:2 5:2 | 6:4 8:4 10:4 8:4 | 11:6 10:2 9:4 8:4 | 9:4 #7:4 5:8"},
        "B": {"chords": "6 7 3 6 | 6 7 5M 5M", "drums": "rock", "bass": "octave8", "comp": ["stabs", "pad"],
              "lead": "brass", "oct": -12,
              "melody": "8:2 8:2 10:4 8:2 6:2 8:4 | 9:2 9:2 11:4 9:2 7:2 9:4 | 10:4 12:4 10:4 8:4 | 8:12 r:4 |"
                        "8:2 8:2 10:4 8:2 6:2 8:4 | 9:2 9:2 11:4 12:4 14:4 | 12:8 #14:4 12:4 | 9:4 #7:4 9:4 #7:4"},
        "C": {"chords": "4 4 5M 5M | 6 6 7 5M", "drums": "fast", "bass": "octave8", "comp": ["power_half", "arp"],
              "lead": "guitar", "oct": -12,
              "melody": "4:8 6:4 8:4 | 9:4 8:4 6:4 4:4 | #7:8 5:4 #7:4 | 9:12 r:4 |"
                        "8:8 10:4 8:4 | 12:4 10:4 8:4 6:4 | 11:8 9:4 7:4 | #7:4 9:4 12:4 #14:4"},
    }, lead_shift=12),

    song("corrida_rapida", "Corrida Rápida", "G", "minor", 158, {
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

    song("dinamometro", "Dinamômetro", "E", "dorian", 124, {
        "intro": {"chords": "1 1", "drums": "funk", "bass": "funk16", "comp": []},
        "A": {"chords": "1 1 4 4 | 1 1 4 5M", "drums": "funk", "bass": "funk16", "comp": ["skank"],
              "lead": "square",
              "melody": "r:4 5:2 7:2 8:2 r:2 7:2 5:2 | 4:2 5:2 r:4 3:4 1:4 | r:4 6:2 8:2 9:2 r:2 8:2 6:2 |"
                        "5:2 6:2 r:4 8:8 | r:4 5:2 7:2 8:2 r:2 10:2 12:2 | 11:4 10:2 8:2 7:4 5:4 |"
                        "6:4 8:4 9:2 8:2 6:4 | 5:8 2:4 5:4"},
        "B": {"chords": "3 4 1 1 | 3 4 5M 5M", "drums": "funk", "bass": "funk16", "comp": ["pad", "skank"],
              "lead": "brass", "oct": -12,
              "melody": "10:2 r:2 10:2 r:2 10:2 12:2 r:2 10:2 | 11:2 r:2 11:2 r:2 11:2 13:2 r:2 11:2 |"
                        "12:4 10:4 8:4 7:4 | 8:12 r:4 | 10:2 r:2 10:2 r:2 10:2 12:2 r:2 10:2 |"
                        "11:2 r:2 11:2 r:2 13:2 15:2 r:2 13:2 | 12:8 #14:4 16:4 | 12:4 9:4 #7:4 5:4"},
        "C": {"chords": "1 1 1 1 | 4 4 5M 5M", "drums": "funk", "bass": "funk16", "comp": ["stabs"],
              "lead": "saw", "oct": -12,
              "melody": "r:16 | r:16 | r:16 | r:16 | 13:4 11:4 9:4 8:4 | 9:4 11:4 13:8 | 12:8 #14:8 | 16:8 12:8"},
    }),

    song("multiplayer", "Multiplayer", "F#", "minor", 148, {
        "intro": {"chords": "1 7", "drums": "rock2", "bass": "drive8", "comp": ["power8"]},
        "A": {"chords": "1 7 6 7 | 1 7 6 5M", "drums": "rock2", "bass": "drive8", "comp": ["power8"],
              "lead": "saw",
              "melody": "5:4 8:2 8:2 9:2 8:2 7:4 | 7:4 5:4 7:4 9:4 | 6:4 8:4 10:4 9:2 8:2 | 7:12 r:4 |"
                        "5:4 8:2 8:2 9:2 8:2 10:4 | 12:4 11:4 9:4 7:4 | 10:4 8:4 6:4 10:4 | 12:8 #14:4 9:4"},
        "B": {"chords": "6 3 7 1 | 6 3 7 5M", "drums": "rock", "bass": "drive8", "comp": ["power8", "pad"],
              "lead": "brass", "oct": -12,
              "melody": "13:6 12:2 10:8 | 12:6 10:2 8:8 | 11:4 9:4 7:4 9:4 | 8:12 r:4 |"
                        "13:6 12:2 10:4 13:4 | 15:6 14:2 12:4 10:4 | 14:4 11:4 9:4 7:4 | #7:4 9:4 12:4 #14:4"},
        "C": {"chords": "1 1 6 6 | 4 4 5M 5M", "drums": "fast", "bass": "octave8", "comp": ["power_half", "arp"],
              "lead": "guitar", "oct": -12,
              "melody": "8:2 10:2 12:2 15:2 12:2 10:2 8:4 | 9:2 10:2 12:2 10:2 9:4 8:4 |"
                        "13:2 15:2 17:2 15:2 13:4 10:4 | 12:8 13:8 | 11:4 13:4 15:4 13:4 | 12:4 11:4 10:4 9:4 |"
                        "#14:4 12:4 9:4 #7:4 | 12:16"},
    }),

    song("opcoes", "Opções", "A", "dorian", 92, {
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
    song("pista_velopark", "Velopark", "E", "minor", 154, {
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

    song("pista_curitiba", "Autódromo de Curitiba", "D", "dorian", 128, {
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

    song("pista_interlagos", "Interlagos", "C", "major", 158, {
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

    song("pista_piracicaba", "ECPA Piracicaba", "A", "major", 160, {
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

    song("pista_londrina", "Autódromo de Londrina", "F", "major", 146, {
        "intro": {"chords": "1 b7", "drums": "funk", "bass": "funk16", "comp": ["stabs"]},
        "A": {"chords": "1 b7 4 1 | 1 b7 4 5", "drums": "funk", "bass": "funk16", "comp": ["stabs", "epiano"],
              "lead": "saw",
              "melody": "8:2 8:2 r:2 8:2 10:2 r:2 8:4 | b7:2 b7:2 r:2 b7:2 9:2 r:2 b7:4 |"
                        "4:2 6:2 8:2 r:2 9:2 8:2 6:4 | 8:12 r:4 | 8:2 8:2 r:2 8:2 10:2 r:2 12:4 |"
                        "11:2 9:2 r:2 b7:2 9:2 11:2 9:4 | 11:4 13:4 15:4 13:4 | 12:4 14:4 16:4 r:4"},
        "B": {"chords": "6 6 4 4 | 2 2 5 5", "drums": "funk", "bass": "funk16", "comp": ["epiano"],
              "lead": "brass",
              "melody": "13:6 12:2 10:8 | 13:4 15:4 17:8 | 15:6 13:2 11:8 | 13:4 11:4 9:8 |"
                        "9:4 11:4 13:4 16:4 | 15:8 13:8 | 14:4 12:4 16:4 14:4 | 12:16"},
        "C": {"chords": "4 4 b7 b7 | 4 4 5 5", "drums": "rock", "bass": "octave8", "comp": ["stabs", "pad"],
              "lead": "saw",
              "melody": "11:2 13:2 15:2 13:2 11:4 9:4 | 8:4 9:4 11:8 | b14:2 9:2 11:2 9:2 b7:4 9:4 | b14:16 |"
                        "15:4 13:4 11:4 9:4 | 8:4 11:4 13:8 | 12:4 14:4 16:4 19:4 | 19:12 r:4"},
    }, lead_shift=-12),

    song("pista_reta011", "Reta 011", "B", "minor", 162, {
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

    song("pista_aeroporto", "Aeroporto Abandonado", "E", "minor", 132, {
        "intro": {"chords": "1 1", "drums": "half", "bass": "sustain", "comp": ["pad"], "fill": "toms"},
        "A": {"chords": "1 1 6 6 | 3 3 7 7", "drums": "half", "bass": "drive8", "comp": ["power_half", "pad"],
              "lead": "guitar", "fill": "toms",
              "melody": "5:8 8:8 | 7:4 8:4 10:8 | 10:8 8:4 6:4 | 3:16 | 5:8 7:4 10:4 | 12:8 10:8 | 13:8 11:4 9:4 | 9:16"},
        "B": {"chords": "4 4 1 1 | 6 7 1 1", "drums": "rock", "bass": "drive8", "comp": ["power8", "pad"],
              "lead": "guitar",
              "melody": "11:8 12:4 13:4 | 15:16 | 14:8 12:4 10:4 | 12:16 | 13:8 12:4 10:4 | 11:8 13:4 15:4 | 15:16 | r:16"},
        "C": {"chords": "6 6 7 7 | 4 4 5M 5M", "drums": "rock", "bass": "octave8", "comp": ["pad", "arp"],
              "lead": "saw", "fill": "toms",
              "melody": "15:8 14:8 | 13:8 10:8 | 13:8 12:8 | 11:16 | 11:8 13:8 | 15:8 13:8 | 12:8 #14:8 | 16:16"},
    }),
]
