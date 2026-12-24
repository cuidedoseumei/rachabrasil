using System.Collections.Generic;
using RachaBrasil.Audio;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using RachaBrasil.Work;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Qual "cenário de som" está tocando.</summary>
    public enum AudioScene
    {
        Silent = 0,
        /// <summary>Menus: som ambiente de oficina.</summary>
        Menu = 1,
        /// <summary>Corrida: pista, motores, pneus e vento.</summary>
        Race = 2
    }

    /// <summary>
    /// Todo o som do jogo. Quase tudo é sintetizado por código pelo <see cref="SoundSynth"/> na
    /// primeira vez em que é pedido e fica guardado. A exceção são os motores que já têm laços
    /// gerados para o carro (ver <see cref="RecordedEngineSound"/>), lidos de Resources.
    ///
    /// O motor de cada carro é feito de três laços (giro baixo, médio e alto) que se revezam e são
    /// afinados pela rotação de verdade — as contas estão em <see cref="EngineSoundModel"/>. Os
    /// efeitos soltos (pinheirinho, troca, cliques dos menus...) saem de um conjunto de fontes
    /// reaproveitadas.
    ///
    /// Volume: toda fonte multiplica o seu volume por <see cref="SfxGain"/> ou
    /// <see cref="AmbienceGain"/>. São os dois controles das Opções.
    /// </summary>
    [DefaultExecutionOrder(-40)]
    public sealed class GameAudio : MonoBehaviour
    {
        /// <summary>Volume dos efeitos (motor, pneus, pinheirinho, menus), 0..1.</summary>
        public static float SfxGain = 1f;
        /// <summary>Volume do som ambiente (oficina, pista), 0..1.</summary>
        public static float AmbienceGain = 1f;

        [Header("Motor")]
        [Range(0f, 1f)] public float engineVolume = 0.80f;
        [Range(0f, 1f)] public float opponentEngineVolume = 0.55f;
        [Range(0f, 1f)] public float limiterPopsVolume = 0.55f;
        [Range(0f, 1f)] public float turboVolume = 0.28f;
        [Tooltip("Blow-off soltando a pressão ao tirar o pé (relativo ao volume dos efeitos da corrida).")]
        [Range(0f, 1f)] public float blowOffVolume = 1f;
        [Tooltip("Flutter da turbina sem blow-off ao tirar o pé.")]
        [Range(0f, 1f)] public float flutterVolume = 1f;
        [Tooltip("Sopro do nitro entrando pela admissão, por baixo do motor (ver NitroSoundModel).")]
        [Range(0f, 1f)] public float nitroFlowVolume = 0.30f;
        [Tooltip("Estalo dos solenoides ao abrir e fechar o nitro.")]
        [Range(0f, 1f)] public float nitroSolenoidVolume = 0.55f;
        [Tooltip("Purga do nitro no alinhamento (a nuvem branca).")]
        [Range(0f, 1f)] public float nitroPurgeVolume = 0.65f;
        [Tooltip("Rapidez com que o sopro do nitro entra e corta (por segundo): alto = seco, sem estalo.")]
        public float nitroCutPerSec = 25f;
        [Tooltip("Rapidez com que o timbre passa de pé fora para pé embaixo (por segundo).")]
        public float loadFollowPerSec = 14f;

        [Header("Pneus e vento")]
        [Range(0f, 1f)] public float tireVolume = 0.50f;
        [Range(0f, 1f)] public float windVolume = 0.35f;

        [Header("Ambiente")]
        [Range(0f, 1f)] public float menuAmbienceVolume = 0.22f;
        [Range(0f, 1f)] public float trackAmbienceVolume = 0.18f;
        [Tooltip("Plateia da arrancada (conversa e torcida). Acompanha o ritual: ver CrowdSoundModel.")]
        [Range(0f, 1f)] public float crowdVolume = 0.42f;
        [Tooltip("Rapidez das passagens de volume (por segundo).")]
        public float fadePerSec = 3f;
        [Tooltip("Com o resultado na tela, os sons da pista baixam para esta fração.")]
        [Range(0f, 1f)] public float resultDuck = 0.45f;

        [Header("Efeitos")]
        [Range(0f, 1f)] public float uiVolume = 0.55f;
        [Range(0f, 1f)] public float raceEventVolume = 0.90f;
        [Tooltip("Sons do carro do adversário (troca, largada) em relação aos do jogador.")]
        [Range(0f, 1f)] public float opponentEventVolume = 0.40f;
        [Tooltip("Variação de afinação dos sons curtos e repetidos (0,08 = ±8%).")]
        [Range(0f, 0.2f)] public float pitchVariation = 0.08f;
        [Tooltip("Tempo entre a corrida acabar e tocar a vinheta de vitória ou derrota.")]
        public float resultStingDelay = 0.35f;

        [Header("Quebras")]
        [Tooltip("Som do instante da quebra (biela, junta, câmbio...).")]
        [Range(0f, 1f)] public float breakImpactVolume = 1f;
        [Tooltip("Barulho de aviso antes de quebrar (batida, detonação, câmbio uivando).")]
        [Range(0f, 1f)] public float symptomVolume = 0.55f;
        [Range(0f, 1f)] public float fireVolume = 0.6f;
        [Range(0f, 1f)] public float steamVolume = 0.45f;
        [Tooltip("Pedaços soltos batendo enquanto o carro quebrado ainda rola.")]
        [Range(0f, 1f)] public float rattleVolume = 0.5f;
        [Tooltip("\"Ôôô\" da plateia quando um carro quebra.")]
        [Range(0f, 1f)] public float crowdGaspVolume = 0.55f;
        [Tooltip("Tempo entre a quebra e a plateia reagir.")]
        public float crowdGaspDelay = 0.3f;

        private const int PoolSize = 8;
        private const int BandCount = 3;
        private const float MinRepeatSec = 0.04f;

        private struct Shot
        {
            public AudioSource source;
            public float volume;
        }

        private sealed class EngineVoice
        {
            public readonly AudioSource[] load = new AudioSource[BandCount];
            /// <summary>Laços de pé fora. Só o carro do jogador tem (o do adversário fica longe demais para notar).</summary>
            public AudioSource[] coast;
            public readonly float[] recordedRpm = new float[BandCount];
            public AudioSource pops;
            public AudioSource turbo;
            public AudioSource whoosh;
            public AudioSource tire;
            /// <summary>Sopro do nitro aberto (os dois carros: o nitro do adversário também se ouve).</summary>
            public AudioSource nitro;
            public float nitroLevel;
            public int cylinders;
            /// <summary>Carro com laços gerados (ou null: som sintetizado pelos cilindros).</summary>
            public string carId;
            public EngineSoundVariant variant;
            /// <summary>Identifica o som que está carregado; mudou, os laços são trocados.</summary>
            public string soundKey;
            public float load01;
        }

        /// <summary>
        /// O que um carro faz soar quando dá sinal de quebra e depois de quebrado: o aviso (batida,
        /// detonação...), o fogo, o vapor e as peças soltas. Ver <see cref="BreakdownEffects"/>.
        /// </summary>
        private sealed class WreckVoice
        {
            public AudioSource symptom;
            public AudioSource fire;
            public AudioSource steam;
            public AudioSource rattle;
            public SoundLoop symptomLoop = (SoundLoop)(-1);
            public bool broken;
            public BreakdownOutcome outcome;
            public float sinceBreakSec;
            /// <summary>Segundos desde que o carro quebrado parou; negativo enquanto rola.</summary>
            public float stoppedSec = -1f;
            public bool fireAnnounced;
        }

        /// <summary>Sons das quebras gerados nos menus, um por quadro, para a quebra não engasgar a corrida.</summary>
        private static readonly Sfx[] WarmSfx =
        {
            Sfx.CrowdGasp, Sfx.FireWhoosh, Sfx.RodThrough, Sfx.PistonHoled, Sfx.GasketBlown, Sfx.ValveDropped,
            Sfx.NitroExplosion, Sfx.GearboxGrenade, Sfx.AxleSnap, Sfx.TurboGrenade, Sfx.CrankSnap, Sfx.BlockCrack, Sfx.HeadCrack
        };

        private static readonly SoundLoop[] WarmLoops =
        {
            SoundLoop.FireCrackle, SoundLoop.SteamHiss, SoundLoop.BrokenRattle, SoundLoop.SymptomKnock, SoundLoop.SymptomPing,
            SoundLoop.SymptomGearWhine, SoundLoop.SymptomTurboScreech, SoundLoop.SymptomHiss
        };

        private readonly Dictionary<int, AudioClip> clips = new Dictionary<int, AudioClip>();
        private readonly Dictionary<string, AudioClip> engineClips = new Dictionary<string, AudioClip>();
        private readonly Dictionary<string, float> engineClipRpm = new Dictionary<string, float>();
        private readonly Dictionary<string, bool> hasRecorded = new Dictionary<string, bool>();
        private readonly Shot[] pool = new Shot[PoolSize];
        private readonly float[] lastPlayed = new float[System.Enum.GetValues(typeof(Sfx)).Length];
        private readonly EngineVoice[] voices = new EngineVoice[2];
        private readonly WreckVoice[] wrecks = new WreckVoice[2];
        private float gaspAt = -1f;
        private int warmIndex;

        /// <summary>Um som sendo sintetizado em segundo plano: quando fica pronto vira clipe (<see cref="AdoptSynth"/>).</summary>
        private sealed class SynthJob
        {
            public int key;
            public string name;
            public BackgroundJob<float[]> job;
        }

        private readonly List<SynthJob> synthJobs = new List<SynthJob>();
        private bool synthQueued;

        // Nitro de cada pista: aberto no quadro anterior (para o estalo ao abrir e fechar) e a purga.
        private readonly bool[] nitroOpen = new bool[2];
        private readonly bool[] nitroPurged = new bool[2];
        private readonly TurboSoundModel[] turboModels = new TurboSoundModel[2];
        private readonly bool[] turboPedalOn = new bool[2];
        private readonly float[] flutterHz = new float[2];
        private readonly Dictionary<string, AudioClip> turboClips = new Dictionary<string, AudioClip>();

        private GameObject host;
        private AudioSource menuAmbience;
        private AudioSource trackAmbience;
        private AudioSource crowdMurmur;
        private AudioSource crowdCheer;
        private CrowdMix crowd;
        private float crowdFinishSec = -1f;
        private AudioSource wind;
        private DragRaceManager manager;
        private AudioScene scene = AudioScene.Silent;
        private int nextShot;
        private float raceLevel;
        private bool carsSounding;
        private float menuLevel;
        private float trackLevel;
        private bool amber1;
        private bool amber2;
        private bool amber3;
        private float stingAt = -1f;
        private Sfx sting;
        private int clipBudget;

        // Dinamômetro: a voz do motor do jogador, tocada pela tela do dinamômetro.
        private bool dynoActive;
        private bool dynoSounding;
        private float dynoLevel;
        private float dynoRpm;
        private float dynoThrottle;
        private float dynoBoostBar;
        private bool dynoOnLimiter;
        private float dynoIdleRpm;
        private float dynoRevLimitRpm;
        private float dynoNitroCv;
        private float dynoNaReferenceCv = 100f;
        private float dynoNitro01;
        private bool dynoNitroOpen;
        private TurboSoundModel dynoTurbo;
        private bool dynoPedalOn;
        private float dynoFlutterHz;

        // =====================================================================
        //  MONTAGEM
        // =====================================================================

        private void Awake()
        {
            host = new GameObject("Som");
            host.transform.SetParent(transform, false);
            for (int i = 0; i < pool.Length; i++) pool[i].source = NewSource(false);
            for (int i = 0; i < lastPlayed.Length; i++) lastPlayed[i] = -1f;
            menuAmbience = NewSource(true);
            trackAmbience = NewSource(true);
            crowdMurmur = NewSource(true);
            crowdCheer = NewSource(true);
            wind = NewSource(true);
            for (int i = 0; i < wrecks.Length; i++)
            {
                wrecks[i] = new WreckVoice
                {
                    symptom = NewSource(true),
                    fire = NewSource(true),
                    steam = NewSource(true),
                    rattle = NewSource(true)
                };
            }
        }

        /// <summary>Liga o som à corrida (motores, pinheirinho, chegada...).</summary>
        public void Bind(DragRaceManager raceManager)
        {
            Unbind();
            manager = raceManager;
            if (manager == null) return;
            manager.RaceStarted += OnRaceStarted;
            manager.RaceEventRaised += OnRaceEvent;
            manager.RaceFinished += OnRaceFinished;
        }

        private void Unbind()
        {
            if (manager == null) return;
            manager.RaceStarted -= OnRaceStarted;
            manager.RaceEventRaised -= OnRaceEvent;
            manager.RaceFinished -= OnRaceFinished;
            manager = null;
        }

        private void OnDestroy()
        {
            Unbind();
            foreach (AudioClip clip in clips.Values) Destroy(clip);
            clips.Clear();
            foreach (AudioClip clip in engineClips.Values) Destroy(clip);
            engineClips.Clear();
        }

        private AudioSource NewSource(bool loop)
        {
            AudioSource source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.dopplerLevel = 0f;
            source.volume = 0f;
            return source;
        }

        /// <summary>Troca o cenário de som. As passagens são suaves.</summary>
        public void SetScene(AudioScene value)
        {
            scene = value;
        }

        // =====================================================================
        //  EFEITOS SOLTOS
        // =====================================================================

        public void Play(Sfx id)
        {
            Play(id, 1f, 0f);
        }

        /// <param name="volume">Volume relativo, 0..1.</param>
        /// <param name="pan">−1 = esquerda, +1 = direita.</param>
        public void Play(Sfx id, float volume, float pan = 0f)
        {
            int index = (int)id;
            float now = Time.unscaledTime;
            if (volume <= 0.001f || now - lastPlayed[index] < MinRepeatSec) return;
            lastPlayed[index] = now;

            bool ui = id <= Sfx.Cash;
            bool varied = id == Sfx.UiClick || id == Sfx.UiToggle || id == Sfx.TreeStage || id == Sfx.Shift || id == Sfx.BlowOff;
            PlayOnPool(GetClip(id), Mathf.Clamp01(volume) * (ui ? uiVolume : raceEventVolume),
                varied ? 1f + Random.Range(-pitchVariation, pitchVariation) : 1f, pan);
        }

        /// <summary>Toca um som guardado fora da lista de <see cref="Sfx"/> (blow-off e flutter de cada tamanho).</summary>
        private void PlayClip(AudioClip clip, float volume, float pitch, float pan)
        {
            if (clip == null || volume <= 0.001f) return;
            PlayOnPool(clip, Mathf.Clamp01(volume * raceEventVolume), pitch, pan);
        }

        private void PlayOnPool(AudioClip clip, float volume, float pitch, float pan)
        {
            // Pega uma fonte livre; se todas estiverem tocando, reaproveita a mais antiga.
            int chosen = nextShot;
            for (int i = 0; i < pool.Length; i++)
            {
                int candidate = (nextShot + i) % pool.Length;
                if (pool[candidate].source.isPlaying) continue;
                chosen = candidate;
                break;
            }

            nextShot = (chosen + 1) % pool.Length;
            pool[chosen].volume = volume;

            AudioSource source = pool[chosen].source;
            source.Stop();
            source.clip = clip;
            source.pitch = pitch;
            source.panStereo = Mathf.Clamp(pan, -1f, 1f);
            source.volume = volume * SfxGain;
            source.Play();
        }

        // =====================================================================
        //  SONS GUARDADOS
        // =====================================================================

        private AudioClip GetClip(Sfx id)
        {
            int key = (int)id;
            AudioClip clip;
            if (!clips.TryGetValue(key, out clip))
            {
                clip = MakeClip(id.ToString(), TakeSynth(key) ?? SoundSynth.Create(id));
                clips[key] = clip;
            }

            return clip;
        }

        private AudioClip GetClip(SoundLoop id)
        {
            int key = 100 + (int)id;
            AudioClip clip;
            if (!clips.TryGetValue(key, out clip))
            {
                clip = MakeClip(id.ToString(), TakeSynth(key) ?? SoundSynth.Create(id));
                clips[key] = clip;
            }

            return clip;
        }

        // ---------------------------------------------------------------------
        //  Síntese em segundo plano
        //
        //  Cada som é uma conta longa (a torcida gritando passa de 0,2 s num PC rápido e de 1 s nos
        //  lentos). Feita na hora de tocar, ou "um por quadro" nos menus, ela engasgava o jogo. Na
        //  abertura todos entram na fila do segundo plano; aqui só se cria o clipe com a conta pronta.
        //  Sem segundo plano (navegador) nada muda: vale o aquecimento um por quadro de antes.
        // ---------------------------------------------------------------------

        private void QueueSynth()
        {
            synthQueued = true;
            if (!BackgroundWork.Available) return;
            // A plateia primeiro: são os mais demorados e os primeiros que a corrida pede.
            QueueSynth(SoundLoop.CrowdMurmur);
            QueueSynth(SoundLoop.CrowdCheer);
            foreach (Sfx id in (Sfx[])System.Enum.GetValues(typeof(Sfx))) QueueSynth(id);
            foreach (SoundLoop id in (SoundLoop[])System.Enum.GetValues(typeof(SoundLoop))) QueueSynth(id);
        }

        private void QueueSynth(Sfx id)
        {
            QueueSynth((int)id, id.ToString(), () => SoundSynth.Create(id));
        }

        private void QueueSynth(SoundLoop id)
        {
            QueueSynth(100 + (int)id, id.ToString(), () => SoundSynth.Create(id));
        }

        private void QueueSynth(int key, string clipName, System.Func<float[]> make)
        {
            if (clips.ContainsKey(key)) return;
            for (int i = 0; i < synthJobs.Count; i++)
                if (synthJobs[i].key == key) return;

            BackgroundJob<float[]> job = BackgroundWork.Run<float[]>(self =>
            {
                // Uma falha aqui não pode desligar o segundo plano do jogo todo: o som fica para a hora.
                try { return make(); }
                catch (System.Exception) { return null; }
            });
            synthJobs.Add(new SynthJob { key = key, name = clipName, job = job });
        }

        /// <summary>Um som pronto por quadro vira clipe (criar o clipe é rápido; a conta é que era lenta).</summary>
        private void AdoptSynth()
        {
            for (int i = 0; i < synthJobs.Count; i++)
            {
                SynthJob entry = synthJobs[i];
                if (!entry.job.Done) continue;
                synthJobs.RemoveAt(i);
                if (entry.job.Result != null && !clips.ContainsKey(entry.key))
                    clips[entry.key] = MakeClip(entry.name, entry.job.Result);
                return;
            }
        }

        /// <summary>
        /// A conta pronta deste som, se o segundo plano já terminou; null se não há ou ainda está
        /// rodando (quem precisa do som agora faz a conta na hora, como antes).
        /// </summary>
        private float[] TakeSynth(int key)
        {
            for (int i = 0; i < synthJobs.Count; i++)
            {
                SynthJob entry = synthJobs[i];
                if (entry.key != key) continue;
                if (!entry.job.Done) return null;
                synthJobs.RemoveAt(i);
                return entry.job.Result;
            }

            return null;
        }

        /// <summary>O segundo plano ainda está sintetizando? Então o aquecimento "um por quadro" espera.</summary>
        private bool SynthPending
        {
            get { return synthJobs.Count > 0 && BackgroundWork.Available; }
        }

        /// <summary>Blow-off guardada num dos tamanhos de <see cref="SoundSynth.TurboLiftSizes"/>.</summary>
        private AudioClip BlowOffClip(int size)
        {
            string key = "blowoff/" + size;
            AudioClip clip;
            if (!turboClips.TryGetValue(key, out clip))
            {
                clip = MakeClip("Blow-off " + size, SoundSynth.CreateBlowOff(SoundSynth.TurboLiftSizes[size]));
                turboClips[key] = clip;
            }

            return clip;
        }

        /// <summary>Flutter guardado num tamanho, com o apito no tom da turbina do carro.</summary>
        private AudioClip FlutterClip(int size, float whistleHz)
        {
            string key = "flutter/" + size + "/" + Mathf.RoundToInt(whistleHz);
            AudioClip clip;
            if (!turboClips.TryGetValue(key, out clip))
            {
                clip = MakeClip("Flutter " + size + " " + Mathf.RoundToInt(whistleHz) + " Hz",
                    SoundSynth.CreateTurboFlutter(SoundSynth.TurboLiftSizes[size], whistleHz));
                turboClips[key] = clip;
            }

            return clip;
        }

        /// <summary>
        /// Prepara a turbina de um carro: o modelo do eixo e, sem válvula, os três flutters no tom
        /// dela (gerados agora, para o primeiro "chuf" não engasgar a corrida).
        /// </summary>
        private TurboSoundModel PrepareTurbo(VehicleSpec spec, out float liftHz)
        {
            TurboSoundModel turbo = TurboSoundModel.For(spec);
            liftHz = 0f;
            if (!turbo.HasTurbo) return turbo;
            liftHz = Mathf.Round(turbo.TypicalLiftWhistleHz(spec.targetBoostBar) / 50f) * 50f;
            for (int size = 0; size < SoundSynth.TurboLiftSizes.Length; size++)
            {
                if (TurboSoundModel.HasValve(spec)) BlowOffClip(size);
                else FlutterClip(size, liftHz);
            }

            return turbo;
        }

        /// <summary>Tirou o pé com pressão: o "psssh" da válvula ou o flutter, do tamanho da pressão.</summary>
        private void PlayTurboLift(TurboSoundModel turbo, float boostBar, float liftHz, float gain, float pan)
        {
            if (turbo == null) return;
            TurboLiftSound kind = turbo.LiftSound(boostBar);
            if (kind == TurboLiftSound.None) return;
            int size = TurboSoundModel.LiftSizeIndex(boostBar);
            if (kind == TurboLiftSound.BlowOff)
            {
                PlayClip(BlowOffClip(size), blowOffVolume * gain, 1f + Random.Range(-0.03f, 0.03f), pan);
                return;
            }

            // O flutter foi gerado no tom típico da turbina; o tom de agora acerta a diferença.
            float pitch = Mathf.Clamp(turbo.WhistleHzNow / Mathf.Max(100f, liftHz), 0.8f, 1.2f);
            PlayClip(FlutterClip(size, liftHz), flutterVolume * gain * SoundSynth.FlutterPlaybackGain, pitch, pan);
            turbo.Duck(TurboSoundModel.FlutterSeconds(size) / pitch);
        }

        /// <summary>Pé no acelerador para a turbina: na troca sem engate rápido o piloto tira o pé.</summary>
        private static float TurboThrottle(RaceLane lane)
        {
            RunState state = lane.state;
            if (lane.stage == LaneStage.Burnout || state == null) return lane.burnoutThrottle;
            bool shifting = lane.launched && state.shiftTimer > 0f && !lane.spec.powerShift;
            return shifting ? 0f : state.throttle;
        }

        /// <summary>Uma pista tirou o pé com pressão (troca, soltou o acelerador, chegada)?</summary>
        private void UpdateTurboLift(int index, RaceLane lane, float gain, float pan)
        {
            TurboSoundModel turbo = turboModels[index];
            if (turbo == null || !turbo.HasTurbo || (lane.state != null && lane.state.broken)) return;
            float throttle = TurboThrottle(lane);
            if (turboPedalOn[index] && throttle < 0.3f)
            {
                turboPedalOn[index] = false;
                PlayTurboLift(turbo, lane.BoostBar, flutterHz[index], gain, pan);
            }

            if (throttle > 0.8f) turboPedalOn[index] = true;
        }

        private AudioClip GetEngineClip(EngineVoice voice, int band, bool load, out float recordedRpm)
        {
            string key = voice.soundKey + "/b" + band + (load ? "_carga" : "_solto");
            AudioClip clip;
            if (engineClips.TryGetValue(key, out clip))
            {
                recordedRpm = engineClipRpm[key];
                return clip;
            }

            recordedRpm = 0f;
            clip = voice.carId != null ? LoadRecordedLoop(voice, band, load, out recordedRpm) : null;
            if (clip == null)
            {
                float[] data = SoundSynth.CreateEngineLoop(voice.cylinders, EngineSoundModel.BandRpm(band), load, out recordedRpm);
                clip = MakeClip("Motor " + voice.cylinders + "c faixa " + band + (load ? " carga" : " solto"), data);
            }

            engineClips[key] = clip;
            engineClipRpm[key] = recordedRpm;
            return clip;
        }

        /// <summary>Lê de Resources um laço gerado para o carro. Null se faltar ou não abrir.</summary>
        private static AudioClip LoadRecordedLoop(EngineVoice voice, int band, bool load, out float recordedRpm)
        {
            recordedRpm = 0f;
            string path = RecordedEngineSound.ResourcePath(voice.carId, voice.variant, band, load);
            TextAsset asset = Resources.Load<TextAsset>(path);
            if (asset == null) return null;

            float[] data;
            int sampleRate;
            bool ok = RecordedEngineSound.TryReadWav(asset.bytes, out data, out sampleRate);
            Resources.UnloadAsset(asset);
            if (!ok)
            {
                Debug.LogWarning("Som do motor: não deu para ler " + path + "; fica o sintetizado.");
                return null;
            }

            recordedRpm = RecordedEngineSound.LoopRpm(data.Length, sampleRate, EngineSoundModel.BandRpm(band));
            return MakeClip(path, data, sampleRate);
        }

        /// <summary>O carro tem os laços gerados dessa variante? (Confere o primeiro e guarda a resposta.)</summary>
        private bool HasRecordedLoops(string carId, EngineSoundVariant variant)
        {
            if (string.IsNullOrEmpty(carId)) return false;
            string key = carId + "/" + RecordedEngineSound.VariantFolder(variant);
            bool found;
            if (hasRecorded.TryGetValue(key, out found)) return found;

            TextAsset asset = Resources.Load<TextAsset>(RecordedEngineSound.ResourcePath(carId, variant, 0, true));
            found = asset != null;
            if (found) Resources.UnloadAsset(asset);
            hasRecorded[key] = found;
            return found;
        }

        private static AudioClip MakeClip(string clipName, float[] data, int sampleRate = SoundSynth.SampleRate)
        {
            AudioClip clip = AudioClip.Create(clipName, data.Length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // =====================================================================
        //  CORRIDA: ACONTECIMENTOS
        // =====================================================================

        private void OnRaceStarted(DragRaceSession session)
        {
            amber1 = amber2 = amber3 = false;
            stingAt = -1f;
            gaspAt = -1f;
            for (int i = 0; i < wrecks.Length; i++) ResetWreck(wrecks[i]);
            for (int i = 0; i < nitroOpen.Length; i++)
            {
                nitroOpen[i] = false;
                nitroPurged[i] = false;
            }

            dynoActive = false;
            dynoLevel = 0f;
            for (int i = 0; i < voices.Length; i++)
            {
                if (i >= session.Lanes.Length)
                {
                    StopVoice(voices[i]);
                    continue;
                }

                if (voices[i] == null) voices[i] = NewVoice(i == 0);
                PrepareVoice(voices[i], session.Lanes[i].build);
                turboModels[i] = PrepareTurbo(session.Lanes[i].spec, out flutterHz[i]);
                turboPedalOn[i] = false;
            }
        }

        /// <summary>Põe na voz o som do motor desse carro (laços gerados ou sintetizado).</summary>
        private void PrepareVoice(EngineVoice voice, CarBuild build)
        {
            int cylinders = Mathf.Clamp(build.car.engine.cylinders, 1, 12);
            EngineSoundVariant variant = RecordedEngineSound.VariantOf(build);
            string carId = HasRecordedLoops(build.car.id, variant) ? build.car.id : null;
            string soundKey = carId != null
                ? carId + "/" + RecordedEngineSound.VariantFolder(variant)
                : "sintetizado/" + cylinders + "c";
            if (voice.soundKey != soundKey)
            {
                // Outro motor: os laços são carregados de novo (um por quadro, em ApplyVoice).
                StopVoice(voice);
                ClearEngineClips(voice);
                voice.cylinders = cylinders;
                voice.carId = carId;
                voice.variant = variant;
                voice.soundKey = soundKey;
            }

            voice.load01 = 0f;
        }

        private void OnRaceEvent(RaceEvent raceEvent)
        {
            DragRaceSession session = manager.Session;
            if (session == null || manager.Skipping) return;

            bool mine = raceEvent.lane == 0;
            RaceLane lane = raceEvent.lane >= 0 && raceEvent.lane < session.Lanes.Length ? session.Lanes[raceEvent.lane] : null;
            float gain = 1f;
            float pan = 0f;
            if (!mine && lane != null)
            {
                float ahead = lane.TrackPositionM - session.Player.TrackPositionM;
                gain = opponentEventVolume * EngineSoundModel.DistanceGain(ahead);
                pan = OpponentPan(ahead);
            }

            switch (raceEvent.type)
            {
                case RaceEventType.PreStaged:
                case RaceEventType.Staged:
                    if (mine) Play(Sfx.TreeStage);
                    break;
                case RaceEventType.Green:
                    Play(Sfx.TreeGreen);
                    break;
                case RaceEventType.RedLight:
                    Play(Sfx.TreeRed, mine ? 1f : 0.5f, pan);
                    break;
                case RaceEventType.Launched:
                    Play(Sfx.Launch, gain, pan);
                    break;
                case RaceEventType.Shifted:
                    // O alívio da turbina sai de UpdateTurboLift, quando o pé sai do acelerador.
                    Play(Sfx.Shift, gain, pan);
                    break;
                case RaceEventType.CrossedFinish:
                    if (mine) Play(Sfx.FinishLine);
                    break;
                case RaceEventType.Broke:
                    OnBroke(raceEvent, lane, mine ? 1f : Mathf.Min(1f, gain * 1.8f), pan);
                    break;
                case RaceEventType.ParachuteOpened:
                    Play(Sfx.Parachute, gain, pan);
                    break;
                case RaceEventType.Overran:
                    if (mine) Play(Sfx.Crash);
                    break;
            }
        }

        private void OnRaceFinished(RaceResult result)
        {
            sting = result.playerWon ? Sfx.Win : Sfx.Lose;
            stingAt = Time.unscaledTime + resultStingDelay;
        }

        /// <summary>Os âmbares do pinheirinho não viram evento: o bipe sai quando uma lâmpada acende.</summary>
        private void WatchTree(DragRaceSession session)
        {
            ChristmasTree tree = session.Tree;
            if (tree == null) return;
            bool lit = (tree.Amber1 && !amber1) || (tree.Amber2 && !amber2) || (tree.Amber3 && !amber3);
            amber1 = tree.Amber1;
            amber2 = tree.Amber2;
            amber3 = tree.Amber3;
            if (lit && !session.IsFinished) Play(Sfx.TreeAmber);
        }

        // =====================================================================
        //  QUADRO
        // =====================================================================

        private void Update()
        {
            long perf = PerfClock.Now();
            UpdateFrame();
            PerfClock.Add(PerfSection.Som, perf);
        }

        private void UpdateFrame()
        {
            float deltaTime = Time.unscaledDeltaTime;
            DragRaceSession session = manager != null ? manager.Session : null;
            bool racing = scene == AudioScene.Race && session != null;
            bool paused = manager != null && manager.Paused;

            if (!synthQueued) QueueSynth();
            else AdoptSynth();

            // Efeitos soltos acompanham o controle de volume mesmo no meio do som.
            for (int i = 0; i < pool.Length; i++)
                if (pool[i].source.isPlaying) pool[i].source.volume = pool[i].volume * SfxGain;

            if (stingAt >= 0f && Time.unscaledTime >= stingAt)
            {
                stingAt = -1f;
                if (racing) Play(sting);
            }

            if (gaspAt >= 0f && Time.unscaledTime >= gaspAt)
            {
                gaspAt = -1f;
                if (racing) Play(Sfx.CrowdGasp, crowdGaspVolume * AmbienceGain);
            }

            // Depois da plateia (UpdateCrowd), um som de quebra por quadro.
            if (scene == AudioScene.Menu && !SynthPending && clips.ContainsKey(100 + (int)SoundLoop.CrowdCheer)) WarmBreakdownClips();

            if (racing && !paused) WatchTree(session);

            // ---- ambiente
            float step = fadePerSec * deltaTime;
            menuLevel = Mathf.MoveTowards(menuLevel, scene == AudioScene.Menu ? 1f : 0f, step);
            trackLevel = Mathf.MoveTowards(trackLevel, scene == AudioScene.Race ? 1f : 0f, step);
            SetLoop(menuAmbience, SoundLoop.GarageAmbience, menuLevel * menuAmbienceVolume * AmbienceGain, 1f);
            SetLoop(trackAmbience, SoundLoop.TrackAmbience, trackLevel * trackAmbienceVolume * AmbienceGain, 1f);
            UpdateCrowd(session, racing, paused, deltaTime);

            // ---- carros
            if (!racing)
            {
                if (carsSounding)
                {
                    carsSounding = false;
                    raceLevel = 0f;
                    StopVoice(voices[0]);
                    StopVoice(voices[1]);
                    wind.Stop();
                    for (int i = 0; i < wrecks.Length; i++) StopWreck(wrecks[i]);
                }

                UpdateDyno(step, deltaTime);
                return;
            }

            if (dynoSounding)
            {
                dynoSounding = false;
                StopVoice(voices[0]);
            }

            dynoActive = false;
            dynoLevel = 0f;
            carsSounding = true;
            float target = paused ? 0f : (session.IsFinished ? resultDuck : 1f);
            raceLevel = Mathf.MoveTowards(raceLevel, target, step * 2f);
            clipBudget = 1; // no máximo um laço de motor sintetizado por quadro, para não engasgar

            RaceLane player = session.Player;
            for (int i = 0; i < voices.Length && i < session.Lanes.Length; i++)
            {
                RaceLane lane = session.Lanes[i];
                float ahead = lane.TrackPositionM - player.TrackPositionM;
                float gain = i == 0 ? 1f : opponentEngineVolume * EngineSoundModel.DistanceGain(ahead);
                UpdateVoice(voices[i], lane, turboModels[i], gain * raceLevel * SfxGain, i == 0 ? 0f : OpponentPan(ahead),
                    deltaTime);
                if (!paused)
                {
                    float eventGain = (i == 0 ? 1f : opponentEventVolume * EngineSoundModel.DistanceGain(ahead)) * raceLevel;
                    UpdateNitro(i, lane, eventGain, i == 0 ? 0f : OpponentPan(ahead), deltaTime);
                    UpdateTurboLift(i, lane, eventGain, i == 0 ? 0f : OpponentPan(ahead));
                }
                float wreckGain = i == 0 ? 1f : Mathf.Min(1f, 1.6f * opponentEngineVolume * EngineSoundModel.DistanceGain(ahead));
                UpdateWreck(wrecks[i], lane, wreckGain * raceLevel * SfxGain, i == 0 ? 0f : OpponentPan(ahead),
                    paused ? 0f : deltaTime);
            }

            float wind01 = EngineSoundModel.WindVolume(player.SpeedMs);
            SetLoop(wind, SoundLoop.Wind, wind01 * windVolume * raceLevel * SfxGain, 0.8f + 0.5f * wind01);
        }

        /// <summary>
        /// Plateia: agitada no burnout, vai se calando enquanto o carro do jogador alinha no
        /// pinheirinho, explode no verde e grita de novo na chegada (<see cref="CrowdSoundModel"/>).
        /// Os dois laços são gerados nos menus, um por quadro, para a largada não engasgar.
        /// </summary>
        private void UpdateCrowd(DragRaceSession session, bool racing, bool paused, float deltaTime)
        {
            if (scene == AudioScene.Menu && Time.unscaledTime > 2f && !SynthPending)
            {
                if (!clips.ContainsKey(100 + (int)SoundLoop.CrowdMurmur)) GetClip(SoundLoop.CrowdMurmur);
                else if (!clips.ContainsKey(100 + (int)SoundLoop.CrowdCheer)) GetClip(SoundLoop.CrowdCheer);
            }

            CrowdMix target = new CrowdMix(0f, 0f);
            if (racing)
            {
                ChristmasTree tree = session.Tree;
                bool counting = tree != null && tree.IsActive && !tree.IsGreen;
                float sinceGreen = tree != null && tree.IsGreen ? tree.TimeSinceGreen : -1f;
                bool done = session.IsFinished || session.Player.stage == LaneStage.Done;
                crowdFinishSec = done ? Mathf.Max(0f, crowdFinishSec) + (paused ? 0f : deltaTime) : -1f;
                target = paused
                    ? CrowdSoundModel.Paused
                    : CrowdSoundModel.Target(session.Player.stage, counting, sinceGreen, crowdFinishSec);
            }
            else
            {
                crowdFinishSec = -1f;
            }

            crowd = CrowdSoundModel.Approach(crowd, target, deltaTime);
            float level = trackLevel * crowdVolume * AmbienceGain;
            SetLoop(crowdMurmur, SoundLoop.CrowdMurmur, crowd.murmur * level, 1f);
            SetLoop(crowdCheer, SoundLoop.CrowdCheer, crowd.cheer * level, 1f);
        }

        /// <summary>Na câmera lateral os carros andam da esquerda para a direita: quem está na frente soa à direita.</summary>
        private static float OpponentPan(float metersAhead)
        {
            return Mathf.Clamp(metersAhead / 60f, -0.6f, 0.6f);
        }

        private void SetLoop(AudioSource source, SoundLoop id, float volume, float pitch)
        {
            if (volume <= 0.0005f)
            {
                if (source.isPlaying) source.Stop();
                return;
            }

            if (source.clip == null) source.clip = GetClip(id);
            source.volume = volume;
            source.pitch = pitch;
            if (!source.isPlaying) source.Play();
        }

        // =====================================================================
        //  QUEBRAS
        // =====================================================================

        /// <summary>O instante da quebra: o som próprio do tipo de quebra e, logo depois, a plateia.</summary>
        private void OnBroke(RaceEvent raceEvent, RaceLane lane, float volume, float pan)
        {
            var failure = (Data.FailureType)raceEvent.value;
            WreckVoice wreck = raceEvent.lane >= 0 && raceEvent.lane < wrecks.Length ? wrecks[raceEvent.lane] : null;
            if (wreck != null && lane != null && !wreck.broken) StartWreck(wreck, lane, failure);

            Sfx impact = BreakdownEffects.For(failure).impact;
            Play(impact, volume * breakImpactVolume, pan);
            if (gaspAt < 0f) gaspAt = Time.unscaledTime + crowdGaspDelay;
        }

        private static void StartWreck(WreckVoice wreck, RaceLane lane, Data.FailureType failure)
        {
            float distance = lane.state != null ? lane.state.failureDistanceM : 0f;
            wreck.broken = true;
            wreck.outcome = BreakdownEffects.Roll(failure, BreakdownEffects.SeedFor(lane.index, distance));
            wreck.sinceBreakSec = 0f;
            wreck.stoppedSec = -1f;
            // A explosão do nitrometano já é o fogo pegando: não toca o "fuuum" por cima.
            wreck.fireAnnounced = wreck.outcome.fireDelaySec <= 0f;
        }

        private static void ResetWreck(WreckVoice wreck)
        {
            StopWreck(wreck);
            wreck.broken = false;
            wreck.sinceBreakSec = 0f;
            wreck.stoppedSec = -1f;
            wreck.fireAnnounced = false;
        }

        private static void StopWreck(WreckVoice wreck)
        {
            if (wreck == null) return;
            wreck.symptom.Stop();
            wreck.fire.Stop();
            wreck.steam.Stop();
            wreck.rattle.Stop();
        }

        /// <summary>
        /// Antes de quebrar: o aviso do sintoma, afinado pelo giro (ou pela roda, no câmbio).
        /// Depois: fogo, vapor e peças batendo enquanto o carro rola.
        /// </summary>
        private void UpdateWreck(WreckVoice wreck, RaceLane lane, float gain, float pan, float deltaTime)
        {
            RunState state = lane.state;
            if (!wreck.broken && state != null && state.broken) StartWreck(wreck, lane, state.failure);

            // ---- aviso antes de quebrar
            float symptom = 0f;
            if (!wreck.broken && state != null && lane.launched && state.symptomLevel > 0)
            {
                SymptomSound sound = BreakdownEffects.Symptom(state.symptomCause);
                if (wreck.symptomLoop != sound.loop)
                {
                    wreck.symptom.Stop();
                    wreck.symptom.clip = GetClip(sound.loop);
                    wreck.symptomLoop = sound.loop;
                }

                symptom = BreakdownEffects.SymptomVolume(state.symptomLevel) * symptomVolume * gain;
                wreck.symptom.pitch = BreakdownEffects.SymptomPitch(sound, lane.Rpm, state.wheelSpeedMs);
            }

            SetSource(wreck.symptom, symptom, pan);
            if (!wreck.broken)
            {
                SetSource(wreck.fire, 0f, pan);
                SetSource(wreck.steam, 0f, pan);
                SetSource(wreck.rattle, 0f, pan);
                return;
            }

            // ---- depois de quebrar
            float speed = lane.SpeedMs;
            wreck.sinceBreakSec += deltaTime;
            if (wreck.stoppedSec >= 0f) wreck.stoppedSec += deltaTime;
            else if (speed < 0.3f && wreck.sinceBreakSec > 0.2f) wreck.stoppedSec = 0f;

            BreakdownProfile profile = wreck.outcome.profile;
            float fire = BreakdownEffects.FireLevel(wreck.outcome, wreck.sinceBreakSec, wreck.stoppedSec);
            if (fire > 0f && !wreck.fireAnnounced)
            {
                wreck.fireAnnounced = true;
                Play(Sfx.FireWhoosh, Mathf.Clamp01(gain * 1.2f), pan);
            }

            if (wreck.fire.clip == null) wreck.fire.clip = GetClip(SoundLoop.FireCrackle);
            if (wreck.steam.clip == null) wreck.steam.clip = GetClip(SoundLoop.SteamHiss);
            if (wreck.rattle.clip == null) wreck.rattle.clip = GetClip(SoundLoop.BrokenRattle);

            SetSource(wreck.fire, fire * fireVolume * gain, pan);
            SetSource(wreck.steam, BreakdownEffects.SteamVolume(profile, wreck.sinceBreakSec) * steamVolume * gain, pan);
            float rattle = BreakdownEffects.RattleVolume(profile, speed);
            wreck.rattle.pitch = 0.7f + 0.6f * Mathf.Clamp01(speed / 40f);
            SetSource(wreck.rattle, rattle * rattleVolume * gain, pan);
        }

        /// <summary>Laço que já tem o seu som: só ajusta o volume e liga ou desliga.</summary>
        private static void SetSource(AudioSource source, float volume, float pan)
        {
            if (volume <= 0.0005f || source.clip == null)
            {
                if (source.isPlaying) source.Stop();
                return;
            }

            source.volume = volume;
            source.panStereo = pan;
            if (!source.isPlaying) source.Play();
        }

        private void WarmBreakdownClips()
        {
            if (warmIndex >= WarmSfx.Length + WarmLoops.Length) return;
            if (warmIndex < WarmSfx.Length) GetClip(WarmSfx[warmIndex]);
            else GetClip(WarmLoops[warmIndex - WarmSfx.Length]);
            warmIndex++;
        }

        // =====================================================================
        //  DINAMÔMETRO
        // =====================================================================

        /// <summary>
        /// Liga o motor do carro no rolo do dinamômetro. É a mesma voz (os mesmos laços, a mesma
        /// variante original/esportiva) do carro do jogador na corrida; quem diz o giro e o pé é a
        /// tela, por <see cref="SetDyno"/>.
        /// </summary>
        public void StartDyno(CarBuild build, VehicleSpec spec)
        {
            if (build == null || spec == null) return;
            if (voices[0] == null) voices[0] = NewVoice(true);
            PrepareVoice(voices[0], build);
            dynoActive = true;
            dynoIdleRpm = spec.idleRpm;
            dynoRevLimitRpm = spec.revLimitRpm;
            dynoNitroCv = spec.nitroCv;
            dynoNaReferenceCv = spec.naReferencePowerCv;
            dynoNitroOpen = false;
            dynoTurbo = PrepareTurbo(spec, out dynoFlutterHz);
            dynoPedalOn = false;
            SetDyno(spec.idleRpm, 0f, 0f, false);
        }

        /// <summary>O motor do dinamômetro está acelerando (puxada no rolo), não só em marcha lenta.</summary>
        public bool DynoPulling
        {
            get { return dynoActive && dynoThrottle > 0.05f; }
        }

        /// <summary>O estado do motor no rolo neste quadro.</summary>
        /// <param name="nitro01">Nitro aberto: 0 = fechado, 1 = a dose cheia do acerto do carro.</param>
        public void SetDyno(float rpm, float throttle, float boostBar, bool onLimiter, float nitro01 = 0f)
        {
            dynoRpm = rpm;
            dynoThrottle = throttle;
            dynoBoostBar = boostBar;
            dynoOnLimiter = onLimiter;
            dynoNitro01 = Mathf.Clamp01(nitro01);
        }

        /// <summary>Desliga o motor do dinamômetro (some num instante, sem estalo).</summary>
        public void StopDyno()
        {
            dynoActive = false;
        }

        private void UpdateDyno(float step, float deltaTime)
        {
            EngineVoice voice = voices[0];
            dynoLevel = Mathf.MoveTowards(dynoLevel, dynoActive && scene == AudioScene.Menu ? 1f : 0f, step * 2f);
            if (voice == null) return;
            if (dynoLevel <= 0f)
            {
                if (dynoSounding)
                {
                    dynoSounding = false;
                    StopVoice(voice);
                }

                return;
            }

            dynoSounding = true;
            clipBudget = 1;
            float nitroCv = dynoNitro01 * dynoNitroCv;
            EngineMix mix = EngineSoundModel.Evaluate(dynoRpm, dynoIdleRpm, dynoRevLimitRpm, dynoThrottle, dynoOnLimiter, false,
                false, nitroCv, dynoNaReferenceCv);
            TurboMix turbo = dynoTurbo != null ? dynoTurbo.Step(dynoRpm, dynoBoostBar, dynoThrottle, deltaTime) : default(TurboMix);
            ApplyVoice(voice, mix, turbo, 0f, dynoLevel * SfxGain, 0f, deltaTime);

            // Fim da puxada no rolo: o mesmo alívio da pista.
            if (dynoActive && dynoTurbo != null)
            {
                if (dynoPedalOn && dynoThrottle < 0.3f)
                {
                    dynoPedalOn = false;
                    PlayTurboLift(dynoTurbo, dynoBoostBar, dynoFlutterHz, dynoLevel, 0f);
                }

                if (dynoThrottle > 0.8f) dynoPedalOn = true;
            }

            bool open = nitroCv > 0f && dynoActive;
            if (open != dynoNitroOpen) Play(open ? Sfx.NitroOn : Sfx.NitroOff, nitroSolenoidVolume * dynoLevel);
            dynoNitroOpen = open;
        }

        // =====================================================================
        //  MOTOR
        // =====================================================================

        private EngineVoice NewVoice(bool player)
        {
            var voice = new EngineVoice();
            for (int band = 0; band < BandCount; band++) voice.load[band] = NewSource(true);
            if (player)
            {
                voice.coast = new AudioSource[BandCount];
                for (int band = 0; band < BandCount; band++) voice.coast[band] = NewSource(true);
                voice.turbo = NewSource(true);
                voice.whoosh = NewSource(true);
            }

            voice.pops = NewSource(true);
            voice.tire = NewSource(true);
            voice.nitro = NewSource(true);
            return voice;
        }

        private static void StopVoice(EngineVoice voice)
        {
            if (voice == null) return;
            for (int band = 0; band < BandCount; band++)
            {
                voice.load[band].Stop();
                if (voice.coast != null) voice.coast[band].Stop();
            }

            voice.pops.Stop();
            voice.tire.Stop();
            voice.nitro.Stop();
            voice.nitroLevel = 0f;
            if (voice.turbo != null) voice.turbo.Stop();
            if (voice.whoosh != null) voice.whoosh.Stop();
        }

        private static void ClearEngineClips(EngineVoice voice)
        {
            for (int band = 0; band < BandCount; band++)
            {
                voice.load[band].clip = null;
                if (voice.coast != null) voice.coast[band].clip = null;
            }
        }

        private void UpdateVoice(EngineVoice voice, RaceLane lane, TurboSoundModel turboModel, float gain, float pan,
            float deltaTime)
        {
            if (voice == null) return;

            RunState state = lane.state;
            bool burnout = lane.stage == LaneStage.Burnout || state == null;
            float throttle = burnout ? lane.burnoutThrottle : state.throttle;
            EngineMix mix = EngineSoundModel.Evaluate(lane.Rpm, lane.spec.idleRpm, lane.spec.revLimitRpm, throttle,
                !burnout && state.onLimiter, !burnout && state.twoStepActive,
                !burnout && state.broken, burnout ? 0f : state.nitroCv, lane.spec.naReferencePowerCv);
            TurboMix turbo = turboModel != null && !(state != null && state.broken)
                ? turboModel.Step(lane.Rpm, lane.BoostBar, TurboThrottle(lane), deltaTime)
                : default(TurboMix);
            ApplyVoice(voice, mix, turbo, lane.Smoke, gain, pan, deltaTime);
        }

        /// <summary>Toca a voz do motor com o som calculado para o instante (corrida ou dinamômetro).</summary>
        private void ApplyVoice(EngineVoice voice, EngineMix mix, TurboMix turbo, float smoke, float gain, float pan,
            float deltaTime)
        {
            voice.load01 = Mathf.MoveTowards(voice.load01, mix.load01, loadFollowPerSec * deltaTime);
            float loadGain;
            float coastGain;
            if (voice.coast != null)
            {
                // Passagem de potência constante entre o timbre de pé fora e o de pé embaixo.
                loadGain = Mathf.Sin(voice.load01 * Mathf.PI * 0.5f);
                coastGain = Mathf.Cos(voice.load01 * Mathf.PI * 0.5f);
            }
            else
            {
                loadGain = 0.55f + 0.45f * voice.load01;
                coastGain = 0f;
            }

            float engine = mix.volume * engineVolume * gain;
            for (int band = 0; band < BandCount; band++)
            {
                float bandVolume = band == 0 ? mix.lowVolume : (band == 1 ? mix.midVolume : mix.highVolume);
                float rpmNow = (band == 0 ? mix.lowPitch : (band == 1 ? mix.midPitch : mix.highPitch)) * EngineSoundModel.BandRpm(band);

                AudioSource load = voice.load[band];
                if (load.clip == null && clipBudget > 0)
                {
                    clipBudget--;
                    load.clip = GetEngineClip(voice, band, true, out voice.recordedRpm[band]);
                }

                float pitch = voice.recordedRpm[band] > 0f ? Mathf.Clamp(rpmNow / voice.recordedRpm[band], 0.1f, 3f) : 1f;
                SetEngineLoop(load, null, bandVolume * loadGain * engine, pitch, pan);

                if (voice.coast == null) continue;
                AudioSource coast = voice.coast[band];
                if (coast.clip == null && clipBudget > 0)
                {
                    clipBudget--;
                    float unused;
                    coast.clip = GetEngineClip(voice, band, false, out unused);
                }

                SetEngineLoop(coast, load, bandVolume * coastGain * engine, pitch, pan);
            }

            SetLoop(voice.pops, SoundLoop.LimiterPops, mix.popsVolume * limiterPopsVolume * gain, 1f);
            voice.pops.panStereo = pan;

            SetLoop(voice.tire, SoundLoop.TireScreech, EngineSoundModel.TireVolume(smoke) * tireVolume * gain, 0.9f + 0.2f * smoke);
            voice.tire.panStereo = pan;

            // Turbina: apito da roda e sopro do ar, pela rotação do eixo (TurboSoundModel).
            if (voice.turbo != null)
            {
                SetLoop(voice.turbo, SoundLoop.TurboWhistle, turbo.whistleVolume * turboVolume * gain, turbo.whistlePitch);
                SetLoop(voice.whoosh, SoundLoop.TurboWhoosh, turbo.whooshVolume * turboVolume * gain, turbo.whooshPitch);
                voice.turbo.panStereo = pan;
                voice.whoosh.panStereo = pan;
            }

            // Nitro: entra e corta em poucos milissegundos (seco, mas sem estalo).
            voice.nitroLevel = Mathf.MoveTowards(voice.nitroLevel, mix.nitroVolume, nitroCutPerSec * deltaTime);
            SetLoop(voice.nitro, SoundLoop.NitroFlow, voice.nitroLevel * nitroFlowVolume * gain, 1f);
            voice.nitro.panStereo = pan;
        }

        /// <summary>
        /// Os momentos do nitro de uma pista: a purga no alinhamento (<see cref="NitroSoundModel.PurgeDue"/>)
        /// e o estalo dos solenoides quando ele abre e fecha na puxada.
        /// </summary>
        private void UpdateNitro(int index, RaceLane lane, float gain, float pan, float deltaTime)
        {
            bool hasNitro = lane.spec != null && lane.spec.nitroCv > 0f;
            if (lane.stage == LaneStage.Burnout) nitroPurged[index] = false;
            if (NitroSoundModel.PurgeDue(hasNitro, lane.stage, lane.launched, nitroPurged[index]))
            {
                nitroPurged[index] = true;
                Play(Sfx.NitroPurge, nitroPurgeVolume * gain, pan);
            }

            bool open = lane.state != null && lane.state.nitroCv > 0f && lane.stage != LaneStage.Burnout;
            if (open != nitroOpen[index]) Play(open ? Sfx.NitroOn : Sfx.NitroOff, nitroSolenoidVolume * gain, pan);
            nitroOpen[index] = open;
        }

        /// <summary>
        /// Os laços do motor ficam sempre tocando (mesmo mudos), para não "pular" quando voltam.
        /// O de pé fora começa no mesmo ponto do de pé embaixo: os dois têm o mesmo tamanho, e
        /// alinhados as explosões coincidem durante a passagem de um para o outro.
        /// </summary>
        private static void SetEngineLoop(AudioSource source, AudioSource alignWith, float volume, float pitch, float pan)
        {
            if (source.clip == null) return;
            source.volume = volume;
            source.pitch = pitch;
            source.panStereo = pan;
            if (source.isPlaying) return;

            source.Play();
            if (alignWith != null && alignWith.isPlaying && alignWith.clip != null && alignWith.clip.samples == source.clip.samples)
                source.timeSamples = alignWith.timeSamples;
        }
    }
}
