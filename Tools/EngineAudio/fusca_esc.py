"""Gera configs .esc (RON) do enginesound para um boxer VW 1600 a ar (Fusca 1974)."""
import sys

def wg(delay, alpha, beta):
    return f"(chamber0:(samples:(delay:{delay},),),chamber1:(samples:(delay:{delay},),),alpha:{alpha},beta:{beta},)"

def config(variant, load):
    c = 343.0  # velocidade do som, m/s (delays em segundos = comprimento / c)
    # ordem de ignição 1-4-3-2, intervalos iguais de 180° (um quarto do ciclo de 720°)
    offsets = {1: 0.0, 4: 0.25, 3: 0.5, 2: 0.75}
    # cilindros 1 e 2 atrás, 3 e 4 na frente: os da frente têm tubo de escape mais comprido até o silencioso
    ex_len = {1: 0.34, 2: 0.36, 3: 0.62, 4: 0.60}
    xt_len = {1: 0.30, 2: 0.32, 3: 0.48, 4: 0.46}
    in_len = {1: 0.46, 2: 0.46, 3: 0.44, 4: 0.44}  # carburador único no meio, coletor comprido
    ign = 5.0 if load else 1.1
    piston = 2.4 if load else 2.0
    sport = variant == "esportivo"
    ex_closed = 0.70
    cyls = []
    for n in (1, 4, 3, 2):
        cyls.append(f"""(crank_offset:{offsets[n]},
 exhaust_waveguide:{wg(ex_len[n]/c, ex_closed, 0.06)},
 intake_waveguide:{wg(in_len[n]/c, 1.0, -0.55)},
 extractor_waveguide:{wg(xt_len[n]/c, 0.0, -0.02)},
 intake_open_refl:0.0, intake_closed_refl:1.0,
 exhaust_open_refl:0.0, exhaust_closed_refl:{ex_closed},
 piston_motion_factor:{piston}, ignition_factor:{ign}, ignition_time:{0.11 if load else 0.08},),""")
    # silencioso de caixa atrás do motor; no esportivo, ponteira reta e menos abafamento
    straight = (0.55 if sport else 1.25) / c
    muffler_beta = -0.06 if sport else -0.28
    mufflers = "".join(wg(d / c, 0.0, muffler_beta) + "," for d in ((0.05, 0.065, 0.075, 0.09) if not sport else (0.04, 0.05)))
    return f"""(
 rpm:1000.0,
 intake_volume:{0.30 if load else 0.40},
 exhaust_volume:{0.62 if load else 0.50},
 engine_vibrations_volume:{0.10 if load else 0.12},
 cylinders:[{''.join(cyls)}],
 intake_noise_factor:{0.22 if load else 0.12},
 intake_noise_lp:(delay:0.00009,),
 engine_vibration_filter:(delay:0.008,),
 muffler:(straight_pipe:{wg(straight, 0.06, 0.002)}, muffler_elements:[{mufflers}],),
 intake_valve_shift:-0.04,
 exhaust_valve_shift:-0.004,
 crankshaft_fluctuation:{0.22 if load else 0.30},
 crankshaft_fluctuation_lp:(delay:0.0175,),
)"""

if __name__ == "__main__":
    out = sys.argv[1]
    for variant in ("original", "esportivo"):
        for load in (True, False):
            with open(f"{out}/fusca_{variant}_{'carga' if load else 'solto'}.esc", "w") as f:
                f.write(config(variant, load))
