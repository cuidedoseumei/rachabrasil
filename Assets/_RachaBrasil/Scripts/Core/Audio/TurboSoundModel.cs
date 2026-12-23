using System;
using RachaBrasil.Physics;

namespace RachaBrasil.Audio
{
    /// <summary>O que a turbina faz quando o piloto tira o pé com pressão.</summary>
    public enum TurboLiftSound
    {
        None = 0,
        /// <summary>Com válvula de alívio (de fábrica ou de competição): o "psssh".</summary>
        BlowOff = 1,
        /// <summary>Sem válvula: o ar volta pelo compressor em golpes (flutter, "chuf… chuf").</summary>
        Flutter = 2
    }

    /// <summary>Volume e tom dos dois laços da turbina num instante.</summary>
    public struct TurboMix
    {
        /// <summary>Apito da roda (<see cref="SoundLoop.TurboWhistle"/>), 0..1.</summary>
        public float whistleVolume;
        /// <summary>Tom do apito em relação ao laço (<see cref="SoundSynth.TurboWhistleBaseHz"/>).</summary>
        public float whistlePitch;
        /// <summary>Sopro do ar no compressor (<see cref="SoundLoop.TurboWhoosh"/>), 0..1.</summary>
        public float whooshVolume;
        public float whooshPitch;
    }

    /// <summary>
    /// Som da turbina pela rotação do eixo (opção B escolhida pelo usuário em 2026-12-22). O eixo gira
    /// mais rápido com mais pressão <b>e</b> com mais ar passando: com a mesma pressão, mais giro do
    /// motor é mais vazão e a turbina gira mais. O eixo tem inércia: o apito sobe atrasado quando
    /// a turbina enche e desce devagar quando o piloto tira o pé (mais rápido sem válvula, quando o
    /// ar voltando freia a roda). Roda grande gira mais devagar: apito mais grave e mais sopro.
    /// Quanto mais pressão, mais alto (o usuário pediu). Ao tirar o pé: blow-off ou flutter.
    /// Física do som em <c>docs/ARQUITETURA.md</c>; quem decide a pressão é a física do carro.
    /// </summary>
    public sealed class TurboSoundModel
    {
        /// <summary>Abaixo desta pressão (bar) tirar o pé não faz barulho de alívio.</summary>
        public const float LiftMinBoostBar = 0.3f;

        /// <summary>Velocidade da ponta da roda (m/s) que vale "eixo no máximo" para o volume.</summary>
        private const float MaxTipSpeed = 600f;

        private readonly bool hasTurbo;
        private readonly float wheelMm;
        private readonly float flowCapCv;
        private readonly float naReferenceCv;
        private readonly float revLimitRpm;
        private readonly bool hasValve;
        private readonly float spinDownSec;
        private float tipSpeed;
        private float throttleSmooth;
        private float duckSec;

        /// <param name="flowCapCv">Quanto a turbina sopra (cv); dá o tamanho da roda.</param>
        /// <param name="naReferencePowerCv">Potência do motor aspirado: quanto ar o motor puxa.</param>
        /// <param name="hasValve">Tem válvula de alívio (de fábrica ou blow-off montada).</param>
        /// <param name="strongValve">Blow-off de competição (segura mais o giro da turbina).</param>
        public TurboSoundModel(bool hasTurbo, float flowCapCv, float naReferencePowerCv, float revLimitRpm, bool hasValve,
            bool strongValve)
        {
            this.hasTurbo = hasTurbo;
            this.flowCapCv = Math.Max(50f, flowCapCv);
            naReferenceCv = Math.Max(20f, naReferencePowerCv);
            this.revLimitRpm = Math.Max(1500f, revLimitRpm);
            this.hasValve = hasValve;
            wheelMm = WheelMm(this.flowCapCv);
            float spin = hasValve ? (strongValve ? 1.1f : 0.8f) : 0.45f;
            spinDownSec = spin * (float)Math.Sqrt(wheelMm / 47f);
        }

        /// <summary>O modelo da turbina montada no carro.</summary>
        public static TurboSoundModel For(VehicleSpec spec)
        {
            if (spec == null) return new TurboSoundModel(false, 300f, 100f, 6000f, true, false);
            return new TurboSoundModel(spec.hasTurbo, spec.turboFlowCapCv, spec.naReferencePowerCv, spec.revLimitRpm,
                HasValve(spec), spec.blowOffRetention >= 0.45f);
        }

        /// <summary>
        /// A física guarda a válvula em <see cref="VehicleSpec.blowOffRetention"/>: sem nenhuma, fica no
        /// piso <see cref="PhysicsConstants.NoBlowOffRetention"/>; a de fábrica ou a montada passam dele.
        /// </summary>
        public static bool HasValve(VehicleSpec spec)
        {
            return spec != null && spec.blowOffRetention > PhysicsConstants.NoBlowOffRetention + 0.01f;
        }

        /// <summary>Diâmetro da roda do compressor (mm) pelo tamanho da turbina: 300 cv ≈ 35 mm, 1500 cv ≈ 78 mm.</summary>
        public static float WheelMm(float flowCapCv)
        {
            return 35f * (float)Math.Sqrt(Math.Max(50f, flowCapCv) / 300f);
        }

        public float WheelDiameterMm
        {
            get { return wheelMm; }
        }

        public bool HasTurbo
        {
            get { return hasTurbo; }
        }

