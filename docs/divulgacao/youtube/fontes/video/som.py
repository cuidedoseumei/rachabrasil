"""Som do trailer e das vinhetas, só com áudio do jogo: música (Resources/Audio/Musica), laços de motor
(Resources/Audio/Motores) tocados no giro da puxada simulada e efeitos exportados por fontes/dados.
Uso: som.py <pasta de dados> <pasta de saída>. Precisa de numpy e ffmpeg."""
import sys, os, math, json, wave, subprocess, numpy as np
SR = 44100; DADOS, SAIDA = sys.argv[1:3]
RAIZ = os.path.abspath(os.path.join(os.path.dirname(__file__), '../../../../..')); AUD = RAIZ + '/Assets/_RachaBrasil/Resources/Audio'
M = 60 / 152 * 4; FAIXAS = [1500., 3500., 7000.]

def wav(p):
    w = wave.open(p); a = np.frombuffer(w.readframes(w.getnframes()), '<i2').astype(float) / 32768
    return a.reshape(-1, w.getnchannels()).mean(1), w.getframerate()
def efeito(nome):
    a, sr = wav(f'{DADOS}/{nome}.wav'); return a if sr == SR else np.interp(np.arange(int(len(a) * SR / sr)) * sr / SR, np.arange(len(a)), a)
def musica(nome):
    b = subprocess.run(['ffmpeg', '-loglevel', 'error', '-i', f'{AUD}/Musica/{nome}.ogg', '-f', 'f32le', '-ac', '2', '-ar', str(SR), '-'], capture_output=True, check=True).stdout
    return np.frombuffer(b, '<f4').reshape(-1, 2).astype(float)
class Mesa:
    def __init__(s, dur): s.y = np.zeros((int(dur * SR), 2))
    def poe(s, a, t, g=1., pan=0.):
        i = int(t * SR); 
        if a.ndim == 1: a = np.stack([a * math.cos((pan + 1) * math.pi / 4), a * math.sin((pan + 1) * math.pi / 4)], 1) * math.sqrt(2) * .8
        n = min(len(a), len(s.y) - i); s.y[i:i + n] += a[:n] * g
    def grava(s, nome, lufs=-14):
        p = f'{SAIDA}/{nome}.wav'; y = np.tanh(s.y * 1.1) / 1.1; w = wave.open(p + '.bruto', 'wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((np.clip(y, -1, 1) * 32700).astype('<i2').tobytes()); w.close()
        subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'wav', '-i', p + '.bruto', '-af', f'loudnorm=I={lufs}:TP=-1.2:LRA=11', '-ar', '48000', p], check=True); os.remove(p + '.bruto')
def laco(nome, dur):
    a = efeito(nome); return np.tile(a, int(dur * SR / len(a)) + 1)[:int(dur * SR)]
def envelope(a, *pts):
    t = np.arange(len(a)) / SR; e = np.interp(t, [p[0] for p in pts], [p[1] for p in pts]); return a * (e if a.ndim == 1 else e[:, None])
def motor(carro, rpm, thr, lenta, corte):
    """Mesma mistura do jogo (Tools/EngineAudio/render_run.py): 3 faixas afinadas pelo giro, carga e solto."""
    L, rec = {}, {}
    for b in range(3):
        for k in ('carga', 'solto'):
            a, sr = wav(f'{AUD}/Motores/{carro}/esportivo/b{b}_{k}.bytes'); cic = max(1, round(len(a) * FAIXAS[b] / (120 * sr))); L[b, k] = (a, sr); rec[b, k] = cic * 120 * sr / len(a)
    y = np.zeros(len(rpm)); fase = dict.fromkeys(L, 0.); carga = 0.; B = 128
    for i in range(0, len(rpm), B):
        n = min(B, len(rpm) - i); r = min(max(rpm[i], lenta * .6), corte * 1.1); th = thr[i]
        f = float(np.interp(math.log(r), np.log(FAIXAS), [0, 1, 2])); j = min(1, int(f)); v = [0, 0, 0]; v[j] = math.cos((f - j) * math.pi / 2); v[j + 1] = math.sin((f - j) * math.pi / 2)
        vol = (.34 + .38 * th + .28 * min(max((r - lenta) / (corte - lenta), 0), 1)) * (.75 + .25 * th); carga += max(-14 * B / SR, min(14 * B / SR, th - carga)); gan = {'carga': math.sin(carga * math.pi / 2), 'solto': math.cos(carga * math.pi / 2)}
        for (b, k), (a, sr) in L.items():
            passo = r / rec[b, k] * sr / SR; p = fase[b, k] + passo * np.arange(n); q = p.astype(int); fr = p - q; N = len(a)
            y[i:i + n] += (a[q % N] * (1 - fr) + a[(q + 1) % N] * fr) * v[b] * gan[k] * vol; fase[b, k] = (fase[b, k] + passo * n) % N
    return y / max(1e-9, np.sqrt(np.mean(y ** 2))) * .16

