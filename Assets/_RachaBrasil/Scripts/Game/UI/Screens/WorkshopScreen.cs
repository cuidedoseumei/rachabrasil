using System.Collections.Generic;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Tuning;
using RachaBrasil.Work;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// A oficina. Quatro abas sobre o mesmo carro:
    ///
    ///   PEÇAS ........ Nível 1 (hardware): os componentes em 10 grupos (motor, cabeçote, lubrificação,
    ///                  alimentação, admissão e escape, turbo, nitro, transmissão, suspensão e pneus,
    ///                  carroceria), com o selo de estágio de cada peça, o filtro por selo e os kits de estágio
    ///   ACERTO ....... Nível 2 (tune): pressão, corte, two-step, ponto, calibragem, relações
    ///                  e a entrada da injeção programável (<see cref="EcuScreen"/>: os mapas)
    ///   COMBUSTÍVEL .. gasolina, etanol, metanol, nitrometano
    ///   REPAROS ...... condição de cada peça e o conserto
    ///
    /// À direita fica sempre o resumo do carro como está: potência, previsão de tempo na pista de
    /// referência, risco de quebra e os avisos de "peça errada". Toda a regra é do
    /// <see cref="TuningManager"/>; com perfil a oficina cobra (Carreira), sem perfil é o modo livre.
    /// </summary>
    public sealed class WorkshopScreen : GameScreen
    {
        public override string BackdropShot
        {
            get { return "dinamometro"; }
        }

        private static readonly string[] TabNames = { "PEÇAS", "ACERTO", "COMBUSTÍVEL", "REPAROS" };
        private static readonly UiIcon[] TabIcons = { UiIcon.Piston, UiIcon.Sliders, UiIcon.Drop, UiIcon.Wrench };

        private static UiIcon GroupIcon(PartGroup partGroup)
        {
            switch (partGroup)
            {
                case PartGroup.Motor: return UiIcon.Piston;
                case PartGroup.Cabecote: return UiIcon.Head;
                case PartGroup.Lubrificacao: return UiIcon.OilCan;
                case PartGroup.Alimentacao: return UiIcon.Drop;
                case PartGroup.AdmissaoEscape: return UiIcon.Pipe;
                case PartGroup.Turbo: return UiIcon.Turbo;
                case PartGroup.Nitro: return UiIcon.Bottle;
                case PartGroup.Transmissao: return UiIcon.Cog;
                case PartGroup.Chassi: return UiIcon.Tire;
                default: return UiIcon.Car;
            }
        }

        private readonly CarBuild build;
        private readonly PlayerProfile profile;
        private readonly string title;
        private readonly bool tuneOnly;

        private TuningManager workshop;
        private int tab;
        private PartGroup group = PartGroup.Motor;
        private PartSlot slot = PartSlot.Pistoes;
        private float partsScroll;
        // Balão de informações da peça: fixado com um toque no ícone, ou só enquanto o mouse está em cima.
        private string infoPinned;
        private bool sheetOpen = !UiScale.Large;
        private Rect lastInfoPopup;
        private InfoTip hoverTip, pinnedTip;

        private struct InfoTip
        {
            public bool set;
            public Rect anchor;
            public string title, body, extra;
            public Color extraColor;
        }
        private float tuneScroll;
        private float fuelScroll;
        private float repairScroll;
        private float warningScroll;

        private List<PartOffer> offers;

        /// <summary>A encomenda sob medida da categoria está aberta (em vez da vitrine)?</summary>
        private bool specialOpen;
        /// <summary>Os kits de estágio estão abertos (em vez da vitrine)?</summary>
        private bool kitsOpen;
        /// <summary>Selo que a vitrine e os kits mostram (Original = todos).</summary>
        private PartStage stageFilter = PartStage.Original;
        /// <summary>O kit aberto na lista de kits (null = nenhum).</summary>
        private string kitExpanded;
        private float kitsScroll;
        private List<KitStatus> kits;
        private bool specialBillet;
        private float[] specialValues;
        /// <summary>O painel técnico da categoria aberta (refeito quando o carro muda).</summary>
        private PartInsightPanel insight;
        /// <summary>Largura escolhida no seletor de cada pneu do catálogo (mm); sem entrada = a largura padrão dele.</summary>
        private readonly Dictionary<PartData, float> tireWidthChoice = new Dictionary<PartData, float>();
        // As prévias ("+35 cv · −0,412 s") custam caro num carro com largada regulável: cada uma acerta a
        // largada inteira. Ficam em segundo plano (ou uma por quadro, onde não há threads) e a linha mostra
        // "calculando..." até chegar. Valem enquanto o carro não mudar, mesmo trocando de componente.
        private readonly Dictionary<PartData, Deferred<BuildComparison>> partPreviews =
            new Dictionary<PartData, Deferred<BuildComparison>>();
        private Deferred<BuildComparison> removeTurboPreview;
        private Deferred<BuildComparison>[] fuelPreviews;
        private int syncPreviewFrame = -1;
        private bool stale = true;

        /// <param name="profile">Perfil da carreira (a oficina cobra) ou nulo para o modo livre.</param>
        /// <param name="tuneOnly">Só o acerto: sem trocar peça, sem combustível e sem reparo (torneio Apocalipse).</param>
        public WorkshopScreen(CarBuild build, PlayerProfile profile, string title, bool tuneOnly = false)
        {
            this.build = build;
            this.profile = profile;
            this.title = title;
            this.tuneOnly = tuneOnly;
        }

        public override void OnShow()
        {
            if (workshop == null)
            {
                TrackData track;
                RaceDistance distance = RaceDistance.M201;
                if (profile != null && Career != null)
                {
                    CareerEvent next = Career.NextEvent;
                    track = next != null ? Database.GetTrack(next.trackId) : null;
                    if (track == null) track = Database.tracks[0];
                    if (next != null && track.Supports(next.distance)) distance = next.distance;
                }
                else
                {
                    track = Database.GetTrack(App.Data.quickRace.trackId) ?? Database.tracks[0];
                    distance = (RaceDistance)Mathf.Clamp(App.Data.quickRace.distance, 0, 2);
                }

                workshop = new TuningManager(Database, build, profile, track, distance);
                workshop.Changed += OnChanged;
            }

            stale = true;
        }

        private void OnChanged()
        {
            stale = true;
            App.MarkDirty();
        }

        private void RefreshCaches()
        {
            if (!stale) return;
            stale = false;
            offers = null;
            kits = null;
            insight = null;
            DropPreviews();
        }

        private void DropPreviews()
        {
            foreach (Deferred<BuildComparison> preview in partPreviews.Values) preview.Cancel();
            partPreviews.Clear();
            if (removeTurboPreview != null) removeTurboPreview.Cancel();
            removeTurboPreview = null;
            if (fuelPreviews != null)
                for (int i = 0; i < fuelPreviews.Length; i++)
                    if (fuelPreviews[i] != null) fuelPreviews[i].Cancel();
            fuelPreviews = null;
        }

        /// <summary>A prévia, se já ficou pronta; null enquanto calcula.</summary>
        private BuildComparison Resolve(Deferred<BuildComparison> preview)
        {
            bool syncAllowed = Time.frameCount != syncPreviewFrame;
            bool before = syncAllowed;
            BuildComparison comparison = preview.Poll(ref syncAllowed);
            if (before && !syncAllowed) syncPreviewFrame = Time.frameCount;
            return comparison;
        }

        // =====================================================================
        //  TELA
        // =====================================================================

        public override void Draw()
        {
            RefreshCaches();
            string subtitle = build.car.NameWithYear +
                              (tuneOnly ? " · só acerto: sem conserto e sem troca de peças até o fim do torneio"
                                  : (workshop.IsSandbox ? " · modo livre: tudo de graça e nada gasta" : ""));
            App.Header(title, subtitle, !workshop.IsSandbox);
            Rect area = ContentArea;

            float summaryWidth = Mathf.Min(372f, area.width * 0.36f);
            var left = new Rect(area.x, area.y, area.width - summaryWidth - 14f, area.height);
            var right = new Rect(left.xMax + 14f, area.y, summaryWidth, area.height);

            if (tuneOnly)
            {
                DrawTune(left);
                DrawSummary(right);
                return;
            }

            tab = Ui.Tabs(new Rect(left.x, left.y, left.width, 42f), TabNames, tab, 6f, TabIcons);
            var body = new Rect(left.x, left.y + 52f, left.width, left.height - 52f);
            switch (tab)
            {
                case 0: DrawParts(body); break;
                case 1: DrawTune(body); break;
                case 2: DrawFuel(body); break;
                default: DrawRepairs(body); break;
            }

            DrawSummary(right);
        }

        // =====================================================================
        //  RESUMO (lado direito)
        // =====================================================================

        /// <summary>Cor escolhida nas setas e ainda não paga (carreira); null = nenhuma.</summary>
        private string paintPreview;

        /// <summary>
        /// Seletor de cor e, na carreira, a linha "PINTAR · R$ 1.200 / VOLTAR" embaixo dele (fora do
        /// caminho das setas, para um clique a mais não cobrar sem querer). Retorna a altura usada.
        /// </summary>
        private float DrawPaint(Rect rect, string shownPaint)
        {
            bool pending = paintPreview != null && paintPreview != build.paintId;
            int step = UiWidgets.PaintStepper(Ui, rect, build.car, shownPaint);
            if (step != 0)
            {
                string next = CarPaints.Step(shownPaint, step);
                string reason;
                if (workshop.IsSandbox) workshop.Paint(next, out reason);
                else paintPreview = next == build.paintId ? null : next;
            }

            if (!pending) return rect.height + 6f;

            float y = rect.yMax + 6f;
            float cancelWidth = 96f;
            int cost = workshop.PaintCost;
            bool affordable = workshop.Money >= cost;
            if (Ui.Button(new Rect(rect.x, y, rect.width - cancelWidth - 6f, rect.height),
                    affordable ? "PINTAR · " + Money(cost) : "PINTAR · faltam " + Money(cost - workshop.Money),
                    ButtonKind.Primary, affordable, 13))
            {
                string reason;
                string name = CarPaints.NameOf(paintPreview);
                if (workshop.Paint(paintPreview, out reason))
                {
                    paintPreview = null;
                    App.Toast("Carro pintado: " + name + ".", UiTheme.Text);
                }
                else App.Toast(reason, UiTheme.Red);
            }

            if (Ui.Button(new Rect(rect.xMax - cancelWidth, y, cancelWidth, rect.height), "VOLTAR", ButtonKind.Normal, true, 12, icon: UiIcon.Back))
                paintPreview = null;
            return rect.height * 2f + 12f;
        }

        /// <summary>Conta-giros escolhido nas setas e ainda não pago (carreira); null = nenhum.</summary>
        private string tachPreview;

        /// <summary>
        /// Seletor do painel da corrida: o de série ou o conta-giros de arrancada, de fundo claro ou
        /// escuro. Na carreira aparece a linha "INSTALAR · R$ 900 / VOLTAR" embaixo, como na pintura.
        /// Retorna a altura usada.
        /// </summary>
        private float DrawTach(Rect rect, string shownTach)
        {
            bool pending = tachPreview != null && tachPreview != build.tachId;
            // Amostra do mostrador ao lado do seletor.
            float swatch = rect.height - 8f;
            var dot = new Vector2(rect.x + swatch * 0.5f, rect.y + rect.height * 0.5f);
            TachChoice shown = CarTachs.Find(shownTach);
            UiSkin.Disc(dot, swatch * 0.5f, new Color(0.06f, 0.06f, 0.07f, 1f));
            UiSkin.Disc(dot, swatch * 0.5f - 3f, shown == null ? new Color(0.10f, 0.16f, 0.28f, 1f)
                : (shown.darkFace ? new Color(0.13f, 0.14f, 0.18f, 1f) : new Color(0.96f, 0.96f, 0.95f, 1f)));
            if (shown != null) UiSkin.Disc(dot, 2.5f, new Color(0.92f, 0.16f, 0.11f, 1f));
            else UiSkin.Fill(new Rect(dot.x - 6f, dot.y - 1.5f, 12f, 3f), UiTheme.Blue, 1.5f);

            int step = Ui.Stepper(new Rect(rect.x + swatch + 8f, rect.y, rect.width - swatch - 8f, rect.height), CarTachs.NameOf(shownTach), true, 13);
            if (step != 0)
            {
                string next = CarTachs.Step(shownTach, step);
                string reason;
                if (workshop.TachCost(next) == 0) { workshop.InstallTach(next, out reason); tachPreview = null; }
                else tachPreview = next == build.tachId ? null : next;
            }

            if (!pending) return rect.height + 6f;

            float y = rect.yMax + 6f;
            float cancelWidth = 96f;
            int cost = workshop.TachCost(tachPreview);
            bool affordable = workshop.Money >= cost;
            if (Ui.Button(new Rect(rect.x, y, rect.width - cancelWidth - 6f, rect.height),
                    affordable ? "INSTALAR · " + Money(cost) : "INSTALAR · faltam " + Money(cost - workshop.Money),
                    ButtonKind.Primary, affordable, 13))
            {
                string reason;
                string name = CarTachs.NameOf(tachPreview);
                if (workshop.InstallTach(tachPreview, out reason))
                {
                    tachPreview = null;
                    App.MarkDirty();
                    App.Toast("Instalado: " + name + ".", UiTheme.Green);
                }
                else App.Toast(reason, UiTheme.Red);
            }

            if (Ui.Button(new Rect(rect.xMax - cancelWidth, y, cancelWidth, rect.height), "VOLTAR", ButtonKind.Normal, true, 12, icon: UiIcon.Back))
                tachPreview = null;
            return rect.height * 2f + 12f;
        }

        private void DrawSummary(Rect rect)
        {
            PerformanceSummary summary = workshop.Summary;
            Rect inner = Ui.Panel(rect, build.car.displayName.ToUpper());
            float y = inner.y - 6f;
            float w = inner.width;

            // Com a prévia de pintura e a de conta-giros abertas juntas, o quadro do carro encolhe para os
            // avisos lá embaixo não ficarem com menos de uma caixa à vista.
            bool twoPreviews = paintPreview != null && paintPreview != build.paintId &&
                               tachPreview != null && tachPreview != build.tachId;
            // No celular a tela virtual é mais baixa (540): o quadro do carro e as linhas encolhem.
            bool compact = rect.height < 520f;
            float carBox = twoPreviews || compact ? 52f : 62f;
            Ui.Box(new Rect(inner.x, y, w, carBox), UiTheme.PanelDark);
            // Na carreira as setas só mostram a cor; a funilaria cobra no PINTAR.
            string shownPaint = paintPreview ?? build.paintId;
            UiWidgets.DrawCar(Ui, new Rect(inner.x + 40f, y + 6f, w - 80f, carBox - 14f), build.car, build.TireType == TireType.Slick,
                UiWidgets.PaintColorOf(build.car, shownPaint));
            y += carBox + 6f;
            y += DrawPaint(new Rect(inner.x, y, w, 30f), shownPaint);
            y += DrawTach(new Rect(inner.x, y, w, 30f), tachPreview ?? build.tachId);


            // Do resumo de potência até os avisos. Se sobrar pouco espaço para os avisos (tela baixa do
            // celular, prévia de pintura aberta), o bloco inteiro rola junto em vez de sumir atrás do botão.
            float buttonY = rect.yMax - 58f;
            float available = buttonY - 8f - y;
            float fixedHeight = SummaryBodyHeight(summary, compact);
            if (available - fixedHeight >= 48f)
            {
                float end = DrawSummaryBody(summary, inner.x, y, w, compact);
                DrawWarnings(summary.warnings, new Rect(inner.x, end, w, buttonY - 8f - end), true);
            }
            else
            {
                float total = fixedHeight + WarningsHeight(summary.warnings, w);
                Ui.BeginScroll(new Rect(inner.x, y, w, available), ref warningScroll, total);
                float end = DrawSummaryBody(summary, 0f, 0f, w - 8f, compact);
                DrawWarnings(summary.warnings, new Rect(0f, end, w, total - end), false);
                Ui.EndScroll();
            }

            if (Ui.Button(new Rect(inner.x, buttonY, w, 46f), "DINAMÔMETRO", ButtonKind.Primary, true, 17, UiIcon.Gauge))
                App.Push(new DynoScreen(build, workshop.ReferenceTrack, workshop.IsSandbox ? "Modo livre" : "Carreira"));
        }

        private static float SummaryBodyHeight(PerformanceSummary summary, bool compact)
        {
            float tile = compact ? 60f : 72f;
            float row = compact ? 22f : 25f;
            float big = compact ? 28f : 36f;
            bool likely = summary.breakdown.totalRisk >= 0.03f && summary.breakdown.mostLikelyFailure != FailureType.None;
            return tile + 6f + row * 2f + 6f + 20f + 38f + big + row + 4f + 24f + 14f + (likely ? 20f : 0f) + 6f;
        }

        /// <summary>
        /// Potência e torque em números grandes, pista de referência, previsão e risco. Retorna o y do
        /// fim. As alturas somadas aqui são as mesmas de <see cref="SummaryBodyHeight"/>.
        /// </summary>
        private float DrawSummaryBody(PerformanceSummary summary, float x, float y, float w, bool compact)
        {
            float tile = compact ? 60f : 72f;
            float row = compact ? 22f : 25f;
            float big = compact ? 28f : 36f;
            int size = compact ? 15 : 16;
            DynoResult dyno = summary.dyno;
            float half = (w - 6f) * 0.5f;
            UiWidgets.BigStat(Ui, new Rect(x, y, half, tile), "Potência", Mathf.RoundToInt(dyno.peakPowerCv) + " cv",
                "a " + Mathf.RoundToInt(dyno.peakPowerRpm / 50f) * 50 + " rpm", UiTheme.Yellow);
            UiWidgets.BigStat(Ui, new Rect(x + half + 6f, y, half, tile), "Torque", Num(dyno.peakTorqueKgfm, 1) + " kgfm",
                "a " + Mathf.RoundToInt(dyno.peakTorqueRpm / 50f) * 50 + " rpm", UiTheme.Blue);
            y += tile + 6f;
            UiWidgets.Stat(Ui, new Rect(x, y, w, row), "Peso / tração",
                Mathf.RoundToInt(summary.spec.massKg) + " kg · " + build.car.Drivetrain.ToLabel(), UiTheme.Text, size);
            y += row;
            UiWidgets.Stat(Ui, new Rect(x, y, w, row), "Categoria",
                CategoryRules.HasOfficialCategory(build) ? CategoryRules.Classify(build).ToString() : "Só No Prep", UiTheme.Blue, size);
            y += row + 6f;

            // ---- pista de referência
            TrackData track = workshop.ReferenceTrack;
            Ui.Label(new Rect(x, y, w, 18f), "PISTA DE REFERÊNCIA", 12, UiTheme.Yellow);
            y += 20f;
            int step = Ui.Stepper(new Rect(x, y, w - 86f, 32f), track.displayName, true, 14);
            if (step != 0)
            {
                int index = Database.tracks.IndexOf(track);
                TrackData next = Database.tracks[(index + step + Database.tracks.Count) % Database.tracks.Count];
                workshop.SetReference(next, workshop.ReferenceDistance);
            }

            bool both = track.DistanceCount > 1;
            if (Ui.Button(new Rect(x + w - 80f, y, 80f, 32f), workshop.ReferenceDistance.ToLabel(), ButtonKind.Normal, both, 14))
                workshop.SetReference(track, track.NextDistance(workshop.ReferenceDistance));
            y += 38f;

            RunResult run = summary.predictedRun;
            UiWidgets.BigRow(Ui, new Rect(x, y, w, big), "Tempo previsto",
                run.finished ? Num(run.elapsedTime, 3) + " s" : "não completa", run.finished ? UiTheme.Text : UiTheme.Red);
            y += big;
            UiWidgets.Stat(Ui, new Rect(x, y, w, row), "60 pés / final",
                run.finished ? Num(run.time60ft, 3) + " s · " + Num(run.trapSpeedKmh, 0) + " km/h" : "—", UiTheme.Text, size);
            y += row + 4f;

            // ---- risco
            float risk = summary.breakdown.totalRisk;
            Color riskColor = UiWidgets.RiskColor(risk);
            Ui.Label(new Rect(x, y, w * 0.7f, 22f), "Risco de quebra", size - 1, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            Ui.Label(new Rect(x, y, w, 22f), UiWidgets.Percent(risk), 18, riskColor, TextAnchor.MiddleRight);
            y += 24f;
            Ui.Bar(new Rect(x, y, w, 10f), Mathf.Sqrt(Mathf.Clamp01(risk)), riskColor);
            y += 14f;
            if (risk >= 0.03f && summary.breakdown.mostLikelyFailure != FailureType.None)
            {
                Ui.Label(new Rect(x, y, w, 20f), "Mais provável: " + summary.breakdown.mostLikelyFailure.ToLabel(), 14, riskColor,
                    TextAnchor.MiddleLeft, false);
                y += 20f;
            }

            return y + 6f;
        }

        private const int WarningSize = 14;

        private float WarningsHeight(List<BuildWarning> warnings, float w)
        {
            if (warnings.Count == 0) return 30f;
            float total = 0f;
            for (int i = 0; i < warnings.Count; i++) total += Ui.TextHeight(warnings[i].message, WarningSize, w - 26f, false) + 14f;
            return total;
        }

        /// <summary>Avisos do conjunto; com <paramref name="scroll"/> rolam dentro do retângulo.</summary>
        private void DrawWarnings(List<BuildWarning> warnings, Rect view, bool scroll)
        {
            float w = view.width;
            if (scroll)
            {
                if (view.height <= 30f) return;
                Ui.BeginScroll(view, ref warningScroll, WarningsHeight(warnings, w));
            }

            float ox = scroll ? 0f : view.x;
            float wy = scroll ? 0f : view.y;
            if (warnings.Count == 0)
                Ui.Label(new Rect(ox, wy, w, 26f), "Nenhum aviso: o conjunto está coerente.", WarningSize, UiTheme.Green, TextAnchor.MiddleLeft, false);
            for (int i = 0; i < warnings.Count; i++)
            {
                float height = Ui.TextHeight(warnings[i].message, WarningSize, w - 26f, false) + 8f;
                Color color = UiWidgets.SeverityColor(warnings[i].severity);
                Ui.Box(new Rect(ox, wy, w - 8f, height), UiTheme.PanelDark);
                Ui.Box(new Rect(ox, wy, 4f, height), color);
                Ui.Label(new Rect(ox + 10f, wy + 4f, w - 26f, height - 8f), warnings[i].message, WarningSize, color, TextAnchor.UpperLeft, false);
                wy += height + 6f;
            }

            if (scroll) Ui.EndScroll();
        }

        // =====================================================================
        //  ABA 1 · PEÇAS
        // =====================================================================

        private void DrawParts(Rect rect)
        {
            // ---- grupos (motor, cabeçote...) e, abaixo, os componentes do grupo escolhido
            const float chipHeight = 40f;
            const float groupHeight = 56f;
            const float gap = 6f;
            int groupCount = GameEnumExtensions.PartGroupCount;
            float groupWidth = (rect.width - gap * (groupCount - 1)) / groupCount;
            for (int i = 0; i < groupCount; i++)
            {
                var chipGroup = (PartGroup)i;
                // Ícone em cima e nome embaixo: dez grupos lado a lado não têm largura para os dois na mesma linha.
                var chip = new Rect(rect.x + i * (groupWidth + gap), rect.y, groupWidth, groupHeight);
                bool current = chipGroup == group;
                if (Ui.Button(chip, "", current ? ButtonKind.Selected : ButtonKind.Normal))
                    SelectSlot(chipGroup.Slots()[0]);
                Ui.Icon(new Rect(chip.x + (chip.width - 24f) * 0.5f, chip.y + 5f, 24f, 24f), GroupIcon(chipGroup),
                    current ? UiTheme.Yellow : UiTheme.TextDim);
                Ui.LabelLine(new Rect(chip.x + 2f, chip.y + 30f, chip.width - 4f, 18f), GroupChipName(chipGroup), chip.width < 110f ? 11 : 12,
                    UiTheme.Text, TextAnchor.MiddleCenter);
                DrawConditionBar(chip, WorstCondition(chipGroup.Slots()));
            }

            PartSlot[] slots = group.Slots();
            float slotWidth = (rect.width - gap * (slots.Length - 1)) / slots.Length;
            float slotY = rect.y + groupHeight + gap;
            for (int i = 0; i < slots.Length; i++)
            {
                PartSlot chipSlot = slots[i];
                var chip = new Rect(rect.x + i * (slotWidth + gap), slotY, slotWidth, chipHeight);
                if (Ui.Button(chip, chipSlot.ToLabel().ToUpperInvariant(), chipSlot == slot ? ButtonKind.Selected : ButtonKind.Quiet, true,
                        chip.width < 80f ? 10 : chip.width < 150f ? 11 : 13))
                    SelectSlot(chipSlot);
                DrawConditionBar(chip, build.GetInstalled(chipSlot) != null ? build.GetCondition(chipSlot) : 1f);
            }

            if (offers == null) offers = workshop.GetOffers(slot);

            // ---- filtro por selo de estágio e o botão dos kits
            float filterY = slotY + chipHeight + gap;
            DrawStageFilter(new Rect(rect.x, filterY, rect.width, StageFilterHeight));

            float top = filterY + StageFilterHeight + 10f;
            var view = new Rect(rect.x, top, rect.width, rect.yMax - top);
            if (kitsOpen)
            {
                DrawKits(view);
                return;
            }

            if (specialOpen)
            {
                DrawSpecialOrder(view);
                return;
            }

            // Um toque no balão fixado fecha ele, sem acionar o que estiver por baixo.
            if (infoPinned != null && lastInfoPopup.width > 0f && Ui.Clicked(lastInfoPopup)) infoPinned = null;
            hoverTip = default(InfoTip);
            pinnedTip = default(InfoTip);

            const float rowHeight = 60f;
            bool removable = (slot == PartSlot.Turbina && build.HasTurbo) ||
                             (slot == PartSlot.Paraquedas && build.HasParachute);
            bool canOrder = workshop.AllowsSpecialOrder(slot);
            int rows = (removable ? 1 : 0) + (canOrder ? 1 : 0);
            int shownOffers = 0;
            for (int i = 0; i < offers.Count; i++)
                if (!offers[i].part.IsSizedTire && PassesStageFilter(offers[i])) shownOffers++;
            // Com o filtro de selo, a vitrine pode ficar vazia: sobra uma linha para dizer isso.
            bool filteredOut = stageFilter != PartStage.Original && shownOffers == 0;
            rows += shownOffers + (filteredOut ? 1 : 0);

            if (insight == null) insight = PartInsight.For(build, workshop.Summary, slot);
            float width = view.width - 12f;
            float dashboardHeight = DashboardHeight(insight, width);
            Ui.BeginScroll(view, ref partsScroll, dashboardHeight + 8f + rows * (rowHeight + 8f));
            float y = 0f;
            DrawDashboard(new Rect(0f, y, width, dashboardHeight), insight);
            y += dashboardHeight + 8f;
            if (removable)
            {
                if (slot == PartSlot.Turbina) DrawRemoveTurbo(new Rect(0f, y, width, rowHeight));
                else DrawRemoveParachute(new Rect(0f, y, width, rowHeight));
                y += rowHeight + 8f;
            }

            for (int i = 0; i < offers.Count; i++)
            {
                // Pneu de arrancada: a linha do pneu do catálogo mostra a largura escolhida no seletor
                // (começa pela montada). Os pneus em outra largura não ganham linha própria.
                PartOffer offer = offers[i];
                if (offer.part.IsSizedTire || !PassesStageFilter(offer)) continue;
                PartData widthBase = offer.allowsTireWidth ? offer.part : null;
                PartData mounted = build.GetPart(PartSlot.Pneus);
                float chosenWidth = 0f;
                bool chosen = widthBase != null && tireWidthChoice.TryGetValue(widthBase, out chosenWidth);
                if (!chosen && widthBase != null && mounted != null && mounted.sizeBase == widthBase)
                {
                    chosenWidth = mounted.tireWidthMm;
                    chosen = true;
                }

                if (chosen)
                {
                    PartData sized = workshop.GetTireSize(widthBase, chosenWidth);
                    if (sized != widthBase) offer = workshop.GetOffer(sized);
                }

                DrawOffer(new Rect(0f, y, width, rowHeight), offer, widthBase);
                y += rowHeight + 8f;
                if (offers == null) break; // uma compra refez a lista
            }

            // A encomenda sob medida é sempre a última opção da categoria.
            if (canOrder && offers != null)
            {
                DrawSpecialOrderRow(new Rect(0f, y, width, rowHeight));
                y += rowHeight + 8f;
            }

            if (filteredOut && offers != null)
                Ui.Label(new Rect(12f, y, width - 24f, 30f), "Nenhuma peça " + stageFilter.ToLabel() + " neste componente.", 14,
                    UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            Ui.EndScroll();
            DrawInfoPopup(view, rect);
        }

        /// <summary>
        /// Ícone "i" de uma linha: com o mouse em cima mostra as informações; um toque fixa o balão (outro toque,
        /// ou um toque fora, fecha). O balão é desenhado depois da lista, por cima dela.
        /// </summary>
        private void InfoButton(Rect rect, string key, string title, string body, string extra, Color extraColor)
        {
            bool hover = Ui.Hover(rect);
            bool pinned = infoPinned == key;
            Ui.Box(rect, pinned ? UiTheme.Blue : (hover ? UiTheme.PanelLight : UiTheme.PanelDark));
            float size = Mathf.Min(rect.width, rect.height) - 12f;
            Ui.Icon(new Rect(rect.x + (rect.width - size) * 0.5f, rect.y + (rect.height - size) * 0.5f, size, size), UiIcon.Info,
                pinned ? UiTheme.Dark : (hover ? UiTheme.Text : UiTheme.Blue));
            if (Ui.Clicked(rect))
            {
                infoPinned = pinned ? null : key;
                pinned = !pinned;
            }

            if (!hover && !pinned) return;
            var tip = new InfoTip
            {
                set = true,
                anchor = new Rect(rect.x + Ui.Origin.x, rect.y + Ui.Origin.y, rect.width, rect.height),
                title = title, body = body, extra = extra, extraColor = extraColor
            };
            if (hover) hoverTip = tip;
            if (pinned) pinnedTip = tip;
        }

        private void DrawInfoPopup(Rect view, Rect bounds)
        {
            lastInfoPopup = default(Rect);
            InfoTip tip = hoverTip.set ? hoverTip : pinnedTip;
            if (!tip.set)
            {
                return;
            }

            Rect anchor = tip.anchor;
            anchor.x -= Ui.Origin.x;
            anchor.y -= Ui.Origin.y;
            // A linha saiu da área visível (rolou): o balão some junto.
            if (anchor.yMax < view.y || anchor.y > view.yMax) return;

            float width = Mathf.Min(520f, view.width - 70f);
            float textWidth = width - 28f;
            float bodyHeight = Ui.TextHeight(tip.body, 14, textWidth, false);
            float extraHeight = string.IsNullOrEmpty(tip.extra) ? 0f : Ui.TextHeight(tip.extra, 14, textWidth) + 6f;
            float height = 12f + 24f + bodyHeight + extraHeight + 14f;
            float x = Mathf.Min(anchor.xMax + 8f, view.xMax - width - 8f);
            float y = anchor.y;
            if (y + height > bounds.yMax) y = bounds.yMax - height;
            if (y < bounds.y - 100f) y = bounds.y - 100f;
            var popup = new Rect(x, y, width, height);

            Ui.Box(new Rect(popup.x + 4f, popup.y + 4f, popup.width, popup.height), new Color(0f, 0f, 0f, 0.45f));
            Ui.Box(popup, UiTheme.PanelLight);
            Ui.Outline(popup, UiTheme.Blue);
            float ty = popup.y + 10f;
            Ui.Label(new Rect(popup.x + 14f, ty, textWidth, 24f), tip.title, 16, UiTheme.Text);
            ty += 26f;
            Ui.Label(new Rect(popup.x + 14f, ty, textWidth, bodyHeight), tip.body, 14, UiTheme.TextDim, TextAnchor.UpperLeft, false);
            ty += bodyHeight + 6f;
            if (extraHeight > 0f)
                Ui.Label(new Rect(popup.x + 14f, ty, textWidth, extraHeight), tip.extra, 14, tip.extraColor, TextAnchor.UpperLeft);

            if (infoPinned != null && !hoverTip.set)
            {
                lastInfoPopup = popup;
                if (Ui.ClickedOutside(popup)) infoPinned = null;
            }
        }

        /// <summary>Fundo, faixa lateral, ícone de informações, nome e uma linha de situação. Devolve nada: a ação fica por conta de quem chama.</summary>
        private void RowText(Rect rect, string key, Color back, Color stripe, string title, Color titleColor, string status, Color statusColor,
            string info, float rightWidth)
        {
            Ui.Box(rect, back);
            Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height), stripe);
            InfoButton(new Rect(rect.x + 13f, rect.y + (rect.height - 40f) * 0.5f, 40f, 40f), key, title, info, status, statusColor);
            float x = rect.x + 63f;
            float width = rect.width - 63f - rightWidth - 8f;
            Ui.LabelLine(new Rect(x, rect.y + 7f, width, 24f), title, 16, titleColor);
            Ui.LabelLine(new Rect(x, rect.y + 32f, width, 20f), status, 13, statusColor, TextAnchor.MiddleLeft, status != null && status.Length < 60);
        }

        /// <summary>Abre uma aba e, se vier, um componente. É o roteiro de medição (PerfProbe) quem chama.</summary>
        public void Show(int newTab, PartSlot? newSlot)
        {
            tab = Mathf.Clamp(newTab, 0, TabNames.Length - 1);
            if (newSlot.HasValue) SelectSlot(newSlot.Value);
        }

        private void SelectSlot(PartSlot newSlot)
        {
            kitsOpen = false;
            if (newSlot == slot && newSlot.Group() == group) return;
            group = newSlot.Group();
            slot = newSlot;
            specialOpen = false;
            infoPinned = null;
            offers = null;
            insight = null;
            partsScroll = 0f;
        }

        private float WorstCondition(PartSlot[] slots)
        {
            float worst = 1f;
            for (int i = 0; i < slots.Length; i++)
                if (build.GetInstalled(slots[i]) != null) worst = Mathf.Min(worst, build.GetCondition(slots[i]));
            return worst;
        }

        private void DrawConditionBar(Rect chip, float condition)
        {
            if (condition < 0.999f)
                Ui.Box(new Rect(chip.x + 6f, chip.yMax - 7f, (chip.width - 12f) * Mathf.Clamp01(condition), 3f), UiTheme.Health(condition));
        }

        private static string GroupChipName(PartGroup partGroup)
        {
            switch (partGroup)
            {
                case PartGroup.Motor: return "MOTOR";
                case PartGroup.Cabecote: return "CABEÇOTE";
                case PartGroup.Lubrificacao: return "ÓLEO/ACESS.";
                case PartGroup.Alimentacao: return "ALIMENTAÇÃO";
                case PartGroup.AdmissaoEscape: return "ADM./ESCAPE";
                case PartGroup.Turbo: return "TURBO";
                case PartGroup.Nitro: return "NITRO";
                case PartGroup.Transmissao: return "TRANSMISSÃO";
                case PartGroup.Chassi: return "SUSPENSÃO";
                default: return "CARROCERIA";
            }
        }

        // ------------------------------------------------------------ selo de estágio e kits

        private const float StageFilterHeight = 32f;
        private const float StageBadgeWidth = 96f;

        /// <summary>Cor de cada selo: do verde (Rua) ao vermelho (Pro).</summary>
        private static Color StageColor(PartStage stage)
        {
            switch (stage)
            {
                case PartStage.Rua: return UiTheme.Green;
                case PartStage.Forte: return UiTheme.Blue;
                case PartStage.Pista: return UiTheme.Yellow;
                case PartStage.Competicao: return UiTheme.Orange;
                case PartStage.Pro: return UiTheme.Red;
                default: return UiTheme.TextDim;
            }
        }

        private void DrawStageBadge(Rect rect, PartStage stage)
        {
            Color color = StageColor(stage);
            Ui.Box(rect, UiTheme.WithAlpha(color, 0.16f));
            Ui.Outline(rect, color, 1f);
            Ui.LabelLine(new Rect(rect.x + 4f, rect.y, rect.width - 8f, rect.height), stage.ToLabel().ToUpperInvariant(), 11, color,
                TextAnchor.MiddleCenter);
        }

        /// <summary>A peça aparece com o filtro de selo escolhido? A montada aparece sempre.</summary>
        private bool PassesStageFilter(PartOffer offer)
        {
            return stageFilter == PartStage.Original || offer.installed || offer.part.Stage == stageFilter;
        }

        /// <summary>"TODOS · RUA · FORTE · PISTA · COMPETIÇÃO · PRO" e, à direita, o botão dos kits.</summary>
        private void DrawStageFilter(Rect rect)
        {
            const float gap = 6f;
            float kitsWidth = Mathf.Min(200f, rect.width * 0.25f);
            float chipsWidth = rect.width - kitsWidth - gap;
            int count = PartStages.Shop.Length + 1;
            float chipWidth = (chipsWidth - gap * (count - 1)) / count;
            for (int i = 0; i < count; i++)
            {
                PartStage stage = i == 0 ? PartStage.Original : PartStages.Shop[i - 1];
                var chip = new Rect(rect.x + i * (chipWidth + gap), rect.y, chipWidth, rect.height);
                string label = i == 0 ? "TODOS" : stage.ToLabel().ToUpperInvariant();
                if (stage == PartStage.Competicao && chip.width < 104f) label = "COMPET.";
                if (Ui.Button(chip, label, stage == stageFilter ? ButtonKind.Selected : ButtonKind.Quiet, true, chip.width < 90f ? 10 : 12))
                {
                    stageFilter = stage;
                    partsScroll = 0f;
                    kitsScroll = 0f;
                    infoPinned = null;
                }

                if (i > 0) Ui.Box(new Rect(chip.x + 8f, chip.yMax - 5f, chip.width - 16f, 2f), StageColor(stage));
            }

            var kitsRect = new Rect(rect.xMax - kitsWidth, rect.y, kitsWidth, rect.height);
            if (Ui.Button(kitsRect, kitsOpen ? "VOLTAR ÀS PEÇAS" : "KITS DE ESTÁGIO", kitsOpen ? ButtonKind.Selected : ButtonKind.Normal, true,
                    kitsWidth < 170f ? 11 : 12, UiIcon.Wrench))
            {
                kitsOpen = !kitsOpen;
                specialOpen = false;
                infoPinned = null;
                kitsScroll = 0f;
            }
        }

        private const float KitHeadHeight = 64f;
        private const float KitItemHeight = 36f;
        private const float KitBuyHeight = 58f;

        private bool KitShown(KitStatus kit)
        {
            return stageFilter == PartStage.Original || kit.kit.stage == stageFilter;
        }

        private float KitDescriptionHeight(KitStatus kit, float width)
        {
            return Ui.TextHeight(kit.kit.description, 13, width - 32f, false) + 12f;
        }

        /// <summary>
        /// Os kits de estágio: cada um mostra quanto do conjunto o carro já tem e quanto custa o que falta;
        /// aberto, mostra item a item, com compra peça por peça ou tudo de uma vez. A regra é do TuningManager.
        /// </summary>
        private void DrawKits(Rect view)
        {
            if (kits == null) kits = workshop.GetKits();
            float width = view.width - 12f;
            const string intro = "O conjunto que anda junto: o que o carro já tem, o que falta e quanto custa. " +
                                 "Compre peça por peça ou tudo de uma vez.";
            float introHeight = Ui.TextHeight(intro, 13, width, false) + 10f;

            float content = introHeight + 40f; // a linha de "nenhum kit", se for o caso
            for (int i = 0; i < kits.Count; i++)
            {
                if (!KitShown(kits[i])) continue;
                content += KitHeadHeight + 8f;
                if (kitExpanded == kits[i].kit.id)
                    content += KitDescriptionHeight(kits[i], width) + kits[i].items.Count * KitItemHeight + KitBuyHeight + 8f;
            }

            Ui.BeginScroll(view, ref kitsScroll, content);
            float y = 0f;
            Ui.Label(new Rect(0f, y, width, introHeight), intro, 13, UiTheme.TextDim, TextAnchor.UpperLeft, false);
            y += introHeight;
            bool any = false;
            for (int i = 0; i < kits.Count && kits != null; i++)
            {
                KitStatus kit = kits[i];
                if (!KitShown(kit)) continue;
                any = true;
                bool open = kitExpanded == kit.kit.id;
                var head = new Rect(0f, y, width, KitHeadHeight);
                Ui.Box(head, open ? UiTheme.PanelLight : UiTheme.Panel);
                Ui.Box(new Rect(head.x, head.y, 5f, head.height), kit.Complete ? UiTheme.Green : StageColor(kit.kit.stage));
                DrawStageBadge(new Rect(head.x + 16f, head.y + (head.height - 24f) * 0.5f, StageBadgeWidth, 24f), kit.kit.stage);
                const float buttonWidth = 150f;
                float tx = head.x + 16f + StageBadgeWidth + 14f;
                float tw = head.xMax - tx - buttonWidth - 24f;
                Ui.LabelLine(new Rect(tx, head.y + 8f, tw, 24f), kit.kit.name, 16, UiTheme.Text);
                string summary = kit.Complete
                    ? "Completo: o carro tem as " + kit.applicableCount + " peças"
                    : "Tem " + kit.haveCount + " de " + kit.applicableCount + " · faltam " + kit.missingCount +
                      (kit.missingPrice > 0 ? " · " + Money(kit.missingPrice) : (workshop.IsSandbox ? "" : " (guardadas)"));
                Ui.LabelLine(new Rect(tx, head.y + 34f, tw, 20f), summary, 13, kit.Complete ? UiTheme.Green : UiTheme.TextDim);
                if (Ui.Button(new Rect(head.xMax - 12f - buttonWidth, head.y + 11f, buttonWidth, 42f), open ? "FECHAR" : "VER PEÇAS",
                        open ? ButtonKind.Selected : ButtonKind.Quiet, true, 13))
                    kitExpanded = open ? null : kit.kit.id;
                y += KitHeadHeight;
                if (!open)
                {
                    y += 8f;
                    continue;
                }

                float descHeight = KitDescriptionHeight(kit, width);
                Ui.Box(new Rect(0f, y, width, descHeight + kit.items.Count * KitItemHeight + KitBuyHeight), UiTheme.PanelDark);
                Ui.Label(new Rect(16f, y + 6f, width - 32f, descHeight - 6f), kit.kit.description, 13, UiTheme.TextDim, TextAnchor.UpperLeft, false);
                y += descHeight;
                for (int j = 0; j < kit.items.Count; j++)
                {
                    DrawKitItem(new Rect(0f, y, width, KitItemHeight), kit.items[j]);
                    y += KitItemHeight;
                    if (kits == null) break; // uma compra refez a lista
                }

                if (kits == null) break;
                DrawKitBuyAll(new Rect(0f, y, width, KitBuyHeight), kit);
                y += KitBuyHeight + 8f;
            }

            if (!any)
                Ui.Label(new Rect(12f, y, width - 24f, 30f), "Nenhum kit " + stageFilter.ToLabel() + ".", 14, UiTheme.TextDim,
                    TextAnchor.MiddleLeft, false);
            Ui.EndScroll();
        }

        /// <summary>Uma linha do kit: componente, peça, situação e o botão de comprar só ela.</summary>
        private void DrawKitItem(Rect rect, KitItemStatus item)
        {
            const float actionWidth = 120f;
            float x = rect.x + 16f;
            float inner = rect.width - 32f - actionWidth - 8f;
            float slotWidth = inner * 0.24f, nameWidth = inner * 0.40f, stateWidth = inner - slotWidth - nameWidth;
            Ui.Box(new Rect(x, rect.yMax - 1f, rect.width - 32f, 1f), UiTheme.Line);
            Ui.LabelLine(new Rect(x, rect.y, slotWidth - 8f, rect.height), item.slot.ToLabel(), 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            bool dim = item.state == KitItemState.NotForThisCar;
            Ui.LabelLine(new Rect(x + slotWidth, rect.y, nameWidth - 8f, rect.height), item.part.DisplayNameFor(build.car), 13,
                dim ? UiTheme.TextFaint : UiTheme.Text);

            string state;
            Color color;
            switch (item.state)
            {
                case KitItemState.Installed:
                    state = "No carro";
                    color = UiTheme.Green;
                    break;
                case KitItemState.Better:
                    state = "Já tem: " + item.installed.DisplayNameFor(build.car);
                    color = UiTheme.Green;
                    break;
                case KitItemState.Stored:
                    state = item.blockedReason ?? "Guardada: montar é de graça";
                    color = item.blockedReason != null ? UiTheme.Orange : UiTheme.Blue;
                    break;
                case KitItemState.NotForThisCar:
                    state = "Não serve neste carro";
                    color = UiTheme.TextFaint;
                    break;
                default:
                    state = item.blockedReason ?? (item.price > 0 ? Money(item.price) : (workshop.IsSandbox ? "Livre" : "Original"));
                    color = item.blockedReason != null ? UiTheme.Orange : (item.price <= workshop.Money ? UiTheme.Yellow : UiTheme.Red);
                    break;
            }

            Ui.LabelLine(new Rect(x + slotWidth + nameWidth, rect.y, stateWidth - 8f, rect.height), state, 12, color, TextAnchor.MiddleLeft, false);
            if (!item.Pending) return;
            bool can = item.blockedReason == null && item.price <= workshop.Money;
            if (Ui.Button(new Rect(rect.xMax - 16f - actionWidth, rect.y + 4f, actionWidth, rect.height - 8f),
                    item.state == KitItemState.Stored || item.price <= 0 ? "MONTAR" : "COMPRAR", ButtonKind.Quiet, can, 12))
                Install(item.part);
        }

        /// <summary>O botão de comprar e montar tudo o que falta do kit (ou o motivo de não dar).</summary>
        private void DrawKitBuyAll(Rect rect, KitStatus kit)
        {
            float x = rect.x + 16f;
            if (kit.Complete)
            {
                Ui.Label(new Rect(x, rect.y, rect.width - 32f, rect.height), "O carro já tem o kit inteiro.", 14, UiTheme.Green);
                return;
            }

            const float buttonWidth = 300f;
            var button = new Rect(rect.xMax - 16f - buttonWidth, rect.y + 8f, buttonWidth, rect.height - 16f);
            string label = kit.missingPrice > 0 ? "COMPRAR O QUE FALTA · " + Money(kit.missingPrice) : "MONTAR O QUE FALTA";
            if (!kit.canBuyAll)
                Ui.Label(new Rect(x, rect.y, button.x - x - 12f, rect.height), kit.buyAllBlockedReason, 13, UiTheme.Orange, TextAnchor.MiddleLeft, false);
            if (Ui.Button(button, label, ButtonKind.Primary, kit.canBuyAll, 14))
            {
                StageKit chosen = kit.kit;
                int price = kit.missingPrice;
                App.Confirm("Kit " + chosen.name + "?",
                    "Monta as " + kit.missingCount + " peças que faltam" + (price > 0 ? " por " + Money(price) : "") +
                    ". As peças que saem ficam guardadas para este carro.", price > 0 ? "COMPRAR" : "MONTAR",
                    () => BuyKit(chosen));
            }
        }

        private void BuyKit(StageKit kit)
        {
            string reason;
            if (workshop.BuyKit(kit, out reason)) App.Toast("Kit " + kit.name + " montado.", UiTheme.Green);
            else App.Toast(reason, UiTheme.Red);
        }

        /// <param name="widthBase">Pneu do catálogo cuja largura o seletor desta linha escolhe (null = sem seletor).</param>
        private void DrawOffer(Rect rect, PartOffer offer, PartData widthBase = null)
        {
            PartData part = offer.part;
            const float actionWidth = 150f;
            const float priceWidth = 132f;
            float tireWidth = widthBase != null ? 150f : 0f;
            PartStage stage = part.Stage;
            float badgeWidth = stage != PartStage.Original ? StageBadgeWidth + 8f : 0f;
            float rightWidth = 12f + actionWidth + 8f + (offer.installed ? 0f : priceWidth) + (widthBase != null ? tireWidth + 8f : 0f) +
                               badgeWidth;

            string name = part.DisplayNameFor(build.car) + (part.isBillet ? "  · BILLET" : "");
            string description = part.IsSpecialOrder ? SpecialOrders.Summary(part, build.car) : part.description;
            ShopNote note = workshop.GetShopNote(part);
            string needs = PartStages.Needs(part);
            if (stage != PartStage.Original) description += "\n\nEstágio: " + stage.ToLabel() + ".";
            if (note != null) description += (stage != PartStage.Original ? " " : "\n\n") + "Neste carro: " + note.text + ".";
            if (needs != null) description += "\n\nPrecisa de: " + needs;
            string status;
            Color statusColor;
            if (offer.installed)
            {
                status = "Montada · condição " + Mathf.RoundToInt(build.GetCondition(part.slot) * 100f) + "%" +
                         (note != null ? " · " + note.text : "");
                statusColor = note != null && note.shortfall ? UiTheme.Orange : UiTheme.Green;
            }
            else if (offer.canInstall)
            {
                status = DeltaText(GetPreview(part));
                statusColor = UiTheme.Yellow;
                if (note != null)
                {
                    status += " · " + note.text;
                    if (note.shortfall) statusColor = UiTheme.Orange;
                }
            }
            else
            {
                status = offer.blockedReason;
                statusColor = UiTheme.Orange;
            }

            RowText(rect, "peca:" + part.id, offer.installed ? UiTheme.PanelLight : UiTheme.Panel,
                offer.installed ? UiTheme.Green : (offer.stored ? UiTheme.Blue : UiTheme.Line), name,
                offer.canInstall || offer.installed ? UiTheme.Text : UiTheme.TextFaint, status, statusColor, description, rightWidth);

            // ---- lado direito: selo, largura do pneu, preço e ação
            float buttonY = rect.y + (rect.height - 42f) * 0.5f;
            float actionX = rect.xMax - 12f - actionWidth;
            float cursor = actionX - 8f;
            if (!offer.installed) cursor -= priceWidth;
            if (widthBase != null) DrawTireWidth(new Rect(cursor - (offer.installed ? 0f : 8f) - tireWidth, rect.y + 22f, tireWidth, 32f), widthBase, part);
            if (stage != PartStage.Original)
            {
                float badgeX = cursor - (offer.installed ? 0f : 8f) - (widthBase != null ? tireWidth + 8f : 0f) - StageBadgeWidth;
                DrawStageBadge(new Rect(badgeX, rect.y + (rect.height - 24f) * 0.5f, StageBadgeWidth, 24f), stage);
            }
            if (offer.installed)
            {
                Ui.Icon(new Rect(actionX + 8f, buttonY + 10f, 22f, 22f), UiIcon.Check, UiTheme.Green);
                Ui.Label(new Rect(actionX + 36f, buttonY, actionWidth - 36f, 42f), "NO CARRO", 15, UiTheme.Green);
                return;
            }

            bool affordable = offer.price <= workshop.Money;
            string priceText = offer.stored
                ? "Guardada · " + Mathf.RoundToInt(offer.storedCondition * 100f) + "%"
                : (offer.price > 0 ? Money(offer.price) : (workshop.IsSandbox ? "Livre" : "Original"));
            bool showReason = offer.canInstall && !affordable;
            Ui.Label(new Rect(cursor, showReason ? rect.y + 8f : buttonY, priceWidth - 6f, showReason ? 24f : 42f), priceText, offer.stored ? 13 : 16,
                offer.stored ? UiTheme.Blue : (affordable ? UiTheme.Green : UiTheme.Red), TextAnchor.MiddleRight);
            if (showReason)
                Ui.Label(new Rect(cursor, rect.y + 31f, priceWidth - 6f, 18f), offer.blockedReason, 12, UiTheme.Red, TextAnchor.MiddleRight, false);

            string action = offer.stored || offer.price <= 0 ? "MONTAR" : "COMPRAR";
            int saleValue = offer.stored ? workshop.GetStoredSaleValue(part) : 0;
            float sellWidth = saleValue > 0 ? 50f : 0f;
            if (Ui.Button(new Rect(actionX + sellWidth, buttonY, actionWidth - sellWidth, 42f), action, ButtonKind.Primary,
                    offer.canInstall && affordable, 15))
                Install(part);

            if (saleValue > 0 && Ui.Button(new Rect(actionX, buttonY, 44f, 42f), "", ButtonKind.Quiet, true, 13, icon: UiIcon.Cash))
            {
                PartData chosen = part;
                App.Confirm("Vender " + part.displayName + "?", "A peça guardada vale " + Money(saleValue) + " usada.", "VENDER",
                    () => SellStored(chosen), ButtonKind.Danger);
            }
        }

        /// <summary>
        /// Seletor "‹ 225 mm ›" da largura do pneu: da original do carro até a maior que cabe na caixa de
        /// roda (no slick, até 10 polegadas em qualquer carro).
        /// </summary>
        private void DrawTireWidth(Rect rect, PartData basePart, PartData shown)
        {
            Ui.Label(new Rect(rect.x, rect.y - 20f, rect.width, 18f), "LARGURA", 11, UiTheme.TextDim, TextAnchor.MiddleCenter);
            List<float> widths = workshop.GetTireWidths(basePart);
            float current = TireSizes.Nearest(build.car, workshop.GetTireWidth(shown), basePart);
            int index = Mathf.Max(0, widths.IndexOf(current));
            int step = Ui.Stepper(rect, TireSizes.Label(current, basePart), widths.Count > 1, 14);
            if (step == 0) return;
            index = Mathf.Clamp(index + step, 0, widths.Count - 1);
            tireWidthChoice[basePart] = widths[index];
        }

        // ------------------------------------------------------------ painel técnico

        private const float FactHeight = 40f;
        private const float GaugeHeight = 26f;
        private const float NoteHeight = 20f;

        private static int FactColumns(float width)
        {
            return width >= 700f ? 4 : 3;
        }

        private float DashboardHeight(PartInsightPanel panel, float width)
        {
            int columns = FactColumns(width);
            int factRows = (panel.facts.Count + columns - 1) / columns;
            if (!sheetOpen) return 44f;
            return 44f + factRows * FactHeight + panel.gauges.Count * GaugeHeight + panel.notes.Count * NoteHeight + 10f;
        }

        /// <summary>
        /// A ficha técnica da peça montada na categoria: medidas, números e quanto o carro está usando
        /// dela (barras: verde folgado, amarelo perto do limite, vermelho passou).
        /// </summary>
        private void DrawDashboard(Rect rect, PartInsightPanel panel)
        {
            Ui.Box(rect, UiTheme.PanelDark);
            Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height), UiTheme.Blue);
            float x = rect.x + 18f;
            float width = rect.width - 30f;
            float y = rect.y + 8f;

            PartData part = panel.part;
            string name = part != null ? part.DisplayNameFor(build.car) : (slot == PartSlot.Turbina ? "Aspirado (sem turbina)" : "Nada montado");
            string tags = (part != null && part.isBillet ? "  · BILLET" : "") + (part != null && part.IsSpecialOrder ? "  · SOB MEDIDA" : "");
            // A ficha abre e fecha: fechada sobra a lista inteira para as peças.
            const float toggleWidth = 122f;
            float headWidth = width - toggleWidth - 8f;
            Ui.Label(new Rect(x, y + 2f, headWidth * 0.68f, 24f), "NO CARRO · " + name + tags, 15, UiTheme.Blue);
            if (part != null)
                Ui.Label(new Rect(x + headWidth * 0.68f, y + 2f, headWidth * 0.32f, 24f), "condição " + Mathf.RoundToInt(panel.condition * 100f) + "%",
                    13, UiTheme.Health(panel.condition), TextAnchor.MiddleRight);
            if (Ui.Button(new Rect(rect.xMax - 8f - toggleWidth, rect.y + 5f, toggleWidth, 34f), sheetOpen ? "FECHAR" : "FICHA",
                    sheetOpen ? ButtonKind.Selected : ButtonKind.Quiet, true, 13, UiIcon.Info))
                sheetOpen = !sheetOpen;
            if (!sheetOpen) return;
            y += 36f;

            // ---- a ficha: rótulo pequeno em cima, valor embaixo
            int columns = FactColumns(rect.width);
            float columnWidth = width / columns;
            for (int i = 0; i < panel.facts.Count; i++)
            {
                InsightFact fact = panel.facts[i];
                float fx = x + (i % columns) * columnWidth;
                float fy = y + (i / columns) * FactHeight;
                Ui.Label(new Rect(fx, fy, columnWidth - 8f, 16f), fact.label.ToUpperInvariant(), 10, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                Ui.Label(new Rect(fx, fy + 15f, columnWidth - 8f, 22f), fact.value, fact.value.Length > 24 ? 12 : 14, UiTheme.Text);
            }

            y += ((panel.facts.Count + columns - 1) / columns) * FactHeight;

            // ---- quanto o carro usa da peça
            float labelWidth = Mathf.Min(200f, width * 0.28f);
            float valueWidth = Mathf.Min(260f, width * 0.36f);
            for (int i = 0; i < panel.gauges.Count; i++)
            {
                InsightGauge gauge = panel.gauges[i];
                Color color = gauge.usage >= 1f ? UiTheme.Red : (gauge.usage >= 0.85f ? UiTheme.Yellow : UiTheme.Green);
                Ui.Label(new Rect(x, y, labelWidth, GaugeHeight - 4f), gauge.label, 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                var bar = new Rect(x + labelWidth, y + 8f, width - labelWidth - valueWidth - 12f, 8f);
                Ui.Bar(bar, gauge.usage, color);
                Ui.Label(new Rect(bar.xMax + 8f, y, valueWidth, GaugeHeight - 4f),
                    gauge.value + " · " + Mathf.RoundToInt(gauge.usage * 100f) + "%", 12, color, TextAnchor.MiddleRight);
                y += GaugeHeight;
            }

            // ---- o que o mecânico diz da montagem
            for (int i = 0; i < panel.notes.Count; i++)
            {
                Ui.Label(new Rect(x, y, width, NoteHeight), panel.notes[i], 11, UiTheme.Orange, TextAnchor.MiddleLeft, false);
                y += NoteHeight;
            }
        }

        // ------------------------------------------------------------ sob medida

        /// <summary>A última linha da categoria: a encomenda sob medida.</summary>
        private void DrawSpecialOrderRow(Rect rect)
        {
            bool billet = SpecialOrders.AllowsBillet(slot);
            PartData basePart = workshop.GetSpecialOrderBase(slot, false);
            int price = workshop.GetSpecialOrderPrice(slot, false);
            string info = slot == PartSlot.Alivio
                ? "Você escolhe painel por painel o que sai do carro (interior, capô, vidros, portas, teto, para-lamas, " +
                  "porta-malas). Sai na hora. Cada painel custa 40% a mais que no estágio 3."
                : "Você define as medidas para o seu motor e a oficina simula a montagem antes de fazer. " +
                  (billet ? "Forjada ou billet. " : "") + "Sai na hora. Custa 40% a mais que a peça anterior (" +
                  (basePart != null ? basePart.displayName : "") + (billet ? " ou a billet" : "") + ").";
            RowText(rect, "sobmedida", UiTheme.Panel, UiTheme.Yellow, "SOB MEDIDA · " + slot.ToLabel().ToUpperInvariant(), UiTheme.Yellow,
                workshop.IsSandbox ? "Livre" : (slot == PartSlot.Alivio ? "até " : "a partir de ") + Money(price),
                price <= workshop.Money ? UiTheme.Green : UiTheme.Red, info, 12f + 190f);
            if (Ui.Button(new Rect(rect.xMax - 12f - 190f, rect.y + (rect.height - 42f) * 0.5f, 190f, 42f), "CONFIGURAR", ButtonKind.Primary, true, 15,
                    icon: UiIcon.Sliders))
                OpenSpecialOrder();
        }

        private void OpenSpecialOrder()
        {
            specialOpen = true;
            specialBillet = false;
            specialValues = SpecialOrders.Defaults(slot);
            // Já tem uma sob medida montada? Começa pelas medidas dela.
            PartData current = build.GetPart(slot);
            if (current != null && current.IsSpecialOrder && !current.specialOrder.legacy)
            {
                specialBillet = current.specialOrder.Billet;
                specialValues = (float[])current.specialOrder.values.Clone();
            }
        }

        /// <summary>
        /// A encomenda: material, medidas e, ao lado, a simulação da montagem com as outras peças do motor.
        /// Se a peça não cabe (o pistão bate no cabeçote, a biela é curta para o curso...), não dá para encomendar.
        /// </summary>
        private void DrawSpecialOrder(Rect rect)
        {
            PartData custom = workshop.GetSpecialOrder(slot, specialBillet, specialValues);
            if (custom == null)
            {
                specialOpen = false;
                return;
            }

            Ui.Box(rect, UiTheme.Panel);
            Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height), UiTheme.Yellow);
            float x = rect.x + 18f;
            float innerWidth = rect.width - 36f;
            float y = rect.y + 10f;
            PartData basePart = custom.BasePart;
            Ui.Label(new Rect(x, y, innerWidth, 26f), "SOB MEDIDA · " + slot.ToLabel().ToUpperInvariant(), 17, UiTheme.Yellow);
            y += 26f;
            Ui.Label(new Rect(x, y, innerWidth, 20f),
                "A peça é feita com as suas medidas e sai na hora. Custa 40% a mais que a anterior da lista (" +
                basePart.displayName + ").", 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 28f;

            float leftWidth = Mathf.Floor(innerWidth * 0.52f);
            var right = new Rect(x + leftWidth + 14f, y, innerWidth - leftWidth - 14f, rect.yMax - 70f - y);

            // ---- material
            if (SpecialOrders.AllowsBillet(slot))
            {
                Ui.Label(new Rect(x, y, leftWidth, 18f), "MATERIAL", 11, UiTheme.TextDim);
                y += 20f;
                float half = (leftWidth - 8f) * 0.5f;
                for (int m = 0; m < 2; m++)
                {
                    bool billet = m == 1;
                    int materialPrice = workshop.GetSpecialOrderPrice(slot, billet);
                    string text = (billet ? "BILLET" : MaterialName(slot)) + (workshop.IsSandbox ? "" : " · " + Money(materialPrice));
                    if (Ui.Button(new Rect(x + m * (half + 8f), y, half, 38f), text,
                            specialBillet == billet ? ButtonKind.Selected : ButtonKind.Quiet, true, 13))
                        specialBillet = billet;
                }

                y += 42f;
                Ui.Label(new Rect(x, y, leftWidth, 18f), "Billet: só na Turbo A e no No Prep.", 11,
                    specialBillet ? UiTheme.Orange : UiTheme.TextFaint, TextAnchor.MiddleLeft, false);
                y += 24f;
            }

            // ---- as medidas (em duas colunas quando são muitas, como na turbina)
            SpecialOrderMeasure[] measures = SpecialOrders.Measures(slot);
            int columns = measures.Length > 4 ? 2 : 1;
            float columnWidth = (leftWidth - (columns - 1) * 12f) / columns;
            float stepperWidth = Mathf.Min(300f, columnWidth);
            float top = y;
            for (int i = 0; i < measures.Length; i++)
            {
                SpecialOrderMeasure measure = measures[i];
                float mx = x + (i % columns) * (columnWidth + 12f);
                float my = top + (i / columns) * 65f;
                Ui.Label(new Rect(mx, my, columnWidth, 18f), measure.label.ToUpperInvariant(), 11, UiTheme.TextDim);
                int step = Ui.Stepper(new Rect(mx, my + 19f, stepperWidth, 38f),
                    SpecialOrders.ValueText(slot, build.car, i, specialValues[i]), true, columns > 1 ? 13 : 14);
                if (step != 0) specialValues[i] = measure.Snap(specialValues[i] + step * measure.step);
            }

            y = top + (measures.Length + columns - 1) / columns * 65f;

            custom = workshop.GetSpecialOrder(slot, specialBillet, specialValues);
            string reason;
            bool fits = workshop.CanFit(custom, out reason);
            bool installed = build.GetPart(slot) == custom;
            DrawSimulation(right, custom, fits, installed, reason);

            // ---- encomendar
            bool stored = profile != null && profile.FindStored(build.instanceId, custom) != null;
            int price = stored || workshop.IsSandbox ? 0 : custom.GetPrice(build.car);
            bool affordable = price <= workshop.Money;
            float by = rect.yMax - 58f;
            if (Ui.Button(new Rect(x, by, 160f, 46f), "VOLTAR", ButtonKind.Quiet, true, 15, icon: UiIcon.Back))
                specialOpen = false;

            string action = installed ? "É A QUE ESTÁ NO CARRO"
                : !fits ? "NÃO DÁ PARA FAZER"
                : stored ? "MONTAR A GUARDADA"
                : "ENCOMENDAR" + (price > 0 ? " · " + Money(price) : "");
            if (Ui.Button(new Rect(rect.xMax - 18f - 340f, by, 340f, 46f), action, ButtonKind.Primary,
                    fits && !installed && affordable, 15))
            {
                if (workshop.BuyOrInstall(custom, out reason))
                {
                    App.Toast(custom.DisplayNameFor(build.car) + (stored ? ": montada." : ": encomendada e montada."), UiTheme.Green);
                    specialOpen = false;
                    offers = null;
                }
                else App.Toast(reason, UiTheme.Red);
            }

            if (fits && !installed && !stored && !affordable)
                Ui.Label(new Rect(rect.xMax - 18f - 340f, by - 22f, 340f, 20f),
                    "Faltam " + Money(price - workshop.Money) + ".", 12, UiTheme.Red, TextAnchor.MiddleRight);
        }

        private static string MaterialName(PartSlot partSlot)
        {
            switch (partSlot)
            {
                case PartSlot.Bloco: return "FUNDIDO";
                case PartSlot.Cabecote: return "CNC";
                default: return "FORJADO";
            }
        }

        /// <summary>A simulação: a montagem do motor com a peça nova, os problemas e o que muda no carro.</summary>
        private void DrawSimulation(Rect rect, PartData custom, bool fits, bool installed, string reason)
        {
            Ui.Box(rect, UiTheme.PanelDark);
            float x = rect.x + 12f;
            float width = rect.width - 24f;
            float y = rect.y + 8f;
            Ui.Label(new Rect(x, y, width, 18f), "SIMULAÇÃO DA MONTAGEM", 11, UiTheme.TextDim);
            y += 20f;
            Ui.Label(new Rect(x, y, width, 24f), fits ? "VIÁVEL: fecha com as outras peças" : "NÃO DÁ PARA FAZER", 15,
                fits ? UiTheme.Green : UiTheme.Red);
            y += 26f;
            if (!fits && !string.IsNullOrEmpty(reason))
            {
                float height = Ui.TextHeight(reason, 12, width, false);
                Ui.Label(new Rect(x, y, width, height), reason, 12, UiTheme.Orange, TextAnchor.UpperLeft, false);
                y += height + 6f;
            }

            EngineAssembly now = workshop.Assembly;
            EngineAssembly sim = workshop.SimulateSpecialOrder(custom);
            const float line = 21f;
            switch (slot)
            {
                case PartSlot.Pistoes:
                case PartSlot.Bielas:
                case PartSlot.Virabrequim:
                case PartSlot.Bloco:
                    SimStat(x, ref y, width, "Diâmetro × curso", Num(sim.boreMm, 1) + " × " + Num(sim.strokeMm, 1) + " mm",
                        Num(now.boreMm, 1) + " × " + Num(now.strokeMm, 1) + " mm");
                    SimStat(x, ref y, width, "Biela · R/S", Num(sim.rodMm, 1) + " mm · " + Num(sim.rodRatio, 2),
                        Num(now.rodMm, 1) + " mm · " + Num(now.rodRatio, 2));
                    SimStat(x, ref y, width, "Pistão × face do bloco", PartInsight.ClearanceText(sim.pistonClearanceMm),
                        PartInsight.ClearanceText(now.pistonClearanceMm));
                    SimStat(x, ref y, width, "Taxa de compressão", Num(sim.compressionRatio, 1) + ":1", Num(now.compressionRatio, 1) + ":1");
                    SimStat(x, ref y, width, "Cilindrada", Num(sim.displacementCc / 1000f, 2) + " L", Num(now.displacementCc / 1000f, 2) + " L");
                    if (slot == PartSlot.Bloco)
                        SimStat(x, ref y, width, "Sobremedida / curso máx.", "+" + Num(sim.maxBoreOversizeMm, 1) + " mm / +" +
                                                                            Whole(sim.maxStrokeGain * 100f) + "%", null);
                    break;
                case PartSlot.Cabecote:
                    SimStat(x, ref y, width, "Válvula de admissão", Num(sim.intakeValveMm, 1) + " mm (máx. " + Num(sim.maxIntakeValveMm, 1) + ")",
                        Num(now.intakeValveMm, 1) + " mm (máx. " + Num(now.maxIntakeValveMm, 1) + ")");
                    SimStat(x, ref y, width, "Fluxo", Signed((custom.airflowMult - 1f) * 100f, 1, "%"), null);
                    break;
                case PartSlot.Comando:
                    SimStat(x, ref y, width, "Levante × molas", Num(sim.camLiftMm, 1) + " de " + Num(sim.springMaxLiftMm, 1) + " mm",
                        Num(now.camLiftMm, 1) + " de " + Num(now.springMaxLiftMm, 1) + " mm");
                    SimStat(x, ref y, width, "Fluxo", Signed((custom.airflowMult - 1f) * 100f, 1, "%"), null);
                    SimStat(x, ref y, width, "Faixa de potência", (custom.powerbandShiftRpm >= 0f ? "+" : "−") +
                                                                  Whole(Mathf.Abs(custom.powerbandShiftRpm)) + " rpm", null);
                    SimStat(x, ref y, width, "Perde em baixa", Whole(custom.lowEndTorqueLoss * 100f) + "%", null);
                    break;
                case PartSlot.Turbina:
                {
                    float compressor = SpecialOrders.TurboSideCv(custom, true);
                    float turbine = SpecialOrders.TurboSideCv(custom, false);
                    SimStat(x, ref y, width, "Compressor sopra", Whole(compressor) + " cv", null);
                    SimStat(x, ref y, width, "Turbina dá conta de", Whole(turbine) + " cv", null);
                    SimStat(x, ref y, width, "Vazão (a menor)", Whole(custom.turboFlowCapacityCv) + " cv" +
                                                               (turbine < compressor - 1f ? " · o lado quente segura" : ""), null);
                    SimStat(x, ref y, width, "Rotor turbina / compressor",
                        Whole(custom.turboTurbineWheelMm / Mathf.Max(1f, custom.turboCompressorWheelMm) * 100f) + "% (" +
                        Whole(SpecialOrders.TurboMinTurbineOfCompressor * 100f) + " a " + Whole(SpecialOrders.TurboMaxTurbineOfCompressor * 100f) + "%)",
                        null);
                    SimStat(x, ref y, width, "Pressão máxima", Num(custom.turboMaxBoostBar, 2) + " bar", null);
                    SimStat(x, ref y, width, "Enche em", Num(custom.turboSpoolTimeSec, 2) + " s", null);
                    break;
                }
                case PartSlot.Bicos:
                    SimStat(x, ref y, width, "Vazão neste motor", Whole(custom.InjectorFlowCv(build.car.engine)) + " cv na gasolina", null);
                    break;
                case PartSlot.Alivio:
                {
                    CarBuild after = build.Clone();
                    after.Install(custom);
                    RaceCategory category = CategoryRules.Classify(build);
                    float minKg = CategoryRules.MinWeightKg(build, category);
                    SimStat(x, ref y, width, "Peso sem piloto", Whole(after.WeightKg) + " kg", Whole(build.WeightKg) + " kg");
                    SimStat(x, ref y, width, "Sai do carro", Num(-custom.curbWeightDeltaFraction * 100f, 1) + "% · " +
                                                             Whole(custom.weightFrontShare * 100f) + "% da frente", null);
                    SimStat(x, ref y, width, "Mínimo da " + category, minKg > 0f ? Whole(minKg) + " kg" : "Sem mínimo", null);
                    if (minKg > 0f && after.WeightKg < minKg - 0.5f)
                    {
                        const string below = "Abaixo do mínimo: nas pistas oficiais precisa de lastro.";
                        Ui.Label(new Rect(x, y, width, 20f), below, 12, UiTheme.Orange, TextAnchor.MiddleLeft, false);
                        y += 21f;
                    }
                    break;
                }
            }

            for (int i = 0; i < sim.warnings.Count; i++)
            {
                float height = Ui.TextHeight(sim.warnings[i].text, 11, width, false);
                Ui.Label(new Rect(x, y, width, height), sim.warnings[i].text, 11, UiTheme.Yellow, TextAnchor.UpperLeft, false);
                y += height + 2f;
            }

            // ---- o que muda no carro (só se dá para fazer)
            if (fits && !installed && y + 2f * line < rect.yMax)
            {
                BuildComparison preview = GetPreview(custom);
                y = Mathf.Max(y + 4f, rect.yMax - 2f * line - 8f);
                if (preview == null)
                    y += 21f;
                else if (slot == PartSlot.Alivio)
                    SimStat(x, ref y, width, "Com o piloto", Whole(preview.after.spec.massKg) + " kg", Whole(preview.before.spec.massKg) + " kg");
                else
                    SimStat(x, ref y, width, "Giro seguro", Whole(preview.after.spec.safeRpm) + " rpm", Whole(preview.before.spec.safeRpm) + " rpm");
                Ui.Label(new Rect(x, y, width, line), DeltaText(preview), 12, UiTheme.Yellow, TextAnchor.MiddleLeft, false);
            }
        }

        /// <summary>"Rótulo ..... novo (era: atual)"; o "era" só aparece quando muda.</summary>
        private void SimStat(float x, ref float y, float width, string label, string value, string before)
        {
            bool changed = before != null && before != value;
            float labelWidth = width * 0.34f;
            Ui.Label(new Rect(x, y, labelWidth, 20f), label, 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            Ui.Label(new Rect(x + labelWidth, y, width - labelWidth, 20f), value + (changed ? "  (antes " + before + ")" : ""), 12,
                changed ? UiTheme.Yellow : UiTheme.Text, TextAnchor.MiddleRight);
            y += 21f;
        }

        private static string Whole(float value)
        {
            return Mathf.RoundToInt(value).ToString();
        }

        private void DrawRemoveTurbo(Rect rect)
        {
            if (removeTurboPreview == null) removeTurboPreview = new Deferred<BuildComparison>(workshop.PreviewRemoveTurboWork);
            RowText(rect, "semturbo", UiTheme.Panel, UiTheme.Line, "Aspirado (sem turbina)", UiTheme.Text, DeltaText(Resolve(removeTurboPreview)),
                UiTheme.Yellow, "Tira a turbina e volta o motor para aspirado. Abre as categorias DA/TA; a turbina fica guardada.",
                12f + 190f);

            if (Ui.Button(new Rect(rect.xMax - 12f - 190f, rect.y + (rect.height - 42f) * 0.5f, 190f, 42f), "TIRAR A TURBINA", ButtonKind.Normal, true, 14))
            {
                string reason;
                if (workshop.RemoveTurbo(out reason)) App.Toast("Turbina desmontada: o carro voltou a ser aspirado.", UiTheme.Text);
                else App.Toast(reason, UiTheme.Red);
            }
        }

        private void DrawRemoveParachute(Rect rect)
        {
            RowText(rect, "semparaquedas", UiTheme.Panel, UiTheme.Line, "Sem paraquedas", UiTheme.Text, "Tira o paraquedas e guarda", UiTheme.TextDim,
                "Tira o paraquedas e guarda. Carro rápido sem paraquedas não para na área de escape e perde a puxada em pista oficial.",
                12f + 190f);

            if (Ui.Button(new Rect(rect.xMax - 12f - 190f, rect.y + (rect.height - 42f) * 0.5f, 190f, 42f), "TIRAR O PARAQUEDAS", ButtonKind.Normal, true, 13))
            {
                string reason;
                if (workshop.RemoveParachute(out reason))
                {
                    offers = null;
                    App.Toast("Paraquedas desmontado e guardado.", UiTheme.Text);
                }
                else App.Toast(reason, UiTheme.Red);
            }
        }

        private BuildComparison GetPreview(PartData part)
        {
            Deferred<BuildComparison> preview;
            if (!partPreviews.TryGetValue(part, out preview))
            {
                preview = new Deferred<BuildComparison>(() => workshop.PreviewWork(part));
                partPreviews[part] = preview;
            }

            return Resolve(preview);
        }

        /// <summary>"+35 cv · +4,2 kgfm · −0,412 s · risco +2%"; "calculando..." enquanto a prévia não chega.</summary>
        private static string DeltaText(BuildComparison comparison)
        {
            if (comparison == null) return "calculando...";
            string text = Signed(comparison.PowerDeltaCv, 0, " cv") + " · " + Signed(comparison.TorqueDeltaKgfm, 1, " kgfm");
            bool before = comparison.before.predictedRun.finished;
            bool after = comparison.after.predictedRun.finished;
            if (before && after) text += " · " + Signed(comparison.TimeDeltaSec, 3, " s");
            else if (!after) text += " · não completa a pista";

            float risk = comparison.RiskDelta * 100f;
            if (Mathf.Abs(risk) >= 0.5f) text += " · risco " + Signed(risk, 0, "%");
            return text;
        }

        /// <summary>
        /// O botão ACERTAR A LARGADA SOZINHO. A conta simula centenas de largadas: em segundo plano, com
        /// a tela de espera por cima, para o jogo não congelar; sem segundo plano, na hora, como antes.
        /// </summary>
        private void StartAutoTuneLaunch()
        {
            System.Func<TuneSetup> work = workshop.AutoTuneLaunchWork();
            if (work == null)
            {
                App.Toast("Sem two-step: nesta pista, largue perto de " +
                          Mathf.RoundToInt(workshop.RecommendedLaunchRpm() / 100f) * 100 + " rpm.", UiTheme.Yellow, 4f);
                return;
            }

            if (!BackgroundWork.Available)
            {
                if (workshop.ApplyAutoTuneLaunch(work())) ShowAutoTuneResult();
                return;
            }

            TuningManager target = workshop;
            BackgroundJob<TuneSetup> job = BackgroundWork.Run<TuneSetup>(self => work());
            App.WaitBusy("ACERTANDO A LARGADA", () => job.Done,
                () => "Simulando largadas em " + target.ReferenceTrack.displayName, () =>
                {
                    if (workshop != target) return;
                    // Se a conta em segundo plano falhou, refaz na hora, do jeito antigo.
                    bool tuned = job.Result != null ? workshop.ApplyAutoTuneLaunch(job.Result) : workshop.AutoTuneLaunch();
                    if (tuned) ShowAutoTuneResult();
                });
        }

        private void ShowAutoTuneResult()
        {
            string clutchSetting = Num(build.tune.clutchBasePct, 0) + "% de base e " +
                                   Num(build.tune.clutchCounterweightG, 0) + " g de contrapeso";
            string tuned = !TuningRules.HasTwoStep(build)
                ? "Embreagem regulada para " + workshop.ReferenceTrack.displayName + ": " + clutchSetting + "."
                : "Two-step regulado em " + Mathf.RoundToInt(build.tune.twoStepRpm) + " rpm" +
                           (workshop.Limits.canEditLaunchBoost
                               ? " e pressão de largada em " + Num(build.tune.EffectiveLaunchBoostBar, 2) + " bar" +
                                 (build.tune.launchBoostBar > 0f
                                     ? (build.tune.EffectiveLaunchBoostRampSec >= TuningRules.LaunchBoostRampHoldSec - 0.001f
                                         ? " segurando a 1ª inteira"
                                         : " com rampa de " + Num(build.tune.EffectiveLaunchBoostRampSec, 1) + " s")
                                     : "")
                               : "") +
                           " para " + workshop.ReferenceTrack.displayName + "." +
                           (workshop.Limits.canEditClutch ? " Embreagem: " + clutchSetting + "." : "");
            List<BuildWarning> issues = workshop.AutoTuneIssues;
            if (issues.Count > 0)
                App.Toast(tuned + " " + issues[0].message,
                    issues[0].severity == WarningSeverity.Critico ? UiTheme.Red : UiTheme.Yellow, 8f);
            else if (workshop.LaunchWithoutTwoStepIsBetter)
                App.Toast(tuned + " Mas este carro larga " + Num(workshop.LaunchWithoutTwoStepGainSec, 2) +
                          " s melhor SEM two-step (turbina vazia): na corrida desligue o two-step ([T] ou botão 2-STEP) e largue perto de " +
                          Mathf.RoundToInt(workshop.LaunchWithoutTwoStepRpm / 100f) * 100 + " rpm.", UiTheme.Yellow, 7f);
            else
                App.Toast(tuned, UiTheme.Green, 4f);
        }

        private void Install(PartData part)
        {
            string reason;
            bool bought = profile != null && profile.FindStored(build.instanceId, part) == null && part.basePriceBRL > 0;
            if (workshop.BuyOrInstall(part, out reason))
                App.Toast(part.DisplayNameFor(build.car) + (bought ? ": comprada e montada." : ": montada."), UiTheme.Green);
            else
                App.Toast(reason, UiTheme.Red);
        }

        private void SellStored(PartData part)
        {
            string reason;
            int value = workshop.GetStoredSaleValue(part);
            if (workshop.SellStored(part, out reason)) App.Toast("Vendida por " + Money(value) + ".", UiTheme.Green);
            else App.Toast(reason, UiTheme.Red);
        }

        // =====================================================================
        //  ABA 2 · ACERTO
        // =====================================================================

        private void DrawTune(Rect rect)
        {
            TuneLimits limits = workshop.Limits;
            TuneSetup tune = build.tune;
            PerformanceSummary summary = workshop.Summary;
            int gears = tune.gearRatios != null ? tune.gearRatios.Length : 0;
            const float rowHeight = 58f;
            const float ecuHeight = 66f;
            float contentHeight = (15 + gears) * rowHeight + 74f + ecuHeight;

            Ui.BeginScroll(rect, ref tuneScroll, contentHeight);
            float y = 0f;
            float width = rect.width - 12f;
            float value;

            DrawEcuEntry(new Rect(0f, y, width, ecuHeight - 8f), limits);
            y += ecuHeight;

            string boostWhy = !build.HasTurbo ? "Carro aspirado: não há pressão para regular." : "Precisa de injeção programável para regular a pressão.";
            if (TuneRow(new Rect(0f, y, width, rowHeight), "Pressão do turbo", Num(tune.boostBar, 2) + " bar",
                    "A turbina montada vai até " + Num(limits.boostMax, 2) + " bar", tune.boostBar, limits.boostMin, limits.boostMax, 0.05f,
                    limits.canEditBoost, boostWhy, out value))
                workshop.SetBoost(value);
            y += rowHeight;

            bool unsafeRpm = tune.revLimitRpm > limits.safeRpm + 1f;
            if (TuneRow(new Rect(0f, y, width, rowHeight), "Corte de giro", Mathf.RoundToInt(tune.revLimitRpm) + " rpm",
                    unsafeRpm ? "ACIMA do giro seguro (" + Mathf.RoundToInt(limits.safeRpm) + " rpm): válvula pode flutuar"
                        : "Seguro até " + Mathf.RoundToInt(limits.safeRpm) + " rpm com este cabeçote e miolo",
                    tune.revLimitRpm, limits.revLimitMin, limits.revLimitMax, 100f, limits.revLimitMax > limits.revLimitMin + 1f,
                    "Corte fixo de fábrica.", out value, unsafeRpm))
                workshop.SetRevLimit(value);
            y += rowHeight;

            if (TuneRow(new Rect(0f, y, width, rowHeight), "Two-step (giro de largada)", Mathf.RoundToInt(tune.twoStepRpm) + " rpm",
                    "Alinhado, o carro segura esse giro sozinho e enche a turbina: é só soltar o freio no verde", tune.twoStepRpm,
                    limits.twoStepMin, limits.twoStepMax, 100f, limits.hasTwoStep, "Precisa de injeção programável.", out value))
                workshop.SetTwoStep(value);
            y += rowHeight;

            string launchBoostWhy = !build.HasTurbo
                ? "Carro aspirado: não há pressão para regular."
                : "Precisa de injeção programável (two-step e controle de pressão).";
            float launchBoost = tune.EffectiveLaunchBoostBar;
            if (TuneRow(new Rect(0f, y, width, rowHeight), "Pressão de largada", Num(launchBoost, 2) + " bar",
                    tune.launchBoostBar > 0f
                        ? "Segura essa pressão no two-step; depois de soltar sobe até " + Num(tune.boostBar, 2) + " bar na rampa"
                        : "Cheia (a mesma do mapa). Baixe para o carro patinar menos na saída",
                    launchBoost, limits.launchBoostMin, Mathf.Max(limits.launchBoostMin, limits.launchBoostMax), 0.05f,
                    limits.canEditLaunchBoost, launchBoostWhy, out value))
                workshop.SetLaunchBoost(value);
            y += rowHeight;

            float ramp = tune.EffectiveLaunchBoostRampSec;
            bool holdFirst = ramp >= TuningRules.LaunchBoostRampHoldSec - 0.001f;
            if (TuneRow(new Rect(0f, y, width, rowHeight), "Rampa da pressão de largada", holdFirst ? "1ª inteira" : Num(ramp, 1) + " s",
                    holdFirst
                        ? "Segura a pressão de largada a 1ª marcha toda: para pista lisa"
                        : "Tempo para a pressão ir da de largada até a do mapa depois de soltar o two-step. Pista lisa pede rampa longa",
                    ramp, TuningRules.LaunchBoostRampMinSec, TuningRules.LaunchBoostRampHoldSec, 0.5f,
                    limits.canEditLaunchBoost && tune.launchBoostBar > 0f,
                    limits.canEditLaunchBoost ? "Com a pressão de largada cheia não há rampa." : launchBoostWhy, out value))
                workshop.SetLaunchBoostRamp(value);
            y += rowHeight;

            // Embreagem deslizante: o que ela segura parada (molas) e no corte (molas + contrapesos).
            string clutchWhy = build.IsAutomatic
                ? "Câmbio automático: quem acopla o motor é o conversor de torque."
                : "Só a embreagem multidisco deslizante tem regulagem.";
            VehicleSpec clutchSpec = summary.spec;
            string clutchHold = limits.canEditClutch
                ? "Segura " + Num(CarPhysicsCalculator.ClutchCapacityColdKgfm(clutchSpec, clutchSpec.twoStepRpm), 0) +
                  " kgfm na largada e " +
                  Num(CarPhysicsCalculator.ClutchCapacityColdKgfm(clutchSpec, clutchSpec.revLimitRpm), 0) +
                  " no corte (motor: " + Num(summary.dyno.peakTorqueKgfm, 0) + "). Demais derruba o giro"
                : null;
            if (TuneRow(new Rect(0f, y, width, rowHeight), "Embreagem: pressão base", Num(tune.clutchBasePct, 0) + "%",
                    clutchHold,
                    tune.clutchBasePct, TuningRules.ClutchBaseMinPct, TuningRules.ClutchBaseMaxPct, 5f, limits.canEditClutch,
                    clutchWhy, out value))
                workshop.SetClutchBase(value);
            y += rowHeight;

            if (TuneRow(new Rect(0f, y, width, rowHeight), "Embreagem: contrapeso", Num(tune.clutchCounterweightG, 0) + " g",
                    limits.canEditClutch
                        ? "Aperta conforme o giro sobe: mais peso segura motor forte; demais puxa o giro na saída"
                        : null,
                    tune.clutchCounterweightG, 0f, TuningRules.ClutchCounterweightMaxG, 2f, limits.canEditClutch, clutchWhy, out value))
                workshop.SetClutchCounterweight(value);
            y += rowHeight;

            // Quanto o ponto rende e quanto falta para detonar com a pressão e o combustível de agora.
            // (a detonação da puxada: o pior caso do mapa supõe a pressão cheia onde a turbina ainda não encheu)
            float knockIndex = CarPhysicsCalculator.RunKnockDeg(summary.spec,
                summary.predictedRun != null ? summary.predictedRun.state : null);
            // Até a faixa leve a detonação só gasta o miolo; acima dela fura pistão.
            bool knocking = limits.canEditTiming && knockIndex > PhysicsConstants.KnockLightBandDeg;
            bool lightKnock = !knocking && knockIndex > 0.05f;
            string timingHint = "Torque " + Signed((CarPhysicsCalculator.TimingMult(tune.ignitionTimingDeg) - 1f) * 100f, 1, "%") +
                                " (máx. +" + Mathf.RoundToInt(PhysicsConstants.TimingMbtGain * 100f) + "% em +" +
                                Mathf.RoundToInt(PhysicsConstants.TimingMbtDeg) + "°). " +
                                (knocking
                                    ? "DETONANDO: " + Num(knockIndex, 1) + "° além do limite, risco de furar pistão"
                                    : lightKnock
                                        ? "Detonação leve: " + Num(knockIndex, 1) + "° de " +
                                          Num(PhysicsConstants.KnockLightBandDeg, 1) + "°, só gasta o miolo"
                                        : "Sobram " + Num(-knockIndex, 1) + "° até detonar");
            if (TuneRow(new Rect(0f, y, width, rowHeight), "Ponto de ignição", Signed(tune.ignitionTimingDeg, 1, "°"),
                    timingHint, tune.ignitionTimingDeg, limits.timingMin,
                    limits.timingMax, 0.5f, limits.canEditTiming, "Precisa de injeção programável.", out value, knocking))
                workshop.SetTiming(value);
            y += rowHeight;

            if (TuneRow(new Rect(0f, y, width, rowHeight), "Pressão dos pneus", Num(tune.tirePressurePsi, 1) + " psi",
                    "Este pneu trabalha melhor perto de " + Num(summary.spec.optimalTirePressurePsi, 0) + " psi", tune.tirePressurePsi,
                    limits.pressureMin, limits.pressureMax, 0.5f, true, null, out value))
                workshop.SetTirePressure(value);
            y += rowHeight;

            // Nitro: quanto do kit abre e quanto tempo depois da largada (cedo demais só patina).
            PartData nitroKit = build.GetPart(PartSlot.Nitro);
            float nitroCvNow = nitroKit != null ? nitroKit.nitroShotCv * tune.nitroShotPct / 100f : 0f;
            const string nitroWhy = "Sem kit de nitro (Alimentação).";
            if (TuneRow(new Rect(0f, y, width, rowHeight), "Nitro: abertura", Num(tune.nitroShotPct, 0) + "%",
                    limits.canEditNitro
                        ? Num(nitroCvNow, 0) + " cv de " + Num(nitroKit.nitroShotCv, 0) + " · recarga " +
                          Money(EconomyRules.NitroRefillCost(build)) + " por puxada"
                        : null,
                    tune.nitroShotPct, TuningRules.NitroShotMinPct, TuningRules.NitroShotMaxPct, 5f, limits.canEditNitro, nitroWhy,
                    out value))
                workshop.SetNitroShot(value);
            y += rowHeight;

            if (TuneRow(new Rect(0f, y, width, rowHeight), "Nitro: atraso depois da largada", Num(tune.nitroDelaySec, 1) + " s",
                    limits.canEditNitro
                        ? "Abre acima de " + Num(nitroKit.nitroMinRpm, 0) + " rpm. Cedo demais o pneu só patina"
                        : null,
                    tune.nitroDelaySec, 0f, TuningRules.NitroDelayMaxSec, 0.1f, limits.canEditNitro, nitroWhy, out value))
                workshop.SetNitroDelay(value);
            y += rowHeight;

            float idealSquat = CarPhysicsCalculator.IdealAntiSquatPct(summary.spec.trackGrip, summary.spec.trackBumpiness);
            if (TuneRow(new Rect(0f, y, width, rowHeight), "Four-link: anti-squat", Num(tune.antiSquatPct, 0) + "%",
                    limits.canEditAntiSquat
                        ? "Nesta pista o carro planta melhor perto de " + Num(idealSquat, 0) + "%. Alto demais sapateia no piso ruim"
                        : null,
                    tune.antiSquatPct, TuningRules.AntiSquatMinPct, TuningRules.AntiSquatMaxPct, 5f, limits.canEditAntiSquat,
                    "Só o four-link (Chassi > Barras de tração) tem regulagem.", out value))
                workshop.SetAntiSquat(value);
            y += rowHeight;

            const string damperWhy = "Só os amortecedores de arrancada reguláveis (Chassi > Amortecedores).";
            bool frontWheel = build.car.Drivetrain == DrivetrainType.FWD;
            if (TuneRow(new Rect(0f, y, width, rowHeight), "Amortecedor dianteiro (extensão)", Num(tune.damperFront * 100f, 0) + "%",
                    limits.canEditDampers
                        ? (frontWheel ? "Duro segura o peso na frente, no eixo de tração"
                                      : "Macio deixa a frente subir e joga peso para trás (cuidado com o empinar)")
                        : null,
                    tune.damperFront * 100f, 0f, 100f, 5f, limits.canEditDampers, damperWhy, out value))
                workshop.SetDampers(value / 100f, tune.damperRear);
            y += rowHeight;

            if (TuneRow(new Rect(0f, y, width, rowHeight), "Amortecedor traseiro (compressão)", Num(tune.damperRear * 100f, 0) + "%",
                    limits.canEditDampers
                        ? "Duro planta o pneu na saída; na pista irregular copia pior o piso"
                        : null,
                    tune.damperRear * 100f, 0f, 100f, 5f, limits.canEditDampers, damperWhy, out value))
                workshop.SetDampers(tune.damperFront, value / 100f);
            y += rowHeight;

            const string ratioWhy = "Relações fixas: precisa de um câmbio que aceite engrenagens sob medida.";
            if (TuneRow(new Rect(0f, y, width, rowHeight), "Diferencial", Num(tune.finalDrive, 2) + ":1",
                    "Mais curto (número maior) arranca mais forte e acaba o giro mais cedo", tune.finalDrive, TuningRules.FinalDriveMin,
                    TuningRules.FinalDriveMax, 0.01f, limits.canEditRatios, ratioWhy, out value))
                workshop.SetFinalDrive(value);
            y += rowHeight;

            for (int i = 0; i < gears; i++)
            {
                if (TuneRow(new Rect(0f, y, width, rowHeight), (i + 1) + "ª marcha", Num(tune.gearRatios[i], 2) + ":1", null,
                        tune.gearRatios[i], TuningRules.GearRatioMin, TuningRules.GearRatioMax, 0.01f, limits.canEditRatios, ratioWhy, out value))
                    workshop.SetGearRatio(i, value);
                y += rowHeight;
            }

            y += 12f;
            float half = (width - 10f) * 0.5f;
            if (Ui.Button(new Rect(0f, y, half, 48f), "ACERTAR A LARGADA SOZINHO", ButtonKind.Success, true, 15))
            {
                StartAutoTuneLaunch();
            }

            if (Ui.Button(new Rect(half + 10f, y, half, 48f), "VOLTAR AO ACERTO DE FÁBRICA", ButtonKind.Normal, true, 15))
            {
                workshop.ResetTune();
                App.Toast("Acerto restaurado.", UiTheme.Text);
            }

            Ui.EndScroll();
        }

        /// <summary>
        /// Entrada da tela da injeção programável (mapas de injeção e ignição, funções de arrancada,
        /// pressão por marcha e shift light). Sem injeção programável, explica o que ela libera.
        /// </summary>
        private void DrawEcuEntry(Rect rect, TuneLimits limits)
        {
            Ui.Box(rect, limits.HasEcu ? new Color(0.20f, 0.10f, 0.10f, 1f) : UiTheme.Panel);
            Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height), limits.HasEcu ? UiTheme.Red : UiTheme.Line);
            const float mapsWidth = 220f;
            float preparerWidth = Mathf.Min(300f, rect.width * 0.38f);
            float textWidth = rect.width - (limits.HasEcu ? mapsWidth + preparerWidth + 36f : 300f);
            if (limits.HasEcu)
            {
                EcuMap ecu = workshop.Ecu;
                Ui.LabelLine(new Rect(rect.x + 18f, rect.y + 6f, textWidth, 24f), "INJEÇÃO PROGRAMÁVEL", 16, UiTheme.Text);
                // Na tela estreita do celular só cabe o estado do mapa; a lista do que a injeção faz fica para a tela larga.
                string about = PreparerOffer.MapState(workshop);
                if (textWidth >= 420f)
                    about += " " + (limits.HasAdvancedEcu
                        ? "Injeção, ignição, 2-step, compensações por tempo, pressão por marcha e shift light."
                        : "Injeção, ignição, 2-step, pressão de largada e shift light.");
                Ui.LabelLine(new Rect(rect.x + 18f, rect.y + 30f, textWidth, 24f), about, 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                if (Ui.Button(new Rect(rect.xMax - mapsWidth - preparerWidth - 20f, rect.y + 7f, preparerWidth, rect.height - 14f),
                        PreparerOffer.ButtonLabel(workshop), ButtonKind.Normal, PreparerOffer.Available(workshop), 13))
                    PreparerOffer.Open(App, workshop);
                if (Ui.Button(new Rect(rect.xMax - mapsWidth - 12f, rect.y + 7f, mapsWidth, rect.height - 14f), "ABRIR OS MAPAS", ButtonKind.Primary, true, 15, icon: UiIcon.Chip))
                    App.Push(new EcuScreen(workshop));
            }
            else
            {
                Ui.Label(new Rect(rect.x + 18f, rect.y + 6f, rect.width - 36f, 24f), "Injeção programável", 16, UiTheme.TextFaint);
                Ui.Label(new Rect(rect.x + 18f, rect.y + 30f, rect.width - 36f, 24f),
                    "Monte uma injeção programável (PEÇAS > INJEÇÃO) para editar mapas de injeção e ignição, 2-step e shift light.", 12,
                    UiTheme.Orange, TextAnchor.MiddleLeft, false);
            }
        }

        /// <summary>
        /// Uma linha de acerto: nome, valor, [−] barra [+]. Devolve verdadeiro se o jogador mexeu.
        /// </summary>
        private bool TuneRow(Rect rect, string label, string valueText, string hint, float current, float min, float max, float step,
            bool enabled, string disabledReason, out float value, bool danger = false)
        {
            value = current;
            Ui.Box(new Rect(rect.x, rect.y, rect.width, rect.height - 6f), UiTheme.Panel);
            float labelWidth = Mathf.Min(300f, rect.width * 0.36f);
            Ui.Label(new Rect(rect.x + 14f, rect.y + 5f, labelWidth, 24f), label, 15, enabled ? UiTheme.Text : UiTheme.TextFaint);
            string note = enabled ? hint : disabledReason;
            if (note != null)
                Ui.Label(new Rect(rect.x + 14f, rect.y + 28f, rect.width - 28f, 18f), note, 11,
                    enabled ? (danger ? UiTheme.Red : UiTheme.TextFaint) : UiTheme.Orange, TextAnchor.MiddleLeft, false);

            float controlsX = rect.x + 14f + labelWidth;
            float valueWidth = 104f;
            float controlsWidth = rect.xMax - controlsX - valueWidth - 14f;
            float rowY = rect.y + 4f;
            const float buttonSize = 28f;

            bool changed = false;
            if (Ui.RepeatButton(new Rect(controlsX, rowY, buttonSize + 6f, buttonSize), "−", enabled))
            {
                value = Mathf.Max(min, current - step);
                changed = true;
            }

            if (Ui.RepeatButton(new Rect(controlsX + controlsWidth - buttonSize - 6f, rowY, buttonSize + 6f, buttonSize), "+", enabled))
            {
                value = Mathf.Min(max, current + step);
                changed = true;
            }

            var sliderRect = new Rect(controlsX + buttonSize + 16f, rowY + 4f, controlsWidth - (buttonSize + 16f) * 2f, buttonSize - 8f);
            float slid = Ui.Slider(sliderRect, current, min, Mathf.Max(max, min + 0.0001f), step, enabled);
            if (!changed && enabled && Mathf.Abs(slid - current) > step * 0.25f)
            {
                value = slid;
                changed = true;
            }

            Ui.Label(new Rect(rect.xMax - valueWidth - 8f, rowY, valueWidth, buttonSize), enabled ? valueText : "—", 16,
                danger ? UiTheme.Red : UiTheme.Text, TextAnchor.MiddleRight);
            return changed && enabled;
        }

        // =====================================================================
        //  ABA 3 · COMBUSTÍVEL
        // =====================================================================

        private void DrawFuel(Rect rect)
        {
            int count = FuelDatabase.Count;
            if (fuelPreviews == null) fuelPreviews = new Deferred<BuildComparison>[count];
            const float rowHeight = 60f;
            const float actionWidth = 170f;
            const float priceWidth = 132f;

            if (infoPinned != null && lastInfoPopup.width > 0f && Ui.Clicked(lastInfoPopup)) infoPinned = null;
            hoverTip = default(InfoTip);
            pinnedTip = default(InfoTip);

            Ui.BeginScroll(rect, ref fuelScroll, count * (rowHeight + 8f));
            float width = rect.width - 12f;
            for (int i = 0; i < count; i++)
            {
                FuelProperties fuel = FuelDatabase.GetByIndex(i);
                var row = new Rect(0f, i * (rowHeight + 8f), width, rowHeight);
                bool current = build.fuel == fuel.type;
                string reason;
                bool usable = workshop.CanUseFuel(fuel.type, out reason);

                string status;
                Color statusColor;
                if (current)
                {
                    status = "No tanque";
                    statusColor = UiTheme.Green;
                }
                else if (usable)
                {
                    if (fuelPreviews[i] == null)
                    {
                        FuelType type = fuel.type;
                        fuelPreviews[i] = new Deferred<BuildComparison>(() => workshop.PreviewWork(type));
                    }

                    status = DeltaText(Resolve(fuelPreviews[i]));
                    statusColor = UiTheme.Yellow;
                }
                else
                {
                    status = reason;
                    statusColor = UiTheme.Orange;
                }

                // A descrição e os multiplicadores ficam no balão do ícone de informações.
                string info = fuel.description + "\nPotência ×" + Num(fuel.powerMultiplier, 2) + " · Desgaste ×" + Num(fuel.wearMultiplier, 1) +
                              " · " + Money(fuel.costPerRunBRL) + " por puxada" + (workshop.IsSandbox ? " (na carreira)" : "");
                RowText(row, "combustivel:" + i, current ? UiTheme.PanelLight : UiTheme.Panel, current ? UiTheme.Green : UiTheme.Line,
                    fuel.displayName, usable ? UiTheme.Text : UiTheme.TextFaint, status, statusColor, info, 12f + actionWidth + 8f + priceWidth);

                float buttonY = row.y + (row.height - 42f) * 0.5f;
                float actionX = row.xMax - 12f - actionWidth;
                Ui.Label(new Rect(actionX - 8f - priceWidth, row.y + 8f, priceWidth - 6f, 24f), Money(fuel.costPerRunBRL), 16,
                    usable ? UiTheme.Text : UiTheme.TextFaint, TextAnchor.MiddleRight);
                Ui.Label(new Rect(actionX - 8f - priceWidth, row.y + 31f, priceWidth - 6f, 18f), "por puxada", 12, UiTheme.TextDim,
                    TextAnchor.MiddleRight, false);

                if (current)
                {
                    Ui.Icon(new Rect(actionX + 22f, buttonY + 10f, 22f, 22f), UiIcon.Check, UiTheme.Green);
                    Ui.Label(new Rect(actionX + 50f, buttonY, actionWidth - 50f, 42f), "EM USO", 15, UiTheme.Green);
                }
                else if (Ui.Button(new Rect(actionX, buttonY, actionWidth, 42f), "ABASTECER", ButtonKind.Primary, usable, 15, icon: UiIcon.Drop))
                {
                    if (workshop.SetFuel(fuel.type, out reason)) App.Toast("Tanque com " + fuel.displayName + ".", UiTheme.Green);
                    else App.Toast(reason, UiTheme.Red);
                }
            }

            Ui.EndScroll();
            DrawInfoPopup(rect, rect);
        }

        // =====================================================================
        //  ABA 4 · REPAROS
        // =====================================================================

        private void DrawRepairs(Rect rect)
        {
            const float rowHeight = 62f;
            float listHeight = rect.height - 70f;
            var view = new Rect(rect.x, rect.y, rect.width, listHeight);

            Ui.BeginScroll(view, ref repairScroll, GameEnumExtensions.PartSlotCount * (rowHeight + 6f));
            float width = view.width - 12f;
            float y = 0f;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
            {
                var partSlot = (PartSlot)i;
                // O lugar antigo da bomba de óleo não aparece: ela vem na lubrificação.
                if (partSlot == PartSlot.BombaOleo) continue;
                PartData part = build.GetPart(partSlot);
                var row = new Rect(0f, y, width, rowHeight);
                y += rowHeight + 6f;
                Ui.Box(row, UiTheme.Panel);

                Ui.Label(new Rect(row.x + 14f, row.y + 6f, 250f, 24f), UiWidgets.ShortSlot(partSlot), 16, UiTheme.Text);
                Ui.Label(new Rect(row.x + 14f, row.y + 32f, 320f, 20f),
                    part != null ? part.DisplayNameFor(build.car) : (partSlot.Group() == PartGroup.Turbo ? "Não tem (motor aspirado)" : "Não tem"), 12,
                    UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                if (part == null) continue;

                float condition = build.GetCondition(partSlot);
                var bar = new Rect(row.x + Mathf.Min(340f, row.width * 0.40f), row.y + 26f, row.width * 0.24f, 12f);
                Ui.Bar(bar, condition, UiTheme.Health(condition));
                Ui.Label(new Rect(bar.xMax + 10f, row.y + 16f, 110f, 30f), condition <= 0f ? "QUEBRADO" : Mathf.RoundToInt(condition * 100f) + "%",
                    15, condition <= 0f ? UiTheme.Red : UiTheme.Text);

                int cost = workshop.GetRepairCost(partSlot);
                // Peça que aparece como 100% e não custa nada para arrumar conta como inteira.
                bool needs = cost > 0 || Mathf.RoundToInt(condition * 100f) < 100;
                string label = !needs ? "INTEIRO" : (cost > 0 ? "REPARAR " + Money(cost) : "REPARAR");
                if (Ui.Button(new Rect(row.xMax - 212f, row.y + 9f, 200f, 44f), label, condition <= 0f ? ButtonKind.Primary : ButtonKind.Normal,
                        needs && cost <= workshop.Money, 14, icon: UiIcon.Wrench))
                {
                    string reason;
                    if (workshop.Repair(partSlot, out reason)) App.Toast(UiWidgets.ShortSlot(partSlot) + " como novo.", UiTheme.Green);
                    else App.Toast(reason, UiTheme.Red);
                }
            }

            Ui.EndScroll();

            int total = workshop.GetTotalRepairCost();
            bool anything = false;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++)
                if (build.GetInstalled((PartSlot)i) != null && build.GetCondition((PartSlot)i) < 0.999f) anything = true;

            float by = rect.yMax - 56f;
            Ui.Label(new Rect(rect.x, by, rect.width - 330f, 50f),
                workshop.IsSandbox
                    ? "No modo livre as peças não gastam e nada quebra de verdade."
                    : "Cada puxada gasta as peças; exagero no acerto gasta mais. Peça com 0% está quebrada e o carro não corre.", 12,
                UiTheme.TextFaint, TextAnchor.MiddleLeft, false);
            if (Ui.Button(new Rect(rect.xMax - 320f, by, 320f, 50f), anything ? "REVISÃO COMPLETA" + (total > 0 ? " · " + Money(total) : "") : "CARRO INTEIRO",
                    ButtonKind.Primary, anything && total <= workshop.Money, 16, icon: UiIcon.Wrench))
            {
                string reason;
                if (workshop.RepairAll(out reason)) App.Toast("Revisão feita: carro zerado.", UiTheme.Green);
                else App.Toast(reason, UiTheme.Red);
            }
        }
    }
}
