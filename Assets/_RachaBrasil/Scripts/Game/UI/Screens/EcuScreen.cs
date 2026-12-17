using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using RachaBrasil.Tuning;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// A tela da injeção programável, no jeito do painel de um módulo de arrancada: menu em
    /// blocos, listas de funções e o editor de mapa com o gráfico de barras (o ponto selecionado em
    /// vermelho, a faixa de potência marcada em amarelo), os botões < − + > e o SALVAR / CANCELAR.
    ///
    /// Mexer num mapa já muda o carro (o resumo à direita acompanha); CANCELAR volta como estava
    /// quando o mapa foi aberto. Toda a regra fica em <see cref="TuningManager"/> e na física
    /// (<c>CarPhysicsCalculator.Ecu.cs</c>); aqui é só desenho.
    /// </summary>
    public sealed class EcuScreen : GameScreen
    {
        private enum Page
        {
            Menu,
            List,
            Table,
            Params
        }

        private enum Editor
        {
            FuelRpm,
            FuelBoost,
            IgnitionRpm,
            IgnitionBoost,
            IgnitionQuick,
            TwoStep,
            TimeTiming,
            TimeRpm,
            TractionTarget,
            TractionAction,
            BoostMap,
            BoostByGear,
            RevLimit,
            ShiftLight
        }

        private sealed class MenuEntry
        {
            public string title;
            public string description;
            public Editor editor;
            public bool isTable;
            public bool locked;
            public string lockedReason;
        }

        /// <summary>Uma tabela 1D editável (um eixo, uma linha de valores, até duas linhas de leitura).</summary>
        private sealed class TableDef
        {
            public string title;
            public string help;
            public string axisUnit;
            public string[] axisLabels;
            public Func<int, float> get;
            public Action<int, float> set;
            /// <summary>Somado ao valor só para mostrar (ponto absoluto = mapa padrão + compensação).</summary>
            public Func<int, float> displayBase;
            public Func<int, string> cellText;
            public Func<int, bool> cellEnabled;
            public float min;
            public float max;
            public float step;
            public int decimals;
            public string unit;
            public bool signedText;
            public int markerCell = -1;
            public string markerLabel;
            public string readoutLabel;
            public Func<int, string> readout;
            public Func<int, Color> readoutColor;
            public string readout2Label;
            public Func<int, string> readout2;
            public Func<int, Color> readout2Color;
            public string toggleLabel;
            public Func<bool> getToggle;
            public Action<bool> setToggle;
            public string resetCellLabel;
            public Action<int> resetCell;
            public bool allowShiftAll = true;
        }

        private sealed class ParamDef
        {
            public string label;
            public string hint;
            public Func<float> get;
            public Action<float> set;
            public float min;
            public float max;
            public float step;
            public Func<float, string> format;
            public bool enabled = true;
            public string disabledReason;
            public bool danger;
        }

        private static readonly string[] CategoryTitles =
            { "MAPAS DE INJEÇÃO", "MAPAS DE IGNIÇÃO", "FUNÇÕES DE ARRANCADA", "CONTROLE DE PRESSÃO", "LIMITADOR E SHIFT" };

        private static readonly string[] CategoryHints =
        {
            "Combustível por rotação e por pressão",
            "Ponto por rotação, pressão e ajuste rápido",
            "2-step, compensações por tempo, controle de tração",
            "Pressão do mapa e pressão por marcha",
            "Corte de giro e shift light por marcha"
        };

        private static readonly Color ScreenBack = new Color(0.025f, 0.030f, 0.040f, 1f);
        private static readonly Color Bezel = new Color(0.13f, 0.14f, 0.16f, 1f);
        private static readonly Color Grid = new Color(1f, 1f, 1f, 0.06f);
        private static readonly Color BarColor = new Color(0.24f, 0.55f, 0.95f, 1f);
        private static readonly Color BarLocked = new Color(0.30f, 0.32f, 0.38f, 1f);
        private static readonly Color Selected = new Color(0.92f, 0.22f, 0.20f, 1f);
        private static readonly Color[] TileColors =
        {
            new Color(0.16f, 0.42f, 0.70f, 1f),
            new Color(0.70f, 0.38f, 0.12f, 1f),
            new Color(0.62f, 0.16f, 0.18f, 1f),
            new Color(0.18f, 0.52f, 0.36f, 1f),
            new Color(0.42f, 0.30f, 0.62f, 1f),
            new Color(0.32f, 0.34f, 0.40f, 1f),
            new Color(0.10f, 0.55f, 0.58f, 1f)
        };

        private readonly TuningManager workshop;
        private readonly CarBuild build;

        private Page page = Page.Menu;
        private int category;
        private Editor editor;
        private int cell;
        private float listScroll;
        private float paramScroll;

        private TuneSetup snapshot;
        private bool dirty;
        private float beforeTime;
        private float beforePower;
        private float beforeRisk;
        private bool beforeFinished;

        public EcuScreen(TuningManager workshop)
        {
            this.workshop = workshop;
            build = workshop.Build;
        }

        private TuneSetup Tune
        {
            get { return build.tune; }
        }

        private EcuMap Ecu
        {
            get { return workshop.Ecu; }
        }

        private PerformanceSummary Summary
        {
            get { return workshop.Summary; }
        }

        private PartData Injection
        {
            get { return build.GetPart(PartSlot.Modulo); }
        }

        /// <summary>"FuelTéqui FT-600" (o nome da injeção sem os bicos).</summary>
        private string ModuleName
        {
            get
            {
                PartData part = Injection;
                if (part == null) return "INJEÇÃO";
                int plus = part.displayName.IndexOf('+');
                return (plus > 0 ? part.displayName.Substring(0, plus) : part.displayName).Trim();
            }
        }

        // =====================================================================
        //  NAVEGAÇÃO
        // =====================================================================

        public override void OnBack()
        {
            switch (page)
            {
                case Page.Table:
                case Page.Params:
                    if (dirty)
                        App.Confirm("Sair sem salvar?", "As mudanças deste mapa voltam para como estavam quando ele foi aberto.",
                            "DESCARTAR", CancelEdit, ButtonKind.Danger);
                    else
                        CloseEditor();
                    break;
                case Page.List:
                    page = Page.Menu;
                    break;
                default:
                    App.Back();
                    break;
            }
        }

        public override void OnConfirm()
        {
            if (page == Page.Table || page == Page.Params) SaveEdit();
        }

        private void OpenEditor(MenuEntry entry)
        {
            editor = entry.editor;
            page = entry.isTable ? Page.Table : Page.Params;
            cell = 0;
            paramScroll = 0f;
            snapshot = workshop.SnapshotTune();
            dirty = false;
            RunResult run = Summary.predictedRun;
            beforeFinished = run.finished;
            beforeTime = run.elapsedTime;
            beforePower = Summary.dyno.peakPowerCv;
            beforeRisk = Summary.breakdown.totalRisk;

            TableDef table = entry.isTable ? GetTable(editor) : null;
            if (table != null && table.markerCell >= 0) cell = table.markerCell;
        }

        private void SaveEdit()
        {
            snapshot = null;
            App.Toast(dirty ? "Mapa salvo." : "Nada mudou.", dirty ? UiTheme.Green : UiTheme.TextDim);
            dirty = false;
            page = Page.List;
        }

        private void CancelEdit()
        {
            if (snapshot != null) workshop.RestoreTune(snapshot);
            snapshot = null;
            dirty = false;
            page = Page.List;
        }

        private void CloseEditor()
        {
            snapshot = null;
            dirty = false;
            page = Page.List;
        }

        private void Changed()
        {
            dirty = true;
            workshop.ApplyEcu();
        }

        // =====================================================================
        //  TELA
        // =====================================================================

        public override void Draw()
        {
            PartData injection = Injection;
            App.Header("INJEÇÃO PROGRAMÁVEL", build.car.NameWithYear + " · " + (injection != null ? injection.displayName : ""),
                !workshop.IsSandbox);
            Rect area = ContentArea;

            float summaryWidth = Mathf.Min(340f, area.width * 0.30f);
            var module = new Rect(area.x, area.y, area.width - summaryWidth - 14f, area.height);
            var right = new Rect(module.xMax + 14f, area.y, summaryWidth, area.height);

            if (!workshop.Limits.HasEcu)
            {
                Ui.Panel(module);
                Ui.Label(new Rect(module.x + 20f, module.y + 20f, module.width - 40f, 60f),
                    "Este carro está sem injeção programável. Monte uma na oficina (PEÇAS > INJEÇÃO).", 16, UiTheme.Orange,
                    TextAnchor.MiddleLeft, false);
                DrawSummary(right);
                return;
            }

            Rect screen = DrawBezel(module);
            switch (page)
            {
                case Page.List: DrawList(screen); break;
                case Page.Table: DrawTable(screen, GetTable(editor)); break;
                case Page.Params: DrawParams(screen, GetParams(editor)); break;
                default: DrawMenu(screen); break;
            }

            DrawSummary(right);
        }

        /// <summary>Moldura do módulo e a barra de status de cima. Devolve a área útil da "tela".</summary>
        private Rect DrawBezel(Rect rect)
        {
            Ui.Box(rect, Bezel);
            Ui.Outline(rect, new Color(0f, 0f, 0f, 0.6f), 2f);
            var screen = new Rect(rect.x + 12f, rect.y + 12f, rect.width - 24f, rect.height - 24f);
            Ui.Box(screen, ScreenBack);

            var status = new Rect(screen.x, screen.y, screen.width, 28f);
            Ui.Box(status, new Color(1f, 1f, 1f, 0.04f));
            Ui.Label(new Rect(status.x + 12f, status.y, 300f, status.height), ModuleName.ToUpper(), 13, UiTheme.Yellow);

            string where;
            switch (page)
            {
                case Page.List: where = CategoryTitles[category]; break;
                case Page.Table:
                case Page.Params: where = CategoryTitles[category] + " › " + EditorTitle(editor); break;
                default: where = "MENU PRINCIPAL"; break;
            }

            Ui.Label(new Rect(status.x + 200f, status.y, status.width - 380f, status.height), where, 12, UiTheme.TextDim,
                TextAnchor.MiddleCenter);

            bool editing = page == Page.Table || page == Page.Params;
            Color stateColor;
            string state = PreparerOffer.MapBadge(workshop, out stateColor);
            if (editing)
            {
                state = dirty ? "• NÃO SALVO" : "• SALVO";
                stateColor = dirty ? UiTheme.Orange : UiTheme.Green;
            }
            Ui.Label(new Rect(status.xMax - 170f, status.y, 158f, status.height), state, 12, stateColor, TextAnchor.MiddleRight);

            return new Rect(screen.x + 14f, status.yMax + 12f, screen.width - 28f, screen.height - status.height - 24f);
        }

        // =====================================================================
        //  MENU PRINCIPAL (blocos)
        // =====================================================================

        private void DrawMenu(Rect rect)
        {
            // Primeira fileira: os quatro primeiros grupos de funções; segunda: o último grupo, o dinamômetro
            // e o datalogger.
            const int tileCount = 7;
            const int firstRow = 4;
            const float gap = 12f;
            float footer = 56f;
            float tileHeight = Mathf.Min(150f, (rect.height - footer - gap * 2f) / 2f);
            int dynoIndex = CategoryTitles.Length;
            int logIndex = dynoIndex + 1;

            for (int i = 0; i < tileCount; i++)
            {
                int row = i < firstRow ? 0 : 1;
                int columns = row == 0 ? firstRow : tileCount - firstRow;
                int column = row == 0 ? i : i - firstRow;
                float tileWidth = (rect.width - gap * (columns - 1)) / columns;
                var tile = new Rect(rect.x + column * (tileWidth + gap), rect.y + row * (tileHeight + gap), tileWidth, tileHeight);
                string title = i == dynoIndex ? "DINAMÔMETRO" : i == logIndex ? "DATALOGGER" : CategoryTitles[i];
                string hint = i == dynoIndex ? "Puxar o carro no rolo e ver a curva"
                    : i == logIndex ? "Gráficos das puxadas: lambda, ponto, pressão..."
                    : CategoryHints[i];
                if (Tile(tile, title, hint, TileColors[i], TileGlyph(i)))
                {
                    if (i == dynoIndex)
                    {
                        App.Push(new DynoScreen(build, workshop.ReferenceTrack, workshop.IsSandbox ? "Modo livre" : "Carreira"));
                    }
                    else if (i == logIndex)
                    {
                        App.Push(new DataloggerScreen(build, workshop.ReferenceTrack, workshop.ReferenceDistance,
                            workshop.IsSandbox ? "Modo livre" : "Carreira"));
                    }
                    else
                    {
                        category = i;
                        listScroll = 0f;
                        page = Page.List;
                    }
                }
            }

            float y = rect.yMax - footer + 8f;
            string tierText = workshop.Limits.HasAdvancedEcu
                ? "Módulo completo: todas as funções liberadas."
                : "Módulo básico: sem compensações por tempo e pressão por marcha.";
            const float defaultWidth = 220f;
            const float preparerWidth = 340f;
            Ui.Label(new Rect(rect.x, y, rect.width - defaultWidth - preparerWidth - 24f, 44f), tierText, 12, UiTheme.TextFaint,
                TextAnchor.MiddleLeft, false);
            if (Ui.Button(new Rect(rect.xMax - defaultWidth - preparerWidth - 12f, y, preparerWidth, 44f), PreparerOffer.ButtonLabel(workshop),
                    ButtonKind.Primary, PreparerOffer.Available(workshop), 14))
                PreparerOffer.Open(App, workshop);
            if (Ui.Button(new Rect(rect.xMax - defaultWidth, y, defaultWidth, 44f), "GERAR MAPA PADRÃO", ButtonKind.Normal, !Ecu.IsDefault, 14))
            {
                App.Confirm("Gerar o mapa padrão?",
                    "O módulo gera um mapa seguro para as peças montadas: rico e com ponto atrasado, rende no máximo 80% do que o " +
                    "motor dá com o mapa acertado. Zera os mapas de injeção e ignição, o 2-step, as compensações por tempo, a pressão por marcha e o shift light. " +
                    "Corte de giro, two-step, pressão e relações não mudam.", "GERAR", () =>
                    {
                        workshop.ResetEcu();
                        App.Toast("Mapa padrão gerado.", UiTheme.Green);
                    });
            }
        }

        private static string TileGlyph(int index)
        {
            switch (index)
            {
                case 0: return "INJ";
                case 1: return "IGN";
                case 2: return "2-S";
                case 3: return "BAR";
                case 4: return "RPM";
                case 5: return "DYN";
                default: return "LOG";
            }
        }

        private bool Tile(Rect rect, string title, string hint, Color color, string glyph)
        {
            bool hover = Ui.Hover(rect);
            bool down = Ui.Pressing(rect);
            Color back = new Color(color.r * 0.32f, color.g * 0.32f, color.b * 0.32f, 1f);
            if (hover) back = new Color(color.r * 0.45f, color.g * 0.45f, color.b * 0.45f, 1f);
            if (down) back = new Color(color.r * 0.25f, color.g * 0.25f, color.b * 0.25f, 1f);
            Ui.Box(rect, back);
            Ui.Box(new Rect(rect.x, rect.y, rect.width, 4f), color);

            // Os textos quebram em quantas linhas precisarem: o ícone cede a altura que sobrar.
            float textWidth = rect.width - 16f;
            float titleHeight = Mathf.Max(22f, Ui.TextHeight(title, 14, textWidth));
            float hintHeight = Mathf.Max(18f, Ui.TextHeight(hint, 11, textWidth, false));
            float icon = Mathf.Clamp(rect.height - titleHeight - hintHeight - 30f, 26f, 56f);
            var iconRect = new Rect(rect.x + (rect.width - icon) * 0.5f, rect.y + 14f, icon, icon);
            Ui.Box(iconRect, color);
            Ui.Label(iconRect, glyph, icon < 40f ? 12 : 15, UiTheme.Text, TextAnchor.MiddleCenter);

            Ui.Label(new Rect(rect.x + 8f, iconRect.yMax + 4f, textWidth, titleHeight), title, 14, UiTheme.Text, TextAnchor.MiddleCenter);
            Ui.Label(new Rect(rect.x + 8f, iconRect.yMax + 4f + titleHeight, textWidth, hintHeight), hint, 11, UiTheme.TextDim,
                TextAnchor.MiddleCenter, false);
            return Ui.Clicked(rect);
        }

        // =====================================================================
        //  LISTA DE FUNÇÕES
        // =====================================================================

        private List<MenuEntry> GetEntries(int index)
        {
            TuneLimits limits = workshop.Limits;
            bool turbo = build.HasTurbo;
            bool advanced = limits.HasAdvancedEcu;
            const string aspirated = "Carro aspirado: não há pressão de turbo.";
            const string needsFull = "Só no módulo completo (FuelTéqui FT-600).";
            var list = new List<MenuEntry>();
            switch (index)
            {
                case 0:
                    list.Add(Entry(Editor.FuelRpm, true, "Mapa principal de injeção (por rotação)",
                        "Compensação de combustível sobre o mapa padrão em cada faixa de giro. Mostra a lambda e o uso dos bicos."));
                    list.Add(Entry(Editor.FuelBoost, true, "Compensação por pressão (MAP)",
                        "Combustível a mais ou a menos conforme a pressão do turbo. Soma com o mapa por rotação.", !turbo, aspirated));
                    break;
                case 1:
                    list.Add(Entry(Editor.IgnitionRpm, true, "Mapa principal de ignição",
                        "Ponto de ignição em cada faixa de giro. Adiantar dá força e chama detonação."));
                    list.Add(Entry(Editor.IgnitionBoost, true, "Compensação por pressão (MAP)",
                        "Atrasa (ou adianta) o ponto conforme a pressão do turbo. O jeito certo de proteger o motor em pressão alta.",
                        !turbo, aspirated));
                    list.Add(Entry(Editor.IgnitionQuick, false, "Ajuste rápido de ignição",
                        "Avança ou atrasa o mapa inteiro de uma vez."));
                    break;
                case 2:
                    list.Add(Entry(Editor.TwoStep, false, "2-step (corte de arrancada)",
                        "Giro de largada, ponto atrasado e enriquecimento no corte" + (turbo ? " e pressão de largada." : "."),
                        !limits.hasTwoStep, "Sem two-step."));
                    list.Add(Entry(Editor.TimeTiming, true, "Avanço / atraso por tempo",
                        "Tira ponto nos primeiros segundos depois da largada: menos força e menos tranco quando o pneu não segura.",
                        !advanced, needsFull));
                    list.Add(Entry(Editor.TimeRpm, true, "Rotação por tempo (corte)",
                        "Uma curva de giro máximo que sobe com o tempo depois da largada. Segura o giro e a patinação na saída.",
                        !advanced, needsFull));
                    list.Add(Entry(Editor.TractionTarget, true, "Controle de tração: alvo de patinação",
                        "Liga o controle de tração ativo e diz quanto o pneu pode patinar em cada instante depois da largada.",
                        !advanced, needsFull));
                    list.Add(Entry(Editor.TractionAction, false, "Controle de tração: atuação",
                        "Reação, patinação mínima, atraso de ponto, corte de ignição" + (turbo ? ", pressão tirada" : "") +
                        " e quando começa.", !advanced, needsFull));
                    break;
                case 3:
                    list.Add(Entry(Editor.BoostMap, false, "Pressão do mapa",
                        "Pressão alvo do controle de pressão (BoostController).", !limits.canEditBoost,
                        turbo ? "Esta injeção não controla a pressão." : aspirated));
                    list.Add(Entry(Editor.BoostByGear, true, "Pressão por marcha",
                        advanced
                            ? "Pressão de largada (1ª) e pressão de cada marcha depois. Menos pressão onde o pneu não segura."
                            : "Pressão de largada (1ª). As outras marchas só no módulo completo.",
                        !limits.canEditLaunchBoost, turbo ? "Esta injeção não controla a pressão." : aspirated));
                    break;
                default:
                    list.Add(Entry(Editor.RevLimit, false, "Limitador de rotação", "Corte de giro do motor (corte de ignição)."));
                    list.Add(Entry(Editor.ShiftLight, true, "Shift light por marcha",
                        "Giro em que a luz de troca acende em cada marcha. AUTO = o giro ideal calculado. O câmbio automático troca nele."));
                    break;
            }

            return list;
        }

        private static MenuEntry Entry(Editor editor, bool table, string title, string description, bool locked = false,
            string lockedReason = null)
        {
            return new MenuEntry
            {
                editor = editor,
                isTable = table,
                title = title,
                description = description,
                locked = locked,
                lockedReason = lockedReason
            };
        }

        private void DrawList(Rect rect)
        {
            List<MenuEntry> entries = GetEntries(category);
            const float rowHeight = 78f;
            float footer = 56f;
            var view = new Rect(rect.x, rect.y, rect.width, rect.height - footer);
            Ui.BeginScroll(view, ref listScroll, entries.Count * (rowHeight + 8f));
            float width = view.width - 12f;
            for (int i = 0; i < entries.Count; i++)
            {
                MenuEntry entry = entries[i];
                var row = new Rect(0f, i * (rowHeight + 8f), width, rowHeight);
                bool hover = !entry.locked && Ui.Hover(row);
                Ui.Box(row, hover ? new Color(1f, 1f, 1f, 0.08f) : new Color(1f, 1f, 1f, 0.04f));
                Ui.Box(new Rect(row.x, row.y, 4f, row.height), entry.locked ? BarLocked : TileColors[category]);
                Ui.Label(new Rect(row.x + 18f, row.y + 8f, row.width - 160f, 26f), entry.title, 17,
                    entry.locked ? UiTheme.TextFaint : UiTheme.Text);
                Ui.Label(new Rect(row.x + 18f, row.y + 36f, row.width - 160f, 36f), entry.locked ? entry.lockedReason : entry.description, 12,
                    entry.locked ? UiTheme.Orange : UiTheme.TextDim, TextAnchor.UpperLeft, false);
                Ui.Label(new Rect(row.xMax - 140f, row.y, 124f, row.height), entry.locked ? "BLOQUEADO" : (entry.isTable ? "TABELA ›" : "AJUSTAR ›"),
                    13, entry.locked ? UiTheme.TextFaint : UiTheme.Yellow, TextAnchor.MiddleRight);
                if (!entry.locked && Ui.Clicked(row)) OpenEditor(entry);
            }

            Ui.EndScroll();

            if (Ui.Button(new Rect(rect.x, rect.yMax - 46f, 200f, 44f), "MENU", ButtonKind.Normal, true, 14, icon: UiIcon.Back)) page = Page.Menu;
        }

        private static string EditorTitle(Editor editor)
        {
            switch (editor)
            {
                case Editor.FuelRpm: return "Mapa principal de injeção";
                case Editor.FuelBoost: return "Injeção por pressão";
                case Editor.IgnitionRpm: return "Mapa principal de ignição";
                case Editor.IgnitionBoost: return "Ignição por pressão";
                case Editor.IgnitionQuick: return "Ajuste rápido de ignição";
                case Editor.TwoStep: return "2-step";
                case Editor.TimeTiming: return "Avanço/atraso por tempo";
                case Editor.TimeRpm: return "Rotação por tempo";
                case Editor.TractionTarget: return "Alvo de patinação";
                case Editor.TractionAction: return "Atuação do controle de tração";
                case Editor.BoostMap: return "Pressão do mapa";
                case Editor.BoostByGear: return "Pressão por marcha";
                case Editor.RevLimit: return "Limitador de rotação";
                default: return "Shift light";
            }
        }

        // =====================================================================
        //  DEFINIÇÃO DAS TABELAS
        // =====================================================================

        private TableDef GetTable(Editor which)
        {
            VehicleSpec spec = Summary.spec;
            EcuMap ecu = Ecu;
            switch (which)
            {
                case Editor.FuelRpm: return FuelRpmTable(spec, ecu);
                case Editor.FuelBoost: return FuelBoostTable(spec, ecu);
                case Editor.IgnitionRpm: return IgnitionRpmTable(spec, ecu);
                case Editor.IgnitionBoost: return IgnitionBoostTable(spec, ecu);
                case Editor.TimeTiming: return TimeTimingTable(ecu);
                case Editor.TimeRpm: return TimeRpmTable(ecu);
                case Editor.TractionTarget: return TractionTargetTable(ecu);
                case Editor.BoostByGear: return BoostByGearTable(spec, ecu);
                default: return ShiftLightTable(spec, ecu);
            }
        }

        private float[] RpmAxis
        {
            get { return TuningRules.EcuRpmAxis(build); }
        }

        private float[] BoostAxis
        {
            get { return TuningRules.EcuBoostAxis(build); }
        }

        // O Num da base sempre mostra uma casa ("1500,0"); aqui 0 casas é número inteiro, como no módulo.
        private static new string Num(float value, int decimals)
        {
            return decimals <= 0 ? Mathf.RoundToInt(value).ToString() : GameScreen.Num(value, decimals);
        }

        private static new string Signed(float value, int decimals, string unit)
        {
            string text = Num(Mathf.Abs(value), decimals);
            bool zero = text.Trim('0', ',') == "";
            return (value >= 0f || zero ? "+" : "−") + text + unit;
        }

        private static string[] Labels(float[] axis, int decimals)
        {
            var labels = new string[axis.Length];
            for (int i = 0; i < axis.Length; i++) labels[i] = Num(axis[i], decimals);
            return labels;
        }

        private static int Nearest(float[] axis, float value)
        {
            int best = 0;
            for (int i = 1; i < axis.Length; i++)
                if (Mathf.Abs(axis[i] - value) < Mathf.Abs(axis[best] - value)) best = i;
            return best;
        }

        private static Color LambdaColor(float lambda)
        {
            if (lambda > 0.95f) return UiTheme.Red;
            if (lambda > 0.88f) return UiTheme.Orange;
            if (lambda < 0.72f) return UiTheme.Blue;
            return UiTheme.Green;
        }

        private static Color DutyColor(float duty)
        {
            if (duty >= 1f) return UiTheme.Red;
            if (duty >= 0.85f) return UiTheme.Orange;
            return UiTheme.TextDim;
        }

        private static Color KnockColor(float knock)
        {
            if (knock > 2f) return UiTheme.Red;
            if (knock > 0f) return UiTheme.Orange;
            return UiTheme.Green;
        }

        private TableDef FuelRpmTable(VehicleSpec spec, EcuMap ecu)
        {
            float[] axis = RpmAxis;
            return new TableDef
            {
                title = "Mapa principal de injeção · por rotação",
                help = "Compensação sobre o mapa padrão. Mais pobre (−) rende um pouco mais e chama detonação; mais rico (+) protege, " +
                       "mas afoga o motor e gasta bico. Lambda medida em carga total.",
                axisUnit = "rpm",
                axisLabels = Labels(axis, 0),
                get = i => ecu.fuelByRpmPct[i],
                set = (i, v) => ecu.fuelByRpmPct[i] = v,
                min = EcuMap.FuelPctMin,
                max = EcuMap.FuelPctMax,
                step = 1f,
                decimals = 0,
                unit = "%",
                signedText = true,
                markerCell = Nearest(axis, spec.dynoPeakPowerRpm),
                markerLabel = "pico de potência",
                readoutLabel = "Lambda",
                readout = i => Num(ReadAt(spec, axis[i]).lambda, 2),
                readoutColor = i => LambdaColor(ReadAt(spec, axis[i]).lambda),
                readout2Label = "Bicos",
                readout2 = i => Mathf.RoundToInt(ReadAt(spec, axis[i]).injectorDuty * 100f) + "%",
                readout2Color = i => DutyColor(ReadAt(spec, axis[i]).injectorDuty)
            };
        }

        private TableDef FuelBoostTable(VehicleSpec spec, EcuMap ecu)
        {
            float[] axis = BoostAxis;
            float rpm = spec.dynoPeakPowerRpm;
            return new TableDef
            {
                title = "Compensação de injeção · por pressão",
                help = "Combustível a mais ou a menos em cada pressão de turbo (soma com o mapa por rotação). " +
                       "Lambda lida no giro de potência máxima.",
                axisUnit = "bar",
                axisLabels = Labels(axis, 1),
                get = i => ecu.fuelByBoostPct[i],
                set = (i, v) => ecu.fuelByBoostPct[i] = v,
                min = EcuMap.FuelPctMin,
                max = EcuMap.FuelPctMax,
                step = 1f,
                decimals = 0,
                unit = "%",
                signedText = true,
                markerCell = Nearest(axis, spec.targetBoostBar),
                markerLabel = "pressão do mapa",
                readoutLabel = "Lambda",
                readout = i => Num(CarPhysicsCalculator.ReadEcu(spec, rpm, axis[i]).lambda, 2),
                readoutColor = i => LambdaColor(CarPhysicsCalculator.ReadEcu(spec, rpm, axis[i]).lambda),
                readout2Label = "Bicos",
                readout2 = i => Mathf.RoundToInt(CarPhysicsCalculator.ReadEcu(spec, rpm, axis[i]).injectorDuty * 100f) + "%",
                readout2Color = i => DutyColor(CarPhysicsCalculator.ReadEcu(spec, rpm, axis[i]).injectorDuty)
            };
        }

        /// <summary>
        /// Ponto do mapa padrão (só para mostrar em graus absolutos, como no módulo): a curva de referência
        /// do motor mais o atraso do mapa padrão que o módulo gerou.
        /// </summary>
        private float BaseIgnitionDeg(float rpm, int cell)
        {
            float reference = EcuMap.ReferenceIgnitionDeg(build.HasTurbo, build.car.engine.idleRpm, build.car.engine.naPeakTorqueRpm, rpm);
            float generated = Ecu.HasBaseMap && cell >= 0 && cell < Ecu.baseIgnitionByRpmDeg.Length ? Ecu.baseIgnitionByRpmDeg[cell] : 0f;
            return Mathf.Round((reference + generated) * 2f) / 2f;
        }

        private TableDef IgnitionRpmTable(VehicleSpec spec, EcuMap ecu)
        {
            float[] axis = RpmAxis;
            return new TableDef
            {
                title = "Mapa principal de ignição · por rotação",
                help = "Ponto em graus antes do PMS. O mapa padrão vem atrasado: cada grau adiantado rende ~1,2% de torque até " +
                       "o ponto ideal (perto da detonação) e soma um grau de detonação. Ajuste rápido: " +
                       Signed(Tune.ignitionTimingDeg, 1, "°") + ".",
                axisUnit = "rpm",
                axisLabels = Labels(axis, 0),
                get = i => ecu.ignitionByRpmDeg[i],
                set = (i, v) => ecu.ignitionByRpmDeg[i] = v,
                displayBase = i => BaseIgnitionDeg(axis[i], i),
                min = EcuMap.IgnitionRpmMinDeg,
                max = EcuMap.IgnitionRpmMaxDeg,
                step = 0.5f,
                decimals = 1,
                unit = "°",
                markerCell = Nearest(axis, spec.dynoPeakPowerRpm),
                markerLabel = "pico de potência",
                readoutLabel = "vs. padrão",
                readout = i => Signed(ReadAt(spec, axis[i]).timingVsDefaultDeg, 1, "°"),
                readoutColor = i => UiTheme.TextDim,
                readout2Label = "Detonação",
                readout2 = i => KnockText(ReadAt(spec, axis[i]).knockDeg),
                readout2Color = i => KnockColor(ReadAt(spec, axis[i]).knockDeg)
            };
        }

        private TableDef IgnitionBoostTable(VehicleSpec spec, EcuMap ecu)
        {
            float[] axis = BoostAxis;
            float rpm = spec.dynoPeakPowerRpm;
            return new TableDef
            {
                title = "Compensação de ignição · por pressão",
                help = "Graus somados ao mapa de ignição em cada pressão. Atrasar em pressão alta segura a detonação " +
                       "sem perder ponto no resto do giro.",
                axisUnit = "bar",
                axisLabels = Labels(axis, 1),
                get = i => ecu.ignitionByBoostDeg[i],
                set = (i, v) => ecu.ignitionByBoostDeg[i] = v,
                min = EcuMap.IgnitionBoostMinDeg,
                max = EcuMap.IgnitionBoostMaxDeg,
                step = 0.5f,
                decimals = 1,
                unit = "°",
                signedText = true,
                markerCell = Nearest(axis, spec.targetBoostBar),
                markerLabel = "pressão do mapa",
                readoutLabel = "Detonação",
                readout = i => KnockText(CarPhysicsCalculator.ReadEcu(spec, rpm, axis[i]).knockDeg),
                readoutColor = i => KnockColor(CarPhysicsCalculator.ReadEcu(spec, rpm, axis[i]).knockDeg)
            };
        }

        private static string KnockText(float knock)
        {
            return knock > 0f ? "+" + Num(knock, 1) + "°" : "ok";
        }

        private static string[] TimeLabels()
        {
            var labels = new string[EcuMap.TimePoints];
            for (int i = 0; i < labels.Length; i++) labels[i] = Num(EcuMap.TimeAxisSec[i], 2);
            return labels;
        }

        private TableDef TimeTimingTable(EcuMap ecu)
        {
            return new TableDef
            {
                title = "Avanço / atraso por tempo",
                help = "Graus tirados do ponto em cada instante depois da largada (conta a partir de quando o 2-step solta). " +
                       "Menos força e menos tranco na saída; volta ao mapa quando a tabela chega a zero.",
                axisUnit = "s",
                axisLabels = TimeLabels(),
                get = i => ecu.timingByTimeDeg[i],
                set = (i, v) => ecu.timingByTimeDeg[i] = v,
                min = EcuMap.TimeTimingMinDeg,
                max = EcuMap.TimeTimingMaxDeg,
                step = 0.5f,
                decimals = 1,
                unit = "°",
                signedText = true,
                cellEnabled = i => ecu.timeTimingEnabled,
                toggleLabel = "Avanço/atraso por tempo ligado",
                getToggle = () => ecu.timeTimingEnabled,
                setToggle = on => ecu.timeTimingEnabled = on
            };
        }

        private TableDef TractionTargetTable(EcuMap ecu)
        {
            return new TableDef
            {
                title = "Controle de tração: alvo de patinação",
                help = "O módulo compara a roda de tração com a roda livre. Patinou mais que o alvo (e mais que a patinação " +
                       "mínima), ele atrasa o ponto e, se não segurar, corta ignição. O pneu dá o máximo perto de 10%.",
                axisUnit = "s",
                axisLabels = TimeLabels(),
                get = i => ecu.tractionSlipPct[i],
                set = (i, v) => ecu.tractionSlipPct[i] = v,
                min = EcuMap.TractionSlipMinPct,
                max = EcuMap.TractionSlipMaxPct,
                step = 1f,
                decimals = 0,
                unit = "%",
                cellEnabled = i => ecu.tractionEnabled,
                toggleLabel = "Controle de tração ligado",
                getToggle = () => ecu.tractionEnabled,
                setToggle = on => ecu.tractionEnabled = on
            };
        }

        private TableDef TimeRpmTable(EcuMap ecu)
        {
            TuneLimits limits = workshop.Limits;
            return new TableDef
            {
                title = "Rotação por tempo (corte)",
                help = "Giro máximo em cada instante depois da largada. Acima da curva a injeção corta ignição (progressivo em " +
                       "200 rpm) e segura o giro da embreagem patinando: o pneu patina menos. Curva baixa demais \"mata\" a saída.",
                axisUnit = "s",
                axisLabels = TimeLabels(),
                get = i => ecu.rpmByTime[i],
                set = (i, v) => ecu.rpmByTime[i] = v,
                min = limits.twoStepMin,
                max = Tune.revLimitRpm,
                step = 100f,
                decimals = 0,
                unit = "",
                cellEnabled = i => ecu.timeRpmEnabled,
                toggleLabel = "Rotação por tempo ligada",
                getToggle = () => ecu.timeRpmEnabled,
                setToggle = on =>
                {
                    ecu.timeRpmEnabled = on;
                    if (on && IsFlat(ecu.rpmByTime)) FillRpmRamp(ecu);
                },
                readoutLabel = "vs. 2-step",
                readout = i => Signed(ecu.rpmByTime[i] - Tune.twoStepRpm, 0, ""),
                readoutColor = i => ecu.rpmByTime[i] < Tune.twoStepRpm ? UiTheme.Blue : UiTheme.TextDim
            };
        }

        private static bool IsFlat(float[] values)
        {
            for (int i = 1; i < values.Length; i++)
                if (Mathf.Abs(values[i] - values[0]) > 1f) return false;
            return true;
        }

        /// <summary>Curva inicial ao ligar: começa abaixo do 2-step e sobe até o corte em 3 s.</summary>
        private void FillRpmRamp(EcuMap ecu)
        {
            float start = Mathf.Max(workshop.Limits.twoStepMin, Tune.twoStepRpm - 600f);
            float end = Tune.revLimitRpm;
            for (int i = 0; i < ecu.rpmByTime.Length; i++)
            {
                float t = EcuMap.TimeAxisSec[i] / EcuMap.TimeAxisSec[EcuMap.TimePoints - 1];
                ecu.rpmByTime[i] = Mathf.Round(Mathf.Lerp(start, end, t * t) / 100f) * 100f;
            }
        }

        private TableDef BoostByGearTable(VehicleSpec spec, EcuMap ecu)
        {
            int gears = build.GearCount;
            bool advanced = workshop.Limits.HasAdvancedEcu;
            var labels = new string[gears];
            labels[0] = "LARG./1ª";
            for (int g = 1; g < gears; g++) labels[g] = (g + 1) + "ª";
            float map = Tune.boostBar;
            return new TableDef
            {
                title = "Pressão por marcha (BoostController)",
                help = "Pressão alvo em cada marcha; a 1ª vale também no 2-step. CHEIA = a pressão do mapa (" + Num(map, 2) +
                       " bar). Menos pressão nas marchas em que o pneu não segura.",
                axisUnit = "marcha",
                axisLabels = labels,
                get = i => i == 0 ? Tune.EffectiveLaunchBoostBar : (ecu.boostByGearBar[i - 1] > 0f ? ecu.boostByGearBar[i - 1] : map),
                set = (i, v) =>
                {
                    if (i == 0) Tune.launchBoostBar = v;
                    else ecu.boostByGearBar[i - 1] = v;
                },
                cellText = i =>
                {
                    bool full = i == 0 ? Tune.launchBoostBar <= 0f : ecu.boostByGearBar[i - 1] <= 0f;
                    float value = i == 0 ? Tune.EffectiveLaunchBoostBar : ecu.boostByGearBar[i - 1];
                    return full ? "CHEIA" : Num(value, 2);
                },
                cellEnabled = i => i == 0 || advanced,
                min = TuningRules.BoostMinBar,
                max = Mathf.Max(TuningRules.BoostMinBar, map),
                step = 0.05f,
                decimals = 2,
                unit = " bar",
                resetCellLabel = "CHEIA",
                resetCell = i =>
                {
                    if (i == 0) Tune.launchBoostBar = 0f;
                    else ecu.boostByGearBar[i - 1] = 0f;
                },
                allowShiftAll = false
            };
        }

        private TableDef ShiftLightTable(VehicleSpec spec, EcuMap ecu)
        {
            int count = Mathf.Max(1, build.GearCount - 1);
            var labels = new string[count];
            for (int g = 0; g < count; g++) labels[g] = (g + 1) + "ª › " + (g + 2) + "ª";
            float min = TuningRules.ShiftLightMinRpm(build);
            float[] ideal = IdealShiftPoints(spec);
            return new TableDef
            {
                title = "Shift light por marcha",
                help = "Giro em que a luz de troca acende. AUTO = o ponto ideal calculado (" + IdealText(ideal) +
                       "). O câmbio automático das opções troca nesse giro.",
                axisUnit = "troca",
                axisLabels = labels,
                get = i => ecu.shiftRpm[i] > 0f ? ecu.shiftRpm[i] : (i < ideal.Length ? ideal[i] : Tune.revLimitRpm),
                set = (i, v) => ecu.shiftRpm[i] = v,
                cellText = i => ecu.shiftRpm[i] > 0f ? Num(ecu.shiftRpm[i], 0) : "AUTO",
                min = min,
                max = Tune.revLimitRpm,
                step = 100f,
                decimals = 0,
                unit = "",
                resetCellLabel = "AUTO",
                resetCell = i => ecu.shiftRpm[i] = 0f,
                allowShiftAll = false,
                readoutLabel = "Ideal",
                readout = i => i < ideal.Length ? Num(ideal[i], 0) : "—",
                readoutColor = i => UiTheme.TextDim
            };
        }

        /// <summary>Giro ideal de troca sem o shift light do jogador (o "AUTO").</summary>
        private static float[] IdealShiftPoints(VehicleSpec spec)
        {
            return CarPhysicsCalculator.ComputeShiftPoints(spec);
        }

        private static string IdealText(float[] ideal)
        {
            if (ideal.Length <= 1) return "—";
            return Num(ideal[0], 0) + " rpm na 1ª";
        }

        private static EcuReadout ReadAt(VehicleSpec spec, float rpm)
        {
            return CarPhysicsCalculator.ReadEcu(spec, rpm, CarPhysicsCalculator.SteadyBoostBar(spec, rpm, 1f));
        }

        // =====================================================================
        //  EDITOR DE TABELA
        // =====================================================================

        private void DrawTable(Rect rect, TableDef table)
        {
            int count = table.axisLabels.Length;
            cell = Mathf.Clamp(cell, 0, count - 1);
            float y = rect.y;

            Ui.Label(new Rect(rect.x, y, rect.width - 90f, 26f), table.title, 17, UiTheme.Text);
            Ui.Label(new Rect(rect.xMax - 90f, y, 90f, 26f), (cell + 1) + "/" + count, 13, UiTheme.TextFaint, TextAnchor.MiddleRight);
            y += 26f;
            float helpHeight = Mathf.Min(48f, Ui.TextHeight(table.help, 12, rect.width, false) + 4f);
            Ui.Label(new Rect(rect.x, y, rect.width, helpHeight), table.help, 12, UiTheme.TextDim, TextAnchor.UpperLeft, false);
            y += helpHeight + 4f;

            if (table.setToggle != null)
            {
                bool on = table.getToggle();
                bool next = Ui.Toggle(new Rect(rect.x, y, Mathf.Min(420f, rect.width), 36f), table.toggleLabel, on);
                if (next != on)
                {
                    table.setToggle(next);
                    Changed();
                }

                y += 42f;
            }

            // ---- layout de baixo para cima: controles, leituras, valores, eixo
            float controlsHeight = 48f;
            float footerHeight = 46f;
            int readouts = (table.readout != null ? 1 : 0) + (table.readout2 != null ? 1 : 0);
            float rowsHeight = 22f + 30f + readouts * 22f + 18f;
            float graphHeight = rect.yMax - y - rowsHeight - controlsHeight - footerHeight - 20f;

            float labelWidth = 82f;
            var grid = new Rect(rect.x + labelWidth, y, rect.width - labelWidth, Mathf.Max(60f, graphHeight));
            float columnWidth = grid.width / count;
            DrawGraph(grid, table, count, columnWidth);
            y = grid.yMax + 4f;

            // eixo
            Ui.Label(new Rect(rect.x, y, labelWidth - 6f, 20f), table.axisUnit, 11, UiTheme.TextFaint, TextAnchor.MiddleLeft, false);
            for (int i = 0; i < count; i++)
            {
                var c = new Rect(grid.x + i * columnWidth, y, columnWidth, 20f);
                Ui.Label(c, table.axisLabels[i], columnWidth < 60f ? 10 : 12, i == cell ? UiTheme.Text : UiTheme.TextDim,
                    TextAnchor.MiddleCenter, false);
                if (i == table.markerCell) Ui.Box(new Rect(c.x + 6f, c.yMax, c.width - 12f, 3f), UiTheme.Yellow);
            }

            y += 24f;

            // valores (clicáveis)
            Ui.Label(new Rect(rect.x, y, labelWidth - 6f, 28f), "valor", 11, UiTheme.TextFaint, TextAnchor.MiddleLeft, false);
            for (int i = 0; i < count; i++)
            {
                var c = new Rect(grid.x + i * columnWidth + 2f, y, columnWidth - 4f, 28f);
                bool enabled = table.cellEnabled == null || table.cellEnabled(i);
                Ui.Box(c, i == cell ? Selected : new Color(1f, 1f, 1f, 0.05f));
                Ui.Label(c, CellText(table, i), columnWidth < 60f ? 11 : 13, enabled ? UiTheme.Text : UiTheme.TextFaint, TextAnchor.MiddleCenter);
                if (Ui.Clicked(c)) cell = i;
            }

            y += 30f;

            if (table.readout != null)
            {
                ReadoutRow(rect.x, y, labelWidth, grid, columnWidth, count, table.readoutLabel, table.readout, table.readoutColor);
                y += 22f;
            }

            if (table.readout2 != null)
            {
                ReadoutRow(rect.x, y, labelWidth, grid, columnWidth, count, table.readout2Label, table.readout2, table.readout2Color);
                y += 22f;
            }

            if (table.markerCell >= 0)
                Ui.Label(new Rect(grid.x, y + 3f, grid.width, 16f), "— amarelo: " + table.markerLabel, 10, UiTheme.Yellow, TextAnchor.MiddleLeft,
                    false);
            y += 24f;

            DrawTableControls(new Rect(rect.x, y, rect.width, controlsHeight), table, count);
            DrawSaveCancel(new Rect(rect.x, rect.yMax - footerHeight + 2f, rect.width, footerHeight - 2f));
        }

        private void ReadoutRow(float x, float y, float labelWidth, Rect grid, float columnWidth, int count, string label,
            Func<int, string> text, Func<int, Color> color)
        {
            Ui.Label(new Rect(x, y, labelWidth - 6f, 20f), label, 11, UiTheme.TextFaint, TextAnchor.MiddleLeft, false);
            for (int i = 0; i < count; i++)
                Ui.Label(new Rect(grid.x + i * columnWidth, y, columnWidth, 20f), text(i), columnWidth < 60f ? 10 : 12,
                    color != null ? color(i) : UiTheme.TextDim, TextAnchor.MiddleCenter);
        }

        private string CellText(TableDef table, int i)
        {
            if (table.cellText != null) return table.cellText(i);
            float value = table.get(i) + (table.displayBase != null ? table.displayBase(i) : 0f);
            string text = table.signedText ? Signed(value, table.decimals, "") : Num(value, table.decimals);
            return text + (table.unit == "°" ? "°" : "");
        }

        private void DrawGraph(Rect grid, TableDef table, int count, float columnWidth)
        {
            Ui.Box(grid, new Color(1f, 1f, 1f, 0.02f));
            for (int line = 1; line < 4; line++)
                Ui.Box(new Rect(grid.x, grid.y + grid.height * line / 4f, grid.width, 1f), Grid);

            bool signed = table.min < 0f && table.displayBase == null;
            float low = table.displayBase != null ? 0f : table.min;
            float high = table.max;
            if (table.displayBase != null)
            {
                float top = 0f;
                for (int i = 0; i < count; i++) top = Mathf.Max(top, table.displayBase(i) + table.max);
                high = top;
            }

            float zeroY = signed ? grid.y + grid.height * (high / (high - low)) : grid.yMax;
            if (signed) Ui.Box(new Rect(grid.x, zeroY, grid.width, 1f), new Color(1f, 1f, 1f, 0.25f));

            // escala à esquerda: topo, zero (ou base) e fundo
            var scale = new Rect(grid.x - 76f, 0f, 70f, 16f);
            ScaleLabel(scale, grid.y, high, table);
            ScaleLabel(scale, grid.yMax - 16f, low, table);
            if (signed && zeroY - grid.y > 20f && grid.yMax - zeroY > 20f) ScaleLabel(scale, zeroY - 8f, 0f, table);

            for (int i = 0; i < count; i++)
            {
                float value = table.get(i) + (table.displayBase != null ? table.displayBase(i) : 0f);
                bool enabled = table.cellEnabled == null || table.cellEnabled(i);
                float barWidth = Mathf.Max(6f, columnWidth * 0.56f);
                float x = grid.x + i * columnWidth + (columnWidth - barWidth) * 0.5f;
                Color color = !enabled ? BarLocked : (i == cell ? Selected : BarColor);

                if (signed)
                {
                    float h = Mathf.Abs(value) / (high - low) * grid.height;
                    float top = value >= 0f ? zeroY - h : zeroY;
                    Ui.Box(new Rect(x, top, barWidth, Mathf.Max(2f, h)), color);
                }
                else
                {
                    float t = Mathf.Clamp01((value - low) / Mathf.Max(0.0001f, high - low));
                    float h = Mathf.Max(2f, t * grid.height);
                    Ui.Box(new Rect(x, grid.yMax - h, barWidth, h), color);
                }

                if (Ui.Clicked(new Rect(grid.x + i * columnWidth, grid.y, columnWidth, grid.height))) cell = i;
            }

            if (table.markerCell >= 0)
                Ui.Box(new Rect(grid.x + table.markerCell * columnWidth, grid.y, columnWidth, 3f), UiTheme.Yellow);
        }

        private void ScaleLabel(Rect column, float y, float value, TableDef table)
        {
            string text = table.signedText && value != 0f ? Signed(value, table.decimals, table.unit) : Num(value, table.decimals) + table.unit;
            Ui.Label(new Rect(column.x, y, column.width, column.height), text, 11, UiTheme.TextFaint, TextAnchor.MiddleRight, false);
        }

        private void DrawTableControls(Rect rect, TableDef table, int count)
        {
            bool enabled = table.cellEnabled == null || table.cellEnabled(cell);
            const float button = 64f;
            float x = rect.x;

            if (Ui.Button(new Rect(x, rect.y, button, rect.height), "<", ButtonKind.Normal, cell > 0, 20)) cell--;
            x += button + 6f;
            if (Ui.RepeatButton(new Rect(x, rect.y, button, rect.height), "−", enabled)) Nudge(table, cell, -table.step);
            x += button + 6f;

            var value = new Rect(x, rect.y, 150f, rect.height);
            Ui.Box(value, Selected);
            Ui.Label(value, CellText(table, cell) + (table.unit != "°" && table.cellText == null ? table.unit : ""), 18, UiTheme.Text,
                TextAnchor.MiddleCenter);
            x += 156f;

            if (Ui.RepeatButton(new Rect(x, rect.y, button, rect.height), "+", enabled)) Nudge(table, cell, table.step);
            x += button + 6f;
            if (Ui.Button(new Rect(x, rect.y, button, rect.height), ">", ButtonKind.Normal, cell < count - 1, 20)) cell++;
            x += button + 16f;

            float rest = rect.xMax - x;
            if (table.resetCell != null)
            {
                if (Ui.Button(new Rect(x, rect.y, Mathf.Min(140f, rest), rect.height), table.resetCellLabel, ButtonKind.Quiet, enabled, 14))
                {
                    table.resetCell(cell);
                    Changed();
                }
            }
            else if (table.allowShiftAll && rest > 200f)
            {
                Ui.Label(new Rect(x, rect.y - 19f, rest, 16f), "TABELA INTEIRA", 10, UiTheme.TextFaint, TextAnchor.MiddleCenter, false);
                float half = (rest - 6f) * 0.5f;
                bool any = table.cellEnabled == null || table.cellEnabled(0);
                if (Ui.RepeatButton(new Rect(x, rect.y, half, rect.height), "− tudo", any)) ShiftAll(table, count, -table.step);
                if (Ui.RepeatButton(new Rect(x + half + 6f, rect.y, half, rect.height), "+ tudo", any)) ShiftAll(table, count, table.step);
            }
        }

        private void Nudge(TableDef table, int index, float delta)
        {
            float value = Mathf.Clamp(table.get(index) + delta, table.min, table.max);
            value = Mathf.Round(value / table.step) * table.step;
            table.set(index, value);
            Changed();
        }

        /// <summary>Ajuste rápido: soma o passo em todas as células (como o "ajuste rápido do mapa" do módulo).</summary>
        private void ShiftAll(TableDef table, int count, float delta)
        {
            for (int i = 0; i < count; i++)
            {
                if (table.cellEnabled != null && !table.cellEnabled(i)) continue;
                float value = Mathf.Clamp(table.get(i) + delta, table.min, table.max);
                table.set(i, Mathf.Round(value / table.step) * table.step);
            }

            Changed();
        }

        private void DrawSaveCancel(Rect rect)
        {
            float width = Mathf.Min(220f, (rect.width - 12f) / 3f);
            if (Ui.Button(new Rect(rect.x, rect.y, width, rect.height), "CANCELAR", ButtonKind.Normal, true, 15))
            {
                if (dirty) CancelEdit();
                else CloseEditor();
            }

            if (Ui.Button(new Rect(rect.xMax - width, rect.y, width, rect.height), "SALVAR", ButtonKind.Primary, true, 15, icon: UiIcon.Check))
                SaveEdit();
        }

        // =====================================================================
        //  EDITOR DE PARÂMETROS
        // =====================================================================

        private List<ParamDef> GetParams(Editor which)
        {
            TuneLimits limits = workshop.Limits;
            var list = new List<ParamDef>();
            switch (which)
            {
                case Editor.IgnitionQuick:
                    list.Add(new ParamDef
                    {
                        label = "Avançar ou atrasar todo o mapa",
                        hint = "Somado a todas as faixas do mapa de ignição. Adiantar dá força e chama detonação.",
                        get = () => Tune.ignitionTimingDeg,
                        set = v => workshop.SetTiming(v),
                        min = limits.timingMin,
                        max = limits.timingMax,
                        step = 0.5f,
                        format = v => Signed(v, 1, "°")
                    });
                    break;

                case Editor.TwoStep:
                    list.Add(new ParamDef
                    {
                        label = "Rotação do 2-step",
                        hint = "O giro que o carro segura alinhado, com o pé no fundo.",
                        get = () => Tune.twoStepRpm,
                        set = v => workshop.SetTwoStep(v),
                        min = limits.twoStepMin,
                        max = limits.twoStepMax,
                        step = 100f,
                        format = v => Num(v, 0) + " rpm"
                    });
                    list.Add(new ParamDef
                    {
                        label = "Ponto de ignição no 2-step",
                        hint = "Mais atraso joga calor no escape e enche a turbina mais rápido parado; esquenta a turbina.",
                        get = () => -Ecu.twoStepRetardDeg,
                        set = v => Ecu.twoStepRetardDeg = -v,
                        min = -EcuMap.TwoStepRetardMaxDeg,
                        max = 0f,
                        step = 1f,
                        format = v => Signed(v, 0, "°"),
                        enabled = limits.hasTwoStep,
                        danger = Summary.spec.twoStepHeat > 1.6f
                    });
                    list.Add(new ParamDef
                    {
                        label = "Enriquecimento no 2-step",
                        hint = "Combustível a mais segurando no corte: esfria o escape e protege a turbina do ponto atrasado.",
                        get = () => Ecu.twoStepEnrichPct,
                        set = v => Ecu.twoStepEnrichPct = v,
                        min = 0f,
                        max = EcuMap.TwoStepEnrichMaxPct,
                        step = 1f,
                        format = v => Num(v, 0) + "%",
                        enabled = limits.hasTwoStep
                    });
                    if (build.HasTurbo)
                    {
                        list.Add(new ParamDef
                        {
                            label = "Pressão de largada",
                            hint = "Pressão que a injeção segura no 2-step; depois de soltar sobe na rampa. Igual à do mapa = cheia.",
                            get = () => Tune.EffectiveLaunchBoostBar,
                            set = v => workshop.SetLaunchBoost(v),
                            min = limits.launchBoostMin,
                            max = Mathf.Max(limits.launchBoostMin, limits.launchBoostMax),
                            step = 0.05f,
                            format = v => Num(v, 2) + " bar",
                            enabled = limits.canEditLaunchBoost,
                            disabledReason = "Precisa de turbina e controle de pressão."
                        });
                        list.Add(new ParamDef
                        {
                            label = "Rampa da pressão de largada",
                            hint = "Tempo para a pressão ir da de largada até a do mapa depois de soltar o 2-step (na 1ª). " +
                                   "No máximo segura a 1ª inteira: para pista lisa.",
                            get = () => Tune.EffectiveLaunchBoostRampSec,
                            set = v => workshop.SetLaunchBoostRamp(v),
                            min = TuningRules.LaunchBoostRampMinSec,
                            max = TuningRules.LaunchBoostRampHoldSec,
                            step = 0.5f,
                            format = v => v >= TuningRules.LaunchBoostRampHoldSec - 0.001f ? "1ª inteira" : Num(v, 1) + " s",
                            enabled = limits.canEditLaunchBoost && Tune.launchBoostBar > 0f,
                            disabledReason = limits.canEditLaunchBoost
                                ? "Com a pressão de largada cheia não há rampa."
                                : "Precisa de turbina e controle de pressão."
                        });
                    }

                    break;

                case Editor.TractionAction:
                    AddTractionParams(list);
                    break;

                case Editor.BoostMap:
                    list.Add(new ParamDef
                    {
                        label = "Pressão alvo do mapa",
                        hint = "A turbina montada vai até " + Num(limits.boostMax, 2) + " bar; o miolo aguenta " +
                               Num(Summary.spec.safeBoostBar, 2) + " bar com segurança.",
                        get = () => Tune.boostBar,
                        set = v => workshop.SetBoost(v),
                        min = limits.boostMin,
                        max = limits.boostMax,
                        step = 0.05f,
                        format = v => Num(v, 2) + " bar",
                        enabled = limits.canEditBoost,
                        danger = Tune.boostBar > Summary.spec.safeBoostBar + 0.001f
                    });
                    break;

                default:
                    bool unsafeRpm = Tune.revLimitRpm > limits.safeRpm + 1f;
                    list.Add(new ParamDef
                    {
                        label = "Limitador de rotação",
                        hint = unsafeRpm
                            ? "ACIMA do giro seguro (" + Num(limits.safeRpm, 0) + " rpm): válvula pode flutuar."
                            : "Seguro até " + Num(limits.safeRpm, 0) + " rpm com este cabeçote e miolo.",
                        get = () => Tune.revLimitRpm,
                        set = v => workshop.SetRevLimit(v),
                        min = limits.revLimitMin,
                        max = limits.revLimitMax,
                        step = 100f,
                        format = v => Num(v, 0) + " rpm",
                        danger = unsafeRpm
                    });
                    break;
            }

            return list;
        }

        private void AddTractionParams(List<ParamDef> list)
        {
            EcuMap ecu = Ecu;
            bool on = ecu.tractionEnabled;
            const string off = "Ligue o controle de tração na tabela do alvo de patinação.";
            list.Add(new ParamDef
            {
                label = "Nível de reação",
                hint = "1 = suave, demora a tirar força; 10 = agressivo, segura a patinação na hora mas pode \"matar\" a saída.",
                get = () => ecu.tractionReaction,
                set = v => ecu.tractionReaction = v,
                min = EcuMap.TractionReactionMin,
                max = EcuMap.TractionReactionMax,
                step = 1f,
                format = v => Num(v, 0),
                enabled = on,
                disabledReason = off
            });
            list.Add(new ParamDef
            {
                label = "Patinação mínima para atuar",
                hint = "Abaixo disso o controle não entra, mesmo acima do alvo.",
                get = () => ecu.tractionMinSlipPct,
                set = v => ecu.tractionMinSlipPct = v,
                min = EcuMap.TractionSlipMinPct,
                max = EcuMap.TractionSlipMaxPct,
                step = 1f,
                format = v => Num(v, 0) + "%",
                enabled = on,
                disabledReason = off
            });
            list.Add(new ParamDef
            {
                label = "Atraso de ponto máximo",
                hint = "O primeiro passo: tira ponto até este valor. Menos força e menos detonação. 0 = vai direto ao corte.",
                get = () => -ecu.tractionRetardDeg,
                set = v => ecu.tractionRetardDeg = -v,
                min = -EcuMap.TractionRetardMaxDeg,
                max = 0f,
                step = 1f,
                format = v => Signed(v, 0, "°"),
                enabled = on,
                disabledReason = off
            });
            list.Add(new ParamDef
            {
                label = "Corte de ignição máximo",
                hint = "O segundo passo, se o atraso não segurar: corta ignição até este tanto. 0 = só atrasa.",
                get = () => ecu.tractionCutPct,
                set = v => ecu.tractionCutPct = v,
                min = 0f,
                max = EcuMap.TractionCutMaxPct,
                step = 5f,
                format = v => Num(v, 0) + "%",
                enabled = on,
                disabledReason = off
            });
            if (build.HasTurbo)
                list.Add(new ParamDef
                {
                    label = "Pressão tirada patinando",
                    hint = "Com o pneu patinando acima do alvo, o controle de pressão baixa a turbina este tanto. 0 = não mexe.",
                    get = () => ecu.tractionBoostCutBar,
                    set = v => ecu.tractionBoostCutBar = v,
                    min = 0f,
                    max = EcuMap.TractionBoostCutMaxBar,
                    step = 0.05f,
                    format = v => v <= 0f ? "não mexe" : "−" + Num(v, 2) + " bar",
                    enabled = on,
                    disabledReason = off
                });
            list.Add(new ParamDef
            {
                label = "Começa depois da largada",
                hint = "Segundos depois de soltar o carro até o controle atuar. Deixa a embreagem patinar na saída sem ele derrubar o giro.",
                get = () => ecu.tractionStartSec,
                set = v => ecu.tractionStartSec = v,
                min = 0f,
                max = EcuMap.TractionStartMaxSec,
                step = 0.05f,
                format = v => v <= 0f ? "na largada" : Num(v, 2) + " s",
                enabled = on,
                disabledReason = off
            });
        }

        private void DrawParams(Rect rect, List<ParamDef> list)
        {
            Ui.Label(new Rect(rect.x, rect.y, rect.width, 26f), EditorTitle(editor), 17, UiTheme.Text);
            const float rowHeight = 86f;
            float footer = 50f;
            var view = new Rect(rect.x, rect.y + 34f, rect.width, rect.height - 34f - footer);
            Ui.BeginScroll(view, ref paramScroll, list.Count * (rowHeight + 8f));
            float width = view.width - 12f;
            for (int i = 0; i < list.Count; i++)
                DrawParam(new Rect(0f, i * (rowHeight + 8f), width, rowHeight), list[i], i + 1, list.Count);
            Ui.EndScroll();

            DrawSaveCancel(new Rect(rect.x, rect.yMax - footer + 6f, rect.width, footer - 6f));
        }

        private void DrawParam(Rect rect, ParamDef param, int index, int count)
        {
            Ui.Box(rect, new Color(1f, 1f, 1f, 0.04f));
            Ui.Label(new Rect(rect.x + 14f, rect.y + 6f, rect.width - 300f, 24f), param.label, 16,
                param.enabled ? UiTheme.Text : UiTheme.TextFaint);
            Ui.Label(new Rect(rect.xMax - 70f, rect.y + 6f, 58f, 20f), index + "/" + count, 11, UiTheme.TextFaint, TextAnchor.MiddleRight);
            string note = param.enabled ? param.hint : param.disabledReason;
            Ui.Label(new Rect(rect.x + 14f, rect.y + 30f, rect.width - 330f, 50f), note, 12,
                param.enabled ? (param.danger ? UiTheme.Red : UiTheme.TextDim) : UiTheme.Orange, TextAnchor.UpperLeft, false);

            float current = param.get();
            const float button = 56f;
            float controlsX = rect.xMax - 14f - button * 2f - 170f - 12f;
            float y = rect.y + 24f;
            if (Ui.RepeatButton(new Rect(controlsX, y, button, 44f), "−", param.enabled)) SetParam(param, current - param.step);
            var valueRect = new Rect(controlsX + button + 6f, y, 170f, 44f);
            Ui.Box(valueRect, param.enabled ? new Color(1f, 1f, 1f, 0.10f) : BarLocked);
            Ui.Label(valueRect, param.enabled ? param.format(current) : "—", 18, UiTheme.Text, TextAnchor.MiddleCenter);
            if (Ui.RepeatButton(new Rect(valueRect.xMax + 6f, y, button, 44f), "+", param.enabled)) SetParam(param, current + param.step);
        }

        private void SetParam(ParamDef param, float value)
        {
            value = Mathf.Clamp(Mathf.Round(value / param.step) * param.step, param.min, param.max);
            param.set(value);
            Changed();
        }

        // =====================================================================
        //  RESUMO (lado direito)
        // =====================================================================

        private void DrawSummary(Rect rect)
        {
            PerformanceSummary summary = Summary;
            Rect inner = Ui.Panel(rect, "O CARRO AGORA");
            float y = inner.y - 4f;
            float w = inner.width;
            bool editing = (page == Page.Table || page == Page.Params) && snapshot != null;

            DynoResult dyno = summary.dyno;
            float half = (w - 6f) * 0.5f;
            UiWidgets.BigStat(Ui, new Rect(inner.x, y, half, 72f), "Potência", Mathf.RoundToInt(dyno.peakPowerCv) + " cv",
                "a " + Mathf.RoundToInt(dyno.peakPowerRpm / 50f) * 50 + " rpm", UiTheme.Yellow);
            UiWidgets.BigStat(Ui, new Rect(inner.x + half + 6f, y, half, 72f), "Torque", Num(dyno.peakTorqueKgfm, 1) + " kgfm",
                "a " + Mathf.RoundToInt(dyno.peakTorqueRpm / 50f) * 50 + " rpm", UiTheme.Blue);
            y += 76f;
            if (editing) y = Delta(inner.x, y, w, Signed(dyno.peakPowerCv - beforePower, 0, " cv"), dyno.peakPowerCv >= beforePower - 0.5f);
            y += 4f;

            Ui.Label(new Rect(inner.x, y, w, 18f), workshop.ReferenceTrack.displayName.ToUpper() + " · " + workshop.ReferenceDistance.ToLabel(),
                12, UiTheme.Yellow);
            y += 20f;
            RunResult run = summary.predictedRun;
            UiWidgets.BigRow(Ui, new Rect(inner.x, y, w, 36f), "Tempo previsto",
                run.finished ? Num(run.elapsedTime, 3) + " s" : "não completa", run.finished ? UiTheme.Text : UiTheme.Red);
            y += 36f;
            if (editing && run.finished && beforeFinished)
                y = Delta(inner.x, y, w, Signed(run.elapsedTime - beforeTime, 3, " s"), run.elapsedTime <= beforeTime + 0.0005f);
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 25f), "60 pés / final",
                run.finished ? Num(run.time60ft, 3) + " s · " + Num(run.trapSpeedKmh, 0) + " km/h" : "—", UiTheme.Text, 16);
            y += 31f;

            float risk = summary.breakdown.totalRisk;
            Color riskColor = UiWidgets.RiskColor(risk);
            Ui.Label(new Rect(inner.x, y, w * 0.6f, 20f), "Risco de quebra", 15, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            Ui.Label(new Rect(inner.x, y, w, 20f), UiWidgets.Percent(risk), 18, riskColor, TextAnchor.MiddleRight);
            y += 22f;
            Ui.Bar(new Rect(inner.x, y, w, 8f), Mathf.Sqrt(Mathf.Clamp01(risk)), riskColor);
            y += 12f;
            if (editing && Mathf.Abs(risk - beforeRisk) >= 0.005f)
                y = Delta(inner.x, y, w, "risco " + Signed((risk - beforeRisk) * 100f, 0, "%"), risk <= beforeRisk);
            if (risk >= 0.03f && summary.breakdown.mostLikelyFailure != FailureType.None)
            {
                Ui.Label(new Rect(inner.x, y, w, 18f), "Mais provável: " + summary.breakdown.mostLikelyFailure.ToLabel(), 12, riskColor,
                    TextAnchor.MiddleLeft, false);
                y += 18f;
            }

            y += 8f;
            float buttonY = rect.yMax - 56f;
            List<BuildWarning> warnings = summary.warnings;
            for (int i = 0; i < warnings.Count && y < buttonY - 40f; i++)
            {
                float height = Mathf.Min(Ui.TextHeight(warnings[i].message, 13, w - 18f, false) + 8f, buttonY - y - 6f);
                Color color = UiWidgets.SeverityColor(warnings[i].severity);
                Ui.Box(new Rect(inner.x, y, w, height), UiTheme.PanelDark);
                Ui.Box(new Rect(inner.x, y, 3f, height), color);
                Ui.Label(new Rect(inner.x + 9f, y + 4f, w - 14f, height - 8f), warnings[i].message, 13, color, TextAnchor.UpperLeft, false);
                y += height + 5f;
            }

            if (Ui.Button(new Rect(inner.x, buttonY, w, 44f), "DINAMÔMETRO", ButtonKind.Normal, true, 15, icon: UiIcon.Gauge))
                App.Push(new DynoScreen(build, workshop.ReferenceTrack, workshop.IsSandbox ? "Modo livre" : "Carreira"));
        }

        private float Delta(float x, float y, float width, string text, bool good)
        {
            Ui.Label(new Rect(x, y - 2f, width, 16f), "desde que abriu: " + text, 11, good ? UiTheme.Green : UiTheme.Orange,
                TextAnchor.MiddleRight, false);
            return y + 16f;
        }
    }
}
