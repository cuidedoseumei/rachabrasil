using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Career
{
    /// <summary>Um passo do acerto do preparador: o que ele está acertando e quanto já foi (0 a 1).</summary>
    public struct PreparerStep
    {
        public readonly string stage;
        public readonly float progress;

        public PreparerStep(string stage, float progress)
        {
            this.stage = stage;
            this.progress = progress;
        }
    }

    /// <summary>
    /// As duas opções do acerto do preparador: com garantia ele acerta com no máximo 1% de chance de
    /// quebra por puxada; sem garantia ele puxa mais o carro, até 5%.
    /// </summary>
    public enum PreparerWarranty
    {
        ComGarantia = 0,
        SemGarantia = 1
    }

    /// <summary>
    /// O acerto completo do preparador: com as peças montadas, ele procura o menor tempo na pista de
    /// referência mexendo em tudo que o carro deixa mexer, sempre dentro da margem de segurança de
    /// <see cref="TuneSafety"/>: chance de quebrar motor ou câmbio por puxada até o limite da opção
    /// (<see cref="MaxRiskFor"/>: 1% com garantia, 5% sem garantia) e calor da embreagem deslizante:
    ///   · pressão do turbo (com controle eletrônico de pressão), com o mapa refeito para cada pressão;
    ///   · mapas de injeção e ignição por rotação com 99% do acertado (<see cref="CarPhysicsCalculator.GeneratePreparerEcuMap"/>);
    ///   · corte de giro;
    ///   · largada: giro do two-step, pressão de largada, rampa e embreagem deslizante;
    ///   · 2-step: atraso e enriquecimento, sem gastar a turbina mais que o 2-step de fábrica;
    ///   · shift light de cada marcha;
    ///   · pressão por marcha, compensações por tempo (ponto e rotação) e controle de tração ativo,
    ///     com o módulo completo.
    /// O que não ganha tempo fica no automático (0 / desligado).
    /// </summary>
    public static class PreparerTuner
    {
        /// <summary>Ganho mínimo (s) para o preparador deixar um ajuste fora do automático.</summary>
        public const float MinGainSec = 0.002f;

        /// <summary>Chance de quebra por puxada que o acerto com garantia aceita, no máximo.</summary>
        public const float WarrantyMaxRisk = 0.01f;

        /// <summary>Chance de quebra por puxada que o acerto sem garantia aceita, no máximo.</summary>
        public const float NoWarrantyMaxRisk = 0.05f;

        /// <summary>
        /// Chance de quebrar motor ou câmbio por puxada que a opção aceita (sem o risco próprio do
        /// combustível e sem o desgaste das peças, que o acerto não muda).
        /// </summary>
        public static float MaxRiskFor(PreparerWarranty warranty)
        {
            return warranty == PreparerWarranty.SemGarantia ? NoWarrantyMaxRisk : WarrantyMaxRisk;
        }

        /// <summary>Nome da opção para o jogador ("com garantia" / "sem garantia").</summary>
        public static string Label(PreparerWarranty warranty)
        {
            return warranty == PreparerWarranty.SemGarantia ? "sem garantia" : "com garantia";
        }

        /// <summary>A opção do acerto do preparador que está no carro (vale só se o mapa for do preparador).</summary>
        public static PreparerWarranty WarrantyOf(CarBuild build)
        {
            return build.tune.ecu != null && build.tune.ecu.preparerNoWarranty ? PreparerWarranty.SemGarantia : PreparerWarranty.ComGarantia;
        }

        private static readonly float[] TimeRetardDeg = { 2f, 4f, 6f, 9f, 12f, 16f, 20f, 25f };
        private static readonly float[] TimeSpanSec = { 0.5f, 1f, 1.5f, 2f, 3f };
        private static readonly float[] TwoStepRetards = { 0f, 5f, 10f, 12.5f, 15f };

        /// <summary>
        /// Acerta o carro inteiro para a pista (ver a classe) de uma vez. Sem pista, só o mapa. Devolve
        /// falso sem injeção programável.
        /// </summary>
        public static bool Tune(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201,
            PreparerWarranty warranty = PreparerWarranty.ComGarantia)
        {
            if (!TuningRules.GetLimits(build).HasEcu) return false;
            foreach (PreparerStep unused in Steps(build, track, distance, warranty)) { }
            return true;
        }

        /// <summary>
        /// O mesmo acerto aos pedaços, para o jogo não travar: cada passo diz o que o preparador está
        /// acertando e quanto já foi. O carro só fica pronto no fim, e o acerto pode vir num objeto novo
        /// (leia build.tune de novo depois).
        /// </summary>
        public static IEnumerable<PreparerStep> Steps(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201,
            PreparerWarranty warranty = PreparerWarranty.ComGarantia)
        {
            // O limite da opção vale só enquanto o preparador trabalha: entre um passo e outro o jogo
            // pode acertar outros carros (rivais) com a margem padrão.
            // Sem garantia ele faz primeiro o acerto com garantia e depois puxa mais a partir dele, só
            // ficando com o que ganhar tempo: com o pneu no limite, pressão a mais vira patinação, e o
            // acerto sem garantia nunca pode sair mais lento que o com garantia.
            bool twoRounds = warranty == PreparerWarranty.SemGarantia && track != null;
            if (twoRounds)
                foreach (PreparerStep step in Limited(StepsWithin(build, track, distance, PreparerWarranty.ComGarantia, false),
                             WarrantyMaxRisk, 0f, 0.5f, true))
                    yield return step;
            foreach (PreparerStep step in Limited(StepsWithin(build, track, distance, warranty, twoRounds),
                         MaxRiskFor(warranty), twoRounds ? 0.5f : 0f, twoRounds ? 0.5f : 1f, false))
                yield return step;
        }

        /// <summary>Passos com o limite de risco valendo só enquanto cada um roda, com o progresso na faixa dada.</summary>
        private static IEnumerable<PreparerStep> Limited(IEnumerable<PreparerStep> steps, float limit, float from, float span,
            bool skipDone)
        {
            using (IEnumerator<PreparerStep> work = steps.GetEnumerator())
            {
                while (true)
                {
                    PreparerStep step;
                    using (TuneSafety.UseRiskLimit(limit, true))
                    {
                        if (!work.MoveNext()) yield break;
                        step = work.Current;
                    }

                    if (skipDone && step.stage == StageDone) continue;
                    yield return new PreparerStep(step.stage, from + span * step.progress);
                }
            }
        }

        /// <param name="refine">Parte do acerto que já está no carro (o com garantia) e só troca o que ganhar tempo.</param>
        private static IEnumerable<PreparerStep> StepsWithin(CarBuild build, TrackData track, RaceDistance distance,
            PreparerWarranty warranty, bool refine)
        {
            TuningRules.ClampTune(build);
            TuneLimits limits = TuningRules.GetLimits(build);
            if (!limits.HasEcu) yield break;
            yield return new PreparerStep(StageMap, 0f);
            if (track == null)
            {
                CarPhysicsCalculator.GeneratePreparerEcuMap(build);
                build.tune.ecu.preparerNoWarranty = warranty == PreparerWarranty.SemGarantia;
                yield break;
            }

            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
            var trial = new Trial(build, track, distance);
            TuneSetup start = refine ? build.tune.Clone() : null;
            float startTime = refine ? trial.Score() : float.MaxValue;

            // O que sobrou de um acerto antigo sai: o preparador começa do automático.
            if (!refine) ResetPreparerWork(build);
            TuningRules.ClampTune(build);

            // 1) Pressão (refaz o mapa e a largada para cada uma) e, sem ela, só o mapa e a largada.
            if (build.HasTurbo && limits.canEditBoost)
            {
                int count = 0;
                foreach (string stage in TuneBoost(trial, limits, refine))
                    yield return new PreparerStep(stage, Mathf.Min(0.33f, 0.04f + 0.06f * count++));
            }
            else if (!refine)
            {
                CarPhysicsCalculator.GeneratePreparerEcuMap(build);
                yield return new PreparerStep(StageLaunch, 0.1f);
                Launch(trial);
            }
            
            // 2) O resto, duas voltas: um ajuste muda o melhor dos outros.
            for (int pass = 0; pass < 2; pass++)
            {
                float from = 0.35f + 0.32f * pass;
                yield return new PreparerStep(StageRevLimit, from);
                TuneRevLimit(trial, limits);
                if (limits.hasTwoStep)
                {
                    yield return new PreparerStep(StageTwoStep, from + 0.03f);
                    TuneTwoStep(trial);
                }

                foreach (string stage in TuneShiftLights(trial)) yield return new PreparerStep(stage, from + 0.06f);
                if (limits.HasAdvancedEcu && build.HasTurbo)
                    foreach (string stage in TuneBoostByGear(trial)) yield return new PreparerStep(stage, from + 0.12f);
                if (limits.HasAdvancedEcu)
                {
                    foreach (string stage in TuneTimeTiming(trial)) yield return new PreparerStep(stage, from + 0.17f);
                    foreach (string stage in TuneTimeRpm(trial, limits)) yield return new PreparerStep(stage, from + 0.22f);
                    // O controle de tração por último: ele só segura o que sobrar de patinação.
                    if (pass == 1)
                        foreach (string stage in TuneTraction(trial)) yield return new PreparerStep(stage, from + 0.25f);
                }

                // A largada de novo no fim de cada volta (na primeira, só se algo mudou o que ela sente).
                if (pass == 0 && !trial.ChangedSinceLaunch) continue;
                yield return new PreparerStep(StageLaunch, from + 0.27f);
                Launch(trial);
            }

            // Puxar mais que não ganhou tempo volta para o acerto de partida.
            if (refine && trial.Score() > startTime - MinGainSec) trial.Restore(start);

            // (a busca da pressão pode ter trocado o acerto inteiro: build.tune, não o do começo)
            TuningRules.ClampTune(build);
            build.tune.ecu.preparerSignature = CarPhysicsCalculator.PreparerSignature(build);
            build.tune.ecu.preparerNoWarranty = warranty == PreparerWarranty.SemGarantia;
            yield return new PreparerStep(StageDone, 1f);
        }

        /// <summary>O que sobrou de um acerto antigo sai: o preparador começa do automático.</summary>
        private static void ResetPreparerWork(CarBuild build)
        {
            EcuMap ecu = build.tune.ecu;
            ecu.timeTimingEnabled = false;
            ecu.timeRpmEnabled = false;
            for (int i = 0; i < ecu.timingByTimeDeg.Length; i++) ecu.timingByTimeDeg[i] = 0f;
            for (int i = 0; i < ecu.boostByGearBar.Length; i++) ecu.boostByGearBar[i] = 0f;
            for (int i = 0; i < ecu.shiftRpm.Length; i++) ecu.shiftRpm[i] = 0f;
            ecu.ResetTraction();
        }

        public const string StageDone = "pronto";
        public const string StageMap = "mapas de injeção e ignição";
        public const string StageBoost = "pressão do turbo";
        public const string StageLaunch = "largada";
        public const string StageRevLimit = "corte de giro";
        public const string StageTwoStep = "2-step";
        public const string StageShiftLight = "shift light";
        public const string StageBoostByGear = "pressão por marcha";
        public const string StageTimeComp = "compensações por tempo";
        public const string StageTraction = "controle de tração";

        // =====================================================================
        //  CONTROLE DE TRAÇÃO
        // =====================================================================

        private static readonly float[] TractionTargetPct = { 8f, 10f, 12f, 15f, 20f };
        private static readonly float[] TractionReactions = { 3f, 5f, 8f };
        private static readonly float[] TractionStartsSec = { 0.2f, 0.4f };
        private static readonly float[] TractionRetards = { 10f, 20f, 30f };
        private static readonly float[] TractionCuts = { 0f, 30f, 60f, 90f };
        private static readonly float[] TractionBoostCuts = { 0f, 0.3f, 0.6f };

        /// <summary>
        /// Controle de tração ativo: alvo de patinação, reação e início; depois quanto atrasa, quanto
        /// corta e quanto tira do turbo. Fica desligado se não ganhar tempo nesta pista.
        /// </summary>
        private static IEnumerable<string> TuneTraction(Trial trial)
        {
            EcuMap ecu = trial.build.tune.ecu;
            ecu.ResetTraction();
            float bestTime = trial.Score();
            float offTime = bestTime;
            float bestTarget = 0f, bestReaction = EcuMap.DefaultTractionReaction, bestStart = 0f;
            foreach (float target in TractionTargetPct)
            {
                yield return StageTraction;
                foreach (float reaction in TractionReactions)
                {
                    FillTraction(ecu, target, reaction, 0f);
                    float time = trial.Score();
                    if (time < bestTime - MinGainSec)
                    {
                        bestTime = time;
                        bestTarget = target;
                        bestReaction = reaction;
                    }
                }
            }

            if (bestTarget <= 0f)
            {
                ecu.ResetTraction();
                yield break;
            }

            // Esperar um pouco depois da largada (a embreagem ainda patinando) ajuda?
            yield return StageTraction;
            foreach (float start in TractionStartsSec)
            {
                FillTraction(ecu, bestTarget, bestReaction, start);
                float time = trial.Score();
                if (time < bestTime - MinGainSec)
                {
                    bestTime = time;
                    bestStart = start;
                }
            }

            // Quanto ele mexe: atraso e corte, e no turbo a pressão.
            FillTraction(ecu, bestTarget, bestReaction, bestStart);
            float bestRetard = ecu.tractionRetardDeg, bestCut = ecu.tractionCutPct;
            yield return StageTraction;
            foreach (float retard in TractionRetards)
            foreach (float cut in TractionCuts)
            {
                if (retard <= 0f && cut <= 0f) continue;
                ecu.tractionRetardDeg = retard;
                ecu.tractionCutPct = cut;
                float time = trial.Score();
                if (time < bestTime - MinGainSec)
                {
                    bestTime = time;
                    bestRetard = retard;
                    bestCut = cut;
                }
            }

            ecu.tractionRetardDeg = bestRetard;
            ecu.tractionCutPct = bestCut;
            if (trial.build.HasTurbo)
            {
                float bestBoostCut = 0f;
                foreach (float boostCut in TractionBoostCuts)
                {
                    if (boostCut <= 0f) continue;
                    ecu.tractionBoostCutBar = boostCut;
                    float time = trial.Score();
                    if (time < bestTime - MinGainSec)
                    {
                        bestTime = time;
                        bestBoostCut = boostCut;
                    }
                }

                ecu.tractionBoostCutBar = bestBoostCut;
            }

            if (bestTime > offTime - MinGainSec) ecu.ResetTraction();
        }

        private static void FillTraction(EcuMap ecu, float targetPct, float reaction, float startSec)
        {
            ecu.tractionEnabled = true;
            for (int i = 0; i < ecu.tractionSlipPct.Length; i++) ecu.tractionSlipPct[i] = targetPct;
            ecu.tractionMinSlipPct = Mathf.Min(targetPct, EcuMap.DefaultTractionMinSlipPct);
            ecu.tractionReaction = reaction;
            ecu.tractionStartSec = startSec;
            ecu.tractionRetardDeg = EcuMap.DefaultTractionRetardDeg;
            ecu.tractionCutPct = EcuMap.DefaultTractionCutPct;
            ecu.tractionBoostCutBar = 0f;
        }

        // =====================================================================
        //  PRESSÃO
        // =====================================================================

        /// <summary>
        /// A maior pressão dentro da margem de segurança (risco de quebrar o motor, com o mapa do
        /// preparador para ela) e, se for mais rápido, um pouco menos (carro que patina).
        /// </summary>
        private static IEnumerable<string> TuneBoost(Trial trial, TuneLimits limits, bool refine)
        {
            yield return StageBoost;
            // No refino parte do acerto que já está no carro: ele é o tempo a bater.
            TuneSetup current = refine ? trial.build.tune.Clone() : null;
            float currentTime = refine ? trial.Score() : float.MaxValue;
            float currentBoost = trial.build.tune.boostBar;
            float safeMax = SafeBoost(trial, limits);
            float step = Mathf.Max(0.1f, Mathf.Round((safeMax - limits.boostMin) / 8f / BoostGrid) * BoostGrid);

            // Da maior para baixo, até piorar duas vezes seguidas: pressão a mais que vira patinação
            // perde tempo, e um ponto ruim isolado (largada que casou mal) não encerra a busca.
            TuneSetup best = current;
            float bestTime = currentTime;
            float bestBoost = refine ? currentBoost : safeMax;
            int worse = 0;
            float floor = refine ? Mathf.Max(limits.boostMin, currentBoost + BoostGrid) : limits.boostMin;
            for (float boost = safeMax; boost >= floor - 0.001f && (refine || worse < 2); boost -= step)
            {
                yield return StageBoost;
                float time = TryBoost(trial, boost);
                if (time < bestTime - MinGainSec)
                {
                    bestTime = time;
                    best = trial.build.tune.Clone();
                    bestBoost = trial.build.tune.boostBar;
                    worse = 0;
                }
                else worse++;
            }

            // Afina meio passo para cada lado do melhor (sem passar da pressão segura).
            float half = Mathf.Round(step * 0.5f / BoostGrid) * BoostGrid;
            if (best != null && half >= BoostGrid - 0.001f)
            {
                float center = bestBoost;
                foreach (float boost in new[] { center + half, center - half })
                {
                    if (boost > safeMax + 0.001f || boost < limits.boostMin - 0.001f) continue;
                    yield return StageBoost;
                    float time = TryBoost(trial, boost);
                    if (time < bestTime - MinGainSec)
                    {
                        bestTime = time;
                        best = trial.build.tune.Clone();
                    }
                }
            }

            if (best != null) trial.Restore(best);
        }

        private static float TryBoost(Trial trial, float boost)
        {
            trial.build.tune.boostBar = Mathf.Round(boost / BoostGrid) * BoostGrid;
            TuningRules.ClampTune(trial.build);
            CarPhysicsCalculator.GeneratePreparerEcuMap(trial.build);
            return Launch(trial);
        }

        private const float BoostGrid = 0.05f;

        /// <summary>
        /// A maior pressão (grade de 0,05 bar) com o mapa do preparador dentro da margem de segurança: o
        /// risco de quebrar o motor (detonação, torque, giro) até o limite da opção
        /// (<see cref="MaxRiskFor"/>) por puxada. Deixa o carro nela, com o mapa feito.
        /// </summary>
        public static float SafeBoost(CarBuild build, TrackData track, RaceDistance distance = RaceDistance.M201,
            PreparerWarranty warranty = PreparerWarranty.ComGarantia)
        {
            using (TuneSafety.UseRiskLimit(MaxRiskFor(warranty), true))
                return SafeBoostWithin(build, track, distance);
        }

        private static float SafeBoostWithin(CarBuild build, TrackData track, RaceDistance distance)
        {
            TuneLimits limits = TuningRules.GetLimits(build);
            if (!build.HasTurbo || !limits.canEditBoost || track == null)
            {
                CarPhysicsCalculator.GeneratePreparerEcuMap(build);
                return build.tune.boostBar;
            }

            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
            return SafeBoost(new Trial(build, track, distance), limits);
        }

        private static float SafeBoost(Trial trial, TuneLimits limits)
        {
            // Busca binária na grade: o risco sobe com a pressão.
            int top = Mathf.FloorToInt((limits.boostMax - limits.boostMin) / BoostGrid + 0.001f);
            int lo = 0, hi = top;
            if (!SafeAt(trial, limits.boostMin)) hi = 0;
            else if (SafeAt(trial, limits.boostMin + top * BoostGrid)) lo = top;
            while (hi - lo > 1)
            {
                int mid = (lo + hi) / 2;
                if (SafeAt(trial, limits.boostMin + mid * BoostGrid)) lo = mid;
                else hi = mid;
            }

            float boost = limits.boostMin + Mathf.Min(lo, hi) * BoostGrid;
            trial.build.tune.boostBar = boost;
            TuningRules.ClampTune(trial.build);
            CarPhysicsCalculator.GeneratePreparerEcuMap(trial.build);
            return trial.build.tune.boostBar;
        }

        private static bool SafeAt(Trial trial, float boostBar)
        {
            trial.build.tune.boostBar = boostBar;
            TuningRules.ClampTune(trial.build);
            CarPhysicsCalculator.GeneratePreparerEcuMap(trial.build);
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(trial.build, trial.track);
            RunResult run = CarPhysicsCalculator.SimulateRun(spec, trial.distance, DriverProfile.Ideal(), RunOptions.Prediction());
            return TuneSafety.EngineRisk(run.state) <= TuneSafety.RiskLimit;
        }

        private static float Launch(Trial trial)
        {
            TuneLimits limits = TuningRules.GetLimits(trial.build);
            if (limits.hasTwoStep || limits.canEditClutch) BuildPresets.TuneLaunch(trial.build, trial.track, trial.distance);
            trial.MarkLaunched();
            return trial.Score();
        }

        // =====================================================================
        //  CORTE, 2-STEP E SHIFT LIGHT
        // =====================================================================

        private static void TuneRevLimit(Trial trial, TuneLimits limits)
        {
            TuneSetup tune = trial.build.tune;
            float bestRpm = tune.revLimitRpm;
            float bestTime = trial.Score();
            for (float rpm = Mathf.Ceil(limits.revLimitMin / 250f) * 250f; rpm <= limits.revLimitMax + 1f; rpm += 250f)
                TryRevLimit(trial, rpm, ref bestRpm, ref bestTime);
            if (Mathf.Abs(limits.revLimitMax - Mathf.Floor(limits.revLimitMax / 250f) * 250f) > 1f)
                TryRevLimit(trial, limits.revLimitMax, ref bestRpm, ref bestTime);

            float center = bestRpm;
            for (float rpm = center - 200f; rpm <= center + 200f; rpm += 50f)
                if (Mathf.Abs(rpm - center) > 1f && rpm >= limits.revLimitMin && rpm <= limits.revLimitMax)
                    TryRevLimit(trial, rpm, ref bestRpm, ref bestTime);

            tune.revLimitRpm = bestRpm;
            TuningRules.ClampTune(trial.build);
        }

        private static void TryRevLimit(Trial trial, float rpm, ref float bestRpm, ref float bestTime)
        {
            trial.build.tune.revLimitRpm = rpm;
            float time = trial.Score();
            if (time < bestTime - MinGainSec)
            {
                bestTime = time;
                bestRpm = rpm;
            }

            trial.build.tune.revLimitRpm = bestRpm;
            TuningRules.ClampTune(trial.build);
        }

        /// <summary>
        /// Atraso do 2-step (enche a turbina parada) com o enriquecimento que deixa o calor igual ao do
        /// 2-step de fábrica: a turbina não gasta mais que com o acerto padrão.
        /// </summary>
        private static void TuneTwoStep(Trial trial)
        {
            // Parte do 2-step de fábrica: o que estava no carro pode esquentar a turbina além da conta.
            EcuMap ecu = trial.build.tune.ecu;
            ecu.twoStepRetardDeg = EcuMap.DefaultTwoStepRetardDeg;
            ecu.twoStepEnrichPct = EcuMap.DefaultTwoStepEnrichPct;
            float bestRetard = ecu.twoStepRetardDeg;
            float bestEnrich = ecu.twoStepEnrichPct;
            float bestTime = trial.Score();
            foreach (float retard in TwoStepRetards)
            {
                ecu.twoStepRetardDeg = retard;
                ecu.twoStepEnrichPct = TwoStepEnrichFor(retard);
                float time = trial.Score();
                if (time < bestTime - MinGainSec)
                {
                    bestTime = time;
                    bestRetard = retard;
                    bestEnrich = ecu.twoStepEnrichPct;
                }
            }

            ecu.twoStepRetardDeg = bestRetard;
            ecu.twoStepEnrichPct = bestEnrich;
            TuningRules.ClampTune(trial.build);
        }

        /// <summary>
        /// Enriquecimento do 2-step que segura o calor no do acerto de fábrica (10° e 20%): calor =
        /// atraso/10 × (1 − 0,5 × enriquecimento/40). Nunca menos que o de fábrica.
        /// </summary>
        public static float TwoStepEnrichFor(float retardDeg)
        {
            float factoryHeat = EcuMap.DefaultTwoStepRetardDeg / 10f * (1f - 0.5f * EcuMap.DefaultTwoStepEnrichPct / 40f);
            float needed = retardDeg <= 0.001f ? 0f : 80f * (1f - factoryHeat * 10f / retardDeg);
            return Mathf.Clamp(Mathf.Ceil(Mathf.Max(EcuMap.DefaultTwoStepEnrichPct, needed)), 0f, EcuMap.TwoStepEnrichMaxPct);
        }

        private static IEnumerable<string> TuneShiftLights(Trial trial)
        {
            EcuMap ecu = trial.build.tune.ecu;
            float shiftMin = TuningRules.ShiftLightMinRpm(trial.build);
            for (int g = 0; g < ecu.shiftRpm.Length; g++)
            {
                yield return StageShiftLight;
                ecu.shiftRpm[g] = 0f;
                float autoTime = trial.Score();
                float auto = trial.LastSpec.shiftRpm[g];
                float top = trial.build.tune.revLimitRpm - 50f;
                float best = 0f;
                float bestTime = autoTime;

                float center = Mathf.Round(auto / 50f) * 50f;
                for (int pass = 0; pass < 2; pass++)
                {
                    float step = pass == 0 ? 200f : 50f;
                    int span = pass == 0 ? 4 : 3;
                    float around = best > 0f ? best : center;
                    for (int k = -span; k <= span; k++)
                    {
                        float rpm = Mathf.Clamp(around + k * step, shiftMin, top);
                        if (Mathf.Abs(rpm - auto) < 1f) continue;
                        ecu.shiftRpm[g] = rpm;
                        float time = trial.Score();
                        if (time < bestTime - MinGainSec)
                        {
                            bestTime = time;
                            best = rpm;
                        }
                    }
                }

                ecu.shiftRpm[g] = best;
                TuningRules.ClampTune(trial.build);
            }
        }

        // =====================================================================
        //  MÓDULO COMPLETO: PRESSÃO POR MARCHA E COMPENSAÇÕES POR TEMPO
        // =====================================================================

        private static IEnumerable<string> TuneBoostByGear(Trial trial)
        {
            EcuMap ecu = trial.build.tune.ecu;
            float boost = trial.build.tune.boostBar;
            if (boost <= TuningRules.BoostMinBar + 0.05f) yield break;
            int fullInARow = 0;
            for (int g = 0; g < ecu.boostByGearBar.Length && fullInARow < 2; g++)
            {
                yield return StageBoostByGear;
                ecu.boostByGearBar[g] = 0f;
                float bestTime = trial.Score();
                float best = 0f;
                float step = Mathf.Max(0.05f, Mathf.Round((boost - TuningRules.BoostMinBar) / 8f / 0.05f) * 0.05f);
                for (float bar = boost - step; bar >= TuningRules.BoostMinBar - 0.001f; bar -= step)
                    TryGearBoost(trial, g, bar, ref best, ref bestTime);

                if (best > 0f)
                    for (float bar = best - step + 0.05f; bar <= best + step - 0.05f + 0.001f; bar += 0.05f)
                        if (Mathf.Abs(bar - best) > 0.01f && bar < boost - 0.001f && bar >= TuningRules.BoostMinBar - 0.001f)
                            TryGearBoost(trial, g, bar, ref best, ref bestTime);

                ecu.boostByGearBar[g] = best;
                TuningRules.ClampTune(trial.build);
                fullInARow = best > 0f ? 0 : fullInARow + 1;
            }
        }

        private static void TryGearBoost(Trial trial, int gear, float bar, ref float best, ref float bestTime)
        {
            EcuMap ecu = trial.build.tune.ecu;
            ecu.boostByGearBar[gear] = Mathf.Round(bar / 0.05f) * 0.05f;
            float time = trial.Score();
            if (time < bestTime - MinGainSec)
            {
                bestTime = time;
                best = ecu.boostByGearBar[gear];
            }

            ecu.boostByGearBar[gear] = best;
        }

        /// <summary>
        /// Ponto por tempo: atraso que começa na largada e some numa rampa (segura a patinação). Fica
        /// desligado se não ganhar tempo. Só atrasa, então a folga até a detonação só aumenta.
        /// </summary>
        private static IEnumerable<string> TuneTimeTiming(Trial trial)
        {
            EcuMap ecu = trial.build.tune.ecu;
            ecu.timeTimingEnabled = false;
            float bestTime = trial.Score();
            float bestRetard = 0f, bestSpan = 0f;
            ecu.timeTimingEnabled = true;
            foreach (float retard in TimeRetardDeg)
            {
                yield return StageTimeComp;
                foreach (float span in TimeSpanSec)
                {
                    FillTimeTiming(ecu, retard, span);
                    float time = trial.Score();
                    if (time < bestTime - MinGainSec)
                    {
                        bestTime = time;
                        bestRetard = retard;
                        bestSpan = span;
                    }
                }
            }

            if (bestRetard > 0f) FillTimeTiming(ecu, bestRetard, bestSpan);
            else
            {
                ecu.timeTimingEnabled = false;
                for (int i = 0; i < ecu.timingByTimeDeg.Length; i++) ecu.timingByTimeDeg[i] = 0f;
            }
        }

        private static void FillTimeTiming(EcuMap ecu, float retardDeg, float spanSec)
        {
            for (int i = 0; i < ecu.timingByTimeDeg.Length; i++)
            {
                float t = EcuMap.TimeAxisSec[i];
                ecu.timingByTimeDeg[i] = Mathf.Clamp(-Mathf.Round(retardDeg * Mathf.Max(0f, 1f - t / spanSec) * 2f) / 2f,
                    EcuMap.TimeTimingMinDeg, EcuMap.TimeTimingMaxDeg);
            }
        }

        /// <summary>
        /// Rotação por tempo: um teto de giro que sobe da largada até o corte (controle de tração).
        /// Fica desligado se não ganhar tempo.
        /// </summary>
        private static IEnumerable<string> TuneTimeRpm(Trial trial, TuneLimits limits)
        {
            EcuMap ecu = trial.build.tune.ecu;
            TuneSetup tune = trial.build.tune;
            ecu.timeRpmEnabled = false;
            float bestTime = trial.Score();
            float bestStart = 0f, bestSpan = 0f;
            float launch = limits.hasTwoStep ? tune.twoStepRpm : trial.LastLaunchRpm;
            ecu.timeRpmEnabled = true;
            for (float start = launch; start < tune.revLimitRpm - 100f; start += 400f)
            {
                yield return StageTimeComp;
                foreach (float span in TimeSpanSec)
                {
                    FillTimeRpm(ecu, start, span, tune.revLimitRpm);
                    float time = trial.Score();
                    if (time < bestTime - MinGainSec)
                    {
                        bestTime = time;
                        bestStart = start;
                        bestSpan = span;
                    }
                }
            }

            if (bestSpan > 0f) FillTimeRpm(ecu, bestStart, bestSpan, tune.revLimitRpm);
            else
            {
                ecu.timeRpmEnabled = false;
                for (int i = 0; i < ecu.rpmByTime.Length; i++) ecu.rpmByTime[i] = tune.revLimitRpm;
            }

            TuningRules.ClampTune(trial.build);
        }

        private static void FillTimeRpm(EcuMap ecu, float startRpm, float spanSec, float revLimitRpm)
        {
            for (int i = 0; i < ecu.rpmByTime.Length; i++)
            {
                float k = Mathf.Clamp01(EcuMap.TimeAxisSec[i] / spanSec);
                ecu.rpmByTime[i] = Mathf.Round(Mathf.Lerp(startRpm, revLimitRpm, k) / 50f) * 50f;
            }
        }

        // =====================================================================
        //  O QUE MUDOU (texto para o jogador)
        // =====================================================================

        /// <summary>
        /// O que o preparador mudou do carro como estava (<paramref name="before"/>) para o acerto dele
        /// (<paramref name="after"/>), uma linha por ajuste, em pt-BR.
        /// </summary>
        public static List<string> Describe(CarBuild before, CarBuild after)
        {
            var lines = new List<string>();
            TuneSetup a = before.tune, b = after.tune;
            EcuMap ea = a.ecu, eb = b.ecu;
            TuneLimits limits = TuningRules.GetLimits(after);
            lines.Add("Mapas de injeção e ignição com 99% do motor e folga até a detonação.");

            if (after.HasTurbo && limits.canEditBoost && Mathf.Abs(a.boostBar - b.boostBar) > 0.001f)
                lines.Add("Pressão do turbo: de " + Bar(a.boostBar) + " para " + Bar(b.boostBar) + " bar.");
            if (Mathf.Abs(a.revLimitRpm - b.revLimitRpm) > 1f)
                lines.Add("Corte: de " + Rpm(a.revLimitRpm) + " para " + Rpm(b.revLimitRpm) + " rpm.");

            if (limits.hasTwoStep)
            {
                var launch = new List<string>();
                if (Mathf.Abs(a.twoStepRpm - b.twoStepRpm) > 1f) launch.Add("two-step a " + Rpm(b.twoStepRpm) + " rpm");
                if (limits.canEditLaunchBoost &&
                    (Mathf.Abs(a.launchBoostBar - b.launchBoostBar) > 0.001f || Mathf.Abs(a.launchBoostRampSec - b.launchBoostRampSec) > 0.001f))
                    launch.Add(b.launchBoostBar > 0f ? "pressão de largada " + Bar(b.launchBoostBar) + " bar" : "pressão de largada cheia");
                if (launch.Count > 0) lines.Add("Largada: " + string.Join(", ", launch.ToArray()) + ".");
                if (Mathf.Abs(ea.twoStepRetardDeg - eb.twoStepRetardDeg) > 0.01f || Mathf.Abs(ea.twoStepEnrichPct - eb.twoStepEnrichPct) > 0.01f)
                    lines.Add("2-step: atraso de " + Num(eb.twoStepRetardDeg) + "° e " + Num(eb.twoStepEnrichPct) + "% de enriquecimento.");
            }

            if (limits.canEditClutch &&
                (Mathf.Abs(a.clutchBasePct - b.clutchBasePct) > 0.01f || Mathf.Abs(a.clutchCounterweightG - b.clutchCounterweightG) > 0.01f))
                lines.Add("Embreagem: pressão base " + Num(b.clutchBasePct) + "% e contrapeso de " + Num(b.clutchCounterweightG) + " g.");

            var shifts = new List<string>();
            for (int g = 0; g < eb.shiftRpm.Length; g++)
                if (eb.shiftRpm[g] > 0f) shifts.Add("na " + (g + 1) + "ª a " + Rpm(eb.shiftRpm[g]));
            if (shifts.Count > 0) lines.Add("Shift light " + string.Join(", ", shifts.ToArray()) + " rpm; o resto no automático.");
            else if (AnyNonZero(ea.shiftRpm)) lines.Add("Shift light de volta no automático.");

            if (limits.HasAdvancedEcu)
            {
                var gears = new List<string>();
                for (int g = 0; g < eb.boostByGearBar.Length; g++)
                    if (eb.boostByGearBar[g] > 0f) gears.Add((g + 2) + "ª " + Bar(eb.boostByGearBar[g]) + " bar");
                if (gears.Count > 0) lines.Add("Pressão por marcha: " + string.Join(", ", gears.ToArray()) + "; as outras com a pressão cheia.");

                if (eb.timeTimingEnabled)
                {
                    int last = 0;
                    for (int i = 0; i < eb.timingByTimeDeg.Length; i++)
                        if (eb.timingByTimeDeg[i] < 0f) last = i;
                    float until = last + 1 < EcuMap.TimeAxisSec.Length ? EcuMap.TimeAxisSec[last + 1] : EcuMap.TimeAxisSec[last];
                    lines.Add("Ponto por tempo: " + Num(eb.timingByTimeDeg[0]) + "° na largada, voltando ao normal até " + Num(until) + " s.");
                }

                if (eb.timeRpmEnabled)
                {
                    int free = eb.rpmByTime.Length - 1;
                    for (int i = eb.rpmByTime.Length - 1; i >= 0 && eb.rpmByTime[i] >= b.revLimitRpm - 1f; i--) free = i;
                    lines.Add("Rotação por tempo: teto de " + Rpm(eb.rpmByTime[0]) + " rpm na largada, subindo até o corte em " +
                              Num(EcuMap.TimeAxisSec[free]) + " s.");
                }

                if ((ea.timeTimingEnabled && !eb.timeTimingEnabled) || (ea.timeRpmEnabled && !eb.timeRpmEnabled))
                    lines.Add("Compensações por tempo que não ganhavam tempo foram desligadas.");

                if (eb.tractionEnabled)
                {
                    string tc = "Controle de tração: alvo de " + Num(eb.tractionSlipPct[0]) + "% de patinação, reação " +
                                Num(eb.tractionReaction);
                    if (eb.tractionRetardDeg > 0f) tc += ", atrasa até " + Num(eb.tractionRetardDeg) + "°";
                    if (eb.tractionCutPct > 0f) tc += (eb.tractionRetardDeg > 0f ? " e depois corta até " : ", corta até ") +
                                                      Num(eb.tractionCutPct) + "%";
                    if (eb.tractionBoostCutBar > 0f) tc += ", tira " + Bar(eb.tractionBoostCutBar) + " bar do turbo";
                    if (eb.tractionStartSec > 0f) tc += ", a partir de " + Num(eb.tractionStartSec) + " s";
                    lines.Add(tc + ".");
                }
                else if (ea.tractionEnabled)
                    lines.Add("Controle de tração desligado: não ganhava tempo nesta pista.");
            }

            return lines;
        }

        private static bool AnyNonZero(float[] values)
        {
            if (values == null) return false;
            foreach (float v in values)
                if (v != 0f) return true;
            return false;
        }

        private static readonly System.Globalization.NumberFormatInfo PtBr = new System.Globalization.NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = "."
        };

        private static string Bar(float value)
        {
            return value.ToString("0.00", PtBr);
        }

        private static string Rpm(float value)
        {
            return Mathf.Round(value).ToString("#,0", PtBr);
        }

        private static string Num(float value)
        {
            return value.ToString("0.#", PtBr);
        }

        // =====================================================================
        //  TEMPO NA PISTA
        // =====================================================================

        /// <summary>O carro sendo acertado, a pista e o tempo com a multa da margem de segurança.</summary>
        private sealed class Trial
        {
            public readonly CarBuild build;
            public readonly TrackData track;
            public readonly RaceDistance distance;
            public VehicleSpec LastSpec;
            public float LastLaunchRpm;
            private readonly DriverProfile driver = DriverProfile.Ideal();

            public Trial(CarBuild build, TrackData track, RaceDistance distance)
            {
                this.build = build;
                this.track = track;
                this.distance = distance;
            }

            /// <summary>Tempo da puxada com o acerto atual e a multa da margem (o risco do motor também conta).</summary>
            public float Score()
            {
                TuningRules.ClampTune(build);
                VehicleSpec s = CarPhysicsCalculator.BuildSpec(build, track);
                float launchRpm = s.hasTwoStep ? s.twoStepRpm : CarPhysicsCalculator.FindBestLaunchRpm(s, driver);
                LastSpec = s;
                LastLaunchRpm = launchRpm;
                return CarPhysicsCalculator.SafeLaunchRunTime(s, driver, distance, -1f, launchRpm, true);
            }

            private string launchedWith;

            /// <summary>A largada foi acertada com o carro como está agora.</summary>
            public void MarkLaunched()
            {
                launchedWith = Key();
            }

            /// <summary>Algo que a largada sente (corte, 2-step, marchas, compensações) mudou depois do último acerto dela.</summary>
            public bool ChangedSinceLaunch
            {
                get { return launchedWith != Key(); }
            }

            private string Key()
            {
                TuneSetup tune = build.tune;
                EcuMap ecu = tune.ecu;
                var key = new System.Text.StringBuilder();
                key.Append(tune.boostBar).Append('|').Append(tune.revLimitRpm).Append('|').Append(ecu.twoStepRetardDeg).Append('|')
                    .Append(ecu.twoStepEnrichPct).Append('|').Append(ecu.timeTimingEnabled).Append('|').Append(ecu.timeRpmEnabled);
                foreach (float v in ecu.shiftRpm) key.Append('|').Append(v);
                foreach (float v in ecu.boostByGearBar) key.Append('|').Append(v);
                foreach (float v in ecu.timingByTimeDeg) key.Append('|').Append(v);
                foreach (float v in ecu.rpmByTime) key.Append('|').Append(v);
                key.Append('|').Append(ecu.tractionEnabled).Append('|').Append(ecu.tractionMinSlipPct).Append('|')
                    .Append(ecu.tractionReaction).Append('|').Append(ecu.tractionRetardDeg).Append('|').Append(ecu.tractionCutPct)
                    .Append('|').Append(ecu.tractionBoostCutBar).Append('|').Append(ecu.tractionStartSec);
                foreach (float v in ecu.tractionSlipPct) key.Append('|').Append(v);
                return key.ToString();
            }

            /// <summary>Volta para um acerto guardado.</summary>
            public void Restore(TuneSetup tune)
            {
                build.tune = tune;
                TuningRules.ClampTune(build);
            }
        }
    }
}
