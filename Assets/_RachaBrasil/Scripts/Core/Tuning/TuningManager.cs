using System;
using System.Collections.Generic;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Tuning
{
    /// <summary>Uma peça na vitrine da oficina, do ponto de vista do carro em que se está mexendo.</summary>
    public sealed class PartOffer
    {
        public PartData part;
        public bool installed;
        /// <summary>O jogador já tem a peça guardada para este carro (montar é de graça).</summary>
        public bool stored;
        public float storedCondition;
        public int price;
        public bool canInstall;
        /// <summary>Por que não dá para montar ou comprar (null se dá).</summary>
        public string blockedReason;
        /// <summary>Pneu de arrancada: dá para escolher a largura (<see cref="TuningManager.GetTireSize"/>)?</summary>
        public bool allowsTireWidth;
    }

    /// <summary>Orçamento do acerto do preparador: preço, o porquê do preço e o carro antes e depois.</summary>
    public sealed class PreparerQuote
    {
        /// <summary>Preparador novato (mapa com 96%) ou experiente (98%, 50% mais caro).</summary>
        public PreparerLevel level;
        /// <summary>Preço (0 no modo livre).</summary>
        public int price;
        /// <summary>Preço na carreira (mostrado também no modo livre, para referência).</summary>
        public int careerPrice;
        /// <summary>
        /// Potência que entra no preço: a do mapa do preparador na maior pressão com margem de segurança
        /// (a conta rápida do orçamento; o acerto completo pode mudar um pouco).
        /// </summary>
        public float tunedPowerCv;
        /// <summary>O que deixa o projeto mais complexo (e mais caro), em pt-BR. Vazio = projeto simples.</summary>
        public List<string> complexity = new List<string>();
        public float complexityFactor = 1f;
    }

    /// <summary>
    /// O preparador trabalhando numa cópia do carro (<see cref="PreparerTuner.Steps"/>): o jogo chama
    /// <see cref="Step"/> aos poucos e, no fim, mostra o antes e depois para o jogador decidir se paga.
    /// </summary>
    public sealed class PreparerJob
    {
        private readonly TuningManager owner;
        private readonly CarBuild work;
        private readonly int changeAt;
        private readonly IEnumerator<PreparerStep> steps;

        /// <summary>O orçamento de quando o preparador começou.</summary>
        public readonly PreparerQuote quote;

        /// <summary>Novato ou experiente.</summary>
        public PreparerLevel Level
        {
            get { return quote.level; }
        }

        /// <summary>
        /// Chance de quebrar motor ou câmbio por puxada com o acerto dele (só no fim): o que o preparador
        /// limita. Sem o risco próprio do combustível e sem o desgaste das peças.
        /// </summary>
        public float TuneRisk { get; private set; }

        /// <summary>O que ele está acertando agora (pt-BR, minúsculo).</summary>
        public string Stage { get; private set; }

        /// <summary>Quanto já foi (0 a 1).</summary>
        public float Progress { get; private set; }

        public bool Done { get; private set; }

        /// <summary>O carro como está e com o acerto do preparador (só no fim).</summary>
        public BuildComparison Comparison { get; private set; }

        /// <summary>O que o preparador mudou, uma linha por ajuste (só no fim).</summary>
        public List<string> Changes { get; private set; }

        /// <summary>
        /// Preço pela potência que o carro ficou de verdade (só no fim; 0 no modo livre). Nunca passa do
        /// orçamento do botão.
        /// </summary>
        public int Price { get; private set; }

        /// <summary>O mesmo preço na carreira (mostrado também no modo livre).</summary>
        public int CareerPrice { get; private set; }

        internal PreparerJob(TuningManager owner, CarBuild build, PreparerQuote quote, int changeAt, TrackData track,
            RaceDistance distance)
        {
            this.owner = owner;
            this.quote = quote;
            this.changeAt = changeAt;
            work = build.Clone();
            steps = PreparerTuner.Steps(work, track, distance, quote.level).GetEnumerator();
            Stage = PreparerTuner.StageMap;
        }

        /// <summary>Faz mais um pedaço do acerto. Devolve false quando terminou.</summary>
        public bool Step()
        {
            if (Done) return false;
            if (steps.MoveNext())
            {
                Stage = steps.Current.stage;
                Progress = steps.Current.progress;
                return true;
            }

            Comparison = new BuildComparison { before = owner.Summary, after = owner.Evaluate(work) };
            TuneRisk = TuneSafety.TuneRisk(Comparison.after.predictedRun.state);
            Changes = PreparerTuner.Describe(owner.Build, work);
            CareerPrice = Mathf.Min(quote.careerPrice,
                EconomyRules.PreparerTunePrice(Comparison.after.dyno.peakPowerCv, quote.complexityFactor,
                    quote.level == PreparerLevel.Experiente));
            Price = quote.price > 0 ? CareerPrice : 0;
            Stage = PreparerTuner.StageDone;
            Progress = 1f;
            Done = true;
            return false;
        }

        /// <summary>Faz o acerto inteiro de uma vez.</summary>
        public void RunToEnd()
        {
            while (Step()) { }
        }

        internal bool IsFor(TuningManager manager, int change)
        {
            return manager == owner && change == changeAt;
        }

        internal TuneSetup Result
        {
            get { return work.tune; }
        }
    }

    /// <summary>Antes e depois de uma mudança: o que a oficina mostra antes de o jogador gastar.</summary>
    public sealed class BuildComparison
    {
        public PerformanceSummary before;
        public PerformanceSummary after;

        public float PowerDeltaCv
        {
            get { return after.dyno.peakPowerCv - before.dyno.peakPowerCv; }
        }

        public float TorqueDeltaKgfm
        {
            get { return after.dyno.peakTorqueKgfm - before.dyno.peakTorqueKgfm; }
        }

        /// <summary>Diferença de tempo previsto (s). Negativo = mais rápido.</summary>
        public float TimeDeltaSec
        {
            get
            {
                if (!before.predictedRun.finished || !after.predictedRun.finished) return 0f;
                return after.predictedRun.elapsedTime - before.predictedRun.elapsedTime;
            }
        }

        public float RiskDelta
        {
            get { return after.breakdown.totalRisk - before.breakdown.totalRisk; }
        }
    }

    /// <summary>
    /// A oficina. Trabalha sobre um carro e responde a tudo que a tela precisa: o que dá para
    /// comprar, quanto custa, o que muda (potência, tempo, risco de quebra) e os avisos do mecânico.
    ///
    ///   Nível 1 (peças) ...... <see cref="GetOffers"/>, <see cref="Preview(PartData)"/>, <see cref="BuyOrInstall"/>
    ///   Nível 2 (acerto) ..... <see cref="Limits"/> e os métodos Set*
    ///   Combustível .......... <see cref="SetFuel"/>
    ///   Reparo ............... <see cref="Repair"/>, <see cref="RepairAll"/>
    ///
    /// Com um <see cref="PlayerProfile"/> a oficina cobra, guarda a peça desmontada e exige dinheiro
    /// (Carreira). Sem perfil é o modo livre da Corrida Rápida e do Dinamômetro: tudo de graça.
    /// </summary>
    public sealed partial class TuningManager
    {
        private readonly GameDatabase database;
        private readonly PlayerProfile profile;
        private PerformanceSummary cached;
        /// <summary>O carro de agora com a largada acertada para a pista de referência (base das prévias).</summary>
        private LaunchTunedBefore launchTunedBefore;
        private bool issuesMerged;
        private List<BuildWarning> autoTuneIssues = new List<BuildWarning>();
        private int changeCount;
        private int issuesAtChange = -1;
        private TrackData referenceTrack;
        private RaceDistance referenceDistance = RaceDistance.M201;

        public CarBuild Build { get; private set; }

        /// <summary>Modo livre: sem dinheiro, sem desgaste.</summary>
        public bool IsSandbox
        {
            get { return profile == null; }
        }

        public int Money
        {
            get { return profile != null ? profile.money : int.MaxValue; }
        }

        /// <summary>Disparado depois de qualquer mudança no carro ou na referência de pista.</summary>
        public event Action Changed;

        public TuningManager(GameDatabase database, CarBuild build, PlayerProfile profile, TrackData referenceTrack,
            RaceDistance referenceDistance)
        {
            if (database == null) throw new ArgumentNullException("database");
            if (build == null) throw new ArgumentNullException("build");
            this.database = database;
            this.profile = profile;
            Build = build;
            this.referenceTrack = referenceTrack ?? (database.tracks.Count > 0 ? database.tracks[0] : null);
            this.referenceDistance = this.referenceTrack != null && !this.referenceTrack.Supports(referenceDistance)
                ? RaceDistance.M201
                : referenceDistance;
        }

        // =====================================================================
        //  PISTA DE REFERÊNCIA E RESUMO
        // =====================================================================

        /// <summary>Pista usada para a previsão de tempo e os avisos (aderência, altitude, área de escape).</summary>
        public TrackData ReferenceTrack
        {
            get { return referenceTrack; }
        }

        public RaceDistance ReferenceDistance
        {
            get { return referenceDistance; }
        }

        public void SetReference(TrackData track, RaceDistance distance)
        {
            if (track == null) return;
            if (!track.Supports(distance)) distance = track.supports201 ? RaceDistance.M201 : RaceDistance.M402;
            referenceTrack = track;
            referenceDistance = distance;
            Invalidate();
        }

        /// <summary>Dinamômetro, previsão, riscos e avisos do carro como está. Recalculado só quando algo muda.</summary>
        public PerformanceSummary Summary
        {
            get
            {
                if (cached == null)
                {
                    cached = Evaluate(Build);
                    issuesMerged = false;
                }

                if (!issuesMerged)
                {
                    issuesMerged = true;
                    List<BuildWarning> issues = AutoTuneIssues;
                    if (issues.Count > 0) cached.warnings = MergeBySeverity(issues, cached.warnings);
                }

                return cached;
            }
        }

        /// <summary>
        /// O que o último acerto automático (ACERTAR A LARGADA, ou o acerto que vem com uma peça nova) não
        /// conseguiu deixar com margem de segurança, com a peça que não deixa. Vale até a próxima mudança
        /// no carro; os avisos também entram no topo de <see cref="Summary"/>.
        /// </summary>
        public List<BuildWarning> AutoTuneIssues
        {
            get { return issuesAtChange == changeCount ? autoTuneIssues : new List<BuildWarning>(); }
        }

        /// <summary>Confere o acerto automático que acabou de ser feito e guarda o que ficou sem margem.</summary>
        private void ReviewAutoTune()
        {
            autoTuneIssues = TuneSafety.Review(Build, Summary, false);
            issuesAtChange = changeCount;
            issuesMerged = false;
        }

        /// <summary>Junta duas listas já em ordem de gravidade (estável: os primeiros ficam na frente no empate).</summary>
        private static List<BuildWarning> MergeBySeverity(List<BuildWarning> first, List<BuildWarning> second)
        {
            var merged = new List<BuildWarning>(first.Count + second.Count);
            int i = 0, j = 0;
            while (i < first.Count || j < second.Count)
            {
                if (j >= second.Count || (i < first.Count && first[i].severity >= second[j].severity)) merged.Add(first[i++]);
                else merged.Add(second[j++]);
            }

            return merged;
        }

        public TuneLimits Limits
        {
            get { return TuningRules.GetLimits(Build); }
        }

        internal PerformanceSummary Evaluate(CarBuild build)
        {
            return Evaluate(build, referenceTrack, referenceDistance);
        }

        private static PerformanceSummary Evaluate(CarBuild build, TrackData track, RaceDistance distance)
        {
            return CarPhysicsCalculator.Evaluate(build, track, distance, CategoryRules.Classify(build));
        }

        private void Invalidate()
        {
            cached = null;
            launchTunedBefore = null;
            changeCount++;
            Action handler = Changed;
            if (handler != null) handler();
        }

        // =====================================================================
        //  NÍVEL 1 · PEÇAS
        // =====================================================================

        /// <summary>
        /// Opções de um slot, da original à mais preparada. As peças sob medida deste carro (montada ou
        /// guardadas) vêm no fim, depois do catálogo; o pneu em outra largura vem logo depois do pneu dele.
        /// </summary>
        public List<PartOffer> GetOffers(PartSlot slot)
        {
            var offers = new List<PartOffer>();
            List<PartData> catalog = database.GetParts(slot);
            PartData current = Build.GetPart(slot);
            // Variações montadas ou guardadas (sob medida, pneu em outra largura) entram logo depois da base.
            var specials = new List<PartData>();
            if (current != null && current.IsVariant) specials.Add(current);
            if (profile != null)
            {
                for (int i = 0; i < profile.storedParts.Count; i++)
                {
                    StoredPart stored = profile.storedParts[i];
                    if (stored.carInstanceId == Build.instanceId && stored.part != null && stored.part.slot == slot &&
                        stored.part.IsVariant && !specials.Contains(stored.part))
                        specials.Add(stored.part);
                }
            }

            var parts = new List<PartData>();
            for (int i = 0; i < catalog.Count; i++)
            {
                // Carburadores e conversão para injeção: só no carro carburado de fábrica.
                if (!InductionRules.OfferedFor(catalog[i], Build.car)) continue;
                parts.Add(catalog[i]);
                for (int j = 0; j < specials.Count; j++)
                    if (specials[j].IsSizedTire && specials[j].BasePart == catalog[i]) parts.Add(specials[j]);
            }

            for (int j = 0; j < specials.Count; j++)
                if (specials[j].IsSpecialOrder) parts.Add(specials[j]);

            for (int i = 0; i < parts.Count; i++) offers.Add(GetOffer(parts[i]));
            return offers;
        }

        /// <summary>A oferta de uma peça para este carro: preço, se está montada ou guardada, se dá para montar.</summary>
        public PartOffer GetOffer(PartData part)
        {
            var offer = new PartOffer
            {
                part = part,
                installed = part == Build.GetPart(part.slot),
                price = part.GetPrice(Build.car),
                allowsTireWidth = TireSizes.Allows(part)
            };

            string reason;
            offer.canInstall = CanFit(part, out reason);
            offer.blockedReason = reason;

            StoredPart stored = profile != null ? profile.FindStored(Build.instanceId, part) : null;
            if (stored != null)
            {
                offer.stored = true;
                offer.storedCondition = stored.condition;
                offer.price = 0;
            }
            else if (IsSandbox || part.basePriceBRL <= 0)
            {
                // Modo livre, ou a peça original que veio com o carro.
                offer.price = 0;
            }

            if (offer.canInstall && !offer.installed && offer.price > Money)
                offer.blockedReason = "Faltam " + EconomyRules.Money(offer.price - Money) + ".";
            return offer;
        }

        // ------------------------------------------------------------ largura do pneu

        /// <summary>As larguras deste pneu à venda para este carro (mm), da mais estreita à mais larga.</summary>
        public List<float> GetTireWidths(PartData tire)
        {
            return TireSizes.WidthsFor(Build.car, tire);
        }

        /// <summary>Largura desta peça de pneu neste carro (mm).</summary>
        public float GetTireWidth(PartData tire)
        {
            return TireSizes.WidthMm(tire, Build.car);
        }

        /// <summary>
        /// O pneu do catálogo na largura escolhida. A largura padrão dele devolve o próprio pneu do
        /// catálogo; as outras, o pneu daquela medida (mesmo preço).
        /// </summary>
        public PartData GetTireSize(PartData basePart, float widthMm)
        {
            if (!TireSizes.Allows(basePart)) return basePart;
            float standard = TireSizes.Nearest(Build.car, TireSizes.WidthMm(basePart, Build.car), basePart);
            if (Mathf.Abs(widthMm - standard) < 0.5f) return basePart;
            return database.GetTireSize(basePart, widthMm) ?? basePart;
        }

        /// <summary>"E se eu montar esta peça?" — não altera o carro.</summary>
        public BuildComparison Preview(PartData part)
        {
            return PreviewWork(part)();
        }

        /// <summary>
        /// A conta de <see cref="Preview(PartData)"/> para rodar depois, inclusive em segundo plano: tudo de que
        /// ela precisa (cópia do carro, pista) é separado aqui, na hora do pedido. Custa caro num carro com
        /// largada regulável (cada prévia acerta a largada inteira), por isso a tela não a faz no desenho.
        /// Cada conta devolvida serve para uma chamada só.
        /// </summary>
        public Func<BuildComparison> PreviewWork(PartData part)
        {
            CarBuild copy = Build.Clone();
            TrackData track = referenceTrack;
            RaceDistance distance = referenceDistance;
            Func<CarBuild, BuildComparison> compare = CompareWork();
            return () =>
            {
                bool injectionInstalled = IsNewProgrammableInjection(copy, part);
                bool hadTwoStep = TuningRules.HasTwoStep(copy), hadLaunchBoost = TuningRules.CanEditLaunchBoost(copy);
                bool hadSlipper = TuningRules.GetLimits(copy).canEditClutch;
                copy.Install(part);
                CarPhysicsCalculator.RefreshDefaultEcuMap(copy, injectionInstalled);
                TuneLaunchIfNew(copy, hadTwoStep, hadLaunchBoost, hadSlipper, track, distance);
                return compare(copy);
            };
        }

        /// <summary>
        /// O "antes" das prévias: o carro de agora com a largada acertada para a pista. Calculado uma vez
        /// por estado do carro, por quem pedir primeiro (as outras contas esperam o resultado).
        /// </summary>
        private sealed class LaunchTunedBefore
        {
            private readonly CarBuild now;
            private readonly TrackData track;
            private readonly RaceDistance distance;
            private PerformanceSummary summary;

            public LaunchTunedBefore(CarBuild now, TrackData track, RaceDistance distance)
            {
                this.now = now;
                this.track = track;
                this.distance = distance;
            }

            public PerformanceSummary Get()
            {
                lock (this)
                {
                    if (summary == null)
                    {
                        BuildPresets.TuneLaunch(now, track, distance);
                        summary = Evaluate(now, track, distance);
                    }

                    return summary;
                }
            }
        }

        /// <summary>
        /// A comparação do carro de agora com uma cópia modificada, para rodar depois (ver
        /// <see cref="PreviewWork(PartData)"/>). Com pista de referência, os dois lados são medidos com a largada
        /// acertada para ela (giro, pressão de largada, embreagem, calibragem): com a largada da peça antiga, a
        /// peça que dá mais força só patinaria e pareceria mais lenta. Ponto, pressão e mapa ficam como o
        /// jogador deixou.
        /// </summary>
        private Func<CarBuild, BuildComparison> CompareWork()
        {
            TrackData track = referenceTrack;
            RaceDistance distance = referenceDistance;
            if (track == null)
            {
                PerformanceSummary summary = Summary;
                return copy => new BuildComparison { before = summary, after = Evaluate(copy, null, distance) };
            }

            if (launchTunedBefore == null) launchTunedBefore = new LaunchTunedBefore(Build.Clone(), track, distance);
            LaunchTunedBefore before = launchTunedBefore;
            return copy =>
            {
                PerformanceSummary tunedBefore = before.Get();
                BuildPresets.TuneLaunch(copy, track, distance);
                return new BuildComparison { before = tunedBefore, after = Evaluate(copy, track, distance) };
            };
        }

        // ------------------------------------------------------------ montagem

        /// <summary>A montagem do motor como está no carro.</summary>
        public EngineAssembly Assembly
        {
            get { return EngineAssembly.Of(Build); }
        }

        /// <summary>
        /// Dá para montar a peça neste carro? Além das regras do carro, as peças do motor têm de caber
        /// juntas (<see cref="EngineAssembly"/>): a troca não pode criar um problema que a montagem de
        /// agora não tem. (Por isso desfazer um kit sempre tem uma ordem que funciona.)
        /// </summary>
        public bool CanFit(PartData part, out string reason)
        {
            return Fits(Build, part, out reason);
        }

        /// <summary><see cref="CanFit"/> num carro qualquer (a cópia em que o kit é simulado).</summary>
        private static bool Fits(CarBuild build, PartData part, out string reason)
        {
            if (!build.CanInstall(part, out reason)) return false;
            if (part == build.GetPart(part.slot)) return true;
            List<AssemblyIssue> added = EngineAssembly.With(build, part).NewProblems(EngineAssembly.Of(build));
            if (added.Count == 0) return true;
            reason = added[0].text;
            return false;
        }

        // ------------------------------------------------------------ sob medida

        /// <summary>A categoria tem encomenda sob medida (a última opção da lista)?</summary>
        public bool AllowsSpecialOrder(PartSlot slot)
        {
            return SpecialOrders.Allows(slot) && database.GetSpecialOrderBase(slot, false) != null;
        }

        /// <summary>A peça sob medida com este material e estas medidas (null se a categoria não tem encomenda).</summary>
        public PartData GetSpecialOrder(PartSlot slot, bool billet, float[] values)
        {
            return database.GetSpecialOrder(slot, billet, values);
        }

        /// <summary>A peça anterior na lista, sobre a qual a encomenda cobra +40%.</summary>
        public PartData GetSpecialOrderBase(PartSlot slot, bool billet)
        {
            return database.GetSpecialOrderBase(slot, billet);
        }

        /// <summary>Preço da encomenda para este carro (a peça anterior + 40%; de graça no modo livre).</summary>
        public int GetSpecialOrderPrice(PartSlot slot, bool billet)
        {
            if (IsSandbox) return 0;
            PartData part = database.GetSpecialOrder(slot, billet, SpecialOrders.Defaults(slot));
            return part != null ? part.GetPrice(Build.car) : 0;
        }

        /// <summary>
        /// A simulação da encomenda: a montagem do motor com a peça (medidas, taxa, cilindrada) e os
        /// problemas que impedem fazer a peça para este carro.
        /// </summary>
        public EngineAssembly SimulateSpecialOrder(PartData part)
        {
            return EngineAssembly.With(Build, part);
        }

        /// <summary>Encomenda a peça sob medida e monta na hora (paga +40% sobre a peça anterior).</summary>
        public bool BuySpecialOrder(PartSlot slot, bool billet, float[] values, out string reason)
        {
            PartData part = database.GetSpecialOrder(slot, billet, values);
            if (part == null)
            {
                reason = "Esta categoria não tem peça sob medida.";
                return false;
            }

            return BuyOrInstall(part, out reason);
        }

        /// <summary>"E se eu tirar a turbina?"</summary>
        public BuildComparison PreviewRemoveTurbo()
        {
            return PreviewRemoveTurboWork()();
        }

        /// <summary><see cref="PreviewRemoveTurbo"/> para rodar depois (ver <see cref="PreviewWork(PartData)"/>).</summary>
        public Func<BuildComparison> PreviewRemoveTurboWork()
        {
            CarBuild copy = Build.Clone();
            Func<CarBuild, BuildComparison> compare = CompareWork();
            return () =>
            {
                copy.RemoveTurbo();
                CarPhysicsCalculator.RefreshDefaultEcuMap(copy, false);
                return compare(copy);
            };
        }

        /// <summary>"E se eu trocar o combustível?"</summary>
        public BuildComparison Preview(FuelType fuel)
        {
            return PreviewWork(fuel)();
        }

        /// <summary><see cref="Preview(FuelType)"/> para rodar depois (ver <see cref="PreviewWork(PartData)"/>).</summary>
        public Func<BuildComparison> PreviewWork(FuelType fuel)
        {
            CarBuild copy = Build.Clone();
            Func<CarBuild, BuildComparison> compare = CompareWork();
            return () =>
            {
                copy.fuel = fuel;
                CarPhysicsCalculator.RefreshDefaultEcuMap(copy, false);
                return compare(copy);
            };
        }

        /// <summary>
        /// Monta a peça: de graça se estiver guardada (ou no modo livre), comprando se não estiver.
        /// A peça que sai vai para o estoque do carro.
        /// </summary>
        public bool BuyOrInstall(PartData part, out string reason)
        {
            if (!CanFit(part, out reason)) return false;
            if (Build.GetPart(part.slot) == part)
            {
                reason = "Esta peça já está montada.";
                return false;
            }

            float condition = 1f;
            StoredPart stored = profile != null ? profile.FindStored(Build.instanceId, part) : null;
            if (stored != null)
            {
                condition = stored.condition;
                profile.storedParts.Remove(stored);
            }
            else if (profile != null && part.basePriceBRL > 0)
            {
                int price = part.GetPrice(Build.car);
                if (profile.money < price)
                {
                    reason = "Faltam " + EconomyRules.Money(price - profile.money) + ".";
                    return false;
                }

                profile.money -= price;
                profile.stats.moneySpent += price;
            }

            bool injectionInstalled = IsNewProgrammableInjection(Build, part);
            bool hadTwoStep = TuningRules.HasTwoStep(Build), hadLaunchBoost = TuningRules.CanEditLaunchBoost(Build);
            bool hadSlipper = TuningRules.GetLimits(Build).canEditClutch;
            StoreCurrent(part.slot);
            Build.Install(part, condition);
            CarPhysicsCalculator.RefreshDefaultEcuMap(Build, injectionInstalled);
            bool tuned = TuneLaunchIfNew(Build, hadTwoStep, hadLaunchBoost, hadSlipper);
            Invalidate();
            if (tuned) ReviewAutoTune();
            return true;
        }

        /// <summary>
        /// A peça nova trouxe o two-step, a pressão de largada (injeção programável, ou turbina num
        /// carro que já tinha a injeção) ou a embreagem deslizante? Então já sai com a largada acertada
        /// para a pista de referência, com margem de segurança, em vez do giro genérico de 65% do corte,
        /// da pressão cheia e da embreagem no ajuste de fábrica. Devolve se acertou.
        /// </summary>
        private bool TuneLaunchIfNew(CarBuild build, bool hadTwoStep, bool hadLaunchBoost, bool hadSlipper)
        {
            return TuneLaunchIfNew(build, hadTwoStep, hadLaunchBoost, hadSlipper, referenceTrack, referenceDistance);
        }

        private static bool TuneLaunchIfNew(CarBuild build, bool hadTwoStep, bool hadLaunchBoost, bool hadSlipper,
            TrackData track, RaceDistance distance)
        {
            bool newTwoStep = !hadTwoStep && TuningRules.HasTwoStep(build);
            bool newLaunchBoost = !hadLaunchBoost && TuningRules.CanEditLaunchBoost(build);
            bool newSlipper = !hadSlipper && TuningRules.GetLimits(build).canEditClutch;
            if (!(newTwoStep || newLaunchBoost || newSlipper) || track == null) return false;
            BuildPresets.TuneLaunch(build, track, distance);
            return true;
        }

        /// <summary>A peça é uma injeção programável diferente da que está montada?</summary>
        private static bool IsNewProgrammableInjection(CarBuild build, PartData part)
        {
            return part != null && part.slot == PartSlot.Modulo && part.isProgrammable && build.GetPart(PartSlot.Modulo) != part;
        }

        public bool CanRemoveTurbo(out string reason)
        {
            reason = null;
            if (!Build.HasTurbo)
            {
                reason = "O carro já é aspirado.";
                return false;
            }

            return true;
        }

        /// <summary>Desmonta a turbina e guarda (o carro volta a ser aspirado).</summary>
        public bool RemoveTurbo(out string reason)
        {
            if (!CanRemoveTurbo(out reason)) return false;
            StoreCurrent(PartSlot.Turbina);
            Build.RemoveTurbo();
            CarPhysicsCalculator.RefreshDefaultEcuMap(Build, false);
            Invalidate();
            return true;
        }

        /// <summary>Desmonta o paraquedas e guarda.</summary>
        public bool RemoveParachute(out string reason)
        {
            reason = null;
            if (!Build.HasParachute)
            {
                reason = "O carro está sem paraquedas.";
                return false;
            }

            StoreCurrent(PartSlot.Paraquedas);
            Build.RemoveParachute();
            Invalidate();
            return true;
        }

        private void StoreCurrent(PartSlot slot)
        {
            InstalledPart current = Build.GetInstalled(slot);
            if (current == null || profile == null) return;
            profile.Store(Build.instanceId, current.part, current.condition);
        }

        /// <summary>Vende uma peça guardada deste carro.</summary>
        public bool SellStored(PartData part, out string reason)
        {
            reason = null;
            StoredPart stored = profile != null ? profile.FindStored(Build.instanceId, part) : null;
            if (stored == null)
            {
                reason = "Peça não está guardada.";
                return false;
            }

            int value = EconomyRules.PartResale(part, Build.car, stored.condition);
            if (value <= 0)
            {
                reason = "Peça original não tem valor de revenda.";
                return false;
            }

            profile.storedParts.Remove(stored);
            profile.money += value;
            profile.stats.moneyEarned += value;
            Invalidate();
            return true;
        }

        public int GetStoredSaleValue(PartData part)
        {
            StoredPart stored = profile != null ? profile.FindStored(Build.instanceId, part) : null;
            return stored != null ? EconomyRules.PartResale(part, Build.car, stored.condition) : 0;
        }

        // =====================================================================
        //  COMBUSTÍVEL
        // =====================================================================

        public bool CanUseFuel(FuelType fuel, out string reason)
        {
            reason = null;
            FuelProperties properties = FuelDatabase.Get(fuel);
            PartData injection = Build.GetPart(PartSlot.Modulo);
            if (properties.requiresProgrammableInjection && (injection == null || !injection.isProgrammable))
            {
                reason = properties.displayName + " exige injeção programável.";
                return false;
            }

            return true;
        }

        public bool SetFuel(FuelType fuel, out string reason)
        {
            if (!CanUseFuel(fuel, out reason)) return false;
            if (Build.fuel == fuel) return true;
            Build.fuel = fuel;
            CarPhysicsCalculator.RefreshDefaultEcuMap(Build, false);
            Invalidate();
            return true;
        }

        // =====================================================================
        //  NÍVEL 2 · ACERTO
        // =====================================================================

        public void SetBoost(float bar)
        {
            Build.tune.boostBar = bar;
            ApplyTune();
        }

        /// <summary>
        /// Pressão de turbo na largada (two-step e 1ª marcha). Precisa de injeção programável.
        /// Igual ou acima da pressão do mapa = "cheia" (acompanha o mapa).
        /// </summary>
        public void SetLaunchBoost(float bar)
        {
            Build.tune.launchBoostBar = bar;
            ApplyTune();
        }

        /// <summary>Rampa da pressão de largada (s); a partir de <see cref="TuningRules.LaunchBoostRampHoldSec"/> segura a 1ª inteira.</summary>
        public void SetLaunchBoostRamp(float seconds)
        {
            Build.tune.launchBoostRampSec = Mathf.Abs(seconds - TuningRules.LaunchBoostRampDefaultSec) < 0.001f ? 0f : seconds;
            ApplyTune();
        }

        /// <summary>Embreagem deslizante: pressão base das molas (%). Mais base segura mais na saída e derruba o giro.</summary>
        public void SetClutchBase(float percent)
        {
            Build.tune.clutchBasePct = percent;
            ApplyTune();
        }

        /// <summary>Embreagem deslizante: contrapeso (g). Mais contrapeso aperta antes conforme o giro sobe.</summary>
        public void SetClutchCounterweight(float grams)
        {
            Build.tune.clutchCounterweightG = grams;
            ApplyTune();
        }

        public void SetNitroShot(float pct)
        {
            Build.tune.nitroShotPct = pct;
            ApplyTune();
        }

        public void SetNitroDelay(float seconds)
        {
            Build.tune.nitroDelaySec = seconds;
            ApplyTune();
        }

        public void SetAntiSquat(float pct)
        {
            Build.tune.antiSquatPct = pct;
            ApplyTune();
        }

        public void SetDampers(float front, float rear)
        {
            Build.tune.damperFront = front;
            Build.tune.damperRear = rear;
            ApplyTune();
        }

        public void SetRevLimit(float rpm)
        {
            Build.tune.revLimitRpm = rpm;
            ApplyTune();
        }

        public void SetTwoStep(float rpm)
        {
            Build.tune.twoStepRpm = rpm;
            ApplyTune();
        }

        public void SetTiming(float degrees)
        {
            Build.tune.ignitionTimingDeg = degrees;
            ApplyTune();
        }

        public void SetTirePressure(float psi)
        {
            Build.tune.tirePressurePsi = psi;
            ApplyTune();
        }

        public void SetFinalDrive(float ratio)
        {
            Build.tune.finalDrive = ratio;
            ApplyTune();
        }

        public void SetGearRatio(int gearIndex, float ratio)
        {
            float[] ratios = Build.tune.gearRatios;
            if (ratios == null || gearIndex < 0 || gearIndex >= ratios.Length) return;
            ratios[gearIndex] = ratio;
            ApplyTune();
        }

        // ------------------------------------------------- injeção programável

        /// <summary>Os mapas da injeção do carro (sempre existe; só valem com injeção programável).</summary>
        public EcuMap Ecu
        {
            get
            {
                if (Build.tune.ecu == null) TuningRules.ClampTune(Build);
                return Build.tune.ecu;
            }
        }

        /// <summary>Avisa que um valor dos mapas mudou: confere as faixas e recalcula o resumo.</summary>
        public void ApplyEcu()
        {
            ApplyTune();
        }

        /// <summary>Cópia do acerto inteiro, para o "cancelar" da tela da injeção.</summary>
        public TuneSetup SnapshotTune()
        {
            return Build.tune.Clone();
        }

        /// <summary>Volta o acerto para uma cópia tirada antes (descarta o que foi mexido).</summary>
        public void RestoreTune(TuneSetup snapshot)
        {
            if (snapshot == null) return;
            Build.tune = snapshot.Clone();
            ApplyTune();
        }

        /// <summary>
        /// Gera de novo o mapa padrão da injeção para as peças montadas: seguro, rico e atrasado, rende no
        /// máximo 80% do mapa acertado (não mexe em corte, two-step, pressão nem relações).
        /// </summary>
        public void ResetEcu()
        {
            CarPhysicsCalculator.GenerateDefaultEcuMap(Build);
            ApplyTune();
        }

        /// <summary>Volta o acerto para o de fábrica das peças montadas.</summary>
        public void ResetTune()
        {
            float boost = Build.tune.boostBar;
            Build.tune = TuneSetup.CreateDefault(Build.car, Build.GetPart(PartSlot.Pneus));
            PartData turbo = Build.GetPart(PartSlot.Turbina);
            if (turbo != null)
                Build.tune.boostBar = turbo.isFactoryMatchedTurbo ? Build.car.engine.factoryBoostBar : Mathf.Min(boost, turbo.wastegateSpringBar);
            ApplyTune();
        }

        /// <summary>
        /// Regula o two-step no giro em que o carro larga melhor na pista de referência e, se a
        /// injeção permitir, a pressão de largada; com a embreagem deslizante, também a pressão base e
        /// o contrapeso.
        /// </summary>
        public bool AutoTuneLaunch()
        {
            Func<TuneSetup> work = AutoTuneLaunchWork();
            return work != null && ApplyAutoTuneLaunch(work());
        }

        /// <summary>
        /// A parte demorada de <see cref="AutoTuneLaunch"/> (centenas de largadas simuladas), separada para
        /// rodar fora do quadro: a conta é feita numa cópia do carro e devolve o acerto pronto, que
        /// <see cref="ApplyAutoTuneLaunch"/> põe no carro. Null se o carro não tem o que acertar
        /// (sem two-step e sem embreagem regulável).
        /// </summary>
        public Func<TuneSetup> AutoTuneLaunchWork()
        {
            if (!TuningRules.HasTwoStep(Build) && !Limits.canEditClutch) return null;
            CarBuild copy = Build.Clone();
            TrackData track = referenceTrack;
            RaceDistance distance = referenceDistance;
            return () =>
            {
                BuildPresets.TuneLaunch(copy, track, distance);
                return copy.tune;
            };
        }

        /// <summary>Põe no carro o acerto calculado por <see cref="AutoTuneLaunchWork"/> e revisa o resultado.</summary>
        public bool ApplyAutoTuneLaunch(TuneSetup tuned)
        {
            if (tuned == null) return false;
            Build.tune = tuned;
            bool twoStep = TuningRules.HasTwoStep(Build);
            Invalidate();
            ReviewAutoTune();
            LaunchWithoutTwoStepIsBetter = false;
            if (!twoStep) return true;

            // Carro que patina com qualquer pressão (tração dianteira forte) pode largar melhor sem
            // two-step, com a turbina vazia: avisa, porque o two-step se desliga na corrida ([T]).
            float noTwoStepRpm, gain;
            VehicleSpec spec = Summary.spec;
            LaunchWithoutTwoStepIsBetter = CarPhysicsCalculator.LaunchesBetterWithoutTwoStep(spec, DriverProfile.Ideal(),
                referenceDistance, -1f, Build.tune.twoStepRpm, TwoStepOffAdviceMinGainSec, out noTwoStepRpm, out gain);
            LaunchWithoutTwoStepRpm = noTwoStepRpm;
            LaunchWithoutTwoStepGainSec = gain;
            return true;
        }

        /// <summary>Ganho mínimo (s) para o acerto de largada sugerir largar sem two-step.</summary>
        public const float TwoStepOffAdviceMinGainSec = 0.02f;

        /// <summary>Resultado do último <see cref="AutoTuneLaunch"/>: largar sem two-step é mais rápido?</summary>
        public bool LaunchWithoutTwoStepIsBetter { get; private set; }
        public float LaunchWithoutTwoStepRpm { get; private set; }
        public float LaunchWithoutTwoStepGainSec { get; private set; }

        /// <summary>Giro de largada recomendado para quem não tem two-step (largada "no pé").</summary>
        public float RecommendedLaunchRpm()
        {
            return CarPhysicsCalculator.FindBestLaunchRpm(Summary.spec, DriverProfile.Ideal());
        }

        private void ApplyTune()
        {
            TuningRules.ClampTune(Build);
            Invalidate();
        }

        // =====================================================================
        //  ACERTO DO PREPARADOR
        // =====================================================================

        private readonly PreparerQuote[] preparerQuotes = new PreparerQuote[2];
        private readonly int[] preparerQuoteAt = { -1, -1 };

        /// <summary>Orçamento do preparador novato (ver <see cref="GetPreparerQuote"/>).</summary>
        public PreparerQuote PreparerQuote
        {
            get { return GetPreparerQuote(PreparerLevel.Novato); }
        }

        /// <summary>
        /// Orçamento do preparador para o carro como está, novato ou experiente (null sem injeção
        /// programável). Recalculado só quando o carro muda.
        /// </summary>
        public PreparerQuote GetPreparerQuote(PreparerLevel level)
        {
            if (!Limits.HasEcu) return null;
            int i = (int)level;
            if (preparerQuotes[i] == null || preparerQuoteAt[i] != changeCount)
            {
                preparerQuotes[i] = MakePreparerQuote(level);
                preparerQuoteAt[i] = changeCount;
            }

            return preparerQuotes[i];
        }

        /// <summary>O preparador (novato ou experiente) do mapa do preparador que está no carro.</summary>
        public PreparerLevel CurrentPreparerLevel
        {
            get { return PreparerTuner.LevelOf(Build); }
        }

        /// <summary>O carro já está com o acerto do preparador desta opção, feito para ele como está?</summary>
        public bool HasCurrentPreparerMapFor(PreparerLevel level)
        {
            return HasCurrentPreparerMap && CurrentPreparerLevel == level;
        }

        /// <summary>O mapa no carro é do preparador e foi feito para o carro como está.</summary>
        public bool HasCurrentPreparerMap
        {
            get { return CarPhysicsCalculator.HasCurrentPreparerMap(Build); }
        }

        /// <summary>O mapa no carro é do preparador, mas o carro mudou depois (peças, combustível, pressão ou corte).</summary>
        public bool HasOutdatedPreparerMap
        {
            get { return CarPhysicsCalculator.HasOutdatedPreparerMap(Build); }
        }

        /// <summary>
        /// Chama o preparador: ele acerta uma cópia do carro aos pedaços (<see cref="PreparerJob.Step"/>)
        /// e só no fim o jogador vê o resultado e decide se paga. Null se não houver o que fazer.
        /// </summary>
        public PreparerJob StartPreparer(PreparerLevel level = PreparerLevel.Novato)
        {
            PreparerQuote quote = GetPreparerQuote(level);
            if (quote == null || HasCurrentPreparerMapFor(level)) return null;
            return new PreparerJob(this, Build, quote, changeCount, referenceTrack, referenceDistance);
        }

        /// <summary>
        /// Paga o preparador e passa para o carro o acerto que ele fez (<see cref="PreparerTuner"/>):
        /// mapa com 96% ou 98%, pressão, corte, largada, 2-step, shift light e, com o módulo completo, pressão por
        /// marcha e compensações por tempo.
        /// </summary>
        public bool HirePreparer(PreparerJob job, out string reason)
        {
            reason = null;
            if (job == null || PreparerQuote == null)
            {
                reason = "Precisa de injeção programável.";
                return false;
            }

            if (!job.Done)
            {
                reason = "O preparador ainda não terminou.";
                return false;
            }

            if (!job.IsFor(this, changeCount))
            {
                reason = "O carro mudou depois do acerto: chame o preparador de novo.";
                return false;
            }

            if (HasCurrentPreparerMapFor(job.Level))
            {
                reason = "O acerto do preparador " + PreparerTuner.Label(job.Level) + " já está feito para este carro.";
                return false;
            }

            if (!Pay(job.Price, out reason)) return false;
            Build.tune = job.Result.Clone();
            ApplyTune();
            // Os avisos de margem conferem o limite da opção que o jogador escolheu.
            using (TuneSafety.UseRiskLimit(PreparerTuner.MaxRisk, true))
                ReviewAutoTune();
            return true;
        }

        /// <summary>Chama o preparador e paga o acerto de uma vez (sem mostrar o resultado antes).</summary>
        public bool HirePreparer(out string reason, PreparerLevel level = PreparerLevel.Novato)
        {
            PreparerJob job = StartPreparer(level);
            if (job == null)
            {
                reason = PreparerQuote == null
                    ? "Precisa de injeção programável."
                    : "O acerto do preparador " + PreparerTuner.Label(level) + " já está feito para este carro.";
                return false;
            }

            job.RunToEnd();
            return HirePreparer(job, out reason);
        }

        /// <summary>
        /// Orçamento rápido: a potência que entra no preço é a do mapa do preparador na maior pressão
        /// com margem de segurança (<see cref="PreparerTuner.SafeBoost"/>), sem o acerto inteiro.
        /// </summary>
        private PreparerQuote MakePreparerQuote(PreparerLevel level)
        {
            CarBuild copy = Build.Clone();
            PreparerTuner.SafeBoost(copy, referenceTrack, referenceDistance, level);
            var quote = new PreparerQuote
            {
                level = level,
                tunedPowerCv = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(copy, referenceTrack)).peakPowerCv
            };

            PartData turbo = Build.GetPart(PartSlot.Turbina);
            if (Build.HasTurbo)
            {
                bool twin = turbo != null && turbo.turboCount >= 2;
                quote.complexityFactor *= EconomyRules.PreparerTurboFactor;
                if (twin) quote.complexityFactor *= EconomyRules.PreparerTwinTurboFactor;
                quote.complexity.Add(twin ? "biturbo" : "turbo");
            }

            if (Build.fuel == FuelType.Metanol)
            {
                quote.complexityFactor *= EconomyRules.PreparerMethanolFactor;
                quote.complexity.Add("metanol");
            }
            else if (Build.fuel == FuelType.Nitrometano)
            {
                quote.complexityFactor *= EconomyRules.PreparerNitromethaneFactor;
                quote.complexity.Add("nitrometano");
            }

            if (Limits.HasAdvancedEcu)
            {
                quote.complexityFactor *= EconomyRules.PreparerAdvancedEcuFactor;
                quote.complexity.Add("módulo completo");
            }

            int special = 0;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                PartData part = Build.GetPart((PartSlot)i);
                if (part != null && part.IsSpecialOrder) special++;
            }

            if (special > 0)
            {
                quote.complexityFactor *= Mathf.Pow(EconomyRules.PreparerSpecialPartFactor, special);
                quote.complexity.Add(special == 1 ? "1 peça sob medida" : special + " peças sob medida");
            }

            quote.careerPrice = EconomyRules.PreparerTunePrice(quote.tunedPowerCv, quote.complexityFactor,
                level == PreparerLevel.Experiente);
            quote.price = IsSandbox ? 0 : quote.careerPrice;
            return quote;
        }

        // =====================================================================
        //  PINTURA
        // =====================================================================

        /// <summary>Quanto custa pintar o carro: de graça no modo livre, preço de funilaria na carreira.</summary>
        public int PaintCost
        {
            get { return IsSandbox ? 0 : EconomyRules.PaintJobPrice; }
        }

        /// <summary>Pinta o carro com a cor (id de <c>CarPaints</c>; vazio = volta à cor de fábrica).</summary>
        public bool Paint(string paintId, out string reason)
        {
            reason = null;
            if (!string.IsNullOrEmpty(paintId) && CarPaints.Find(paintId) == null)
            {
                reason = "Cor desconhecida.";
                return false;
            }

            if ((paintId ?? "") == (Build.paintId ?? ""))
            {
                reason = "O carro já está desta cor.";
                return false;
            }

            if (!Pay(PaintCost, out reason)) return false;
            Build.paintId = paintId ?? "";
            Invalidate();
            return true;
        }

        // =====================================================================
        //  CONTA-GIROS
        // =====================================================================

        /// <summary>
        /// Quanto custa deixar o carro com este conta-giros (id de <c>CarTachs</c>): de graça no modo
        /// livre e para tirar; na carreira, o preço do instrumento, ou só o do mostrador se o carro
        /// já tem um conta-giros.
        /// </summary>
        public int TachCost(string tachId)
        {
            if (IsSandbox || CarTachs.Find(tachId) == null) return 0;
            return CarTachs.Find(Build.tachId) != null ? EconomyRules.TachFaceSwapPrice : EconomyRules.TachPrice;
        }

        /// <summary>Instala o conta-giros (vazio = volta ao painel de série).</summary>
        public bool InstallTach(string tachId, out string reason)
        {
            reason = null;
            if (!string.IsNullOrEmpty(tachId) && CarTachs.Find(tachId) == null)
            {
                reason = "Conta-giros desconhecido.";
                return false;
            }

            if ((tachId ?? "") == (Build.tachId ?? ""))
            {
                reason = "O carro já está com este painel.";
                return false;
            }

            if (!Pay(TachCost(tachId), out reason)) return false;
            Build.tachId = tachId ?? "";
            return true;
        }

        // =====================================================================
        //  REPARO
        // =====================================================================

        public int GetRepairCost(PartSlot slot)
        {
            return IsSandbox ? 0 : Build.GetRepairCost(slot);
        }

        public int GetTotalRepairCost()
        {
            return IsSandbox ? 0 : Build.GetTotalRepairCost();
        }

        public bool Repair(PartSlot slot, out string reason)
        {
            reason = null;
            if (Build.GetInstalled(slot) == null || Build.GetCondition(slot) >= 1f)
            {
                reason = "Não há o que reparar.";
                return false;
            }

            if (!Pay(GetRepairCost(slot), out reason)) return false;
            Build.Repair(slot);
            Invalidate();
            return true;
        }

        public bool RepairAll(out string reason)
        {
            reason = null;
            int cost = GetTotalRepairCost();
            bool anything = false;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                if (Build.GetInstalled((PartSlot)i) != null && Build.GetCondition((PartSlot)i) < 1f) anything = true;
            if (!anything)
            {
                reason = "O carro está inteiro.";
                return false;
            }

            if (!Pay(cost, out reason)) return false;
            Build.RepairAll();
            Invalidate();
            return true;
        }

        private bool Pay(int amount, out string reason)
        {
            reason = null;
            if (profile == null || amount <= 0) return true;
            if (profile.money < amount)
            {
                reason = "Faltam " + EconomyRules.Money(amount - profile.money) + ".";
                return false;
            }

            profile.money -= amount;
            profile.stats.moneySpent += amount;
            return true;
        }
    }
}
