using System.Collections.Generic;
using System.Globalization;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O datalogger da injeção programável: as puxadas gravadas (giro, pressão, lambda, ponto,
    /// detonação, bicos, patinação...) em três gráficos empilhados no tempo, com as marcas da puxada,
    /// as faixas do que estava ligado (2-step, troca, patinando, corte) e um cursor que se arrasta
    /// para ler todos os canais num instante. Dá para comparar duas gravações e simular uma puxada
    /// com o mapa atual sem ir para a pista.
    ///
    /// As gravações ficam só enquanto o jogo está aberto (<see cref="RunLogBook"/>).
    /// </summary>
    public sealed class DataloggerScreen : GameScreen
    {
        private const int PanelCount = 3;
        private const float LaunchViewFrom = -1f;
        private const float LaunchViewTo = 3f;

        private struct ChannelInfo
        {
            public string name;
            public string unit;
            public int decimals;
            public Color32 color;
            public Color32 dim;
        }

        private struct FlagRow
        {
            public string label;
            public LogFlags flags;
            public Color color;
        }

        private static readonly ChannelInfo[] Channels =
        {
            Info("Rotação", "rpm", 0, new Color32(255, 204, 41, 255)),
            Info("Velocidade", "km/h", 0, new Color32(235, 238, 245, 255)),
            Info("Pressão", "bar", 2, new Color32(84, 200, 255, 255)),
            Info("Lambda", "", 2, new Color32(90, 220, 120, 255)),
            Info("Ponto", "°", 1, new Color32(255, 150, 60, 255)),
            Info("Detonação", "°", 1, new Color32(255, 90, 80, 255)),
            Info("Bicos", "%", 0, new Color32(190, 130, 255, 255)),
            Info("Patinação", "%", 0, new Color32(255, 120, 170, 255)),
            Info("Torque", "kgfm", 1, new Color32(120, 170, 255, 255)),
            Info("Marcha", "", 0, new Color32(220, 220, 220, 255)),
            Info("Aceleração", "g", 2, new Color32(160, 230, 230, 255)),
            Info("Temp. do pneu", "%", 0, new Color32(240, 170, 120, 255))
        };

        private static readonly FlagRow[] FlagRows =
        {
            new FlagRow { label = "2-STEP", flags = LogFlags.TwoStep, color = new Color(0.33f, 0.72f, 1f, 0.9f) },
            new FlagRow { label = "EMBREAGEM", flags = LogFlags.ClutchSlip, color = new Color(0.55f, 0.60f, 0.72f, 0.9f) },
            new FlagRow { label = "PATINANDO", flags = LogFlags.WheelSpin, color = new Color(1f, 0.36f, 0.31f, 0.95f) },
            new FlagRow { label = "TROCA", flags = LogFlags.Shifting, color = new Color(0.92f, 0.92f, 0.95f, 0.9f) },
            new FlagRow { label = "CORTE", flags = LogFlags.Limiter | LogFlags.TimeCut, color = new Color(1f, 0.58f, 0.18f, 0.95f) },
            new FlagRow { label = "C. TRAÇÃO", flags = LogFlags.TractionControl, color = new Color(0.36f, 0.86f, 0.55f, 0.95f) },
            new FlagRow { label = "EMPINANDO", flags = LogFlags.FrontLift, color = new Color(0.70f, 0.45f, 1f, 0.95f) }
        };

        private static readonly Color32 PlotBack = new Color32(10, 12, 17, 255);
        private static readonly Color32 GridColor = new Color32(30, 34, 44, 255);
        private static readonly Color32 GridStrong = new Color32(52, 58, 72, 255);
        private static readonly Color32 ZeroLine = new Color32(90, 96, 112, 255);
        private static readonly Color32 ShiftMark = new Color32(255, 255, 255, 40);
        private static readonly Color32 SixtyMark = new Color32(90, 220, 120, 110);
        private static readonly Color32 EighthMark = new Color32(255, 204, 41, 90);
        private static readonly Color32 FinishMark = new Color32(255, 255, 255, 120);
        private static readonly Color32 FailureMark = new Color32(255, 80, 70, 170);

        private readonly CarBuild build;
        private readonly TrackData track;
        private readonly RaceDistance distance;
        private readonly string context;
        private readonly RunLog focus;

        private IList<RunLog> logs;
        private RunLog current;
        private RunLog compare;
        private readonly LogChannel[] panels = new LogChannel[PanelCount];
        private int zoom;
        private float cursorTime;
        private List<LogFinding> findings;

        private readonly PixelCanvas[] canvases = new PixelCanvas[PanelCount];
        private readonly Texture2D[] textures = new Texture2D[PanelCount];
        private bool dirty = true;
        private float viewFrom;
        private float viewTo;

        /// <param name="track">Pista para simular uma puxada (a da corrida ou a de referência da oficina).</param>
        /// <param name="focus">Gravação para abrir já selecionada (a puxada que acabou de terminar).</param>
        public DataloggerScreen(CarBuild build, TrackData track, RaceDistance distance, string context, RunLog focus = null)
        {
            this.build = build;
            this.track = track;
            this.distance = distance;
            this.context = context;
            this.focus = focus;
            panels[0] = LogChannel.Rpm;
            panels[1] = build != null && build.HasTurbo ? LogChannel.Boost : LogChannel.Speed;
            panels[2] = LogChannel.Lambda;
        }

        private static ChannelInfo Info(string name, string unit, int decimals, Color32 color)
        {
            return new ChannelInfo
            {
                name = name,
                unit = unit,
                decimals = decimals,
                color = color,
                dim = new Color32((byte)(color.r * 0.45f), (byte)(color.g * 0.45f), (byte)(color.b * 0.45f), 255)
            };
        }

        // =====================================================================
        //  CICLO
        // =====================================================================

        public override void OnShow()
        {
            logs = App.Logs.For(build.instanceId);
            if (logs.Count == 0) Simulate();
            Select(focus != null && logs.Contains(focus) ? focus : App.Logs.Latest(build.instanceId));
        }

        public override void OnHide()
        {
            for (int i = 0; i < PanelCount; i++)
            {
                if (textures[i] != null) Object.Destroy(textures[i]);
                textures[i] = null;
                canvases[i] = null;
            }
        }

        private void Select(RunLog log)
        {
            current = log;
            compare = Previous(log);
            findings = RunLogAnalysis.Findings(current);
            cursorTime = current != null && current.finished ? Mathf.Min(1f, current.EndTime) : 0f;
            dirty = true;
        }

        private RunLog Previous(RunLog log)
        {
            int index = logs.IndexOf(log);
            return index > 0 ? logs[index - 1] : null;
        }

        /// <summary>Puxada simulada com o mapa atual (piloto ideal), gravada junto com as outras.</summary>
        private void Simulate()
        {
            TrackData where = track ?? Database.tracks[0];
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(build, where);
            RunLog log = CarPhysicsCalculator.SimulateRunLog(spec, distance, DriverProfile.Ideal(), RunOptions.Prediction(),
                build.car.NameWithYear, where.displayName, "Simulação");
            App.KeepRunLog(build, log);
            logs = App.Logs.For(build.instanceId);
            Select(log);
        }

        // =====================================================================
        //  DESENHO
        // =====================================================================

        public override void Draw()
        {
            App.Header("DATALOGGER", build.car.NameWithYear + " · " + context);
            Rect area = ContentArea;
            float sideWidth = Mathf.Min(340f, area.width * 0.30f);
            var graph = new Rect(area.x, area.y, area.width - sideWidth - 12f, area.height);
            var side = new Rect(graph.xMax + 12f, area.y, sideWidth, area.height);

            if (current == null || current.Count < 2)
            {
                Ui.Panel(graph);
                Ui.Label(graph, "Nenhuma puxada gravada.", 16, UiTheme.TextDim, TextAnchor.MiddleCenter);
            }
            else
            {
                DrawGraphs(graph);
            }

            DrawSide(side);
        }

        private void DrawGraphs(Rect rect)
        {
            Ui.Panel(rect);
            var inner = new Rect(rect.x + 10f, rect.y + 8f, rect.width - 20f, rect.height - 14f);
            const float labelColumn = 92f;
            const float toolbar = 34f;
            const float eventsRow = 20f;
            const float panelHeader = 30f;
            const float rowHeight = 15f;
            float stripHeight = FlagRows.Length * rowHeight;
            const float axisHeight = 22f;

            // ---- barra: zoom e legenda
            int newZoom = Ui.Tabs(new Rect(inner.x, inner.y, Mathf.Min(360f, inner.width * 0.5f), 30f),
                new[] { "PUXADA INTEIRA", "LARGADA" }, zoom);
            if (newZoom != zoom)
            {
                zoom = newZoom;
                dirty = true;
            }

            float legendX = inner.xMax;
            if (compare != null)
            {
                string compareText = "#" + compare.number + " " + Short(compare);
                legendX -= LegendWidth(compareText);
                Ui.Box(new Rect(legendX, inner.y + 13f, 18f, 3f), new Color(0.55f, 0.55f, 0.55f, 1f));
                Ui.Label(new Rect(legendX + 24f, inner.y, 300f, 30f), compareText, 13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            }

            string currentText = "#" + current.number + " " + Short(current);
            legendX -= LegendWidth(currentText);
            Ui.Box(new Rect(legendX, inner.y + 12f, 18f, 5f), UiTheme.Text);
            Ui.Label(new Rect(legendX + 24f, inner.y, 300f, 30f), currentText, 13, UiTheme.Text, TextAnchor.MiddleLeft, false);

            // ---- faixa de tempo vista
            float from, to;
            ViewRange(out from, out to);
            if (!Mathf.Approximately(from, viewFrom) || !Mathf.Approximately(to, viewTo))
            {
                viewFrom = from;
                viewTo = to;
                dirty = true;
            }

            float plotX = inner.x + labelColumn;
            float plotWidth = inner.width - labelColumn;
            float y = inner.y + toolbar;
            var eventsRect = new Rect(plotX, y, plotWidth, eventsRow);
            y += eventsRow;

            float panelsHeight = inner.yMax - y - stripHeight - axisHeight - 8f;
            float panelHeight = (panelsHeight - (PanelCount - 1) * 6f) / PanelCount;
            var plots = new Rect[PanelCount];
            for (int i = 0; i < PanelCount; i++)
            {
                var header = new Rect(inner.x, y, inner.width, panelHeader);
                plots[i] = new Rect(plotX, y + panelHeader, plotWidth, Mathf.Max(30f, panelHeight - panelHeader));
                DrawPanelHeader(header, i);
                y = plots[i].yMax + 6f;
            }

            var strip = new Rect(plotX, y, plotWidth, stripHeight);
            var axis = new Rect(plotX, strip.yMax + 4f, plotWidth, axisHeight);

            // ---- cursor: arrastar em qualquer gráfico ou nas faixas
            Vector2 pointer;
            for (int i = 0; i < PanelCount; i++)
                if (Ui.Holding(plots[i], out pointer)) cursorTime = TimeAt(plots[i], pointer.x);
            if (Ui.Holding(strip, out pointer)) cursorTime = TimeAt(strip, pointer.x);
            cursorTime = Mathf.Clamp(cursorTime, viewFrom, viewTo);

            // ---- gráficos
            for (int i = 0; i < PanelCount; i++) DrawPlot(i, plots[i], inner.x);
            dirty = false;

            DrawEvents(eventsRect, plots[0].y, plots[PanelCount - 1].yMax);
            DrawStrip(strip, inner.x);
            DrawAxis(axis);

            // ---- linha do cursor por cima de tudo
            float cx = X(strip, cursorTime);
            Ui.Box(new Rect(cx, plots[0].y, 1f, strip.yMax - plots[0].y), new Color(1f, 1f, 1f, 0.75f));
            var bubble = new Rect(Mathf.Clamp(cx - 36f, axis.x, axis.xMax - 72f), axis.y, 72f, axis.height);
            Ui.Box(bubble, UiTheme.PanelLight);
            Ui.Label(bubble, F(cursorTime, 2) + " s", 13, UiTheme.Text, TextAnchor.MiddleCenter);
        }

        private float LegendWidth(string text)
        {
            return 24f + Ui.TextWidth(text, 13, false) + 18f;
        }

        private void DrawPanelHeader(Rect header, int panel)
        {
            LogChannel channel = panels[panel];
            ChannelInfo info = Channels[(int)channel];
            int step = Ui.Stepper(new Rect(header.x + 92f, header.y, 260f, header.height - 2f), info.name, true, 14);
            if (step != 0)
            {
                int count = Channels.Length;
                panels[panel] = (LogChannel)(((int)channel + step + count) % count);
                dirty = true;
            }

            RunLogSample sample = current.SampleAt(cursorTime);
            string value = Value(channel, RunLog.Value(sample, channel));
            if (compare != null)
            {
                RunLogSample other = compare.SampleAt(cursorTime);
                value = Value(channel, RunLog.Value(other, channel)) + "   " + value;
                Ui.Label(new Rect(header.xMax - 320f, header.y, 320f, header.height), value, 15, UiTheme.TextDim,
                    TextAnchor.MiddleRight);
                Ui.Label(new Rect(header.xMax - 160f, header.y, 160f, header.height),
                    Value(channel, RunLog.Value(sample, channel)), 15, ToColor(info.color), TextAnchor.MiddleRight);
            }
            else
            {
                Ui.Label(new Rect(header.xMax - 200f, header.y, 200f, header.height), value, 15, ToColor(info.color),
                    TextAnchor.MiddleRight);
            }
        }

        private void DrawPlot(int panel, Rect plot, float labelX)
        {
            LogChannel channel = panels[panel];
            float min, max;
            Scale(channel, out min, out max);

            int width = Mathf.Max(16, Mathf.RoundToInt(plot.width));
            int height = Mathf.Max(16, Mathf.RoundToInt(plot.height));
            if (canvases[panel] == null || canvases[panel].Width != width || canvases[panel].Height != height)
            {
                canvases[panel] = new PixelCanvas(width, height);
                if (textures[panel] != null) Object.Destroy(textures[panel]);
                var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.hideFlags = HideFlags.HideAndDontSave;
                textures[panel] = texture;
                dirty = true;
            }

            if (dirty)
            {
                Paint(canvases[panel], channel, min, max);
                textures[panel].SetPixels32(canvases[panel].Pixels);
                textures[panel].Apply(false, false);
            }

            Ui.Image(plot, textures[panel]);
            Ui.Outline(plot, UiTheme.Line, 1f);

            // escala
            ChannelInfo info = Channels[(int)channel];
            for (int i = 0; i <= 2; i++)
            {
                float fraction = i / 2f;
                float value = Mathf.Lerp(min, max, fraction);
                float y = plot.yMax - plot.height * fraction;
                Ui.Label(new Rect(labelX, y - 8f, plot.x - labelX - 6f, 16f), Value(channel, value, false), 12, UiTheme.TextDim,
                    TextAnchor.MiddleRight, false);
            }

            if (!string.IsNullOrEmpty(info.unit))
                Ui.Label(new Rect(labelX, plot.y + plot.height * 0.25f - 8f, plot.x - labelX - 6f, 16f), info.unit, 12,
                    ToColor(info.dim), TextAnchor.MiddleRight, false);
        }

        private void Paint(PixelCanvas canvas, LogChannel channel, float min, float max)
        {
            int w = canvas.Width;
            int h = canvas.Height;
            canvas.Clear(PlotBack);
            for (int i = 1; i < 4; i++) canvas.FillRect(0, Mathf.RoundToInt((h - 1) * i / 4f), w, 1, GridColor);

            float tick = TimeTick();
            for (float t = Mathf.Ceil(viewFrom / tick) * tick; t <= viewTo; t += tick)
                canvas.FillRect(PixelX(w, t), 0, 1, h, Mathf.Abs(t) < 0.001f ? GridStrong : GridColor);

            if (min < 0f && max > 0f)
                canvas.FillRect(0, Mathf.RoundToInt((h - 1) * Mathf.InverseLerp(min, max, 0f)), w, 1, ZeroLine);

            // Limites que ajudam a ler: corte de giro, 2-step, lambda de máxima potência.
            if (channel == LogChannel.Rpm && current.revLimitRpm > 0f) DashedLevel(canvas, current.revLimitRpm, min, max, FailureMark);
            if (channel == LogChannel.Lambda) DashedLevel(canvas, PhysicsConstants.BestPowerLambda, min, max, SixtyMark);
            if (channel == LogChannel.Injector) DashedLevel(canvas, 100f, min, max, FailureMark);

            foreach (RunLogEvent e in current.events)
            {
                if (e.time < viewFrom || e.time > viewTo || e.type == RunLogEventType.Launch) continue;
                Color32 color = e.type == RunLogEventType.Shift ? ShiftMark
                    : e.type == RunLogEventType.SixtyFeet ? SixtyMark
                    : e.type == RunLogEventType.Eighth ? EighthMark
                    : e.type == RunLogEventType.Failure ? FailureMark
                    : FinishMark;
                int x = PixelX(w, e.time);
                for (int y = 0; y < h; y += 4) canvas.BlendRect(x, y, 1, 2, color);
            }

            ChannelInfo info = Channels[(int)channel];
            if (compare != null) Trace(canvas, compare, channel, min, max, info.dim, 1);
            Trace(canvas, current, channel, min, max, info.color, 2);
        }

        private void DashedLevel(PixelCanvas canvas, float value, float min, float max, Color32 color)
        {
            if (value <= min || value >= max) return;
            int y = Mathf.RoundToInt((canvas.Height - 1) * Mathf.InverseLerp(min, max, value));
            for (int x = 0; x < canvas.Width; x += 6) canvas.BlendRect(x, y, 3, 1, color);
        }

        private void Trace(PixelCanvas canvas, RunLog log, LogChannel channel, float min, float max, Color32 color, int thickness)
        {
            int w = canvas.Width;
            int h = canvas.Height;
            bool has = false;
            int px = 0, py = 0;
            for (int i = 0; i < log.Count; i++)
            {
                RunLogSample sample = log.samples[i];
                if (sample.time < viewFrom - 0.05f) continue;
                if (sample.time > viewTo + 0.05f) break;
                int x = PixelX(w, sample.time);
                int y = Mathf.RoundToInt((h - 1) * Mathf.Clamp01(Mathf.InverseLerp(min, max, RunLog.Value(sample, channel))));
                if (has)
                {
                    for (int k = 0; k < thickness; k++) canvas.Line(px, py + k, x, y + k, color);
                }

                has = true;
                px = x;
                py = y;
            }
        }

        private void DrawEvents(Rect row, float top, float bottom)
        {
            float lastX = float.MinValue;
            foreach (RunLogEvent e in current.events)
            {
                if (e.time < viewFrom || e.time > viewTo) continue;
                string text;
                Color color;
                switch (e.type)
                {
                    case RunLogEventType.Launch: text = "LARGADA"; color = UiTheme.Blue; break;
                    case RunLogEventType.Shift: text = Mathf.RoundToInt(e.value) + "ª"; color = UiTheme.TextDim; break;
                    case RunLogEventType.SixtyFeet: text = "60 PÉS"; color = UiTheme.Green; break;
                    case RunLogEventType.Eighth: text = "201 m"; color = UiTheme.Yellow; break;
                    case RunLogEventType.Finish: text = "CHEGADA"; color = UiTheme.Text; break;
                    case RunLogEventType.Symptom: text = "AVISO"; color = UiTheme.Orange; break;
                    default: text = "QUEBRA"; color = UiTheme.Red; break;
                }

                float x = X(row, e.time);
                float width = text.Length * 8.5f + 10f;
                // O rótulo do fim do gráfico (a chegada) não pode passar da borda do quadro.
                float left = Mathf.Clamp(x - width * 0.5f, row.x, Mathf.Max(row.x, row.xMax - width));
                if (left < lastX + 2f) continue;
                Ui.Label(new Rect(left, row.y, width, row.height), text, 12, color, TextAnchor.MiddleCenter);
                lastX = left + width;
            }
        }

        private void DrawStrip(Rect strip, float labelX)
        {
            float rowHeight = strip.height / FlagRows.Length;
            Ui.Box(strip, new Color(0f, 0f, 0f, 0.35f));
            for (int r = 0; r < FlagRows.Length; r++)
            {
                FlagRow row = FlagRows[r];
                float y = strip.y + r * rowHeight;
                Ui.Label(new Rect(labelX, y - 2f, strip.x - labelX - 6f, rowHeight + 4f), row.label, 11, UiTheme.TextDim,
                    TextAnchor.MiddleRight, false);

                float runStart = float.NaN;
                for (int i = 0; i < current.Count; i++)
                {
                    RunLogSample sample = current.samples[i];
                    bool on = (sample.flags & row.flags) != 0 && sample.time >= viewFrom && sample.time <= viewTo;
                    if (on && float.IsNaN(runStart)) runStart = sample.time;
                    bool last = i == current.Count - 1;
                    if ((!on || last) && !float.IsNaN(runStart))
                    {
                        float end = on ? sample.time : current.samples[i - 1].time + RunLogger.SampleIntervalSec;
                        float x0 = X(strip, runStart);
                        float x1 = Mathf.Max(x0 + 1f, X(strip, end));
                        Ui.Box(new Rect(x0, y + 2f, x1 - x0, rowHeight - 3f), row.color);
                        runStart = float.NaN;
                    }
                }
            }
        }

        private void DrawAxis(Rect axis)
        {
            float tick = TimeTick();
            float labelEvery = tick * (viewTo - viewFrom > 8f ? 2f : 1f);
            for (float t = Mathf.Ceil(viewFrom / labelEvery) * labelEvery; t <= viewTo + 0.001f; t += labelEvery)
            {
                float x = X(axis, t);
                Ui.Label(new Rect(Mathf.Min(x - 30f, axis.xMax - 50f), axis.y, 60f, axis.height), F(t, tick < 1f ? 1 : 0) + " s", 12,
                    UiTheme.TextDim, TextAnchor.MiddleCenter, false);
            }
        }

        // =====================================================================
        //  LADO: gravação, resumo, leituras e cursor
        // =====================================================================

        private void DrawSide(Rect rect)
        {
            Rect inner = Ui.Panel(rect, "GRAVAÇÕES");
            float y = inner.y;
            float w = inner.width;

            if (current != null)
            {
                int index = logs.IndexOf(current);
                int step = Ui.Stepper(new Rect(inner.x, y, w, 34f), "#" + current.number + " · " + Short(current), logs.Count > 1, 14);
                if (step != 0 && logs.Count > 0)
                {
                    index = Mathf.Clamp(index + step, 0, logs.Count - 1);
                    Select(logs[index]);
                }

                y += 38f;
                Ui.Label(new Rect(inner.x, y, w, 18f), current.trackName + " · " + current.distance.ToLabel() +
                                                       (current.simulated ? " · piloto ideal" : ""), 13, UiTheme.TextDim,
                    TextAnchor.MiddleLeft, false);
                y += 20f;

                string compareText = compare != null ? "Comparar com #" + compare.number + " · " + Short(compare) : "Sem comparação";
                int cstep = Ui.Stepper(new Rect(inner.x, y, w, 30f), compareText, logs.Count > 1, 12);
                if (cstep != 0) CycleCompare(cstep);
                y += 38f;

                y = Row(inner.x, y, w, "Tempo", current.finished ? F(current.elapsedTime, 3) + " s" : (current.broken ? "quebrou" : "não completou"),
                    compare != null && compare.finished && current.finished ? Delta(current.elapsedTime - compare.elapsedTime, 3, " s") : null,
                    compare != null && current.elapsedTime <= compare.elapsedTime);
                y = Row(inner.x, y, w, "60 pés", current.time60ft > 0f ? F(current.time60ft, 3) + " s" : "—",
                    compare != null && compare.time60ft > 0f && current.time60ft > 0f ? Delta(current.time60ft - compare.time60ft, 3, " s") : null,
                    compare != null && current.time60ft <= compare.time60ft);
                if (current.distance != RaceDistance.M201)
                    y = Row(inner.x, y, w, "201 m", current.time201 > 0f ? F(current.time201, 3) + " s" : "—", null, true);
                y = Row(inner.x, y, w, "Final", current.finished ? F(current.trapSpeedKmh, 1) + " km/h" : "—", null, true);
                y = Row(inner.x, y, w, "Largada", F(current.launchRpm, 0) + " rpm" + (current.launchedOnTwoStep ? " no 2-step" : ""),
                    null, true);
                y += 6f;

                // Leituras: tocar leva o cursor até o ponto.
                if (findings != null)
                {
                    for (int i = 0; i < findings.Count && i < (UiScale.Large ? 3 : 4); i++)
                    {
                        LogFinding finding = findings[i];
                        Color color = finding.level == LogFindingLevel.Problem ? UiTheme.Red
                            : finding.level == LogFindingLevel.Attention ? UiTheme.Orange : UiTheme.Green;
                        float height = Mathf.Min(52f, Ui.TextHeight(finding.text, 13, w - 14f, false) + 6f);
                        var box = new Rect(inner.x, y, w, height);
                        if (Ui.Hover(box)) Ui.Box(box, UiTheme.PanelLight);
                        Ui.Box(new Rect(box.x, box.y, 3f, box.height), color);
                        Ui.Label(new Rect(box.x + 9f, box.y, w - 12f, height), finding.text, 13, color, TextAnchor.MiddleLeft, false);
                        if (finding.time > 0f && Ui.Clicked(box)) FocusOn(finding.time);
                        y += height + 3f;
                    }
                }

                y += 4f;
                DrawCursorValues(new Rect(inner.x, y, w, inner.yMax - 52f - y));
            }

            if (Ui.Button(new Rect(inner.x, inner.yMax - 44f, w, 44f), UiScale.Large ? "SIMULAR PUXADA" : "SIMULAR PUXADA COM O MAPA ATUAL", ButtonKind.Primary, true, 14, icon: UiIcon.Chart))
                Simulate();
        }

        private void DrawCursorValues(Rect rect)
        {
            if (rect.height < 40f) return;
            RunLogSample sample = current.SampleAt(cursorTime);
            Ui.Label(new Rect(rect.x, rect.y, rect.width, 18f),
                "NO CURSOR · " + F(cursorTime, 2) + " s · " + F(sample.distanceM, 0) + " m · " + sample.gear + "ª", 13, UiTheme.Yellow);
            float y = rect.y + 22f;
            float columnWidth = (rect.width - 12f) * 0.5f;
            int rows = Mathf.Min(6, Mathf.FloorToInt((rect.yMax - y) / 18f));
            LogChannel[] order =
            {
                LogChannel.Rpm, LogChannel.Boost, LogChannel.Lambda, LogChannel.Timing, LogChannel.Knock, LogChannel.Injector,
                LogChannel.Speed, LogChannel.Slip, LogChannel.Torque, LogChannel.Accel, LogChannel.TireTemp, LogChannel.Gear
            };
            for (int i = 0; i < rows * 2 && i < order.Length; i++)
            {
                LogChannel channel = order[i];
                ChannelInfo info = Channels[(int)channel];
                float x = rect.x + (i / rows) * (columnWidth + 6f);
                float rowY = y + (i % rows) * 18f;
                Ui.Label(new Rect(x, rowY, columnWidth * 0.55f, 18f), info.name, 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                Ui.Label(new Rect(x + columnWidth * 0.45f, rowY, columnWidth * 0.55f - 4f, 18f), Value(channel, RunLog.Value(sample, channel)),
                    13, ToColor(info.color), TextAnchor.MiddleRight);
            }
        }

        private float Row(float x, float y, float w, string label, string value, string delta, bool deltaGood)
        {
            Ui.Label(new Rect(x, y, w * 0.4f, 22f), label, 14, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            Ui.Label(new Rect(x + w * 0.25f, y, w * 0.5f, 22f), value, 15, UiTheme.Text, TextAnchor.MiddleRight);
            if (delta != null)
                Ui.Label(new Rect(x + w * 0.75f, y, w * 0.25f, 22f), delta, 12, deltaGood ? UiTheme.Green : UiTheme.Red,
                    TextAnchor.MiddleRight, false);
            return y + 22f;
        }

        private void CycleCompare(int step)
        {
            // Ordem: sem comparação, depois as outras gravações (menos a atual).
            var options = new List<RunLog> { null };
            foreach (RunLog log in logs)
                if (log != current) options.Add(log);
            int index = options.IndexOf(compare);
            index = (index + step + options.Count) % options.Count;
            compare = options[index];
            dirty = true;
        }

        private void FocusOn(float time)
        {
            cursorTime = time;
            if (time < viewFrom || time > viewTo)
            {
                zoom = 0;
                dirty = true;
            }
        }

        // =====================================================================
        //  ESCALAS E CONTAS
        // =====================================================================

        private void ViewRange(out float from, out float to)
        {
            if (zoom == 1)
            {
                from = LaunchViewFrom;
                to = LaunchViewTo;
                return;
            }

            from = current.StartTime;
            to = current.EndTime;
            if (compare != null)
            {
                from = Mathf.Min(from, compare.StartTime);
                to = Mathf.Max(to, compare.EndTime);
            }

            from = Mathf.Floor(from * 2f) / 2f;
            to = Mathf.Max(from + 1f, Mathf.Ceil(to * 2f) / 2f);
        }

        private float TimeTick()
        {
            float span = viewTo - viewFrom;
            if (span <= 5f) return 0.5f;
            if (span <= 12f) return 1f;
            return 2f;
        }

        private void Scale(LogChannel channel, out float min, out float max)
        {
            float lo, hi;
            current.Range(channel, float.MinValue, float.MaxValue, out lo, out hi);
            if (compare != null)
            {
                float clo, chi;
                compare.Range(channel, float.MinValue, float.MaxValue, out clo, out chi);
                lo = Mathf.Min(lo, clo);
                hi = Mathf.Max(hi, chi);
            }

            switch (channel)
            {
                case LogChannel.Rpm:
                    min = 0f;
                    max = Mathf.Ceil(Mathf.Max(hi, current.revLimitRpm) / 1000f + 0.3f) * 1000f;
                    break;
                case LogChannel.Lambda:
                    min = Mathf.Min(0.6f, Mathf.Floor(lo * 10f) / 10f);
                    max = Mathf.Max(1.1f, Mathf.Ceil(hi * 10f) / 10f);
                    break;
                case LogChannel.Knock:
                    float k = Mathf.Max(5f, Mathf.Ceil(Mathf.Max(Mathf.Abs(lo), Mathf.Abs(hi)) / 5f) * 5f);
                    min = -k;
                    max = k;
                    break;
                case LogChannel.Injector:
                    min = 0f;
                    max = Mathf.Max(100f, Mathf.Ceil(hi / 20f) * 20f);
                    break;
                case LogChannel.Gear:
                    min = 0f;
                    max = Mathf.Max(current.gearCount, hi) + 1f;
                    break;
                case LogChannel.TireTemp:
                    min = 0f;
                    max = 100f;
                    break;
                case LogChannel.Timing:
                    min = Mathf.Floor(Mathf.Min(0f, lo) / 5f) * 5f;
                    max = Mathf.Ceil(Mathf.Max(10f, hi) / 5f) * 5f;
                    break;
                case LogChannel.Boost:
                    min = Mathf.Min(0f, Mathf.Floor(lo * 2f) / 2f);
                    max = Mathf.Max(1f, Mathf.Ceil(hi * 2f) / 2f);
                    break;
                case LogChannel.Accel:
                    min = Mathf.Min(0f, Mathf.Floor(lo * 2f) / 2f);
                    max = Mathf.Max(1f, Mathf.Ceil(hi * 2f) / 2f);
                    break;
                default:
                    min = Mathf.Min(0f, lo);
                    float unit = hi > 200f ? 50f : (hi > 40f ? 10f : 5f);
                    max = Mathf.Max(unit, Mathf.Ceil(hi / unit) * unit);
                    break;
            }

            if (max <= min) max = min + 1f;
        }

        private float X(Rect rect, float time)
        {
            return rect.x + rect.width * Mathf.InverseLerp(viewFrom, viewTo, time);
        }

        private float TimeAt(Rect rect, float x)
        {
            return Mathf.Lerp(viewFrom, viewTo, Mathf.Clamp01((x - rect.x) / Mathf.Max(1f, rect.width)));
        }

        private int PixelX(int width, float time)
        {
            return Mathf.Clamp(Mathf.RoundToInt((width - 1) * Mathf.InverseLerp(viewFrom, viewTo, time)), 0, width - 1);
        }

        private static string Short(RunLog log)
        {
            if (log.simulated) return "Simulação";
            return log.finished ? log.source + " · " + F(log.elapsedTime, 3) + " s" : log.source;
        }

        private static string Value(LogChannel channel, float value, bool withUnit = true)
        {
            ChannelInfo info = Channels[(int)channel];
            string text = channel == LogChannel.Gear ? Mathf.RoundToInt(value) + "ª" : F(value, info.decimals);
            if (channel == LogChannel.Knock && value > 0.05f) text = "+" + text;
            return withUnit && !string.IsNullOrEmpty(info.unit) && channel != LogChannel.Gear ? text + " " + info.unit : text;
        }

        private static string Delta(float value, int decimals, string unit)
        {
            return (value > 0f ? "+" : value < 0f ? "−" : "") + F(Mathf.Abs(value), decimals) + unit;
        }

        private static string F(float value, int decimals)
        {
            string format = decimals <= 0 ? "0" : (decimals == 1 ? "0.0" : (decimals == 2 ? "0.00" : "0.000"));
            string text = value.ToString(format, CultureInfo.InvariantCulture).Replace('.', ',');
            return text.StartsWith("-") ? "−" + text.Substring(1) : text;
        }

        private static Color ToColor(Color32 color)
        {
            return color;
        }
    }
}
