namespace RachaBrasil.Race
{
    /// <summary>
    /// O pinheirinho. Guarda as luzes das duas pistas e conta a sequência de largada:
    ///
    ///   Completo: (atraso) → âmbar 1 → 0,5 s → âmbar 2 → 0,5 s → âmbar 3 → 0,5 s → VERDE
    ///   Pro:      (atraso) → três âmbares juntos → 0,4 s → VERDE
    ///   Lanterna: (atraso de surpresa) → luz acesa (No Prep, sem contagem)
    ///
    /// Não decide nada sobre os carros: quem diz que alguém queimou é o <see cref="DragRaceSession"/>.
    /// </summary>
    public sealed class ChristmasTree
    {
        public const int LaneCount = 2;

        private enum Step
        {
            Idle,
            Delay,
            Counting,
            Green
        }

        private Step step = Step.Idle;
        private float timer;
        private float delaySec;

        public TreeMode Mode { get; private set; }

        public readonly bool[] PreStage = new bool[LaneCount];
        public readonly bool[] Stage = new bool[LaneCount];
        /// <summary>Luz vermelha da pista: queimou a largada.</summary>
        public readonly bool[] Red = new bool[LaneCount];

        public bool Amber1 { get; private set; }
        public bool Amber2 { get; private set; }
        public bool Amber3 { get; private set; }
        public bool Green { get; private set; }

        public ChristmasTree(TreeMode mode)
        {
            Mode = mode;
        }

        /// <summary>A sequência de largada já foi disparada (inclui o atraso inicial).</summary>
        public bool IsActive
        {
            get { return step != Step.Idle; }
        }

        public bool IsGreen
        {
            get { return step == Step.Green; }
        }

        /// <summary>Segundos desde que o verde acendeu.</summary>
        public float TimeSinceGreen
        {
            get { return step == Step.Green ? timer : 0f; }
        }

        /// <summary>Tempo da contagem depois do atraso inicial, até o verde.</summary>
        public float CountdownSec
        {
            get
            {
                switch (Mode)
                {
                    case TreeMode.Completo: return 3f * RaceConstants.FullTreeIntervalSec;
                    case TreeMode.Pro: return RaceConstants.ProTreeDelaySec;
                    default: return 0f;
                }
            }
        }

        /// <summary>Segundos que faltam para o verde. 0 se já acendeu; -1 se a sequência não começou.</summary>
        public float TimeToGreen
        {
            get
            {
                switch (step)
                {
                    case Step.Delay: return delaySec - timer + CountdownSec;
                    case Step.Counting: return CountdownSec - timer;
                    case Step.Green: return 0f;
                    default: return -1f;
                }
            }
        }

        public void SetBeams(int lane, bool preStage, bool stage)
        {
            PreStage[lane] = preStage;
            Stage[lane] = stage;
        }

        /// <summary>Dispara a sequência. <paramref name="delay"/> é o atraso aleatório antes da contagem.</summary>
        public void Activate(float delay)
        {
            if (step != Step.Idle) return;
            delaySec = delay < 0f ? 0f : delay;
            timer = 0f;
            step = Step.Delay;
        }

        /// <summary>Avança a contagem. Devolve verdadeiro no passo em que o verde acende.</summary>
        public bool Tick(float dt)
        {
            if (step == Step.Idle) return false;
            timer += dt;

            if (step == Step.Delay && timer >= delaySec)
            {
                timer -= delaySec;
                step = Step.Counting;
            }

            if (step == Step.Counting)
            {
                if (timer >= CountdownSec)
                {
                    timer -= CountdownSec;
                    step = Step.Green;
                    Amber1 = Amber2 = Amber3 = false;
                    Green = true;
                    return true;
                }

                if (Mode == TreeMode.Pro)
                {
                    Amber1 = Amber2 = Amber3 = true;
                }
                else if (Mode == TreeMode.Completo)
                {
                    int index = (int)(timer / RaceConstants.FullTreeIntervalSec);
                    Amber1 = index == 0;
                    Amber2 = index == 1;
                    Amber3 = index >= 2;
                }
            }

            return false;
        }
    }
}
