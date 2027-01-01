using RachaBrasil.Garage;
using RachaBrasil.Physics;

namespace RachaBrasil.Race
{
    /// <summary>
    /// Um carro na corrida: montagem, física resolvida, estado da puxada e em que ponto do ritual
    /// de largada ele está. As câmeras e o HUD leem tudo daqui.
    /// </summary>
    public sealed class RaceLane
    {
        public int index;
        public bool isPlayer;
        public string driverName;
        public CarBuild build;
        public VehicleSpec spec;
        /// <summary>Estado da física. Criado quando o carro sai do burnout.</summary>
        public RunState state;
        /// <summary>Perfil do piloto automático (só adversário).</summary>
        public DriverProfile driver;
        /// <summary>Gravação que esta pista reproduz no lugar da IA (adversário do PvP assíncrono).</summary>
        public GhostTrace ghost;
        /// <summary>A pessoa do outro aparelho que anda nesta pista (x1 ao vivo).</summary>
        public LiveOpponent live;

        public LaneStage stage = LaneStage.Burnout;
        /// <summary>Metros de vantagem combinados (No Prep).</summary>
        public float headStartM;

        // ---- burnout
        public float tireTemp01 = RaceConstants.BurnoutStartTemp;
        public float burnoutOverheatSec;
        public float burnoutTime;
        public float burnoutThrottle;
        public float burnoutRpm;

        // ---- alinhamento
        /// <summary>Posição antes de largar, em metros a partir da própria linha de largada (negativo = atrás).</summary>
        public float stagingX = RaceConstants.BurnoutBoxM;
        public float stageTimer;
        public float armedTime;

        // ---- largada
        public bool launched;
        /// <summary>Relógio da corrida no instante em que soltou.</summary>
        public float launchClock = -1f;
        public float reactionTime;
        public bool redLight;
        public float tireTempAtLaunch;

        // ---- chegada e frenagem
        /// <summary>Relógio da corrida ao cruzar a linha. -1 se não cruzou.</summary>
        public float finishClock = -1f;
        public bool parachuteRequired;
        public bool overran;
        public bool timedOut;
        public bool neverLaunched;
        public bool stopped;
        /// <summary>O piloto desistiu: tira o pé, freia e a puxada não vale.</summary>
        public bool gaveUp;
        /// <summary>Já avisou, no alinhamento, que a pressão passou da segura do miolo.</summary>
        public bool launchBoostWarned;
        /// <summary>O aviso do nitro acima da pressão segura já saiu nesta puxada.</summary>
        public bool nitroOverSafeWarned;

        // ---- IA
        internal float aiBurnoutTarget;
        internal float aiStageDelay;
        internal float aiReaction;
        internal float aiLaunchClock = float.MaxValue;
        internal float aiLaunchRpm;

        // ---- x1 ao vivo
        /// <summary>Até onde da puxada do outro a tela já mostrou (s desde a largada dele).</summary>
        internal float livePlayhead;

        /// <summary>Comandos aplicados no último passo (para pedal/efeitos visuais).</summary>
        public DriverInput lastInput;

        /// <summary>Posição ao longo da pista (m). 0 = linha de largada da pista; negativo = antes dela.</summary>
        public float TrackPositionM
        {
            get
            {
                if (launched && state != null) return headStartM + state.distanceM;
                return headStartM + stagingX;
            }
        }

        public float SpeedMs
        {
            get { return launched && state != null ? state.speedMs : 0f; }
        }

        public float Rpm
        {
            get { return stage == LaneStage.Burnout || state == null ? burnoutRpm : state.rpm; }
        }

        public float BoostBar
        {
            get { return state != null ? state.boostBar : 0f; }
        }

        /// <summary>
        /// A dose do nitro, somada à pressão-alvo da turbina, passa da pressão segura do miolo: ao abrir, o
        /// nitro põe a junta em risco como pressão de turbo a mais.
        /// </summary>
        public bool NitroOverSafe
        {
            get
            {
                return spec != null && spec.nitroCv > 0f &&
                       Physics.CarPhysicsCalculator.TargetLoadBar(spec) > spec.safeBoostBar + RaceConstants.BoostOverSafeMarginBar;
            }
        }

        /// <summary>A pressão da turbina agora está acima da segura do miolo (risco de queimar a junta).</summary>
        public bool BoostOverSafe
        {
            get
            {
                return spec != null && spec.hasTurbo && state != null &&
                       state.boostBar > spec.safeBoostBar + RaceConstants.BoostOverSafeMarginBar;
            }
        }

        /// <summary>O carro tem kit de nitro com dose aberta no acerto (vale para o painel e para a arte).</summary>
        public bool HasNitro
        {
            get { return spec != null && spec.nitroCv > 0f; }
        }

        /// <summary>O nitro está aberto neste passo (a potência dele só entra enquanto isto for verdade).</summary>
        public bool NitroOpen
        {
            get { return state != null && state.nitroCv > 0f; }
        }

        /// <summary>Cavalos que o nitro está dando agora (zero com ele fechado).</summary>
        public float NitroCv
        {
            get { return state != null ? state.nitroCv : 0f; }
        }

        /// <summary>Kit montado e ainda fechado: antes da largada ou esperando o atraso e o giro mínimo.</summary>
        public bool NitroArmed
        {
            get { return HasNitro && !NitroOpen && (state == null || (!state.broken && !state.finished)); }
        }

        public int Gear
        {
            get { return state != null ? state.gear : 1; }
        }

        /// <summary>Intensidade de fumaça nos pneus de tração, 0..1 (burnout ou patinando).</summary>
        public float Smoke
        {
            get
            {
                if (stage == LaneStage.Burnout) return burnoutThrottle > 0.25f ? burnoutThrottle : 0f;
                if (!launched || state == null || state.broken) return 0f;
                float slip = state.slip * 2.5f;
                return slip < 0f ? 0f : (slip > 1f ? 1f : slip);
            }
        }

        /// <summary>O pneu está dentro da Zona Ideal de temperatura?</summary>
        public bool TireInIdealZone
        {
            get { return tireTemp01 >= spec.tireOptTempMin && tireTemp01 <= spec.tireOptTempMax; }
        }

        /// <summary>Shift light acesa: hora de trocar.</summary>
        public bool ShiftLight
        {
            get
            {
                if (!launched || state == null || state.broken || state.finished) return false;
                if (state.gear >= spec.gearCount) return state.rpm >= spec.revLimitRpm - 250f;
                return state.rpm >= spec.shiftRpm[state.gear - 1] - 100f;
            }
        }

        /// <summary>Quanto falta para a troca, 0..1 (para a barra de LEDs do conta-giros).</summary>
        public float ShiftProgress
        {
            get
            {
                float target = state != null && state.gear < spec.gearCount
                    ? spec.shiftRpm[state.gear - 1]
                    : spec.revLimitRpm;
                float start = target * 0.55f;
                float t = (Rpm - start) / (target - start);
                return t < 0f ? 0f : (t > 1f ? 1f : t);
            }
        }
    }
}
