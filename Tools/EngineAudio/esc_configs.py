"""Configs .esc (RON) do enginesound para cada carro do jogo, nas variantes "original" e "esportivo".

Uso: python3 esc_configs.py <pasta de saída> [id do carro ...]
Grava <id>_<variante>_<carga|solto>.esc. Sem ids, gera todos os carros daqui.

Os comprimentos são em metros e viram atraso (s) pela velocidade do som. Os números vêm do motor
real (disposição dos cilindros, ordem de ignição, tubos), não de ajuste de ouvido.
"""
import sys

C = 343.0  # velocidade do som, m/s


def wg(delay, alpha, beta):
    return f"(chamber0:(samples:(delay:{delay},),),chamber1:(samples:(delay:{delay},),),alpha:{alpha},beta:{beta},)"


# --------------------------------------------------------------------------------------------- carros
# Para cada cilindro (na ordem de ignição): fração do ciclo de 720° em que explode, tubo do cilindro
# ao coletor (exhaust), do coletor ao ponto de junção (extractor) e da admissão.
# Por variante: comprimento equivalente do tubo depois do coletor até a ponteira (straight) e os
# elementos do silencioso (comprimentos e quanto abafam).

CARS = {
    # VW boxer 1600 a ar: explode a cada 180° (1-4-3-2), cilindros da frente com tubo mais longo até
    # o silencioso de caixa atrás do motor, carburador único no meio com coletor comprido, muito
    # barulho mecânico (sem água para abafar).
    "fusqueta_1600": {
        "firing": [(1, 0.0), (4, 0.25), (3, 0.5), (2, 0.75)],
        "exhaust": {1: 0.34, 2: 0.36, 3: 0.62, 4: 0.60},
        "extractor": {1: 0.30, 2: 0.32, 3: 0.48, 4: 0.46},
        "intake": {1: 0.46, 2: 0.46, 3: 0.44, 4: 0.44},
        "vibration": (0.10, 0.12),
        "variants": {
            "original": {"straight": 1.25, "muffler": (0.05, 0.065, 0.075, 0.09), "muffler_beta": -0.28},
            "esportivo": {"straight": 0.55, "muffler": (0.04, 0.05), "muffler_beta": -0.06},
        },
    },
    # GM 1.4 em linha refrigerado a água (Chevette 1974): ordem 1-3-4-2, coletor de ferro fundido
    # 4 em 1 curto (cilindros das pontas um pouco mais longos), um cano só correndo por baixo do carro
    # até o silencioso traseiro, carburador de corpo simples com coletor curto. Menos ruído mecânico
    # que o Fusca. No esportivo, coletor dimensionado 4-2-1 (tubos primários longos e parecidos) e
    # abafador direto.
    "chevettao_tubarao": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.32, 2: 0.24, 3: 0.24, 4: 0.32},
        "extractor": {1: 0.10, 2: 0.06, 3: 0.06, 4: 0.10},
        "intake": {1: 0.30, 2: 0.26, 3: 0.26, 4: 0.30},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 2.8, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.30},
            "esportivo": {"straight": 2.4, "muffler": (0.05, 0.07), "muffler_beta": -0.08,
                          "exhaust": {1: 0.72, 2: 0.70, 3: 0.70, 4: 0.72},
                          "extractor": {1: 0.38, 2: 0.38, 3: 0.38, 4: 0.38}},
        },
    },
    # GM 250 seis em linha 4.1 (Opala 1975): explode a cada 120° na ordem 1-5-3-6-2-4. Coletor de
    # ferro em tronco com a saída no meio (cilindros 3 e 4 perto, 1 e 6 longe), um cano só até o
    # silencioso traseiro, carburador de corpo simples no meio do coletor de admissão (pontas com
    # tubo mais longo). Refrigerado a água e muito equilibrado: pouco ruído mecânico. No esportivo,
    # coletor dimensionado 6 em 1 (primários longos e iguais) e abafador direto.
    "opalao_4100": {
        "firing": [(1, 0.0), (5, 1 / 6), (3, 2 / 6), (6, 3 / 6), (2, 4 / 6), (4, 5 / 6)],
        "exhaust": {1: 0.46, 2: 0.30, 3: 0.14, 4: 0.14, 5: 0.30, 6: 0.46},
        "extractor": {1: 0.12, 2: 0.08, 3: 0.04, 4: 0.04, 5: 0.08, 6: 0.12},
        "intake": {1: 0.50, 2: 0.38, 3: 0.26, 4: 0.26, 5: 0.38, 6: 0.50},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 3.2, "muffler": (0.07, 0.09, 0.11, 0.13), "muffler_beta": -0.30},
            "esportivo": {"straight": 2.6, "muffler": (0.06, 0.08), "muffler_beta": -0.08,
                          "exhaust": {1: 0.82, 2: 0.80, 3: 0.80, 4: 0.80, 5: 0.80, 6: 0.82},
                          "extractor": {1: 0.30, 2: 0.30, 3: 0.30, 4: 0.30, 5: 0.30, 6: 0.30}},
        },
    },
    # Ford 302 V8 (Maverick 1974): virabrequim cruzado, explode a cada 90° na ordem 1-5-4-2-6-3-7-8.
    # Bancada direita 1-4, esquerda 5-8: cada bancada recebe explosões em intervalos desiguais, e é
    # isso que faz o "borbulhar" de V8. Coletores de ferro em tronco (cilindros da frente mais longe
    # da saída); a bancada esquerda cruza por baixo do motor até juntar com a direita num cano só
    # (por isso o tubo dela até a junção é mais comprido). Carburador de corpo duplo no meio do V.
    # No esportivo, coletores dimensionados 4 em 1 em cada bancada, tubos primários longos e iguais,
    # e abafador direto.
    "mavericao_v8": {
        "firing": [(1, 0.0), (5, 1 / 8), (4, 2 / 8), (2, 3 / 8), (6, 4 / 8), (3, 5 / 8), (7, 6 / 8), (8, 7 / 8)],
        "exhaust": {1: 0.46, 2: 0.33, 3: 0.21, 4: 0.12, 5: 0.46, 6: 0.33, 7: 0.21, 8: 0.12},
        "extractor": {1: 0.55, 2: 0.55, 3: 0.55, 4: 0.55, 5: 1.10, 6: 1.10, 7: 1.10, 8: 1.10},
        "intake": {1: 0.34, 2: 0.26, 3: 0.26, 4: 0.34, 5: 0.34, 6: 0.26, 7: 0.26, 8: 0.34},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 3.0, "muffler": (0.08, 0.10, 0.12, 0.14), "muffler_beta": -0.28},
            "esportivo": {"straight": 2.4, "muffler": (0.07, 0.09), "muffler_beta": -0.07,
                          "exhaust": {n: 0.80 for n in range(1, 9)},
                          "extractor": {1: 0.45, 2: 0.45, 3: 0.45, 4: 0.45, 5: 0.70, 6: 0.70, 7: 0.70, 8: 0.70}},
        },
    },
    # Chrysler 318 V8 (Charger 1975): virabrequim cruzado, explode a cada 90° na ordem
    # 1-8-4-3-6-5-7-2. Bancada esquerda com os ímpares (1-3-5-7), direita com os pares (2-4-6-8):
    # a sequência por bancada é outra que a do Ford, então o borbulhar tem outro ritmo. Motor maior,
    # tubos mais largos e compridos; coletores de ferro com a saída mais para trás, a bancada
    # esquerda cruzando até juntar com a direita, silencioso grande. Carburador de corpo duplo no meio
    # do V. No esportivo, coletores dimensionados 4 em 1 e abafador direto.
    "dodjao_charger": {
        "firing": [(1, 0.0), (8, 1 / 8), (4, 2 / 8), (3, 3 / 8), (6, 4 / 8), (5, 5 / 8), (7, 6 / 8), (2, 7 / 8)],
        "exhaust": {1: 0.48, 3: 0.33, 5: 0.20, 7: 0.14, 2: 0.48, 4: 0.33, 6: 0.20, 8: 0.14},
        "extractor": {1: 0.95, 3: 0.95, 5: 0.95, 7: 0.95, 2: 0.60, 4: 0.60, 6: 0.60, 8: 0.60},
        "intake": {1: 0.38, 3: 0.30, 5: 0.30, 7: 0.38, 2: 0.38, 4: 0.30, 6: 0.30, 8: 0.38},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 3.4, "muffler": (0.09, 0.11, 0.13, 0.15), "muffler_beta": -0.26},
            "esportivo": {"straight": 2.7, "muffler": (0.08, 0.10), "muffler_beta": -0.07,
                          "exhaust": {n: 0.86 for n in range(1, 9)},
                          "extractor": {1: 0.65, 3: 0.65, 5: 0.65, 7: 0.65, 2: 0.48, 4: 0.48, 6: 0.48, 8: 0.48}},
        },
    },
    # VW AP 1.8 em linha (Gol quadrado 1989): ordem 1-3-4-2, motor longitudinal na frente, gira alto
    # (corte 6400). Coletor de ferro 4 em 1 um pouco mais comprido que o do Chevette, tubo do meio até
    # o silencioso traseiro mais curto (carro menor), carburador de corpo duplo com coletor curto. Mais
    # zumbido mecânico que o Chevette (comando no cabeçote com correia, giro alto). No esportivo, o
    # clássico do AP preparado: coletor dimensionado 4-2-1 e abafador direto.
    "golzera_quadrado_ap": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.36, 2: 0.28, 3: 0.28, 4: 0.36},
        "extractor": {1: 0.12, 2: 0.08, 3: 0.08, 4: 0.12},
        "intake": {1: 0.24, 2: 0.20, 3: 0.20, 4: 0.24},
        "vibration": (0.06, 0.07),
        "variants": {
            "original": {"straight": 2.5, "muffler": (0.055, 0.075, 0.095, 0.115), "muffler_beta": -0.28},
            "esportivo": {"straight": 2.1, "muffler": (0.05, 0.065), "muffler_beta": -0.06,
                          "exhaust": {1: 0.62, 2: 0.60, 3: 0.60, 4: 0.62},
                          "extractor": {1: 0.44, 2: 0.44, 3: 0.44, 4: 0.44}},
        },
    },
    # Fiat 1.5 (Uno 1990): 4 em linha transversal, ordem 1-3-4-2, corte 6300. Motor pequeno e
    # zumbidor, com coletor de ferro 4 em 1 bem curto virado para a frente, cano curto até o
    # silencioso (carro pequeno e leve) e carburador de corpo duplo com coletor curtinho. No
    # esportivo, coletor dimensionado 4-2-1 e abafador direto, mais seco e rasgado que o do AP.
    "uninho_bota": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.28, 2: 0.22, 3: 0.22, 4: 0.28},
        "extractor": {1: 0.08, 2: 0.05, 3: 0.05, 4: 0.08},
        "intake": {1: 0.20, 2: 0.17, 3: 0.17, 4: 0.20},
        "vibration": (0.07, 0.08),
        "variants": {
            "original": {"straight": 2.1, "muffler": (0.045, 0.06, 0.08, 0.10), "muffler_beta": -0.30},
            "esportivo": {"straight": 1.7, "muffler": (0.04, 0.055), "muffler_beta": -0.05,
                          "exhaust": {1: 0.54, 2: 0.52, 3: 0.52, 4: 0.54},
                          "extractor": {1: 0.36, 2: 0.36, 3: 0.36, 4: 0.36}},
        },
    },
    # GM Família II 2.0 com injeção multiponto (Kadett GSi 1992): 4 em linha transversal, ordem
    # 1-3-4-2, corte 6400. Motor maior que o do Chevette e o do AP, com coletor de admissão de dutos
    # longos e iguais (injeção, sem carburador), coletor de escape de fábrica já 4-2-1 curto e cano
    # mais comprido até o silencioso. Som mais cheio e grave. No esportivo, coletor 4-2-1 longo de
    # tubo e abafador direto.
    "kadettao_gsi": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.42, 2: 0.40, 3: 0.40, 4: 0.42},
        "extractor": {1: 0.22, 2: 0.22, 3: 0.22, 4: 0.22},
        "intake": {1: 0.40, 2: 0.40, 3: 0.40, 4: 0.40},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 2.9, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.28},
            "esportivo": {"straight": 2.4, "muffler": (0.055, 0.07), "muffler_beta": -0.06,
                          "exhaust": {1: 0.70, 2: 0.68, 3: 0.68, 4: 0.70},
                          "extractor": {1: 0.48, 2: 0.48, 3: 0.48, 4: 0.48}},
        },
    },
    # Honda B16A 1.6 16V DOHC VTEC (Civic VTi 1994): 4 em linha transversal, ordem 1-3-4-2, corte
    # 8200. Coletor de escape de fábrica em aço inox já 4-2-1, virado para a frente do carro, cano
    # comprido até o silencioso traseiro; admissão com dutos individuais longos saindo de um plenum
    # (injeção multiponto). Motor liso e de giro alto, pouco ruído mecânico. A marca dele é o VTEC:
    # acima de ~5500 rpm entra o comando de alta (mais levante e duração), a admissão abre mais e o
    # ronco fica rasgado; isso vai na faixa de 7000 rpm ("comando_alto"). No esportivo, coletor 4-2-1
    # de tubo longo e abafador direto.
    "civiczao_vti": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.40, 2: 0.38, 3: 0.38, 4: 0.40},
        "extractor": {1: 0.34, 2: 0.34, 3: 0.34, 4: 0.34},
        "intake": {1: 0.34, 2: 0.34, 3: 0.34, 4: 0.34},
        "vibration": (0.04, 0.05),
        "high_cam": {"from_band": 2, "intake_volume": 0.46, "intake_noise_factor": 0.36,
                     "intake_valve_shift": -0.07, "exhaust_valve_shift": -0.012, "ignition_factor": 5.6},
        "variants": {
            "original": {"straight": 3.0, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.29},
            "esportivo": {"straight": 2.4, "muffler": (0.05, 0.065), "muffler_beta": -0.05,
                          "exhaust": {1: 0.64, 2: 0.62, 3: 0.62, 4: 0.64},
                          "extractor": {1: 0.46, 2: 0.46, 3: 0.46, 4: 0.46}},
        },
    },
    # Mitsubishi 4G63T 2.0 16V DOHC turbo com MIVEC (Lancer Evolution IX 2006): 4 em linha de bloco de
    # ferro, ordem 1-3-4-2, corte 7200. Coletor de escape de ferro fundido curto, de duas entradas
    # (twin-scroll: 1-4 num lado, 2-3 no outro), direto na turbina; a turbina engole boa parte dos
    # pulsos, então o escape sai mais abafado e grave que o de um aspirado (elementos de silencioso a
    # mais e mais fortes no original). Depois dela, downpipe, catalisador e cano até o silencioso
    # traseiro grande. Admissão com dutos curtos saindo do plenum (o ar já vem do intercooler).
    # Bloco de ferro e eixos de balanceamento: um pouco mais de vibração que os japoneses de alumínio.
    # No esportivo, coletor tubular twin-scroll de tubos iguais e escapamento de 3" direto da turbina
    # com abafador reto.
    "lancerao_evo": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.26, 2: 0.22, 3: 0.22, 4: 0.26},
        "extractor": {1: 0.08, 2: 0.08, 3: 0.08, 4: 0.08},
        "intake": {1: 0.28, 2: 0.28, 3: 0.28, 4: 0.28},
        "vibration": (0.06, 0.07),
        "variants": {
            "original": {"straight": 3.3, "muffler": (0.06, 0.08, 0.10, 0.12, 0.14), "muffler_beta": -0.33},
            "esportivo": {"straight": 2.9, "muffler": (0.05, 0.07), "muffler_beta": -0.07,
                          "exhaust": {1: 0.56, 2: 0.54, 3: 0.54, 4: 0.56},
                          "extractor": {1: 0.12, 2: 0.12, 3: 0.12, 4: 0.12}},
        },
    },

    # ----------------------------------------------------------------- carros novos (2026-12-18)
    # VW 1600 a ar da Brasília 1978: o mesmo boxer do Fusca (1-4-3-2), mas com dupla carburação de
    # fábrica (um Solex 32 de cada lado, coletores curtos) e o silencioso transversal atrás do motor.
    # Escape de fábrica igual ao do Fusca; admissão mais curta e mais presente. No esportivo, o
    # mesmo "cachimbo" direto do Fusca preparado.
    "brasilinha_1600": {
        "firing": [(1, 0.0), (4, 0.25), (3, 0.5), (2, 0.75)],
        "exhaust": {1: 0.34, 2: 0.36, 3: 0.62, 4: 0.60},
        "extractor": {1: 0.30, 2: 0.32, 3: 0.48, 4: 0.46},
        "intake": {1: 0.30, 2: 0.30, 3: 0.30, 4: 0.30},
        "vibration": (0.10, 0.12),
        "variants": {
            "original": {"straight": 1.30, "muffler": (0.05, 0.065, 0.08, 0.095), "muffler_beta": -0.27},
            "esportivo": {"straight": 0.55, "muffler": (0.04, 0.05), "muffler_beta": -0.06},
        },
    },
    # Fiasa 1.3 do 147 Rallye 1980: 4 em linha transversal (1-3-4-2), coletor de ferro 4 em 1 curto,
    # carro curtíssimo (cano curto até o silencioso) e Weber de corpo duplo. Mais seco e "zumbidor"
    # que o Sevel do Uno. No esportivo, coletor 4-2-1 e abafador direto.
    "cento_quarentinha_rallye": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.26, 2: 0.20, 3: 0.20, 4: 0.26},
        "extractor": {1: 0.08, 2: 0.05, 3: 0.05, 4: 0.08},
        "intake": {1: 0.18, 2: 0.15, 3: 0.15, 4: 0.18},
        "vibration": (0.07, 0.09),
        "variants": {
            "original": {"straight": 1.8, "muffler": (0.045, 0.06, 0.075, 0.095), "muffler_beta": -0.27},
            "esportivo": {"straight": 1.5, "muffler": (0.04, 0.05), "muffler_beta": -0.05,
                          "exhaust": {1: 0.52, 2: 0.50, 3: 0.50, 4: 0.52},
                          "extractor": {1: 0.34, 2: 0.34, 3: 0.34, 4: 0.34}},
        },
    },
    # GM 1.6 do Chevette S/R 1981: o mesmo motor do Chevette 1.4, maior (1-3-4-2), com carburador
    # de corpo duplo e escape de saída esportiva (menos abafado que o do Tubarão). No esportivo,
    # coletor 4-2-1 dimensionado e abafador direto.
    "chevettinho_sr": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.34, 2: 0.26, 3: 0.26, 4: 0.34},
        "extractor": {1: 0.12, 2: 0.07, 3: 0.07, 4: 0.12},
        "intake": {1: 0.28, 2: 0.24, 3: 0.24, 4: 0.28},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 2.7, "muffler": (0.06, 0.08, 0.10), "muffler_beta": -0.24},
            "esportivo": {"straight": 2.4, "muffler": (0.05, 0.07), "muffler_beta": -0.07,
                          "exhaust": {1: 0.72, 2: 0.70, 3: 0.70, 4: 0.72},
                          "extractor": {1: 0.40, 2: 0.40, 3: 0.40, 4: 0.40}},
        },
    },
    # Audi/Porsche 2.2 20V turbo de cinco cilindros (RS2 1994): ordem 1-2-4-5-3, explode a cada 144°.
    # O intervalo ímpar é o "warble" do cinco cilindros. Coletor de ferro 5 em 1 curto direto na
    # turbina KKK (abafa os pulsos), escape longo de perua até o silencioso traseiro grande. No
    # esportivo, coletor tubular de tubos iguais e escape de 3" direto.
    "audizao_rs_dois": {
        "firing": [(1, 0.0), (2, 0.2), (4, 0.4), (5, 0.6), (3, 0.8)],
        "exhaust": {1: 0.30, 2: 0.24, 3: 0.20, 4: 0.24, 5: 0.30},
        "extractor": {1: 0.08, 2: 0.08, 3: 0.08, 4: 0.08, 5: 0.08},
        "intake": {1: 0.32, 2: 0.30, 3: 0.28, 4: 0.30, 5: 0.32},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 3.4, "muffler": (0.06, 0.08, 0.10, 0.12, 0.14), "muffler_beta": -0.31},
            "esportivo": {"straight": 3.0, "muffler": (0.05, 0.07), "muffler_beta": -0.07,
                          "exhaust": {1: 0.60, 2: 0.58, 3: 0.58, 4: 0.58, 5: 0.60},
                          "extractor": {1: 0.12, 2: 0.12, 3: 0.12, 4: 0.12, 5: 0.12}},
        },
    },
    # Fiasa 2.0 8V turbo do Tempra Turbo 1994: 4 em linha transversal (1-3-4-2), coletor de ferro
    # curto direto na Garrett T3, que abafa o escape. Admissão vinda do intercooler. No esportivo,
    # coletor tubular, turbina maior e escape de 2,5" direto.
    "temprao_turbo": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.28, 2: 0.22, 3: 0.22, 4: 0.28},
        "extractor": {1: 0.08, 2: 0.08, 3: 0.08, 4: 0.08},
        "intake": {1: 0.32, 2: 0.30, 3: 0.30, 4: 0.32},
        "vibration": (0.06, 0.07),
        "variants": {
            "original": {"straight": 3.0, "muffler": (0.06, 0.08, 0.10, 0.12, 0.14), "muffler_beta": -0.32},
            "esportivo": {"straight": 2.7, "muffler": (0.05, 0.07), "muffler_beta": -0.07,
                          "exhaust": {1: 0.54, 2: 0.52, 3: 0.52, 4: 0.54},
                          "extractor": {1: 0.12, 2: 0.12, 3: 0.12, 4: 0.12}},
        },
    },
    # Opel C20XE 2.0 16V do Calibra 1994: 4 em linha transversal (1-3-4-2), coletor de escape de aço
    # 4-2-1 de fábrica, admissão de dutos longos e iguais (injeção). Cupê com escape longo e silencioso
    # grande. No esportivo, coletor 4-2-1 longo e abafador direto (o "Red Top" preparado).
    "calibrao_16v": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.44, 2: 0.42, 3: 0.42, 4: 0.44},
        "extractor": {1: 0.30, 2: 0.30, 3: 0.30, 4: 0.30},
        "intake": {1: 0.36, 2: 0.36, 3: 0.36, 4: 0.36},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 3.1, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.29},
            "esportivo": {"straight": 2.5, "muffler": (0.05, 0.065), "muffler_beta": -0.05,
                          "exhaust": {1: 0.68, 2: 0.66, 3: 0.66, 4: 0.68},
                          "extractor": {1: 0.46, 2: 0.46, 3: 0.46, 4: 0.46}},
        },
    },
    # O mesmo C20XE no Astra GSi 1995: hatch mais curto (cano um pouco mais curto até o silencioso),
    # e o escape de fábrica do GSi é menos abafado que o do Calibra.
    "astrao_gsi": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.44, 2: 0.42, 3: 0.42, 4: 0.44},
        "extractor": {1: 0.30, 2: 0.30, 3: 0.30, 4: 0.30},
        "intake": {1: 0.36, 2: 0.36, 3: 0.36, 4: 0.36},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 2.8, "muffler": (0.06, 0.08, 0.10), "muffler_beta": -0.26},
            "esportivo": {"straight": 2.3, "muffler": (0.05, 0.065), "muffler_beta": -0.05,
                          "exhaust": {1: 0.68, 2: 0.66, 3: 0.66, 4: 0.68},
                          "extractor": {1: 0.46, 2: 0.46, 3: 0.46, 4: 0.46}},
        },
    },
    # GM Família I 1.6 16V do Corsa GSi 1995: pequeno e de giro alto (1-3-4-2), coletor 4-2-1 curto
    # de fábrica, injeção multiponto, carro pequeno. No esportivo, 4-2-1 longo e abafador direto.
    "corsinha_gsi": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.38, 2: 0.36, 3: 0.36, 4: 0.38},
        "extractor": {1: 0.24, 2: 0.24, 3: 0.24, 4: 0.24},
        "intake": {1: 0.32, 2: 0.32, 3: 0.32, 4: 0.32},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 2.4, "muffler": (0.05, 0.07, 0.09), "muffler_beta": -0.26},
            "esportivo": {"straight": 2.0, "muffler": (0.045, 0.06), "muffler_beta": -0.05,
                          "exhaust": {1: 0.60, 2: 0.58, 3: 0.58, 4: 0.60},
                          "extractor": {1: 0.42, 2: 0.42, 3: 0.42, 4: 0.42}},
        },
    },
    # GM 4.1 seis em linha do Omega CD 1995: o bloco do Opala (1-5-3-6-2-4), com injeção multiponto
    # (dutos longos e iguais, sem carburador no meio), coletor de escape em tronco e escape de sedã de
    # luxo, longo e bem abafado. No esportivo, coletor 6 em 1 de primários longos e abafador direto.
    "omegao_cd": {
        "firing": [(1, 0.0), (5, 1 / 6), (3, 2 / 6), (6, 3 / 6), (2, 4 / 6), (4, 5 / 6)],
        "exhaust": {1: 0.46, 2: 0.30, 3: 0.14, 4: 0.14, 5: 0.30, 6: 0.46},
        "extractor": {1: 0.12, 2: 0.08, 3: 0.04, 4: 0.04, 5: 0.08, 6: 0.12},
        "intake": {1: 0.42, 2: 0.42, 3: 0.42, 4: 0.42, 5: 0.42, 6: 0.42},
        "vibration": (0.04, 0.05),
        "variants": {
            "original": {"straight": 3.5, "muffler": (0.07, 0.09, 0.11, 0.13, 0.15), "muffler_beta": -0.32},
            "esportivo": {"straight": 2.8, "muffler": (0.06, 0.08), "muffler_beta": -0.08,
                          "exhaust": {1: 0.82, 2: 0.80, 3: 0.80, 4: 0.80, 5: 0.80, 6: 0.82},
                          "extractor": {1: 0.30, 2: 0.30, 3: 0.30, 4: 0.30, 5: 0.30, 6: 0.30}},
        },
    },
    # VW 2.0 16V (ABF) do Gol GTI 16V 1996: 4 em linha transversal (1-3-4-2), coletor de aço 4-2-1
    # de fábrica, admissão de dutos longos e variáveis, carro pequeno com escape de saída cromada. No
    # esportivo, 4-2-1 longo e abafador direto.
    "golzera_bola_gti": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.42, 2: 0.40, 3: 0.40, 4: 0.42},
        "extractor": {1: 0.28, 2: 0.28, 3: 0.28, 4: 0.28},
        "intake": {1: 0.40, 2: 0.40, 3: 0.40, 4: 0.40},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 2.6, "muffler": (0.055, 0.075, 0.095), "muffler_beta": -0.26},
            "esportivo": {"straight": 2.2, "muffler": (0.05, 0.065), "muffler_beta": -0.05,
                          "exhaust": {1: 0.66, 2: 0.64, 3: 0.64, 4: 0.66},
                          "extractor": {1: 0.46, 2: 0.46, 3: 0.46, 4: 0.46}},
        },
    },
    # VW 1.8 20V turbo (Golf GTI 2003): 4 em linha transversal (1-3-4-2), coletor de ferro curto na
    # turbina K03 (abafa), downpipe, catalisador e escape longo. No esportivo, turbina maior,
    # downpipe de 3" e abafador direto.
    "golfao_gti": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.26, 2: 0.22, 3: 0.22, 4: 0.26},
        "extractor": {1: 0.08, 2: 0.08, 3: 0.08, 4: 0.08},
        "intake": {1: 0.30, 2: 0.30, 3: 0.30, 4: 0.30},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 3.2, "muffler": (0.06, 0.08, 0.10, 0.12, 0.14), "muffler_beta": -0.32},
            "esportivo": {"straight": 2.8, "muffler": (0.05, 0.07), "muffler_beta": -0.07,
                          "exhaust": {1: 0.52, 2: 0.50, 3: 0.50, 4: 0.52},
                          "extractor": {1: 0.12, 2: 0.12, 3: 0.12, 4: 0.12}},
        },
    },
    # Fiat 2.0 20V turbo de cinco cilindros (Marea Turbo 2005): ordem 1-2-4-5-3 a cada 144°, coletor
    # de ferro 5 em 1 na Garrett TB28, sedã de escape longo. Mesmo "warble" do RS2, mais abafado. No
    # esportivo, coletor tubular e escape de 3" direto (o Marea preparado é famoso pelo ronco).
    "mareao_turbo": {
        "firing": [(1, 0.0), (2, 0.2), (4, 0.4), (5, 0.6), (3, 0.8)],
        "exhaust": {1: 0.28, 2: 0.22, 3: 0.18, 4: 0.22, 5: 0.28},
        "extractor": {1: 0.08, 2: 0.08, 3: 0.08, 4: 0.08, 5: 0.08},
        "intake": {1: 0.30, 2: 0.28, 3: 0.26, 4: 0.28, 5: 0.30},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 3.3, "muffler": (0.06, 0.08, 0.10, 0.12, 0.14), "muffler_beta": -0.32},
            "esportivo": {"straight": 2.9, "muffler": (0.05, 0.07), "muffler_beta": -0.07,
                          "exhaust": {1: 0.58, 2: 0.56, 3: 0.56, 4: 0.56, 5: 0.58},
                          "extractor": {1: 0.12, 2: 0.12, 3: 0.12, 4: 0.12, 5: 0.12}},
        },
    },
    # Honda K20Z3 2.0 i-VTEC (Civic Si 2007): 4 em linha transversal (1-3-4-2), corte 8000, coletor
    # de escape integrado ao cabeçote (curto) e cano longo até o silencioso, admissão de dutos longos.
    # O i-VTEC entra por volta de 5800 rpm: comando de alta na faixa de 7000 rpm, como no Civic VTi.
    "civiczao_si": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.30, 2: 0.28, 3: 0.28, 4: 0.30},
        "extractor": {1: 0.26, 2: 0.26, 3: 0.26, 4: 0.26},
        "intake": {1: 0.38, 2: 0.38, 3: 0.38, 4: 0.38},
        "vibration": (0.04, 0.05),
        "high_cam": {"from_band": 2, "intake_volume": 0.48, "intake_noise_factor": 0.38,
                     "intake_valve_shift": -0.07, "exhaust_valve_shift": -0.012, "ignition_factor": 5.6},
        "variants": {
            "original": {"straight": 3.2, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.29},
            "esportivo": {"straight": 2.6, "muffler": (0.05, 0.065), "muffler_beta": -0.05,
                          "exhaust": {1: 0.66, 2: 0.64, 3: 0.64, 4: 0.66},
                          "extractor": {1: 0.46, 2: 0.46, 3: 0.46, 4: 0.46}},
        },
    },
    # Toyota 1ZZ-FE 1.8 VVT-i (Corolla 2008): 4 em linha transversal (1-3-4-2), coletor de aço com
    # catalisador colado, escape longo e muito abafado: o sedã silencioso. No esportivo, coletor
    # 4-2-1 e abafador direto.
    "corollao_xei": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.36, 2: 0.34, 3: 0.34, 4: 0.36},
        "extractor": {1: 0.18, 2: 0.18, 3: 0.18, 4: 0.18},
        "intake": {1: 0.40, 2: 0.40, 3: 0.40, 4: 0.40},
        "vibration": (0.04, 0.05),
        "variants": {
            "original": {"straight": 3.3, "muffler": (0.06, 0.08, 0.10, 0.12, 0.14), "muffler_beta": -0.33},
            "esportivo": {"straight": 2.7, "muffler": (0.05, 0.065), "muffler_beta": -0.06,
                          "exhaust": {1: 0.64, 2: 0.62, 3: 0.62, 4: 0.64},
                          "extractor": {1: 0.44, 2: 0.44, 3: 0.44, 4: 0.44}},
        },
    },
    # Renault F4R 2.0 16V (Duster 4x4 2015): 4 em linha transversal (1-3-4-2), motor de curso longo e
    # torque baixo, coletor de ferro curto, escape longo de utilitário. No esportivo, 4-2-1 e abafador
    # direto.
    "dusterzao_4x4": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.32, 2: 0.26, 3: 0.26, 4: 0.32},
        "extractor": {1: 0.10, 2: 0.10, 3: 0.10, 4: 0.10},
        "intake": {1: 0.42, 2: 0.42, 3: 0.42, 4: 0.42},
        "vibration": (0.06, 0.07),
        "variants": {
            "original": {"straight": 3.4, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.30},
            "esportivo": {"straight": 2.8, "muffler": (0.055, 0.07), "muffler_beta": -0.06,
                          "exhaust": {1: 0.66, 2: 0.64, 3: 0.64, 4: 0.66},
                          "extractor": {1: 0.44, 2: 0.44, 3: 0.44, 4: 0.44}},
        },
    },
    # Toyota NR 1.5 (Etios 2016): 4 em linha transversal (1-3-4-2), pequeno e liso, coletor de aço
    # curto com catalisador, hatch pequeno. No esportivo, 4-2-1 e abafador direto.
    "etiozinho": {
        "firing": [(1, 0.0), (3, 0.25), (4, 0.5), (2, 0.75)],
        "exhaust": {1: 0.32, 2: 0.30, 3: 0.30, 4: 0.32},
        "extractor": {1: 0.14, 2: 0.14, 3: 0.14, 4: 0.14},
        "intake": {1: 0.34, 2: 0.34, 3: 0.34, 4: 0.34},
        "vibration": (0.05, 0.06),
        "variants": {
            "original": {"straight": 2.5, "muffler": (0.05, 0.07, 0.09, 0.11), "muffler_beta": -0.30},
            "esportivo": {"straight": 2.1, "muffler": (0.045, 0.06), "muffler_beta": -0.05,
                          "exhaust": {1: 0.58, 2: 0.56, 3: 0.56, 4: 0.58},
                          "extractor": {1: 0.40, 2: 0.40, 3: 0.40, 4: 0.40}},
        },
    },
    # VW EA211 1.0 TSI de três cilindros (up! TSI 2017): ordem 1-2-3, explode a cada 240°. É isso que
    # dá o ronco "rouco" de três cilindros (meio de um seis). Coletor integrado ao cabeçote e turbina
    # colada nele (abafa), carro pequeno. No esportivo, downpipe direto e abafador reto.
    "upzinho_tsi": {
        "firing": [(1, 0.0), (2, 1 / 3), (3, 2 / 3)],
        "exhaust": {1: 0.16, 2: 0.14, 3: 0.16},
        "extractor": {1: 0.06, 2: 0.06, 3: 0.06},
        "intake": {1: 0.26, 2: 0.26, 3: 0.26},
        "vibration": (0.08, 0.09),
        "variants": {
            "original": {"straight": 2.6, "muffler": (0.05, 0.07, 0.09, 0.11), "muffler_beta": -0.31},
            "esportivo": {"straight": 2.2, "muffler": (0.045, 0.06), "muffler_beta": -0.06},
        },
    },
    # O mesmo 1.0 TSI no Virtus (2023): sedã com escape mais longo e um silencioso a mais.
    "virtusao_tsi": {
        "firing": [(1, 0.0), (2, 1 / 3), (3, 2 / 3)],
        "exhaust": {1: 0.16, 2: 0.14, 3: 0.16},
        "extractor": {1: 0.06, 2: 0.06, 3: 0.06},
        "intake": {1: 0.26, 2: 0.26, 3: 0.26},
        "vibration": (0.07, 0.08),
        "variants": {
            "original": {"straight": 3.2, "muffler": (0.05, 0.07, 0.09, 0.11, 0.13), "muffler_beta": -0.32},
            "esportivo": {"straight": 2.7, "muffler": (0.045, 0.06), "muffler_beta": -0.06},
        },
    },
}



