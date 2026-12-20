"""Sons característicos do motor, por cima dos laços do enginesound.

O enginesound só faz escape e admissão (ver README). O que dá a "cara" de cada motor e ele não faz
fica aqui, em camadas somadas aos 6 laços já prontos de uma variante:

- ventoinha: o ar correndo pela ventoinha e pela capa de chapa fina do motor a ar (Fusca);
- válvulas: o tique dos balancins com tucho mecânico (folga de válvula), 8 por ciclo no Fusca;
- assobio das ponteiras: o "fiiu" das ponteiras finas do silencioso original do Fusca;
- dupla carburação: o ronco de admissão dos carburadores abertos (só com o pé embaixo);
- comando bravo: a marcha lenta irregular, um ciclo mais forte que o outro;
- correia dentada: o zumbido do comando no cabeçote tocado por correia (Chevette);
- engrenagens de distribuição: o mesmo zumbido de engrenamento, do comando no bloco tocado por
  engrenagens (Opala 6 cilindros); a variante pode trocar o nível (engrenagem de fibra × alumínio);
- corrente de comando: o mesmo engrenamento, mais ruidoso e menos tonal (Ford 302 do Maverick).

Tudo é preso ao giro: cada laço tem um número inteiro de ciclos do motor e de voltas da
ventoinha, e o ruído é gerado periódico (fase aleatória numa FFT do tamanho do laço). Por isso o
laço continua emendando sem estalo e as camadas acompanham a afinação pelo giro no jogo.

Uso: char_layers.py <pasta dos laços de entrada> <pasta de saída> <id do carro> <variante>
A entrada é a pasta com b0_carga.wav ... b2_solto.wav (ou .bytes, como no jogo). A saída leva os
mesmos 6 laços com as camadas, mais rpms.tsv, com o mesmo volume médio (RMS) de cada laço de entrada.
"""
import math, os, shutil, sys, tempfile
import numpy as np, soundfile as sf

SR = 44100
BANDS = [1500.0, 3500.0, 7000.0]
NAMES = [f"b{b}_{t}" for b in range(3) for t in ("carga", "solto")]

