using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Peças de tela que várias telas repetem: o carro de perfil, linhas de ficha técnica, avisos.</summary>
    public static class UiWidgets
    {
        /// <summary>
        /// Desenha o carro de perfil (a mesma arte da visão lateral da corrida) encaixado no
        /// retângulo, com as rodas no lugar e apoiado na base.
        /// </summary>
        public static void DrawCar(Ui ui, Rect rect, CarData car, bool slick = false, Color? paint = null)
        {
            if (car == null) return;
            CarSideArt art = PlaceholderArt.CreateCarSide(car, slick, paint);
            if (art == null || art.body == null) return;

            Bounds bounds = art.body.bounds;
            float width = Mathf.Max(0.1f, bounds.size.x);
            float height = Mathf.Max(0.1f, bounds.size.y);
            float scale = Mathf.Min(rect.width / width, rect.height / height);

            // O pivô do sprite fica no meio do carro, na altura do chão.
            float pivotX = rect.x + rect.width * 0.5f - bounds.center.x * scale;
            float groundY = rect.yMax + bounds.min.y * scale;

            ui.Box(new Rect(pivotX + bounds.min.x * scale + 6f, groundY - 4f, width * scale - 12f, 7f), new Color(0f, 0f, 0f, 0.4f));
            ui.Sprite(new Rect(pivotX + bounds.min.x * scale, groundY - bounds.max.y * scale, width * scale, height * scale), art.body);

            if (art.wheel != null)
            {
                Vector3 wheelSize = art.wheel.bounds.size;
                DrawWheel(ui, art.wheel, pivotX + art.rearAxle.x * scale, groundY - art.rearAxle.y * scale, wheelSize.x * scale, wheelSize.y * scale);
                DrawWheel(ui, art.wheel, pivotX + art.frontAxle.x * scale, groundY - art.frontAxle.y * scale, wheelSize.x * scale, wheelSize.y * scale);
            }
        }

        /// <summary>O carro do jogador: com a cor escolhida e os pneus montados.</summary>
        public static void DrawCar(Ui ui, Rect rect, CarBuild build)
        {
            if (build == null) return;
            DrawCar(ui, rect, build.car, build.TireType == TireType.Slick, build.PaintColor);
        }

        /// <summary>A cor da pintura (id de <see cref="CarPaints"/>; vazio = a de fábrica do modelo).</summary>
        public static Color PaintColorOf(CarData car, string paintId)
        {
            PaintChoice paint = CarPaints.Find(paintId);
            return paint != null ? paint.color : car.paintColor;
        }

        /// <summary>
        /// Seletor "&lt; Cor: Preto &gt;" com uma amostra da cor. Retorna o passo que o jogador
        /// deu (-1, 0 ou +1); quem chama decide se pinta na hora ou só mostra a cor.
        /// </summary>
        public static int PaintStepper(Ui ui, Rect rect, CarData car, string paintId)
        {
            if (car == null) return 0;
            float swatch = rect.height - 8f;
            ui.Box(new Rect(rect.x, rect.y + 4f, swatch, swatch), new Color(0f, 0f, 0f, 0.6f));
            ui.Box(new Rect(rect.x + 2f, rect.y + 6f, swatch - 4f, swatch - 4f), PaintColorOf(car, paintId));
            return ui.Stepper(new Rect(rect.x + swatch + 8f, rect.y, rect.width - swatch - 8f, rect.height),
                "Cor: " + CarPaints.NameOf(paintId), true, 14);
        }

        private static void DrawWheel(Ui ui, Sprite wheel, float cx, float cy, float width, float height)
        {
            ui.Sprite(new Rect(cx - width * 0.5f, cy - height * 0.5f, width, height), wheel);
        }

        /// <summary>"Rótulo ........ valor" numa linha.</summary>
        public static void Stat(Ui ui, Rect rect, string label, string value, Color valueColor, int size = 15)
        {
            ui.Label(new Rect(rect.x, rect.y, rect.width * 0.55f, rect.height), label, size - 1, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            ui.Label(new Rect(rect.x + rect.width * 0.40f, rect.y, rect.width * 0.60f, rect.height), value, size, valueColor, TextAnchor.MiddleRight);
        }

        /// <summary>
        /// Bloco de número grande (como no dinamômetro): nome pequeno em cima, valor em letra de
        /// placar e uma linha de detalhe embaixo. A altura do retângulo manda no tamanho da letra.
        /// </summary>
        public static void BigStat(Ui ui, Rect rect, string label, string value, string detail, Color valueColor)
        {
            bool small = rect.height < 66f;
            ui.Box(rect, UiTheme.PanelDark);
            ui.LabelLine(new Rect(rect.x + 9f, rect.y + 4f, rect.width - 14f, 16f), label.ToUpperInvariant(), 11, UiTheme.TextDim,
                TextAnchor.MiddleLeft, false);
            ui.LabelLine(new Rect(rect.x + 9f, rect.y + (small ? 17f : 19f), rect.width - 14f, small ? 22f : 32f), value, small ? 22 : 30,
                valueColor, TextAnchor.MiddleLeft, true, true);
            ui.LabelLine(new Rect(rect.x + 9f, rect.yMax - (small ? 19f : 21f), rect.width - 14f, 17f), detail, small ? 12 : 13,
                UiTheme.TextDim, TextAnchor.MiddleLeft, false);
        }

        /// <summary>Linha com o nome à esquerda e um número grande de placar à direita.</summary>
        public static void BigRow(Ui ui, Rect rect, string label, string value, Color valueColor)
        {
            ui.Label(new Rect(rect.x, rect.y, rect.width * 0.55f, rect.height), label, 16, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            ui.LabelLine(new Rect(rect.x + rect.width * 0.40f, rect.y, rect.width * 0.60f, rect.height), value, rect.height < 32f ? 23 : 30,
                valueColor, TextAnchor.MiddleRight, true, true);
        }

        public static void Stat(Ui ui, Rect rect, string label, string value)
        {
            Stat(ui, rect, label, value, UiTheme.Text);
        }

        public static Color SeverityColor(WarningSeverity severity)
        {
            switch (severity)
            {
                case WarningSeverity.Critico: return UiTheme.Red;
                case WarningSeverity.Atencao: return UiTheme.Yellow;
                default: return UiTheme.Blue;
            }
        }

        /// <summary>Cor do risco de quebra por puxada.</summary>
        public static Color RiskColor(float risk)
        {
            if (risk < 0.03f) return UiTheme.Green;
            return risk < 0.15f ? UiTheme.Yellow : UiTheme.Red;
        }

        public static string Percent(float value01)
        {
            float percent = value01 * 100f;
            if (percent > 0f && percent < 1f) return "<1%";
            return Mathf.RoundToInt(percent) + "%";
        }

        /// <summary>Uma linha da ficha: "150 cv · 20,1 kgfm · 890 kg · Dianteira".</summary>
        public static string SpecLine(CarBuild build, PerformanceSummary summary)
        {
            if (build == null || summary == null) return "";
            return Mathf.RoundToInt(summary.dyno.peakPowerCv) + " cv · " +
                   RaceHud.Seconds(summary.dyno.peakTorqueKgfm, 1) + " kgfm · " +
                   Mathf.RoundToInt(summary.spec.massKg) + " kg · Tração " + build.car.Drivetrain.ToLabel().ToLower();
        }

        /// <summary>Ficha de catálogo (carro original): potência, torque, peso e tração de fábrica.</summary>
        /// <param name="compact">Versão curta, para listas ("integral · turbo").</param>
        public static string FactoryLine(CarData car, bool compact = false)
        {
            string numbers = Mathf.RoundToInt(car.engine.nominalPowerCv) + " cv · " +
                             RaceHud.Seconds(car.engine.nominalTorqueKgfm, 1) + " kgfm · " +
                             Mathf.RoundToInt(car.chassis.curbWeightKg) + " kg · ";
            if (compact)
                return numbers + car.Drivetrain.ToLabel().ToLower() + (car.engine.factoryTurbo ? " · turbo" : "");
            return numbers + "Tração " + car.Drivetrain.ToLabel().ToLower() + (car.engine.factoryTurbo ? " · Turbo de fábrica" : "");
        }

        /// <summary>
        /// Barras de condição dos grupos de peças (dez), uma por linha: cada grupo mostra o componente
        /// mais gasto dele (o que vai quebrar primeiro). Devolve a altura usada.
        /// </summary>
        public static float ConditionBars(Ui ui, Rect rect, CarBuild build, float rowHeight = 22f)
        {
            float y = rect.y;
            for (int i = 0; i < GameEnumExtensions.PartGroupCount; i++)
            {
                var group = (PartGroup)i;
                float condition = GroupCondition(build, group);
                ui.Label(new Rect(rect.x, y, rect.width * 0.46f, rowHeight), group.ShortLabel(), rowHeight >= 21f ? 15 : 13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                var bar = new Rect(rect.x + rect.width * 0.46f, y + rowHeight * 0.5f - 5f, rect.width * 0.38f, 10f);
                ui.Bar(bar, condition, UiTheme.Health(condition));
                if (condition <= 0f)
                {
                    // "QUEBRADO" não cabe na coluna do número: vai por cima da barra vazia.
                    ui.Label(new Rect(bar.x, y, rect.xMax - bar.x, rowHeight), "QUEBRADO", 12, UiTheme.Red, TextAnchor.MiddleRight);
                }
                else
                {
                    ui.Label(new Rect(bar.xMax + 4f, y, rect.xMax - bar.xMax - 4f, rowHeight),
                        Mathf.RoundToInt(condition * 100f) + "%", rowHeight >= 21f ? 14 : 12, UiTheme.Text, TextAnchor.MiddleRight);
                }
                y += rowHeight;
            }

            return y - rect.y;
        }

        /// <summary>A condição do componente mais gasto do grupo (1 se o grupo não tem peça montada).</summary>
        public static float GroupCondition(CarBuild build, PartGroup group)
        {
            return GroupCondition(group, slot => build.GetInstalled(slot) != null ? build.GetCondition(slot) : 1f);
        }

        /// <summary>O menor valor de <paramref name="condition"/> entre os componentes do grupo.</summary>
        public static float GroupCondition(PartGroup group, System.Func<PartSlot, float> condition)
        {
            PartSlot[] slots = group.Slots();
            float worst = 1f;
            for (int i = 0; i < slots.Length; i++) worst = Mathf.Min(worst, condition(slots[i]));
            return worst;
        }

        public static string ShortSlot(PartSlot slot)
        {
            return slot.ToLabel();
        }

        public static string TrackLine(TrackData track)
        {
            if (track == null) return "";
            string prep;
            switch (track.prepLevel)
            {
                case TrackPrepLevel.VHT: prep = "pista com cola"; break;
                case TrackPrepLevel.Alto: prep = "pista bem preparada"; break;
                case TrackPrepLevel.Medio: prep = "pista de preparo médio"; break;
                default: prep = "asfalto sem preparo"; break;
            }

            return track.location + " · " + prep + " · " + Mathf.RoundToInt(track.altitudeM) + " m de altitude";
        }
    }
}