# ------------------------------------------------- carros novos da escolha inicial (2026-12-19)
# Cada um parte do motor mais parecido que já está acima e troca só o que muda no carro real:
# comprimento do escape até o silencioso, quantos elementos de silencioso e quanto abafam, dutos de
# admissão. Os motivos ficam no comentário de cada um.
def like(parent, variants=None, **top):
    """Cópia de um carro de CARS com troca dos campos do topo e, por variante, dos da variante."""
    import copy
    car = copy.deepcopy(CARS[parent])
    car.update(copy.deepcopy(top))
    for name, changes in (variants or {}).items():
        car["variants"][name].update(changes)
    return car


# Karmann-Ghia TC 1972: o 1600 de dupla carburação da Variant (ventoinha no virabrequim, motor
# baixo), silencioso de caixa atrás do motor como o da Brasília.
CARS["karmanguinha_tc"] = like("brasilinha_1600",
    variants={"original": {"straight": 1.28}})
# SP2 1973: o 1.7 da Variant/TL com dois Solex 34 PDSIT, cilindro maior; escape de fábrica com
# silencioso transversal e ponteiras duplas (um pouco menos abafado que o da Brasília).
CARS["espezao_dois"] = like("brasilinha_1600",
    intake={1: 0.38, 2: 0.38, 3: 0.38, 4: 0.38},
    variants={"original": {"straight": 1.35, "muffler": (0.05, 0.065, 0.08), "muffler_beta": -0.24}})
