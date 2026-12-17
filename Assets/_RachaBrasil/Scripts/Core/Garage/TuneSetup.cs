using System;
using RachaBrasil.Data;
using UnityEngine;

namespace RachaBrasil.Garage
{
    /// <summary>
    /// Acerto fino (Nível 2 - Mapa) de um carro. Os valores aqui são o que o jogador PEDIU;
    /// o que o carro realmente consegue usar depende das peças (ver <see cref="TuningRules"/>).
    /// </summary>
    [Serializable]
    public sealed class TuneSetup
    {
        [Tooltip("Pressão de turbo alvo (bar). Só tem efeito com turbina e controle de pressão.")]
        public float boostBar;

        [Tooltip("Corte de giro (rpm máximo).")]
        public float revLimitRpm = 6000f;

        [Tooltip("Corte de giro de largada (Two-Step).")]
        public float twoStepRpm = 4000f;

        [Tooltip("Pressão de turbo na largada (bar): a injeção segura essa pressão no two-step e, na 1ª marcha, sobe dela " +
                 "até a do mapa na rampa (launchBoostRampSec). " +
                 "0 = a mesma do mapa (acompanha o mapa). Precisa de turbina e injeção programável.")]
        public float launchBoostBar;

        [Tooltip("Tempo (s) para a pressão subir da de largada até a do mapa depois de soltar o two-step (só na 1ª " +
                 "marcha). 0 = padrão (1,5 s); 6 s ou mais segura a pressão de largada a 1ª marcha inteira.")]
        public float launchBoostRampSec;

        [Tooltip("Embreagem deslizante: pressão base das molas (% da máxima). Decide quanto ela segura parada, na largada.")]
        public float clutchBasePct = TuningRules.ClutchBaseDefaultPct;

        [Tooltip("Embreagem deslizante: contrapeso (g). Aperta com o giro: mais contrapeso trava mais cedo.")]
        public float clutchCounterweightG = TuningRules.ClutchCounterweightDefaultG;

        [Tooltip("Ponto de ignição relativo ao mapa seguro (graus). Positivo = mais avanço = mais potência e mais risco.")]
        public float ignitionTimingDeg;

        [Tooltip("Relações de marcha. Só valem se o câmbio permitir relações customizadas.")]
        public float[] gearRatios;

        [Tooltip("Relação do diferencial. Só vale se o câmbio permitir relações customizadas.")]
        public float finalDrive = 4.11f;

        [Tooltip("Calibragem dos pneus de tração (psi).")]
        public float tirePressurePsi = 26f;

        [Tooltip("Nitro: abertura dos giclês, em % da dose máxima do kit.")]
        public float nitroShotPct = TuningRules.NitroShotDefaultPct;

        [Tooltip("Nitro: quanto tempo depois da largada o kit abre (s). Abrir na largada faz patinar.")]
        public float nitroDelaySec = TuningRules.NitroDelayDefaultSec;

        [Tooltip("Four-link: anti-squat (%). Mais anti-squat empurra a traseira para cima e bate o pneu no chão na " +
                 "largada; demais faz o pneu sapatear em pista ruim.")]
        public float antiSquatPct = TuningRules.AntiSquatDefaultPct;

        [Tooltip("Amortecedores reguláveis: extensão da frente (0 = solta, 1 = dura).")]
        public float damperFront = TuningRules.DamperDefault;

        [Tooltip("Amortecedores reguláveis: compressão de trás (0 = macia, 1 = dura).")]
        public float damperRear = TuningRules.DamperDefault;

        [Tooltip("Mapas da injeção programável (injeção, ignição, 2-step, compensações por tempo, pressão por " +
                 "marcha e shift light). Só têm efeito com injeção programável montada.")]
        public EcuMap ecu;

        /// <summary>Pressão de largada em vigor (bar): a configurada, ou a do mapa se não houver.</summary>
        public float EffectiveLaunchBoostBar
        {
            get { return launchBoostBar > 0f ? Mathf.Min(launchBoostBar, boostBar) : boostBar; }
        }