# ------------------------------------------------------------------------------------- por carro
# Níveis em dB em relação ao RMS do laço de pé embaixo da mesma faixa (b0, b1, b2). Fontes e
# medidas de cada número estão nos comentários.
CHARS = {
    "fusqueta_1600": {
        # Ordem de ignição 1-4-3-2 (fração do ciclo de 720° em que cada cilindro explode).
        "firing": {1: 0.0, 4: 0.25, 3: 0.5, 2: 0.75},
        # Ventoinha na ponta do dínamo, tocada pela correia: polia do virabrequim / polia do dínamo
        # ≈ 1,64 a 1,69 de fábrica (jbugs/JayCee). Número de pás: estimativa.
        "fan": {"ratio": 1.66, "blades": 28, "db": (-23, -20, -18),
                # capa de chapa fina: ressonâncias fixas da chapa (estimadas)
                "shroud": [(380, 6.0), (720, 5.0), (1250, 4.0), (2100, 3.5)]},
        "variants": {
            "original": {
                # tucho mecânico e folga de 0,15 mm: tique seco dos balancins
                "valves": {"db": (-26, -29, -32), "tone": (3000, 5200)},
                # ponteiras "pea shooter": assobio que sobe com o fluxo; quase só com o pé embaixo
                "whistle": {"hz": (2350, 2600, 2900), "q": 14,
                            "db_load": (-30, -23, -21), "db_coast": (-38, -33, -31)},
            },
            "esportivo": {
                # comando bravo e molas mais duras: tique mais forte e mais agudo
                "valves": {"db": (-23, -26, -29), "tone": (3400, 6000)},
                # dupla carburação (2 carburadores, cada um alimenta um lado: 1-2 e 3-4). Teste 2, a
                # pedido ("carburador mais grave"): duto + corneta mais longos (~0,55 m, ~156 Hz),
                # mais "honk" grave e menos chiado de ar, um pouco mais alto no giro baixo e médio.
                "carbs": {"pairs": [(1, 2), (3, 4)], "runner_m": 0.55, "honk": 3.5, "hiss": 0.18,
                          "hiss_lp": 2500, "db_load": (-17, -13, -12), "db_coast": (-40, -38, -36)},
                # comando bravo: marcha lenta irregular (só a faixa baixa). Teste 2, a pedido ("lenta
                # mais irregular"): força de cada ciclo varia mais, falhas mais fundas e em ciclos
                # sorteados, e o próprio tempo de cada ciclo varia (o motor "balança").
                "lope": {"depth_load": 0.18, "depth_coast": 0.40, "miss": 0.55, "timing": 0.07},
            },
        },
    },
    # GM/Opel 1.4 do Chevette 1974: 4 em linha refrigerado a água, ordem 1-3-4-2, comando no cabeçote
    # de fluxo cruzado tocado por correia dentada (o primeiro nacional com isso) e Solex de corpo
    # simples. Bem mais quieto que o Fusca: a água abafa, e o ruído mecânico é o zumbido da correia.
    "chevettao_tubarao": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        # ventoinha do radiador na polia da bomba d'água (relação e número de pás: estimativas):
        # sopro mais grave e mais baixo que a ventoinha do motor a ar, sem capa de chapa
        "fan": {"ratio": 1.1, "blades": 4, "db": (-30, -28, -27), "hp": 150.0, "lp": 1800.0,
                "whine": 0.25, "shroud": [(600, 2.0)]},
        # correia dentada: zumbido no engrenamento (19 dentes na polia do virabrequim: estimativa)
        "belt": {"teeth": 19, "db": (-31, -29, -28), "noise": 0.5},
        "variants": {
            "original": {
                # comando no cabeçote com balancins: tique bem baixo, abafado pela tampa e pela água
                "valves": {"db": (-36, -38, -40), "tone": (2600, 4200)},
                # Solex de corpo simples: só um chiado de ar com o pé embaixo, sem ronco de corneta
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.30, "honk": 0.6, "hiss": 0.5,
                          "hiss_lp": 3500, "db_load": (-30, -27, -26), "db_coast": (-44, -42, -40)},
            },
            "esportivo": {
                # preparação no estilo Silpo: Weber 40 IDF de corpo duplo no lugar do Solex de 34 mm,
                # cada corpo para dois cilindros (1-2 e 3-4), com cornetas: ronco de admissão grave
                "valves": {"db": (-31, -33, -35), "tone": (3000, 5000)},
                "carbs": {"pairs": [(1, 2), (3, 4)], "runner_m": 0.45, "honk": 3.0, "hiss": 0.22,
                          "hiss_lp": 3000, "db_load": (-18, -14, -13), "db_coast": (-40, -38, -36)},
                # comando mais bravo: lenta irregular, um pouco menos que a do Fusca preparado
                "lope": {"depth_load": 0.14, "depth_coast": 0.32, "miss": 0.45, "timing": 0.05},
            },
        },
    },
    # GM 250 do Opala 4100 1975: 6 em linha, ordem 1-5-3-6-2-4, comando no bloco tocado por
    # engrenagens (sem corrente nem correia), tuchos hidráulicos (quase sem tique) e carburador de
    # corpo simples (Rochester BV/Solex H40). Ventoinha mecânica grande na bomba d'água.
    "opalao_4100": {
        "firing": {1: 0.0, 5: 1 / 6, 3: 2 / 6, 6: 3 / 6, 2: 4 / 6, 4: 5 / 6},
        # a lenta irregular do preparado faz picos isolados: arredondar em vez de baixar o laço
        "soft_peak": True,
        # ventoinha grande na polia da bomba d'água (relação e número de pás: estimativas)
        "fan": {"ratio": 1.0, "blades": 5, "db": (-28, -26, -25), "hp": 120.0, "lp": 1600.0,
                "whine": 0.3, "shroud": [(450, 2.0)]},
        # engrenagens de distribuição: engrenagem do comando de fibra, quieta (20 dentes na do
        # virabrequim: estimativa)
        "gears": {"teeth": 20, "db": (-37, -35, -34), "noise": 0.9},
        "variants": {
            "original": {
                # tuchos hidráulicos: sem folga, só um tique bem baixo e mais grave
                "valves": {"db": (-39, -41, -43), "tone": (2200, 3800)},
                # um carburador de corpo simples para os 6: chiado de ar com o pé embaixo
                "carbs": {"pairs": [(1, 2, 3, 4, 5, 6)], "runner_m": 0.40, "honk": 0.6, "hiss": 0.5,
                          "hiss_lp": 3000, "db_load": (-30, -27, -26), "db_coast": (-44, -42, -40)},
            },
            "esportivo": {
                # como no 250-S: tuchos mecânicos e comando mais bravo, tique bem mais presente
                "valves": {"db": (-30, -32, -34), "tone": (3000, 5200)},
                # engrenagem do comando de alumínio, a indicada para motor preparado: zumbe mais
                "gears": {"db": (-31, -29, -28), "noise": 0.4},
                # três Weber 40 IDF de corpo duplo com cornetas, cada um para dois cilindros
                # (1-2, 3-4, 5-6): ronco de admissão grave com o pé embaixo
                "carbs": {"pairs": [(1, 2), (3, 4), (5, 6)], "runner_m": 0.42, "honk": 3.0, "hiss": 0.22,
                          "hiss_lp": 3000, "db_load": (-18, -14, -13), "db_coast": (-40, -38, -36)},
                # comando bravo (278°): lenta irregular, mas o 6 em linha é equilibrado e disfarça
                "lope": {"depth_load": 0.12, "depth_coast": 0.28, "miss": 0.40, "timing": 0.04},
            },
        },
    },
    # Ford 302 V8 do Maverick GT 1974: ordem 1-5-4-2-6-3-7-8, comando no bloco tocado por corrente,
    # tuchos hidráulicos e carburador Motorcraft de corpo duplo ("bijet"). Ventoinha mecânica grande.
    "mavericao_v8": {
        "firing": {1: 0.0, 5: 1 / 8, 4: 2 / 8, 2: 3 / 8, 6: 4 / 8, 3: 5 / 8, 7: 6 / 8, 8: 7 / 8},
        "soft_peak": True,
        # ventoinha grande na polia da bomba d'água (relação e número de pás: estimativas)
        "fan": {"ratio": 1.0, "blades": 4, "db": (-28, -26, -25), "hp": 110.0, "lp": 1500.0,
                "whine": 0.3, "shroud": [(420, 2.0)]},
        # corrente de comando: engrenamento mais ruidoso que tonal (19 dentes na engrenagem do
        # virabrequim: estimativa)
        "chain": {"teeth": 19, "db": (-36, -34, -33), "noise": 1.0},
        "variants": {
            "original": {
                # tuchos hidráulicos: tique quase mudo, mais grave
                "valves": {"db": (-38, -40, -42), "tone": (2200, 3800)},
                # Motorcraft de corpo duplo com filtro: os dois corpos sopram no mesmo coletor, chiado
                # de ar com o pé embaixo e um ronco grave fraco
                "carbs": {"pairs": [(1, 2, 3, 4, 5, 6, 7, 8)], "runner_m": 0.30, "honk": 0.8, "hiss": 0.5,
                          "hiss_lp": 3000, "db_load": (-29, -26, -25), "db_coast": (-44, -42, -40)},
            },
            "esportivo": {
                # kit Quadrijet de época: tuchos mecânicos com molas duplas e comando Iskenderian
                "valves": {"db": (-29, -31, -33), "tone": (3000, 5200)},
                "chain": {"db": (-34, -32, -31)},
                # Holley 600 cfm de corpo quádruplo, segundo estágio mecânico, coletor de dois planos
                # (cada plano alimenta 4 cilindros alternados: 1-4-6-7 e 5-2-3-8). Com o pé embaixo,
                # o rugido do ar entrando nos quatro corpos, mais forte no giro alto (segundo estágio)
                "carbs": {"pairs": [(1, 4, 6, 7), (5, 2, 3, 8)], "runner_m": 0.35, "honk": 2.5, "hiss": 0.45,
                          "hiss_lp": 4000, "db_load": (-19, -14, -12), "db_coast": (-40, -38, -36)},
                # comando bravo: a lenta "galopando" que é a marca do V8 preparado
                "lope": {"depth_load": 0.16, "depth_coast": 0.40, "miss": 0.55, "timing": 0.07},
            },
        },
    },
    # Chrysler 318 V8 (LA) do Charger R/T 1975: ordem 1-8-4-3-6-5-7-2, comando no bloco tocado por
    # corrente, tuchos hidráulicos (os do LA de série; as fontes nacionais não falam deles) e
    # carburador DFV 446 de corpo duplo. Motor maior e mais grave que o 302 do Maverick.
    "dodjao_charger": {
        "firing": {1: 0.0, 8: 1 / 8, 4: 2 / 8, 3: 3 / 8, 6: 4 / 8, 5: 5 / 8, 7: 6 / 8, 2: 7 / 8},
        "soft_peak": True,
        # ventoinha grande com defletor, para o radiador de um 5,2 litros (relação e pás: estimativas)
        "fan": {"ratio": 1.0, "blades": 7, "db": (-27, -25, -24), "hp": 100.0, "lp": 1400.0,
                "whine": 0.25, "shroud": [(380, 2.0)]},
        # corrente de comando (20 dentes na engrenagem do virabrequim: estimativa)
        "chain": {"teeth": 20, "db": (-36, -34, -33), "noise": 1.0},
        "variants": {
            "original": {
                # tuchos hidráulicos: tique quase mudo, grave
                "valves": {"db": (-38, -40, -42), "tone": (2000, 3600)},
                # DFV 446 de corpo duplo com filtro, num coletor só: chiado e ronco grave fraco
                "carbs": {"pairs": [(1, 2, 3, 4, 5, 6, 7, 8)], "runner_m": 0.34, "honk": 0.9, "hiss": 0.45,
                          "hiss_lp": 2800, "db_load": (-29, -26, -25), "db_coast": (-44, -42, -40)},
            },
            "esportivo": {
                # kit de época: comando mais bravo e molas reforçadas; balancins de alumínio (Crane)
                "valves": {"db": (-30, -32, -34), "tone": (2800, 4800)},
                "chain": {"db": (-34, -32, -31)},
                # carburador de corpo quádruplo num coletor de dois planos (cada plano alimenta 4
                # cilindros alternados: 1-4-6-7 e 8-3-5-2): rugido do ar, mais forte no giro alto
                "carbs": {"pairs": [(1, 4, 6, 7), (8, 3, 5, 2)], "runner_m": 0.38, "honk": 2.8, "hiss": 0.40,
                          "hiss_lp": 3600, "db_load": (-19, -14, -12), "db_coast": (-40, -38, -36)},
                # comando do kit: lenta galopando, um pouco mais calma que a do Maverick com Iskenderian
                "lope": {"depth_load": 0.14, "depth_coast": 0.34, "miss": 0.50, "timing": 0.06},
            },
        },
    },
    # VW AP-1800S do Gol GTS 1989: 4 em linha, ordem 1-3-4-2, comando no cabeçote tocado por correia
    # dentada, tuchos mecânicos (os hidráulicos só vieram no GTi 2.0) e carburador de corpo duplo.
    # Sem ventoinha mecânica: a do radiador é elétrica, não acompanha o giro e passa quase todo o
    # tempo desligada, então fica de fora (camada presa ao giro não serve para ela).
    "golzera_quadrado_ap": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        # correia dentada: zumbido um pouco mais presente que o do Chevette (gira mais alto)
        # (20 dentes na polia do virabrequim: estimativa)
        "belt": {"teeth": 20, "db": (-30, -28, -27), "noise": 0.5},
        "variants": {
            "original": {
                # tuchos mecânicos de copo, direto no comando: tique seco, mas abafado pela tampa
                "valves": {"db": (-33, -35, -37), "tone": (2800, 4800)},
                # carburador de corpo duplo com filtro: chiado de ar com o pé embaixo
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.28, "honk": 0.7, "hiss": 0.5,
                          "hiss_lp": 3800, "db_load": (-29, -26, -25), "db_coast": (-44, -42, -40)},
            },
            "esportivo": {
                # comando mais bravo e molas mais duras: tique mais forte e mais agudo
                "valves": {"db": (-29, -31, -33), "tone": (3200, 5600)},
                # o clássico do AP aspirado preparado: dois Weber 40 IDF de corpo duplo com cornetas,
                # um corpo por cilindro (1-2 num, 3-4 no outro). Ronca grave e cresce no giro alto
                "carbs": {"pairs": [(1, 2), (3, 4)], "runner_m": 0.40, "honk": 3.0, "hiss": 0.25,
                          "hiss_lp": 3400, "db_load": (-18, -13, -11), "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.14, "depth_coast": 0.32, "miss": 0.45, "timing": 0.05},
            },
        },
    },
    # Fiat/Sevel 1.5 do Uno 1.5R 1990: 4 em linha transversal, ordem 1-3-4-2, comando no cabeçote
    # tocado por correia dentada, tuchos mecânicos (os do Fiasa; a ficha do Sevel não diz) e Weber
    # 32 ICEV de corpo simples. Ventoinha elétrica, que não acompanha o giro: fica de fora.
    "uninho_bota": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        # correia dentada: motor pequeno e zumbidor (20 dentes na polia: estimativa)
        "belt": {"teeth": 20, "db": (-29, -27, -26), "noise": 0.5},
        "variants": {
            "original": {
                # tuchos mecânicos de copo: tique seco, mais agudo que o do AP (motor menor)
                "valves": {"db": (-33, -35, -37), "tone": (3000, 5200)},
                # Weber 32 ICEV de corpo simples com filtro: chiado de ar com o pé embaixo
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.24, "honk": 0.5, "hiss": 0.55,
                          "hiss_lp": 4000, "db_load": (-30, -27, -26), "db_coast": (-44, -42, -40)},
            },
            "esportivo": {
                "valves": {"db": (-29, -31, -33), "tone": (3400, 6000)},
                # dois Weber 40 de corpo duplo com cornetas, um corpo por cilindro (1-2 e 3-4):
                # ronco mais agudo e rasgado que o do AP (dutos mais curtos)
                "carbs": {"pairs": [(1, 2), (3, 4)], "runner_m": 0.34, "honk": 2.8, "hiss": 0.30,
                          "hiss_lp": 3800, "db_load": (-18, -13, -11), "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.14, "depth_coast": 0.30, "miss": 0.45, "timing": 0.05},
            },
        },
    },
    # Kadett GSi 2.0 (GM Família II, 1998 cc): injeção multiponto Bosch LE-Jetronic (sem
    # carburador), comando no cabeçote por correia dentada, ventoinha elétrica (nada preso ao giro)
    "kadettao_gsi": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        # correia dentada: motor maior e mais calmo que o AP e o Fiasa (20 dentes: estimativa)
        "belt": {"teeth": 20, "db": (-31, -29, -28), "noise": 0.5},
        "variants": {
            "original": {
                # tuchos hidráulicos (ficha técnica): tique bem baixo e abafado
                "valves": {"db": (-37, -39, -41), "tone": (2400, 4200)},
                # injeção: um corpo de borboleta, câmara de ar e dutos longos e iguais.
                # Quase nada do ronco de carburador, só o ar passando pela borboleta
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.40, "honk": 0.35, "hiss": 0.45,
                          "hiss_lp": 3200, "db_load": (-32, -29, -28), "db_coast": (-46, -44, -42)},
            },
            "esportivo": {
                # preparação escolhida por nós (não achei fonte de preparação do GSi):
                # comando bravo e regulagem mais aberta, tique um pouco mais presente
                "valves": {"db": (-32, -34, -36), "tone": (2800, 4800)},
                # quatro borboletas individuais com cornetas, uma por cilindro, com injeção:
                # ronco de admissão forte e limpo, sem o chiado de carburador
                "carbs": {"pairs": [(1,), (2,), (3,), (4,)], "runner_m": 0.36, "honk": 2.6,
                          "hiss": 0.28, "hiss_lp": 3600, "db_load": (-18, -13, -11),
                          "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.12, "depth_coast": 0.28, "miss": 0.35, "timing": 0.04},
            },
        },
    },
    # Civic VTi 1.6 (Honda B16A): DOHC 16V com VTEC, comandos por correia dentada, balancins com
    # regulagem de válvula, injeção multiponto, ventoinha elétrica. Os laços da faixa de 7000 rpm
    # já vêm do enginesound com o comando de alta (VTEC); aqui a admissão também "abre" nessa faixa
    "civiczao_vti": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        # correia dentada dos dois comandos: chiado fino e liso (20 dentes: estimativa)
        "belt": {"teeth": 20, "db": (-32, -30, -28), "noise": 0.5},
        "variants": {
            "original": {
                # balancins com parafuso de regulagem: tique leve e agudo (16 válvulas, motor liso)
                "valves": {"db": (-35, -37, -37), "tone": (3000, 5400)},
                # injeção: dutos longos saindo do plenum, caixa de ar fechada. Quase mudo até o
                # VTEC; na faixa de 7000 rpm (comando de alta) o ronco de admissão aparece
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.34, "honk": 0.8, "hiss": 0.40,
                          "hiss_lp": 4200, "db_load": (-34, -31, -22), "db_coast": (-46, -44, -40)},
            },
            "esportivo": {
                "valves": {"db": (-31, -33, -33), "tone": (3400, 6000)},
                # quatro borboletas individuais com cornetas (há kit para o B16A, ex. Toda):
                # ronco forte e agudo que explode quando entra o VTEC
                "carbs": {"pairs": [(1,), (2,), (3,), (4,)], "runner_m": 0.30, "honk": 2.6,
                          "hiss": 0.30, "hiss_lp": 4500, "db_load": (-20, -16, -9),
                          "db_coast": (-40, -38, -34)},
                # comando mais bravo, mas a lenta de um Honda preparado ainda fica bem comportada
                "lope": {"depth_load": 0.10, "depth_coast": 0.22, "miss": 0.30, "timing": 0.03},
            },
        },
    },
    # Lancer Evolution IX 2006 (Mitsubishi 4G63T 2.0 turbo com MIVEC): DOHC 16V, comandos e eixos de
    # balanceamento tocados por correia dentada, tuchos hidráulicos (o "tique de tucho" do 4G63 é
    # conhecido), injeção multiponto com o ar vindo da turbina e do intercooler, ventoinha elétrica.
    # O assobio da turbina e a válvula de alívio o jogo já toca à parte (GameAudio), não entram aqui
    "lancerao_evo": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        # duas correias (comandos e eixos de balanceamento): zumbido um pouco mais presente que o
        # dos japoneses aspirados (22 dentes: estimativa)
        "belt": {"teeth": 22, "db": (-30, -28, -27), "noise": 0.55},
        "variants": {
            "original": {
                # tuchos hidráulicos: tique baixo, mas audível no bloco de ferro
                "valves": {"db": (-35, -37, -39), "tone": (2600, 4600)},
                # caixa de ar fechada antes da turbina: a admissão quase não aparece, só o ar
                # passando pela borboleta com o pé embaixo, um pouco mais no giro alto
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.28, "honk": 0.3, "hiss": 0.55,
                          "hiss_lp": 4500, "db_load": (-36, -32, -28), "db_coast": (-48, -46, -44)},
            },
            "esportivo": {
                # comandos mais bravos, ainda com tucho hidráulico
                "valves": {"db": (-32, -34, -36), "tone": (3000, 5200)},
                # filtro cônico aberto na entrada da turbina: chiado de ar forte que cresce com o
                # giro, quase sem ronco de duto (a turbina fica entre o filtro e os cilindros)
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.28, "honk": 0.5, "hiss": 0.75,
                          "hiss_lp": 5500, "db_load": (-27, -22, -17), "db_coast": (-44, -42, -40)},
                # comandos maiores num turbo de rua: lenta só um pouco irregular
                "lope": {"depth_load": 0.08, "depth_coast": 0.18, "miss": 0.25, "timing": 0.025},
            },
        },
    },

    # ----------------------------------------------------------------- carros novos (2026-12-18)
    # Brasília 1978: o boxer 1600 do Fusca com dupla carburação de fábrica (Solex 32 PDSIT, um de
    # cada lado). Mesma ventoinha e capa de chapa (na Brasília, de perfil baixo, deitada atrás do
    # motor: um pouco mais abafada), tuchos mecânicos e balancins.
    "brasilinha_1600": {
        "firing": {1: 0.0, 4: 0.25, 3: 0.5, 2: 0.75},
        "fan": {"ratio": 1.66, "blades": 28, "db": (-25, -22, -20),
                "shroud": [(340, 6.0), (680, 5.0), (1180, 4.0), (2000, 3.5)]},
        "variants": {
            "original": {
                "valves": {"db": (-26, -29, -32), "tone": (3000, 5200)},
                # dois Solex de corpo simples com filtro: sopro de admissão de cada lado, contido
                "carbs": {"pairs": [(1, 2), (3, 4)], "runner_m": 0.36, "honk": 1.2, "hiss": 0.40,
                          "hiss_lp": 3000, "db_load": (-26, -22, -21), "db_coast": (-42, -40, -38)},
                "whistle": {"hz": (2300, 2550, 2850), "q": 14,
                            "db_load": (-33, -27, -25), "db_coast": (-40, -36, -34)},
            },
            "esportivo": {
                "valves": {"db": (-23, -26, -29), "tone": (3400, 6000)},
                # dois Weber 40 de corpo duplo com cornetas, como no Fusca preparado
                "carbs": {"pairs": [(1, 2), (3, 4)], "runner_m": 0.55, "honk": 3.5, "hiss": 0.18,
                          "hiss_lp": 2500, "db_load": (-17, -13, -12), "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.18, "depth_coast": 0.40, "miss": 0.55, "timing": 0.07},
            },
        },
    },
    # Fiasa 1.3 do 147 Rallye: comando no cabeçote por correia dentada, tuchos mecânicos de copo,
    # Weber de corpo duplo de fábrica e ventoinha do radiador elétrica (fica de fora).
    "cento_quarentinha_rallye": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        "belt": {"teeth": 20, "db": (-28, -26, -25), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-31, -33, -35), "tone": (3200, 5600)},
                # Weber de corpo duplo com filtro: mais ronco de admissão que o Uno de corpo simples
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.22, "honk": 1.0, "hiss": 0.50,
                          "hiss_lp": 4000, "db_load": (-27, -24, -23), "db_coast": (-44, -42, -40)},
            },
            "esportivo": {
                "valves": {"db": (-28, -30, -32), "tone": (3600, 6200)},
                "carbs": {"pairs": [(1, 2), (3, 4)], "runner_m": 0.32, "honk": 2.8, "hiss": 0.30,
                          "hiss_lp": 3800, "db_load": (-17, -12, -10), "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.14, "depth_coast": 0.30, "miss": 0.45, "timing": 0.05},
            },
        },
    },
    # Chevette S/R 1.6: como o 1.4 do Tubarão (correia dentada, balancins, ventoinha mecânica na
    # bomba d'água), com carburador de corpo duplo de fábrica.
    "chevettinho_sr": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "fan": {"ratio": 1.1, "blades": 4, "db": (-30, -28, -27), "hp": 150.0, "lp": 1800.0,
                "whine": 0.25, "shroud": [(600, 2.0)]},
        "belt": {"teeth": 19, "db": (-31, -29, -28), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-35, -37, -39), "tone": (2600, 4200)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.30, "honk": 1.0, "hiss": 0.45,
                          "hiss_lp": 3500, "db_load": (-27, -24, -23), "db_coast": (-44, -42, -40)},
            },
            "esportivo": {
                "valves": {"db": (-31, -33, -35), "tone": (3000, 5000)},
                "carbs": {"pairs": [(1, 2), (3, 4)], "runner_m": 0.45, "honk": 3.0, "hiss": 0.22,
                          "hiss_lp": 3000, "db_load": (-18, -14, -13), "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.14, "depth_coast": 0.32, "miss": 0.45, "timing": 0.05},
            },
        },
    },
    # RS2: cinco cilindros 20V, comandos por correia dentada, tuchos hidráulicos, injeção com o ar
    # vindo do intercooler, ventoinha elétrica. A turbina e a válvula de alívio o jogo toca à parte.
    "audizao_rs_dois": {
        "firing": {1: 0.0, 2: 0.2, 4: 0.4, 5: 0.6, 3: 0.8},
        "soft_peak": True,
        "belt": {"teeth": 22, "db": (-31, -29, -28), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-37, -39, -41), "tone": (2400, 4400)},
                "carbs": {"pairs": [(1, 2, 3, 4, 5)], "runner_m": 0.30, "honk": 0.3, "hiss": 0.55,
                          "hiss_lp": 4500, "db_load": (-36, -32, -28), "db_coast": (-48, -46, -44)},
            },
            "esportivo": {
                "valves": {"db": (-33, -35, -37), "tone": (2800, 5000)},
                "carbs": {"pairs": [(1, 2, 3, 4, 5)], "runner_m": 0.30, "honk": 0.5, "hiss": 0.75,
                          "hiss_lp": 5500, "db_load": (-27, -22, -17), "db_coast": (-44, -42, -40)},
                "lope": {"depth_load": 0.08, "depth_coast": 0.18, "miss": 0.25, "timing": 0.025},
            },
        },
    },
    # Tempra Turbo: Fiasa 2.0 8V com correia dentada, tuchos mecânicos de copo, injeção Motronic com
    # o ar vindo da turbina, ventoinha elétrica.
    "temprao_turbo": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        "belt": {"teeth": 20, "db": (-30, -28, -27), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-33, -35, -37), "tone": (2800, 4800)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.30, "honk": 0.3, "hiss": 0.55,
                          "hiss_lp": 4200, "db_load": (-35, -31, -28), "db_coast": (-48, -46, -44)},
            },
            "esportivo": {
                "valves": {"db": (-30, -32, -34), "tone": (3000, 5200)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.30, "honk": 0.5, "hiss": 0.75,
                          "hiss_lp": 5200, "db_load": (-27, -22, -18), "db_coast": (-44, -42, -40)},
                "lope": {"depth_load": 0.10, "depth_coast": 0.22, "miss": 0.30, "timing": 0.03},
            },
        },
    },
    # C20XE (Calibra e Astra GSi): DOHC 16V, correia dentada, tuchos hidráulicos, injeção multiponto
    # com dutos longos, ventoinha elétrica.
    "calibrao_16v": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        "belt": {"teeth": 20, "db": (-32, -30, -29), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-37, -39, -41), "tone": (2400, 4400)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.36, "honk": 0.4, "hiss": 0.45,
                          "hiss_lp": 3600, "db_load": (-33, -30, -28), "db_coast": (-46, -44, -42)},
            },
            "esportivo": {
                "valves": {"db": (-32, -34, -36), "tone": (2800, 4800)},
                "carbs": {"pairs": [(1,), (2,), (3,), (4,)], "runner_m": 0.34, "honk": 2.6,
                          "hiss": 0.28, "hiss_lp": 3800, "db_load": (-18, -13, -11),
                          "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.12, "depth_coast": 0.28, "miss": 0.35, "timing": 0.04},
            },
        },
    },
    "astrao_gsi": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        "belt": {"teeth": 20, "db": (-32, -30, -29), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-37, -39, -41), "tone": (2400, 4400)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.36, "honk": 0.5, "hiss": 0.45,
                          "hiss_lp": 3600, "db_load": (-32, -29, -27), "db_coast": (-46, -44, -42)},
            },
            "esportivo": {
                "valves": {"db": (-32, -34, -36), "tone": (2800, 4800)},
                "carbs": {"pairs": [(1,), (2,), (3,), (4,)], "runner_m": 0.34, "honk": 2.6,
                          "hiss": 0.28, "hiss_lp": 3800, "db_load": (-18, -13, -11),
                          "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.12, "depth_coast": 0.28, "miss": 0.35, "timing": 0.04},
            },
        },
    },
    # Corsa GSi: GM Família I 1.6 16V, correia dentada, tuchos hidráulicos, injeção multiponto.
    "corsinha_gsi": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        "belt": {"teeth": 20, "db": (-31, -29, -28), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-36, -38, -40), "tone": (2600, 4600)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.32, "honk": 0.4, "hiss": 0.50,
                          "hiss_lp": 3800, "db_load": (-32, -29, -27), "db_coast": (-46, -44, -42)},
            },
            "esportivo": {
                "valves": {"db": (-31, -33, -35), "tone": (3000, 5200)},
                "carbs": {"pairs": [(1,), (2,), (3,), (4,)], "runner_m": 0.30, "honk": 2.6,
                          "hiss": 0.30, "hiss_lp": 4200, "db_load": (-18, -13, -11),
                          "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.12, "depth_coast": 0.26, "miss": 0.35, "timing": 0.04},
            },
        },
    },
    # Omega 4.1: o 6 em linha do Opala com engrenagens de distribuição, tuchos hidráulicos e injeção
    # multiponto (sem carburador), ventoinha viscosa grande na bomba d'água.
    "omegao_cd": {
        "firing": {1: 0.0, 5: 1 / 6, 3: 2 / 6, 6: 3 / 6, 2: 4 / 6, 4: 5 / 6},
        "soft_peak": True,
        "fan": {"ratio": 1.0, "blades": 7, "db": (-31, -29, -28), "hp": 120.0, "lp": 1600.0,
                "whine": 0.25, "shroud": [(450, 2.0)]},
        "gears": {"teeth": 20, "db": (-38, -36, -35), "noise": 0.9},
        "variants": {
            "original": {
                "valves": {"db": (-40, -42, -44), "tone": (2200, 3800)},
                "carbs": {"pairs": [(1, 2, 3, 4, 5, 6)], "runner_m": 0.42, "honk": 0.4, "hiss": 0.45,
                          "hiss_lp": 3000, "db_load": (-33, -30, -29), "db_coast": (-46, -44, -42)},
            },
            "esportivo": {
                "valves": {"db": (-30, -32, -34), "tone": (3000, 5200)},
                "gears": {"db": (-31, -29, -28), "noise": 0.4},
                # seis borboletas individuais com cornetas (injeção): ronco grave e limpo
                "carbs": {"pairs": [(1,), (2,), (3,), (4,), (5,), (6,)], "runner_m": 0.44, "honk": 3.0,
                          "hiss": 0.22, "hiss_lp": 3000, "db_load": (-18, -14, -13),
                          "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.12, "depth_coast": 0.28, "miss": 0.40, "timing": 0.04},
            },
        },
    },
    # Gol GTI 16V: VW 2.0 16V (ABF), correia dentada, tuchos hidráulicos, injeção multiponto.
    "golzera_bola_gti": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        "belt": {"teeth": 20, "db": (-31, -29, -28), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-36, -38, -40), "tone": (2500, 4500)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.40, "honk": 0.5, "hiss": 0.45,
                          "hiss_lp": 3400, "db_load": (-32, -29, -27), "db_coast": (-46, -44, -42)},
            },
            "esportivo": {
                "valves": {"db": (-31, -33, -35), "tone": (2900, 5000)},
                "carbs": {"pairs": [(1,), (2,), (3,), (4,)], "runner_m": 0.36, "honk": 2.6,
                          "hiss": 0.28, "hiss_lp": 3600, "db_load": (-18, -13, -11),
                          "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.12, "depth_coast": 0.28, "miss": 0.35, "timing": 0.04},
            },
        },
    },
    # Golf GTI 1.8T: 20V (5 válvulas por cilindro), correia dentada, tuchos hidráulicos, injeção com
    # o ar vindo da turbina e do intercooler, ventoinha elétrica.
    "golfao_gti": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        "belt": {"teeth": 20, "db": (-32, -30, -29), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-37, -39, -41), "tone": (2600, 4600)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.30, "honk": 0.3, "hiss": 0.55,
                          "hiss_lp": 4500, "db_load": (-36, -32, -28), "db_coast": (-48, -46, -44)},
            },
            "esportivo": {
                "valves": {"db": (-33, -35, -37), "tone": (3000, 5200)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.30, "honk": 0.5, "hiss": 0.75,
                          "hiss_lp": 5500, "db_load": (-27, -22, -17), "db_coast": (-44, -42, -40)},
                "lope": {"depth_load": 0.08, "depth_coast": 0.18, "miss": 0.25, "timing": 0.025},
            },
        },
    },
    # Marea Turbo: cinco cilindros 20V, correia dentada, tuchos hidráulicos, injeção com o ar da
    # turbina, ventoinha elétrica.
    "mareao_turbo": {
        "firing": {1: 0.0, 2: 0.2, 4: 0.4, 5: 0.6, 3: 0.8},
        "soft_peak": True,
        "belt": {"teeth": 22, "db": (-31, -29, -28), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-37, -39, -41), "tone": (2400, 4400)},
                "carbs": {"pairs": [(1, 2, 3, 4, 5)], "runner_m": 0.30, "honk": 0.3, "hiss": 0.55,
                          "hiss_lp": 4300, "db_load": (-36, -32, -28), "db_coast": (-48, -46, -44)},
            },
            "esportivo": {
                "valves": {"db": (-33, -35, -37), "tone": (2800, 5000)},
                "carbs": {"pairs": [(1, 2, 3, 4, 5)], "runner_m": 0.30, "honk": 0.5, "hiss": 0.75,
                          "hiss_lp": 5400, "db_load": (-27, -22, -17), "db_coast": (-44, -42, -40)},
                "lope": {"depth_load": 0.10, "depth_coast": 0.22, "miss": 0.30, "timing": 0.03},
            },
        },
    },
    # Civic Si (K20Z3): comandos por corrente (mais chiado que zumbido), balancins com regulagem,
    # injeção multiponto que "abre" no i-VTEC (faixa de 7000 rpm), ventoinha elétrica.
    "civiczao_si": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        "chain": {"teeth": 18, "db": (-33, -31, -29), "noise": 0.8},
        "variants": {
            "original": {
                "valves": {"db": (-35, -37, -37), "tone": (3000, 5400)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.38, "honk": 0.8, "hiss": 0.40,
                          "hiss_lp": 4200, "db_load": (-34, -31, -21), "db_coast": (-46, -44, -40)},
            },
            "esportivo": {
                "valves": {"db": (-31, -33, -33), "tone": (3400, 6000)},
                "carbs": {"pairs": [(1,), (2,), (3,), (4,)], "runner_m": 0.32, "honk": 2.6,
                          "hiss": 0.30, "hiss_lp": 4500, "db_load": (-20, -16, -9),
                          "db_coast": (-40, -38, -34)},
                "lope": {"depth_load": 0.10, "depth_coast": 0.22, "miss": 0.30, "timing": 0.03},
            },
        },
    },
    # Corolla 1ZZ-FE: corrente de comando, tuchos de copo sem regulagem (quieto), injeção.
    "corollao_xei": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        "chain": {"teeth": 18, "db": (-36, -34, -32), "noise": 0.8},
        "variants": {
            "original": {
                "valves": {"db": (-39, -41, -43), "tone": (2400, 4200)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.40, "honk": 0.3, "hiss": 0.45,
                          "hiss_lp": 3400, "db_load": (-35, -32, -30), "db_coast": (-48, -46, -44)},
            },
            "esportivo": {
                "valves": {"db": (-33, -35, -37), "tone": (2800, 4800)},
                "carbs": {"pairs": [(1,), (2,), (3,), (4,)], "runner_m": 0.36, "honk": 2.4,
                          "hiss": 0.28, "hiss_lp": 3600, "db_load": (-19, -14, -12),
                          "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.10, "depth_coast": 0.22, "miss": 0.30, "timing": 0.03},
            },
        },
    },
    # Duster F4R: correia dentada, tuchos hidráulicos, injeção, ventoinha elétrica.
    "dusterzao_4x4": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        "belt": {"teeth": 20, "db": (-31, -29, -28), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-37, -39, -41), "tone": (2400, 4200)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.42, "honk": 0.4, "hiss": 0.45,
                          "hiss_lp": 3200, "db_load": (-33, -30, -29), "db_coast": (-46, -44, -42)},
            },
            "esportivo": {
                "valves": {"db": (-32, -34, -36), "tone": (2800, 4800)},
                "carbs": {"pairs": [(1,), (2,), (3,), (4,)], "runner_m": 0.38, "honk": 2.6,
                          "hiss": 0.28, "hiss_lp": 3400, "db_load": (-18, -13, -12),
                          "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.12, "depth_coast": 0.26, "miss": 0.35, "timing": 0.04},
            },
        },
    },
    # Etios NR 1.5: corrente de comando, tuchos de copo, injeção, ventoinha elétrica.
    "etiozinho": {
        "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
        "soft_peak": True,
        "chain": {"teeth": 18, "db": (-35, -33, -31), "noise": 0.8},
        "variants": {
            "original": {
                "valves": {"db": (-38, -40, -42), "tone": (2600, 4600)},
                "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.34, "honk": 0.3, "hiss": 0.50,
                          "hiss_lp": 3800, "db_load": (-34, -31, -29), "db_coast": (-48, -46, -44)},
            },
            "esportivo": {
                "valves": {"db": (-33, -35, -37), "tone": (3000, 5200)},
                "carbs": {"pairs": [(1,), (2,), (3,), (4,)], "runner_m": 0.32, "honk": 2.4,
                          "hiss": 0.30, "hiss_lp": 4000, "db_load": (-19, -14, -12),
                          "db_coast": (-40, -38, -36)},
                "lope": {"depth_load": 0.10, "depth_coast": 0.22, "miss": 0.30, "timing": 0.03},
            },
        },
    },
    # 1.0 TSI (up! e Virtus): três cilindros com correia dentada, tuchos hidráulicos, injeção direta
    # (o tique metálico dos bicos de alta pressão, mais agudo que válvula) e o ar vindo da turbina.
    "upzinho_tsi": {
        "firing": {1: 0.0, 2: 1 / 3, 3: 2 / 3},
        "soft_peak": True,
        "belt": {"teeth": 20, "db": (-31, -29, -28), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-31, -34, -37), "tone": (3800, 6400)},
                "carbs": {"pairs": [(1, 2, 3)], "runner_m": 0.26, "honk": 0.3, "hiss": 0.55,
                          "hiss_lp": 4500, "db_load": (-35, -31, -28), "db_coast": (-48, -46, -44)},
            },
            "esportivo": {
                "valves": {"db": (-29, -32, -35), "tone": (4000, 6600)},
                "carbs": {"pairs": [(1, 2, 3)], "runner_m": 0.26, "honk": 0.5, "hiss": 0.75,
                          "hiss_lp": 5500, "db_load": (-27, -22, -18), "db_coast": (-44, -42, -40)},
                "lope": {"depth_load": 0.06, "depth_coast": 0.14, "miss": 0.20, "timing": 0.02},
            },
        },
    },
    "virtusao_tsi": {
        "firing": {1: 0.0, 2: 1 / 3, 3: 2 / 3},
        "soft_peak": True,
        "belt": {"teeth": 20, "db": (-32, -30, -29), "noise": 0.5},
        "variants": {
            "original": {
                "valves": {"db": (-32, -35, -38), "tone": (3800, 6400)},
                "carbs": {"pairs": [(1, 2, 3)], "runner_m": 0.26, "honk": 0.3, "hiss": 0.55,
                          "hiss_lp": 4500, "db_load": (-36, -32, -29), "db_coast": (-48, -46, -44)},
            },
            "esportivo": {
                "valves": {"db": (-30, -33, -36), "tone": (4000, 6600)},
                "carbs": {"pairs": [(1, 2, 3)], "runner_m": 0.26, "honk": 0.5, "hiss": 0.75,
                          "hiss_lp": 5500, "db_load": (-27, -22, -18), "db_coast": (-44, -42, -40)},
                "lope": {"depth_load": 0.06, "depth_coast": 0.14, "miss": 0.20, "timing": 0.02},
            },
        },
    },
}