# Puma GTE 1976: 1600 de dupla carburação do Fusca/Brasília num cupê leve; o escape de fábrica do
# Puma é o de saída dupla, mais solto que o da Brasília.
CARS["puminha_gte"] = like("brasilinha_1600",
    variants={"original": {"straight": 1.10, "muffler": (0.05, 0.065, 0.08), "muffler_beta": -0.22}})
# Ford Corcel GT 1.4 (Renault Cléon-Fonte): 4 em linha longitudinal, comando no bloco (varetas e
# balancins), coletor de ferro 4 em 1 curto, um cano só até o silencioso traseiro, Solex de corpo
# duplo. Mais solto que o Chevette (versão GT).
CARS["corcelao_gt"] = like("chevettao_tubarao",
    intake={1: 0.28, 2: 0.24, 3: 0.24, 4: 0.28},
    variants={"original": {"straight": 2.7, "muffler": (0.06, 0.08, 0.10), "muffler_beta": -0.25}})
# Corcel II GT 1.6 1980: o mesmo motor, maior (77 × 83,5 mm), num carro um pouco mais comprido.
CARS["corcelao_dois_gt"] = like("corcelao_gt",
    variants={"original": {"straight": 2.8}})
# Passat TS 1.6 1976 (EA827, o pai do AP): 4 em linha longitudinal com comando no cabeçote por
# correia, coletor de ferro 4 em 1, Solex 32/35 de corpo duplo; carro maior que o Gol, cano mais longo.
CARS["passatao_ts"] = like("golzera_quadrado_ap",
    variants={"original": {"straight": 2.7, "muffler": (0.055, 0.075, 0.095), "muffler_beta": -0.25}})
