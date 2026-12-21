using RachaBrasil.Audio;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O dinamômetro: "puxa" o carro no rolo e desenha as curvas de potência (cv) e torque (kgfm)
    /// por giro, com os picos, a potência na roda e a previsão de tempo na pista de referência.
    ///
    /// O carro aparece preso no rolo, na oficina (<see cref="DynoStage"/>), embaixo do gráfico; os
    /// números ficam ao lado. Nenhum painel fica por cima do carro.
    ///
    /// Medir não gasta peça nem dinheiro, em nenhum modo. Dá para fixar a curva atual como
    /// referência, voltar para a oficina, mexer no carro e comparar as duas.
    /// </summary>
    public sealed class DynoScreen : GameScreen
    {
        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.Dyno; }
        }

        /// <summary>Na puxada no rolo a música baixa, para o motor aparecer.</summary>
        public override float MusicLevel
        {
            get { return App.Sound.DynoPulling ? 0.3f : 1f; }
        }

        public override string BackdropShot
        {
            get { return "dinamometro"; }
        }

        private const float SweepSeconds = 2.4f;

        private static readonly Color32 PlotBack = new Color32(14, 16, 22, 255);
        private static readonly Color32 GridColor = new Color32(40, 45, 58, 255);
        private static readonly Color32 GridStrong = new Color32(62, 68, 84, 255);
        private static readonly Color32 PowerColor = new Color32(255, 204, 41, 255);
        private static readonly Color32 WheelColor = new Color32(150, 120, 40, 255);
        private static readonly Color32 TorqueColor = new Color32(84, 184, 255, 255);
        private static readonly Color32 PinnedPower = new Color32(120, 110, 80, 255);
        private static readonly Color32 PinnedTorque = new Color32(70, 100, 130, 255);
        private static readonly Color32 NeedleColor = new Color32(255, 255, 255, 110);
        private static readonly Color32 BoostMark = new Color32(120, 220, 255, 90);
        private static readonly Color32 NitroPowerColor = new Color32(255, 90, 209, 255);
        private static readonly Color32 NitroWheelColor = new Color32(162, 58, 134, 255);
        private static readonly Color32 NitroTorqueColor = new Color32(180, 140, 255, 255);
        private static readonly Color32 NitroGain = new Color32(255, 90, 209, 56);
        private static readonly Color32 NitroMark = new Color32(255, 90, 209, 140);
        private static readonly Color NitroPowerUi = new Color(1f, 0.353f, 0.82f, 1f);
        private static readonly Color NitroTorqueUi = new Color(0.706f, 0.549f, 1f, 1f);

        private readonly CarBuild build;
        private readonly TrackData track;
        private readonly string modeLabel;

        private VehicleSpec spec;
        private DynoResult dyno;
        private DynoResult pinned;
        private RunResult run201;
        private RunResult run402;
        private RunResult run804;

        private float sweep;
        private bool sweeping;
        /// <summary>Marcha lenta antes da primeira puxada (s): dá tempo de ouvir o motor ligado.</summary>
        private float preRoll;

        // Som: o motor no rolo, com o mesmo som do carro acelerando na pista.
        private float engineRpm;
        private float engineBoostBar;
        private float limiterHold;
        private DynoStage stage;
        /// <summary>Velocidade da roda no rolo (km/h), para a cena e a leitura ao vivo.</summary>
        private float rollerKmh;
        /// <summary>Marcha da puxada × diferencial: a marcha mais perto de 1:1, como num dinamômetro de verdade.</summary>
        private float pullRatio = 1f;
        private bool pulledOnce;
        /// <summary>A puxada atual (ou a última) foi com o nitro aberto. Só com kit instalado.</summary>
        private bool nitroPull;
        /// <summary>Quanto dura a purga do nitro antes da puxada com nitro (s).</summary>
        private const float PurgeSeconds = 0.8f;
        private PixelCanvas canvas;
        private Texture2D texture;
        private bool canvasDirty = true;
        private float rpmMin;
        private float rpmMax;
        private float powerScale;
        private float torqueScale;

        public DynoScreen(CarBuild build, TrackData referenceTrack, string modeLabel)
        {
            this.build = build;
            track = referenceTrack;
            this.modeLabel = modeLabel;
        }

        public override void OnShow()
        {
            TrackData reference = track ?? Database.tracks[0];
            spec = CarPhysicsCalculator.BuildSpec(build, reference);
            dyno = CarPhysicsCalculator.ComputeDyno(spec, 100f);
            pinned = App.GetPinnedDyno(build);

            DriverProfile driver = DriverProfile.Ideal();
            run201 = reference.supports201 ? CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M201, driver, RunOptions.Prediction()) : null;
            run402 = reference.supports402 ? CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M402, driver, RunOptions.Prediction()) : null;
            run804 = reference.supports804 ? CarPhysicsCalculator.SimulateRun(spec, RaceDistance.M804, driver, RunOptions.Prediction()) : null;

            ComputeScales();
            engineRpm = spec.idleRpm;
            engineBoostBar = 0f;
            limiterHold = 0f;
            App.Sound.StartDyno(build, spec);
            pullRatio = PullRatio(spec);
            rollerKmh = 0f;
            pulledOnce = false;
            if (stage != null) stage.Dispose();
            stage = new DynoStage(build, spec.drivetrain);
            // Com kit, a primeira puxada já é com o nitro: mostra as duas curvas.
            StartSweep(dyno.HasNitro);
            preRoll += IdleBeforePull;
        }

        private static float PullRatio(VehicleSpec spec)
        {
            float best = 1f;
            float bestGap = float.MaxValue;
            if (spec.gearRatios != null)
            {
                int count = Mathf.Min(spec.gearCount > 0 ? spec.gearCount : spec.gearRatios.Length, spec.gearRatios.Length);
                for (int i = 0; i < count; i++)
                {
                    float gap = Mathf.Abs(spec.gearRatios[i] - 1f);
                    if (spec.gearRatios[i] > 0f && gap < bestGap)
                    {
                        bestGap = gap;
                        best = spec.gearRatios[i];
                    }
                }
            }

            return Mathf.Max(0.1f, best * Mathf.Max(0.5f, spec.finalDrive));
        }

        /// <summary>Velocidade no rolo (km/h) com o motor nesse giro, na marcha da puxada.</summary>
        private float RollerKmhAt(float rpm)
        {
            return rpm / 60f / pullRatio * 2f * Mathf.PI * Mathf.Max(0.2f, spec.tireRadiusM) * 3.6f;
        }

        private DynoPhase Phase
        {
            get
            {
                if (sweeping) return preRoll > 0f ? DynoPhase.Idle : DynoPhase.Pull;
                if (limiterHold > 0f) return DynoPhase.Limiter;
                return pulledOnce ? DynoPhase.Coast : DynoPhase.Idle;
            }
        }

        /// <summary>Pé embaixo agora (puxando ou batendo no corte): a leitura mostra os valores ao vivo.</summary>
        private bool Live
        {
            get { return (sweeping && preRoll <= 0f) || limiterHold > 0f; }
        }

        /// <summary>O nitro está aberto agora: puxada com nitro, pé embaixo e acima do giro mínimo do kit.</summary>
        private bool NitroLive
        {
            get { return nitroPull && Live && dyno.NitroOpenAt(engineRpm); }
        }

        /// <summary>Purga do kit antes da puxada com nitro (o fim da marcha lenta).</summary>
        private bool Purging
        {
            get { return nitroPull && sweeping && preRoll > 0f && preRoll <= PurgeSeconds; }
        }

        /// <summary>
        /// Nitro para o som do motor no rolo: 0 = fechado, 1 = dose cheia (100% de abertura do kit). O som do
        /// nitro no rolo é o mesmo da pista.
        /// </summary>
        public float Nitro01 { get; private set; }

        public override void OnHide()
        {
            App.Sound.StopDyno();
            if (stage != null) stage.Dispose();
            stage = null;
            if (texture != null) Object.Destroy(texture);
            texture = null;
            canvas = null;
        }

        private void StartSweep(bool withNitro)
        {
            sweep = 0f;
            sweeping = true;
            nitroPull = withNitro && dyno.HasNitro;
            // Com nitro o kit faz a purga antes de puxar.
            preRoll = nitroPull ? PurgeSeconds : 0f;
            limiterHold = 0f;
            canvasDirty = true;
        }

        public override void Update(float deltaTime)
        {
            UpdateEngineSound(deltaTime);
            UpdateStage(deltaTime);
            if (!sweeping) return;
            if (preRoll > 0f)
            {
                preRoll -= deltaTime;
                return;
            }

            sweep += deltaTime / SweepSeconds;
            canvasDirty = true;
            if (sweep >= 1f)
            {
                sweep = 1f;
                sweeping = false;
                pulledOnce = true;
                limiterHold = LimiterSeconds;
            }
        }

        // =====================================================================
        //  SOM DO MOTOR NO ROLO
        // =====================================================================

        private const float IdleBeforePull = 0.6f;
        /// <summary>Quanto tempo o motor bate no corte no fim da puxada, antes de tirar o pé.</summary>
        private const float LimiterSeconds = 0.35f;
        /// <summary>Queda do giro com o pé fora (rpm/s): fração do que falta até a marcha lenta, com um mínimo.</summary>
        private const float CoastDecayPerSec = 2.2f;
        private const float CoastMinRpmPerSec = 700f;

        /// <summary>
        /// Pé embaixo, o giro acompanha a agulha da puxada; no fim bate um instante no corte, tira o
        /// pé e cai até a marcha lenta — o mesmo som do carro acelerando na pista (mesmos laços).
        /// </summary>
        private void UpdateEngineSound(float deltaTime)
        {
            float throttle;
            bool onLimiter = false;
            if (sweeping && preRoll <= 0f)
            {
                throttle = 1f;
                float target = Mathf.Lerp(rpmMin, rpmMax, sweep);
                // Puxar de novo com o giro ainda alto: desce rápido até a agulha em vez de pular.
                engineRpm = target >= engineRpm ? target : Mathf.MoveTowards(engineRpm, target, 8000f * deltaTime);
                bool nitroOpen = nitroPull && dyno.NitroOpenAt(engineRpm);
                engineBoostBar = spec.hasTurbo ? Sample(dyno.rpm, nitroOpen ? dyno.nitroBoostBar : dyno.boostBar, engineRpm) : 0f;
            }
            else if (limiterHold > 0f)
            {
                throttle = 1f;
                onLimiter = true;
                engineRpm = spec.revLimitRpm;
                limiterHold -= deltaTime;
                if (limiterHold <= 0f && spec.hasTurbo && engineBoostBar > 0.3f) App.Sound.Play(Sfx.BlowOff);
            }
            else
            {
                throttle = 0f;
                float fall = Mathf.Max(CoastMinRpmPerSec, (engineRpm - spec.idleRpm) * CoastDecayPerSec) * deltaTime;
                engineRpm = Mathf.MoveTowards(engineRpm, spec.idleRpm, fall);
                engineBoostBar = Mathf.MoveTowards(engineBoostBar, 0f, 3f * deltaTime);
            }

            Nitro01 = NitroLive ? Mathf.Clamp01(build.tune.nitroShotPct / 100f) : 0f;
            // Junção com a frente do som: o SetDyno ganha o último parâmetro nitro01 — passar Nitro01 aqui
            // (App.Sound.SetDyno(engineRpm, throttle, engineBoostBar, onLimiter, Nitro01)), com o mesmo som de nitro da pista.
            App.Sound.SetDyno(engineRpm, throttle, engineBoostBar, onLimiter);
        }

        /// <summary>Rolos acompanham o motor com o pé embaixo; com o pé fora vão parando pelo próprio peso.</summary>
        private void UpdateStage(float deltaTime)
        {
            if (Live)
                rollerKmh = RollerKmhAt(engineRpm);
            else
                rollerKmh = Mathf.MoveTowards(rollerKmh, 0f, Mathf.Max(25f, rollerKmh * 1.1f) * deltaTime);
            if (stage != null)
            {
                stage.Purging = Purging;
                stage.NitroOpen = NitroLive;
                stage.Tick(deltaTime, Phase, rollerKmh);
            }
        }

        public override void OnConfirm()
        {
            StartSweep(dyno.HasNitro);
        }

        private void ComputeScales()
        {
            rpmMin = dyno.rpm[0];
            rpmMax = dyno.rpm[dyno.rpm.Length - 1];
            float power = dyno.HasNitro ? Mathf.Max(dyno.peakPowerCv, dyno.peakNitroPowerCv) : dyno.peakPowerCv;
            float torque = dyno.HasNitro ? Mathf.Max(dyno.peakTorqueKgfm, dyno.peakNitroTorqueKgfm) : dyno.peakTorqueKgfm;
            if (pinned != null && pinned.rpm != null && pinned.rpm.Length > 1)
            {
                rpmMin = Mathf.Min(rpmMin, pinned.rpm[0]);
                rpmMax = Mathf.Max(rpmMax, pinned.rpm[pinned.rpm.Length - 1]);
                power = Mathf.Max(power, pinned.peakPowerCv);
                torque = Mathf.Max(torque, pinned.peakTorqueKgfm);
            }

            powerScale = NiceCeiling(power * 1.08f);
            torqueScale = NiceCeiling(torque * 1.08f);
        }

        /// <summary>Arredonda para cima num número "redondo" divisível por 5 (as 5 linhas da grade).</summary>
        private static float NiceCeiling(float value)
        {
            value = Mathf.Max(value, 5f);
            float magnitude = Mathf.Pow(10f, Mathf.Floor(Mathf.Log10(value)));
            float normalized = value / magnitude;
            float nice;
            if (normalized <= 1f) nice = 1f;
            else if (normalized <= 1.5f) nice = 1.5f;
            else if (normalized <= 2f) nice = 2f;
            else if (normalized <= 2.5f) nice = 2.5f;
            else if (normalized <= 3f) nice = 3f;
            else if (normalized <= 4f) nice = 4f;
            else if (normalized <= 5f) nice = 5f;
            else if (normalized <= 7.5f) nice = 7.5f;
            else nice = 10f;
            return nice * magnitude;
        }

        // =====================================================================
        //  TELA
        // =====================================================================

        public override void Draw()
        {
            Rect area = ContentArea;

            // Números à direita; à esquerda o gráfico em cima e o carro no rolo embaixo, sem se cobrirem.
            float sideWidth = Mathf.Min(330f, area.width * 0.32f);
            float leftWidth = area.width - sideWidth - 14f;
            float graphHeight = Mathf.Round(area.height * 0.5f);
            var graph = new Rect(area.x, area.y, leftWidth, graphHeight);
            var carZone = new Rect(area.x, graph.yMax + 8f, leftWidth, area.yMax - graph.yMax - 8f);
            var side = new Rect(graph.xMax + 14f, area.y, sideWidth, area.height);

            if (stage != null) stage.Draw(new Rect(0f, 0f, Ui.Width, Ui.Height), carZone);
            App.Header("DINAMÔMETRO", build.car.NameWithYear + " · " + modeLabel + " · medir não gasta peça nem dinheiro");

            DrawGraph(graph);
            DrawReadout(side);
        }

        private void DrawGraph(Rect rect)
        {
            // Vidro meio transparente: a parede da oficina aparece por trás.
            UiSkin.Glow(new Rect(rect.x, rect.y + 3f, rect.width, rect.height), new Color(0f, 0f, 0f, 0.35f), 12f);
            UiSkin.Gradient(rect, new Color(0.105f, 0.155f, 0.265f, 0.88f), new Color(0.055f, 0.085f, 0.155f, 0.88f), UiSkin.Radius);
            UiSkin.Stroke(rect, UiTheme.Line, 1f, UiSkin.Radius);
            var plot = new Rect(rect.x + 58f, rect.y + 40f, rect.width - 122f, rect.height - 92f);

            // Legenda.
            float lx = plot.x;
            bool nitro = dyno.HasNitro;
            Legend(ref lx, rect.y + 10f, UiTheme.Yellow, "Potência (cv)");
            Legend(ref lx, rect.y + 10f, new Color(0.59f, 0.47f, 0.16f, 1f), nitro ? "Na roda" : "Potência na roda");
            Legend(ref lx, rect.y + 10f, UiTheme.Blue, "Torque (kgfm)");
            if (nitro)
            {
                Legend(ref lx, rect.y + 10f, NitroPowerUi, "cv com nitro");
                Legend(ref lx, rect.y + 10f, NitroTorqueUi, "kgfm com nitro");
            }

            if (pinned != null) Legend(ref lx, rect.y + 10f, new Color(0.45f, 0.43f, 0.36f, 1f), nitro ? "Referência" : "Referência fixada");

            // Grade e curvas vão numa textura de pixels (metade da resolução: pixel "duro").
            int width = Mathf.Max(32, Mathf.RoundToInt(plot.width * 0.5f));
            int height = Mathf.Max(32, Mathf.RoundToInt(plot.height * 0.5f));
            if (canvas == null || canvas.Width != width || canvas.Height != height)
            {
                canvas = new PixelCanvas(width, height);
                if (texture != null) Object.Destroy(texture);
                texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.hideFlags = HideFlags.HideAndDontSave;
                canvasDirty = true;
            }

            if (canvasDirty)
            {
                canvasDirty = false;
                Paint();
                texture.SetPixels32(canvas.Pixels);
                texture.Apply(false, false);
            }

            Ui.Image(plot, texture);
            Ui.Outline(plot, UiTheme.Line, 1f);

            // Eixos.
            for (int i = 0; i <= 5; i++)
            {
                float fraction = i / 5f;
                float y = plot.yMax - plot.height * fraction;
                Ui.Label(new Rect(rect.x + 4f, y - 10f, 50f, 20f), Mathf.RoundToInt(powerScale * fraction).ToString(), 12, UiTheme.Yellow,
                    TextAnchor.MiddleRight);
                Ui.Label(new Rect(plot.xMax + 6f, y - 10f, 54f, 20f), Num(torqueScale * fraction, torqueScale < 20f ? 1 : 0), 12, UiTheme.Blue,
                    TextAnchor.MiddleLeft);
            }

            Ui.Label(new Rect(rect.x + 4f, plot.y - 26f, 50f, 18f), "cv", 12, UiTheme.Yellow, TextAnchor.MiddleRight);
            Ui.Label(new Rect(plot.xMax + 6f, plot.y - 26f, 54f, 18f), "kgfm", 12, UiTheme.Blue, TextAnchor.MiddleLeft);

            int firstMark = Mathf.CeilToInt(rpmMin / 1000f);
            int lastMark = Mathf.FloorToInt(rpmMax / 1000f);
            for (int mark = firstMark; mark <= lastMark; mark++)
            {
                float x = plot.x + plot.width * Mathf.InverseLerp(rpmMin, rpmMax, mark * 1000f);
                Ui.Label(new Rect(x - 30f, plot.yMax + 4f, 60f, 18f), mark.ToString(), 12, UiTheme.TextDim, TextAnchor.MiddleCenter);
            }

            Ui.Label(new Rect(plot.x, plot.yMax + 22f, plot.width, 18f), "giro (× 1000 rpm)", 11, UiTheme.TextFaint, TextAnchor.MiddleCenter, false);

            // Onde o kit abre.
            if (nitroPull)
            {
                float mx = plot.x + plot.width * Mathf.InverseLerp(rpmMin, rpmMax, dyno.nitroMinRpm);
                Ui.Label(new Rect(mx + 6f, plot.yMax - 22f, 200f, 18f), "nitro abre a " + Mathf.RoundToInt(dyno.nitroMinRpm) + " rpm", 12,
                    NitroPowerUi, TextAnchor.MiddleLeft, false);
            }

            // Picos depois da puxada (durante ela, a leitura ao vivo fica no painel do lado).
            if (!sweeping)
            {
                PeakLabel(plot, dyno.peakPowerRpm, dyno.peakPowerCv / powerScale, Mathf.RoundToInt(dyno.peakPowerCv) + " cv", UiTheme.Yellow, nitroPull);
                PeakLabel(plot, dyno.peakTorqueRpm, dyno.peakTorqueKgfm / torqueScale, Num(dyno.peakTorqueKgfm, 1) + " kgfm", UiTheme.Blue, nitroPull);
                if (nitroPull)
                {
                    PeakLabel(plot, dyno.peakNitroPowerRpm, dyno.peakNitroPowerCv / powerScale,
                        Mathf.RoundToInt(dyno.peakNitroPowerCv) + " cv com nitro", NitroPowerUi, false);
                    PeakLabel(plot, dyno.peakNitroTorqueRpm, dyno.peakNitroTorqueKgfm / torqueScale,
                        Num(dyno.peakNitroTorqueKgfm, 1) + " kgfm com nitro", NitroTorqueUi, false);
                }
            }
        }

        private void Legend(ref float x, float y, Color color, string text)
        {
            Ui.Box(new Rect(x, y + 7f, 18f, 5f), color);
            float width = text.Length * 7.4f + 14f;
            Ui.Label(new Rect(x + 24f, y, width, 20f), text, 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            x += width + 34f;
        }

        private void PeakLabel(Rect plot, float rpm, float fraction, string text, Color color, bool below)
        {
            float x = plot.x + plot.width * Mathf.InverseLerp(rpmMin, rpmMax, rpm);
            float y = plot.yMax - plot.height * Mathf.Clamp01(fraction);
            Ui.Box(new Rect(x - 4f, y - 4f, 8f, 8f), color);
            float width = Mathf.Max(120f, Ui.TextWidth(text, 15) + 12f);
            float labelX = Mathf.Clamp(x - width * 0.5f, plot.x + 4f, plot.xMax - width - 4f);
            float labelY = below ? Mathf.Min(plot.yMax - 24f, y + 8f) : Mathf.Max(plot.y + 2f, y - 28f);
            Ui.Shadowed(new Rect(labelX, labelY, width, 22f), text, 15, color, TextAnchor.MiddleCenter);
        }

        // ------------------------------------------------------------- pintura

        private void Paint()
        {
            canvas.Clear(PlotBack);
            int w = canvas.Width;
            int h = canvas.Height;

            for (int i = 1; i < 5; i++)
            {
                int y = Mathf.RoundToInt((h - 1) * i / 5f);
                canvas.FillRect(0, y, w, 1, GridColor);
            }

            int firstMark = Mathf.CeilToInt(rpmMin / 1000f);
            int lastMark = Mathf.FloorToInt(rpmMax / 1000f);
            for (int mark = firstMark; mark <= lastMark; mark++)
            {
                int x = Mathf.RoundToInt((w - 1) * Mathf.InverseLerp(rpmMin, rpmMax, mark * 1000f));
                canvas.FillRect(x, 0, 1, h, GridStrong);
            }

            // Onde a turbina enche (pressão cheia).
            if (spec.hasTurbo && dyno.fullBoostRpm > rpmMin && dyno.fullBoostRpm < rpmMax)
            {
                int x = Mathf.RoundToInt((w - 1) * Mathf.InverseLerp(rpmMin, rpmMax, dyno.fullBoostRpm));
                for (int y = 0; y < h; y += 4) canvas.BlendRect(x, y, 1, 2, BoostMark);
            }

            if (pinned != null && pinned.rpm != null && pinned.rpm.Length > 1)
            {
                Curve(pinned.rpm, pinned.powerCv, powerScale, PinnedPower, 1f, 1);
                Curve(pinned.rpm, pinned.torqueKgfm, torqueScale, PinnedTorque, 1f, 1);
            }

            // Puxada com nitro: a curva sem nitro fica inteira para comparar, e a com nitro sobe a partir do giro
            // em que o kit abre, com a área do ganho pintada.
            float baseProgress = nitroPull ? 1f : sweep;
            if (nitroPull) PaintNitroGain(w, h);

            Curve(dyno.rpm, dyno.wheelPowerCv, powerScale, WheelColor, baseProgress, 1);
            Curve(dyno.rpm, dyno.torqueKgfm, torqueScale, TorqueColor, baseProgress, 2);
            Curve(dyno.rpm, dyno.powerCv, powerScale, PowerColor, baseProgress, 2);

            if (nitroPull)
            {
                float from = dyno.nitroMinRpm;
                Curve(dyno.rpm, dyno.nitroWheelPowerCv, powerScale, NitroWheelColor, sweep, 1, from);
                Curve(dyno.rpm, dyno.nitroTorqueKgfm, torqueScale, NitroTorqueColor, sweep, 2, from);
                Curve(dyno.rpm, dyno.nitroPowerCv, powerScale, NitroPowerColor, sweep, 2, from);
            }

            if (sweeping)
            {
                int x = Mathf.RoundToInt((w - 1) * sweep);
                canvas.BlendRect(x, 0, 1, h, NeedleColor);
            }
        }

        /// <summary>
        /// Linha tracejada onde o kit abre, o degrau das curvas nesse giro e a área entre a potência sem e com
        /// nitro, até a agulha.
        /// </summary>
        private void PaintNitroGain(int w, int h)
        {
            float from = dyno.nitroMinRpm;
            int markX = Mathf.RoundToInt((w - 1) * Mathf.InverseLerp(rpmMin, rpmMax, from));
            for (int y = 0; y < h; y += 4) canvas.BlendRect(markX, y, 1, 2, NitroMark);

            float limitRpm = Mathf.Lerp(rpmMin, rpmMax, sweep);
            if (limitRpm < from) return;
            int lastX = Mathf.RoundToInt((w - 1) * Mathf.InverseLerp(rpmMin, rpmMax, limitRpm));
            for (int x = markX; x <= lastX; x++)
            {
                float rpm = Mathf.Lerp(rpmMin, rpmMax, x / (float)Mathf.Max(1, w - 1));
                if (rpm < from) continue;
                int low = Mathf.RoundToInt((h - 1) * Mathf.Clamp01(Sample(dyno.rpm, dyno.powerCv, rpm) / powerScale));
                int high = Mathf.RoundToInt((h - 1) * Mathf.Clamp01(Sample(dyno.rpm, dyno.nitroPowerCv, rpm) / powerScale));
                if (high > low) canvas.BlendRect(x, low, 1, high - low, NitroGain);
            }

            // Degrau: o nitro entra de uma vez no giro mínimo.
            Step(markX, Sample(dyno.rpm, dyno.powerCv, from) / powerScale, Sample(dyno.rpm, dyno.nitroPowerCv, from) / powerScale, h,
                NitroPowerColor);
            Step(markX, Sample(dyno.rpm, dyno.torqueKgfm, from) / torqueScale, Sample(dyno.rpm, dyno.nitroTorqueKgfm, from) / torqueScale, h,
                NitroTorqueColor);
        }

        private void Step(int x, float fromFraction, float toFraction, int h, Color32 color)
        {
            int low = Mathf.RoundToInt((h - 1) * Mathf.Clamp01(Mathf.Min(fromFraction, toFraction)));
            int high = Mathf.RoundToInt((h - 1) * Mathf.Clamp01(Mathf.Max(fromFraction, toFraction)));
            canvas.FillRect(x, low, 1, high - low + 1, color);
        }

        /// <summary>
        /// Traça a curva até a fração <paramref name="progress"/> da faixa de giro, a partir de
        /// <paramref name="fromRpm"/> (a curva com nitro começa no giro em que o kit abre).
        /// </summary>
        private void Curve(float[] rpm, float[] values, float scale, Color32 color, float progress, int thickness,
            float fromRpm = float.MinValue)
        {
            if (rpm == null || values == null || rpm.Length < 2 || scale <= 0f) return;
            int w = canvas.Width;
            int h = canvas.Height;
            float limitRpm = Mathf.Lerp(rpmMin, rpmMax, progress);
            if (limitRpm < fromRpm) return;

            int previousX = 0;
            int previousY = 0;
            bool hasPrevious = false;
            for (int i = 0; i < rpm.Length; i++)
            {
                float pointRpm = rpm[i];
                float value = values[i];
                bool last = false;
                if (pointRpm < fromRpm) continue;
                if (pointRpm > limitRpm)
                {
                    if (i == 0 || rpm[i - 1] < fromRpm) break;
                    // Último pedaço: interpola até a agulha.
                    float t = Mathf.InverseLerp(rpm[i - 1], rpm[i], limitRpm);
                    value = Mathf.Lerp(values[i - 1], values[i], t);
                    pointRpm = limitRpm;
                    last = true;
                }

                int x = Mathf.RoundToInt((w - 1) * Mathf.InverseLerp(rpmMin, rpmMax, pointRpm));
                int y = Mathf.RoundToInt((h - 1) * Mathf.Clamp01(value / scale));
                if (hasPrevious)
                {
                    for (int offset = 0; offset < thickness; offset++)
                        canvas.Line(previousX, previousY + offset, x, y + offset, color);
                }

                previousX = x;
                previousY = y;
                hasPrevious = true;
                if (last) break;
            }
        }

        private static float Sample(float[] rpm, float[] values, float at)
        {
            if (rpm == null || rpm.Length == 0) return 0f;
            if (at <= rpm[0]) return values[0];
            for (int i = 1; i < rpm.Length; i++)
            {
                if (at <= rpm[i])
                    return Mathf.Lerp(values[i - 1], values[i], Mathf.InverseLerp(rpm[i - 1], rpm[i], at));
            }

            return values[values.Length - 1];
        }

        // =====================================================================
        //  LEITURAS (lado direito)
        // =====================================================================

        private void DrawReadout(Rect rect)
        {
            bool live = Live;
            bool nitroLive = NitroLive;
            Rect inner = Ui.Panel(rect, nitroLive ? "AO VIVO · NITRO ABERTO" : live ? "LEITURA AO VIVO" : Purging ? "PURGA DO NITRO" :
                sweeping ? "MARCHA LENTA" : "RESULTADO");
            float y = inner.y - 4f;
            float w = inner.width;

            if (live || sweeping)
            {
                // Pé embaixo: giro, potência, torque e velocidade no rolo na hora.
                float basePower = live ? Sample(dyno.rpm, dyno.powerCv, engineRpm) : 0f;
                float power = nitroLive ? Sample(dyno.rpm, dyno.nitroPowerCv, engineRpm) : basePower;
                float torque = live ? Sample(dyno.rpm, nitroLive ? dyno.nitroTorqueKgfm : dyno.torqueKgfm, engineRpm) : 0f;
                Ui.Label(new Rect(inner.x, y, w, 18f), "POTÊNCIA", 11, UiTheme.TextDim);
                y += 18f;
                string powerText = Mathf.RoundToInt(power) + " cv";
                Ui.Label(new Rect(inner.x, y, w, 44f), powerText, 36, nitroLive ? NitroPowerUi : UiTheme.Yellow);
                if (nitroLive)
                {
                    // Etiqueta do quanto o nitro está somando agora.
                    string gain = "NITRO +" + Mathf.RoundToInt(power - basePower);
                    float chipX = inner.x + Ui.TextWidth(powerText, 36) + 12f;
                    float chipW = Ui.TextWidth(gain, 13) + 18f;
                    if (chipX + chipW <= inner.xMax)
                    {
                        var chip = new Rect(chipX, y + 11f, chipW, 22f);
                        UiSkin.Fill(chip, new Color(1f, 0.353f, 0.82f, 0.18f), 6f);
                        UiSkin.Stroke(chip, NitroPowerUi, 1f, 6f);
                        Ui.Label(chip, gain, 13, NitroPowerUi, TextAnchor.MiddleCenter);
                    }
                }

                y += 44f;
                Ui.Label(new Rect(inner.x, y, w, 20f),
                    "a " + Mathf.RoundToInt(engineRpm / 50f) * 50 + " rpm · " + Mathf.RoundToInt(rollerKmh) + " km/h no rolo", 13,
                    UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                y += 30f;

                Ui.Label(new Rect(inner.x, y, w, 18f), "TORQUE", 11, UiTheme.TextDim);
                y += 18f;
                Ui.Label(new Rect(inner.x, y, w, 44f), Num(torque, 1) + " kgfm", 36, nitroLive ? NitroTorqueUi : UiTheme.Blue);
                y += 44f;
                float lean = nitroLive ? Sample(dyno.rpm, dyno.nitroLean, engineRpm) : 0f;
                if (lean > 0.02f)
                    Ui.Label(new Rect(inner.x, y, w, 20f), "mistura pobre no nitro: bicos no limite", 13, UiTheme.Red, TextAnchor.MiddleLeft, false);
                else
                    Ui.Label(new Rect(inner.x, y, w, 20f), spec.hasTurbo ? "pressão " + Num(engineBoostBar, 2) + " bar" : "aspirado", 13,
                        UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                y += 28f;
            }
            else
            {
                DrawPeaks(inner, ref y, w);
            }

            DrawDetails(rect, inner, y, w);
        }

        private void DrawPeaks(Rect inner, ref float y, float w)
        {
            Ui.Label(new Rect(inner.x, y, w, 18f), "POTÊNCIA MÁXIMA", 11, UiTheme.TextDim);
            y += 18f;
            bool nitro = nitroPull;
            string powerText = Mathf.RoundToInt(dyno.peakPowerCv) + " cv";
            Ui.Label(new Rect(inner.x, y, w, 44f), powerText, 36, UiTheme.Yellow);
            if (nitro) NitroBeside(inner, y, powerText, "· " + Mathf.RoundToInt(dyno.peakNitroPowerCv) + " cv com nitro", NitroPowerUi);
            y += 44f;
            Ui.Label(new Rect(inner.x, y, w, 20f),
                "a " + Mathf.RoundToInt(dyno.peakPowerRpm / 50f) * 50 + " rpm · " + Mathf.RoundToInt(dyno.peakWheelPowerCv) +
                (nitro ? " / " + Mathf.RoundToInt(dyno.peakNitroWheelPowerCv) : "") + " cv na roda", 13,
                UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 30f;

            Ui.Label(new Rect(inner.x, y, w, 18f), "TORQUE MÁXIMO", 11, UiTheme.TextDim);
            y += 18f;
            string torqueText = Num(dyno.peakTorqueKgfm, 1) + " kgfm";
            Ui.Label(new Rect(inner.x, y, w, 44f), torqueText, 36, UiTheme.Blue);
            if (nitro) NitroBeside(inner, y, torqueText, "· " + Num(dyno.peakNitroTorqueKgfm, 1) + " com nitro", NitroTorqueUi);
            y += 44f;
            Ui.Label(new Rect(inner.x, y, w, 20f), "a " + Mathf.RoundToInt(dyno.peakTorqueRpm / 50f) * 50 + " rpm" +
                (nitro ? " · com nitro a " + Mathf.RoundToInt(dyno.peakNitroTorqueRpm / 50f) * 50 + " rpm" : ""), 13, UiTheme.TextDim,
                TextAnchor.MiddleLeft, false);
            y += 28f;
        }

        /// <summary>O pico com nitro ao lado do número grande; desce para baixo dele se não couber.</summary>
        private void NitroBeside(Rect inner, float y, string bigText, string text, Color color)
        {
            float x = inner.x + Ui.TextWidth(bigText, 36) + 8f;
            float width = Ui.TextWidth(text, 18) + 4f;
            if (x + width > inner.xMax) x = inner.xMax - width;
            Ui.Label(new Rect(x, y + 12f, width, 26f), text, 18, color);
        }

        private void DrawDetails(Rect rect, Rect inner, float y, float w)
        {

            if (spec.hasTurbo)
            {
                UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "Pressão máxima", Num(dyno.peakBoostBar, 2) + " bar", UiTheme.Text, 14);
                y += 21f;
                UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "Turbina cheia a",
                    dyno.fullBoostRpm > 0f ? Mathf.RoundToInt(dyno.fullBoostRpm / 50f) * 50 + " rpm" : "não enche", UiTheme.Text, 14);
                y += 21f;
            }

            if (dyno.HasNitro)
            {
                UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "Nitro, abre a " + Mathf.RoundToInt(dyno.nitroMinRpm) + " rpm",
                    (spec.nitroWet ? "molhado " : "seco ") + Mathf.RoundToInt(dyno.nitroShotCv) + " cv", NitroPowerUi, 14);
                y += 21f;
            }

            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "Corte de giro", Mathf.RoundToInt(spec.revLimitRpm) + " rpm", UiTheme.Text, 14);
            y += 21f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "Peso / potência",
                Num(spec.massKg / Mathf.Max(1f, dyno.peakPowerCv), 2) + " kg/cv" +
                (dyno.HasNitro ? " (" + Num(spec.massKg / Mathf.Max(1f, dyno.peakNitroPowerCv), 2) + " c/ nitro)" : ""), UiTheme.Text, 14);
            y += 29f;

            if (pinned != null)
            {
                float powerDelta = dyno.peakPowerCv - pinned.peakPowerCv;
                float torqueDelta = dyno.peakTorqueKgfm - pinned.peakTorqueKgfm;
                Ui.Box(new Rect(inner.x, y, w, 46f), UiTheme.PanelDark);
                Ui.Label(new Rect(inner.x + 10f, y + 3f, w - 20f, 18f), "CONTRA A REFERÊNCIA", 11, UiTheme.TextDim);
                Ui.Label(new Rect(inner.x + 10f, y + 21f, w - 20f, 22f), Signed(powerDelta, 0, " cv") + " · " + Signed(torqueDelta, 1, " kgfm"), 15,
                    powerDelta >= 0f ? UiTheme.Green : UiTheme.Red);
                y += 54f;
            }

            TrackData reference = track ?? Database.tracks[0];
            Ui.Label(new Rect(inner.x, y, w, 18f), "PREVISÃO · " + reference.displayName.ToUpper(), 11, UiTheme.Yellow);
            y += 20f;
            if (run201 != null)
            {
                UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "201 m", RunText(run201), UiTheme.Text, 14);
                y += 21f;
            }

            if (run402 != null)
            {
                UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "402 m", RunText(run402), UiTheme.Text, 14);
                y += 21f;
            }

            if (run804 != null)
            {
                UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "804 m", RunText(run804), UiTheme.Text, 14);
                y += 21f;
            }

            float by = rect.yMax - 112f;
            if (dyno.HasNitro)
            {
                // Com kit: puxar com o nitro aberto (a partir do giro mínimo) ou sem ele.
                float half = (w - 8f) * 0.5f;
                if (Ui.Button(new Rect(inner.x, by, half, 46f), sweeping && nitroPull ? "PUXANDO..." : "COM NITRO", ButtonKind.Primary, !sweeping, 15,
                        UiIcon.Bottle))
                    StartSweep(true);
                if (Ui.Button(new Rect(inner.x + half + 8f, by, half, 46f), sweeping && !nitroPull ? "PUXANDO..." : "SEM NITRO", ButtonKind.Normal,
                        !sweeping, 15, UiIcon.Gauge))
                    StartSweep(false);
            }
            else if (Ui.Button(new Rect(inner.x, by, w, 46f), sweeping ? "PUXANDO..." : "PUXAR DE NOVO", ButtonKind.Primary, !sweeping,
                         icon: UiIcon.Gauge))
                StartSweep(false);

            if (Ui.Button(new Rect(inner.x, by + 54f, w, 44f), pinned == null ? "FIXAR COMO REFERÊNCIA" : "TROCAR A REFERÊNCIA POR ESTA",
                    ButtonKind.Normal, true, 14))
            {
                App.SetPinnedDyno(build, dyno);
                pinned = dyno;
                ComputeScales();
                canvasDirty = true;
                App.Toast("Curva fixada. Mexa no carro na oficina e volte para comparar.", UiTheme.Text, 3.5f);
            }
        }

        private static string RunText(RunResult run)
        {
            return run.finished ? Num(run.elapsedTime, 3) + " s · " + Num(run.trapSpeedKmh, 0) + " km/h" : "não completa";
        }
    }
}