# ------------------------------------------------- carros novos da escolha inicial (2026-12-19)
def like(parent, variants=None, drop=(), **top):
    """Cópia de um carro de CHARS: troca campos do topo (drop tira campos) e, por variante, as
    camadas daquela variante (cada camada passada substitui a do carro de origem inteira)."""
    import copy
    car = copy.deepcopy(CHARS[parent])
    for key in drop:
        car.pop(key, None)
    car.update(copy.deepcopy(top))
    for name, changes in (variants or {}).items():
        car["variants"][name].update(copy.deepcopy(changes))
    return car


_INJ = {"pairs": [(1, 2, 3, 4)], "runner_m": 0.38, "honk": 0.35, "hiss": 0.45,
        "hiss_lp": 3300, "db_load": (-32, -29, -28), "db_coast": (-46, -44, -42)}
_HYD = {"db": (-37, -39, -41), "tone": (2400, 4200)}

# Boxer a ar da Variant (Karmann-Ghia TC e SP2): ventoinha presa direto no virabrequim (motor baixo,
# "pancake"), então gira na rotação do motor, e não 1,66 vez como a do Fusca e da Brasília.
CHARS["karmanguinha_tc"] = like("brasilinha_1600",
    fan={**CHARS["brasilinha_1600"]["fan"], "ratio": 1.0})