# Passat GTS Pointer 1.8 1984: o AP 1.8 com escape esportivo de fábrica.
CARS["passatao_gts"] = like("golzera_quadrado_ap",
    variants={"original": {"straight": 2.7, "muffler": (0.055, 0.075, 0.095), "muffler_beta": -0.24}})
# Miura Saga 1986: a mecânica do Santana 1.8 (AP longitudinal) num cupê de fibra.
CARS["miurao_saga"] = like("golzera_quadrado_ap",
    variants={"original": {"straight": 2.9, "muffler": (0.055, 0.075, 0.095), "muffler_beta": -0.25}})
# Parati GLS 1.8 1988: o motor e o escape do Gol, com a traseira de perua (cano um pouco mais longo).
CARS["paratizona_gls"] = like("golzera_quadrado_ap",
    variants={"original": {"straight": 2.7}})
# Santana GLS 2000 1988: AP-2000 de carburador num sedã grande, escape longo e bem abafado.
CARS["santanao_2000"] = like("golzera_quadrado_ap",
    exhaust={1: 0.38, 2: 0.30, 3: 0.30, 4: 0.38},
    variants={"original": {"straight": 3.1, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.30},
              "esportivo": {"straight": 2.5}})
# Verona 2.0i GLX 1993: AP-2000 transversal com injeção multiponto (dutos longos), sedã.
CARS["veronao_glx"] = like("golzera_quadrado_ap",
    exhaust={1: 0.38, 2: 0.30, 3: 0.30, 4: 0.38},
    intake={1: 0.36, 2: 0.36, 3: 0.36, 4: 0.36},
    variants={"original": {"straight": 2.9, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.29},
              "esportivo": {"straight": 2.4}})
