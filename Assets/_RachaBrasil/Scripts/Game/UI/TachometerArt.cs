using System;
using System.Collections.Generic;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Texturas do conta-giros redondo do painel da corrida, no estilo dos conta-giros grandes de
    /// arrancada: mostrador branco com aro preto, traços de 200 em 200 rpm, ponteiro vermelho e a
    /// shift light numa haste por cima do aro.
    ///
    /// Tudo é gerado por código na primeira vez que aparece (o mostrador, uma vez por escala) e
    /// guardado; o <see cref="RaceHud"/> só posiciona as texturas, escreve os números e gira o
    /// ponteiro.
    ///
    /// Medidas em frações do raio externo do aro (R). Ângulos em graus no sentido horário a partir
    /// do topo: o zero fica embaixo à direita (≈ 4h30) e a escala sobe pela esquerda até ≈ 1h.
    /// </summary>
    public static class TachometerArt
    {
        /// <summary>Posição do zero da escala.</summary>
        public const float StartDeg = 135f;
        /// <summary>Quanto o ponteiro varre do zero ao fim da escala.</summary>
        public const float SweepDeg = 255f;
        /// <summary>Raio do mostrador branco (dentro do aro).</summary>
        public const float FaceRadius = 0.86f;
        /// <summary>Raio em que ficam os números.</summary>
        public const float NumberRadius = 0.57f;
        /// <summary>Ponta do ponteiro e comprimento do rabo, atrás do centro.</summary>
        public const float NeedleTip = 0.80f;
        public const float NeedleTail = 0.16f;
        /// <summary>Largura do ponteiro na base.</summary>
        public const float NeedleWidth = 0.10f;
        public const float CapRadius = 0.13f;

        /// <summary>Shift light: centro da lente e raio da lente.</summary>
        public static readonly Vector2 LensCenter = new Vector2(-0.80f, -0.90f);
        public const float LensRadius = 0.21f;
        /// <summary>Retângulo da haste com a caixa da lente (x, y, largura, altura), em R a partir do centro.</summary>
        public static readonly Rect PodArea = new Rect(-1.10f, -1.20f, 0.80f, 0.85f);

        private const float TickStepRpm = 200f;
        private const float HousingRadius = 0.27f;
        private static readonly Vector2 StalkBase = new Vector2(-0.45f, -0.50f);
        private const float StalkHalfWidth = 0.13f;

        private static readonly Color Clear = new Color(0f, 0f, 0f, 0f);
        private static readonly Color BezelDark = new Color32(16, 16, 19, 255);
        private static readonly Color BezelLight = new Color32(92, 94, 102, 255);
        private static readonly Color Silver = new Color32(150, 152, 160, 255);
        private static readonly Color FaceWhite = new Color32(246, 246, 242, 255);
        private static readonly Color TickBlack = new Color32(18, 18, 20, 255);
        private static readonly Color FaceBlack = new Color32(12, 13, 17, 255);
        private static readonly Color FaceBlackCenter = new Color32(34, 37, 46, 255);
        private static readonly Color TickWhite = new Color32(240, 242, 246, 255);
        private static readonly Color RedZone = new Color32(214, 34, 30, 255);
        private static readonly Color NeedleRed = new Color32(236, 40, 28, 255);
        private static readonly Color NeedleDark = new Color32(150, 18, 14, 255);

        private static readonly Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();

        /// <summary>
        /// Fim da escala em milhares de rpm: um pouco além do corte de giro, entre 8 e 12
        /// (o mostrador da foto de referência vai até 10).
        /// </summary>
        public static int ScaleThousands(float revLimitRpm)
        {
            return Mathf.Clamp(Mathf.CeilToInt((revLimitRpm + 500f) / 1000f), 8, 12);
        }

        /// <summary>Ângulo do ponteiro para um giro. Passa um pouco do fim da escala, como um ponteiro de verdade.</summary>
        public static float AngleFor(float rpm, float maxRpm)
        {
            return StartDeg + Mathf.Clamp(rpm / Mathf.Max(1f, maxRpm), 0f, 1.02f) * SweepDeg;
        }

        /// <summary>Ponto a <paramref name="radius"/> do centro, no ângulo dado (y para baixo, como a tela).</summary>
        public static Vector2 Polar(Vector2 center, float radius, float angleDeg)
        {
            float a = angleDeg * Mathf.Deg2Rad;
            return new Vector2(center.x + radius * Mathf.Sin(a), center.y - radius * Mathf.Cos(a));
        }

        // =====================================================================
        //  TEXTURAS
        // =====================================================================

        /// <summary>Aro e mostrador, com os traços e a faixa vermelha a partir do corte de giro.</summary>
        /// <param name="dark">Mostrador preto com traços brancos (falso = branco com traços pretos).</param>
        public static Texture2D Face(int thousands, float redlineRpm, bool dark = false)
        {
            float maxRpm = thousands * 1000f;
            float redline = Mathf.Round(Mathf.Clamp(redlineRpm, 1000f, maxRpm) / 100f) * 100f;
            string key = "face_" + thousands + "_" + Mathf.RoundToInt(redline) + (dark ? "_escuro" : "");
            return Get(key, 384, 384, 3, (x, y) => FaceSample(x * 2f - 1f, y * 2f - 1f, maxRpm, redline, dark));
        }

        /// <summary>Ponteiro apontando para cima: ponta no topo da textura, centro de giro a <see cref="NeedleTip"/> dela.</summary>
        public static Texture2D Needle
        {
            get { return Get("needle", 32, 192, 3, NeedleSample); }
        }

        /// <summary>Capa preta do eixo do ponteiro.</summary>
        public static Texture2D Cap
        {
            get { return Get("cap", 64, 64, 3, CapSample); }
        }

        /// <summary>Haste e caixa da shift light, desenhadas antes do aro (o aro cobre o pé da haste).</summary>
        public static Texture2D Pod
        {
            get { return Get("pod", 150, 160, 3, PodSample); }
        }

        public static Texture2D LensOff
        {
            get { return Get("lens_off", 64, 64, 3, (x, y) => LensSample(x * 2f - 1f, y * 2f - 1f, false)); }
        }

        public static Texture2D LensOn
        {
            get { return Get("lens_on", 64, 64, 3, (x, y) => LensSample(x * 2f - 1f, y * 2f - 1f, true)); }
        }

        /// <summary>Clarão em volta da lente acesa.</summary>
        public static Texture2D Glow
        {
            get { return Get("glow", 64, 64, 1, GlowSample); }
        }

        // ---------------------------------------------------------------- formas

        private static Color FaceSample(float u, float v, float maxRpm, float redline, bool dark)
        {
            float d = Mathf.Sqrt(u * u + v * v);
            if (d > 1f) return Clear;

            if (d > 0.875f)
            {
                // Aro preto brilhante: reflexo largo em cima, mais forte no meio do aro.
                float band = 1f - Mathf.Abs(d - 0.9375f) / 0.0625f;
                float light = Mathf.Clamp01(-v * 0.85f - u * 0.25f);
                return Color.Lerp(BezelDark, BezelLight, light * light * band * 0.8f);
            }

            if (d > FaceRadius) return Color.Lerp(Silver, Color.white, Mathf.Clamp01(-v) * 0.5f);

            // Mostrador branco, escurecendo de leve perto do aro; o escuro clareia de leve no meio.
            float edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, FaceRadius, d));
            Color color = dark ? Color.Lerp(FaceBlackCenter, FaceBlack, Mathf.Clamp01(d / FaceRadius)) : FaceWhite * (1f - 0.11f * edge);
            color.a = 1f;

            float theta = Mathf.Atan2(u, -v) * Mathf.Rad2Deg;
            float rel = Mathf.Repeat(theta - StartDeg, 360f);
            if (rel > SweepDeg + 3f) return color;

            float rpm = rel / SweepDeg * maxRpm;
            if (rpm >= redline && rpm <= maxRpm && d >= 0.785f && d <= 0.83f) color = RedZone;

            int tick = Mathf.Clamp(Mathf.RoundToInt(rpm / TickStepRpm), 0, Mathf.RoundToInt(maxRpm / TickStepRpm));
            float offsetRad = (rpm - tick * TickStepRpm) / maxRpm * SweepDeg * Mathf.Deg2Rad;
            float across = Mathf.Abs(d * Mathf.Sin(offsetRad));
            bool major = tick % 5 == 0; // um traço grande a cada 1000 rpm
            float inner = major ? 0.68f : 0.755f;
            float halfWidth = major ? 0.017f : 0.0075f;
            if (d >= inner && d <= 0.83f && across <= halfWidth) color = dark ? TickWhite : TickBlack;
            return color;
        }

        private static Color NeedleSample(float x, float y)
        {
            // y = 0 na ponta, 1 no fim do rabo; o centro de giro fica em NeedleTip / (NeedleTip + NeedleTail).
            float pivot = NeedleTip / (NeedleTip + NeedleTail);
            float half;
            if (y < pivot) half = Mathf.Lerp(0.16f, 0.62f, y / pivot);
            else half = Mathf.Lerp(0.62f, 0.95f, (y - pivot) / (1f - pivot));
            float s = Mathf.Abs(x * 2f - 1f);
            if (s > half) return Clear;
            // Uma aresta mais escura dá volume ao ponteiro.
            return s > half * 0.55f && x > 0.5f ? NeedleDark : NeedleRed;
        }

        private static Color CapSample(float x, float y)
        {
            float u = x * 2f - 1f;
            float v = y * 2f - 1f;
            float d = Mathf.Sqrt(u * u + v * v);
            if (d > 1f) return Clear;
            float shine = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(u, v), new Vector2(-0.35f, -0.4f)) / 0.7f);
            return Color.Lerp(new Color32(14, 14, 16, 255), new Color32(110, 110, 118, 255), shine * shine);
        }

        private static Color PodSample(float x, float y)
        {
            var p = new Vector2(PodArea.x + x * PodArea.width, PodArea.y + y * PodArea.height);
            float toLens = Vector2.Distance(p, LensCenter);
            bool housing = toLens <= HousingRadius;
            bool stalk = DistanceToSegment(p, LensCenter, StalkBase) <= StalkHalfWidth;
            if (!housing && !stalk) return Clear;

            // Preto com um reflexo do lado de cima, como o aro.
            Vector2 n = toLens > 0.001f ? (p - LensCenter) / toLens : Vector2.zero;
            float light = housing ? Mathf.Clamp01(Vector2.Dot(n, new Vector2(-0.55f, -0.83f))) * (toLens / HousingRadius) : 0.15f;
            return Color.Lerp(BezelDark, BezelLight, light * light * 0.7f);
        }

        private static Color LensSample(float u, float v, bool lit)
        {
            float d = Mathf.Sqrt(u * u + v * v);
            if (d > 1f) return Clear;
            if (d > 0.84f) return new Color32(70, 72, 80, 255); // anel cromado da lente

            Color color = lit
                ? Color.Lerp(new Color32(235, 250, 255, 255), new Color32(50, 160, 255, 255), d / 0.84f)
                : Color.Lerp(new Color32(84, 88, 98, 255), new Color32(30, 32, 38, 255), d / 0.84f);
            // Reflexo da lente.
            float spot = Vector2.Distance(new Vector2(u, v), new Vector2(-0.30f, -0.34f));
            if (spot < 0.22f) color = Color.Lerp(color, Color.white, (1f - spot / 0.22f) * (lit ? 0.5f : 0.75f));
            return color;
        }

        private static Color GlowSample(float x, float y)
        {
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(0.5f, 0.5f)) * 2f;
            float a = Mathf.Clamp01(1f - d);
            return new Color(0.45f, 0.8f, 1f, a * a * 0.85f);
        }

        private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
            return Vector2.Distance(p, a + ab * t);
        }

        // ---------------------------------------------------------------- textura

        /// <summary>
        /// Gera (uma vez) uma textura amostrando a forma com <paramref name="samples"/>² pontos por
        /// pixel, para as bordas saírem lisas. <paramref name="shape"/> recebe x e y de 0 a 1, com y
        /// para baixo.
        /// </summary>
        private static Texture2D Get(string key, int width, int height, int samples, Func<float, float, Color> shape)
        {
            Texture2D texture;
            if (Cache.TryGetValue(key, out texture) && texture != null) return texture;

            var pixels = new Color32[width * height];
            float inv = 1f / (samples * samples);
            for (int py = 0; py < height; py++)
            {
                for (int px = 0; px < width; px++)
                {
                    float r = 0f, g = 0f, b = 0f, a = 0f;
                    for (int sy = 0; sy < samples; sy++)
                    {
                        for (int sx = 0; sx < samples; sx++)
                        {
                            Color c = shape((px + (sx + 0.5f) / samples) / width, (py + (sy + 0.5f) / samples) / height);
                            // Mistura com alfa pré-multiplicado, para a borda não puxar a cor do transparente.
                            r += c.r * c.a;
                            g += c.g * c.a;
                            b += c.b * c.a;
                            a += c.a;
                        }
                    }

                    Color32 pixel = a > 0f
                        ? (Color32)new Color(r / a, g / a, b / a, a * inv)
                        : new Color32(0, 0, 0, 0);
                    // A textura do Unity começa pela linha de baixo.
                    pixels[(height - 1 - py) * width + px] = pixel;
                }
            }

            texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = "Conta-giros " + key,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            Cache[key] = texture;
            return texture;
        }
    }
}