# SP2 1.7: os dois Solex 34 PDSIT sopram um pouco mais que os 32 da Brasília.
CHARS["espezao_dois"] = like("karmanguinha_tc", variants={"original": {
    "carbs": {"pairs": [(1, 2), (3, 4)], "runner_m": 0.38, "honk": 1.4, "hiss": 0.40,
              "hiss_lp": 3000, "db_load": (-25, -21, -20), "db_coast": (-42, -40, -38)}}})
# Puma GTE: o motor de pé do Fusca/Brasília (ventoinha na polia do dínamo), como a Brasília.
CHARS["puminha_gte"] = like("brasilinha_1600")

# Renault Cléon do Corcel e CHT do Escort: comando no bloco tocado por corrente, varetas e
# balancins com regulagem (tique presente), carburador de corpo duplo. Ventoinha de fora (não
# confirmei se a de fábrica é mecânica).
CHARS["corcelao_gt"] = {
    "firing": {1: 0.0, 3: 0.25, 4: 0.5, 2: 0.75},
    "soft_peak": True,
    "chain": {"teeth": 19, "db": (-35, -33, -32), "noise": 0.9},
    "variants": {
        "original": {
            "valves": {"db": (-32, -34, -36), "tone": (2600, 4400)},
            "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.28, "honk": 0.8, "hiss": 0.5,
                      "hiss_lp": 3600, "db_load": (-28, -25, -24), "db_coast": (-44, -42, -40)},
        },
        "esportivo": {
            "valves": {"db": (-28, -30, -32), "tone": (3000, 5000)},
            "carbs": {"pairs": [(1, 2), (3, 4)], "runner_m": 0.40, "honk": 3.0, "hiss": 0.25,
                      "hiss_lp": 3400, "db_load": (-18, -13, -12), "db_coast": (-40, -38, -36)},
            "lope": {"depth_load": 0.14, "depth_coast": 0.32, "miss": 0.45, "timing": 0.05},
        },
    },
}
CHARS["corcelao_dois_gt"] = like("corcelao_gt")
# XR3: Weber de corpo duplo mais aberto que o Solex do Corcel.
CHARS["escortao_xr3"] = like("corcelao_gt", variants={"original": {
    "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.26, "honk": 1.0, "hiss": 0.5,
              "hiss_lp": 3800, "db_load": (-27, -24, -22), "db_coast": (-44, -42, -40)}}})