# Pointer GTI 1994: o mesmo AP-2000i num hatch, com escape de saída esportiva.
CARS["pointerzao_gti"] = like("veronao_glx",
    variants={"original": {"straight": 2.6, "muffler": (0.055, 0.075, 0.095), "muffler_beta": -0.25},
              "esportivo": {"straight": 2.2}})
# Escort XR3 1.6 1984 (CHT): comando no bloco com varetas (família do Corcel), transversal, coletor
# de ferro curto, Weber de corpo duplo e escape de saída esportiva do XR3.
CARS["escortao_xr3"] = like("corcelao_gt",
    exhaust={1: 0.30, 2: 0.24, 3: 0.24, 4: 0.30},
    extractor={1: 0.08, 2: 0.06, 3: 0.06, 4: 0.08},
    variants={"original": {"straight": 2.3, "muffler": (0.055, 0.075, 0.095), "muffler_beta": -0.24},
              "esportivo": {"straight": 2.0}})
# Oggi CSS 1984: o Fiasa 1.4 do 147 com Weber de corpo duplo, num sedãzinho (cano mais longo).
CARS["ogginho_css"] = like("cento_quarentinha_rallye",
    variants={"original": {"straight": 2.1}, "esportivo": {"straight": 1.8}})
# Monza S/R 2.0 1987: GM Família II com carburador de corpo duplo (coletor de admissão curto) e
# escape esportivo do S/R.
CARS["monzao_sr"] = like("kadettao_gsi",
    intake={1: 0.28, 2: 0.24, 3: 0.24, 4: 0.28},
    variants={"original": {"straight": 2.8, "muffler": (0.06, 0.08, 0.10), "muffler_beta": -0.25}})
