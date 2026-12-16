using System;
using System.Collections.Generic;
using RachaBrasil.Audio;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Cores dos menus.</summary>
    public static class UiTheme
    {
        public static readonly Color Background = new Color(0.066f, 0.074f, 0.098f, 1f);
        public static readonly Color Panel = new Color(0.118f, 0.133f, 0.173f, 1f);
        public static readonly Color PanelLight = new Color(0.165f, 0.184f, 0.235f, 1f);
        public static readonly Color PanelDark = new Color(0.086f, 0.098f, 0.129f, 1f);
        public static readonly Color Line = new Color(1f, 1f, 1f, 0.10f);
        public static readonly Color Text = new Color(0.95f, 0.96f, 0.98f, 1f);
        public static readonly Color TextDim = new Color(0.68f, 0.71f, 0.78f, 1f);
        public static readonly Color TextFaint = new Color(0.46f, 0.49f, 0.56f, 1f);
        public static readonly Color Yellow = new Color(1f, 0.80f, 0.16f, 1f);
        public static readonly Color Green = new Color(0.25f, 0.82f, 0.42f, 1f);
        public static readonly Color Red = new Color(1f, 0.36f, 0.31f, 1f);
        public static readonly Color Blue = new Color(0.33f, 0.72f, 1f, 1f);
        public static readonly Color Orange = new Color(1f, 0.58f, 0.18f, 1f);
        public static readonly Color Dark = new Color(0.07f, 0.07f, 0.09f, 1f);

        /// <summary>Verde, amarelo ou vermelho conforme o valor (1 = bom).</summary>
        public static Color Health(float value01)
        {
            if (value01 >= 0.6f) return Green;
            return value01 >= 0.3f ? Yellow : Red;
        }

        public static Color WithAlpha(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }
    }

    /// <summary>
    /// Fonte dos menus e do HUD: Liberation Sans (mesmas medidas da Arial; licença SIL OFL, ver
    /// <c>Resources/Fonts/OFL.txt</c>). A fonte padrão do Unity, no build WebGL, não tem "—", "−" e
    /// outros sinais fora do Latin-1 e não há fonte do sistema para cair: eles saíam em branco.
    /// </summary>
    public static class UiFonts
    {
        private static Font regular;
        private static Font bold;
        private static bool loaded;

        public static Font Regular
        {
            get { Load(); return regular; }
        }

        public static Font Bold
        {
            get { Load(); return bold; }
        }

        /// <summary>Põe a fonte no estilo. Com a variante negrito própria, o Unity não precisa engrossar a regular.</summary>
        public static void Apply(GUIStyle style, bool isBold)
        {
            Font font = isBold ? Bold : Regular;
            if (font == null)
            {
                style.fontStyle = isBold ? FontStyle.Bold : FontStyle.Normal;
                return;
            }

            style.font = font;
            style.fontStyle = FontStyle.Normal;
        }

        private static void Load()
        {
            if (loaded) return;
            loaded = true;
            regular = Resources.Load<Font>("Fonts/LiberationSans-Regular");
            bold = Resources.Load<Font>("Fonts/LiberationSans-Bold");
            if (regular == null || bold == null)
                Debug.LogWarning("[Ui] Fonte Liberation Sans não encontrada em Resources/Fonts; usando a padrão.");
        }
    }

    public enum ButtonKind
    {
        Normal = 0,
        /// <summary>A ação principal da tela (amarelo).</summary>
        Primary = 1,
        Danger = 2,
        Success = 3,
        /// <summary>Discreto, só contorno.</summary>
        Quiet = 4,
        /// <summary>Item escolhido numa lista ou aba.</summary>
        Selected = 5
    }

    /// <summary>
    /// Caixa de ferramentas dos menus, em modo imediato: cada tela chama <c>Button</c>, <c>Slider</c>,
    /// <c>Label</c>... dentro do seu <c>Draw</c> e recebe a resposta na hora. O desenho usa o IMGUI
    /// só como "pincel" (retângulos, texturas e texto, no evento Repaint); os cliques vêm do
    /// <see cref="UiPointer"/>, então funciona igual com mouse, toque e com os dois sistemas de
    /// entrada do Unity.
    ///
    /// Tudo é medido numa tela virtual de 720 de altura; a largura acompanha a proporção do aparelho
    /// (1280 em 16:9, mais em celulares compridos, menos em tablets).
    /// </summary>
    public sealed class Ui
    {
        /// <summary>Altura da tela virtual: 720 no computador, menos no celular (ver <see cref="UiScale"/>).</summary>
        public static float VirtualHeight
        {
            get { return UiScale.Height; }
        }

        private const float DragThreshold = 10f;
        private const float RepeatDelay = 0.38f;
        private const float RepeatInterval = 0.07f;

        private struct Scope
        {
            public Vector2 origin;
            public Rect clip;
            public Rect view;
            public float scroll;
            public float maxScroll;
        }

        private readonly List<Scope> scopes = new List<Scope>();
        private readonly GUIContent content = new GUIContent();
        private GUIStyle boldStyle;
        private GUIStyle regularStyle;
        private Texture2D pixel;
        private Matrix4x4 savedMatrix;
        private float scale = 1f;

        private Vector2 origin;
        private Rect clip;

        private Vector2 pointerPos;
        private Vector2 pressPos;
        private Vector2 delta;
        private bool available;
        private bool held;
        private bool pressed;
        private bool released;
        private bool dragged;
        private bool sliderGrab;
        private float wheel;
        private float repeatAt;
        private int lastFrame = -1;

        /// <summary>Largura da tela virtual neste quadro.</summary>
        public float Width { get; private set; }

        public float Height
        {
            get { return VirtualHeight; }
        }

        /// <summary>Área segura (sem entalhe/cantos arredondados), em coordenadas virtuais.</summary>
        public Rect Safe { get; private set; }

        /// <summary>Falso = só desenha (tela por baixo de um diálogo).</summary>
        public bool Enabled { get; set; }

        /// <summary>Quem toca os sons dos controles (clique, confirmar, chave...). Pode ficar nulo.</summary>
        public Action<Sfx> Sound { get; set; }

        /// <summary>Som do próximo botão clicado, no lugar do normal (ex.: o "voltar"). Vale até ser anulado.</summary>
        public Sfx? ClickSound { get; set; }

        public float Now
        {
            get { return Time.unscaledTime; }
        }

        public Ui()
        {
            Width = 1280f;
            Safe = new Rect(0f, 0f, 1280f, VirtualHeight);
            Enabled = true;
        }

        // =====================================================================
        //  QUADRO
        // =====================================================================

        /// <summary>Chame no começo do OnGUI (evento Repaint). Sempre feche com <see cref="End"/>.</summary>
        public void Begin(UiPointer source)
        {
            EnsureStyles();
            scale = Mathf.Max(0.01f, Screen.height / VirtualHeight);
            Width = Screen.width / scale;

            Rect safe = Screen.safeArea;
            if (safe.width < 1f || safe.height < 1f) safe = new Rect(0f, 0f, Screen.width, Screen.height);
            Safe = new Rect(safe.x / scale, (Screen.height - safe.yMax) / scale, safe.width / scale, safe.height / scale);

            savedMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

            scopes.Clear();
            origin = Vector2.zero;
            clip = new Rect(0f, 0f, Width, VirtualHeight);
            Enabled = true;

            // Se o Unity repintar duas vezes no mesmo quadro, o clique só vale na primeira.
            bool fresh = Time.frameCount != lastFrame;
            lastFrame = Time.frameCount;

            if (source == null)
            {
                available = held = pressed = released = false;
                wheel = 0f;
                delta = Vector2.zero;
                return;
            }

            Vector2 previous = pointerPos;
            available = source.Available;
            if (available)
                pointerPos = new Vector2(source.Position.x / scale, (Screen.height - source.Position.y) / scale);

            held = source.Held;
            pressed = fresh && source.Pressed;
            released = fresh && source.Released;
            wheel = fresh ? source.Scroll : 0f;
            delta = fresh ? pointerPos - previous : Vector2.zero;

            if (pressed)
            {
                pressPos = pointerPos;
                dragged = false;
                sliderGrab = false;
                delta = Vector2.zero;
                repeatAt = Now + RepeatDelay;
            }
            else if (!held && !released)
            {
                dragged = false;
                sliderGrab = false;
            }
        }

        public void End()
        {
            while (scopes.Count > 0) EndScroll();
            GUI.matrix = savedMatrix;
        }

        /// <summary>Gasta o clique deste quadro (o que estiver desenhado depois não o recebe).</summary>
        public void ConsumeClick()
        {
            released = false;
            pressed = false;
        }

        // =====================================================================
        //  PONTEIRO
        // =====================================================================

        /// <summary>Canto da área atual (muda dentro de uma rolagem): soma para levar um retângulo local à tela.</summary>
        public Vector2 Origin { get { return origin; } }

        public bool Hover(Rect rect)
        {
            return Enabled && available && clip.Contains(pointerPos) && rect.Contains(pointerPos - origin);
        }

        /// <summary>O ponteiro está apertado e começou dentro do retângulo.</summary>
        public bool Pressing(Rect rect)
        {
            return Enabled && held && !dragged && clip.Contains(pressPos) && rect.Contains(pressPos - origin) && Hover(rect);
        }

        /// <summary>
        /// O ponteiro está apertado e o aperto começou dentro do retângulo (para arrastar um cursor).
        /// <paramref name="position"/> é onde o ponteiro está agora, nas coordenadas do retângulo.
        /// </summary>
        public bool Holding(Rect rect, out Vector2 position)
        {
            position = pointerPos - origin;
            return Enabled && available && held && clip.Contains(pressPos) && rect.Contains(pressPos - origin);
        }

        /// <summary>Clique completo (apertou e soltou dentro, sem arrastar). Gasta o clique.</summary>
        public bool Clicked(Rect rect)
        {
            if (!Enabled || !released || dragged) return false;
            if (!clip.Contains(pressPos) || !rect.Contains(pressPos - origin)) return false;
            if (!clip.Contains(pointerPos) || !rect.Contains(pointerPos - origin)) return false;
            ConsumeClick();
            return true;
        }

        /// <summary>O ponteiro foi solto fora do retângulo neste quadro (para fechar um painel ao clicar fora).</summary>
        public bool ClickedOutside(Rect rect)
        {
            return Enabled && released && !dragged && !rect.Contains(pressPos - origin);
        }

        // =====================================================================
        //  DESENHO
        // =====================================================================

        public void Box(Rect rect, Color color)
        {
            if (rect.width <= 0f || rect.height <= 0f || color.a <= 0f) return;
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, pixel);
            GUI.color = previous;
        }

        public void Outline(Rect rect, Color color, float thickness = 2f)
        {
            Box(new Rect(rect.x, rect.y, rect.width, thickness), color);
            Box(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), color);
            Box(new Rect(rect.x, rect.y + thickness, thickness, rect.height - thickness * 2f), color);
            Box(new Rect(rect.xMax - thickness, rect.y + thickness, thickness, rect.height - thickness * 2f), color);
        }

        /// <summary>Fundo padrão de um bloco da tela.</summary>
        public void Panel(Rect rect)
        {
            Box(rect, UiTheme.Panel);
            Box(new Rect(rect.x, rect.y, rect.width, 2f), UiTheme.Line);
        }

        /// <summary>Bloco com faixa de título. Devolve a área de dentro.</summary>
        public Rect Panel(Rect rect, string title)
        {
            Panel(rect);
            Box(new Rect(rect.x, rect.y, rect.width, 34f), UiTheme.PanelDark);
            Box(new Rect(rect.x, rect.y, 4f, 34f), UiTheme.Yellow);
            Label(new Rect(rect.x + 14f, rect.y, rect.width - 20f, 34f), title, 15, UiTheme.Yellow);
            return new Rect(rect.x + 12f, rect.y + 44f, rect.width - 24f, rect.height - 54f);
        }

        public void Label(Rect rect, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft,
            bool bold = true)
        {
            if (string.IsNullOrEmpty(text)) return;
            GUIStyle style = bold ? boldStyle : regularStyle;
            style.fontSize = size;
            style.alignment = anchor;
            Color previous = GUI.color;
            GUI.color = color;
            GUI.Label(rect, text, style);
            GUI.color = previous;
        }

        /// <summary>Texto com sombra, para ficar legível por cima da pista.</summary>
        public void Shadowed(Rect rect, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft)
        {
            Label(new Rect(rect.x + 1.5f, rect.y + 1.5f, rect.width, rect.height), text, size,
                new Color(0f, 0f, 0f, color.a * 0.85f), anchor);
            Label(rect, text, size, color, anchor);
        }

        /// <summary>Altura que o texto ocupa quebrando as linhas nessa largura.</summary>
        public float TextHeight(string text, int size, float width, bool bold = true)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            EnsureStyles();
            GUIStyle style = bold ? boldStyle : regularStyle;
            style.fontSize = size;
            content.text = text;
            return style.CalcHeight(content, width);
        }

        /// <summary>Largura do texto numa linha só.</summary>
        public float TextWidth(string text, int size, bool bold = true)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            EnsureStyles();
            GUIStyle style = bold ? boldStyle : regularStyle;
            style.fontSize = size;
            content.text = text;
            return style.CalcSize(content).x;
        }

        /// <summary>Escreve um parágrafo a partir de <paramref name="y"/> e avança o <paramref name="y"/>.</summary>
        public void Paragraph(float x, ref float y, float width, string text, int size, Color color, bool bold = false)
        {
            if (string.IsNullOrEmpty(text)) return;
            float height = TextHeight(text, size, width, bold);
            Label(new Rect(x, y, width, height), text, size, color, TextAnchor.UpperLeft, bold);
            y += height + 4f;
        }

        public void Image(Rect rect, Texture texture)
        {
            if (texture == null) return;
            GUI.DrawTexture(rect, texture);
        }

        public void Image(Rect rect, Texture texture, Color tint)
        {
            if (texture == null) return;
            Color previous = GUI.color;
            GUI.color = tint;
            GUI.DrawTexture(rect, texture);
            GUI.color = previous;
        }

        /// <summary>Desenha um sprite esticado no retângulo (respeita o recorte dele na textura).</summary>
        public void Sprite(Rect rect, Sprite sprite)
        {
            if (sprite == null || sprite.texture == null) return;
            Texture2D texture = sprite.texture;
            Rect source = sprite.textureRect;
            var uv = new Rect(source.x / texture.width, source.y / texture.height,
                source.width / texture.width, source.height / texture.height);
            GUI.DrawTextureWithTexCoords(rect, texture, uv);
        }

        /// <summary>Barra de progresso/condição.</summary>
        public void Bar(Rect rect, float value01, Color fill)
        {
            Box(rect, UiTheme.PanelDark);
            Box(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(value01), rect.height), fill);
        }

        // =====================================================================
        //  CONTROLES
        // =====================================================================

        public bool Button(Rect rect, string text, ButtonKind kind = ButtonKind.Normal, bool enabled = true, int fontSize = 17,
            UiIcon icon = UiIcon.None)
        {
            bool hover = enabled && Hover(rect);
            bool down = enabled && Pressing(rect);
            DrawButton(rect, text, kind, enabled, hover, down, fontSize, icon);
            if (!enabled || !Clicked(rect)) return false;
            Emit(ClickSound ?? (kind == ButtonKind.Primary || kind == ButtonKind.Success ? Sfx.UiConfirm : Sfx.UiClick));
            return true;
        }

        private void Emit(Sfx sound)
        {
            if (Sound != null) Sound(sound);
        }

        /// <summary>Botão que repete enquanto fica apertado (os − e + dos acertos).</summary>
        public bool RepeatButton(Rect rect, string text, bool enabled = true)
        {
            bool hover = enabled && Hover(rect);
            bool down = enabled && Pressing(rect);
            DrawButton(rect, text, ButtonKind.Normal, enabled, hover, down, 20);
            if (!enabled || !hover) return false;
            if (!pressed && !(down && Now >= repeatAt)) return false;
            if (!pressed) repeatAt = Now + RepeatInterval;
            Emit(Sfx.UiClick);
            return true;
        }

        /// <summary>Desenha um ícone (ver <see cref="UiIcons"/>) pintado com a cor dada.</summary>
        public void Icon(Rect rect, UiIcon icon, Color color)
        {
            Image(rect, UiIcons.Get(icon), color);
        }

        /// <summary>Cor do texto de um botão desse tipo (para quem desenha o conteúdo por conta própria).</summary>
        public static Color ButtonTextColor(ButtonKind kind)
        {
            return kind == ButtonKind.Primary ? UiTheme.Dark : UiTheme.Text;
        }

        private void DrawButton(Rect rect, string text, ButtonKind kind, bool enabled, bool hover, bool down, int fontSize,
            UiIcon icon = UiIcon.None)
        {
            Color back;
            Color fore = UiTheme.Text;
            switch (kind)
            {
                case ButtonKind.Primary:
                    back = UiTheme.Yellow;
                    fore = UiTheme.Dark;
                    break;
                case ButtonKind.Danger:
                    back = new Color(0.62f, 0.17f, 0.15f, 1f);
                    break;
                case ButtonKind.Success:
                    back = new Color(0.13f, 0.50f, 0.26f, 1f);
                    break;
                case ButtonKind.Quiet:
                    back = new Color(1f, 1f, 1f, 0.05f);
                    break;
                case ButtonKind.Selected:
                    back = new Color(0.20f, 0.36f, 0.56f, 1f);
                    break;
                default:
                    back = UiTheme.PanelLight;
                    break;
            }

            if (!enabled)
            {
                back = new Color(back.r * 0.45f + 0.06f, back.g * 0.45f + 0.06f, back.b * 0.45f + 0.07f, kind == ButtonKind.Quiet ? 0.04f : 1f);
                fore = kind == ButtonKind.Primary ? new Color(0.25f, 0.22f, 0.12f, 1f) : UiTheme.TextFaint;
            }
            else if (down)
            {
                back = new Color(back.r * 0.75f, back.g * 0.75f, back.b * 0.75f, Mathf.Max(back.a, 0.2f));
            }
            else if (hover)
            {
                back = new Color(Mathf.Min(1f, back.r * 1.18f + 0.03f), Mathf.Min(1f, back.g * 1.18f + 0.03f),
                    Mathf.Min(1f, back.b * 1.18f + 0.03f), Mathf.Max(back.a, 0.14f));
            }

            Box(rect, back);
            if (kind == ButtonKind.Quiet) Outline(rect, UiTheme.Line, 1f);
            else if (kind == ButtonKind.Selected) Box(new Rect(rect.x, rect.yMax - 3f, rect.width, 3f), UiTheme.Blue);
            else Box(new Rect(rect.x, rect.yMax - 3f, rect.width, 3f), new Color(0f, 0f, 0f, 0.22f));

            float push = down ? 1f : 0f;
            if (icon == UiIcon.None)
            {
                Label(new Rect(rect.x + 4f, rect.y + push, rect.width - 8f, rect.height - 2f), text, fontSize, fore, TextAnchor.MiddleCenter);
                return;
            }

            // Ícone à esquerda do texto, os dois centrados juntos; sem texto (ou sem espaço), só o ícone.
            float size = Mathf.Min(rect.height - 12f, Mathf.Max(18f, fontSize * 1.45f));
            float textWidth = string.IsNullOrEmpty(text) ? 0f : TextWidth(text, fontSize);
            const float gap = 8f;
            if (textWidth <= 0f || size + gap + textWidth > rect.width - 8f)
            {
                if (textWidth > 0f && textWidth <= rect.width - 8f)
                {
                    Label(new Rect(rect.x + 4f, rect.y + push, rect.width - 8f, rect.height - 2f), text, fontSize, fore, TextAnchor.MiddleCenter);
                    return;
                }

                Icon(new Rect(rect.x + (rect.width - size) * 0.5f, rect.y + (rect.height - 2f - size) * 0.5f + push, size, size), icon, fore);
                return;
            }

            float x = rect.x + (rect.width - (size + gap + textWidth)) * 0.5f;
            Icon(new Rect(x, rect.y + (rect.height - 2f - size) * 0.5f + push, size, size), icon, fore);
            Label(new Rect(x + size + gap, rect.y + push, textWidth + 4f, rect.height - 2f), text, fontSize, fore, TextAnchor.MiddleLeft);
        }

        /// <summary>Linha com rótulo à esquerda e chave liga/desliga à direita. Devolve o novo valor.</summary>
        public bool Toggle(Rect rect, string label, bool value, bool enabled = true)
        {
            bool hover = enabled && Hover(rect);
            Box(rect, hover ? UiTheme.PanelLight : UiTheme.Panel);
            Label(new Rect(rect.x + 14f, rect.y, rect.width - 110f, rect.height), label, 16, enabled ? UiTheme.Text : UiTheme.TextFaint);

            var track = new Rect(rect.xMax - 84f, rect.y + rect.height * 0.5f - 13f, 70f, 26f);
            Box(track, value ? new Color(0.13f, 0.50f, 0.26f, 1f) : UiTheme.PanelDark);
            Box(new Rect(value ? track.xMax - 30f : track.x + 2f, track.y + 2f, 28f, 22f), enabled ? UiTheme.Text : UiTheme.TextFaint);
            Label(new Rect(value ? track.x : track.x + 30f, track.y, 40f, 26f), value ? "SIM" : "NÃO", 11,
                value ? UiTheme.Text : UiTheme.TextDim, TextAnchor.MiddleCenter);

            if (!enabled || !Clicked(rect)) return value;
            Emit(Sfx.UiToggle);
            return !value;
        }

        /// <summary>
        /// Seletor "&lt; valor &gt;". Devolve −1, 0 ou +1 conforme a seta clicada.
        /// </summary>
        public int Stepper(Rect rect, string valueText, bool enabled = true, int fontSize = 16)
        {
            float arrow = Mathf.Min(44f, rect.height + 6f);
            int step = 0;
            if (Button(new Rect(rect.x, rect.y, arrow, rect.height), "<", ButtonKind.Normal, enabled, 20)) step = -1;
            if (Button(new Rect(rect.xMax - arrow, rect.y, arrow, rect.height), ">", ButtonKind.Normal, enabled, 20)) step = 1;
            var middle = new Rect(rect.x + arrow + 2f, rect.y, rect.width - arrow * 2f - 4f, rect.height);
            Box(middle, UiTheme.PanelDark);
            Label(middle, valueText, fontSize, enabled ? UiTheme.Text : UiTheme.TextFaint, TextAnchor.MiddleCenter);
            return step;
        }

        /// <summary>Controle deslizante horizontal. Devolve o valor (já arredondado para o passo).</summary>
        public float Slider(Rect rect, float value, float min, float max, float step, bool enabled = true)
        {
            const float knob = 22f;
            var hit = new Rect(rect.x - 6f, rect.y - 8f, rect.width + 12f, rect.height + 16f);
            float range = Mathf.Max(0.0001f, max - min);

            bool grabbing = enabled && Enabled && held && clip.Contains(pressPos) && hit.Contains(pressPos - origin) && !dragged;
            if (grabbing)
            {
                sliderGrab = true;
                float local = pointerPos.x - origin.x - rect.x - knob * 0.5f;
                float t = Mathf.Clamp01(local / Mathf.Max(1f, rect.width - knob));
                value = min + range * t;
                if (step > 0f) value = min + Mathf.Round((value - min) / step) * step;
                value = Mathf.Clamp(value, min, max);
            }

            float position = Mathf.Clamp01((value - min) / range);
            var track = new Rect(rect.x, rect.y + rect.height * 0.5f - 4f, rect.width, 8f);
            Box(track, UiTheme.PanelDark);
            Box(new Rect(track.x, track.y, track.width * position, track.height),
                enabled ? UiTheme.WithAlpha(UiTheme.Yellow, 0.75f) : UiTheme.TextFaint);
            var knobRect = new Rect(rect.x + (rect.width - knob) * position, rect.y, knob, rect.height);
            Box(knobRect, enabled ? (grabbing ? UiTheme.Yellow : UiTheme.Text) : UiTheme.TextFaint);
            return value;
        }

        /// <summary>Fileira de abas. Devolve o índice escolhido.</summary>
        public int Tabs(Rect rect, string[] labels, int selected, float gap = 6f, UiIcon[] icons = null)
        {
            float width = (rect.width - gap * (labels.Length - 1)) / labels.Length;
            for (int i = 0; i < labels.Length; i++)
            {
                var tab = new Rect(rect.x + i * (width + gap), rect.y, width, rect.height);
                if (Button(tab, labels[i], i == selected ? ButtonKind.Selected : ButtonKind.Normal, true, 15,
                        icons != null && i < icons.Length ? icons[i] : UiIcon.None)) selected = i;
            }

            return selected;
        }

        // =====================================================================
        //  ÁREA COM ROLAGEM
        // =====================================================================

        /// <summary>
        /// Abre uma área com rolagem vertical (rodinha do mouse ou arrastando com o dedo). Dentro dela
        /// as coordenadas começam em (0, 0) no canto da área. Feche com <see cref="EndScroll"/>.
        /// </summary>
        public void BeginScroll(Rect view, ref float scroll, float contentHeight)
        {
            float max = Mathf.Max(0f, contentHeight - view.height);
            var globalView = new Rect(origin.x + view.x, origin.y + view.y, view.width, view.height);
            Rect visible = Intersect(clip, globalView);

            if (Enabled && max > 0f)
            {
                if (available && visible.Contains(pointerPos) && wheel != 0f) scroll -= wheel * 54f;

                if (held && !sliderGrab && visible.Contains(pressPos))
                {
                    if (!dragged && Mathf.Abs(pointerPos.y - pressPos.y) > DragThreshold) dragged = true;
                    if (dragged) scroll -= delta.y;
                }
            }

            scroll = Mathf.Clamp(scroll, 0f, max);

            scopes.Add(new Scope { origin = origin, clip = clip, view = view, scroll = scroll, maxScroll = max });
            GUI.BeginGroup(view);
            GUI.BeginGroup(new Rect(0f, -scroll, view.width, Mathf.Max(contentHeight, view.height)));
            origin = new Vector2(globalView.x, globalView.y - scroll);
            clip = visible;
        }

        public void EndScroll()
        {
            if (scopes.Count == 0) return;
            Scope scope = scopes[scopes.Count - 1];
            scopes.RemoveAt(scopes.Count - 1);
            GUI.EndGroup();
            GUI.EndGroup();
            origin = scope.origin;
            clip = scope.clip;

            if (scope.maxScroll > 0f)
            {
                Rect view = scope.view;
                float total = view.height + scope.maxScroll;
                float thumb = Mathf.Max(28f, view.height * view.height / total);
                float y = view.y + (view.height - thumb) * (scope.scroll / scope.maxScroll);
                Box(new Rect(view.xMax - 5f, view.y, 5f, view.height), new Color(0f, 0f, 0f, 0.25f));
                Box(new Rect(view.xMax - 5f, y, 5f, thumb), new Color(1f, 1f, 1f, 0.35f));
            }
        }

        private static Rect Intersect(Rect a, Rect b)
        {
            float x0 = Mathf.Max(a.x, b.x);
            float y0 = Mathf.Max(a.y, b.y);
            float x1 = Mathf.Min(a.xMax, b.xMax);
            float y1 = Mathf.Min(a.yMax, b.yMax);
            return new Rect(x0, y0, Mathf.Max(0f, x1 - x0), Mathf.Max(0f, y1 - y0));
        }

        // =====================================================================
        //  RECURSOS
        // =====================================================================

        private void EnsureStyles()
        {
            if (pixel == null)
            {
                pixel = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                pixel.SetPixel(0, 0, Color.white);
                pixel.Apply();
                pixel.hideFlags = HideFlags.HideAndDontSave;
            }

            if (boldStyle == null)
            {
                boldStyle = new GUIStyle(GUI.skin.label);
                boldStyle.wordWrap = true;
                boldStyle.richText = false;
                boldStyle.clipping = TextClipping.Overflow;
                boldStyle.padding = new RectOffset(0, 0, 0, 0);
                boldStyle.margin = new RectOffset(0, 0, 0, 0);

                regularStyle = new GUIStyle(boldStyle);
                UiFonts.Apply(boldStyle, true);
                UiFonts.Apply(regularStyle, false);
            }
        }

        public void Dispose()
        {
            if (pixel != null) UnityEngine.Object.Destroy(pixel);
            pixel = null;
        }
    }
}