# Família do AP (EA827): correia dentada, tuchos de copo, carburador de corpo duplo; o AP-2000 já
# saiu com tuchos hidráulicos (tique mais baixo).
CHARS["passatao_ts"] = like("golzera_quadrado_ap")
CHARS["passatao_gts"] = like("golzera_quadrado_ap")
CHARS["miurao_saga"] = like("golzera_quadrado_ap")
CHARS["paratizona_gls"] = like("golzera_quadrado_ap")
CHARS["santanao_2000"] = like("golzera_quadrado_ap", variants={"original": {"valves": _HYD}})
# AP-2000i (Verona e Pointer): injeção multiponto, só o chiado da borboleta.
CHARS["veronao_glx"] = like("golzera_quadrado_ap", variants={"original": {"valves": _HYD, "carbs": _INJ}})
CHARS["pointerzao_gti"] = like("veronao_glx")
# Fiasa 1.4 do Oggi: o mesmo do 147 Rallye.
CHARS["ogginho_css"] = like("cento_quarentinha_rallye")
# GM Família II: Monza S/R de carburador de corpo duplo, Monza Classic de injeção.
CHARS["monzao_sr"] = like("kadettao_gsi", variants={"original": {
    "carbs": {"pairs": [(1, 2, 3, 4)], "runner_m": 0.28, "honk": 0.8, "hiss": 0.5,
              "hiss_lp": 3600, "db_load": (-28, -25, -24), "db_coast": (-44, -42, -40)}}})