# Monza Classic SE 2.0 MPFI 1991: o mesmo motor com injeção multiponto, sedã de luxo bem abafado.
CARS["monzao_classic"] = like("kadettao_gsi",
    variants={"original": {"straight": 3.1, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.30}})
# Vectra GSi 2.0 16V 1994: o C20XE do Calibra num sedã de escape longo.
CARS["vectrao_gsi"] = like("calibrao_16v",
    variants={"original": {"straight": 3.1}})
# Astra GSi 2003: Família II 2.0 16V de segunda geração, mais abafado que o C20XE (catalisador
# colado ao coletor, escape longo).
CARS["astrinha_gsi"] = like("astrao_gsi",
    variants={"original": {"straight": 3.0, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.29}})
# Ford Focus 2.0 16V Duratec 2008 (Mazda LF): DOHC com corrente, transversal (1-3-4-2), injeção
# multiponto, coletor com catalisador colado; escape de hatch médio, menos abafado que o do Corolla.
CARS["focao_glx"] = like("corollao_xei",
    intake={1: 0.38, 2: 0.38, 3: 0.38, 4: 0.38},
    variants={"original": {"straight": 2.9, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.30}})
# Palio 1.6 16V 1997: DOHC 16V transversal com injeção multiponto, hatch pequeno.
CARS["paliozinho_16v"] = like("corsinha_gsi",
    intake={1: 0.34, 2: 0.34, 3: 0.34, 4: 0.34},
    variants={"original": {"straight": 2.3}})