def trailer():
    c = json.load(open(f'{DADOS}/puxada.json')); m = Mesa(17 * M); mus = musica('menu')[:int(17 * M * SR)]
    P = 7.5 * M + 2.5 * M; CORTE = P + 1.5 * M; FIM = P + 4 * M  # verde, salto e logo
    m.poe(envelope(mus, (0, .75), (P - 2.5 * M, .75), (P - 2.4 * M, .42), (P, .42), (P + .1, .55), (FIM - .7, .5), (FIM, .95), (17 * M - .9, .9), (17 * M - .02, 0)), 0)
    m.poe(envelope(laco('laco_CrowdMurmur', 2 * M), (0, 0), (.5, 1), (2 * M - .3, 1), (2 * M, 0)), 0, .35)
    for i in range(6): m.poe(efeito('sfx_Shift'), 2 * M + i * M / 2, .4, -.3 + .12 * i)
    m.poe(efeito('sfx_UiConfirm'), 6 * M, .5)
    # burnout, alinhamento e luzes
    b0 = 7.5 * M; t = np.arange(int((P - b0) * SR)) / SR; giro = np.interp(t, [0, .2, 1.3, 1.6, 2.2, 2.6, 3.7, 3.95], [2600, 5200, 5600, 2200, 1300, 2100, 2250, 2300]) * (1 + .02 * np.sin(t * 47)); pe = np.interp(t, [0, 1.4, 1.6, 2.3, 2.6, 4], [1, 1, 0, 0, .6, .9])
    m.poe(motor('opalao_4100', giro, pe, 850, 6400), b0, .95, -.1); m.poe(envelope(laco('laco_TireScreech', 1.6), (0, 0), (.1, 1), (1.3, 1), (1.6, 0)), b0 + .05, .42, -.2)
    m.poe(motor('mavericao_v8', giro[int(1.58 * SR):] * 1.03, pe[int(1.58 * SR):], 850, 6800), b0 + 1.58, .45, .45)
    m.poe(efeito('sfx_TreeStage'), b0 + M + .35, .6, .3)
    for i in range(3): m.poe(efeito('sfx_TreeAmber'), P - 1.5 + .5 * i, .9, .2)
    m.poe(efeito('sfx_TreeGreen'), P, .95, .2); m.poe(efeito('sfx_Launch'), P + .02, .8)
    # puxada: o giro vem do simulador, com o salto e a câmera lenta da cena
    CH = 7.36; UC = 2.52 + .25 / .42; t = np.arange(int(4 * M * SR)) / SR; u = t - 1.5 * M; r = CH - 2.77 + u; sim = np.where(u < 0, t, np.where(u < 2.52, r, np.where(u < UC, CH - .25 + (u - 2.52) * .42, CH + (u - UC) * .06)))
    for nome, pasta, corte, g, pan in (('opalao', 'opalao_4100', 6400, 1., -.2), ('mavericao', 'mavericao_v8', 6800, .6, .4)):
        q = c[nome]; T = [l[0] for l in q['t']]; rp = np.interp(sim, T, [l[3] for l in q['t']]); mar = [l[4] for l in q['t']]; pe = np.ones(len(t)); trocas = [T[i] for i in range(1, len(T)) if mar[i] != mar[i - 1]]
        for k in trocas:
            pe[(sim > k - .06) & (sim < k + .05)] = 0; onde = np.argmax(sim >= k) / SR
            if abs(sim[int(onde * SR)] - k) < .03: m.poe(efeito('sfx_Shift'), P + onde, .5 * g, pan); m.poe(efeito('sfx_BlowOff'), P + onde + .03, .5 * g, pan)
        m.poe(envelope(motor(pasta, rp, pe, 850, corte), (0, 1), (1.5 * M + 2.45, 1), (1.5 * M + 2.8, .35), (4 * M - .1, .3), (4 * M, 0)), P, g, pan)
    m.poe(envelope(laco('laco_TurboWhistle', 4 * M), (0, .1), (1.5, .8), (1.5 * M + 2.4, 1), (1.5 * M + 2.8, .1), (4 * M, 0)), P, .22, -.1); m.poe(envelope(laco('laco_TireScreech', 1.5), (0, .9), (.8, .5), (1.5, 0)), P, .3, -.2)
    m.poe(envelope(laco('laco_CrowdCheer', 4 * M + 2), (0, .25), (1.5 * M, .5), (1.5 * M + 3.6, 1), (4 * M, .8), (4 * M + 2, 0)), P, .5)
    chega = CORTE + UC; m.poe(efeito('sfx_FinishLine'), chega, .7); m.poe(efeito('sfx_Launch'), FIM, .5); m.grava('trailer', -15.5)
def abertura():
    m = Mesa(4)
    for i in range(9): m.poe(efeito('sfx_UiToggle'), .2 + .12 * i, .5, -.8 + .2 * i)
    m.poe(envelope(laco('laco_CrowdMurmur', 1.7), (0, 0), (1, .6), (1.7, 0)), 0, .4)
    t = np.arange(int(1.5 * SR)) / SR; m.poe(envelope(motor('opalao_4100', np.interp(t, [0, .35, .62, 1.5], [1200, 1500, 5400, 1300]), np.interp(t, [0, .35, .4, .62, .7], [.3, .3, 1, 1, 0]), 850, 6400), (0, 0), (.15, 1), (1, .8), (1.5, 0)), .95, 1.)
    a = int(10 * M * SR); mus = musica('menu')[a:a + int(2.45 * SR)]; m.poe(envelope(mus, (0, 1), (1.8, .9), (2.43, 0)), 1.55, 1.); m.poe(efeito('sfx_Launch'), 1.53, .8); m.grava('abertura')
def encerramento():
    m = Mesa(5); a = int(10 * M * SR); mus = musica('menu')[a:a + 5 * SR]; m.poe(envelope(mus, (0, .9), (3.6, .8), (4.95, 0)), 0); m.poe(efeito('sfx_UiConfirm'), .15, .4)
    t = np.arange(int(4.6 * SR)) / SR; m.poe(envelope(motor('fusqueta_1600', np.interp(t, [0, 1.6, 1.8, 4.6], [2200, 3900, 2600, 3900]), np.ones(len(t)), 850, 4800), (0, 0), (2.2, 1), (4.6, 0)), .2, .45); m.grava('encerramento')
os.makedirs(SAIDA, exist_ok=True); trailer(); abertura(); encerramento()
