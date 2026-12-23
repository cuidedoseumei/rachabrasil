"""Trilha dos Reels com o som do próprio jogo: laços dos motores, tocados no giro que o simulador
gravou, e as músicas originais. Uso: python3 som.py <r1|r2|r3|r4> <saida.wav>"""
import io, json, math, os, sys
import numpy as np, soundfile as sf
SR = 44100
AQUI = os.path.dirname(os.path.abspath(__file__))
AUDIO = os.path.join(AQUI, '../../../../Assets/_RachaBrasil/Resources/Audio')
BANDAS = [1500., 3500., 7000.]
RNG = np.random.default_rng(11)

def giro_do_laco(n, sr, banda):
    """Mesma conta de RecordedEngineSound.LoopRpm: o laço guarda um número inteiro de ciclos de 2 voltas."""
    ciclos = max(1, round(banda / 120. * n / sr))
    return ciclos * 120. * sr / n

def motor(carro, rpm, pedal, corte, marcha_lenta=900.):
    """rpm e pedal por amostra. Mistura as 3 faixas e carga/solto como o GameAudio."""
    n = len(rpm); y = np.zeros(n); rpm = np.clip(rpm, marcha_lenta * .6, corte * 1.1)
    carga = np.zeros(n); g = 0.; k = 1 - math.exp(-14 / SR * 64)
    for i in range(0, n, 64): g += (pedal[i] - g) * k; carga[i:i + 64] = g
    pos = np.clip(np.interp(np.log(rpm), np.log(BANDAS), [0, 1, 2]), 0, 2)
    revs = np.clip((rpm - marcha_lenta) / (corte - marcha_lenta), 0, 1)
    vol = (.34 + .38 * pedal + .28 * revs) * (.75 + .25 * pedal)
    for b in range(3):
        d = np.clip(1 - np.abs(pos - b), 0, 1); peso = np.sin(d * math.pi / 2)
        for tipo, gan in (('carga', np.sin(carga * math.pi / 2)), ('solto', np.cos(carga * math.pi / 2))):
            laco, sr = sf.read(io.BytesIO(open(f'{AUDIO}/Motores/{carro}/original/b{b}_{tipo}.bytes', 'rb').read()))
            fase = np.cumsum(rpm / giro_do_laco(len(laco), sr, BANDAS[b]) * sr / SR) % len(laco)
            i = fase.astype(int); f = fase - i
            y += (laco[i] * (1 - f) + laco[(i + 1) % len(laco)] * f) * peso * gan
    y *= vol; return y / max(1e-9, np.sqrt(np.mean(y ** 2))) * .12

def musica(nome, dur, vol, ini=0.):
    x, sr = sf.read(f'{AUDIO}/Musica/{nome}.ogg'); x = x if x.ndim == 2 else np.stack([x, x], 1)
    n = int(dur * SR); t = ((np.arange(n) / SR + ini) * sr) % (len(x) - 1); i = t.astype(int); f = (t - i)[:, None]
    y = x[i] * (1 - f) + x[i + 1] * f; return y / np.sqrt(np.mean(y ** 2)) * vol

def curva(n, *pontos): t, v = zip(*pontos); return np.interp(np.arange(n) / SR, t, v)
def esterio(x, pan=0.):
    a = (np.clip(pan, -1, 1) + 1) * math.pi / 4; return np.stack([x * np.cos(a), x * np.sin(a)], 1) * 1.2
def ruido(n, baixo, alto):
    f = np.fft.rfftfreq(n, 1 / SR); s = np.fft.rfft(RNG.standard_normal(n)); s[(f < baixo) | (f > alto)] = 0
    y = np.fft.irfft(s, n); return y / np.sqrt(np.mean(y ** 2))
def batida(n, t, vol=.5):
    """Pancada grave que acompanha o letreiro."""
    y = np.zeros(n); m = int(.35 * SR); i = int(t * SR); q = np.arange(m) / SR
    s = np.sin(2 * math.pi * (55 * q + 30 * (1 - np.exp(-q * 26)) / 26 * 4)) * np.exp(-q * 13) + ruido(m, 200, 2500) * .15 * np.exp(-q * 60)
    m = min(m, n - i); y[i:i + m] = s[:m] * vol; return y
