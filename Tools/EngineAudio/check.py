import sys, numpy as np, soundfile as sf, librosa
for d in sys.argv[1:]:
    for name in ["b0_carga","b0_solto","b1_carga","b1_solto","b2_carga","b2_solto"]:
        y, sr = sf.read(f"{d}/{name}.wav")
        seam = abs(y[0]-y[-1]); step = np.median(np.abs(np.diff(y)))
        cent = librosa.feature.spectral_centroid(y=np.tile(y,3), sr=sr).mean()
        spec = np.abs(np.fft.rfft(np.tile(y,4))); f = np.fft.rfftfreq(len(y)*4, 1/sr)
        top = f[np.argsort(spec[(f>20)&(f<2000)])[-3:][::-1] + np.argmax(f>20)]
        print(f"{d.split('/')[-1]:14s} {name:9s} dur={len(y)/sr:.3f}s rms={np.sqrt(np.mean(y**2)):.3f} peak={np.max(np.abs(y)):.2f} seam/step={seam/max(step,1e-9):.1f} centroid={cent:6.0f}Hz picos={np.round(top).astype(int)}")