        /// <summary>Rampa da pressão de largada em vigor (s): a configurada, ou a padrão.</summary>
        public float EffectiveLaunchBoostRampSec
        {
            get { return launchBoostRampSec > 0f ? launchBoostRampSec : TuningRules.LaunchBoostRampDefaultSec; }
        }

        public TuneSetup Clone()
        {
            var copy = (TuneSetup)MemberwiseClone();
            copy.gearRatios = gearRatios != null ? (float[])gearRatios.Clone() : null;
            copy.ecu = ecu != null ? ecu.Clone() : null;
            return copy;
        }

        /// <summary>Acerto de fábrica para um carro com as peças originais.</summary>
        public static TuneSetup CreateDefault(CarData car, PartData tire)
        {
            var tune = new TuneSetup
            {
                boostBar = car.engine.factoryTurbo ? car.engine.factoryBoostBar : 0f,
                revLimitRpm = car.engine.redlineRpm,
                twoStepRpm = Mathf.Round(car.engine.redlineRpm * 0.65f / 100f) * 100f,
                ignitionTimingDeg = 0f,
                gearRatios = (float[])car.gearbox.gearRatios.Clone(),
                finalDrive = car.gearbox.finalDrive,
                tirePressurePsi = tire != null ? tire.optimalPressurePsi : 26f,
                ecu = EcuMap.CreateDefault(car.GearCount)
            };
            return tune;
        }

        /// <summary>
        /// Multiplica todas as relações por um fator: &lt; 1 alonga o câmbio (bom para 402 m),
        /// &gt; 1 encurta (bom para 201 m). Atalho para o slider "curto ↔ longo" da oficina.
        /// </summary>
        public void ScaleFinalDrive(float factor)
        {
            finalDrive = Mathf.Clamp(finalDrive * factor, TuningRules.FinalDriveMin, TuningRules.FinalDriveMax);
        }
    }

    /// <summary>Faixas válidas de cada parâmetro do acerto para um carro e suas peças.</summary>
    public struct TuneLimits
    {
        public bool canEditBoost;
        public float boostMin;
        public float boostMax;

        public float revLimitMin;
        public float revLimitMax;
        /// <summary>Giro seguro: acima disso o corte de giro configurado já gera risco de quebra.</summary>
        public float safeRpm;

        public bool hasTwoStep;
        public float twoStepMin;
        public float twoStepMax;

        /// <summary>Dá para fixar a pressão de largada (turbina + injeção com two-step e controle de pressão).</summary>
        public bool canEditLaunchBoost;
        public float launchBoostMin;
        /// <summary>Nunca passa da pressão do mapa.</summary>
        public float launchBoostMax;

        public bool canEditTiming;
        public float timingMin;
        public float timingMax;

        public bool canEditRatios;

        /// <summary>Kit de nitro montado: dose e atraso reguláveis.</summary>
        public bool canEditNitro;

        /// <summary>Four-link montado: anti-squat regulável.</summary>
        public bool canEditAntiSquat;

        /// <summary>Amortecedores reguláveis montados: extensão da frente e compressão de trás.</summary>
        public bool canEditDampers;

        /// <summary>Embreagem deslizante montada: pressão base e contrapeso reguláveis.</summary>
        public bool canEditClutch;

        public float pressureMin;
        public float pressureMax;

        /// <summary>Nível da injeção programável: 0 = sem mapas, 1 = básico, 2 = completo (ver <see cref="EcuMap.Tier"/>).</summary>
        public int ecuTier;

        /// <summary>Tem mapas de injeção e ignição para editar.</summary>
        public bool HasEcu
        {
            get { return ecuTier >= 1; }
        }

        /// <summary>Compensações por tempo depois da largada e pressão por marcha.</summary>
        public bool HasAdvancedEcu
        {
            get { return ecuTier >= 2; }
        }
    }

    /// <summary>
    /// Regras que ligam as peças (Nível 1) ao que pode ser ajustado no mapa (Nível 2).
    /// Fonte única de verdade usada pela oficina (UI) e pelo <c>CarPhysicsCalculator</c>.
    /// </summary>
    public static class TuningRules
    {
        public const float TimingMinDeg = -10f;
        public const float TimingMaxDeg = 10f;
        public const float PressureMinPsi = 4f;
        public const float PressureMaxPsi = 45f;
        public const float GearRatioMin = 0.50f;
        public const float GearRatioMax = 5.00f;
        public const float FinalDriveMin = 2.00f;
        public const float FinalDriveMax = 6.50f;
        public const float BoostMinBar = 0.2f;

