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

    song("corrida_rapida", "Corrida Rápida", "D", "major", 164, {
        "intro": {"chords": "1 1", "drums": "fast", "bass": "octave8", "comp": ["power8"]},
        "A": {"chords": "1 1 4 5 | 1 1 4 5", "drums": "fast", "bass": "octave8", "comp": ["power8"],
              "lead": "saw", "harmony_lead": "square",
              "melody": "8:2 8:2 7:2 8:2 r:2 5:2 6:2 8:2 | 10:4 9:2 8:2 9:8 | 11:2 11:2 10:2 11:2 r:2 8:2 9:2 11:2 |"
                        "12:4 11:2 10:2 9:8 | 8:2 8:2 7:2 8:2 r:2 5:2 6:2 8:2 | 10:4 12:4 15:4 14:4 |"
                        "15:2 14:2 12:2 11:2 12:4 15:4 | 14:12 r:4"},
        "B": {"chords": "6 4 1 5 | 6 4 5 5", "drums": "rock", "bass": "drive8", "comp": ["stabs", "pad"],
              "lead": "brass",
              "melody": "6:4 8:4 10:6 9:2 | 8:4 11:4 10:6 8:2 | 8:4 10:4 12:6 11:2 | 10:4 9:4 8:4 7:4 |"
                        "6:4 8:4 10:6 9:2 | 8:4 11:4 13:6 12:2 | 12:4 14:4 16:4 14:4 | 12:16"},
        "C": {"chords": "4 5 6 6 | 4 5 1 1", "drums": "rock", "bass": "octave8", "comp": ["arp", "pad"],
              "lead": "square", "oct": -12,
              "melody": "11:4 12:4 13:4 15:4 | 14:4 12:4 9:4 12:4 | 13:8 10:8 | 13:4 15:4 17:8 |"
                        "18:4 17:4 15:4 13:4 | 14:4 12:4 14:4 16:4 | 15:16 | r:8 12:2 13:2 14:2 15:2"},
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

    song("opcoes", "Opções", "Bb", "major", 108, {
        "intro": {"chords": "17 67", "drums": "light", "bass": "walk", "comp": ["epiano"], "crash": False},
        "A": {"chords": "17 67 27 57 | 37 67 27 57", "drums": "light", "bass": "walk", "comp": ["epiano"],
              "lead": "bell", "crash": False, "fill": None,
              "melody": "3:6 2:2 1:4 5:4 | 6:8 r:4 5:2 6:2 | 7:6 6:2 4:4 2:4 | 5:12 r:4 |"
                        "3:6 5:2 7:4 6:4 | 8:6 7:2 6:4 5:4 | 4:6 3:2 2:4 1:4 | 2:8 r:8"},
        "B": {"chords": "47 47 37 67 | 27 57 17 17", "drums": "light", "bass": "walk", "comp": ["epiano", "pad"],
              "lead": "flute", "oct": -12, "crash": False, "fill": None,
              "melody": "5:4 7:4 9:8 | 8:4 7:4 5:8 | 5:4 7:4 10:8 | 9:4 8:4 6:8 |"
                        "7:4 9:4 11:8 | 10:4 9:4 8:4 7:4 | 8:16 | r:16"},
        "C": {"chords": "67 27 57 17 | 67 27 57 17", "drums": "light", "bass": "walk", "comp": ["pad"],
              "lead": "epiano", "oct": -12, "crash": False, "fill": None,
              "melody": "12:4 10:4 8:4 6:4 | 11:4 9:4 7:4 5:4 | 10:4 8:4 6:4 4:4 | 8:16 |"
                        "13:4 12:4 10:4 8:4 | 11:4 9:4 7:4 6:4 | 7:4 9:4 10:4 12:4 | 8:12 r:4"},
    }, lead_shift=12),

    # ------------------------------------------------------------------------------- pistas
    song("pista_velopark", "Velopark", "G", "major", 156, {
        "intro": {"chords": "1 5", "drums": "rock", "bass": "octave8", "comp": ["power8"]},
        "A": {"chords": "1 4 1 5 | 1 4 6 5", "drums": "rock", "bass": "octave8", "comp": ["power8"],
              "lead": "guitar", "harmony_lead": "guitar",
              "melody": "1:2 3:2 5:4 8:4 5:4 | 6:2 8:2 10:4 8:4 6:4 | 5:2 8:2 10:4 12:4 10:4 | 9:8 r:4 7:4 |"
                        "1:2 3:2 5:4 8:4 5:4 | 6:2 8:2 10:4 11:4 12:4 | 13:6 12:2 10:4 8:4 | 9:12 r:4"},
        "B": {"chords": "4 5 3 6 | 4 5 1 1", "drums": "rock", "bass": "drive8", "comp": ["power8", "stabs"],
              "lead": "brass", "oct": -12,
              "melody": "8:4 10:2 8:2 12:8 | 9:4 11:2 9:2 13:8 | 10:4 12:2 10:2 14:8 | 13:12 r:4 |"
                        "8:4 10:2 8:2 12:4 15:4 | 14:4 13:4 12:4 9:4 | 8:16 | r:8 5:2 6:2 7:2 8:2"},
        "C": {"chords": "b7 4 1 1 | b7 4 5 5", "drums": "fast", "bass": "octave8", "comp": ["power_half", "pad"],
              "lead": "guitar", "oct": -12,
              "melody": "b7:4 8:4 9:4 8:4 | 8:4 6:4 5:8 | 5:4 8:4 10:4 12:4 | 15:12 r:4 |"
                        "b14:4 15:4 16:4 15:4 | 15:4 13:4 12:8 | 12:4 14:4 16:4 14:4 | 12:16"},
    }),

    song("pista_curitiba", "Autódromo de Curitiba", "C", "minor", 144, {
        "intro": {"chords": "1 1", "drums": "rock", "bass": "drive8", "comp": ["arp"]},
        "A": {"chords": "1 1 6 6 | 4 4 5M 5M", "drums": "rock", "bass": "drive8", "comp": ["arp", "pad"],
              "lead": "square",
              "melody": "8:6 7:2 8:4 10:4 | 12:8 10:4 8:4 | 13:6 12:2 10:4 8:4 | 10:12 r:4 |"
                        "11:6 10:2 11:4 13:4 | 15:8 13:4 11:4 | 12:4 #14:4 16:4 #14:4 | 12:12 r:4"},
        "B": {"chords": "6 7 1 1 | 6 7 5M 5M", "drums": "rock", "bass": "octave8", "comp": ["arp", "power8"],
              "lead": "saw", "oct": -12,
              "melody": "15:4 13:4 10:4 13:4 | 14:4 12:4 9:4 12:4 | 15:4 17:4 19:4 17:4 | 15:12 r:4 |"
                        "15:4 13:4 10:4 13:4 | 14:4 16:4 18:4 16:4 | 19:8 #14:4 16:4 | 12:16"},
        "C": {"chords": "4 4 1 1 | 6 6 5M 5M", "drums": "half", "bass": "sustain", "comp": ["pad", "arp"],
              "lead": "saw", "fill": "toms",
              "melody": "11:16 | 13:8 15:8 | 12:16 | 10:8 8:8 | 13:16 | 15:8 17:8 | 16:16 | #14:16"},
    }),

    song("pista_interlagos", "Interlagos", "A", "major", 150, {
        "intro": {"chords": "1 1", "drums": "samba", "bass": "samba", "comp": ["cavaco"]},
        "A": {"chords": "1 6 27 57 | 1 6 27 57", "drums": "samba", "bass": "samba", "comp": ["cavaco"],
              "lead": "square",
              "melody": "5:3 5:3 6:2 8:4 6:2 5:2 | 6:3 8:3 10:2 9:8 | 9:3 9:3 8:2 6:4 4:2 5:2 | 5:12 r:4 |"
                        "5:3 5:3 6:2 8:4 10:2 12:2 | 13:3 12:3 10:2 8:8 | 11:3 10:3 9:2 8:4 6:4 | 7:8 5:8"},
        "B": {"chords": "4 4 1 6 | 2 5 1 1", "drums": "samba", "bass": "samba", "comp": ["cavaco", "pad"],
              "lead": "brass",
              "melody": "11:2 r:2 11:2 10:2 r:2 8:2 r:4 | 11:2 r:2 11:2 12:2 r:2 13:2 r:4 |"
                        "12:2 r:2 12:2 10:2 r:2 8:2 r:4 | 6:4 8:4 10:8 | 9:2 r:2 9:2 11:2 r:2 13:2 r:4 |"
                        "14:2 r:2 14:2 12:2 r:2 11:2 r:2 12:2 | 15:12 r:4 | r:16"},
        "C": {"chords": "1 1 1 1 | 6 2 5 5", "drums": "samba", "bass": "samba", "comp": ["cavaco"],
              "lead": "square", "fill": None,
              "melody": "r:16 | r:16 | r:16 | r:16 | 13:3 12:3 10:2 8:8 | 9:3 11:3 13:2 12:8 | 12:3 11:3 9:2 7:8 | 5:16"},
    }),

    song("pista_piracicaba", "ECPA Piracicaba", "D", "major", 140, {
        "intro": {"chords": "1 5", "drums": "shuffle", "bass": "country", "comp": ["strum"]},
        "A": {"chords": "1 4 5 1 | 1 4 5 1", "drums": "shuffle", "bass": "country", "comp": ["strum"],
              "lead": "pluck", "harmony": True,
              "melody": "3:4 3:2 2:2 3:4 5:4 | 4:4 4:2 3:2 4:4 6:4 | 5:4 6:2 5:2 4:4 2:4 | 3:12 r:4 |"
                        "3:4 3:2 2:2 3:4 5:4 | 6:4 8:2 6:2 4:4 6:4 | 5:4 4:2 3:2 2:4 0:4 | 1:12 r:4"},
        "B": {"chords": "4 1 5 1 | 4 1 5 5", "drums": "shuffle", "bass": "country", "comp": ["strum", "organ"],
              "lead": "pluck", "harmony": True,
              "melody": "8:4 8:2 7:2 6:4 4:4 | 5:4 5:2 6:2 5:4 3:4 | 2:4 4:2 5:2 6:4 7:4 | 8:12 r:4 |"
                        "8:4 8:2 7:2 6:4 4:4 | 5:4 3:2 5:2 8:4 10:4 | 9:4 7:2 6:2 5:4 2:4 | 5:12 r:4"},
        "C": {"chords": "1 1 4 4 | 5 5 1 1", "drums": "shuffle", "bass": "country", "comp": ["strum"],
              "lead": "pluck",
              "melody": "8:2 7:2 6:2 5:2 3:2 5:2 8:2 10:2 | 12:4 10:4 8:8 |"
                        "11:2 10:2 9:2 8:2 6:2 8:2 11:2 13:2 | 11:16 |"
                        "12:2 11:2 10:2 9:2 7:2 9:2 12:2 14:2 | 12:16 | 10:4 9:4 8:8 | 8:8 r:8"},
    }, swing=0.3),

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

    song("pista_reta011", "Reta 011", "D", "minor", 152, {
        "intro": {"chords": "1 1", "drums": "fast", "bass": "drive8", "comp": ["power8"]},
        "A": {"chords": "1 1 b2 b2 | 1 1 7 5M", "drums": "fast", "bass": "drive8", "comp": ["power8", "pad"],
              "lead": "saw",
              "melody": "8:4 10:4 12:4 10:4 | 13:6 12:2 10:4 8:4 | b9:4 11:4 13:4 11:4 | b9:12 r:4 |"
                        "8:4 10:4 12:4 15:4 | 14:6 13:2 12:4 10:4 | 14:4 12:4 9:4 7:4 | #7:4 9:4 12:4 #14:4"},
        "B": {"chords": "6 7 1 1 | 6 7 5M 5M", "drums": "fast", "bass": "octave8", "comp": ["power8"],
              "lead": "brass",
              "melody": "13:8 12:4 10:4 | 14:8 11:4 9:4 | 15:6 14:2 12:8 | 15:12 r:4 |"
                        "13:4 15:4 17:8 | 14:4 16:4 18:8 | 19:8 #14:8 | 16:4 #14:4 12:4 9:4"},
        "C": {"chords": "4 4 1 1 | b2 b2 5M 5M", "drums": "rock2", "bass": "drive8", "comp": ["power_half", "pad"],
              "lead": "guitar",
              "melody": "11:4 13:4 15:4 18:4 | 17:8 15:8 | 15:4 12:4 10:4 8:4 | 12:16 |"
                        "b16:8 18:8 | 20:8 18:8 | 19:16 | #14:16"},
    }, lead_shift=-12),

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