# Parati GTI 16V 1998: o 2.0 16V do Gol GTI 16V com escape de perua (um pouco mais longo).
CARS["paratizona_gti"] = like("golzera_bola_gti",
    variants={"original": {"straight": 2.8}, "esportivo": {"straight": 2.4}})
# Uno Turbo i.e. 1994: Fiat 1.4 turbo com a Garrett T2 colada no coletor curto (abafa), carro
# pequeno e cano curto. No esportivo, coletor tubular e escape direto.
CARS["uninho_turbo"] = like("temprao_turbo",
    exhaust={1: 0.24, 2: 0.20, 3: 0.20, 4: 0.24},
    intake={1: 0.28, 2: 0.26, 3: 0.26, 4: 0.28},
    variants={"original": {"straight": 2.3}, "esportivo": {"straight": 2.0,
              "exhaust": {1: 0.48, 2: 0.46, 3: 0.46, 4: 0.48}}})
# Landau 1976: o 302 do Maverick num sedã de 5,4 m, com escape longo e silencioso grande de carro
# de luxo.
CARS["landauzao_v8"] = like("mavericao_v8",
    variants={"original": {"straight": 3.6, "muffler": (0.08, 0.10, 0.12, 0.14, 0.16), "muffler_beta": -0.30},
              "esportivo": {"straight": 3.0}})
# Opala Diplomata SE 4.1 1988: o 250 com carburador de corpo duplo, sedã de luxo bem abafado.
CARS["opalao_diplomata"] = like("opalao_4100",
    variants={"original": {"straight": 3.4, "muffler": (0.07, 0.09, 0.11, 0.13, 0.15), "muffler_beta": -0.31}})
# Puma GTB 1978: o 250-S (comando mais bravo, DFV 446 de corpo duplo) num cupê mais curto, com
# escape esportivo de saída dupla.
CARS["pumao_gtb"] = like("opalao_4100",
    variants={"original": {"straight": 2.8, "muffler": (0.07, 0.09, 0.11), "muffler_beta": -0.24}})
# Santa Matilde SM 4.1 1978: a mesma mecânica do 250-S num cupê de fibra ainda mais curto.
CARS["santa_matildona"] = like("pumao_gtb",
    variants={"original": {"straight": 2.7}})

# ------------------------------------------------- os 6 carros que ainda não tinham som (2026-12-19)
# Voyage GL 1987: AP 1.6 de carburador num sedã 2 portas (cano um pouco mais longo que o do Gol).
CARS["voyageira_gl"] = like("golzera_quadrado_ap",
    variants={"original": {"straight": 2.7}})
# Gol G4 2006: AP 1.8 flex com injeção multiponto (dutos longos) e catalisador, escape de fábrica
# mais abafado que o do GTS.
CARS["golzera_g4"] = like("golzera_quadrado_ap",
    intake={1: 0.36, 2: 0.36, 3: 0.36, 4: 0.36},
    variants={"original": {"straight": 2.6, "muffler": (0.055, 0.075, 0.095, 0.115), "muffler_beta": -0.30}})