        public const float NitroShotDefaultPct = 50f;
        public const float NitroShotMinPct = 10f;
        public const float NitroShotMaxPct = 100f;
        public const float NitroDelayDefaultSec = 0.5f;
        public const float NitroDelayMaxSec = 3f;
        public const float AntiSquatMinPct = 50f;
        public const float AntiSquatMaxPct = 150f;
        public const float AntiSquatDefaultPct = 100f;
        public const float DamperDefault = 0.5f;
        /// <summary>
        /// Pressão de largada mínima: quase a turbina vazia. Carro que patina larga melhor assim e
        /// deixa a pressão subir com a rampa (<see cref="LaunchBoostRampDefaultSec"/>).
        /// </summary>
        public const float LaunchBoostMinBar = 0.05f;

        /// <summary>
        /// Rampa da pressão de largada: depois de soltar o two-step, o teto da pressão sobe em linha
        /// reta da pressão de largada até a do mapa neste tempo (pressão por tempo). Antes o teto
        /// valia a 1ª marcha inteira, e largar sem two-step (turbina vazia, enchendo no meio da 1ª)
        /// ganhava de qualquer acerto do two-step nos carros que patinam. Em pista lisa, segurar a
        /// pressão baixa a 1ª inteira (<see cref="LaunchBoostRampHoldSec"/>) ainda é a melhor saída.
        /// </summary>
        public const float LaunchBoostRampDefaultSec = 1.5f;
        public const float LaunchBoostRampMinSec = 0.5f;
        /// <summary>Daqui para cima a rampa não sobe: segura a pressão de largada a 1ª marcha inteira.</summary>
        public const float LaunchBoostRampHoldSec = 6f;

        /// <summary>
        /// Regulagem da embreagem deslizante: pressão base das molas (% da máxima) e contrapeso (g).
        /// O padrão de fábrica é um meio-termo; para render, ela precisa ser acertada para a pista.
        /// </summary>
        public const float ClutchBaseMinPct = 20f;
        public const float ClutchBaseMaxPct = 100f;
        public const float ClutchBaseDefaultPct = 50f;
        public const float ClutchCounterweightMaxG = 60f;
        public const float ClutchCounterweightDefaultG = 20f;

        /// <summary>Quanto o jogador pode configurar o corte ACIMA do giro seguro (por conta e risco).</summary>
        public const float OverRevAllowanceRpm = 1500f;

        /// <summary>Folga da turbina original acima da pressão de fábrica (bar).</summary>
        public const float FactoryTurboHeadroomBar = 0.6f;

        /// <summary>
        /// Giro seguro = corte de fábrica + bônus das molas e válvulas (parte de cima) + o MENOR bônus
        /// entre pistões, bielas e virabrequim (parte de baixo: o mais fraco manda). Curso mais longo ou
        /// biela mais curta aceleram o pistão: a parte de baixo perde giro (<see cref="EngineAssembly.RevFactor"/>).
        /// </summary>
        public static float GetSafeRpm(CarBuild build)
        {
            return Mathf.Min(GetValvetrainSafeRpm(build), OilPumpMaxRpm(build));
        }

        /// <summary>Giro seguro só do miolo e do cabeçote (sem a bomba de óleo).</summary>
        public static float GetValvetrainSafeRpm(CarBuild build)
        {
            float bottom = build.car.engine.redlineRpm + BottomEndRevBonus(build);
            bottom *= EngineAssembly.RevFactor(build);
            PartData springs = build.GetPart(PartSlot.Molas);
            return bottom + (springs != null ? springs.revLimitBonusRpm : 0f);
        }

        /// <summary>
        /// Até onde a bomba de óleo segura a pressão: a interna original cavita acima de 15% do corte de fábrica;
        /// a externa (qualquer número de estágios) não limita.
        /// </summary>
        public static float OilPumpMaxRpm(CarBuild build)
        {
            PartData pump = build.GetPart(PartSlot.BombaOleo);
            if (pump != null && pump.oilPumpStages > 0) return 99999f;
            return Mathf.Round(build.car.engine.redlineRpm * StockOilPumpRpmFactor / 50f) * 50f;
        }

