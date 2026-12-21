using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>Os canais que o datalogger grava, na ordem em que a tela os oferece.</summary>
    public enum LogChannel
    {
        Rpm = 0,
        Speed = 1,
        Boost = 2,
        Lambda = 3,
        Timing = 4,
        Knock = 5,
        Injector = 6,
        Slip = 7,
        Torque = 8,
        Gear = 9,
        Accel = 10,
        TireTemp = 11
    }

    /// <summary>O que estava ligado no instante da amostra (faixas coloridas embaixo do gráfico).</summary>
    [Flags]
    public enum LogFlags
    {
        None = 0,
        /// <summary>No corte de giro (limitador).</summary>
        Limiter = 1,
        /// <summary>Rotação por tempo cortando.</summary>
        TimeCut = 2,
        /// <summary>Segurando no 2-step.</summary>
        TwoStep = 4,
        /// <summary>Trocando de marcha.</summary>
        Shifting = 8,
        /// <summary>Embreagem patinando.</summary>
        ClutchSlip = 16,
        /// <summary>Pneu patinando (escorregamento acima do pico do pneu + 5%).</summary>
        WheelSpin = 32,
        /// <summary>Frente levantando.</summary>
        FrontLift = 64,
        /// <summary>Controle de tração ativo atuando (atraso de ponto, corte ou pressão).</summary>
        TractionControl = 128
    }

    /// <summary>Uma amostra do datalogger.</summary>
    [Serializable]
    public struct RunLogSample
    {
        /// <summary>Segundos desde a largada (negativo = ainda alinhado).</summary>
        public float time;
        public float distanceM;
        public float speedKmh;
        public float rpm;
        public int gear;
        public float boostBar;
        public float lambda;
        /// <summary>Ponto de ignição em graus antes do PMS (já com 2-step e ponto por tempo).</summary>
        public float timingDeg;
        /// <summary>Graus além do limite de detonação (positivo = detonando).</summary>
        public float knockDeg;
        /// <summary>Uso dos bicos (1 = 100%).</summary>
        public float injectorDuty;
        /// <summary>Patinação do pneu (0,10 = 10%).</summary>
        public float slip;
        /// <summary>Torque que o motor entrega (já com corte e limitador).</summary>
        public float torqueKgfm;
        public float accelG;
        public float tireTemp01;
        public LogFlags flags;

        public bool Has(LogFlags flag)
        {
            return (flags & flag) != 0;
        }
    }

    public enum RunLogEventType
    {
        Launch = 0,
        Shift = 1,
        SixtyFeet = 2,
        Eighth = 3,
        Finish = 4,
        Symptom = 5,
        Failure = 6
    }

    /// <summary>Marca no tempo: largada, troca, 60 pés, 201 m, chegada, aviso e quebra.</summary>
    [Serializable]
    public struct RunLogEvent
    {
        public float time;
        public RunLogEventType type;
        /// <summary>Marcha nova (troca), giro da troca, etc.</summary>
        public float value;
        public float rpm;
    }

    /// <summary>
    /// Gravação de uma puxada (real ou simulada), como o datalogger do módulo: canais amostrados a
    /// cada <see cref="RunLogger.SampleIntervalSec"/> e as marcas da puxada.
    /// </summary>
    public sealed class RunLog
    {
        public string carName;
        public string trackName;
        public RaceDistance distance;
        /// <summary>Puxada calculada com o piloto ideal (simulação), não pilotada.</summary>
        public bool simulated;
        /// <summary>Texto curto da origem ("Corrida Rápida", "Simulação"...).</summary>
        public string source;
        /// <summary>Número da gravação na sessão de jogo (1, 2, 3...).</summary>
        public int number;

        public bool finished;
        public bool broken;
        public FailureType failure;
        /// <summary>ET da pista (a partir do rollout). -1 se não completou.</summary>
        public float elapsedTime = -1f;
        public float time60ft = -1f;
        public float time201 = -1f;
        public float trapSpeedKmh;
        public float launchRpm;
        public bool launchedOnTwoStep;

        public float revLimitRpm;
        public float twoStepRpm;
        public bool hasTurbo;
        public bool ecuActive;
        public int gearCount;

        public readonly List<RunLogSample> samples = new List<RunLogSample>();
        public readonly List<RunLogEvent> events = new List<RunLogEvent>();

        public int Count
        {
            get { return samples.Count; }
        }

        public float StartTime
        {
            get { return samples.Count > 0 ? samples[0].time : 0f; }
        }

        public float EndTime
        {
            get { return samples.Count > 0 ? samples[samples.Count - 1].time : 0f; }
        }

        /// <summary>Valor de um canal numa amostra.</summary>
        public static float Value(RunLogSample sample, LogChannel channel)
        {
            switch (channel)
            {
                case LogChannel.Rpm: return sample.rpm;
                case LogChannel.Speed: return sample.speedKmh;
                case LogChannel.Boost: return sample.boostBar;
                case LogChannel.Lambda: return sample.lambda;
                case LogChannel.Timing: return sample.timingDeg;
                case LogChannel.Knock: return sample.knockDeg;
                case LogChannel.Injector: return sample.injectorDuty * 100f;
                case LogChannel.Slip: return sample.slip * 100f;
                case LogChannel.Torque: return sample.torqueKgfm;
                case LogChannel.Gear: return sample.gear;
                case LogChannel.Accel: return sample.accelG;
                case LogChannel.TireTemp: return sample.tireTemp01 * 100f;
                default: return 0f;
            }
        }

        /// <summary>Índice da amostra mais perto do instante <paramref name="time"/>.</summary>
        public int IndexAt(float time)
        {
            int count = samples.Count;
            if (count == 0) return -1;
            int lo = 0, hi = count - 1;
            while (hi - lo > 1)
            {
                int mid = (lo + hi) / 2;
                if (samples[mid].time <= time) lo = mid;
                else hi = mid;
            }

            return Mathf.Abs(samples[hi].time - time) < Mathf.Abs(samples[lo].time - time) ? hi : lo;
        }

        /// <summary>A amostra mais perto do instante, ou uma vazia sem gravação.</summary>
        public RunLogSample SampleAt(float time)
        {
            int index = IndexAt(time);
            return index >= 0 ? samples[index] : default(RunLogSample);
        }

        /// <summary>Faixa (mínimo e máximo) de um canal entre dois instantes.</summary>
        public void Range(LogChannel channel, float fromTime, float toTime, out float min, out float max)
        {
            min = float.MaxValue;
            max = float.MinValue;
            for (int i = 0; i < samples.Count; i++)
            {
                RunLogSample sample = samples[i];
                if (sample.time < fromTime || sample.time > toTime) continue;
                float v = Value(sample, channel);
                if (v < min) min = v;
                if (v > max) max = v;
            }

            if (min > max)
            {
                min = 0f;
                max = 1f;
            }
        }

        /// <summary>Máximo de um canal depois da largada (para o resumo).</summary>
        public float MaxAfterLaunch(LogChannel channel)
        {
            float min, max;
            Range(channel, 0f, float.MaxValue, out min, out max);
            return max;
        }

        /// <summary>Mínimo de um canal depois da largada (para o resumo).</summary>
        public float MinAfterLaunch(LogChannel channel)
        {
            float min, max;
            Range(channel, 0f, float.MaxValue, out min, out max);
            return min;
        }

        /// <summary>Segundos com uma marca ligada depois da largada (ex.: tempo patinando).</summary>
        public float SecondsWith(LogFlags flag)
        {
            float total = 0f;
            for (int i = 1; i < samples.Count; i++)
            {
                if (samples[i].time <= 0f || !samples[i].Has(flag)) continue;
                total += samples[i].time - samples[i - 1].time;
            }

            return total;
        }
    }

    /// <summary>
    /// Grava a puxada passo a passo: chame <see cref="Record"/> depois de cada passo da física.
    /// Não mexe no estado: só lê, e os números da corrida continuam os mesmos com ou sem gravação.
    /// </summary>
    public sealed class RunLogger
    {
        /// <summary>Uma amostra a cada 20 ms (50 por segundo), como um datalogger comum.</summary>
        public const float SampleIntervalSec = 0.02f;
        /// <summary>Quanto do alinhamento (2-step enchendo a turbina) fica antes da largada.</summary>
        public const float PreLaunchKeepSec = 2f;
        /// <summary>Quanto continua gravando depois da chegada (a tirada do pé e a freada).</summary>
        public const float AfterFinishSec = 1f;

        private readonly VehicleSpec spec;
        private float clock;
        private float nextSampleClock;
        private bool launched;
        private float launchClock;
        private int lastGear = 1;
        private int lastSymptom;
        private bool had60, had201, hadFinish, hadFailure;
        private float finishTime = -1f;

        public RunLog Log { get; private set; }

        public bool Done { get; private set; }

        public RunLogger(VehicleSpec s, string carName, string trackName, RaceDistance distance, bool simulated, string source)
        {
            spec = s;
            Log = new RunLog
            {
                carName = carName,
                trackName = trackName,
                distance = distance,
                simulated = simulated,
                source = source,
                revLimitRpm = s.revLimitRpm,
                twoStepRpm = s.hasTwoStep ? s.twoStepRpm : 0f,
                hasTurbo = s.hasTurbo,
                ecuActive = s.ecuActive,
                gearCount = s.gearCount
            };
        }

        /// <summary>Grava o estado depois de um passo de <paramref name="dt"/> segundos.</summary>
        public void Record(RunState st, float dt)
        {
            if (Done || st == null) return;
            clock += dt;

            if (!launched && st.launched)
            {
                launched = true;
                launchClock = clock;
                Log.launchRpm = st.launchRpm;
                Log.launchedOnTwoStep = st.launchedOnTwoStep;
                // O alinhamento foi gravado no relógio próprio: passa a contar a partir da largada e
                // fica só o final dele.
                for (int i = Log.samples.Count - 1; i >= 0; i--)
                {
                    RunLogSample old = Log.samples[i];
                    old.time -= launchClock;
                    if (old.time < -PreLaunchKeepSec)
                    {
                        Log.samples.RemoveRange(0, i + 1);
                        break;
                    }

                    Log.samples[i] = old;
                }

                AddEvent(RunLogEventType.Launch, 0f, st.launchRpm, st.rpm);
                nextSampleClock = clock;
            }

            float time = launched ? st.time : clock;
            if (launched)
            {
                if (st.gear != lastGear)
                {
                    AddEvent(RunLogEventType.Shift, time, st.gear, st.rpm);
                    lastGear = st.gear;
                }

                if (!had60 && st.time60ft > 0f)
                {
                    had60 = true;
                    AddEvent(RunLogEventType.SixtyFeet, time, st.time60ft, st.rpm);
                }

                if (!had201 && st.time201 > 0f && st.targetDistanceM > 201f + 1f)
                {
                    had201 = true;
                    AddEvent(RunLogEventType.Eighth, time, st.time201, st.rpm);
                }

                if (st.symptomLevel > lastSymptom)
                {
                    lastSymptom = st.symptomLevel;
                    if (!st.broken) AddEvent(RunLogEventType.Symptom, time, st.symptomLevel, st.rpm);
                }

                if (!hadFailure && st.broken)
                {
                    hadFailure = true;
                    AddEvent(RunLogEventType.Failure, time, (int)st.failure, st.rpm);
                }

                if (!hadFinish && st.finished)
                {
                    hadFinish = true;
                    finishTime = time;
                    if (!st.broken) AddEvent(RunLogEventType.Finish, time, st.finishTimeFromLaunch, st.rpm);
                }
            }

            if (clock + 1e-5f >= nextSampleClock)
            {
                RunLogSample sample = CarPhysicsCalculator.ReadLogSample(spec, st);
                sample.time = time;
                Log.samples.Add(sample);
                nextSampleClock += SampleIntervalSec;
                if (nextSampleClock < clock) nextSampleClock = clock + SampleIntervalSec;
            }

            // Alinhado por muito tempo: guarda só o fim (o começo seria jogado fora na largada).
            if (!launched && Log.samples.Count > 4 * Mathf.CeilToInt(PreLaunchKeepSec / SampleIntervalSec))
                Log.samples.RemoveRange(0, Log.samples.Count - Mathf.CeilToInt(PreLaunchKeepSec / SampleIntervalSec) - 1);

            if ((finishTime >= 0f && time - finishTime >= AfterFinishSec) ||
                (hadFailure && launched && st.speedMs <= 0.5f) ||
                (launched && st.time >= PhysicsConstants.MaxRunTimeSec))
                Finish(st);
        }

        /// <summary>Fecha a gravação com os tempos da puxada.</summary>
        public RunLog Finish(RunState st)
        {
            if (Done) return Log;
            Done = true;
            if (st != null)
            {
                Log.finished = st.finished && !st.broken;
                Log.broken = st.broken;
                Log.failure = st.failure;
                Log.elapsedTime = Log.finished ? st.finishTime : -1f;
                Log.time60ft = st.time60ft;
                Log.time201 = st.time201;
                Log.trapSpeedKmh = st.finished ? st.finishSpeedMs * PhysicsConstants.MsToKmh : 0f;
            }

            return Log;
        }

        private void AddEvent(RunLogEventType type, float time, float value, float rpm)
        {
            Log.events.Add(new RunLogEvent { time = time, type = type, value = value, rpm = rpm });
        }
    }

    /// <summary>Gravidade de uma leitura do datalogger.</summary>
    public enum LogFindingLevel
    {
        Ok = 0,
        Attention = 1,
        Problem = 2
    }

    /// <summary>Uma leitura do datalogger em linguagem de oficina.</summary>
    public struct LogFinding
    {
        public LogFindingLevel level;
        public string text;
        /// <summary>Instante para levar o cursor (s desde a largada).</summary>
        public float time;
    }

    /// <summary>
    /// O que um preparador veria no log: patinação, corte, mistura, detonação e bicos. Só conta o que
    /// aconteceu depois da largada e antes da chegada.
    /// </summary>
    public static class RunLogAnalysis
    {
        public const float LeanLambda = 0.92f;
        public const float RichLambda = 0.72f;

        public static List<LogFinding> Findings(RunLog log)
        {
            var list = new List<LogFinding>();
            if (log == null || log.Count == 0) return list;

            float end = log.finished ? FinishTime(log) : log.EndTime;
            float spin = 0f, spinEarly = 0f, limiter = 0f, cut = 0f, lift = 0f;
            float firstSpin = -1f, firstLimiter = -1f, firstLift = -1f;
            float worstKnock = float.MinValue, knockTime = 0f, knockRpm = 0f;
            float leanest = 0f, leanTime = 0f, leanRpm = 0f;
            float richest = float.MaxValue, richTime = 0f, richRpm = 0f;
            float duty = 0f, dutyTime = 0f;
            for (int i = 1; i < log.Count; i++)
            {
                RunLogSample sample = log.samples[i];
                if (sample.time <= 0f || sample.time > end) continue;
                float dt = sample.time - log.samples[i - 1].time;
                bool shifting = sample.Has(LogFlags.Shifting);
                if (sample.Has(LogFlags.WheelSpin))
                {
                    spin += dt;
                    if (sample.distanceM <= 18.3f) spinEarly += dt;
                    if (firstSpin < 0f) firstSpin = sample.time;
                }

                if (sample.Has(LogFlags.Limiter))
                {
                    limiter += dt;
                    if (firstLimiter < 0f) firstLimiter = sample.time;
                }

                if (sample.Has(LogFlags.TimeCut)) cut += dt;
                if (sample.Has(LogFlags.FrontLift))
                {
                    lift += dt;
                    if (firstLift < 0f) firstLift = sample.time;
                }

                if (shifting) continue;
                if (sample.knockDeg > worstKnock)
                {
                    worstKnock = sample.knockDeg;
                    knockTime = sample.time;
                    knockRpm = sample.rpm;
                }

                if (sample.lambda > leanest)
                {
                    leanest = sample.lambda;
                    leanTime = sample.time;
                    leanRpm = sample.rpm;
                }

                if (sample.lambda < richest)
                {
                    richest = sample.lambda;
                    richTime = sample.time;
                    richRpm = sample.rpm;
                }

                if (sample.injectorDuty > duty)
                {
                    duty = sample.injectorDuty;
                    dutyTime = sample.time;
                }
            }

            if (log.broken)
                Add(list, LogFindingLevel.Problem, "Quebrou: " + log.failure.ToLabel() + ".", EventTime(log, RunLogEventType.Failure));
            if (worstKnock > PhysicsConstants.KnockLightBandDeg)
                Add(list, LogFindingLevel.Problem,
                    "Detonação de " + F(worstKnock, 1) + "° além do limite a " + F(knockRpm, 0) +
                    " rpm: risco de furar pistão. Atrase o ponto ou enriqueça nessa faixa.", knockTime);
            else if (worstKnock > 0.05f)
                Add(list, LogFindingLevel.Attention,
                    "Detonação leve de " + F(worstKnock, 1) + "° a " + F(knockRpm, 0) +
                    " rpm: não quebra, mas gasta o miolo. Atrase o ponto para poupar as peças.", knockTime);
            if (leanest >= LeanLambda)
                Add(list, LogFindingLevel.Problem, "Mistura pobre: lambda " + F(leanest, 2) + " a " + F(leanRpm, 0) +
                                                   " rpm. Enriqueça o mapa nessa rotação.", leanTime);
            if (richest <= RichLambda)
                Add(list, LogFindingLevel.Attention, "Mistura rica: lambda " + F(richest, 2) + " a " + F(richRpm, 0) +
                                                     " rpm. Rende mais um pouco mais pobre (perto de 0,87).", richTime);
            if (duty >= 0.95f)
                Add(list, duty >= 1f ? LogFindingLevel.Problem : LogFindingLevel.Attention,
                    "Bicos a " + F(duty * 100f, 0) + "%: no limite da vazão.", dutyTime);
            if (spinEarly >= 0.15f)
                Add(list, spinEarly >= 0.4f ? LogFindingLevel.Problem : LogFindingLevel.Attention,
                    "Patinou " + F(spinEarly, 2) + " s nos primeiros 60 pés. Baixe a pressão de largada, " +
                    "tire ponto por tempo ou segure a rotação por tempo.", firstSpin);
            else if (spin >= 0.3f)
                Add(list, LogFindingLevel.Attention, "Patinou " + F(spin, 2) + " s na puxada.", firstSpin);
            if (limiter >= 0.1f)
                Add(list, LogFindingLevel.Attention, "Bateu no corte por " + F(limiter, 2) + " s. Troque antes ou suba o corte.",
                    firstLimiter);
            if (cut >= 0.05f)
                Add(list, LogFindingLevel.Ok, "A rotação por tempo cortou por " + F(cut, 2) + " s.", 0f);
            if (lift >= 0.2f)
                Add(list, LogFindingLevel.Attention, "A frente levantou por " + F(lift, 2) + " s.", firstLift);
            if (list.Count == 0)
                Add(list, LogFindingLevel.Ok, "Nada de errado: sem patinar, sem corte, mistura e ponto em ordem.", 0f);
            return list;
        }

        private static float FinishTime(RunLog log)
        {
            float t = EventTime(log, RunLogEventType.Finish);
            return t > 0f ? t : log.EndTime;
        }

        private static float EventTime(RunLog log, RunLogEventType type)
        {
            foreach (RunLogEvent e in log.events)
                if (e.type == type) return e.time;
            return -1f;
        }

        private static void Add(List<LogFinding> list, LogFindingLevel level, string text, float time)
        {
            list.Add(new LogFinding { level = level, text = text, time = time });
        }

        private static string F(float value, int decimals)
        {
            string format = decimals <= 0 ? "0" : (decimals == 1 ? "0.0" : "0.00");
            return value.ToString(format, System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
        }
    }

    /// <summary>
    /// As últimas gravações de cada carro, guardadas só enquanto o jogo está aberto (não vão no save).
    /// </summary>
    public sealed class RunLogBook
    {
        /// <summary>Quantas gravações ficam por carro.</summary>
        public const int KeepPerCar = 6;

        private readonly Dictionary<string, List<RunLog>> logs = new Dictionary<string, List<RunLog>>();
        private int counter;

        public void Add(string carKey, RunLog log)
        {
            if (string.IsNullOrEmpty(carKey) || log == null) return;
            List<RunLog> list;
            if (!logs.TryGetValue(carKey, out list))
            {
                list = new List<RunLog>();
                logs[carKey] = list;
            }

            log.number = ++counter;
            list.Add(log);
            if (list.Count > KeepPerCar) list.RemoveAt(0);
        }

        /// <summary>As gravações do carro, da mais antiga para a mais nova (nunca nulo).</summary>
        public IList<RunLog> For(string carKey)
        {
            List<RunLog> list;
            return !string.IsNullOrEmpty(carKey) && logs.TryGetValue(carKey, out list) ? list : (IList<RunLog>)new RunLog[0];
        }

        public RunLog Latest(string carKey)
        {
            IList<RunLog> list = For(carKey);
            return list.Count > 0 ? list[list.Count - 1] : null;
        }
    }
}
