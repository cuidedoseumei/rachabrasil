using RachaBrasil.Data;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>Quebra (DNF) e desgaste das peças.</summary>
    public static partial class CarPhysicsCalculator
    {
        // =====================================================================
        //  RISCO INSTANTÂNEO (chamado a cada passo da puxada)
        // =====================================================================

        /// <summary>
        /// Acumula o risco de quebra λ·dt do passo, os sintomas e a telemetria usada no desgaste.
        ///
        /// MOTOR (soma de 6 causas; as 5 primeiras × fator de peça gasta):
        ///   biela      λ = 1,78  × max(0, torque/capacidade_do_miolo − 0,70)^4,1  + fadiga
        ///   válvula    λ = 0,75  × max(0, rpm/giro_seguro − 1)²
        ///   detonação  λ = 0,003 × max(0, índice_de_detonação)² × acelerador
        ///   junta      λ = 0,15  × max(0, pressão/pressão_segura − 1)²
        ///   combustível λ = risco inerente (metanol, nitrometano) × acelerador
        ///   turbina    λ = 0,075 × (1 − durabilidade)³ × (pressão/pressão_máx_da_turbina)²
        /// CÂMBIO:
        ///   λ = 1,0 × max(0, (torque + tranco)/capacidade − 0,90)^2,6  + fadiga
        ///   (tranco de largada = energia do volante no giro de largada, limitada ao que o pneu segura)
        /// FADIGA (peça gasta quebra mesmo sem abuso):
        ///   λ = 0,02 × (1 − durabilidade)² × esforço²
        ///
        /// (constantes em <see cref="PhysicsConstants"/>; probabilidade na puxada = 1 − e^(−∫λ dt))
        ///
        /// SINTOMAS: o limiar de quebra é sorteado na largada, então dá para saber quanto dele já foi
        /// consumido. Ao passar de 60% o carro dá um aviso (batida, fumaça, chiado) e a 85% fica crítico.
        /// Tirar o pé zera o torque e a pressão, e com eles o risco: salvar o motor vira decisão do piloto.
        ///
        /// Referência do balanceamento (Golzera AP turbo, miolo original, etanol, 201 m):
        /// 1,0 bar ≈ 0% de quebra, 1,4 bar ≈ 4%, 1,8 bar ≈ 28%, 2,2 bar ≈ 65%. Com miolo forjado novo ≈ 0%;
        /// forjado gasto volta a correr risco.
        /// </summary>
        private static void AccumulateStress(VehicleSpec s, RunState st, float rpm, float torque, float gearboxTorque,
            float tyreTorque, float lean, bool spinning, float throttle, float dt)
        {
            float loadTorque = Mathf.Max(torque, 0f);

            // ---- motor
            float engineStress = loadTorque / s.engineTorqueCapacityKgfm;
            float torqueHazard = PhysicsConstants.EngineOverloadK * Mathf.Pow(
                Mathf.Max(0f, engineStress - PhysicsConstants.EngineOverloadStart), PhysicsConstants.EngineOverloadExp);

            float overRev = rpm / s.safeRpm - 1f;
            float rpmHazard = overRev > 0f ? PhysicsConstants.OverRevK * overRev * overRev : 0f;

            float knock = KnockIndexDeg(s, rpm, st.boostBar, lean, st.ecuTimeTimingDeg) + s.nitroKnockDegPerCv * st.nitroCv;
            float knockHazard = KnockHazard(knock) * throttle;

            // Pressão no cilindro: a da turbina mais o nitro aberto em "bar equivalentes". O nitro é carga a
            // mais entrando pela admissão, então junta, pistões, bloco e cabeçote sofrem como com o turbo,
            // mesmo no motor aspirado.
            float loadBar = CylinderLoadBar(s, st.boostBar, st.nitroCv);
            float overBoost = loadBar > 0f ? loadBar / Mathf.Max(s.safeBoostBar, 0.1f) - 1f : 0f;
            float boostHazard = overBoost > 0f ? PhysicsConstants.OverBoostK * overBoost * overBoost : 0f;

            float fuelHazard = s.fuelBaseHazard * throttle;

            // Falta de óleo: aceleração acima do que o cárter segura (o óleo foge do pescador).
            float oilHazard = throttle > 0.5f ? OilStarvationHazard(s, Mathf.Max(0f, st.accelMs2) / PhysicsConstants.Gravity) : 0f;

            float wornMult = s.engineHazardMult;
            torqueHazard *= wornMult;
            rpmHazard *= wornMult;
            knockHazard *= wornMult;
            boostHazard *= wornMult;
            fuelHazard *= wornMult;
            oilHazard *= wornMult;

            // Fadiga do miolo gasto (já leva o desgaste no fator) entra como biela.
            torqueHazard += s.engineFatigueK * engineStress * engineStress;

            float turboHazard = 0f;
            if (s.hasTurbo && s.turboWornK > 0f && st.boostBar > 0f)
            {
                float boostRatio = st.boostBar / Mathf.Max(s.turboMaxBoostBar, 0.1f);
                turboHazard = s.turboWornK * boostRatio * boostRatio;
            }

            st.hazardTorque += torqueHazard * dt;
            st.hazardRpm += rpmHazard * dt;
            st.hazardKnock += knockHazard * dt;
            st.hazardBoost += boostHazard * dt;
            st.hazardFuel += fuelHazard * dt;
            st.hazardTurbo += turboHazard * dt;
            st.hazardOil += oilHazard * dt;
            st.engineHazard = st.hazardTorque + st.hazardRpm + st.hazardKnock + st.hazardBoost + st.hazardFuel +
                              st.hazardTurbo + st.hazardOil;

            // ---- câmbio. Tranco de largada: o volante do motor descarrega a energia do giro de
            // largada no câmbio, mas só até o que o pneu e a embreagem seguram; pneu patinando ou
            // embreagem deslizando aliviam o tranco.
            float shockTorque = 0f;
            // O conversor do automático amortece o tranco: não há embreagem batendo.
            if (st.gear == 1 && st.time < PhysicsConstants.LaunchShockDurationSec && !spinning && !s.isAutomatic)
            {
                float passing = Mathf.Max(gearboxTorque, 0f);
                float room = Mathf.Min(tyreTorque, ClutchCapacityKgfm(s, st, st.launchRpm)) - passing;
                shockTorque = Mathf.Min(LaunchShockTorqueKgfm(s, st.launchRpm, st.time), Mathf.Max(0f, room));
            }
            float gearboxStress = (Mathf.Max(gearboxTorque, 0f) + shockTorque) / s.gearboxTorqueCapacityKgfm;
            float gearboxHazard = PhysicsConstants.GearboxOverloadK * Mathf.Pow(
                Mathf.Max(0f, gearboxStress - PhysicsConstants.GearboxOverloadStart),
                PhysicsConstants.GearboxOverloadExp) * s.gearboxHazardMult;
            gearboxHazard += s.gearboxFatigueK * gearboxStress * gearboxStress;
            st.gearboxHazard += gearboxHazard * dt;

            // ---- telemetria
            if (engineStress > st.peakEngineStress) st.peakEngineStress = engineStress;
            if (gearboxStress > st.peakGearboxStress) st.peakGearboxStress = gearboxStress;
            if (loadTorque > st.peakTorqueKgfm) st.peakTorqueKgfm = loadTorque;
            float power = PowerCv(loadTorque, rpm);
            if (power > st.peakPowerCv) st.peakPowerCv = power;
            if (rpm > st.maxRpm) st.maxRpm = rpm;
            if (st.boostBar > st.maxBoostBar) st.maxBoostBar = st.boostBar;
            if (loadBar > st.maxLoadBar) st.maxLoadBar = loadBar;
            if (st.onLimiter) st.limiterTime += dt;
            if (throttle > 0.5f && knock > st.maxKnockDeg) st.maxKnockDeg = knock;
            if (knock > 0f && throttle > 0.5f)
            {
                st.knockTime += dt;
                st.knockDegTime += knock * dt;
            }
            if (lean > 0.02f && throttle > 0.5f) st.leanTime += dt;
            if (st.frontLifting) st.frontLiftTime += dt;
            if (throttle > 0.95f) st.fullThrottleTime += dt;
            if (rpm >= s.dynoPeakPowerRpm * 0.80f) st.powerBandTime += dt;
            if (st.wheelSpinning) st.spinTime += dt;
            if (st.gear <= 3)
            {
                st.lowGearTime += dt;
                if (st.wheelSpinning) st.spinTimeLowGears += dt;
            }

            // ---- sintomas e quebra
            if (!st.allowFailures) return;
            UpdateSymptoms(st);

            if (st.engineHazard >= st.engineFailThreshold)
            {
                FailureType cause = st.torqueFailure;
                float worst = torqueHazard;
                if (rpmHazard > worst) { worst = rpmHazard; cause = st.overRevFailure; }
                if (knockHazard > worst) { worst = knockHazard; cause = FailureType.PistaoFurado; }
                if (boostHazard > worst) { worst = boostHazard; cause = st.boostFailure; }
                if (fuelHazard > worst) { worst = fuelHazard; cause = FailureType.MotorExplodiu; }
                if (turboHazard > worst) { worst = turboHazard; cause = FailureType.TurbinaEstourou; }
                if (oilHazard > worst) { cause = FailureType.BronzinaFundida; }
                Break(st, cause);
            }
            else if (st.gearboxHazard >= st.gearboxFailThreshold)
            {
                Break(st, st.gearboxFailure);
            }
        }

        /// <summary>
        /// Torque do tranco de largada (kgfm, lado do motor) antes do limite do pneu:
        /// k × tranco da embreagem × inércia do motor × giro de largada ÷ τ × e^(−t/τ). Sobe com o giro
        /// de largada; a cerâmica (pega seca) dá mais tranco. Quem limita depois é o pneu e a capacidade
        /// da embreagem: a deslizante com pouca pressão base alivia o câmbio.
        /// </summary>
        public static float LaunchShockTorqueKgfm(VehicleSpec s, float launchRpm, float timeSec)
        {
            float omega = Mathf.Max(launchRpm, 0f) * 2f * Mathf.PI / 60f;
            float tau = PhysicsConstants.LaunchShockTauSec;
            return PhysicsConstants.LaunchShockK * s.clutchShockMult * s.engineInertia * omega / tau *
                   Mathf.Exp(-timeSec / tau) / PhysicsConstants.KgfmToNm;
        }

        /// <summary>
        /// Sobe o nível do sintoma quando o risco acumulado passa de 60% / 85% do limiar sorteado.
        /// A causa mostrada é a que mais acumulou risco até agora (do motor ou do câmbio, o que estiver
        /// mais perto de quebrar). O nível nunca desce durante a puxada.
        /// </summary>
        private static void UpdateSymptoms(RunState st)
        {
            float engine = st.EngineDistress;
            float gearbox = st.GearboxDistress;
            float distress = Mathf.Max(engine, gearbox);
            int level = distress >= PhysicsConstants.SymptomCriticalDistress ? 2
                : distress >= PhysicsConstants.SymptomWarnDistress ? 1 : 0;
            if (level <= st.symptomLevel) return;

            st.symptomLevel = level;
            st.symptomCause = gearbox > engine ? st.gearboxFailure : DominantEngineCause(st);
        }

        private static FailureType DominantEngineCause(RunState st)
        {
            FailureType cause = st.torqueFailure;
            float worst = st.hazardTorque;
            if (st.hazardRpm > worst) { worst = st.hazardRpm; cause = st.overRevFailure; }
            if (st.hazardKnock > worst) { worst = st.hazardKnock; cause = FailureType.PistaoFurado; }
            if (st.hazardBoost > worst) { worst = st.hazardBoost; cause = st.boostFailure; }
            if (st.hazardFuel > worst) { worst = st.hazardFuel; cause = FailureType.MotorExplodiu; }
            if (st.hazardTurbo > worst) { worst = st.hazardTurbo; cause = FailureType.TurbinaEstourou; }
            if (st.hazardOil > worst) { cause = FailureType.BronzinaFundida; }
            return cause;
        }

        private static void Break(RunState st, FailureType cause)
        {
            st.broken = true;
            st.failure = cause;
            st.failureDistanceM = st.distanceM;
        }

        // =====================================================================
        //  PROBABILIDADE DE QUEBRA (oficina / pré-corrida)
        // =====================================================================

        /// <summary>
        /// Probabilidade de quebrar em uma puxada, por causa. Roda a puxada com o piloto informado,
        /// sem sortear quebra, e converte o risco acumulado: P = 1 − exp(−∫λ dt).
        /// </summary>
        public static BreakdownReport EstimateBreakdown(VehicleSpec s, RaceDistance distance, DriverProfile driver = null)
        {
            RunResult run = SimulateRun(s, distance, driver, RunOptions.Prediction());
            return EstimateBreakdown(run.state);
        }

        /// <summary>Converte o risco acumulado de uma puxada já simulada em probabilidades.</summary>
        public static BreakdownReport EstimateBreakdown(RunState st)
        {
            var report = new BreakdownReport
            {
                engineRisk = HazardToProbability(st.engineHazard),
                gearboxRisk = HazardToProbability(st.gearboxHazard),
                torqueRisk = HazardToProbability(st.hazardTorque),
                overRevRisk = HazardToProbability(st.hazardRpm),
                knockRisk = HazardToProbability(st.hazardKnock),
                overBoostRisk = HazardToProbability(st.hazardBoost),
                fuelRisk = HazardToProbability(st.hazardFuel),
                turboRisk = HazardToProbability(st.hazardTurbo),
                oilRisk = HazardToProbability(st.hazardOil),
                peakEngineStress = st.peakEngineStress,
                peakGearboxStress = st.peakGearboxStress
            };
            report.totalRisk = 1f - (1f - report.engineRisk) * (1f - report.gearboxRisk);

            report.mostLikelyFailure = FailureType.None;
            float worst = 0.0005f;
            if (st.hazardTorque > worst) { worst = st.hazardTorque; report.mostLikelyFailure = st.torqueFailure; }
            if (st.hazardRpm > worst) { worst = st.hazardRpm; report.mostLikelyFailure = st.overRevFailure; }
            if (st.hazardKnock > worst) { worst = st.hazardKnock; report.mostLikelyFailure = FailureType.PistaoFurado; }
            if (st.hazardBoost > worst) { worst = st.hazardBoost; report.mostLikelyFailure = st.boostFailure; }
            if (st.hazardFuel > worst) { worst = st.hazardFuel; report.mostLikelyFailure = FailureType.MotorExplodiu; }
            if (st.hazardTurbo > worst) { worst = st.hazardTurbo; report.mostLikelyFailure = FailureType.TurbinaEstourou; }
            if (st.hazardOil > worst) { worst = st.hazardOil; report.mostLikelyFailure = FailureType.BronzinaFundida; }
            if (st.gearboxHazard > worst) { report.mostLikelyFailure = st.gearboxFailure; }
            return report;
        }

        /// <summary>
        /// Risco por segundo de furar pistão com o pé no fundo. Dentro da faixa de detonação leve
        /// (<see cref="PhysicsConstants.KnockLightBandDeg"/>) é zero: só gasta o miolo.
        /// </summary>
        public static float KnockHazard(float knockIndexDeg)
        {
            float band = PhysicsConstants.KnockLightBandDeg;
            return knockIndexDeg > band
                ? PhysicsConstants.KnockK * (knockIndexDeg * knockIndexDeg - band * band)
                : 0f;
        }

        /// <summary>Quanto a detonação da puxada multiplica o desgaste do miolo (1 = não detonou).</summary>
        public static float KnockWearMult(RunState st)
        {
            return 1f + PhysicsConstants.KnockWearPerDegSec * st.knockDegTime;
        }

        /// <summary>Desgaste a mais só nos pistões, por cima do <see cref="KnockWearMult"/>.</summary>
        public static float KnockPistonWearMult(RunState st)
        {
            return 1f + PhysicsConstants.KnockPistonWearPerDegSec * st.knockDegTime;
        }

        private static void Wear(float[] wear, float[] baseWear, PartSlot slot, float factor)
        {
            wear[(int)slot] = baseWear[(int)slot] * factor;
        }

        private static float HazardToProbability(float accumulatedHazard)
        {
            return 1f - Mathf.Exp(-Mathf.Max(0f, accumulatedHazard));
        }

        // =====================================================================
        //  DESGASTE POR PUXADA
        // =====================================================================

        /// <summary>
        /// Desgaste de cada peça depois de uma puxada, a partir da telemetria. Cada peça parte do
        /// seu desgaste base e é multiplicada pelo que sofreu:
        ///
        ///   Pistões, bielas, virabrequim, bloco
        ///             × combustível × (1 + 2,5·esforço acima de 60%) × detonação × tempo no corte
        ///   Cabeçote, comando, molas
        ///             × √combustível × giro acima do seguro × tempo no corte
        ///   Junta     × √combustível × pressão acima de 70% da segura
        ///   Turbina   × √combustível × pressão acima de 70% do máximo da turbina
        ///             × calor do 2-step acima do padrão (muito atraso, pouco enriquecimento) × tempo no 2-step
        ///             (gasta: sopra menos, enche devagar e pode estourar)
        ///   Bicos e bomba × combustível corrosivo (metanol / nitrometano)
        ///             (gasta: vazão menor → mistura pobre → detonação)
        ///   Câmbio    × esforço acima de 60% × número de trocas (diferencial: só o esforço)
        ///   Embreagem × energia de patinação na largada (cerâmica casa rápido e patina pouco)
        ///   Suspensão × piso irregular × empinadas
        ///             (gasta: controla pior a transferência de peso e copia pior o piso)
        ///   Pneus     × tempo patinando × burnout superaquecido × pista No Prep
        ///   Paraquedas  só quando abre
        ///
        /// Em caso de quebra, a peça quebrada vai a zero (em <c>CarBuild.ApplyWear</c>) e as
        /// vizinhas sofrem dano colateral. No modo Corrida Rápida/Dinamômetro simplesmente não se
        /// aplica o relatório ao carro.
        /// </summary>
        public static WearReport ComputeWear(VehicleSpec s, RunResult run)
        {
            RunState st = run.state;
            var report = new WearReport { failure = run.failure };
            float[] wear = report.wearBySlot;
            float[] baseWear = s.baseWearBySlot;

            float fuel = s.fuelWearMult;
            float sqrtFuel = Mathf.Sqrt(fuel);
            float limiterFactor = 1f + 0.4f * st.limiterTime;
            // Puxada interrompida gasta proporcionalmente menos (mínimo 30%: burnout e largada).
            float completed = Mathf.Clamp(st.distanceM / Mathf.Max(st.targetDistanceM, 1f), 0.3f, 1f);

            // ---- motor (parte de baixo): esforço, detonação e corte
            float bottomEndFactor = fuel * (1f + 2.5f * Mathf.Max(0f, st.peakEngineStress - 0.6f)) *
                                    KnockWearMult(st) * limiterFactor * s.bottomEndWearMult *
                                    (1f + 0.5f * Mathf.Min(1f, st.hazardOil * 10f));
            Wear(wear, baseWear, PartSlot.Pistoes, bottomEndFactor * KnockPistonWearMult(st));
            Wear(wear, baseWear, PartSlot.Bielas, bottomEndFactor);
            Wear(wear, baseWear, PartSlot.Virabrequim, bottomEndFactor);
            Wear(wear, baseWear, PartSlot.Bloco, bottomEndFactor);

            // ---- cabeçote: giro acima do seguro e corte; a junta sofre com a pressão
            float topEndFactor = sqrtFuel * (1f + 8f * Mathf.Max(0f, st.maxRpm / s.safeRpm - 0.98f)) * limiterFactor;
            Wear(wear, baseWear, PartSlot.Cabecote, topEndFactor);
            Wear(wear, baseWear, PartSlot.Comando, topEndFactor);
            Wear(wear, baseWear, PartSlot.Molas, topEndFactor);
            float boostRatio = st.maxLoadBar / Mathf.Max(s.safeBoostBar, 0.1f);
            Wear(wear, baseWear, PartSlot.Junta, sqrtFuel * (1f + 3f * Mathf.Max(0f, boostRatio - 0.7f)));

            if (s.hasTurbo)
            {
                // Trocas sem blow-off: o compressor engasga a cada troca.
                float surge = s.powerShift ? 0f : PhysicsConstants.CompressorSurgeWearPerShift * st.shiftCount * (1f - s.blowOffRetention);
                Wear(wear, baseWear, PartSlot.Turbina, sqrtFuel *
                    (1f + 2f * Mathf.Max(0f, st.maxBoostBar / Mathf.Max(s.turboMaxBoostBar, 0.1f) - 0.7f)) *
                    (1f + PhysicsConstants.TwoStepHeatWearK * st.twoStepTime * Mathf.Max(0f, s.twoStepHeat - 1f)) * (1f + surge));
                Wear(wear, baseWear, PartSlot.Wastegate, sqrtFuel);
                Wear(wear, baseWear, PartSlot.Intercooler, 1f);
            }

            // ---- alimentação: combustível corrosivo (metanol / nitrometano) come bico e bomba
            float corrosion = fuel > 1.5f ? fuel : 1f;
            Wear(wear, baseWear, PartSlot.Modulo, 1f);
            Wear(wear, baseWear, PartSlot.Bicos, corrosion);
            Wear(wear, baseWear, PartSlot.Bomba, corrosion);
            Wear(wear, baseWear, PartSlot.Admissao, 1f);
            Wear(wear, baseWear, PartSlot.ColetorEscape, sqrtFuel);
            Wear(wear, baseWear, PartSlot.Escape, sqrtFuel);

            // ---- transmissão
            float drivelineFactor = (1f + 2.5f * Mathf.Max(0f, st.peakGearboxStress - 0.6f)) * (1f + 0.04f * st.shiftCount);
            Wear(wear, baseWear, PartSlot.Cambio, drivelineFactor);
            Wear(wear, baseWear, PartSlot.Diferencial, 1f + 2.5f * Mathf.Max(0f, st.peakGearboxStress - 0.6f));
            if (s.drivetrain != DrivetrainType.FWD)
                Wear(wear, baseWear, PartSlot.Cardan, 1f + 2.5f * Mathf.Max(0f, st.peakGearboxStress - 0.6f));

            // No automático a embreagem fica parada (o conversor trabalha no lugar dela).
            if (!s.isAutomatic)
                Wear(wear, baseWear, PartSlot.Embreagem, 1f + st.clutchSlipEnergyKj / PhysicsConstants.ClutchSlipWearRefKj);

            // ---- chassi
            Wear(wear, baseWear, PartSlot.Suspensao, (1f + 2f * s.trackBumpiness) * (st.frontLiftTime > 0.2f ? 1.5f : 1f));
            Wear(wear, baseWear, PartSlot.Amortecedores, 1f + 2f * s.trackBumpiness);
            if (s.drivetrain == DrivetrainType.RWD) Wear(wear, baseWear, PartSlot.PneusDianteiros, 1f);
            Wear(wear, baseWear, PartSlot.Pneus, (1f + 0.5f * st.spinTime) * (1f + 0.6f * st.burnoutOverheatSec) *
                                                 (s.isNoPrep ? 1.3f : 1f));
            if (st.parachuteDeployed) Wear(wear, baseWear, PartSlot.Paraquedas, 1f);

            for (int i = 0; i < wear.Length; i++)
                wear[i] *= completed * PhysicsConstants.WearScale;

            // Dano colateral da quebra.
            switch (run.failure)
            {
                case FailureType.BielaQuebrada:
                case FailureType.VirabrequimQuebrado:
                case FailureType.BlocoRachado:
                case FailureType.MotorExplodiu:
                    // Biela solta leva pistão, cabeçote e às vezes fura o bloco.
                    wear[(int)PartSlot.Pistoes] += 0.35f;
                    wear[(int)PartSlot.Cabecote] += 0.35f;
                    wear[(int)PartSlot.Bloco] += 0.20f;
                    wear[(int)PartSlot.Turbina] += s.hasTurbo ? 0.20f : 0f;
                    break;
                case FailureType.PistaoFurado:
                case FailureType.PistaoQuebrado:
                    wear[(int)PartSlot.Cabecote] += 0.20f;
                    wear[(int)PartSlot.Bielas] += 0.15f;
                    break;
                case FailureType.ValvulaFlutuou:
                    // Válvula bate no pistão.
                    wear[(int)PartSlot.Pistoes] += 0.25f;
                    wear[(int)PartSlot.Cabecote] += 0.25f;
                    break;
                case FailureType.JuntaQueimada:
                case FailureType.CabecoteTrincado:
                    wear[(int)PartSlot.Pistoes] += 0.15f;
                    wear[(int)PartSlot.Cabecote] += 0.15f;
                    break;
                case FailureType.TurbinaEstourou:
                    // Pedaço do rotor engolido pela admissão.
                    wear[(int)PartSlot.Pistoes] += 0.15f;
                    wear[(int)PartSlot.Cabecote] += 0.10f;
                    break;
                case FailureType.CambioQuebrado:
                    wear[(int)PartSlot.Embreagem] += 0.15f;
                    break;
                case FailureType.SemieixoQuebrado:
                    wear[(int)PartSlot.Cambio] += 0.10f;
                    break;
                case FailureType.CardanQuebrado:
                    // Cardã solto bate no assoalho e arranca a saída do câmbio.
                    wear[(int)PartSlot.Cambio] += 0.10f;
                    wear[(int)PartSlot.Diferencial] += 0.05f;
                    break;
                case FailureType.BronzinaFundida:
                    // Bronzina fundida: risca o virabrequim e leva as bielas.
                    wear[(int)PartSlot.Bielas] += 0.35f;
                    wear[(int)PartSlot.Bloco] += 0.10f;
                    break;
            }

            return report;
        }
    }
}