        /// <summary>A bomba de óleo é quem segura o giro seguro (e não as molas ou o miolo)?</summary>
        public static bool IsRevLimitedByOilPump(CarBuild build)
        {
            return OilPumpMaxRpm(build) < GetValvetrainSafeRpm(build) - 1f;
        }

        /// <summary>A bomba de óleo interna original aguenta até este múltiplo do corte de fábrica.</summary>
        public const float StockOilPumpRpmFactor = 1.15f;

        private static readonly PartSlot[] RevLimitingSlots = { PartSlot.Pistoes, PartSlot.Bielas, PartSlot.Virabrequim };

        /// <summary>Giro extra que a parte de baixo do motor aguenta: o menor entre pistões, bielas e virabrequim.</summary>
        public static float BottomEndRevBonus(CarBuild build)
        {
            float min = float.MaxValue;
            for (int i = 0; i < RevLimitingSlots.Length; i++)
            {
                PartData part = build.GetPart(RevLimitingSlots[i]);
                min = Mathf.Min(min, part != null ? part.revLimitBonusRpm : 0f);
            }

            return min;
        }

        /// <summary>Pressão máxima que a turbina instalada sustenta (0 se aspirado).</summary>
        public static float GetTurboMaxBoostBar(CarBuild build)
        {
            PartData turbo = build.GetPart(PartSlot.Turbina);
            if (turbo == null) return 0f;
            PartData wastegate = build.GetPart(PartSlot.Wastegate);
            float extra = wastegate != null ? wastegate.wastegateExtraBoostBar : 0f;
            if (turbo.isFactoryMatchedTurbo)
                return build.car.engine.factoryBoostBar + FactoryTurboHeadroomBar + extra;
            return turbo.turboMaxBoostBar + extra;
        }

        /// <summary>
        /// Pressão efetivamente usada pelo carro: a do mapa se houver controle eletrônico,
        /// senão a pressão de fábrica (turbo original) ou a mola da válvula de alívio.
        /// </summary>
        public static float GetEffectiveBoostBar(CarBuild build)
        {
            PartData turbo = build.GetPart(PartSlot.Turbina);
            if (turbo == null) return 0f;

            float max = GetTurboMaxBoostBar(build);
            PartData injection = build.GetPart(PartSlot.Modulo);
            bool boostControl = injection != null && injection.hasBoostControl;
            if (boostControl)
                return Mathf.Clamp(build.tune.boostBar, BoostMinBar, max);

            float fixedBoost = turbo.isFactoryMatchedTurbo ? build.car.engine.factoryBoostBar : turbo.wastegateSpringBar;
            return Mathf.Min(fixedBoost, max);
        }

        public static bool HasTwoStep(CarBuild build)
        {
            PartData injection = build.GetPart(PartSlot.Modulo);
            return (injection != null && injection.hasTwoStep) || build.car.engine.hasFactoryLaunchControl;
        }

        /// <summary>
        /// Pressão de largada configurável? Precisa de turbina e de uma injeção que tenha two-step e
        /// controle eletrônico de pressão (a injeção programável). Turbo de fábrica com launch control
        /// de fábrica mas sem injeção programável não regula: a pressão fica na mola.
        /// </summary>
        public static bool CanEditLaunchBoost(CarBuild build)
        {
            if (!build.HasTurbo) return false;
            PartData injection = build.GetPart(PartSlot.Modulo);
            return injection != null && injection.hasBoostControl && injection.hasTwoStep;
        }