CHARS["monzao_classic"] = like("kadettao_gsi")
CHARS["vectrao_gsi"] = like("calibrao_16v")
CHARS["astrinha_gsi"] = like("astrao_gsi")
# Duratec 2.0 do Focus: corrente no comando, tuchos mecânicos de pastilha (tique um pouco mais
# presente que o do Corolla), injeção multiponto, ventoinha elétrica.
CHARS["focao_glx"] = like("corollao_xei", variants={"original": {
    "valves": {"db": (-37, -39, -41), "tone": (2400, 4400)}}})
# Fiat 1.6 16V do Palio: DOHC por correia, tuchos hidráulicos, injeção, ventoinha elétrica.
CHARS["paliozinho_16v"] = like("corsinha_gsi")
CHARS["paratizona_gti"] = like("golzera_bola_gti")
CHARS["uninho_turbo"] = like("temprao_turbo")
# 302 do Landau: corrente, tuchos hidráulicos, carburador de corpo duplo, ventoinha grande.
CHARS["landauzao_v8"] = like("mavericao_v8")
# 250 do Diplomata 1988: o do Opalão, com carburador de corpo duplo (DFV 446).
CHARS["opalao_diplomata"] = like("opalao_4100", variants={"original": {
    "carbs": {"pairs": [(1, 2, 3, 4, 5, 6)], "runner_m": 0.40, "honk": 0.8, "hiss": 0.5,
              "hiss_lp": 3000, "db_load": (-29, -26, -25), "db_coast": (-44, -42, -40)}}})