# BMW S58 3.0 biturbo (M3 G80): seis em linha, ordem 1-5-3-6-2-4 a cada 120°. Coletor curto de
# aço com duas turbinas (cilindros 1-3 numa, 4-6 na outra), que abafam os pulsos; escape de válvula
# esportivo de fábrica com quatro ponteiras. No esportivo, downpipes diretos e abafador reto.
CARS["beeme_m_tres"] = {
    "firing": [(1, 0.0), (5, 1 / 6), (3, 2 / 6), (6, 3 / 6), (2, 4 / 6), (4, 5 / 6)],
    "exhaust": {1: 0.26, 2: 0.22, 3: 0.20, 4: 0.26, 5: 0.22, 6: 0.20},
    "extractor": {1: 0.08, 2: 0.08, 3: 0.08, 4: 0.08, 5: 0.08, 6: 0.08},
    "intake": {1: 0.28, 2: 0.26, 3: 0.24, 4: 0.24, 5: 0.26, 6: 0.28},
    "vibration": (0.04, 0.05),
    "variants": {
        "original": {"straight": 3.4, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.27},
        "esportivo": {"straight": 3.0, "muffler": (0.05, 0.07), "muffler_beta": -0.06,
                      "exhaust": {n: 0.50 for n in range(1, 7)}},
    },
}
# Audi 2.5 TFSI de cinco cilindros (RS3 8Y): o mesmo "warble" 1-2-4-5-3 do RS2, coletor curto na
# turbina, hatch de escape mais curto e de válvula esportiva (o RS3 é famoso pelo ronco).
CARS["audizao_rs_tres"] = like("audizao_rs_dois",
    variants={"original": {"straight": 3.0, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.27},
              "esportivo": {"straight": 2.7}})
# Porsche 3.7 boxer biturbo (911 Turbo 992): seis opostos, ordem 1-6-2-4-3-5 a cada 120°, bancada
# 1-2-3 numa turbina e 4-5-6 na outra, motor atrás com escape curtíssimo até o silencioso traseiro.
CARS["porschao_nove_onze_turbo"] = {
    "firing": [(1, 0.0), (6, 1 / 6), (2, 2 / 6), (4, 3 / 6), (3, 4 / 6), (5, 5 / 6)],
    "exhaust": {1: 0.30, 2: 0.24, 3: 0.18, 4: 0.30, 5: 0.24, 6: 0.18},
    "extractor": {1: 0.08, 2: 0.08, 3: 0.08, 4: 0.08, 5: 0.08, 6: 0.08},
    "intake": {1: 0.30, 2: 0.30, 3: 0.30, 4: 0.30, 5: 0.30, 6: 0.30},
    "vibration": (0.05, 0.06),
    "variants": {
        "original": {"straight": 1.4, "muffler": (0.05, 0.07, 0.09, 0.11), "muffler_beta": -0.28},
        "esportivo": {"straight": 1.2, "muffler": (0.05, 0.065), "muffler_beta": -0.06,
                      "exhaust": {n: 0.46 for n in range(1, 7)}},
    },
}
# Nissan VR38DETT 3.8 V6 biturbo (GT-R R35): V a 60°, ordem 1-2-3-4-5-6 a cada 120°, ímpares numa
# bancada e pares na outra, uma turbina por bancada colada no coletor; escape de titânio longo até
# o silencioso traseiro.
CARS["godzilla_gt_erre"] = {
    "firing": [(1, 0.0), (2, 1 / 6), (3, 2 / 6), (4, 3 / 6), (5, 4 / 6), (6, 5 / 6)],
    "exhaust": {1: 0.26, 3: 0.22, 5: 0.18, 2: 0.26, 4: 0.22, 6: 0.18},
    "extractor": {1: 0.10, 3: 0.10, 5: 0.10, 2: 0.14, 4: 0.14, 6: 0.14},
    "intake": {1: 0.30, 2: 0.30, 3: 0.28, 4: 0.28, 5: 0.30, 6: 0.30},
    "vibration": (0.05, 0.06),
    "variants": {
        "original": {"straight": 3.4, "muffler": (0.06, 0.08, 0.10, 0.12), "muffler_beta": -0.28},
        "esportivo": {"straight": 3.0, "muffler": (0.05, 0.07), "muffler_beta": -0.06,
                      "exhaust": {n: 0.50 for n in range(1, 7)}},
    },
}

def config(car_id, variant, load, high_cam=False):
    """Config de uma variante. Com high_cam, aplica o "high_cam" do carro (comando de alta, VTEC)."""
    car = CARS[car_id]
    v = car["variants"][variant]
    cam = car["high_cam"] if high_cam else {}
    exhaust = v.get("exhaust", car["exhaust"])
    extractor = v.get("extractor", car["extractor"])
    ign = (cam.get("ignition_factor", 5.0) if load else 1.1)
    piston = 2.4 if load else 2.0
    ex_closed = 0.70
    cyls = []
    for n, offset in car["firing"]:
        cyls.append(f"""(crank_offset:{offset},
 exhaust_waveguide:{wg(exhaust[n] / C, ex_closed, 0.06)},
 intake_waveguide:{wg(car["intake"][n] / C, 1.0, -0.55)},
 extractor_waveguide:{wg(extractor[n] / C, 0.0, -0.02)},
 intake_open_refl:0.0, intake_closed_refl:1.0,
 exhaust_open_refl:0.0, exhaust_closed_refl:{ex_closed},
 piston_motion_factor:{piston}, ignition_factor:{ign}, ignition_time:{0.11 if load else 0.08},),""")
    mufflers = "".join(wg(d / C, 0.0, v["muffler_beta"]) + "," for d in v["muffler"])
    vib_load, vib_coast = car["vibration"]
    return f"""(
 rpm:1000.0,
 intake_volume:{cam.get("intake_volume", 0.30) if load else 0.40},
 exhaust_volume:{0.62 if load else 0.50},
 engine_vibrations_volume:{vib_load if load else vib_coast},
 cylinders:[{''.join(cyls)}],
 intake_noise_factor:{cam.get("intake_noise_factor", 0.22) if load else 0.12},
 intake_noise_lp:(delay:0.00009,),
 engine_vibration_filter:(delay:0.008,),
 muffler:(straight_pipe:{wg(v["straight"] / C, 0.06, 0.002)}, muffler_elements:[{mufflers}],),
 intake_valve_shift:{cam.get("intake_valve_shift", -0.04)},
 exhaust_valve_shift:{cam.get("exhaust_valve_shift", -0.004)},
 crankshaft_fluctuation:{0.22 if load else 0.30},
 crankshaft_fluctuation_lp:(delay:0.0175,),
)"""


if __name__ == "__main__":
    out = sys.argv[1]
    for car_id in sys.argv[2:] or list(CARS):
        for variant in CARS[car_id]["variants"]:
            for load in (True, False):
                tag = 'carga' if load else 'solto'
                with open(f"{out}/{car_id}_{variant}_{tag}.esc", "w") as f:
                    f.write(config(car_id, variant, load))
                # Comando de alta (VTEC): as faixas a partir de from_band usam outra config, que o
                # make_loops.py procura antes da comum (<id>_<variante>_<carga|solto>_b<faixa>.esc).
                cam = CARS[car_id].get("high_cam")
                if cam:
                    for band in range(cam["from_band"], 3):
                        with open(f"{out}/{car_id}_{variant}_{tag}_b{band}.esc", "w") as f:
                            f.write(config(car_id, variant, load, high_cam=True))