        public static TuneLimits GetLimits(CarBuild build)
        {
            EngineSpec engine = build.car.engine;
            PartData injection = build.GetPart(PartSlot.Modulo);
            PartData gearbox = build.GetPart(PartSlot.Cambio);
            bool programmable = injection != null && injection.isProgrammable;

            float safeRpm = GetSafeRpm(build);
            var limits = new TuneLimits
            {
                canEditBoost = build.HasTurbo && injection != null && injection.hasBoostControl,
                boostMin = BoostMinBar,
                boostMax = GetTurboMaxBoostBar(build),
                safeRpm = safeRpm,
                revLimitMin = Mathf.Max(engine.idleRpm + 1500f, engine.redlineRpm - 2000f),
                revLimitMax = safeRpm + OverRevAllowanceRpm,
                hasTwoStep = HasTwoStep(build),
                twoStepMin = engine.idleRpm + 600f,
                canEditTiming = programmable,
                timingMin = TimingMinDeg,
                timingMax = TimingMaxDeg,
                canEditRatios = gearbox != null && gearbox.allowsCustomRatios,
                pressureMin = PressureMinPsi,
                pressureMax = PressureMaxPsi,
                ecuTier = EcuMap.Tier(injection)
            };
            limits.twoStepMax = limits.revLimitMax - 200f;
            limits.canEditLaunchBoost = CanEditLaunchBoost(build);
            PartData clutch = build.GetPart(PartSlot.Embreagem);
            limits.canEditClutch = clutch != null && clutch.clutchSlipper && !build.IsAutomatic;
            limits.canEditNitro = build.HasNitro;
            PartData bars = build.GetPart(PartSlot.BarrasTracao);
            limits.canEditAntiSquat = bars != null && bars.adjustableAntiSquat;
            PartData dampers = build.GetPart(PartSlot.Amortecedores);
            limits.canEditDampers = dampers != null && dampers.adjustableDampers;
            limits.launchBoostMin = LaunchBoostMinBar;
            limits.launchBoostMax = GetEffectiveBoostBar(build);
            return limits;
        }

        /// <summary>
        /// Ajusta o acerto do carro para caber nas faixas válidas das peças atuais.
        /// Chame sempre que uma peça for trocada.
        /// </summary>
        public static void ClampTune(CarBuild build)
        {
            TuneSetup tune = build.tune;
            CarData car = build.car;
            TuneLimits limits = GetLimits(build);

            tune.revLimitRpm = Mathf.Clamp(tune.revLimitRpm, limits.revLimitMin, limits.revLimitMax);
            tune.twoStepRpm = Mathf.Clamp(tune.twoStepRpm, limits.twoStepMin, Mathf.Min(limits.twoStepMax, tune.revLimitRpm - 200f));
            tune.tirePressurePsi = Mathf.Clamp(tune.tirePressurePsi, limits.pressureMin, limits.pressureMax);
            tune.ignitionTimingDeg = limits.canEditTiming
                ? Mathf.Clamp(tune.ignitionTimingDeg, limits.timingMin, limits.timingMax)
                : 0f;

            if (!build.HasTurbo)
                tune.boostBar = 0f;
            else if (limits.canEditBoost)
                tune.boostBar = Mathf.Clamp(tune.boostBar, limits.boostMin, limits.boostMax);
            else
                tune.boostBar = GetEffectiveBoostBar(build);

            // Pressão de largada: 0 = a mesma do mapa (e acompanha a do mapa); só guarda valor
            // quando fica abaixo dela.
            if (!limits.canEditLaunchBoost || tune.launchBoostBar <= 0f || tune.launchBoostBar >= tune.boostBar - 0.001f)
                tune.launchBoostBar = 0f;
            else
                tune.launchBoostBar = Mathf.Max(tune.launchBoostBar, LaunchBoostMinBar);

            // Rampa: 0 = padrão; senão entre a mínima e "segura a 1ª inteira".
            if (!limits.canEditLaunchBoost || tune.launchBoostRampSec <= 0f)
                tune.launchBoostRampSec = 0f;
            else
                tune.launchBoostRampSec = Mathf.Clamp(tune.launchBoostRampSec, LaunchBoostRampMinSec, LaunchBoostRampHoldSec);

            // Embreagem: a regulagem fica guardada mesmo sem a deslizante montada.
            tune.clutchBasePct = Mathf.Clamp(tune.clutchBasePct, ClutchBaseMinPct, ClutchBaseMaxPct);
            tune.clutchCounterweightG = Mathf.Clamp(tune.clutchCounterweightG, 0f, ClutchCounterweightMaxG);

            int gearCount = build.GearCount;
            bool ratiosValid = tune.gearRatios != null && tune.gearRatios.Length == gearCount;
            if (!limits.canEditRatios || !ratiosValid)
            {
                tune.gearRatios = (float[])build.StockGearRatios.Clone();
                if (!limits.canEditRatios) tune.finalDrive = build.StockFinalDrive;
            }

            // Nitro, four-link e amortecedores: a regulagem fica guardada mesmo sem a peça.
            tune.nitroShotPct = Mathf.Clamp(tune.nitroShotPct, NitroShotMinPct, NitroShotMaxPct);
            tune.nitroDelaySec = Mathf.Clamp(tune.nitroDelaySec, 0f, NitroDelayMaxSec);
            tune.antiSquatPct = Mathf.Clamp(tune.antiSquatPct, AntiSquatMinPct, AntiSquatMaxPct);
            tune.damperFront = Mathf.Clamp01(tune.damperFront);
            tune.damperRear = Mathf.Clamp01(tune.damperRear);

            for (int i = 0; i < tune.gearRatios.Length; i++)
                tune.gearRatios[i] = Mathf.Clamp(tune.gearRatios[i], GearRatioMin, GearRatioMax);
            tune.finalDrive = Mathf.Clamp(tune.finalDrive, FinalDriveMin, FinalDriveMax);

            ClampEcu(build, limits);
        }

