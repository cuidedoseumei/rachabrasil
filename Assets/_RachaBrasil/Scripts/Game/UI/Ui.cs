using System;
using System.Collections.Generic;
using RachaBrasil.Audio;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Cores dos menus, no visual "Noite de racha": azul-noite, vidro escuro, ciano nos destaques
    /// e dourado na ação principal.
    /// </summary>
    public static class UiTheme
    {
        public static readonly Color Background = new Color(0.035f, 0.055f, 0.105f, 1f);
        public static readonly Color BackgroundDeep = new Color(0.022f, 0.035f, 0.07f, 1f);
        public static readonly Color Panel = new Color(0.085f, 0.125f, 0.215f, 1f);
        public static readonly Color PanelLight = new Color(0.145f, 0.215f, 0.355f, 1f);
        public static readonly Color PanelDark = new Color(0.04f, 0.062f, 0.118f, 1f);
        /// <summary>Contorno azulado dos vidros e filetes.</summary>
        public static readonly Color Line = new Color(0.43f, 0.71f, 1f, 0.20f);
        public static readonly Color Text = new Color(0.93f, 0.96f, 1f, 1f);
        public static readonly Color TextDim = new Color(0.64f, 0.71f, 0.83f, 1f);
        public static readonly Color TextFaint = new Color(0.40f, 0.46f, 0.58f, 1f);
        /// <summary>Dourado da ação principal e dos títulos.</summary>
        public static readonly Color Yellow = new Color(1f, 0.77f, 0.19f, 1f);
        public static readonly Color Green = new Color(0.30f, 0.86f, 0.52f, 1f);
        public static readonly Color Red = new Color(1f, 0.42f, 0.36f, 1f);
        /// <summary>Ciano dos destaques (seleção, shift light, pressão de turbo).</summary>
        public static readonly Color Blue = new Color(0.22f, 0.78f, 1f, 1f);
        public static readonly Color Orange = new Color(1f, 0.55f, 0.22f, 1f);
        public static readonly Color Dark = new Color(0.10f, 0.07f, 0f, 1f);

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
    /// Fontes dos menus e do HUD, da família Barlow (licença SIL OFL, ver <c>Resources/Fonts/OFL.txt</c>):
    /// Barlow Semi Condensed nos textos e Barlow Condensed inclinada nos títulos, botões e números
    /// grandes. A fonte padrão do Unity, no build WebGL, não tem "—", "−" e outros sinais fora do
    /// Latin-1 e não há fonte do sistema para cair: eles saíam em branco.
    ///
    /// A Barlow é mais estreita do que a fonte antiga (medidas de Arial), então o texto é desenhado um
    /// pouco maior do que o tamanho pedido e continua cabendo nos mesmos retângulos.
    /// </summary>
    public static class UiFonts
    {
        /// <summary>A partir deste tamanho o texto em negrito usa a fonte de título.</summary>
        public const int DisplayFromSize = 20;
        public const float TextScale = 1.08f;
        public const float DisplayScale = 1.16f;

        private static Font regular;
        private static Font bold;
        private static Font display;
        private static bool loaded;

        public static Font Regular
        {
            get { Load(); return regular; }
        }

        public static Font Bold
        {
            get { Load(); return bold; }
        }

        /// <summary>Condensada e inclinada: títulos, botões, marcha, velocidade, tempos.</summary>
        public static Font Display
        {
            get { Load(); return display; }
        }

        /// <summary>Põe a fonte no estilo. Com a variante negrito própria, o Unity não precisa engrossar a regular.</summary>
        public static void Apply(GUIStyle style, bool isBold)
        {
            Apply(style, isBold ? Bold : Regular, isBold);
        }

        public static void ApplyDisplay(GUIStyle style)
        {
            Apply(style, Display, true);
            if (Display == null) style.fontStyle = FontStyle.BoldAndItalic;
        }

        /// <summary>Tamanho real de desenho para um tamanho pedido.</summary>
        public static int Scaled(int size, bool isDisplay)
        {
            return Mathf.Max(1, Mathf.RoundToInt(size * (isDisplay ? DisplayScale : TextScale)));
        }

        private static void Apply(GUIStyle style, Font font, bool isBold)
        {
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
            regular = Resources.Load<Font>("Fonts/BarlowSemiCondensed-Medium");
            bold = Resources.Load<Font>("Fonts/BarlowSemiCondensed-SemiBold");
            display = Resources.Load<Font>("Fonts/BarlowCondensed-BoldItalic");
            if (regular == null || bold == null || display == null)
                Debug.LogWarning("[Ui] Fonte Barlow não encontrada em Resources/Fonts; usando a padrão.");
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
        /// <summary>Arredondamento dos retângulos soltos (<see cref="Box"/>).</summary>
        private const float BoxRadius = 5f;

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
        private GUIStyle displayStyle;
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

        /// <summary>
        /// Retângulo de cor. Sai com os cantos levemente arredondados; faixas finas (filetes, tarjas)
        /// e faixas da largura da tela saem retas.
        /// </summary>
        public void Box(Rect rect, Color color)
        {
            if (rect.width <= 0f || rect.height <= 0f || color.a <= 0f) return;
            float small = Mathf.Min(rect.width, rect.height);
            if (small < 6f || rect.width >= Width - 2f) UiSkin.Flat(rect, color);
            else UiSkin.Fill(rect, color, Mathf.Min(BoxRadius, small * 0.5f));
        }

        /// <summary>Retângulo de cantos retos, qualquer que seja o tamanho.</summary>
        public void Flat(Rect rect, Color color)
        {
            UiSkin.Flat(rect, color);
        }

        public void Outline(Rect rect, Color color, float thickness = 2f)
        {
            float small = Mathf.Min(rect.width, rect.height);
            UiSkin.Stroke(rect, color, thickness, small < 12f ? 0f : Mathf.Min(BoxRadius, small * 0.5f));
        }

        /// <summary>Fundo padrão de um bloco da tela: vidro escuro com contorno azulado.</summary>
        public void Panel(Rect rect)
        {
            UiSkin.Glow(new Rect(rect.x, rect.y + 3f, rect.width, rect.height), new Color(0f, 0f, 0f, 0.35f), 12f);
            UiSkin.Gradient(rect, new Color(0.105f, 0.155f, 0.265f, 1f), new Color(0.055f, 0.085f, 0.155f, 1f), UiSkin.Radius);
            UiSkin.Stroke(rect, UiTheme.Line, 1f, UiSkin.Radius);
            UiSkin.Flat(new Rect(rect.x + UiSkin.Radius, rect.y + 1f, rect.width - UiSkin.Radius * 2f, 1f), new Color(1f, 1f, 1f, 0.08f));
        }

        /// <summary>Bloco com faixa de título. Devolve a área de dentro.</summary>
        public Rect Panel(Rect rect, string title)
        {
            Panel(rect);
            UiSkin.Fill(new Rect(rect.x + 12f, rect.y + 10f, 4f, 16f), UiTheme.Blue, 2f);
            Label(new Rect(rect.x + 24f, rect.y + 1f, rect.width - 34f, 34f), title, 16, UiTheme.Yellow, TextAnchor.MiddleLeft, true, true);
            UiSkin.Flat(new Rect(rect.x + 12f, rect.y + 35f, rect.width - 24f, 1f), UiTheme.Line);
            return new Rect(rect.x + 12f, rect.y + 44f, rect.width - 24f, rect.height - 54f);
        }

        /// <summary>
        /// Caixa de mensagem (diálogos e avisos por cima da tela): vidro mais claro, canto mais
        /// redondo, sombra e um halo azulado.
        /// </summary>
        public void Window(Rect rect)
        {
            const float radius = 16f;
            UiSkin.Glow(new Rect(rect.x, rect.y + 8f, rect.width, rect.height), new Color(0f, 0f, 0f, 0.7f), 22f);
            UiSkin.Glow(rect, UiTheme.WithAlpha(UiTheme.Blue, 0.22f), 16f);
            UiSkin.Gradient(rect, new Color(0.125f, 0.19f, 0.32f, 1f), new Color(0.05f, 0.078f, 0.145f, 1f), radius);
            UiSkin.Stroke(rect, UiTheme.WithAlpha(UiTheme.Blue, 0.38f), 1f, radius);
            UiSkin.Flat(new Rect(rect.x + radius, rect.y + 1f, rect.width - radius * 2f, 1f), new Color(1f, 1f, 1f, 0.14f));
        }

        /// <summary>
        /// Escreve um texto. Em negrito a partir de <see cref="UiFonts.DisplayFromSize"/> (ou com
        /// <paramref name="display"/>) usa a fonte de título, condensada e inclinada.
        /// </summary>
        public void Label(Rect rect, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft,
            bool bold = true, bool display = false)
        {
            if (string.IsNullOrEmpty(text)) return;
            GUIStyle style = StyleFor(size, bold, display);
            style.alignment = anchor;
            Color previous = GUI.color;
            GUI.color = color;
            long perf = PerfClock.Now();
            GUI.Label(rect, text, style);
            PerfClock.Add(PerfSection.Texto, perf);
            GUI.color = previous;
        }

        /// <summary>
        /// Texto que tem de caber numa linha só (nome de peça, de prova, de piloto): se passar da largura a
        /// letra diminui até 75% e, se ainda assim não couber, o fim vira reticências. Sem isso o texto
        /// quebrava em duas linhas e caía por cima da linha de baixo em janela estreita.
        /// </summary>
        public void LabelLine(Rect rect, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft,
            bool bold = true, bool display = false)
        {
            if (string.IsNullOrEmpty(text)) return;
            int min = Mathf.Max(9, Mathf.CeilToInt(size * 0.75f));
            while (size > min && TextWidth(text, size, bold, display) > rect.width) size--;
            if (TextWidth(text, size, bold, display) > rect.width)
            {
                int keep = text.Length - 1;
                while (keep > 1 && TextWidth(text.Substring(0, keep).TrimEnd() + "…", size, bold, display) > rect.width) keep--;
                text = text.Substring(0, keep).TrimEnd() + "…";
            }

            GUIStyle style = StyleFor(size, bold, display);
            bool wrap = style.wordWrap;
            style.wordWrap = false;
            Label(rect, text, size, color, anchor, bold, display);
            style.wordWrap = wrap;
        }

        private GUIStyle StyleFor(int size, bool bold, bool display)
        {
            EnsureStyles();
            bool isDisplay = display || (bold && size >= UiFonts.DisplayFromSize);
            GUIStyle style = isDisplay ? displayStyle : (bold ? boldStyle : regularStyle);
            style.fontSize = UiFonts.Scaled(size, isDisplay);
            return style;
        }

        /// <summary>Texto com sombra, para ficar legível por cima da pista.</summary>
        public void Shadowed(Rect rect, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft)
        {
            Label(new Rect(rect.x + 1.5f, rect.y + 1.5f, rect.width, rect.height), text, size,
                new Color(0f, 0f, 0f, color.a * 0.85f), anchor);
            Label(rect, text, size, color, anchor);
        }

        /// <summary>
        /// Texto com marcação de cor do IMGUI (&lt;color=#rrggbbaa&gt;...&lt;/color&gt;). As cores vêm das
        /// marcas; o texto sem marca sai em <paramref name="color"/>.
        /// </summary>
        public void RichLabel(Rect rect, string text, int size, Color color, TextAnchor anchor = TextAnchor.UpperLeft, bool bold = true)
        {
            if (string.IsNullOrEmpty(text)) return;
            GUIStyle style = StyleFor(size, bold, false);
            bool rich = style.richText;
            style.richText = true;
            style.alignment = anchor;
            Color previousColor = GUI.color;
            Color previousText = style.normal.textColor;
            GUI.color = Color.white;
            style.normal.textColor = color;
            long perf = PerfClock.Now();
            GUI.Label(rect, text, style);
            PerfClock.Add(PerfSection.Texto, perf);
            style.normal.textColor = previousText;
            GUI.color = previousColor;
            style.richText = rich;
        }

        /// <summary>Altura de um texto com marcação de cor (as marcas não contam como letras).</summary>
        public float RichTextHeight(string text, int size, float width, bool bold = true)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            GUIStyle style = StyleFor(size, bold, false);
            bool rich = style.richText;
            style.richText = true;
            content.text = text;
            long perf = PerfClock.Now();
            float height = style.CalcHeight(content, width);
            PerfClock.Add(PerfSection.Medir, perf);
            style.richText = rich;
            return height;
        }

        /// <summary>Altura que o texto ocupa quebrando as linhas nessa largura.</summary>
        public float TextHeight(string text, int size, float width, bool bold = true)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            GUIStyle style = StyleFor(size, bold, false);
            content.text = text;
            long perf = PerfClock.Now();
            float height = style.CalcHeight(content, width);
            PerfClock.Add(PerfSection.Medir, perf);
            return height;
        }

        /// <summary>Largura do texto numa linha só.</summary>
        public float TextWidth(string text, int size, bool bold = true, bool display = false)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            GUIStyle style = StyleFor(size, bold, display);
            content.text = text;
            long perf = PerfClock.Now();
            float width = style.CalcSize(content).x;
            PerfClock.Add(PerfSection.Medir, perf);
            return width;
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
            long perf = PerfClock.Now();
            GUI.DrawTexture(rect, texture);
            PerfClock.Add(PerfSection.Formas, perf);
        }

        public void Image(Rect rect, Texture texture, Color tint)
        {
            if (texture == null) return;
            Color previous = GUI.color;
            GUI.color = tint;
            long perf = PerfClock.Now();
            GUI.DrawTexture(rect, texture);
            PerfClock.Add(PerfSection.Formas, perf);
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
            long perf = PerfClock.Now();
            GUI.DrawTextureWithTexCoords(rect, texture, uv);
            PerfClock.Add(PerfSection.Formas, perf);
        }

        /// <summary>Barra de progresso/condição: trilho escuro arredondado e enchimento em degradê.</summary>
        public void Bar(Rect rect, float value01, Color fill)
        {
            float radius = rect.height * 0.5f;
            UiSkin.Fill(rect, new Color(0.02f, 0.035f, 0.07f, 1f), radius);
            float width = rect.width * Mathf.Clamp01(value01);
            if (width <= 0.5f) return;
            width = Mathf.Max(width, Mathf.Min(rect.height, rect.width));
            UiSkin.Gradient(new Rect(rect.x, rect.y, width, rect.height), fill,
                new Color(fill.r * 0.68f, fill.g * 0.68f, fill.b * 0.68f, fill.a), radius);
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
            Color top;
            Color bottom;
            Color edge;
            Color lip = new Color(0f, 0f, 0f, 0.42f);
            Color fore = UiTheme.Text;
            Color glow = UiTheme.Blue;
            switch (kind)
            {
                case ButtonKind.Primary:
                    top = new Color(1f, 0.88f, 0.48f, 1f);
                    bottom = new Color(0.95f, 0.62f, 0.02f, 1f);
                    edge = new Color(1f, 0.95f, 0.75f, 0.55f);
                    lip = new Color(0.50f, 0.30f, 0f, 1f);
                    fore = UiTheme.Dark;
                    glow = UiTheme.Yellow;
                    break;
                case ButtonKind.Danger:
                    top = new Color(0.98f, 0.40f, 0.34f, 1f);
                    bottom = new Color(0.72f, 0.14f, 0.11f, 1f);
                    edge = new Color(1f, 0.75f, 0.70f, 0.35f);
                    lip = new Color(0.36f, 0.06f, 0.04f, 1f);
                    glow = UiTheme.Red;
                    break;
                case ButtonKind.Success:
                    top = new Color(0.22f, 0.80f, 0.47f, 1f);
                    bottom = new Color(0.06f, 0.52f, 0.27f, 1f);
                    edge = new Color(0.75f, 1f, 0.85f, 0.35f);
                    lip = new Color(0.03f, 0.28f, 0.14f, 1f);
                    glow = UiTheme.Green;
                    break;
                case ButtonKind.Quiet:
                    top = new Color(1f, 1f, 1f, 0.06f);
                    bottom = new Color(1f, 1f, 1f, 0.02f);
                    edge = new Color(0.63f, 0.78f, 1f, 0.36f);
                    lip = Color.clear;
                    break;
                case ButtonKind.Selected:
                    top = new Color(0.13f, 0.42f, 0.62f, 1f);
                    bottom = new Color(0.07f, 0.17f, 0.30f, 1f);
                    edge = UiTheme.WithAlpha(UiTheme.Blue, 0.75f);
                    break;
                default:
                    top = new Color(0.175f, 0.265f, 0.44f, 1f);
                    bottom = new Color(0.09f, 0.135f, 0.24f, 1f);
                    edge = new Color(0.43f, 0.71f, 1f, 0.28f);
                    break;
            }

            if (!enabled)
            {
                top = bottom = kind == ButtonKind.Quiet ? new Color(1f, 1f, 1f, 0.02f) : new Color(0.085f, 0.115f, 0.185f, 1f);
                edge = new Color(1f, 1f, 1f, 0.06f);
                lip = Color.clear;
                fore = kind == ButtonKind.Primary ? new Color(0.50f, 0.46f, 0.36f, 1f) : UiTheme.TextFaint;
            }
            else if (down)
            {
                top = Shade(top, 0.80f);
                bottom = Shade(bottom, 0.80f);
            }
            else if (hover)
            {
                top = Shade(top, 1.14f);
                bottom = Shade(bottom, 1.14f);
            }

            // A face fica um pouco acima da "base" escura; apertado, desce e encosta nela.
            float depth = lip.a <= 0f ? 0f : (rect.height >= 34f ? 3f : 2f);
            float push = down ? depth - 1f : 0f;
            float radius = Mathf.Min(UiSkin.Radius, rect.height * 0.5f);
            var face = new Rect(rect.x, rect.y + push, rect.width, rect.height - depth);

            if (enabled && (hover || kind == ButtonKind.Primary) && !down)
                UiSkin.Glow(face, UiTheme.WithAlpha(glow, hover ? 0.42f : 0.26f), 12f);
            if (depth > 0f) UiSkin.Fill(new Rect(rect.x, rect.y + depth, rect.width, rect.height - depth), lip, radius);
            UiSkin.Gradient(face, top, bottom, radius);
            UiSkin.Stroke(face, edge, 1f, radius);
            if (kind == ButtonKind.Selected && enabled)
                UiSkin.Fill(new Rect(face.x + radius, face.yMax - 3f, face.width - radius * 2f, 3f), UiTheme.Blue, 1.5f);
            else if (enabled && kind != ButtonKind.Quiet)
                UiSkin.Flat(new Rect(face.x + radius, face.y + 1f, face.width - radius * 2f, 1f), new Color(1f, 1f, 1f, 0.22f));

            if (icon == UiIcon.None)
            {
                Label(new Rect(face.x + 4f, face.y, face.width - 8f, face.height), text, fontSize, fore, TextAnchor.MiddleCenter, true, true);
                return;
            }

            // Ícone à esquerda do texto, os dois centrados juntos; sem texto (ou sem espaço), só o ícone.
            float size = Mathf.Min(face.height - 10f, Mathf.Max(18f, fontSize * 1.45f));
            float textWidth = string.IsNullOrEmpty(text) ? 0f : TextWidth(text, fontSize, true, true);
            const float gap = 8f;
            if (textWidth <= 0f || size + gap + textWidth > face.width - 8f)
            {
                if (textWidth > 0f && textWidth <= face.width - 8f)
                {
                    Label(new Rect(face.x + 4f, face.y, face.width - 8f, face.height), text, fontSize, fore, TextAnchor.MiddleCenter, true, true);
                    return;
                }

                Icon(new Rect(face.x + (face.width - size) * 0.5f, face.y + (face.height - size) * 0.5f, size, size), icon, fore);
                return;
            }

            float x = face.x + (face.width - (size + gap + textWidth)) * 0.5f;
            Icon(new Rect(x, face.y + (face.height - size) * 0.5f, size, size), icon, fore);
            Label(new Rect(x + size + gap, face.y, textWidth + 4f, face.height), text, fontSize, fore, TextAnchor.MiddleLeft, true, true);
        }

        private static Color Shade(Color color, float factor)
        {
            return new Color(Mathf.Min(1f, color.r * factor), Mathf.Min(1f, color.g * factor), Mathf.Min(1f, color.b * factor),
                factor > 1f ? Mathf.Min(1f, color.a * 1.6f) : color.a);
        }

        /// <summary>Linha com rótulo à esquerda e chave liga/desliga à direita. Devolve o novo valor.</summary>
        public bool Toggle(Rect rect, string label, bool value, bool enabled = true)
        {
            bool hover = enabled && Hover(rect);
            UiSkin.Fill(rect, hover ? UiTheme.PanelLight : UiTheme.Panel, UiSkin.Radius);
            Label(new Rect(rect.x + 14f, rect.y, rect.width - 130f, rect.height), label, 16, enabled ? UiTheme.Text : UiTheme.TextFaint);

            var track = new Rect(rect.xMax - 72f, rect.y + rect.height * 0.5f - 14f, 58f, 28f);
            Label(new Rect(track.x - 50f, track.y, 42f, track.height), value ? "SIM" : "NÃO", 11,
                value && enabled ? UiTheme.Blue : UiTheme.TextFaint, TextAnchor.MiddleRight);
            if (value && enabled)
            {
                UiSkin.Glow(track, UiTheme.WithAlpha(UiTheme.Blue, 0.35f), 10f);
                UiSkin.Gradient(track, new Color(0.14f, 0.70f, 0.94f, 1f), new Color(0.05f, 0.42f, 0.70f, 1f), 14f);
            }
            else
            {
                UiSkin.Fill(track, new Color(0.02f, 0.035f, 0.07f, 1f), 14f);
                UiSkin.Stroke(track, UiTheme.Line, 1f, 14f);
            }

            var knob = new Vector2(value ? track.xMax - 14f : track.x + 14f, track.y + 14f);
            UiSkin.Disc(new Vector2(knob.x, knob.y + 1.5f), 11f, new Color(0f, 0f, 0f, 0.45f));
            UiSkin.Disc(knob, 11f, enabled ? (value ? Color.white : new Color(0.70f, 0.76f, 0.86f, 1f)) : UiTheme.TextFaint);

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
            // O valor fica num trilho escuro que passa por trás das duas setas.
            UiSkin.Fill(rect, new Color(0.02f, 0.035f, 0.07f, 1f), UiSkin.Radius);
            UiSkin.Stroke(rect, UiTheme.Line, 1f, UiSkin.Radius);
            if (Button(new Rect(rect.x, rect.y, arrow, rect.height), "‹", ButtonKind.Normal, enabled, 22)) step = -1;
            if (Button(new Rect(rect.xMax - arrow, rect.y, arrow, rect.height), "›", ButtonKind.Normal, enabled, 22)) step = 1;
            var middle = new Rect(rect.x + arrow + 2f, rect.y, rect.width - arrow * 2f - 4f, rect.height);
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
            UiSkin.Fill(track, new Color(0.02f, 0.035f, 0.07f, 1f), 4f);
            UiSkin.Stroke(track, UiTheme.Line, 1f, 4f);
            float filled = Mathf.Max(8f, knob * 0.5f + (track.width - knob) * position);
            UiSkin.Gradient(new Rect(track.x, track.y, filled, track.height),
                enabled ? UiTheme.Blue : UiTheme.TextFaint, enabled ? new Color(0.06f, 0.45f, 0.75f, 1f) : UiTheme.TextFaint, 4f);
            var center = new Vector2(rect.x + knob * 0.5f + (rect.width - knob) * position, rect.y + rect.height * 0.5f);
            float knobRadius = Mathf.Min(knob, rect.height) * 0.5f;
            if (grabbing) UiSkin.Halo(new Rect(center.x - knobRadius * 2.4f, center.y - knobRadius * 2.4f, knobRadius * 4.8f, knobRadius * 4.8f),
                UiTheme.WithAlpha(UiTheme.Blue, 0.7f));
            UiSkin.Disc(new Vector2(center.x, center.y + 1.5f), knobRadius, new Color(0f, 0f, 0f, 0.45f));
            UiSkin.Disc(center, knobRadius, enabled ? Color.white : UiTheme.TextFaint);
            if (enabled) UiSkin.Disc(center, knobRadius * 0.42f, grabbing ? UiTheme.Yellow : UiTheme.Blue);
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
                UiSkin.Fill(new Rect(view.xMax - 5f, view.y, 5f, view.height), new Color(0f, 0f, 0f, 0.30f), 2.5f);
                UiSkin.Fill(new Rect(view.xMax - 5f, y, 5f, thumb), UiTheme.WithAlpha(UiTheme.Blue, 0.65f), 2.5f);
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
            if (boldStyle == null)
            {
                boldStyle = new GUIStyle(GUI.skin.label);
                boldStyle.wordWrap = true;
                boldStyle.richText = false;
                boldStyle.clipping = TextClipping.Overflow;
                boldStyle.padding = new RectOffset(0, 0, 0, 0);
                boldStyle.margin = new RectOffset(0, 0, 0, 0);

                regularStyle = new GUIStyle(boldStyle);
                displayStyle = new GUIStyle(boldStyle);
                UiFonts.Apply(boldStyle, true);
                UiFonts.Apply(regularStyle, false);
                UiFonts.ApplyDisplay(displayStyle);
            }
        }

        public void Dispose()
        {
        }
    }
}