def turma(n, vol):
    """Burburinho: ruído na faixa da voz, com volume irregular."""
    v = np.interp(np.arange(n) / SR, np.arange(0, n / SR + 1, .12), .6 + .4 * RNG.random(len(np.arange(0, n / SR + 1, .12)))); return ruido(n, 250, 1400) * v * vol
def passa(carro, dur, em, corte, rpm, vel=16., largura=5., vol=1.):
    """Carro que cruza o quadro no instante `em`: volume pela distância, lado e efeito Doppler."""
    n = int(dur * SR); t = np.arange(n) / SR; x = (t - em) * vel; d = np.sqrt(x ** 2 + largura ** 2); vr = vel * x / d
    y = motor(carro, np.full(n, rpm) * (340 / (340 + vr)), np.full(n, .8), corte); return esterio(y * (largura / d) ** 1.4 * vol, np.clip(x / 9, -.9, .9))

def r1():
    D = 16; n = D * SR; y = musica('menu', D, .055) * curva(n, (0, 0), (.6, 1), (13, 1), (15.2, .8), (16, 0))[:, None]
    y += esterio(turma(n, .012)) * curva(n, (0, 1), (13, 1), (14, .3), (16, 0))[:, None]
    y += passa('golzera_quadrado_ap', D, 2.4, 6500, 2300, 5.2, 3, .9) * curva(n, (0, 1), (4.1, 1), (4.3, 0))[:, None]
    rpm = curva(n, (0, 900), (8.3, 2400), (9.6, 1700), (11.1, 900), (12.2, 900), (12.45, 3600), (12.8, 1500), (13.05, 3900), (13.5, 1200), (14, 900))
    ped = curva(n, (0, 0), (8.3, .5), (9.6, .1), (11, 0), (12.2, 0), (12.25, 1), (12.45, 1), (12.5, 0), (12.8, 0), (12.85, 1), (13.05, 1), (13.1, 0))
    y += esterio(motor('fusqueta_1600', rpm, ped, 4800) * curva(n, (0, 0), (8.2, 0), (8.5, .4), (10.8, 1), (13.4, 1), (14.5, .35), (16, 0)))
    for t in (.35, 1.5, 4.4, 5.3, 8.8, 13): y += esterio(batida(n, t, .35))
    return y

def r2():
    D, V = 24, 4.25; n = D * SR; t = np.arange(n) / SR; cortes = [V + c for c in (4.6, 7.4, 10.4, 12.2)]
    y = musica('pista_reta011', D, .035) * curva(n, (0, 0), (.4, 1), (21, 1), (21.4, 1.4), (23.2, 1.2), (24, 0))[:, None]
    for carro, planos in (('fusqueta_1600', (.8, 1, .22, 1)), ('chevettao_tubarao', (.7, .2, 1, .15))):
        d = json.load(open(f'{AQUI}/arte/telemetria/{carro}.json')); q = np.array(d['q']); l = t - V; T = q[:, 0]; fim = T[np.argmax(q[:, 1] >= 201)]
        antes = np.interp(t, [0, 2.2, 2.6, 2.75, 3.0, 3.3, 3.45, 3.7, V - .3, V], [1500, 900, 900, d['largada'], 1500, 1100, d['largada'], 2000, d['largada'], d['largada']])
        rpm = np.where(l < 0, antes, np.interp(l, T, q[:, 3])); ped = np.where(l < 0, np.interp(t, [0, 2.6, 2.61, 2.75, 2.8, 3.3, 3.31, 3.45, 3.5, V - .5, V - .4], [.2, 0, 1, 1, 0, 0, 1, 1, 0, 0, 1]), np.where(l > fim, 0, np.interp(l, T, q[:, 5])))
        x = np.where(l < 0, -2, np.interp(l, T, q[:, 1])) - 200.6; dist = np.sqrt(x ** 2 + 25)
        ganho = np.interp(t, [0, V, cortes[0] - .03, cortes[0] + .03, cortes[1] - .03, cortes[1] + .03, cortes[2] - .03, cortes[2] + .03], [planos[0], planos[0], planos[0], planos[1], planos[1], planos[2], planos[2], planos[3]])
        chegada = t > cortes[3]; ganho = np.where(chegada, (5 / dist) ** .9 * 1.15, ganho); v = np.interp(l, T, q[:, 2])
        rpm = np.where(chegada, rpm * 340 / (340 + v * x / dist), rpm)
        y += esterio(motor(carro, rpm, ped, d['corte']) * ganho * curva(n, (0, 0), (.3, 1), (20, 1), (22, .3), (24, 0)) * .85, np.where(chegada, np.clip(x / 12, -.8, .8), 0))
    y += esterio(ruido(n, 900, 3800) * .035 * np.interp(t, [0, V, V + .05, V + 1.1, V + 1.9], [0, 0, 1, .7, 0]))  # pneu na largada
    y += esterio(turma(n, .02) * np.interp(t, [0, 3, V, V + 2, 16, 17.8, 20, 21.5], [.5, .6, 1.4, .2, .3, 2.2, 1, 0]))
    for a in (.3, .9, 3.1, V, 17.72, 21): y += esterio(batida(n, a, .4))
    return y

