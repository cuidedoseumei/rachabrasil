"""Som dos vídeos. O motor usa os laços do jogo misturados com as contas de EngineSoundModel; a música é a do jogo;
papel, tapa, pneu e vento são ruído sintetizado aqui. Precisa só de numpy e ffmpeg."""
import json, math, os, subprocess, sys, wave, numpy as np
SR = 44100; BANDS = [1500., 3500., 7000.]
RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), '../../../../../Assets/_RachaBrasil/Resources/Audio'))
LIMITE = dict(fusqueta_1600=4800, chevettao_tubarao=6000, opalao_4100=4800, mavericao_v8=5200)

def laco(carro, nome):
    with wave.open(open(f'{RAIZ}/Motores/{carro}/original/{nome}.bytes', 'rb')) as w:
        return np.frombuffer(w.readframes(w.getnframes()), '<i2') / 32768.

def motor(carro, chaves):
    """chaves: (s, rpm, acelerador 0..1, volume 0..1); devolve o som do começo até a última chave."""
    k = np.array(chaves, float); n = int(k[-1, 0] * SR); t = np.arange(n) / SR
    rpm = np.interp(t, k[:, 0], k[:, 1]); pe = np.interp(t, k[:, 0], k[:, 2]); vol = np.interp(t, k[:, 0], k[:, 3])
    r = np.maximum(rpm, 540.)
    a = np.clip(np.log(r / 1500) / math.log(3500 / 1500), 0, 1) * np.pi / 2
    b = np.clip(np.log(r / 3500) / math.log(2), 0, 1) * np.pi / 2
    faixa = [np.cos(a), np.sin(a) * np.cos(b), np.sin(b)]
    giro = np.clip((r - 900) / (LIMITE[carro] - 900), 0, 1)
    geral = (.34 + .38 * pe + .28 * giro) * (.75 + .25 * pe) * vol
    y = np.zeros(n)
    for i in range(3):
        for tipo, g in (('carga', np.sin(pe * np.pi / 2)), ('solto', np.cos(pe * np.pi / 2))):
            L = laco(carro, f'b{i}_{tipo}'); ciclos = max(1, round(len(L) * BANDS[i] / (120 * SR)))
            pos = np.cumsum(r / (ciclos * 120 * SR / len(L))) % len(L)
            y += np.interp(pos, np.arange(len(L) + 1), np.append(L, L[0])) * faixa[i] * g
    return y * geral

def ruido(dur, lo, hi, semente=1):
    n = int(dur * SR); f = np.fft.rfft(np.random.default_rng(semente).normal(size=n)); q = np.fft.rfftfreq(n, 1 / SR)
    f *= 1 / (1 + (lo / np.maximum(q, 1)) ** 4) / (1 + (q / hi) ** 4); y = np.fft.irfft(f, n); return y / np.abs(y).max()