        /// <summary>
        /// Mapas da injeção nas faixas válidas. O mapa continua guardado mesmo sem injeção
        /// programável (é só não usar): ao voltar a montar o módulo ele está lá.
        /// </summary>
        private static void ClampEcu(CarBuild build, TuneLimits limits)
        {
            TuneSetup tune = build.tune;
            if (tune.ecu == null) tune.ecu = EcuMap.CreateDefault(build.GearCount);
            EcuMap ecu = tune.ecu;
            ecu.Sanitize(build.GearCount);

            // Pressão por marcha: nunca acima da pressão do mapa; igual a ela = "cheia" (0).
            for (int i = 0; i < ecu.boostByGearBar.Length; i++)
            {
                float bar = ecu.boostByGearBar[i];
                if (!build.HasTurbo || bar <= 0f || bar >= tune.boostBar - 0.001f) ecu.boostByGearBar[i] = 0f;
                else ecu.boostByGearBar[i] = Mathf.Max(bar, BoostMinBar);
            }

            // Shift light: 0 = automático; senão entre o giro de torque e o corte.
            float shiftMin = ShiftLightMinRpm(build);
            for (int i = 0; i < ecu.shiftRpm.Length; i++)
            {
                if (ecu.shiftRpm[i] <= 0f) continue;
                ecu.shiftRpm[i] = Mathf.Clamp(ecu.shiftRpm[i], shiftMin, tune.revLimitRpm);
            }

            // Rotação por tempo: entre o giro mínimo do two-step e o corte.
            for (int i = 0; i < ecu.rpmByTime.Length; i++)
            {
                if (ecu.rpmByTime[i] <= 0f) ecu.rpmByTime[i] = tune.revLimitRpm;
                ecu.rpmByTime[i] = Mathf.Clamp(ecu.rpmByTime[i], limits.twoStepMin, tune.revLimitRpm);
            }
        }

        /// <summary>Menor giro que o shift light aceita (abaixo disso o motor nem fez força ainda).</summary>
        public static float ShiftLightMinRpm(CarBuild build)
        {
            return Mathf.Round(Mathf.Max(build.car.engine.idleRpm + 1500f, build.car.engine.naPeakTorqueRpm) / 100f) * 100f;
        }

        /// <summary>Eixo de rotação dos mapas da injeção para as peças montadas.</summary>
        public static float[] EcuRpmAxis(CarBuild build)
        {
            return EcuMap.RpmAxis(GetLimits(build).revLimitMax);
        }

        /// <summary>Eixo de pressão dos mapas da injeção (bar) para a turbina montada.</summary>
        public static float[] EcuBoostAxis(CarBuild build)
        {
            return EcuMap.BoostAxis(Mathf.Max(GetTurboMaxBoostBar(build), 0.5f));
        }
    }
}
