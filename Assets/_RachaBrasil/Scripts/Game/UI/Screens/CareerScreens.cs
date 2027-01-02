using System.Collections.Generic;
using RachaBrasil.Audio;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// A garagem da carreira: o carro selecionado, o estado dele, o progresso nos níveis e as
    /// portas para correr, oficina, dinamômetro, concessionária e os outros carros.
    /// </summary>
    public sealed class CareerHubScreen : GameScreen
    {
        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.Career; }
        }

        public override string BackdropShot
        {
            get { return "carreira"; }
        }

        private PerformanceSummary summary;
        private TrackData referenceTrack;

        public override void OnShow()
        {
            if (Career.RefreshGoals()) App.SaveNow();
            GoalsScreen.AnnounceNews(App);
            Refresh();
        }

        private void Refresh()
        {
            summary = null;
            CarBuild build = Profile.ActiveCar;
            CareerEvent next = Career.NextEvent;
            referenceTrack = next != null ? Database.GetTrack(next.trackId) : null;
            if (referenceTrack == null) referenceTrack = Database.tracks[0];
            if (build != null)
                summary = CarPhysicsCalculator.Evaluate(build, referenceTrack, RaceDistance.M201, CategoryRules.Classify(build));
        }

        public override void Draw()
        {
            int level = Career.CurrentLevel;
            App.Header("GARAGEM", Profile.playerName + " · Nível " + level + " de " + CareerEvents.MaxLevel + " — " +
                                  CareerEvents.LevelName(level), true);
            Rect area = ContentArea;
            CarBuild build = Profile.ActiveCar;

            float rightWidth = Mathf.Min(360f, area.width * 0.34f);
            var left = new Rect(area.x, area.y, area.width - rightWidth - 16f, area.height);
            var right = new Rect(left.xMax + 16f, area.y, rightWidth, area.height);

            DrawCar(left, build);
            DrawActions(right, build);
        }

        private void DrawCar(Rect rect, CarBuild build)
        {
            Ui.Panel(rect);
            if (build == null)
            {
                Ui.Label(new Rect(rect.x + 30f, rect.y + 60f, rect.width - 60f, 40f), "Sua garagem está vazia", 26, UiTheme.Text,
                    TextAnchor.MiddleCenter);
                Ui.Label(new Rect(rect.x + 30f, rect.y + 110f, rect.width - 60f, 90f),
                    "Passe na concessionária e escolha o seu primeiro carro. Com " + Money(Profile.money) +
                    " dá para levar um nacional antigo e ainda sobra para as primeiras inscrições — ou, na aba USADOS, " +
                    "um carro melhor e cansado, para consertar aos poucos.", 16, UiTheme.TextDim,
                    TextAnchor.UpperCenter, false);
                return;
            }

            float previewHeight = Mathf.Min(230f, rect.height * 0.38f);
            Ui.Box(new Rect(rect.x, rect.y + 2f, rect.width, previewHeight), UiTheme.PanelDark);
            UiWidgets.DrawCar(Ui, new Rect(rect.x + 30f, rect.y + 22f, rect.width - 60f, previewHeight - 44f), build);

            float y = rect.y + previewHeight + 12f;
            float x = rect.x + 18f;
            float width = rect.width - 36f;
            Ui.Label(new Rect(x, y, width, 32f), build.car.NameWithYear, 24, UiTheme.Text);
            y += 32f;
            Ui.Label(new Rect(x, y, width, 22f), UiWidgets.SpecLine(build, summary), 15, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 24f;

            string category = CategoryRules.HasOfficialCategory(build)
                ? "Categoria nas pistas oficiais: " + CategoryRules.Classify(build).ToLabel()
                : "Sem categoria oficial: nas pistas tratadas corre na regra livre";
            Ui.Label(new Rect(x, y, width, 22f), category, 14, UiTheme.Blue, TextAnchor.MiddleLeft, false);
            y += 30f;

            float half = (width - 24f) * 0.5f;
            var statsRect = new Rect(x, y, half, rect.yMax - y - 12f);
            var wearRect = new Rect(x + half + 24f, y, half, rect.yMax - y - 12f);

            Ui.Label(new Rect(statsRect.x, statsRect.y, statsRect.width, 22f), "PREVISÃO · " + referenceTrack.displayName + " 201 m", 12, UiTheme.Yellow);
            float sy = statsRect.y + 26f;
            RunResult run = summary.predictedRun;
            // Com altura sobrando (computador), o tempo vira número grande e as linhas crescem.
            bool roomy = statsRect.height >= 250f;
            float statRow = roomy ? 28f : 24f;
            int statSize = roomy ? 17 : 15;
            if (roomy)
            {
                UiWidgets.BigRow(Ui, new Rect(statsRect.x, sy, statsRect.width, 38f), "Tempo de pista",
                    run.finished ? Num(run.elapsedTime, 3) + " s" : "não completa", run.finished ? UiTheme.Text : UiTheme.Red);
                sy += 40f;
            }
            else
            {
                UiWidgets.Stat(Ui, new Rect(statsRect.x, sy, statsRect.width, statRow), "Tempo de pista",
                    run.finished ? Num(run.elapsedTime, 3) + " s" : "não completa");
                sy += statRow;
            }

            UiWidgets.Stat(Ui, new Rect(statsRect.x, sy, statsRect.width, statRow), "Velocidade final",
                run.finished ? Num(run.trapSpeedKmh, 1) + " km/h" : "—", UiTheme.Text, statSize);
            sy += statRow;
            UiWidgets.Stat(Ui, new Rect(statsRect.x, sy, statsRect.width, statRow), "Risco por puxada",
                UiWidgets.Percent(summary.breakdown.totalRisk), UiWidgets.RiskColor(summary.breakdown.totalRisk), statSize);
            sy += statRow;
            UiWidgets.Stat(Ui, new Rect(statsRect.x, sy, statsRect.width, statRow), "Combustível",
                FuelDatabase.Get(build.fuel).displayName, UiTheme.Text, statSize);
            sy += statRow + 6f;

            BuildWarning worst = WorstWarning(summary);
            if (worst != null && sy + 40f < statsRect.yMax)
                Ui.Label(new Rect(statsRect.x, sy, statsRect.width, statsRect.yMax - sy), worst.message, roomy ? 15 : 13,
                    UiWidgets.SeverityColor(worst.severity), TextAnchor.UpperLeft, false);

            Ui.Label(new Rect(wearRect.x, wearRect.y, wearRect.width, 22f), "ESTADO DAS PEÇAS", 12, UiTheme.Yellow);
            // Dez grupos de peças: as linhas encolhem se o painel for baixo, para a linha da revisão caber.
            float rowHeight = Mathf.Clamp((wearRect.height - 26f - 26f) / GameEnumExtensions.PartGroupCount, 16f, 27f);
            float used = UiWidgets.ConditionBars(Ui, new Rect(wearRect.x, wearRect.y + 26f, wearRect.width, rowHeight * GameEnumExtensions.PartGroupCount), build, rowHeight);
            int repair = build.GetTotalRepairCost();
            if (repair > 0)
                Ui.Label(new Rect(wearRect.x, wearRect.y + 30f + used, wearRect.width, 22f),
                    (build.HasBrokenPart ? "Carro quebrado · " : "") + "Revisão completa: " + Money(repair), 13,
                    build.HasBrokenPart ? UiTheme.Red : UiTheme.TextDim, TextAnchor.MiddleLeft, false);
        }

        private static BuildWarning WorstWarning(PerformanceSummary summary)
        {
            BuildWarning worst = null;
            if (summary == null || summary.warnings == null) return null;
            for (int i = 0; i < summary.warnings.Count; i++)
                if (worst == null || summary.warnings[i].severity > worst.severity) worst = summary.warnings[i];
            return worst != null && worst.severity >= WarningSeverity.Atencao ? worst : null;
        }

        private void DrawActions(Rect rect, CarBuild build)
        {
            float y = rect.y;
            const float height = 56f;
            const float gap = 8f;
            bool hasCar = build != null;

            if (Ui.Button(new Rect(rect.x, y, rect.width, height + 8f), "CORRER", ButtonKind.Primary, hasCar, 22, icon: UiIcon.Flag))
                App.Push(new EventsScreen());
            y += height + 8f + gap;

            // Treino livre logo abaixo de CORRER: puxada solo, de graça, na pista e distância que quiser.
            if (WideButton(new Rect(rect.x, y, rect.width, height + 8f), "TREINO LIVRE", "Sozinho, de graça, na pista que quiser",
                    UiIcon.Stopwatch, hasCar))
                App.Push(new PracticeScreen());
            y += height + 8f + gap;

            float halfWidth = (rect.width - gap) * 0.5f;
            string goals = "DESAFIOS " + CareerGoals.CountDailyDone(Profile.goals) + "/" + Profile.goals.daily.Count;
            // No celular falta altura: os dois botões dividem uma linha, para o progresso não sumir.
            bool tall = rect.height >= 560f;
            float eventsWidth = tall ? rect.width : halfWidth;
            if (Ui.Button(new Rect(rect.x, y, eventsWidth, height - 8f), tall ? "EVENTOS ESPECIAIS" : "EVENTOS", ButtonKind.Normal, hasCar, 16,
                    icon: UiIcon.Trophy))
                App.Push(new SpecialEventsScreen());
            if (tall) y += height - 8f + gap;
            if (Ui.Button(new Rect(tall ? rect.x : rect.x + halfWidth + gap, y, eventsWidth, height - 8f), tall ? goals + " · CONQUISTAS" : goals,
                    ButtonKind.Normal, true, 16, icon: UiIcon.Check))
                App.Push(new GoalsScreen());
            y += height - 8f + gap;

            if (Ui.Button(new Rect(rect.x, y, halfWidth, height), "OFICINA", ButtonKind.Normal, hasCar, 16, icon: UiIcon.Wrench))
                App.Push(new WorkshopScreen(build, Profile, "OFICINA"));
            if (Ui.Button(new Rect(rect.x + halfWidth + gap, y, halfWidth, height), "DINAMÔMETRO", ButtonKind.Normal, hasCar, 16, icon: UiIcon.Gauge))
                App.Push(new DynoScreen(build, referenceTrack, "Carreira"));
            y += height + gap;

            if (Ui.Button(new Rect(rect.x, y, halfWidth, height), "MEUS CARROS (" + Profile.garage.Count + ")", ButtonKind.Normal,
                    Profile.garage.Count > 0, 15, icon: UiIcon.Garage))
                App.Push(new GarageScreen());
            if (Ui.Button(new Rect(rect.x + halfWidth + gap, y, halfWidth, height), "CONCESSIONÁRIA", hasCar ? ButtonKind.Normal : ButtonKind.Primary, true, 15, icon: UiIcon.Cash))
                App.Push(new DealershipScreen());
            y += height + gap + 4f;

            // ---- rede de segurança
            if (hasCar && Career.CanAskHelp(build))
            {
                if (Ui.Button(new Rect(rect.x, y, rect.width, 46f), "PEDIR SOCORRO AO MECÂNICO", ButtonKind.Success, true, 15, icon: UiIcon.Wrench))
                {
                    App.Confirm("Conserto fiado",
                        "O carro está quebrado e o dinheiro não dá para o conserto. O mecânico remenda de graça, mas a peça " +
                        "volta só com " + Mathf.RoundToInt(EconomyRules.HelpRepairCondition * 100f) + "% de vida: troque assim que puder.",
                        "ACEITAR", AcceptHelp, ButtonKind.Success);
                }

                y += 46f + gap;
            }

            if (Career.CanDoOddJob)
            {
                if (Ui.Button(new Rect(rect.x, y, rect.width, 46f), "FAZER UM BICO (+" + Money(EconomyRules.OddJobPay) + ")", ButtonKind.Success, true, 15, icon: UiIcon.Cash))
                {
                    int earned = Career.DoOddJob();
                    App.MarkDirty();
                    App.Toast("Você lavou uns carros na oficina e ganhou " + Money(earned) + ".", UiTheme.Green);
                }

                y += 46f + gap;
            }

            // ---- progresso
            var progress = new Rect(rect.x, y + 4f, rect.width, rect.yMax - y - 4f);
            if (progress.height < 90f) return;
            Ui.Panel(progress);
            float px = progress.x + 14f;
            float pw = progress.width - 28f;
            float py = progress.y + 10f;
            int level = Career.CurrentLevel;
            Ui.Label(new Rect(px, py, pw, 22f), "PROGRESSO · NÍVEL " + level + " DE " + CareerEvents.MaxLevel, 12, UiTheme.Yellow);
            py += 24f;

            if (Career.CareerCompleted)
            {
                Ui.Label(new Rect(px, py, pw, 44f), "Carreira completa: você é o Rei da Reta. Agora é bater os próprios tempos.", 13,
                    UiTheme.Green, TextAnchor.UpperLeft, false);
                py += 46f;
            }
            else
            {
                int won = Mathf.Min(Career.CountStagesWon(level), CareerEvents.StagesPerLevel);
                Ui.Bar(new Rect(px, py + 4f, pw, 10f), won / (float)CareerEvents.StagesPerLevel, UiTheme.Yellow);
                py += 20f;
                CareerEvent next = Career.NextEvent;
                Ui.Label(new Rect(px, py, pw, 36f),
                    next != null
                        ? "Etapa " + next.stage + " de " + CareerEvents.StagesPerLevel + ": " + next.name
                        : won + " de " + CareerEvents.StagesPerLevel + " etapas vencidas.", 13, UiTheme.TextDim, TextAnchor.UpperLeft, false);
                py += 40f;
            }

            if (py + 66f > progress.yMax) return;
            CareerStats stats = Profile.stats;
            UiWidgets.Stat(Ui, new Rect(px, py, pw, 22f), "Corridas / vitórias", stats.races + " / " + stats.wins, UiTheme.Text, 14);
            py += 22f;
            UiWidgets.Stat(Ui, new Rect(px, py, pw, 22f), "Melhor reação",
                stats.bestReaction >= 0f ? Num(stats.bestReaction, 3) + " s" : "—", UiTheme.Text, 14);
            py += 22f;
            UiWidgets.Stat(Ui, new Rect(px, py, pw, 22f), "Quebras", stats.breakdowns.ToString(), UiTheme.Text, 14);
        }

        /// <summary>Botão largo com ícone, título e uma linha de explicação (como os do menu principal).</summary>
        private bool WideButton(Rect rect, string title, string subtitle, UiIcon icon, bool enabled)
        {
            bool clicked = Ui.Button(rect, "", ButtonKind.Normal, enabled);
            float iconSize = Mathf.Min(34f, rect.height - 22f);
            float mid = rect.y + (rect.height - 3f) * 0.5f;
            float textX = rect.x + 16f + iconSize + 14f;
            float textWidth = rect.xMax - textX - 10f;
            Ui.Icon(new Rect(rect.x + 16f, mid - iconSize * 0.5f, iconSize, iconSize), icon, enabled ? UiTheme.Yellow : UiTheme.TextFaint);
            Ui.Label(new Rect(textX, mid - 26f, textWidth, 28f), title, 22, enabled ? UiTheme.Text : UiTheme.TextFaint);
            Ui.Label(new Rect(textX, mid + 2f, textWidth, 20f), subtitle, 13, enabled ? UiTheme.TextDim : UiTheme.TextFaint,
                TextAnchor.MiddleLeft, false);
            return clicked;
        }

        private void AcceptHelp()
        {
            if (Career.AskHelp(Profile.ActiveCar))
            {
                App.MarkDirty();
                Refresh();
                App.Toast("O mecânico remendou o carro. Dá para correr, mas cuide dessa peça.", UiTheme.Green, 3.5f);
            }
        }
    }

    /// <summary>
    /// Concessionária: os carros novos do catálogo, liberados conforme o nível da carreira, e a loja de
    /// usados, com carros de até um nível acima, gastos, que andam como os novos do nível. A aba
    /// DINHEIRO vende dinheiro do jogo por dinheiro de verdade (<see cref="MoneyStore"/>).
    /// </summary>
    public sealed class DealershipScreen : GameScreen
    {
        private static readonly string[] TabNames = { "NOVOS", "USADOS", "DINHEIRO" };
        private static readonly UiIcon[] TabIcons = { UiIcon.Car, UiIcon.Wrench, UiIcon.Cash };
        private const int MoneyTab = 2;

        private readonly List<CarData> cars = new List<CarData>();
        private UsedCarLotStock usedLot;
        private float scroll;
        private int tab;

        public DealershipScreen(bool usedTab = false)
        {
            tab = usedTab ? 1 : 0;
        }

        public override void OnShow()
        {
            cars.Clear();
            cars.AddRange(Database.AvailableCars);
            cars.Sort((a, b) => a.careerTier != b.careerTier ? a.careerTier.CompareTo(b.careerTier) : a.priceBRL.CompareTo(b.priceBRL));
            usedLot = null;
        }

        public override void Draw()
        {
            if (tab == 1 && usedLot == null) usedLot = Career.GetUsedLot();
            App.Header("CONCESSIONÁRIA", tab == 0
                ? "Os carros saem originais de fábrica — a preparação é com você"
                : tab == 1
                    ? "Usados de até um nível acima: gastos, andam como os novos do nível — o conserto é com você"
                    : "O jogo é de graça: quem quiser adiantar a carreira compra dinheiro do jogo aqui", true);
            Rect area = ContentArea;

            int chosen = Ui.Tabs(new Rect(area.x, area.y, Mathf.Min(area.width, 640f), 40f), TabNames, tab, 6f, TabIcons);
            if (chosen != tab)
            {
                tab = chosen;
                scroll = 0f;
            }

            var list = new Rect(area.x, area.y + 50f, area.width, area.height - 50f);
            if (tab == 0) DrawNewCars(list);
            else if (tab == 1) DrawUsedCars(list);
            else DrawMoneyPacks(list);
        }

        // ---------------------------------------------------------------- dinheiro

        private void DrawMoneyPacks(Rect area)
        {
            IPaymentProvider payments = App.Payments;
            IReadOnlyList<MoneyPack> packs = MoneyStore.Packs;

            Ui.Label(new Rect(area.x, area.y, area.width, 22f),
                "O dinheiro entra na hora na carreira de " + Profile.playerName + " e serve para carro, peça, conserto e inscrição.",
                13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);

            string note = payments.Notice ?? "Pagamento cobrado pela loja do aparelho.";
            Ui.Label(new Rect(area.x, area.yMax - 24f, area.width, 22f), note, 13,
                payments.IsTest ? UiTheme.Orange : UiTheme.TextDim, TextAnchor.MiddleCenter, false);

            // Uma linha por pacote, como as linhas de carro das outras abas: dinheiro à esquerda, preço à direita.
            const float gap = 8f;
            var list = new Rect(area.x, area.y + 30f, area.width, area.height - 30f - 30f);
            float rowHeight = Mathf.Clamp((list.height - (packs.Count - 1) * gap) / packs.Count, 56f, 92f);
            float rowWidth = Mathf.Min(list.width, 1100f);
            for (int i = 0; i < packs.Count; i++)
                DrawMoneyPack(new Rect(list.x, list.y + i * (rowHeight + gap), rowWidth, rowHeight), packs[i], payments);
        }

        private void DrawMoneyPack(Rect rect, MoneyPack pack, IPaymentProvider payments)
        {
            Ui.Panel(rect);
            bool tall = rect.height >= 76f;
            float iconSize = tall ? 44f : 34f;
            Ui.Icon(new Rect(rect.x + 16f, rect.center.y - iconSize * 0.5f, iconSize, iconSize), UiIcon.Cash, UiTheme.Green);

            float buttonWidth = Mathf.Min(170f, rect.width * 0.34f);
            float buttonHeight = Mathf.Min(rect.height - 16f, 52f);
            var button = new Rect(rect.xMax - buttonWidth - 14f, rect.center.y - buttonHeight * 0.5f, buttonWidth, buttonHeight);

            float x = rect.x + 16f + iconSize + 16f;
            float width = button.x - x - 10f;
            float textTop = rect.center.y - (tall ? 28f : 23f);
            Ui.Label(new Rect(x, textTop, width, tall ? 34f : 28f), Money(pack.money), tall ? 28 : 22, UiTheme.Green);
            Ui.Label(new Rect(x, textTop + (tall ? 34f : 28f), width, 18f), pack.name.ToUpperInvariant() + " · dinheiro do jogo", 12,
                UiTheme.TextDim, TextAnchor.MiddleLeft, false);

            string price = payments.PriceLabel(pack);
            if (Ui.Button(button, price, ButtonKind.Primary, payments.Available, tall ? 20 : 17))
            {
                MoneyPack chosen = pack;
                App.Confirm("Comprar " + Money(pack.money) + " do jogo?",
                    "Custa " + price + " em dinheiro de verdade. O dinheiro do jogo entra na carreira de " +
                    Profile.playerName + " e não volta a ser real." +
                    (payments.IsTest ? " Neste build de teste nada é cobrado." : ""),
                    "COMPRAR", () => BuyMoney(chosen));
            }
        }

        private void BuyMoney(MoneyPack pack)
        {
            App.BuyMoneyPack(pack, (ok, error) =>
            {
                App.Toast(error, ok ? UiTheme.Text : UiTheme.Red, 4f);
            });
        }

        // ------------------------------------------------------------------ novos

        private void DrawNewCars(Rect area)
        {
            const float rowHeight = 112f;
            const float gap = 8f;
            int columns = area.width >= 1230f ? 2 : 1;
            float columnWidth = (area.width - 12f - (columns - 1) * gap) / columns;
            int rows = Mathf.CeilToInt(cars.Count / (float)columns);

            Ui.BeginScroll(area, ref scroll, rows * (rowHeight + gap));
            for (int i = 0; i < cars.Count; i++)
            {
                int column = i % columns;
                int row = i / columns;
                DrawCar(new Rect(column * (columnWidth + gap), row * (rowHeight + gap), columnWidth, rowHeight), cars[i]);
            }

            Ui.EndScroll();
        }

        private void DrawCar(Rect rect, CarData car)
        {
            bool unlocked = Career.IsCarUnlocked(car);
            string reason;
            bool canBuy = Career.CanBuyCar(car, out reason);

            Ui.Panel(rect);
            var preview = new Rect(rect.x + 8f, rect.y + 10f, 150f, rect.height - 20f);
            Ui.Box(preview, UiTheme.PanelDark);
            UiWidgets.DrawCar(Ui, new Rect(preview.x + 6f, preview.y + 10f, preview.width - 12f, preview.height - 20f), car);
            if (!unlocked) Ui.Box(preview, new Color(0.05f, 0.06f, 0.08f, 0.72f));

            float x = preview.xMax + 12f;
            float width = rect.xMax - x - 166f;
            Color titleColor = unlocked ? UiTheme.Text : UiTheme.TextFaint;
            string name = car.NameWithYear;
            Ui.Label(new Rect(x, rect.y + 8f, width, 26f), name, name.Length > 27 ? 15 : 18, titleColor);
            Ui.Label(new Rect(x, rect.y + 34f, width, 20f), UiWidgets.FactoryLine(car, true), 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            Ui.Label(new Rect(x, rect.y + 56f, width, rect.height - 62f), car.description, 12, UiTheme.TextFaint, TextAnchor.UpperLeft, false);

            var side = new Rect(rect.xMax - 160f, rect.y + 10f, 150f, rect.height - 20f);
            Ui.Label(new Rect(side.x, side.y, side.width, 28f), Money(car.priceBRL), 19, unlocked ? UiTheme.Green : UiTheme.TextFaint,
                TextAnchor.MiddleRight);
            Ui.Label(new Rect(side.x, side.y + 26f, side.width, 18f), "Nível " + car.careerTier, 12, UiTheme.TextDim, TextAnchor.MiddleRight, false);

            if (Ui.Button(new Rect(side.x, side.yMax - 42f, side.width, 42f), unlocked ? "COMPRAR" : "BLOQUEADO",
                    ButtonKind.Primary, canBuy, 15, icon: UiIcon.Cash))
            {
                CarData chosen = car;
                App.Confirm("Comprar " + car.displayName + "?",
                    "Custa " + Money(car.priceBRL) + ". Vai sobrar " + Money(Profile.money - car.priceBRL) +
                    " para inscrição, combustível e peças.", "COMPRAR", () => Buy(chosen));
            }
            else if (!canBuy && reason != null)
            {
                Ui.Label(new Rect(x, rect.yMax - 24f, rect.xMax - x - 170f, 18f), reason, 12, unlocked ? UiTheme.Orange : UiTheme.TextFaint,
                    TextAnchor.MiddleLeft, false);
            }
        }

        private void Buy(CarData car)
        {
            string reason;
            CarBuild build = Career.BuyCar(car, out reason);
            if (build == null)
            {
                App.Toast(reason, UiTheme.Red);
                return;
            }

            App.SaveNow();
            App.Toast(car.displayName + " na garagem!", UiTheme.Green);
            App.Back();
        }

        // ------------------------------------------------------------------ usados

        private void DrawUsedCars(Rect area)
        {
            string trackLine = usedLot.track != null ? " " + CareerEvents.PlaceOf(usedLot.track) + " " + usedLot.distance.ToLabel() : "";
            string band = usedLot.newSlowest > 0f
                ? "Novos do nível " + usedLot.tier + trackLine + ": " + Num(usedLot.newFastest, 2) + " a " +
                  Num(usedLot.newSlowest, 2) + " s."
                : "";
            int races = Career.UsedLotRacesUntilRefresh;
            Ui.Label(new Rect(area.x, area.y, area.width, 22f),
                band + "  Carros novos na loja em " + races + (races == 1 ? " corrida." : " corridas."), 13, UiTheme.TextDim,
                TextAnchor.MiddleLeft, false);
            area = new Rect(area.x, area.y + 28f, area.width, area.height - 28f);

            List<UsedCarListing> listings = usedLot.listings;
            if (listings.Count == 0)
            {
                Ui.Label(new Rect(area.x, area.y + 40f, area.width, 40f), "A loja está vazia: volte depois de umas corridas.", 18,
                    UiTheme.TextDim, TextAnchor.MiddleCenter);
                return;
            }

            const float rowHeight = 184f;
            const float gap = 8f;
            int columns = area.width >= 1230f ? 2 : 1;
            float columnWidth = (area.width - 12f - (columns - 1) * gap) / columns;
            int rows = Mathf.CeilToInt(listings.Count / (float)columns);

            Ui.BeginScroll(area, ref scroll, rows * (rowHeight + gap));
            for (int i = 0; i < listings.Count; i++)
            {
                int column = i % columns;
                int row = i / columns;
                DrawUsedCar(new Rect(column * (columnWidth + gap), row * (rowHeight + gap), columnWidth, rowHeight), listings[i]);
            }

            Ui.EndScroll();
        }

        private void DrawUsedCar(Rect rect, UsedCarListing listing)
        {
            CarData car = listing.Car;
            string reason;
            bool canBuy = Career.CanBuyUsed(listing, out reason);

            Ui.Panel(rect);
            var preview = new Rect(rect.x + 8f, rect.y + 10f, 150f, rect.height - 20f);
            Ui.Box(preview, UiTheme.PanelDark);
            // O cartão do usado é mais alto que o do novo: o desenho fica com a altura do cartão novo, no meio da caixa.
            float carHeight = Mathf.Min(preview.height - 20f, 72f);
            UiWidgets.DrawCar(Ui, new Rect(preview.x + 6f, preview.center.y - carHeight * 0.5f, preview.width - 12f, carHeight), listing.build);

            float x = preview.xMax + 12f;
            float width = rect.xMax - x - 166f;
            string name = car.NameWithYear;
            Ui.Label(new Rect(x, rect.y + 6f, width, 26f), name, name.Length > 27 ? 15 : 18, UiTheme.Text);
            Ui.Label(new Rect(x, rect.y + 30f, width, 18f), "Vende: " + listing.sellerName + " · " + UsedCarLot.PrepLabel(listing.prep), 12,
                UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            Ui.Label(new Rect(x, rect.y + 48f, width, 18f), listing.conditionNote, 12,
                listing.hasBrokenPart ? UiTheme.Red : UiTheme.Orange, TextAnchor.MiddleLeft, false);

            Ui.Label(new Rect(x, rect.y + 66f, width, 18f), "Problema em: " + UsedCarLot.ProblemList(listing), 12,
                UiTheme.Orange, TextAnchor.MiddleLeft, false);

            // Uma linha por número: em tela larga a coluna do cartão fica estreita para dois lado a lado.
            float sy = rect.y + 88f;
            const float line = 19f;
            float statWidth = Mathf.Min(width, 360f);
            UiWidgets.Stat(Ui, new Rect(x, sy, statWidth, line), listing.hasBrokenPart ? "Tempo (sem a quebra)" : "Tempo como está",
                Num(listing.predictedTime, 2) + " s", UiTheme.Text, 13);
            sy += line;
            UiWidgets.Stat(Ui, new Rect(x, sy, statWidth, line), "Consertando os problemas", Num(listing.repairedTime, 2) + " s",
                UiTheme.Green, 13);
            sy += line;
            UiWidgets.Stat(Ui, new Rect(x, sy, statWidth, line), "Risco por puxada", UiWidgets.Percent(listing.riskPerRun),
                UiWidgets.RiskColor(listing.riskPerRun), 13);
            sy += line;
            UiWidgets.Stat(Ui, new Rect(x, sy, statWidth, line), "Conserto dos problemas", Money(listing.problemRepairCost),
                UiTheme.Text, 13);

            var side = new Rect(rect.xMax - 160f, rect.y + 10f, 150f, rect.height - 20f);
            Ui.Label(new Rect(side.x, side.y, side.width, 28f), Money(listing.price), 19, UiTheme.Green, TextAnchor.MiddleRight);
            Ui.Label(new Rect(side.x, side.y + 26f, side.width, 18f), "Novo: " + Money(car.priceBRL), 12, UiTheme.TextDim,
                TextAnchor.MiddleRight, false);
            Ui.Label(new Rect(side.x, side.y + 44f, side.width, 18f), "Nível " + car.careerTier, 12, UiTheme.TextFaint,
                TextAnchor.MiddleRight, false);
            int total = listing.price + listing.problemRepairCost;
            Ui.Label(new Rect(side.x - 40f, side.y + 66f, side.width + 40f, 18f), "Pronto para correr: " + Money(total), 12,
                Profile.money >= total ? UiTheme.Green : UiTheme.Orange, TextAnchor.MiddleRight, false);

            if (Ui.Button(new Rect(side.x, side.yMax - 42f, side.width, 42f), "COMPRAR", ButtonKind.Primary, canBuy, 15, icon: UiIcon.Cash))
            {
                UsedCarListing chosen = listing;
                App.Confirm("Comprar " + car.displayName + " usado?",
                    "Custa " + Money(listing.price) + " e vem como está" +
                    (listing.hasBrokenPart ? ", parado (" + UsedCarLot.BrokenLabel(listing.brokenSlot) + ")" : "") +
                    ". Problema em " + UsedCarLot.ProblemList(listing) + ": o conserto sai por " +
                    Money(listing.problemRepairCost) + " (a revisão completa, por " + Money(listing.repairCost) + "). Vai sobrar " +
                    Money(Profile.money - listing.price) +
                    (Profile.money - listing.price >= listing.problemRepairCost ? ", dá para consertar." : ", não dá para o conserto ainda."),
                    "COMPRAR", () => BuyUsed(chosen));
            }
            else if (!canBuy && reason != null)
            {
                Ui.Label(new Rect(side.x - 60f, side.yMax - 64f, side.width + 60f, 18f), reason, 12, UiTheme.Orange,
                    TextAnchor.MiddleRight, false);
            }
        }

        private void BuyUsed(UsedCarListing listing)
        {
            string reason;
            CarBuild build = Career.BuyUsed(listing, out reason);
            if (build == null)
            {
                App.Toast(reason, UiTheme.Red);
                return;
            }

            App.SaveNow();
            App.Toast(listing.Car.displayName + " usado na garagem! Passe na oficina para o conserto.", UiTheme.Green, 3.5f);
            App.Back();
        }
    }

    /// <summary>Os carros do jogador: escolher qual corre e vender os que sobram.</summary>
    public sealed class GarageScreen : GameScreen
    {
        private float scroll;

        public override void Draw()
        {
            App.Header("MEUS CARROS", "Escolha o carro que vai para a pista", true);
            Rect area = ContentArea;
            List<CarBuild> garage = Profile.garage;

            const float rowHeight = 116f;
            const float gap = 8f;
            Ui.BeginScroll(area, ref scroll, garage.Count * (rowHeight + gap));
            float width = area.width - 12f;
            for (int i = 0; i < garage.Count; i++)
                DrawCar(new Rect(0f, i * (rowHeight + gap), width, rowHeight), garage[i]);
            Ui.EndScroll();
        }

        private void DrawCar(Rect rect, CarBuild build)
        {
            bool active = Profile.ActiveCar == build;
            Ui.Panel(rect);
            if (active) Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height), UiTheme.Yellow);

            var preview = new Rect(rect.x + 14f, rect.y + 10f, 190f, rect.height - 20f);
            Ui.Box(preview, UiTheme.PanelDark);
            UiWidgets.DrawCar(Ui, new Rect(preview.x + 8f, preview.y + 10f, preview.width - 16f, preview.height - 20f), build);

            float x = preview.xMax + 16f;
            float width = rect.xMax - x - 380f;
            Ui.Label(new Rect(x, rect.y + 10f, width, 26f), build.car.NameWithYear + (active && width >= 400f ? "  ·  SELECIONADO" : ""), 19,
                active ? UiTheme.Yellow : UiTheme.Text);

            string parts = build.HasTurbo ? "Turbo" : "Aspirado";
            parts += " · Pneu " + build.TireType.ToLabel() + " · " + FuelDatabase.Get(build.fuel).displayName;
            Ui.Label(new Rect(x, rect.y + 38f, width, 20f), parts, 13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);

            float worst = 1f;
            for (int i = 0; i < GameEnumExtensions.PartSlotCount; i++) worst = Mathf.Min(worst, build.GetCondition((PartSlot)i));
            Ui.Label(new Rect(x, rect.y + 62f, 150f, 20f), "Peça mais gasta", 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            Ui.Bar(new Rect(x + 120f, rect.y + 67f, Mathf.Min(180f, width - 180f), 10f), worst, UiTheme.Health(worst));
            Ui.Label(new Rect(x, rect.y + 84f, width, 20f),
                build.HasBrokenPart ? "QUEBRADO — conserto " + Money(build.GetTotalRepairCost()) : "Valor de venda: " + Money(Career.GetSaleValue(build)),
                12, build.HasBrokenPart ? UiTheme.Red : UiTheme.TextFaint, TextAnchor.MiddleLeft, false);

            float bx = rect.xMax - 366f;
            float by = rect.y + rect.height * 0.5f - 24f;
            if (Ui.Button(new Rect(bx, by, 150f, 48f), active ? "SELECIONADO" : "SELECIONAR", ButtonKind.Primary, !active, 15, icon: UiIcon.Check))
            {
                Career.SelectCar(build);
                App.MarkDirty();
            }

            if (Ui.Button(new Rect(bx + 158f, by, 96f, 48f), "OFICINA", ButtonKind.Normal, true, 14, icon: UiIcon.Wrench))
                App.Push(new WorkshopScreen(build, Profile, "OFICINA"));

            string reason;
            bool canSell = Career.CanSellCar(build, out reason);
            if (Ui.Button(new Rect(bx + 262f, by, 96f, 48f), "VENDER", ButtonKind.Danger, canSell, 14, icon: UiIcon.Cash))
            {
                CarBuild chosen = build;
                App.Confirm("Vender " + build.car.displayName + "?",
                    "Você recebe " + Money(Career.GetSaleValue(build)) + " pelo carro com as peças montadas e as guardadas dele. " +
                    "Não dá para desfazer.", "VENDER", () => Sell(chosen), ButtonKind.Danger);
            }
        }

        private void Sell(CarBuild build)
        {
            string reason;
            int value = Career.GetSaleValue(build);
            if (Career.SellCar(build, out reason))
            {
                App.SaveNow();
                App.Toast("Vendido por " + Money(value) + ".", UiTheme.Green);
            }
            else
            {
                App.Toast(reason, UiTheme.Red);
            }
        }
    }

    /// <summary>
    /// As etapas da carreira, por nível: oito em sequência (quatro na rua, quatro em pista tratada).
    /// Mostra a inscrição, o prêmio, o adversário montado para o carro do jogador e por que o carro
    /// pode (ou não) entrar.
    /// </summary>
    public sealed class EventsScreen : GameScreen
    {
        private int level;
        private CareerEvent selected;
        private float scroll;

        // O adversário dá muitas contas de física (monta e acerta vários carros): feito uma vez por etapa/carro,
        // aos pedaços, uns milissegundos por quadro, com a tela mostrando "procurando" e o quanto já foi.
        private CareerRival rival;
        private CareerEvent rivalFor;
        private string rivalCarKey;
        private RivalSearch rivalSearch;
        private CareerEvent searchFor;
        private string searchCarKey;

        /// <summary>Tempo da procura do adversário por quadro (s): o resto do quadro fica para a tela.</summary>
        private const float RivalSliceSec = 0.012f;

        public override void Update(float deltaTime)
        {
            if (rivalSearch == null) return;
            float until = Time.realtimeSinceStartup + RivalSliceSec;
            bool more;
            do more = rivalSearch.Step();
            while (more && Time.realtimeSinceStartup < until);
            if (more) return;
            rival = rivalSearch.Rival;
            rivalFor = searchFor;
            rivalCarKey = searchCarKey;
            rivalSearch = null;
        }

        public override void OnShow()
        {
            if (level == 0) level = Career.CurrentLevel;
            if (selected == null || selected.level != level) SelectDefault();
            rivalFor = null; // a oficina pode ter mexido no carro
            rivalSearch = null;
        }

        private void SelectDefault()
        {
            CareerEvent next = Career.NextEvent;
            selected = next != null && next.level == level ? next : Career.GetStage(level, 1);
            scroll = 0f;
        }

        public override void Draw()
        {
            App.Header("CARREIRA", "Nível " + level + " — " + CareerEvents.LevelName(level) + " · " +
                                    Career.CountStagesWon(level) + " de " + CareerEvents.StagesPerLevel + " etapas", true);
            Rect area = ContentArea;

            // ---- níveis
            var labels = new string[CareerEvents.MaxLevel];
            for (int i = 0; i < labels.Length; i++) labels[i] = (i + 1) + " · " + CareerEvents.LevelName(i + 1).ToUpper();
            float tabHeight = 40f;
            float tabWidth = (area.width - 6f * (labels.Length - 1)) / labels.Length;
            for (int i = 0; i < labels.Length; i++)
            {
                bool open = i + 1 <= Career.CurrentLevel;
                var tab = new Rect(area.x + i * (tabWidth + 6f), area.y, tabWidth, tabHeight);
                if (Ui.Button(tab, tabWidth < 150f ? (i + 1).ToString() : labels[i], i + 1 == level ? ButtonKind.Selected : ButtonKind.Normal, open, 12))
                {
                    level = i + 1;
                    SelectDefault();
                }
            }

            float top = area.y + tabHeight + 12f;
            float detailWidth = Mathf.Min(430f, area.width * 0.40f);
            var list = new Rect(area.x, top, area.width - detailWidth - 14f, area.yMax - top);
            var detail = new Rect(list.xMax + 14f, top, detailWidth, area.yMax - top);

            List<CareerEvent> events = Career.GetEvents(level);
            const float gap = 6f;
            // Oito etapas: as linhas encolhem para caber sem rolar sempre que der.
            float rowHeight = Mathf.Clamp((list.height - (events.Count - 1) * gap) / Mathf.Max(1, events.Count), 62f, 92f);
            Ui.BeginScroll(list, ref scroll, events.Count * (rowHeight + gap));
            for (int i = 0; i < events.Count; i++)
                DrawEvent(new Rect(0f, i * (rowHeight + gap), list.width - 12f, rowHeight), events[i]);
            Ui.EndScroll();

            if (selected != null) DrawDetail(detail, selected);
        }

        private void DrawEvent(Rect rect, CareerEvent careerEvent)
        {
            string lockReason;
            bool unlocked = Career.IsEventUnlocked(careerEvent, out lockReason);
            bool isSelected = careerEvent == selected;
            TrackData track = Database.GetTrack(careerEvent.trackId);
            int wins = Profile.GetWins(careerEvent.id);

            Ui.Box(rect, isSelected ? UiTheme.PanelLight : UiTheme.Panel);
            Ui.Box(new Rect(rect.x, rect.y, 5f, rect.height),
                careerEvent.IsFinal ? UiTheme.Red : (careerEvent.street ? UiTheme.Orange : UiTheme.Blue));
            if (isSelected) Ui.Outline(rect, UiTheme.Yellow, 2f);

            float x = rect.x + 18f;
            float width = rect.width - 210f;
            Color nameColor = unlocked ? UiTheme.Text : UiTheme.TextFaint;
            Ui.LabelLine(new Rect(x, rect.y + 6f, width, 24f), "ETAPA " + careerEvent.stage + " · " + careerEvent.name, 17, nameColor);
            Ui.LabelLine(new Rect(x, rect.y + 30f, width, 20f),
                track.displayName + " · " + careerEvent.distance.ToLabel() + " · " + (careerEvent.street ? "rua, sem preparo" : "pista tratada"), 13,
                UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            if (rect.height >= 72f)
                Ui.LabelLine(new Rect(x, rect.y + 50f, width, rect.height - 54f), unlocked ? careerEvent.description : lockReason, 12,
                    unlocked ? UiTheme.TextFaint : UiTheme.Orange, TextAnchor.UpperLeft, false);

            // Prêmio, inscrição e situação: na linha encolhida (62 de altura) as três sobem e ficam mais juntas,
            // senão a última passa da borda de baixo.
            float sx = rect.xMax - 186f;
            bool tight = rect.height < 72f;
            float prizeY = rect.y + (tight ? 2f : 6f);
            float feeY = rect.y + (tight ? 24f : 30f);
            float stateY = rect.y + (tight ? 40f : 48f);
            Ui.Label(new Rect(sx, prizeY, 172f, 24f), Money(Career.GetPrize(careerEvent)), 18, unlocked ? UiTheme.Green : UiTheme.TextFaint,
                TextAnchor.MiddleRight);
            Ui.Label(new Rect(sx, feeY, 172f, 18f), "Inscrição " + Money(careerEvent.entryFee), 12, UiTheme.TextDim, TextAnchor.MiddleRight, false);
            Ui.Label(new Rect(sx, stateY, 172f, 18f), wins > 0 ? "Vencida " + wins + "x" : (unlocked ? "A vencer" : "Fechada"), 12,
                wins > 0 ? UiTheme.Green : UiTheme.TextFaint, TextAnchor.MiddleRight);

            if (Ui.Clicked(rect) && careerEvent != selected) selected = careerEvent;
        }

        private void DrawDetail(Rect rect, CareerEvent careerEvent)
        {
            CarBuild build = Profile.ActiveCar;
            TrackData track = Database.GetTrack(careerEvent.trackId);
            Rect inner = Ui.Panel(rect, ("Etapa " + careerEvent.stage + " · " + careerEvent.name).ToUpper());
            float y = inner.y;
            float w = inner.width;

            Ui.Label(new Rect(inner.x, y, w, 20f), UiWidgets.TrackLine(track), 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 26f;

            // ---- adversário
            Ui.Box(new Rect(inner.x, y, w, 104f), UiTheme.PanelDark);
            Ui.Label(new Rect(inner.x + 142f, y + 4f, w - 148f, 20f), "ADVERSÁRIO", 11, UiTheme.Yellow);
            CareerRival current = RivalFor(careerEvent, build);
            if (current != null)
            {
                UiWidgets.DrawCar(Ui, new Rect(inner.x + 6f, y + 16f, 126f, 64f), current.build);
                Ui.LabelLine(new Rect(inner.x + 142f, y + 27f, w - 148f, 24f), current.name, 17, UiTheme.Text);
                Ui.LabelLine(new Rect(inner.x + 142f, y + 53f, w - 148f, 17f), current.car.NameWithYear + " · " + current.prep.ToLabel() + (current.worn ? " · cansado" : ""), 12,
                    UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                Ui.LabelLine(new Rect(inner.x + 142f, y + 73f, w - 148f, 17f), "Piloto " + CareerEvents.SkillLabel(current.skill), 12,
                    UiTheme.Orange, TextAnchor.MiddleLeft, false);
            }
            else
            {
                Ui.Label(new Rect(inner.x + 142f, y + 24f, w - 148f, 60f),
                    build == null ? "Compre um carro para ver contra quem vai correr."
                    : rivalFor == careerEvent ? "Nenhum adversário para este carro."
                    : "Procurando um carro à altura do seu... " + SearchPercent() + "%", 13,
                    UiTheme.TextDim, TextAnchor.UpperLeft, false);
            }

            y += 114f;

            // ---- custos
            int fuelCost = EconomyRules.RunConsumablesCost(build);
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Inscrição", Money(careerEvent.entryFee), UiTheme.Text, 14);
            y += 22f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), build != null && EconomyRules.NitroRefillCost(build) > 0 ? "Combustível e nitro" : "Combustível da puxada",
                Money(fuelCost), UiTheme.Text, 14);
            y += 22f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Prêmio se vencer", Money(Career.GetPrize(careerEvent)), UiTheme.Green, 14);
            y += 22f;
            if (build != null)
            {
                string category = careerEvent.street ? "Livre — racha de rua"
                    : CareerManager.RunsOpenRules(careerEvent, build) ? "Sem categoria oficial — regra livre"
                    : CareerManager.ResolveCategory(careerEvent, build).ToLabel();
                UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Sua categoria", category, UiTheme.Blue, 13);
                y += 22f;
            }

            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Ritmo do nível", careerEvent.levelClass.ToLabel(), UiTheme.TextDim, 13);
            y += 26f;

            Ui.Label(new Rect(inner.x, y, w, 40f), PaceNote(careerEvent, current), 12,
                current != null && current.playerBelowPace ? UiTheme.Orange : UiTheme.TextFaint, TextAnchor.UpperLeft, false);

            // ---- inscrição
            string reason;
            bool canEnter = Career.CanEnter(careerEvent, build, out reason) && current != null;
            var button = new Rect(inner.x, rect.yMax - 66f, w, 54f);
            if (!canEnter && reason != null)
            {
                float height = Ui.TextHeight(reason, 13, w, false);
                Ui.Label(new Rect(inner.x, button.y - height - 8f, w, height), reason, 13, UiTheme.Orange, TextAnchor.UpperLeft, false);
            }

            if (Ui.Button(button, canEnter ? "CORRER  ·  " + Money(careerEvent.entryFee + fuelCost) : "NÃO PODE ENTRAR",
                    ButtonKind.Primary, canEnter, 18, icon: UiIcon.Flag))
                Enter(careerEvent);
        }

        /// <summary>O adversário da etapa: calculado um quadro depois de pedido, e guardado enquanto o carro não muda.</summary>
        private CareerRival RivalFor(CareerEvent careerEvent, CarBuild build)
        {
            if (build == null) return null;
            string carKey = build.instanceId + "|" + build.car.id;
            if (rivalFor == careerEvent && rivalCarKey == carKey) return rival;

            // Este quadro mostra "procurando"; a conta anda no Update, aos pedaços.
            if (rivalSearch != null && searchFor == careerEvent && searchCarKey == carKey) return null;
            rivalSearch = Career.StartRivalSearch(careerEvent, build);
            searchFor = careerEvent;
            searchCarKey = carKey;
            if (rivalSearch != null) return null;

            rival = null; // sem pista ou sem carro: não há o que procurar
            rivalFor = careerEvent;
            rivalCarKey = carKey;
            return null;
        }

        private int SearchPercent()
        {
            return rivalSearch != null ? Mathf.RoundToInt(Mathf.Clamp01(rivalSearch.Progress) * 100f) : 0;
        }

        /// <summary>
        /// A folga do jogador na etapa, ou o aviso de que o carro dele não acompanha o ritmo. Sem os tempos
        /// previstos: quanto cada um anda se descobre na pista.
        /// </summary>
        private static string PaceNote(CareerEvent careerEvent, CareerRival rival)
        {
            if (rival == null || rival.stageTime <= 0f)
                return "Seu carro tem " + Num(careerEvent.playerEdge * 100f, 1) + "% de folga nesta etapa.";
            if (rival.playerBelowPace)
                return "Seu carro não acompanha o ritmo desta etapa: o adversário anda mais. Prepare o carro na oficina.";
            return "Seu carro acompanha o ritmo da etapa e tem " + Num(careerEvent.playerEdge * 100f, 1) +
                   "% de folga: o resto é reação, largada e trocas. Correu de novo, vem outro carro.";
        }

        private void Enter(CareerEvent careerEvent)
        {
            string reason;
            CareerRace race = Career.EnterEvent(careerEvent, App.NextSeed(), Settings.autoShift, out reason);
            if (race == null)
            {
                App.Toast(reason, UiTheme.Red);
                return;
            }

            App.ApplyRaceSettings(race.setup);
            App.SaveNow(); // inscrição paga: fechar o jogo no meio da corrida não devolve o dinheiro
            App.Push(RaceScreen.ForCareer(race));
        }
    }

    /// <summary>Fechamento de uma corrida da carreira: dinheiro, desgaste, quebras e o que foi liberado.</summary>
    public sealed class PostRaceScreen : GameScreen
    {
        private readonly CareerRace race;
        private readonly RaceOutcome outcome;

        private float shownAt;

        public PostRaceScreen(CareerRace race, RaceOutcome outcome)
        {
            this.race = race;
            this.outcome = outcome;
        }

        public override void OnShow()
        {
            shownAt = Time.unscaledTime;
            if (outcome.net > 0) App.Sound.Play(Sfx.Cash);
        }

        public override void OnBack()
        {
            App.Back();
        }

        public override void OnConfirm()
        {
            App.Back();
        }

        public override void Draw()
        {
            App.Header(outcome.won ? "VITÓRIA" : "DERROTA", race.careerEvent.name + " · " + outcome.headline, true, false);
            Rect area = ContentArea;
            CarBuild build = race.setup.playerBuild;

            // Os dois painéis ocupam a altura toda; os botões ficam no pé do painel da direita.
            float half = (area.width - 16f) * 0.5f;
            var moneyRect = new Rect(area.x, area.y, half, area.height);
            var carRect = new Rect(area.x + half + 16f, area.y, half, area.height);

            // ---- dinheiro: o carro e o saldo em destaque, depois a conta linha a linha
            Rect inner = Ui.Panel(moneyRect, "CAIXA DA CORRIDA");
            float y = inner.y;
            const int moneyRows = 3;
            float heroHeight = Mathf.Clamp(inner.height - moneyRows * 30f - 150f, 84f, 190f);
            var hero = new Rect(inner.x, y, inner.width, heroHeight);
            Ui.Box(hero, UiTheme.PanelDark);
            Ui.Box(new Rect(hero.x, hero.y, hero.width, 3f), outcome.won ? UiTheme.Green : UiTheme.Red);
            float carWidth = hero.width * 0.46f;
            UiWidgets.DrawCar(Ui, new Rect(hero.x + 10f, hero.y + 12f, carWidth - 14f, hero.height - 22f), build);
            var saldo = new Rect(hero.x + carWidth, hero.y, hero.width - carWidth - 14f, hero.height);
            // O saldo conta de zero até o valor: dá para ver o dinheiro entrando (ou saindo).
            int net = Mathf.RoundToInt(outcome.net * Ease.OutCubic(Ease.Progress(shownAt, App.Feel.moneyCountSeconds)));
            float mid = saldo.y + saldo.height * 0.5f;
            Ui.Label(new Rect(saldo.x, mid - 44f, saldo.width, 20f), "SALDO DA CORRIDA", 12, UiTheme.TextDim, TextAnchor.MiddleRight);
            Ui.Label(new Rect(saldo.x, mid - 24f, saldo.width, 44f), (outcome.net >= 0 ? "+" : "−") + Money(Mathf.Abs(net)), 34,
                outcome.net >= 0 ? UiTheme.Green : UiTheme.Red, TextAnchor.MiddleRight);
            Ui.Label(new Rect(saldo.x, mid + 22f, saldo.width, 20f), "Caixa agora: " + Money(outcome.moneyAfter), 13, UiTheme.Text,
                TextAnchor.MiddleRight, false);
            y += heroHeight + 10f;

            MoneyRow(inner, ref y, "Prêmio" + (outcome.won && !outcome.firstWin ? " (revanche)" : ""), outcome.prize);
            MoneyRow(inner, ref y, "Inscrição", -outcome.entryFee);
            MoneyRow(inner, ref y, "Combustível", -outcome.fuelCost);
            y += 8f;

            DrawGoalNews(inner, ref y);
            if (outcome.newBestTime)
                Notice(inner, ref y, "Novo recorde pessoal nesta pista!", UiTheme.Blue);
            if (outcome.stageCleared && outcome.unlockedLevel == 0 && !outcome.careerCompleted)
            {
                CareerEvent next = Career.GetStage(race.careerEvent.level, race.careerEvent.stage + 1);
                if (next != null)
                    Notice(inner, ref y, "Etapa " + race.careerEvent.stage + " vencida! Próxima: etapa " + next.stage + " — " + next.name + ".",
                        UiTheme.Green);
            }
            if (outcome.unlockedLevel > 0)
                Notice(inner, ref y, "NÍVEL " + outcome.unlockedLevel + " LIBERADO — " + CareerEvents.LevelName(outcome.unlockedLevel) +
                                     ": adversários mais experientes e carros novos na concessionária. O ritmo do nível é o da " +
                                     CareerEvents.LevelClass(outcome.unlockedLevel).ToLabel() + ".", UiTheme.Yellow);
            if (outcome.careerCompleted)
                Notice(inner, ref y, "Você é o Rei da Reta. A carreira está completa!", UiTheme.Yellow);
            if (!outcome.won && Career.CanDoOddJob)
                Notice(inner, ref y, "O caixa está baixo: na garagem dá para fazer um bico.", UiTheme.TextDim);

            // ---- carro: as barras se espalham pela altura que sobra acima dos avisos e dos botões
            inner = Ui.Panel(carRect, "O QUE A PUXADA GASTOU");
            y = inner.y;
            const float buttonHeight = 54f;
            string failureText = outcome.failure != FailureType.None
                ? "Quebra: " + outcome.failure.ToLabel() + ". O carro não corre até consertar." : null;
            string repairText = outcome.repairCost > 0 ? "Revisão completa na oficina: " + Money(outcome.repairCost) + "." : null;
            float noticesHeight = 0f;
            if (failureText != null) noticesHeight += Ui.TextHeight(failureText, 14, inner.width - 16f) + 18f;
            if (repairText != null) noticesHeight += Ui.TextHeight(repairText, 14, inner.width - 16f) + 18f;
            int groups = GameEnumExtensions.PartGroupCount;
            float rowHeight = Mathf.Clamp((inner.height - buttonHeight - 16f - noticesHeight) / groups, 22f, 46f);
            int labelSize = rowHeight >= 34f ? 16 : 14;
            // Um grupo por linha (motor, cabeçote...), mostrando o componente mais gasto dele.
            for (int i = 0; i < groups; i++)
            {
                var partGroup = (PartGroup)i;
                float before = UiWidgets.GroupCondition(partGroup, s => outcome.conditionBefore[(int)s]);
                float after = UiWidgets.GroupCondition(partGroup, s => outcome.conditionAfter[(int)s]);
                Ui.Label(new Rect(inner.x, y, inner.width * 0.34f, rowHeight), partGroup.ShortLabel(), labelSize, UiTheme.TextDim,
                    TextAnchor.MiddleLeft, false);
                float barHeight = rowHeight >= 34f ? 14f : 10f;
                var bar = new Rect(inner.x + inner.width * 0.34f, y + (rowHeight - barHeight) * 0.5f, inner.width * 0.36f, barHeight);
                Ui.Bar(bar, before, UiTheme.WithAlpha(UiTheme.Red, 0.8f)); // a ponta vermelha é o que se perdeu
                Ui.Box(new Rect(bar.x, bar.y, bar.width * Mathf.Clamp01(after), bar.height), UiTheme.Health(after));
                string text = after <= 0f
                    ? "QUEBROU"
                    : Mathf.RoundToInt(after * 100f) + "%" + (before - after > 0.0005f ? "  (−" + Num((before - after) * 100f, 1) + ")" : "");
                Ui.Label(new Rect(bar.xMax + 6f, y, inner.xMax - bar.xMax - 6f, rowHeight), text, labelSize - 1,
                    after <= 0f ? UiTheme.Red : UiTheme.Text, TextAnchor.MiddleRight);
                y += rowHeight;
            }

            y += 8f;
            if (failureText != null) Notice(inner, ref y, failureText, UiTheme.Red);
            if (repairText != null) Notice(inner, ref y, repairText, outcome.hasBrokenPart ? UiTheme.Orange : UiTheme.TextDim);

            // ---- botões
            float by = inner.yMax - buttonHeight;
            float workshopWidth = Mathf.Min(230f, inner.width * 0.44f);
            if (Ui.Button(new Rect(inner.x, by, workshopWidth, buttonHeight), "IR PARA A OFICINA", ButtonKind.Normal, true, 15, icon: UiIcon.Wrench))
                App.Replace(new WorkshopScreen(build, Profile, "OFICINA"));
            if (Ui.Button(new Rect(inner.x + workshopWidth + 10f, by, inner.width - workshopWidth - 10f, buttonHeight), "CONTINUAR",
                    ButtonKind.Primary, icon: UiIcon.Play))
                App.Back();
        }

        /// <summary>Desafios e conquistas que a corrida fechou: até dois por extenso, mais que isso numa linha só.</summary>
        private void DrawGoalNews(Rect inner, ref float y)
        {
            List<GoalNews> news = outcome.goalNews;
            if (news.Count <= 2)
            {
                for (int i = 0; i < news.Count; i++)
                    Notice(inner, ref y, news[i].text + " (+" + Money(news[i].reward) + ")", UiTheme.Green);
                return;
            }

            int total = 0;
            for (int i = 0; i < news.Count; i++) total += news[i].reward;
            Notice(inner, ref y, news.Count + " desafios e conquistas fechados: +" + Money(total) + ". Veja em DESAFIOS, na garagem.",
                UiTheme.Green);
        }

        private void MoneyRow(Rect inner, ref float y, string label, int value)
        {
            Ui.Label(new Rect(inner.x, y, inner.width * 0.6f, 28f), label, 15, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            string text = value == 0 ? "—" : (value > 0 ? "+" : "−") + Money(Mathf.Abs(value));
            Ui.Label(new Rect(inner.x, y, inner.width, 28f), text, 17, value > 0 ? UiTheme.Green : (value < 0 ? UiTheme.Red : UiTheme.TextFaint),
                TextAnchor.MiddleRight);
            y += 30f;
        }

        private void Notice(Rect inner, ref float y, string text, Color color)
        {
            float height = Ui.TextHeight(text, 14, inner.width - 16f) + 12f;
            if (y + height > inner.yMax + 8f) return;
            Ui.Box(new Rect(inner.x, y, inner.width, height), UiTheme.PanelDark);
            Ui.Box(new Rect(inner.x, y, 4f, height), color);
            Ui.Label(new Rect(inner.x + 12f, y, inner.width - 16f, height), text, 14, color);
            y += height + 6f;
        }
    }
}