def env(n, ataque, queda): t = np.arange(n) / SR; return np.minimum(1, t / ataque) * np.exp(-t / queda)
def rasgo(d=.6):
    y = ruido(d, 1800, 9000, 3); t = np.arange(len(y)) / SR; graos = np.repeat(np.random.default_rng(5).random(int(d * 90) + 1) ** 2, SR // 90)[:len(y)]
    graos = np.pad(graos, (0, len(y) - len(graos))); return y * (.25 + graos) * np.sin(np.pi * np.clip(t / d, 0, 1)) ** .6
def vira(d=.35): y = ruido(d, 500, 5000, 7); return y * np.sin(np.pi * np.arange(len(y)) / len(y)) ** 2
def tapa(): y = ruido(.3, 90, 2600, 9); t = np.arange(len(y)) / SR; return y * env(len(y), .001, .03) + .9 * np.sin(2 * np.pi * 105 * t) * env(len(y), .002, .06)
def pneu(d):
    n = int(d * SR); t = np.arange(n) / SR; f = 820 + 60 * np.sin(2 * np.pi * 5.3 * t) + np.cumsum(np.random.default_rng(2).normal(size=n)) * .02; fase = 2 * np.pi * np.cumsum(f) / SR
    return (.6 * np.sin(fase) + .3 * np.sin(2.01 * fase) + .5 * ruido(d, 600, 2600, 4)) * env(n, .03, d * .45)
def bip(f=660, d=.12): t = np.arange(int(d * SR)) / SR; return np.sin(2 * np.pi * f * t) * env(len(t), .004, d * .5)
def musica(nome, dur, inicio=0):
    r = subprocess.run(['ffmpeg', '-v', 'error', '-ss', str(inicio), '-i', f'{RAIZ}/Musica/{nome}.ogg', '-t', str(dur), '-ac', '1', '-ar', str(SR), '-f', 'f32le', '-'], capture_output=True, check=True)
    return np.frombuffer(r.stdout, '<f4').astype(float)

class Mesa:
    def __init__(s, dur): s.y = np.zeros(int(dur * SR))
    def poe(s, som, t=0, g=1.):
        i = int(t * SR); n = min(len(som), len(s.y) - i)
        if n > 0: s.y[i:i + n] += som[:n] * g
        return s
    def fundo(s, nome, g, sobe=.4, desce=.5, ini=0, fim=None, inicio=0):
        fim = fim or len(s.y) / SR; m = musica(nome, fim - ini, inicio); t = np.arange(len(m)) / SR
        return s.poe(m * np.clip(t / sobe, 0, 1) * np.clip((len(m) / SR - t) / desce, 0, 1), ini, g)
    def grava(s, f, pico=.89):
        y = np.tanh(s.y * 1.15); y *= pico / np.abs(y).max(); n = int(.25 * SR); y[-n:] *= np.linspace(1, 0, n)
        with wave.open(f, 'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((y * 32767).astype('<i2').tobytes())

def do_roteiro(carro, chaves):
    return motor(carro, [(t, 900 + f * (LIMITE[carro] - 900), pe, vol) for t, f, pe, vol in chaves])

def video1(f, R):
    m = Mesa(R['dur'])
    m.poe(rasgo(1.0), .9, .55).poe(vira(.5), 1.85, .3).poe(vira(), 3.55, .5).poe(tapa(), 4.55, .9)
    for x in R['motores']: m.poe(do_roteiro(x['carro'], x['chaves']), x['t0'], 1.5)
    m.poe(pneu(.9), 9.5, .16)
    m.fundo('menu', .13, ini=0, fim=17.1, desce=.3).fundo('menu', .75, sobe=.1, desce=.6, ini=17, inicio=17)
    m.grava(f)

def video2(f, R):
    m = Mesa(R['dur'])
    for i in range(3): m.poe(tapa(), .05 + i * .15, .35)
    for c, a, r in zip(R['carros'], R['inicio'], R['revela']):
        m.poe(do_roteiro(c, R['palpite']), a, 1.6).poe(do_roteiro(c, R['resposta']), r, 1.4).poe(vira(), r, .35)
        for k in range(3): m.poe(bip(), a + 2.9 + k, .12)
        m.poe(bip(990, .3), r + .7, .16).poe(do_roteiro(c, [(0, .02, 0, 0), (.1, .6, 1, 1), (.5, .1, 0, .8), (.9, .02, 0, 0)]), R['fim'], .8)
    m.fundo('corrida_rapida', .2, ini=R['revela'][0], fim=R['fim'] + .1, desce=.2).fundo('corrida_rapida', .6, sobe=.2, desce=.6, ini=R['fim'], inicio=R['fim'] - R['revela'][0])
    m.grava(f)

if __name__ == '__main__':
    R = json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'roteiro.json')))
    video1(sys.argv[1] + '/v1.wav', R['v1']); video2(sys.argv[1] + '/v2.wav', R['v2'])
