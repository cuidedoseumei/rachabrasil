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

        [Tooltip("Pressão de turbo na largada (bar): a injeção segura essa pressão no two-step e na 1ª marcha. " +
                 "0 = a mesma do mapa (acompanha o mapa). Precisa de turbina e injeção programável.")]
        public float launchBoostBar;

        [Tooltip("Ponto de ignição relativo ao mapa seguro (graus). Positivo = mais avanço = mais potência e mais risco.")]
        public float ignitionTimingDeg;

        [Tooltip("Relações de marcha. Só valem se o câmbio permitir relações customizadas.")]
        public float[] gearRatios;

        [Tooltip("Relação do diferencial. Só vale se o câmbio permitir relações customizadas.")]
        public float finalDrive = 4.11f;

        [Tooltip("Calibragem dos pneus de tração (psi).")]
        public float tirePressurePsi = 26f;

        /// <summary>Pressão de largada em vigor (bar): a configurada, ou a do mapa se não houver.</summary>
        public float EffectiveLaunchBoostBar
        {
            get { return launchBoostBar > 0f ? Mathf.Min(launchBoostBar, boostBar) : boostBar; }
        }

        public TuneSetup Clone()
        {
            var copy = (TuneSetup)MemberwiseClone();
            copy.gearRatios = gearRatios != null ? (float[])gearRatios.Clone() : null;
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
                tirePressurePsi = tire != null ? tire.optimalPressurePsi : 26f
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

        public float pressureMin;
        public float pressureMax;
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

        /// <summary>Quanto o jogador pode configurar o corte ACIMA do giro seguro (por conta e risco).</summary>
        public const float OverRevAllowanceRpm = 1500f;

        /// <summary>Folga da turbina original acima da pressão de fábrica (bar).</summary>
        public const float FactoryTurboHeadroomBar = 0.6f;

        /// <summary>Giro seguro = corte de fábrica + bônus do cabeçote (molas) + bônus do miolo.</summary>
        public static float GetSafeRpm(CarBuild build)
        {
            float rpm = build.car.engine.redlineRpm;
            PartData head = build.GetPart(PartSlot.Cabecote);
            PartData internals = build.GetPart(PartSlot.Miolo);
            if (head != null) rpm += head.revLimitBonusRpm;
            if (internals != null) rpm += internals.revLimitBonusRpm;
            return rpm;
        }

        /// <summary>Pressão máxima que a turbina instalada sustenta (0 se aspirado).</summary>
        public static float GetTurboMaxBoostBar(CarBuild build)
        {
            PartData turbo = build.GetPart(PartSlot.Turbina);
            if (turbo == null) return 0f;
            if (turbo.isFactoryMatchedTurbo)
                return build.car.engine.factoryBoostBar + FactoryTurboHeadroomBar;
            return turbo.turboMaxBoostBar;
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
            PartData injection = build.GetPart(PartSlot.Injecao);
            bool boostControl = injection != null && injection.hasBoostControl;
            if (boostControl)
                return Mathf.Clamp(build.tune.boostBar, BoostMinBar, max);

            float fixedBoost = turbo.isFactoryMatchedTurbo ? build.car.engine.factoryBoostBar : turbo.wastegateSpringBar;
            return Mathf.Min(fixedBoost, max);
        }

        public static bool HasTwoStep(CarBuild build)
        {
            PartData injection = build.GetPart(PartSlot.Injecao);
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
            PartData injection = build.GetPart(PartSlot.Injecao);
            return injection != null && injection.hasBoostControl && injection.hasTwoStep;
        }

        public static TuneLimits GetLimits(CarBuild build)
        {
            EngineSpec engine = build.car.engine;
            PartData injection = build.GetPart(PartSlot.Injecao);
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
                pressureMax = PressureMaxPsi
            };
            limits.twoStepMax = limits.revLimitMax - 200f;
            limits.canEditLaunchBoost = CanEditLaunchBoost(build);
            limits.launchBoostMin = BoostMinBar;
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
                tune.launchBoostBar = Mathf.Max(tune.launchBoostBar, BoostMinBar);

            int gearCount = car.GearCount;
            bool ratiosValid = tune.gearRatios != null && tune.gearRatios.Length == gearCount;
            if (!limits.canEditRatios || !ratiosValid)
            {
                tune.gearRatios = (float[])car.gearbox.gearRatios.Clone();
                if (!limits.canEditRatios) tune.finalDrive = car.gearbox.finalDrive;
            }

            for (int i = 0; i < tune.gearRatios.Length; i++)
                tune.gearRatios[i] = Mathf.Clamp(tune.gearRatios[i], GearRatioMin, GearRatioMax);
            tune.finalDrive = Mathf.Clamp(tune.finalDrive, FinalDriveMin, FinalDriveMax);
        }
    }
}