# 250-S do Puma GTB e do Santa Matilde: tuchos mecânicos, comando mais bravo de fábrica (lenta um
# pouco irregular) e DFV 446 de corpo duplo.
CHARS["pumao_gtb"] = like("opalao_4100", variants={"original": {
    "valves": {"db": (-32, -34, -36), "tone": (2800, 4800)},
    "carbs": {"pairs": [(1, 2, 3, 4, 5, 6)], "runner_m": 0.40, "honk": 1.2, "hiss": 0.45,
              "hiss_lp": 3000, "db_load": (-26, -23, -22), "db_coast": (-44, -42, -40)},
    "lope": {"depth_load": 0.05, "depth_coast": 0.12, "miss": 0.25, "timing": 0.02}}})
CHARS["santa_matildona"] = like("pumao_gtb")


# ------------------------------------------------- os 6 carros que ainda não tinham som (2026-12-19)
CHARS["voyageira_gl"] = like("golzera_quadrado_ap")
CHARS["golzera_g4"] = like("golzera_quadrado_ap", variants={"original": {"valves": _HYD, "carbs": _INJ}})
# Turbo de seis cilindros (M3, 911 Turbo e GT-R): comandos por corrente, tuchos hidráulicos e
# injeção direta com o ar vindo do intercooler (só o chiado da admissão, sem ronco de corneta).
# A turbina e a válvula de alívio o jogo toca à parte.
_TURBO6 = {
    "soft_peak": True,
    "chain": {"teeth": 20, "db": (-38, -36, -35), "noise": 0.8},
    "variants": {
        "original": {
            "valves": {"db": (-40, -42, -44), "tone": (2400, 4400)},
            "carbs": {"pairs": [(1, 2, 3, 4, 5, 6)], "runner_m": 0.30, "honk": 0.3, "hiss": 0.55,
                      "hiss_lp": 4200, "db_load": (-35, -31, -28), "db_coast": (-48, -46, -44)},
        },
        "esportivo": {
            "valves": {"db": (-36, -38, -40), "tone": (2800, 4800)},
            "carbs": {"pairs": [(1, 2, 3, 4, 5, 6)], "runner_m": 0.30, "honk": 0.5, "hiss": 0.75,
                      "hiss_lp": 5200, "db_load": (-27, -22, -18), "db_coast": (-44, -42, -40)},
            "lope": {"depth_load": 0.06, "depth_coast": 0.14, "miss": 0.25, "timing": 0.02},
        },
    },
}
CHARS["beeme_m_tres"] = {"firing": {1: 0.0, 5: 1 / 6, 3: 2 / 6, 6: 3 / 6, 2: 4 / 6, 4: 5 / 6}, **_TURBO6}
CHARS["porschao_nove_onze_turbo"] = {"firing": {1: 0.0, 6: 1 / 6, 2: 2 / 6, 4: 3 / 6, 3: 4 / 6, 5: 5 / 6}, **_TURBO6}
CHARS["godzilla_gt_erre"] = {"firing": {1: 0.0, 2: 1 / 6, 3: 2 / 6, 4: 3 / 6, 5: 4 / 6, 6: 5 / 6}, **_TURBO6}
CHARS["audizao_rs_tres"] = like("audizao_rs_dois")


# ------------------------------------------------------------------------------------- utilidades
def db(x):
    return 10.0 ** (x / 20.0)


def rms(x):
    return float(np.sqrt(np.mean(x ** 2)))