def r3():
    D = 21; n = D * SR; y = musica('corrida_rapida', D, .07) * curva(n, (0, 0), (.2, 1), (18.5, 1), (20.2, .8), (21, 0))[:, None]
    fila = [('fusqueta_1600', 4800, 2900), ('uninho_bota', 6500, 4300), ('opalao_4100', 5000, 2900), ('golzera_quadrado_ap', 6500, 4200), ('chevettao_tubarao', 6000, 3900), ('monzao_sr', 6300, 4100), ('brasilinha_1600', 4800, 3100), ('omegao_cd', 6000, 3300)]
    for i, (c, corte, rpm) in enumerate(fila):
        a = int((2 + i * 1.75) * SR); m = int(1.75 * SR); p = np.arange(m) / m; u = 2 * p - 1
        x = 7 * u ** 5 + 1.1 * u; g = motor(c, rpm * (.72 + .5 * np.abs(u) ** 2), np.clip(np.abs(u) * 1.4, .3, 1), corte)
        y[a:a + m] += esterio(g * (3.4 / np.sqrt(x ** 2 + 3.4 ** 2)) ** .8 * np.clip(np.minimum(p, 1 - p) * 18, 0, 1) * .8, np.clip(x / 7, -.8, .8)); y += esterio(batida(n, 2 + i * 1.75 + .78, .4))
    for a in (.25, 16.15, 18.5): y += esterio(batida(n, a, .45))
    return y

def r4():
    D, C = 18, 10.4; n = D * SR; t = np.arange(n) / SR; y = musica('carreira', D, .055) * curva(n, (0, 0), (.4, 1), (10.2, 1), (10.4, .6), (15, 1), (17.2, .8), (18, 0))[:, None]
    for a in np.concatenate([np.arange(.5, 2.2, .085), np.arange(2.2, 6.2, .11)]):  # um toque por linha de pixel
        m = int(.03 * SR); i = int(a * SR); q = np.arange(m) / SR; f = 700 + 90 * ((a - .5) * 1.6); y[i:i + m] += (np.sign(np.sin(2 * math.pi * f * q)) * np.exp(-q * 160) * .035)[:, None]
    for a in (6.88, 7.38): y += esterio(batida(n, a, .8))
    rpm = np.interp(t, [0, C, C + .3, C + .9, C + 1.6, C + 3, C + 3.12, C + 5, C + 7.6], [900, 900, 3200, 3600, 4300, 4900, 3000, 4500, 4700]); ped = np.interp(t, [0, C, C + .1, C + 3, C + 3.03, C + 3.1, C + 3.14], [0, 0, 1, 1, 0, 0, 1])
    y += esterio(motor('opalao_4100', rpm, ped, 5000) * curva(n, (0, 0), (C - .02, 0), (C + .05, 1), (14.6, 1), (16, .35), (18, 0)))
    y += esterio(ruido(n, 900, 3800) * .05 * np.interp(t, [C + .85, C + .92, C + 2, C + 2.7], [0, 1, .7, 0])); y += esterio(turma(n, .02) * np.interp(t, [C - .05, C, 15, 16], [0, 1, 1, 0]))
    for a in (.2, .8, 2.6, C, 15): y += esterio(batida(n, a, .4))
    return y

if __name__ == '__main__':
    y = {'r1': r1, 'r2': r2, 'r3': r3, 'r4': r4}[sys.argv[1]]()
    y = np.tanh(y * 1.5) / 1.15; y *= .84 / np.max(np.abs(y)); sf.write(sys.argv[2], y.astype(np.float32), SR, subtype='PCM_16')
    print(sys.argv[1], f'{len(y) / SR:.1f} s, média {20 * math.log10(np.sqrt(np.mean(y ** 2))):.1f} dB')