        /// <summary>
        /// Velocidade da ponta da roda (m/s) que a pressão e a vazão pedem: o trabalho de compressão
        /// (razão de pressão) mais a parte da vazão (mapa do compressor simplificado).
        /// </summary>
        public float TargetTipSpeed(float rpm, float boostBar)
        {
            double pressureRatio = 1.0 + Math.Max(0f, boostBar) / 1.013;
            double fromPressure = 584000.0 * (Math.Pow(pressureRatio, 0.286) - 1.0);
            double flow = naReferenceCv * (Math.Max(0f, rpm) / revLimitRpm) * pressureRatio / flowCapCv;
            double fromFlow = 400.0 * Math.Min(flow, 1.4);
            return (float)Math.Sqrt(fromPressure + fromFlow * fromFlow);
        }

        /// <summary>Tom do apito (Hz) para uma velocidade de ponta da roda.</summary>
        public float WhistleHz(float tipSpeedMs)
        {
            double revsPerSec = tipSpeedMs / (Math.PI * wheelMm / 1000.0);
            return (float)(revsPerSec * 0.95 * Math.Pow(wheelMm / 47.0, 0.4));
        }

        /// <summary>Tom do apito agora (Hz).</summary>
        public float WhistleHzNow
        {
            get { return WhistleHz(tipSpeed); }
        }

        /// <summary>Tom do apito com a pressão do acerto perto do corte (o flutter é gerado nesse tom).</summary>
        public float TypicalLiftWhistleHz(float targetBoostBar)
        {
            return WhistleHz(TargetTipSpeed(revLimitRpm * 0.95f, targetBoostBar));
        }

        /// <summary>Volta ao repouso (início de corrida ou do dinamômetro).</summary>
        public void Reset()
        {
            tipSpeed = 0f;
            throttleSmooth = 0f;
            duckSec = 0f;
        }

        /// <summary>
        /// Abafa os laços por <paramref name="seconds"/>: durante o flutter o ar está voltando e a
        /// roda não apita nem sopra direito (o som é o do próprio flutter).
        /// </summary>
        public void Duck(float seconds)
        {
            duckSec = Math.Max(duckSec, seconds);
        }

        /// <summary>Avança o eixo e devolve o som dos laços neste instante.</summary>
        /// <param name="throttle">Pé no acelerador (0 durante a troca sem engate rápido).</param>
        public TurboMix Step(float rpm, float boostBar, float throttle, float deltaTime)
        {
            var mix = new TurboMix { whistlePitch = 1f, whooshPitch = 1f };
            if (!hasTurbo)
            {
                tipSpeed = 0f;
                return mix;
            }

            deltaTime = Math.Max(0f, deltaTime);
            throttle = Math.Max(0f, Math.Min(1f, throttle));
            float target = TargetTipSpeed(rpm, boostBar);
            float tau = target >= tipSpeed ? 0.12f : spinDownSec;
            tipSpeed += (target - tipSpeed) * (1f - (float)Math.Exp(-deltaTime / tau));
            throttleSmooth += Math.Max(-10f * deltaTime, Math.Min(10f * deltaTime, throttle - throttleSmooth));
            float duck = duckSec > 0f ? 0.3f : 1f;
            duckSec = Math.Max(0f, duckSec - deltaTime);

            float shaft01 = tipSpeed / MaxTipSpeed;
            float big = Math.Max(0f, Math.Min(1f, (wheelMm - 35f) / 43f));
            float boostGain = 0.9f + 0.55f * Math.Min(1f, Math.Max(0f, boostBar) / 2f);
            float loaded = 0.45f + 0.55f * throttleSmooth;

            mix.whistleVolume = Math.Min(1f, shaft01 * shaft01 * 1.25f) * loaded * boostGain * duck * (0.85f - 0.25f * big);
            mix.whistlePitch = Math.Max(0.05f, Math.Min(3f, WhistleHz(tipSpeed) / SoundSynth.TurboWhistleBaseHz));

            float air = Math.Min(1f, (Math.Max(0f, rpm) / revLimitRpm) * (1f + Math.Max(0f, boostBar) / 1.013f) / 2.6f);
            mix.whooshVolume = (float)Math.Pow(air, 1.5) * (0.30f + 0.70f * throttleSmooth) * (0.55f + 0.6f * big) *
                               Math.Min(1f, shaft01 * 2.2f) * duck * boostGain * 0.9f;
            mix.whooshPitch = Math.Max(0.3f, 0.75f + 0.5f * shaft01 - 0.15f * big);
            return mix;
        }

        /// <summary>O que soa ao tirar o pé com esta pressão.</summary>
        public TurboLiftSound LiftSound(float boostBar)
        {
            if (!hasTurbo || boostBar < LiftMinBoostBar) return TurboLiftSound.None;
            return hasValve ? TurboLiftSound.BlowOff : TurboLiftSound.Flutter;
        }

        /// <summary>Tamanho do alívio (0..1) pela pressão ao tirar o pé: 2 bar = cheio.</summary>
        public static float LiftSize01(float boostBar)
        {
            return Math.Max(0f, Math.Min(1f, boostBar / 2f));
        }

        /// <summary>Qual dos tamanhos guardados (<see cref="SoundSynth.TurboLiftSizes"/>) usar.</summary>
        public static int LiftSizeIndex(float boostBar)
        {
            float size = LiftSize01(boostBar);
            return size < 0.5f ? 0 : (size < 0.83f ? 1 : 2);
        }

        /// <summary>Duração do flutter guardado num tamanho (s), para abafar os laços enquanto ele toca.</summary>
        public static float FlutterSeconds(int sizeIndex)
        {
            float size = SoundSynth.TurboLiftSizes[Math.Max(0, Math.Min(SoundSynth.TurboLiftSizes.Length - 1, sizeIndex))];
            return 0.55f + 0.85f * size;
        }
    }
}
