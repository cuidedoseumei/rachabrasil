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
}


def config(car_id, variant, load):
    car = CARS[car_id]
    v = car["variants"][variant]
    exhaust = v.get("exhaust", car["exhaust"])
    extractor = v.get("extractor", car["extractor"])
    ign = 5.0 if load else 1.1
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
 intake_volume:{0.30 if load else 0.40},
 exhaust_volume:{0.62 if load else 0.50},
 engine_vibrations_volume:{vib_load if load else vib_coast},
 cylinders:[{''.join(cyls)}],
 intake_noise_factor:{0.22 if load else 0.12},
 intake_noise_lp:(delay:0.00009,),
 engine_vibration_filter:(delay:0.008,),
 muffler:(straight_pipe:{wg(v["straight"] / C, 0.06, 0.002)}, muffler_elements:[{mufflers}],),
 intake_valve_shift:-0.04,
 exhaust_valve_shift:-0.004,
 crankshaft_fluctuation:{0.22 if load else 0.30},
 crankshaft_fluctuation_lp:(delay:0.0175,),
)"""


if __name__ == "__main__":
    out = sys.argv[1]
    for car_id in sys.argv[2:] or list(CARS):
        for variant in CARS[car_id]["variants"]:
            for load in (True, False):
                with open(f"{out}/{car_id}_{variant}_{'carga' if load else 'solto'}.esc", "w") as f:
                    f.write(config(car_id, variant, load))
