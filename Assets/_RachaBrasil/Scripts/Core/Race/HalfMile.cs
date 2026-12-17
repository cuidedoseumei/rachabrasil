using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Race
{
    /// <summary>Um inscrito na Meia Milha (o jogador ou um rival).</summary>
    public sealed class HalfMileEntry
    {
        public string name;
        public CarBuild build;
        public DriverProfile driver;
        public bool isPlayer;

        /// <summary>Velocidade de cada passada (km/h). -1 = ainda não correu; 0 = passada sem marca.</summary>
        public float[] passSpeeds;
        /// <summary>A melhor velocidade até agora (km/h). -1 = sem marca.</summary>
        public float bestSpeedKmh = -1f;
        /// <summary>Tempo de pista da passada mais veloz: desempata.</summary>
        public float bestTime = -1f;
        /// <summary>Rival que quebrou: não volta para as passadas seguintes.</summary>
        public bool broken;

        public DrivetrainType Drivetrain
        {
            get { return build.car.Drivetrain; }
        }
    }

    /// <summary>
    /// A Meia Milha: evento especial de velocidade em 804 m. Não tem mata-mata: cada piloto faz
    /// <see cref="Passes"/> passadas sozinho e vale a maior velocidade na chegada. Os carros são
    /// divididos por tração (dianteira, traseira e 4x4) e há duas classificações: a da categoria e a
    /// geral, com todo mundo junto.
    ///
    /// O jogador corre as passadas dele na pista; a cada uma, os rivais fazem a deles aqui, com a mesma
    /// física (e podem quebrar). Sem Unity e sem dinheiro: quem chama decide o que o evento vale.
    /// </summary>
    public sealed class HalfMileEvent
    {
        public const string Name = "Meia Milha";
        public const int Passes = 3;
        public const RaceDistance Distance = RaceDistance.M804;

        /// <summary>Quanto a velocidade de um rival varia de uma passada para a outra (fração).</summary>
        public const float AiSpeedSpread = 0.006f;

        public static readonly DrivetrainType[] Categories = { DrivetrainType.FWD, DrivetrainType.RWD, DrivetrainType.AWD };

        public readonly TrackData track;
        public readonly List<HalfMileEntry> entries;

        private readonly Random random;
        private readonly VehicleSpec[] specs;

        /// <summary>Passadas já feitas (por todos).</summary>
        public int PassesDone { get; private set; }

        public HalfMileEvent(TrackData track, List<HalfMileEntry> entries, int seed)
        {
            if (entries == null || entries.Count < 2) throw new ArgumentException("A Meia Milha precisa de pelo menos 2 inscritos.");
            this.track = track;
            this.entries = entries;
            random = new Random(seed);
            specs = new VehicleSpec[entries.Count];

            int players = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                HalfMileEntry entry = entries[i];
                if (entry.isPlayer) players++;
                entry.passSpeeds = new float[Passes];
                for (int p = 0; p < Passes; p++) entry.passSpeeds[p] = -1f;
            }

            if (players != 1) throw new ArgumentException("A Meia Milha precisa de exatamente um jogador.");
        }

        public bool Finished
        {
            get { return PassesDone >= Passes; }
        }

        public HalfMileEntry Player
        {
            get
            {
                for (int i = 0; i < entries.Count; i++)
                    if (entries[i].isPlayer) return entries[i];
                return null;
            }
        }

        public static string CategoryLabel(DrivetrainType drivetrain)
        {
            switch (drivetrain)
            {
                case DrivetrainType.FWD: return "Tração dianteira";
                case DrivetrainType.RWD: return "Tração traseira";
                default: return "4x4";
            }
        }

        /// <summary>Classe que aparece no painel e na papeleta das passadas.</summary>
        public static string ClassLabel(DrivetrainType drivetrain)
        {
            return Name + " — " + CategoryLabel(drivetrain).ToLower();
        }

        // =====================================================================
        //  PASSADAS
        // =====================================================================

        /// <summary>
        /// Registra a passada que o jogador acabou de fazer na pista e roda a dos rivais. A marca só
        /// vale para quem cruzou a linha sem queimar a largada.
        /// </summary>
        public void ReportPlayerPass(LaneResult mine)
        {
            if (Finished) return;
            bool valid = mine != null && mine.finished && mine.foul == LaneFoul.None;
            Record(Player, valid ? mine.trapSpeedKmh : 0f, valid ? mine.elapsedTime : -1f);
            RunRivals();
        }

        /// <summary>O jogador não alinhou nesta passada (carro quebrado): fica sem marca e os rivais correm.</summary>
        public void SkipPlayerPass()
        {
            if (Finished) return;
            Record(Player, 0f, -1f);
            RunRivals();
        }

        private void RunRivals()
        {
            for (int i = 0; i < entries.Count; i++)
            {
                HalfMileEntry entry = entries[i];
                if (entry.isPlayer) continue;
                if (entry.broken)
                {
                    Record(entry, 0f, -1f);
                    continue;
                }

                if (specs[i] == null) specs[i] = CarPhysicsCalculator.BuildSpec(entry.build, track);
                RunResult run = CarPhysicsCalculator.SimulateRun(specs[i], Distance, entry.driver ?? DriverProfile.Ideal(),
                    RunOptions.Race(random.Next(1, int.MaxValue), -1f));
                if (!run.finished)
                {
                    entry.broken = run.failure != FailureType.None;
                    Record(entry, 0f, -1f);
                    continue;
                }

                float factor = 1f + AiSpeedSpread * (float)(random.NextDouble() * 2.0 - 1.0);
                Record(entry, run.trapSpeedKmh * factor, run.elapsedTime / factor);
            }

            PassesDone++;
        }

        private void Record(HalfMileEntry entry, float speedKmh, float time)
        {
            entry.passSpeeds[PassesDone] = speedKmh;
            if (speedKmh > 0f && speedKmh > entry.bestSpeedKmh)
            {
                entry.bestSpeedKmh = speedKmh;
                entry.bestTime = time;
            }
        }

        // =====================================================================
        //  CLASSIFICAÇÃO
        // =====================================================================

        /// <summary>A classificação geral: da maior velocidade para a menor; quem não tem marca fica no fim.</summary>
        public List<HalfMileEntry> Standings()
        {
            var order = new List<HalfMileEntry>(entries);
            order.Sort(Compare);
            return order;
        }

        /// <summary>A classificação de uma categoria (tração).</summary>
        public List<HalfMileEntry> Standings(DrivetrainType drivetrain)
        {
            var order = new List<HalfMileEntry>();
            for (int i = 0; i < entries.Count; i++)
                if (entries[i].Drivetrain == drivetrain) order.Add(entries[i]);
            order.Sort(Compare);
            return order;
        }

        /// <summary>Posição geral do inscrito, de 1 em diante. 0 = sem marca.</summary>
        public int OverallPosition(HalfMileEntry entry)
        {
            return entry.bestSpeedKmh > 0f ? Standings().IndexOf(entry) + 1 : 0;
        }

        /// <summary>Posição do inscrito na categoria dele, de 1 em diante. 0 = sem marca.</summary>
        public int CategoryPosition(HalfMileEntry entry)
        {
            return entry.bestSpeedKmh > 0f ? Standings(entry.Drivetrain).IndexOf(entry) + 1 : 0;
        }

        private int Compare(HalfMileEntry x, HalfMileEntry y)
        {
            bool hasX = x.bestSpeedKmh > 0f;
            bool hasY = y.bestSpeedKmh > 0f;
            if (hasX != hasY) return hasX ? -1 : 1;
            if (hasX && x.bestSpeedKmh != y.bestSpeedKmh) return x.bestSpeedKmh > y.bestSpeedKmh ? -1 : 1;
            if (hasX && x.bestTime != y.bestTime) return x.bestTime < y.bestTime ? -1 : 1;
            return entries.IndexOf(x).CompareTo(entries.IndexOf(y));
        }
    }
}