def periodic_noise(n, rng, shape=None):
    """Ruído de período n (emenda perfeita), com o espectro multiplicado por shape(freqs)."""
    spec = np.exp(2j * np.pi * rng.random(n // 2 + 1))
    f = np.fft.rfftfreq(n, 1.0 / SR)
    if shape is not None:
        spec = spec * shape(f)
    spec[0] = 0.0
    y = np.fft.irfft(spec, n)
    return y / max(rms(y), 1e-12)


def resonance(f, f0, q):
    """Ganho de um ressonador (pico em f0)."""
    return 1.0 / np.sqrt(1.0 + (q * (f / f0 - f0 / np.maximum(f, 1e-6))) ** 2)


def circular_conv(x, kernel):
    """Convolução circular (o fim da resposta volta para o começo do laço)."""
    n = len(x)
    k = np.zeros(n)
    m = min(len(kernel), n)
    k[:m] = kernel[:m]
    return np.fft.irfft(np.fft.rfft(x) * np.fft.rfft(k), n)


def envelope(x, cutoff_hz):
    """Envoltória do sinal (|x| suavizado), circular."""
    n = len(x)
    f = np.fft.rfftfreq(n, 1.0 / SR)
    lp = 1.0 / np.sqrt(1.0 + (f / cutoff_hz) ** 4)
    return np.maximum(np.fft.irfft(np.fft.rfft(np.abs(x)) * lp, n), 0.0)


# ------------------------------------------------------------------------------------- camadas
def fan_layer(n, revs, cfg, rng):
    """Ventoinha: chiado largo do ar, colorido pela capa de chapa e pulsado pela passagem das pás."""
    hp = cfg.get("hp", 250.0)
    lp = cfg.get("lp", 3500.0)

    def shape(f):
        # ar turbulento: banda larga de ~250 Hz a ~3,5 kHz no Fusca (a capa e a tampa abafam o agudo)
        base = (f / hp) / np.sqrt(1.0 + (f / hp) ** 2) / (1.0 + (f / lp) ** 2)
        tint = 1.0 + sum(2.5 * resonance(f, f0, q) for f0, q in cfg.get("shroud", []))
        return base * tint

    air = periodic_noise(n, rng, shape)
    t = np.arange(n)
    blade = 0.5 - 0.5 * np.cos(2 * np.pi * revs * cfg["blades"] * t / n)  # passagem das pás
    air *= 0.8 + 0.2 * blade
    # zumbido tonal fraco na passagem das pás (inteiro de períodos: emenda certa)
    whine = np.sin(2 * np.pi * revs * cfg["blades"] * t / n) * cfg.get("whine", 0.12)
    y = air + whine
    return y / rms(y)


def valve_layer(n, cycles, firing, cfg, rng):
    """Tique dos balancins: cada válvula bate uma vez por ciclo, cada uma com a sua folga."""
    y = np.zeros(n)
    click_len = int(0.004 * SR)
    tt = np.arange(click_len) / SR
    for cyl, fire in firing.items():
        # abertura do escape ~135° depois do PMS de explosão; da admissão ~10° antes do PMS de troca
        for valve, at in (("esc", fire + 135 / 720), ("adm", fire + 350 / 720)):
            amp = 0.65 + 0.35 * rng.random()          # folga diferente em cada válvula
            hi = cfg["tone"][0] * (0.9 + 0.2 * rng.random())
            hi2 = cfg["tone"][1] * (0.9 + 0.2 * rng.random())
            click = (np.sin(2 * np.pi * hi * tt) * np.exp(-tt / 0.0009)
                     + 0.6 * np.sin(2 * np.pi * hi2 * tt) * np.exp(-tt / 0.0005)
                     + 0.5 * rng.standard_normal(click_len) * np.exp(-tt / 0.0003))
            for c in range(cycles):
                pos = int(round(((c + at) % cycles) * n / cycles + rng.normal(0, 0.0002 * SR)))
                idx = (pos + np.arange(click_len)) % n
                y[idx] += click * amp * (0.85 + 0.3 * rng.random())
    return y / rms(y)


def belt_layer(n, crank_revs, cfg, rng):
    """Correia dentada (ou engrenagens) do comando: zumbido no engrenamento dos dentes da polia ou
    engrenagem do virabrequim, que oscila um pouco a cada volta do comando (metade do giro)."""
    t = np.arange(n)
    teeth = crank_revs * cfg["teeth"]                  # dentes que passam no laço (inteiro)
    cam = crank_revs // 2 if crank_revs % 2 == 0 else crank_revs
    mesh = (np.sin(2 * np.pi * teeth * t / n) + 0.35 * np.sin(2 * np.pi * 2 * teeth * t / n + 0.7)
            + 0.15 * np.sin(2 * np.pi * 3 * teeth * t / n + 1.9))
    mesh *= 1.0 + 0.25 * np.sin(2 * np.pi * cam * t / n)
    f_mesh = teeth * SR / n
    hum = periodic_noise(n, rng, lambda f: resonance(f, f_mesh, 8) + 0.4 * resonance(f, 2 * f_mesh, 8))
    y = mesh / rms(mesh) + cfg.get("noise", 0.6) * hum
    return y / rms(y)


def whistle_layer(n, exhaust, hz, q, rng):
    """Assobio das ponteiras: ruído estreito, soprado a cada pulso de escape."""
    tone = periodic_noise(n, rng, lambda f: resonance(f, hz, q) + 0.15 * resonance(f, hz * 2.03, q))
    env = envelope(exhaust, 60.0)
    env = env / max(float(np.mean(env)), 1e-12)
    y = tone * (0.35 + 0.65 * np.clip(env, 0, 3))
    return y / rms(y)


def carbs_layer(n, cycles, firing, cfg, rng):
    """Dupla carburação: a cada admissão, um sopro de ar no carburador daquele lado."""
    n_cycle = n / cycles
    duration = 240 / 720                               # válvula de admissão aberta ~240°
    suck = np.zeros(n)
    for pair in cfg["pairs"]:
        side = np.zeros(n)
        for cyl in pair:
            start = firing[cyl] + 0.5 - 10 / 720          # admissão começa no PMS de troca
            for c in range(cycles):
                a = (c + start) * n_cycle
                span = int(duration * n_cycle)
                k = np.arange(span)
                idx = (int(a) + k) % n
                side[idx] += np.sin(np.pi * k / span) ** 1.5
        suck += side
    # ar passando: chiado + ressonância de 1/4 de onda do duto (e a 3/4)
    f0 = 343.0 / (4 * cfg["runner_m"])
    # o pulso também "honka" em grave: a própria onda de pressão do duto
    ring = np.exp(-np.arange(int(0.03 * SR)) / SR / 0.008) * np.sin(2 * np.pi * f0 * np.arange(int(0.03 * SR)) / SR)
    honk = circular_conv(np.diff(np.concatenate([[suck[-1]], suck])), ring)
    hiss_w = cfg.get("hiss", 0.35)
    hiss_lp = cfg.get("hiss_lp", 6000)
    noise = periodic_noise(n, rng, lambda f: hiss_w * (f / 1500) / np.sqrt(1 + (f / 1500) ** 2) / np.sqrt(1 + (f / hiss_lp) ** 4)
                           + resonance(f, f0, 5) + 0.5 * resonance(f, 3 * f0, 6))
    y = noise * suck / max(rms(suck), 1e-12) + cfg.get("honk", 2.0) * honk / max(rms(honk), 1e-12)
    return y / rms(y)


def lope_gain(n, cycles, depth, rng, miss=0.6):
    """Comando bravo: cada ciclo sai com força diferente (passagem suave entre eles)."""
    g = 1.0 + depth * (rng.random(cycles) * 2 - 1)
    misses = rng.choice(cycles, size=max(1, cycles // 3), replace=False)
    g[misses] -= miss * depth                         # ciclos sorteados que "falham"
    g = np.maximum(g, 0.25)
    pos = np.arange(n) * cycles / n
    i0 = np.floor(pos).astype(int)
    fr = pos - i0
    fr = 0.5 - 0.5 * np.cos(np.pi * np.clip((fr - 0.8) / 0.2, 0, 1))   # troca no fim do ciclo
    return g[i0 % cycles] * (1 - fr) + g[(i0 + 1) % cycles] * fr


def lope_timing(y, cycles, amount, rng):
    """Comando bravo: cada ciclo dura um pouco mais ou menos (o motor "balança"). O laço continua
    do mesmo tamanho (as durações somam o total), então a emenda e o giro médio não mudam."""
    n = len(y)
    d = 1.0 + amount * (rng.random(cycles) * 2 - 1)
    edges_out = np.concatenate([[0.0], np.cumsum(d) / d.sum() * n])   # onde cada ciclo cai na saída
    edges_in = np.arange(cycles + 1) * n / cycles                      # onde ele estava na entrada
    src = np.interp(np.arange(n), edges_out, edges_in)
    i0 = np.floor(src).astype(int)
    fr = src - i0
    return y[i0 % n] * (1 - fr) + y[(i0 + 1) % n] * fr


# ------------------------------------------------------------------------------------- principal
def read_loop(folder, name):
    for ext in (".wav", ".bytes"):
        path = os.path.join(folder, name + ext)
        if os.path.exists(path):
            with tempfile.NamedTemporaryFile(suffix=".wav") as tmp:
                shutil.copy(path, tmp.name)
                data, sr = sf.read(tmp.name)
            assert sr == SR, f"{path}: {sr} Hz"
            return data
    raise FileNotFoundError(f"{folder}/{name}")


def main(src, out, car_id, variant):
    car = CHARS[car_id]
    v = car["variants"][variant]
    os.makedirs(out, exist_ok=True)
    rows = []
    for b, band_rpm in enumerate(BANDS):
        cycle = 120.0 / band_rpm
        cycles = max(4, math.ceil(0.7 / cycle))      # mesma regra do make_loops/SoundSynth
        carga = read_loop(src, f"b{b}_carga")
        ref = rms(carga)
        for load in (True, False):
            tag = "carga" if load else "solto"
            x = carga if load else read_loop(src, f"b{b}_solto")
            n = len(x)
            rpm = cycles * 120.0 * SR / n
            rng = np.random.default_rng(1000 * b + (0 if load else 1) + 7)

            y = x.copy()
            if "lope" in v and b == 0:
                lope = v["lope"]
                y *= lope_gain(n, cycles, lope["depth_load" if load else "depth_coast"], rng, lope.get("miss", 0.6))
            if "fan" in car:                            # ventoinha mecânica (presa ao giro)
                fan_revs = int(round(car["fan"]["ratio"] * 2 * cycles))
                y += fan_layer(n, fan_revs, car["fan"], rng) * ref * db(car["fan"]["db"][b])
            y += valve_layer(n, cycles, car["firing"], v["valves"], rng) * ref * db(v["valves"]["db"][b])
            timing = car.get("belt") or car.get("gears") or car.get("chain")
            for key in ("gears", "chain"):
                if key in v:
                    timing = {**timing, **v[key]}
            if timing:
                y += belt_layer(n, 2 * cycles, timing, rng) * ref * db(timing["db"][b])
            if "whistle" in v:
                w = v["whistle"]
                lvl = w["db_load" if load else "db_coast"][b]
                y += whistle_layer(n, x, w["hz"][b], w["q"], rng) * ref * db(lvl)
            if "carbs" in v:
                c = v["carbs"]
                y += carbs_layer(n, cycles, car["firing"], c, rng) * ref * db(c["db_load" if load else "db_coast"][b])
            if "lope" in v and b == 0 and v["lope"].get("timing"):
                # o tempo de cada ciclo varia mais com o pé fora (lenta) do que com o pé embaixo
                y = lope_timing(y, cycles, v["lope"]["timing"] * (1.0 if not load else 0.4), rng)

            y -= np.mean(y)
            y *= rms(x) / rms(y)                        # mesmo volume médio do laço de entrada
            if car.get("soft_peak"):
                # picos raros (a lenta irregular soma com o escape) arredondados em vez de baixar o
                # laço inteiro para caber: o volume médio fica o mesmo
                for _ in range(4):
                    a = np.abs(y)
                    if a.max() <= 0.98:
                        break
                    over = a > 0.9
                    y[over] = np.sign(y[over]) * (0.9 + 0.08 * np.tanh((a[over] - 0.9) / 0.08))
                    y *= rms(x) / rms(y)
            peak = float(np.max(np.abs(y)))
            if peak > 0.98:
                y *= 0.98 / peak
            sf.write(os.path.join(out, f"b{b}_{tag}.wav"), y.astype(np.float32), SR, subtype="PCM_16")
            rows.append(f"b{b}_{tag}\t{rpm:.2f}")
    with open(os.path.join(out, "rpms.tsv"), "w") as f:
        f.write("\n".join(rows) + "\n")
    print("\n".join(rows))


if __name__ == "__main__":
    main(*sys.argv[1:5])
