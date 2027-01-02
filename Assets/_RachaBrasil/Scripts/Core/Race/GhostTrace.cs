using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Race
{
    /// <summary>
    /// A gravação de uma puxada, da largada até o carro parar: é o "fantasma" do PvP assíncrono.
    /// Guarda a telemetria amostrada a 20 Hz e os tempos oficiais, tudo em inteiros para o JSON
    /// ficar pequeno (uma puxada de 25 s ocupa cerca de 15 KB).
    ///
    /// O fantasma é reproduzido, não simulado de novo: o tempo que você enfrenta é exatamente o
    /// tempo que o outro piloto fez, mesmo que a física tenha sido rebalanceada depois.
    /// </summary>
    [Serializable]
    public sealed class GhostTrace
    {
        /// <summary>Uma amostra a cada 6 passos de 1/120 s = 20 amostras por segundo.</summary>
        public const int SampleEveryTicks = 6;
        public const float SampleInterval = SampleEveryTicks * PhysicsConstants.FixedDt;

        private const int GearMask = 0x0F;
        private const int FlagParachute = 1 << 4;
        private const int FlagBroken = 1 << 5;
        private const int FlagFrontLifting = 1 << 6;
        private const int FlagLimiter = 1 << 7;
        private const int FlagSpinning = 1 << 8;

        /// <summary>Do verde até soltar (s). Negativo = saiu antes do verde.</summary>
        public float reactionTime;
        public float tireTempAtLaunch;

        public bool finished;
        public int failure;
        public float failureDistanceM;

        /// <summary>
        /// Só em fantasma antigo: o tempo dos primeiros 30 cm, que o relógio da pista ainda não contava.
        /// Ver <see cref="CountFromLaunch"/>. -1 = já contado desde a largada.
        /// </summary>
        public float rolloutTime = -1f;
        public float time60ft = -1f;
        /// <summary>Parciais de 100 m e 300 m: -1 em fantasma gravado antes de a papeleta existir.</summary>
        public float time100 = -1f;
        public float time201 = -1f;
        public float speed201Ms;
        public float time300 = -1f;
        public float time402 = -1f;
        public float speed402Ms;
        public float finishTime = -1f;
        public float finishSpeedMs;

        // ---- telemetria (um elemento por amostra)
        public int[] distanceCm;
        public int[] speedCms;
        public int[] rpm;
        public int[] gearAndFlags;
        public int[] boostCentibar;
        public int[] slipPercent;

        /// <summary>Gravação ao vivo: quantas amostras já chegaram (os vetores têm folga).</summary>
        [NonSerialized] private int liveCount;
        [NonSerialized] private bool live;

        public int Count
        {
            get { return live ? liveCount : (distanceCm != null ? distanceCm.Length : 0); }
        }

        public float DurationSec
        {
            get { return Count > 0 ? (Count - 1) * SampleInterval : 0f; }
        }

        public bool IsValid
        {
            get
            {
                int n = Count;
                return !live && n >= 2 && speedCms != null && speedCms.Length == n && rpm != null && rpm.Length == n &&
                       gearAndFlags != null && gearAndFlags.Length == n &&
                       boostCentibar != null && boostCentibar.Length == n &&
                       slipPercent != null && slipPercent.Length == n;
            }
        }

        public bool IsOver(float timeSinceLaunch)
        {
            return timeSinceLaunch >= DurationSec;
        }

        /// <summary>
        /// Coloca o estado do carro no instante pedido da gravação. Quem chama é a corrida, no
        /// lugar do passo de física, para a pista do fantasma.
        /// </summary>
        public void Apply(RunState st, float timeSinceLaunch)
        {
            int n = Count;
            if (n == 0) return;

            float f = Mathf.Clamp(timeSinceLaunch / SampleInterval, 0f, n - 1);
            int i0 = Mathf.Min((int)f, n - 1);
            int i1 = Mathf.Min(i0 + 1, n - 1);
            float t = f - i0;

            float previousSpeed = st.speedMs;
            st.time = timeSinceLaunch;
            st.launched = true;
            st.distanceM = Mathf.Lerp(distanceCm[i0], distanceCm[i1], t) * 0.01f;
            st.speedMs = Mathf.Lerp(speedCms[i0], speedCms[i1], t) * 0.01f;
            st.accelMs2 = (st.speedMs - previousSpeed) / PhysicsConstants.FixedDt;
            st.rpm = Mathf.Lerp(rpm[i0], rpm[i1], t);
            st.boostBar = Mathf.Lerp(boostCentibar[i0], boostCentibar[i1], t) * 0.01f;
            st.slip = Mathf.Lerp(slipPercent[i0], slipPercent[i1], t) * 0.01f;
            st.wheelSpeedMs = st.speedMs * (1f + Mathf.Max(0f, st.slip));

            int packed = gearAndFlags[i0];
            st.gear = Mathf.Max(1, packed & GearMask);
            st.parachuteDeployed = (packed & FlagParachute) != 0;
            st.frontLifting = (packed & FlagFrontLifting) != 0;
            st.onLimiter = (packed & FlagLimiter) != 0;
            st.wheelSpinning = (packed & FlagSpinning) != 0;
            st.throttle = st.finished ? 0f : 1f;
            if (st.speedMs > st.maxSpeedMs) st.maxSpeedMs = st.speedMs;
            if (st.rpm > st.maxRpm) st.maxRpm = st.rpm;

            if ((packed & FlagBroken) != 0 && !st.broken)
            {
                st.broken = true;
                st.failure = (FailureType)failure;
                st.failureDistanceM = failureDistanceM;
            }

            if (time60ft >= 0f && st.time >= time60ft) st.time60ft = time60ft;
            if (time100 >= 0f && st.distanceM >= PhysicsConstants.Distance100M) st.time100 = time100;
            if (time300 >= 0f && st.distanceM >= PhysicsConstants.Distance300M) st.time300 = time300;
            if (time201 >= 0f && st.distanceM >= RaceDistance.M201.Meters())
            {
                st.time201 = time201;
                st.speed201Ms = speed201Ms;
            }

            if (finished && !st.finished && st.distanceM >= st.targetDistanceM)
            {
                st.finished = true;
                st.time402 = time402;
                st.speed402Ms = speed402Ms;
                st.finishTime = finishTime;
                st.finishSpeedMs = finishSpeedMs;
                st.time60ft = time60ft;
                st.time100 = time100;
                st.time201 = time201;
                st.speed201Ms = speed201Ms;
                st.time300 = time300;
            }
        }

        /// <summary>
        /// Passa um fantasma antigo para o relógio que dispara na largada: soma aos tempos os primeiros
        /// 30 cm, que ficavam de fora. Devolve quanto somou (0 se já estava no relógio novo).
        /// </summary>
        public float CountFromLaunch()
        {
            float added = rolloutTime;
            rolloutTime = -1f;
            if (added <= 0f) return 0f;
            if (time60ft >= 0f) time60ft += added;
            if (time100 >= 0f) time100 += added;
            if (time201 >= 0f) time201 += added;
            if (time300 >= 0f) time300 += added;
            if (time402 >= 0f) time402 += added;
            if (finishTime >= 0f) finishTime += added;
            return added;
        }

        /// <summary>Gravação vazia que vai crescendo enquanto o adversário anda (x1 ao vivo).</summary>
        internal static GhostTrace CreateLive()
        {
            const int n = GhostRecorder.MaxSamples + 1;
            return new GhostTrace
            {
                live = true,
                distanceCm = new int[n],
                speedCms = new int[n],
                rpm = new int[n],
                gearAndFlags = new int[n],
                boostCentibar = new int[n],
                slipPercent = new int[n]
            };
        }

        /// <summary>Acrescenta uma amostra à gravação ao vivo. Falso se não cabe mais.</summary>
        internal bool AppendLive(GhostSample sample)
        {
            if (!live || liveCount >= distanceCm.Length) return false;
            distanceCm[liveCount] = sample.distanceCm;
            speedCms[liveCount] = sample.speedCms;
            rpm[liveCount] = sample.rpm;
            gearAndFlags[liveCount] = sample.gearAndFlags;
            boostCentibar[liveCount] = sample.boostCentibar;
            slipPercent[liveCount] = sample.slipPercent;
            liveCount++;
            return true;
        }

        /// <summary>Copia parciais, chegada e quebra do estado do carro (sem a telemetria).</summary>
        internal void CopyMarks(RunState st)
        {
            finished = st.finished && !st.broken;
            failure = (int)st.failure;
            failureDistanceM = st.failureDistanceM;
            time60ft = st.time60ft;
            time100 = st.time100;
            time201 = st.time201;
            speed201Ms = st.speed201Ms;
            time300 = st.time300;
            time402 = st.time402;
            speed402Ms = st.speed402Ms;
            finishTime = st.finishTime;
            finishSpeedMs = st.finishSpeedMs;
        }

        internal static int Pack(RunState st)
        {
            int packed = Mathf.Clamp(st.gear, 0, GearMask);
            if (st.parachuteDeployed) packed |= FlagParachute;
            if (st.broken) packed |= FlagBroken;
            if (st.frontLifting) packed |= FlagFrontLifting;
            if (st.onLimiter) packed |= FlagLimiter;
            if (st.wheelSpinning) packed |= FlagSpinning;
            return packed;
        }
    }

    /// <summary>Uma amostra da telemetria de uma puxada (ver <see cref="GhostTrace"/>).</summary>
    public struct GhostSample
    {
        public int distanceCm;
        public int speedCms;
        public int rpm;
        public int gearAndFlags;
        public int boostCentibar;
        public int slipPercent;
    }

    /// <summary>Grava a puxada de um carro, passo a passo, para virar um <see cref="GhostTrace"/>.</summary>
    public sealed class GhostRecorder
    {
        /// <summary>Limite da gravação: 60 s cobrem qualquer puxada mais a frenagem.</summary>
        internal const int MaxSamples = 1200;

        private readonly List<int> distance = new List<int>(512);
        private readonly List<int> speed = new List<int>(512);
        private readonly List<int> rpm = new List<int>(512);
        private readonly List<int> flags = new List<int>(512);
        private readonly List<int> boost = new List<int>(512);
        private readonly List<int> slip = new List<int>(512);
        private int tick;

        public bool HasData
        {
            get { return distance.Count >= 2; }
        }

        internal int Count
        {
            get { return distance.Count; }
        }

        internal GhostSample this[int i]
        {
            get
            {
                return new GhostSample
                {
                    distanceCm = distance[i], speedCms = speed[i], rpm = rpm[i],
                    gearAndFlags = flags[i], boostCentibar = boost[i], slipPercent = slip[i]
                };
            }
        }

        /// <summary>Chame uma vez por passo de física, a partir do passo da largada.</summary>
        public void Record(RunState st)
        {
            if (tick % GhostTrace.SampleEveryTicks == 0) Add(st);
            tick++;
        }

        private void Add(RunState st)
        {
            if (distance.Count >= MaxSamples) return;
            distance.Add(Mathf.RoundToInt(st.distanceM * 100f));
            speed.Add(Mathf.RoundToInt(st.speedMs * 100f));
            rpm.Add(Mathf.RoundToInt(st.rpm));
            flags.Add(GhostTrace.Pack(st));
            boost.Add(Mathf.RoundToInt(st.boostBar * 100f));
            slip.Add(Mathf.RoundToInt(Mathf.Clamp(st.slip, -1f, 5f) * 100f));
        }

        /// <summary>Fecha a gravação com o estado final do carro (parado).</summary>
        public GhostTrace Build(RunState st, float reactionTime, float tireTempAtLaunch)
        {
            Add(st);
            var trace = new GhostTrace
            {
                reactionTime = reactionTime,
                tireTempAtLaunch = tireTempAtLaunch,
                distanceCm = distance.ToArray(),
                speedCms = speed.ToArray(),
                rpm = rpm.ToArray(),
                gearAndFlags = flags.ToArray(),
                boostCentibar = boost.ToArray(),
                slipPercent = slip.ToArray()
            };
            trace.CopyMarks(st);
            return trace;
        }
    }
}
