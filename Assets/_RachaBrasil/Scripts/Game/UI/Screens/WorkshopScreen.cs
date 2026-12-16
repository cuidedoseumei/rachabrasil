using System.Collections.Generic;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Tuning;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// A oficina. Quatro abas sobre o mesmo carro:
    ///
    ///   PEÇAS ........ Nível 1 (hardware): 22 componentes em 7 grupos (motor, cabeçote, alimentação,
    ///                  admissão e escape, turbo, transmissão, chassi)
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
        private static readonly string[] TabNames = { "PEÇAS", "ACERTO", "COMBUSTÍVEL", "REPAROS" };

        private readonly CarBuild build;
        private readonly PlayerProfile profile;
        private readonly string title;

        private TuningManager workshop;
        private int tab;
        private PartGroup group = PartGroup.Motor;
        private PartSlot slot = PartSlot.Pistoes;
        private float partsScroll;
        private float tuneScroll;
        private float fuelScroll;
        private float repairScroll;
        private float warningScroll;

        private List<PartOffer> offers;

        /// <summary>Peça base da encomenda sob medida aberta (null = mostrando a vitrine).</summary>
        private PartData specialBase;
        private float specialA;
        private float specialB;
        /// <summary>Largura escolhida no seletor de cada pneu do catálogo (mm); sem entrada = a largura padrão dele.</summary>
        private readonly Dictionary<PartData, float> tireWidthChoice = new Dictionary<PartData, float>();
        private readonly Dictionary<PartData, BuildComparison> partPreviews = new Dictionary<PartData, BuildComparison>();
        private BuildComparison removeTurboPreview;
        private BuildComparison[] fuelPreviews;
        private bool stale = true;

        /// <param name="profile">Perfil da carreira (a oficina cobra) ou nulo para o modo livre.</param>
        public WorkshopScreen(CarBuild build, PlayerProfile profile, string title)
        {
            this.build = build;
            this.profile = profile;
            this.title = title;
        }

        public override void OnShow()
        {
            if (workshop == null)
            {
                TrackData track;
                RaceDistance distance = RaceDistance.M201;
                if (profile != null && Career != null)
                {
                    List<CareerEvent> events = Career.GetEvents(Career.CurrentTier);
                    track = events.Count > 0 ? Database.GetTrack(events[0].trackId) : Database.tracks[0];
                }
                else
                {
                    track = Database.GetTrack(App.Data.quickRace.trackId) ?? Database.tracks[0];
                    distance = (RaceDistance)Mathf.Clamp(App.Data.quickRace.distance, 0, 1);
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
            partPreviews.Clear();
            removeTurboPreview = null;
            fuelPreviews = null;
        }

        // =====================================================================
        //  TELA
        // =====================================================================

        public override void Draw()
        {
            RefreshCaches();
            string subtitle = build.car.NameWithYear + (workshop.IsSandbox ? " · modo livre: tudo de graça e nada gasta" : "");
            App.Header(title, subtitle, !workshop.IsSandbox);
            Rect area = ContentArea;

            float summaryWidth = Mathf.Min(372f, area.width * 0.36f);
            var left = new Rect(area.x, area.y, area.width - summaryWidth - 14f, area.height);
            var right = new Rect(left.xMax + 14f, area.y, summaryWidth, area.height);

            tab = Ui.Tabs(new Rect(left.x, left.y, left.width, 42f), TabNames, tab);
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

            if (Ui.Button(new Rect(rect.xMax - cancelWidth, y, cancelWidth, rect.height), "VOLTAR", ButtonKind.Normal, true, 12))
                paintPreview = null;
            return rect.height * 2f + 12f;
        }

        private void DrawSummary(Rect rect)
        {
            PerformanceSummary summary = workshop.Summary;
            Rect inner = Ui.Panel(rect, build.car.displayName.ToUpper());
            float y = inner.y - 6f;
            float w = inner.width;

            Ui.Box(new Rect(inner.x, y, w, 78f), UiTheme.PanelDark);
            // Na carreira as setas só mostram a cor; a funilaria cobra no PINTAR.
            string shownPaint = paintPreview ?? build.paintId;
            UiWidgets.DrawCar(Ui, new Rect(inner.x + 40f, y + 8f, w - 80f, 62f), build.car, build.TireType == TireType.Slick,
                UiWidgets.PaintColorOf(build.car, shownPaint));
            y += 84f;
            y += DrawPaint(new Rect(inner.x, y, w, 30f), shownPaint);

            DynoResult dyno = summary.dyno;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "Potência",
                Mathf.RoundToInt(dyno.peakPowerCv) + " cv a " + Mathf.RoundToInt(dyno.peakPowerRpm / 50f) * 50 + " rpm", UiTheme.Text, 14);
            y += 21f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "Torque",
                Num(dyno.peakTorqueKgfm, 1) + " kgfm a " + Mathf.RoundToInt(dyno.peakTorqueRpm / 50f) * 50 + " rpm", UiTheme.Text, 14);
            y += 21f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "Peso / tração",
                Mathf.RoundToInt(summary.spec.massKg) + " kg · " + build.car.Drivetrain.ToLabel(), UiTheme.Text, 14);
            y += 21f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "Categoria",
                CategoryRules.HasOfficialCategory(build) ? CategoryRules.Classify(build).ToString() : "Só No Prep", UiTheme.Blue, 14);
            y += 27f;

            // ---- pista de referência
            TrackData track = workshop.ReferenceTrack;
            Ui.Label(new Rect(inner.x, y, w, 18f), "PISTA DE REFERÊNCIA", 11, UiTheme.Yellow);
            y += 20f;
            int step = Ui.Stepper(new Rect(inner.x, y, w - 86f, 32f), track.displayName, true, 13);
            if (step != 0)
            {
                int index = Database.tracks.IndexOf(track);
                TrackData next = Database.tracks[(index + step + Database.tracks.Count) % Database.tracks.Count];
                workshop.SetReference(next, workshop.ReferenceDistance);
            }

            bool both = track.supports201 && track.supports402;
            if (Ui.Button(new Rect(inner.xMax - 80f, y, 80f, 32f), workshop.ReferenceDistance.ToLabel(), ButtonKind.Normal, both, 13))
                workshop.SetReference(track, workshop.ReferenceDistance == RaceDistance.M201 ? RaceDistance.M402 : RaceDistance.M201);
            y += 38f;

            RunResult run = summary.predictedRun;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "Tempo previsto",
                run.finished ? Num(run.elapsedTime, 3) + " s" : "não completa", run.finished ? UiTheme.Text : UiTheme.Red, 15);
            y += 21f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 21f), "60 pés / final",
                run.finished ? Num(run.time60ft, 3) + " s · " + Num(run.trapSpeedKmh, 0) + " km/h" : "—", UiTheme.Text, 14);
            y += 25f;

            // ---- risco
            float risk = summary.breakdown.totalRisk;
            Color riskColor = UiWidgets.RiskColor(risk);
            Ui.Label(new Rect(inner.x, y, w * 0.6f, 20f), "Risco de quebra por puxada", 13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            Ui.Label(new Rect(inner.x, y, w, 20f), UiWidgets.Percent(risk), 15, riskColor, TextAnchor.MiddleRight);
            y += 22f;
            Ui.Bar(new Rect(inner.x, y, w, 8f), Mathf.Sqrt(Mathf.Clamp01(risk)), riskColor);
            y += 12f;
            if (risk >= 0.03f && summary.breakdown.mostLikelyFailure != FailureType.None)
            {
                Ui.Label(new Rect(inner.x, y, w, 18f), "Mais provável: " + summary.breakdown.mostLikelyFailure.ToLabel(), 12, riskColor,
                    TextAnchor.MiddleLeft, false);
                y += 18f;
            }

            y += 6f;

            // ---- avisos
            float buttonY = rect.yMax - 58f;
            var warningsView = new Rect(inner.x, y, w, buttonY - y - 8f);
            List<BuildWarning> warnings = summary.warnings;
            if (warningsView.height > 30f)
            {
                float total = 0f;
                for (int i = 0; i < warnings.Count; i++) total += Ui.TextHeight(warnings[i].message, 12, w - 26f, false) + 14f;
                if (warnings.Count == 0) total = 30f;

                Ui.BeginScroll(warningsView, ref warningScroll, total);
                float wy = 0f;
                if (warnings.Count == 0)
                    Ui.Label(new Rect(0f, 0f, w, 26f), "Nenhum aviso: o conjunto está coerente.", 12, UiTheme.Green, TextAnchor.MiddleLeft, false);
                for (int i = 0; i < warnings.Count; i++)
                {
                    float height = Ui.TextHeight(warnings[i].message, 12, w - 26f, false) + 8f;
                    Color color = UiWidgets.SeverityColor(warnings[i].severity);
                    Ui.Box(new Rect(0f, wy, w - 8f, height), UiTheme.PanelDark);
                    Ui.Box(new Rect(0f, wy, 4f, height), color);
                    Ui.Label(new Rect(10f, wy + 4f, w - 26f, height - 8f), warnings[i].message, 12, color, TextAnchor.UpperLeft, false);
                    wy += height + 6f;
                }

                Ui.EndScroll();
            }

            if (Ui.Button(new Rect(inner.x, buttonY, w, 46f), "DINAMÔMETRO", ButtonKind.Primary))
                App.Push(new DynoScreen(build, workshop.ReferenceTrack, workshop.IsSandbox ? "Modo livre" : "Carreira"));
        }

        // =====================================================================
        //  ABA 1 · PEÇAS
        // =====================================================================

        private void DrawParts(Rect rect)
        {
            // ---- grupos (motor, cabeçote...) e, abaixo, os componentes do grupo escolhido
            const float chipHeight = 40f;
            const float gap = 6f;
            int groupCount = GameEnumExtensions.PartGroupCount;
            float groupWidth = (rect.width - gap * (groupCount - 1)) / groupCount;
            for (int i = 0; i < groupCount; i++)
            {
                var chipGroup = (PartGroup)i;
                var chip = new Rect(rect.x + i * (groupWidth + gap), rect.y, groupWidth, chipHeight);
                if (Ui.Button(chip, GroupChipName(chipGroup), chipGroup == group ? ButtonKind.Selected : ButtonKind.Normal, true,
                        chip.width < 110f ? 11 : 13))
                    SelectSlot(chipGroup.Slots()[0]);
                DrawConditionBar(chip, WorstCondition(chipGroup.Slots()));
            }

            PartSlot[] slots = group.Slots();
            float slotWidth = (rect.width - gap * (slots.Length - 1)) / slots.Length;
            float slotY = rect.y + chipHeight + gap;
            for (int i = 0; i < slots.Length; i++)
            {
                PartSlot chipSlot = slots[i];
                var chip = new Rect(rect.x + i * (slotWidth + gap), slotY, slotWidth, chipHeight);
                if (Ui.Button(chip, chipSlot.ToLabel().ToUpperInvariant(), chipSlot == slot ? ButtonKind.Selected : ButtonKind.Quiet, true,
                        chip.width < 150f ? 11 : 13))
                    SelectSlot(chipSlot);
                DrawConditionBar(chip, build.GetInstalled(chipSlot) != null ? build.GetCondition(chipSlot) : 1f);
            }

            if (offers == null) offers = workshop.GetOffers(slot);

            float top = slotY + chipHeight + 10f;
            var view = new Rect(rect.x, top, rect.width, rect.yMax - top);
            if (specialBase != null && specialBase.slot == slot)
            {
                DrawSpecialOrder(view);
                return;
            }

            const float rowHeight = 104f;
            bool removable = (slot == PartSlot.Turbina && build.HasTurbo) ||
                             (slot == PartSlot.Paraquedas && build.HasParachute);
            int rows = (removable ? 1 : 0);
            for (int i = 0; i < offers.Count; i++)
                if (!offers[i].part.IsSizedTire) rows++;

            Ui.BeginScroll(view, ref partsScroll, rows * (rowHeight + 8f));
            float y = 0f;
            float width = view.width - 12f;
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
                if (offer.part.IsSizedTire) continue;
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

            Ui.EndScroll();
        }

        private void SelectSlot(PartSlot newSlot)
        {
            if (newSlot == slot && newSlot.Group() == group) return;
            group = newSlot.Group();
            slot = newSlot;
            specialBase = null;
            offers = null;
            partPreviews.Clear();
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
                case PartGroup.Alimentacao: return "ALIMENTAÇÃO";
                case PartGroup.AdmissaoEscape: return "ADM./ESCAPE";
                case PartGroup.Turbo: return "TURBO";
                case PartGroup.Transmissao: return "TRANSMISSÃO";
                default: return "CHASSI";
            }
        }

        /// <param name="widthBase">Pneu do catálogo cuja largura o seletor desta linha escolhe (null = sem seletor).</param>
        private void DrawOffer(Rect rect, PartOffer offer, PartData widthBase = null)
        {
            PartData part = offer.part;
            Ui.Box(rect, offer.installed ? UiTheme.PanelLight : UiTheme.Panel);
            Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height), offer.installed ? UiTheme.Green : (offer.stored ? UiTheme.Blue : UiTheme.Line));

            float x = rect.x + 18f;
            bool canOrder = offer.allowsSpecialOrder && offer.canInstall;
            float width = rect.width - 250f - (canOrder ? 136f : 0f) - (widthBase != null ? 176f : 0f);
            string name = part.DisplayNameFor(build.car) + (part.isBillet ? "  · BILLET" : "");
            Ui.Label(new Rect(x, rect.y + 8f, width, 24f), name, name.Length > 30 && width < 380f ? 14 : 17, offer.canInstall || offer.installed ? UiTheme.Text : UiTheme.TextFaint);
            Ui.Label(new Rect(x, rect.y + 32f, width, 38f), part.description, 12, UiTheme.TextDim, TextAnchor.UpperLeft, false);

            if (offer.installed)
            {
                Ui.Label(new Rect(x, rect.y + 76f, width, 20f),
                    "Montada · condição " + Mathf.RoundToInt(build.GetCondition(part.slot) * 100f) + "%", 13, UiTheme.Green);
            }
            else if (offer.canInstall)
            {
                Ui.Label(new Rect(x, rect.y + 76f, width, 20f), DeltaText(GetPreview(part)), 13, UiTheme.Yellow);
            }
            else
            {
                Ui.Label(new Rect(x, rect.y + 76f, width, 20f), offer.blockedReason, 12, UiTheme.Orange, TextAnchor.MiddleLeft, false);
            }

            // ---- lado direito: preço e ação
            float bx = rect.xMax - 220f;
            if (canOrder && Ui.Button(new Rect(bx - 136f, rect.y + 52f, 128f, 42f), "SOB MEDIDA", ButtonKind.Quiet, true, 13))
                OpenSpecialOrder(part);
            if (widthBase != null) DrawTireWidth(new Rect(bx - 176f, rect.y + 52f, 168f, 42f), widthBase, part);
            if (offer.installed)
            {
                Ui.Label(new Rect(bx, rect.y + 28f, 208f, 44f), "NO CARRO", 16, UiTheme.Green, TextAnchor.MiddleCenter);
                return;
            }

            bool affordable = offer.price <= workshop.Money;
            string priceText = offer.stored
                ? "Guardada · " + Mathf.RoundToInt(offer.storedCondition * 100f) + "%"
                : (offer.price > 0 ? Money(offer.price) : (workshop.IsSandbox ? "Livre" : "Original do carro"));
            Ui.Label(new Rect(bx, rect.y + 8f, 208f, 24f), priceText, 16,
                offer.stored ? UiTheme.Blue : (affordable ? UiTheme.Green : UiTheme.Red), TextAnchor.MiddleRight);

            if (offer.canInstall && !affordable)
                Ui.Label(new Rect(bx, rect.y + 30f, 208f, 18f), offer.blockedReason, 12, UiTheme.Red, TextAnchor.MiddleRight, false);

            string action = offer.stored || offer.price <= 0 ? "MONTAR" : "COMPRAR";
            int saleValue = offer.stored ? workshop.GetStoredSaleValue(part) : 0;
            float buttonWidth = saleValue > 0 ? 112f : 208f;
            if (Ui.Button(new Rect(rect.xMax - 12f - buttonWidth, rect.y + 52f, buttonWidth, 42f), action, ButtonKind.Primary,
                    offer.canInstall && affordable, 15))
                Install(part);

            if (saleValue > 0 && Ui.Button(new Rect(bx, rect.y + 52f, 90f, 42f), "VENDER", ButtonKind.Quiet, true, 13))
            {
                PartData chosen = part;
                App.Confirm("Vender " + part.displayName + "?", "A peça guardada vale " + Money(saleValue) + " usada.", "VENDER",
                    () => SellStored(chosen), ButtonKind.Danger);
            }
        }

        /// <summary>Seletor "‹ 225 mm ›" da largura do pneu: da original do carro até a maior que cabe na caixa de roda.</summary>
        private void DrawTireWidth(Rect rect, PartData basePart, PartData shown)
        {
            Ui.Label(new Rect(rect.x, rect.y - 20f, rect.width, 18f), "LARGURA", 11, UiTheme.TextDim, TextAnchor.MiddleCenter);
            List<float> widths = workshop.GetTireWidths();
            float current = TireSizes.Nearest(build.car, workshop.GetTireWidth(shown));
            int index = Mathf.Max(0, widths.IndexOf(current));
            int step = Ui.Stepper(rect, current.ToString("0") + " mm", widths.Count > 1, 14);
            if (step == 0) return;
            index = Mathf.Clamp(index + step, 0, widths.Count - 1);
            tireWidthChoice[basePart] = widths[index];
        }

        // ------------------------------------------------------------ sob medida

        private void OpenSpecialOrder(PartData basePart)
        {
            specialBase = basePart;
            specialA = 0f;
            specialB = 0f;
            // Já tem uma sob medida desta base montada? Começa pelas medidas dela.
            PartData current = build.GetPart(basePart.slot);
            if (current != null && current.IsSpecialOrder && current.BasePart == basePart)
            {
                specialA = current.specialOrder.a;
                specialB = current.specialOrder.b;
            }
        }

        /// <summary>A encomenda: as medidas da peça, o que muda no carro e o preço (+60%, entrega na hora).</summary>
        private void DrawSpecialOrder(Rect rect)
        {
            PartData basePart = specialBase;
            SpecialOrderMeasure[] measures = SpecialOrders.Measures(basePart.slot);
            PartData custom = workshop.GetSpecialOrder(basePart, specialA, specialB);
            if (custom == null)
            {
                specialBase = null;
                return;
            }

            Ui.Box(rect, UiTheme.Panel);
            Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height), UiTheme.Yellow);
            float x = rect.x + 18f;
            float width = rect.width - 36f;
            float y = rect.y + 10f;
            Ui.Label(new Rect(x, y, width, 26f), "SOB MEDIDA · " + basePart.DisplayNameFor(build.car).ToUpperInvariant(), 17, UiTheme.Yellow);
            y += 28f;
            Ui.Label(new Rect(x, y, width, 20f),
                "Você escolhe as medidas, a peça é feita para o seu motor e sai na hora. Custa 60% a mais que a peça base.",
                12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 30f;

            // ---- as medidas
            float labelWidth = Mathf.Min(260f, width * 0.36f);
            float stepperWidth = Mathf.Min(320f, width - labelWidth - 10f);
            for (int i = 0; i < measures.Length; i++)
            {
                SpecialOrderMeasure measure = measures[i];
                float value = i == 0 ? specialA : specialB;
                Ui.Label(new Rect(x, y, labelWidth, 40f), measure.label, 15, UiTheme.Text);
                int step = Ui.Stepper(new Rect(x + labelWidth, y, stepperWidth, 40f),
                    SpecialOrders.ValueText(basePart, build.car, i, value), true, 15);
                if (step != 0)
                {
                    value = measure.Snap(value + step * measure.step);
                    if (i == 0) specialA = value;
                    else specialB = value;
                }

                y += 48f;
            }

            // ---- o que muda
            custom = workshop.GetSpecialOrder(basePart, specialA, specialB);
            y += 4f;
            string effect = SpecialOrderEffect(custom);
            if (effect.Length > 0)
            {
                Ui.Label(new Rect(x, y, width, 20f), effect, 13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                y += 24f;
            }

            bool installed = build.GetPart(custom.slot) == custom;
            string reason;
            bool canInstall = build.CanInstall(custom, out reason);
            if (installed)
                Ui.Label(new Rect(x, y, width, 20f), "É a que está no carro.", 13, UiTheme.Green);
            else if (canInstall)
                Ui.Label(new Rect(x, y, width, 20f), DeltaText(GetPreview(custom)), 13, UiTheme.Yellow);
            else
                Ui.Label(new Rect(x, y, width, 20f), reason, 12, UiTheme.Orange, TextAnchor.MiddleLeft, false);

            // ---- encomendar
            bool stored = profile != null && profile.FindStored(build.instanceId, custom) != null;
            int price = stored ? 0 : workshop.GetSpecialOrderPrice(basePart);
            bool changed = Mathf.Abs(specialA) > 0.001f || Mathf.Abs(specialB) > 0.001f;
            bool affordable = price <= workshop.Money;
            float by = rect.yMax - 58f;
            if (Ui.Button(new Rect(x, by, 160f, 46f), "VOLTAR", ButtonKind.Quiet, true, 15))
                specialBase = null;

            string action = stored ? "MONTAR A GUARDADA" : "ENCOMENDAR" + (price > 0 ? " · " + Money(price) : "");
            if (!changed && !stored) action = "AJUSTE AS MEDIDAS";
            if (Ui.Button(new Rect(rect.xMax - 18f - 340f, by, 340f, 46f), action, ButtonKind.Primary,
                    changed && canInstall && !installed && affordable, 15))
            {
                if (workshop.BuySpecialOrder(basePart, specialA, specialB, out reason))
                {
                    App.Toast(custom.DisplayNameFor(build.car) + (stored ? ": montada." : ": encomendada e montada."), UiTheme.Green);
                    specialBase = null;
                    offers = null;
                }
                else App.Toast(reason, UiTheme.Red);
            }

            if (changed && !stored && !affordable)
                Ui.Label(new Rect(rect.xMax - 18f - 340f, by - 22f, 340f, 20f),
                    "Faltam " + Money(price - workshop.Money) + ".", 12, UiTheme.Red, TextAnchor.MiddleRight);
        }

        /// <summary>O que a medida faz que o dinamômetro não mostra: cilindrada e giro.</summary>
        private string SpecialOrderEffect(PartData custom)
        {
            EngineSpec engine = build.car.engine;
            if (custom.slot == PartSlot.Pistoes || custom.slot == PartSlot.Virabrequim)
            {
                PartData pistons = custom.slot == PartSlot.Pistoes ? custom : build.GetPart(PartSlot.Pistoes);
                PartData crank = custom.slot == PartSlot.Virabrequim ? custom : build.GetPart(PartSlot.Virabrequim);
                float liters = engine.DisplacementLiters * SpecialOrders.DisplacementMult(engine, pistons, crank);
                string text = "Cilindrada " + Num(engine.DisplacementLiters, 2) + " → " + Num(liters, 2) + " L";
                if (custom.strokeDeltaMm != 0f)
                    text += " · giro seguro " + Signed(-custom.strokeDeltaMm * SpecialOrders.StrokeRpmPerMm, 0, " rpm");
                if (custom.compressionDelta != 0f)
                    text += " · pressão segura " + Signed((custom.boostToleranceMult / custom.BasePart.boostToleranceMult - 1f) * 100f, 0, "%") +
                            (custom.compressionDelta > 0f ? " · detona mais" : " · detona menos");
                return text;
            }

            if (custom.slot == PartSlot.Turbina)
            {
                PartData basePart = custom.BasePart;
                return "Vazão " + Mathf.RoundToInt(custom.turboFlowCapacityCv) + " cv (base " + Mathf.RoundToInt(basePart.turboFlowCapacityCv) +
                       ") · até " + Num(custom.turboMaxBoostBar, 1) + " bar · fluxo para encher " +
                       Signed((custom.turboFullSpoolFlow / basePart.turboFullSpoolFlow - 1f) * 100f, 0, "%");
            }

            if (custom.slot == PartSlot.Bicos)
                return "Vazão para cerca de " + Mathf.RoundToInt(custom.InjectorFlowCv(engine)) + " cv na gasolina";
            return "";
        }

        private void DrawRemoveTurbo(Rect rect)
        {
            Ui.Box(rect, UiTheme.Panel);
            Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height), UiTheme.Line);
            float x = rect.x + 18f;
            float width = rect.width - 250f;
            Ui.Label(new Rect(x, rect.y + 8f, width, 24f), "Aspirado (sem turbina)", 17, UiTheme.Text);
            Ui.Label(new Rect(x, rect.y + 32f, width, 38f),
                "Tira a turbina e volta o motor para aspirado. Abre as categorias DA/TA; a turbina fica guardada.", 12,
                UiTheme.TextDim, TextAnchor.UpperLeft, false);
            if (removeTurboPreview == null) removeTurboPreview = workshop.PreviewRemoveTurbo();
            Ui.Label(new Rect(x, rect.y + 76f, width, 20f), DeltaText(removeTurboPreview), 13, UiTheme.Yellow);

            if (Ui.Button(new Rect(rect.xMax - 220f, rect.y + 52f, 208f, 42f), "TIRAR A TURBINA", ButtonKind.Normal, true, 15))
            {
                string reason;
                if (workshop.RemoveTurbo(out reason)) App.Toast("Turbina desmontada: o carro voltou a ser aspirado.", UiTheme.Text);
                else App.Toast(reason, UiTheme.Red);
            }
        }

        private void DrawRemoveParachute(Rect rect)
        {
            Ui.Box(rect, UiTheme.Panel);
            Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height), UiTheme.Line);
            float x = rect.x + 18f;
            float width = rect.width - 250f;
            Ui.Label(new Rect(x, rect.y + 8f, width, 24f), "Sem paraquedas", 17, UiTheme.Text);
            Ui.Label(new Rect(x, rect.y + 32f, width, 38f),
                "Tira o paraquedas e guarda. Carro rápido sem paraquedas não para na área de escape e perde a puxada em pista oficial.", 12,
                UiTheme.TextDim, TextAnchor.UpperLeft, false);

            if (Ui.Button(new Rect(rect.xMax - 220f, rect.y + 52f, 208f, 42f), "TIRAR O PARAQUEDAS", ButtonKind.Normal, true, 14))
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
            BuildComparison comparison;
            if (!partPreviews.TryGetValue(part, out comparison))
            {
                comparison = workshop.Preview(part);
                partPreviews[part] = comparison;
            }

            return comparison;
        }

        /// <summary>"+35 cv · +4,2 kgfm · −0,412 s · risco +2%"</summary>
        private static string DeltaText(BuildComparison comparison)
        {
            if (comparison == null) return "";
            string text = Signed(comparison.PowerDeltaCv, 0, " cv") + " · " + Signed(comparison.TorqueDeltaKgfm, 1, " kgfm");
            bool before = comparison.before.predictedRun.finished;
            bool after = comparison.after.predictedRun.finished;
            if (before && after) text += " · " + Signed(comparison.TimeDeltaSec, 3, " s");
            else if (!after) text += " · não completa a pista";

            float risk = comparison.RiskDelta * 100f;
            if (Mathf.Abs(risk) >= 0.5f) text += " · risco " + Signed(risk, 0, "%");
            return text;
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
            float contentHeight = (10 + gears) * rowHeight + 74f + ecuHeight;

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
            const string clutchWhy = "Só a embreagem multidisco deslizante tem regulagem.";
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
            float knockIndex = CarPhysicsCalculator.MaxKnockIndexDeg(summary.spec);
            bool knocking = limits.canEditTiming && knockIndex > 0.05f;
            string timingHint = "Torque " + Signed((CarPhysicsCalculator.TimingMult(tune.ignitionTimingDeg) - 1f) * 100f, 1, "%") +
                                " (máx. +" + Mathf.RoundToInt(PhysicsConstants.TimingMbtGain * 100f) + "% em +" +
                                Mathf.RoundToInt(PhysicsConstants.TimingMbtDeg) + "°). " +
                                (knocking
                                    ? "DETONANDO: " + Num(knockIndex, 1) + "° além do limite"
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
                if (workshop.AutoTuneLaunch())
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
                    if (workshop.LaunchWithoutTwoStepIsBetter)
                        App.Toast(tuned + " Mas este carro larga " + Num(workshop.LaunchWithoutTwoStepGainSec, 2) +
                                  " s melhor SEM two-step (turbina vazia): na corrida desligue o two-step ([T] ou botão 2-STEP) e largue perto de " +
                                  Mathf.RoundToInt(workshop.LaunchWithoutTwoStepRpm / 100f) * 100 + " rpm.", UiTheme.Yellow, 7f);
                    else
                        App.Toast(tuned, UiTheme.Green, 4f);
                }
                else
                    App.Toast("Sem two-step: nesta pista, largue perto de " +
                              Mathf.RoundToInt(workshop.RecommendedLaunchRpm() / 100f) * 100 + " rpm.", UiTheme.Yellow, 4f);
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
            float textWidth = rect.width - 300f;
            if (limits.HasEcu)
            {
                EcuMap ecu = workshop.Ecu;
                Ui.Label(new Rect(rect.x + 18f, rect.y + 6f, textWidth, 24f), "INJEÇÃO PROGRAMÁVEL", 16, UiTheme.Text);
                Ui.Label(new Rect(rect.x + 18f, rect.y + 30f, textWidth, 24f),
                    (ecu.IsDefault ? "Mapa padrão. " : "Mapa próprio. ") +
                    (limits.HasAdvancedEcu
                        ? "Injeção, ignição, 2-step, compensações por tempo, pressão por marcha e shift light."
                        : "Injeção, ignição, 2-step, pressão de largada e shift light."), 12, UiTheme.TextDim, TextAnchor.MiddleLeft,
                    false);
                if (Ui.Button(new Rect(rect.xMax - 282f, rect.y + 7f, 270f, rect.height - 14f), "ABRIR OS MAPAS", ButtonKind.Primary, true, 15))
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
            if (fuelPreviews == null) fuelPreviews = new BuildComparison[count];
            const float rowHeight = 118f;

            Ui.BeginScroll(rect, ref fuelScroll, count * (rowHeight + 8f));
            float width = rect.width - 12f;
            for (int i = 0; i < count; i++)
            {
                FuelProperties fuel = FuelDatabase.GetByIndex(i);
                var row = new Rect(0f, i * (rowHeight + 8f), width, rowHeight);
                bool current = build.fuel == fuel.type;
                string reason;
                bool usable = workshop.CanUseFuel(fuel.type, out reason);

                Ui.Box(row, current ? UiTheme.PanelLight : UiTheme.Panel);
                Ui.Box(new Rect(row.x, row.y, 5f, row.height), current ? UiTheme.Green : UiTheme.Line);
                float x = row.x + 18f;
                float textWidth = row.width - 250f;
                Ui.Label(new Rect(x, row.y + 8f, textWidth, 24f), fuel.displayName, 18, usable ? UiTheme.Text : UiTheme.TextFaint);
                Ui.Label(new Rect(x, row.y + 32f, textWidth, 36f), fuel.description, 12, UiTheme.TextDim, TextAnchor.UpperLeft, false);
                Ui.Label(new Rect(x, row.y + 70f, textWidth, 18f),
                    "Potência ×" + Num(fuel.powerMultiplier, 2) + " · Desgaste ×" + Num(fuel.wearMultiplier, 1) + " · " +
                    Money(fuel.costPerRunBRL) + " por puxada" + (workshop.IsSandbox ? " (na carreira)" : ""), 12, UiTheme.TextDim,
                    TextAnchor.MiddleLeft, false);

                if (current)
                {
                    Ui.Label(new Rect(x, row.y + 92f, textWidth, 18f), "No tanque", 13, UiTheme.Green);
                }
                else if (usable)
                {
                    if (fuelPreviews[i] == null) fuelPreviews[i] = workshop.Preview(fuel.type);
                    Ui.Label(new Rect(x, row.y + 92f, textWidth, 18f), DeltaText(fuelPreviews[i]), 13, UiTheme.Yellow);
                }
                else
                {
                    Ui.Label(new Rect(x, row.y + 92f, textWidth, 18f), reason, 12, UiTheme.Orange, TextAnchor.MiddleLeft, false);
                }

                if (current)
                {
                    Ui.Label(new Rect(row.xMax - 220f, row.y + 36f, 208f, 44f), "EM USO", 16, UiTheme.Green, TextAnchor.MiddleCenter);
                }
                else if (Ui.Button(new Rect(row.xMax - 220f, row.y + 36f, 208f, 44f), "ABASTECER", ButtonKind.Primary, usable, 15))
                {
                    if (workshop.SetFuel(fuel.type, out reason)) App.Toast("Tanque com " + fuel.displayName + ".", UiTheme.Green);
                    else App.Toast(reason, UiTheme.Red);
                }
            }

            Ui.EndScroll();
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
                bool needs = condition < 0.999f;
                string label = !needs ? "INTEIRO" : (cost > 0 ? "REPARAR " + Money(cost) : "REPARAR");
                if (Ui.Button(new Rect(row.xMax - 212f, row.y + 9f, 200f, 44f), label, condition <= 0f ? ButtonKind.Primary : ButtonKind.Normal,
                        needs && cost <= workshop.Money, 14))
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
                    ButtonKind.Primary, anything && total <= workshop.Money, 16))
            {
                string reason;
                if (workshop.RepairAll(out reason)) App.Toast("Revisão feita: carro zerado.", UiTheme.Green);
                else App.Toast(reason, UiTheme.Red);
            }
        }
    }
}
