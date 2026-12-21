using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Rodas de liga dos hatches de preparação (Astra GSi, Corsa GSi, Gol GTI e Golf GTI), tiradas
    /// das fotos de referência de cada um.
    /// </summary>
    public static partial class CarWheelArt
    {
        /// <summary>
        /// Astra GSi 1995: a roda prata de pás das fotos da GSi 16V: cinco pás largas inclinadas, com
        /// frisos finos na borda de trás de cada uma, as janelas escuras em triângulo junto do aro e
        /// os quatro furos grandes em volta do miolo.
        /// </summary>
        public static PixelCanvas AstraFan(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.68f);
            var silver = new Color32(204, 206, 200, 255);
            var groove = new Color32(150, 152, 150, 255);
            Disc(f, 1f, new Color32(150, 154, 162, 255));
            Disc(f, f.fine ? 0.93f : 1f, silver);
            int blades = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / blades;
            for (int i = 0; i < blades; i++)
            {
                float a = i * step;
                Window(f, 0.42f, 0.90f, a, a + 0.62f, 0.70f, Hole);
                if (!f.fine) continue;
                for (int g = 1; g <= 3; g++)
                {
                    float b = a + 0.62f + g * 0.10f;
                    float b0 = b + 0.70f;
                    f.canvas.Line(Mathf.RoundToInt(f.center + Mathf.Cos(b0) * f.rim * 0.46f),
                        Mathf.RoundToInt(f.center + Mathf.Sin(b0) * f.rim * 0.46f),
                        Mathf.RoundToInt(f.center + Mathf.Cos(b) * f.rim * 0.88f),
                        Mathf.RoundToInt(f.center + Mathf.Sin(b) * f.rim * 0.88f), groove);
                }
            }
            Disc(f, 0.36f, silver);
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.21f, f.rim * 0.07f, 0.3f, Hole);
                Disc(f, 0.08f, new Color32(150, 154, 162, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Corsa GSi 1995 (foto do GSi preto): roda de aro 14 prata, grande no pneu, com cinco raios
        /// largos que giram para o mesmo lado, cada um com um friso escuro no meio, as cinco janelas
        /// largas em meia-lua junto do aro e a calota lisa e grande no miolo.
        /// </summary>
        public static PixelCanvas CorsaGsiFan(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.72f);
            var silver = new Color32(214, 216, 218, 255);
            Disc(f, 1f, new Color32(150, 154, 162, 255));
            Disc(f, f.fine ? 0.93f : 1f, silver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            const float outerSpan = 0.72f;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step;
                // Janela em meia-lua: larga junto do aro e mais curta por dentro, puxada para o lado do
                // giro, o que deixa os raios largos e curvos.
                Tapered(f, 0.55f, 0.89f, a + 0.40f, a + 0.40f + 0.32f, a, a + outerSpan, Hole);
                if (f.fine)
                {
                    Curve(f, a + outerSpan + (step - outerSpan) * 0.5f, 0.22f, 0.58f, 0.86f,
                        new Color32(120, 124, 132, 255));
                }
            }
            Disc(f, 0.38f, new Color32(226, 228, 230, 255));
            if (f.fine)
            {
                Ring(f, 0.38f, new Color32(176, 180, 186, 255));
                Disc(f, 0.12f, new Color32(198, 202, 208, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Gol GTI 16V 1996 (foto do vermelho): roda de aro 15 de cinco raios que saem finos do miolo e
        /// alargam até o aro, um pouco curvos, as janelas grandes entre eles e a calota com o VW.
        /// </summary>
        public static PixelCanvas GolGtiFive(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.72f);
            var silver = new Color32(214, 216, 220, 255);
            Disc(f, 1f, new Color32(150, 154, 162, 255));
            Disc(f, f.fine ? 0.93f : 1f, silver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                // Janela em triângulo: larga junto do aro e estreita perto do miolo, deixando os raios
                // largos e um pouco curvos.
                Tapered(f, 0.38f, 0.86f, a + 0.49f, a + step - 0.49f, a + 0.42f, a + step - 0.22f, Hole);
                if (f.fine) Curve(f, a + 0.16f, 0.12f, 0.40f, 0.86f, new Color32(176, 180, 186, 255));
            }
            Disc(f, 0.30f, new Color32(206, 208, 212, 255));
            if (f.fine)
            {
                Ring(f, 0.30f, new Color32(160, 164, 170, 255));
                Ring(f, 0.15f, new Color32(110, 114, 122, 255));
                Disc(f, 0.06f, new Color32(110, 114, 122, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Golf GTI 2003 (foto do prata): roda de aro 16 de cinco raios duplos, cada raio com a fresta
        /// escura no meio, as janelas em triângulo abertas junto do aro, cinco porcas e o VW escuro.
        /// </summary>
        public static PixelCanvas GolfGtiTwin(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.72f);
            Disc(f, 1f, new Color32(140, 144, 152, 255));
            Disc(f, f.fine ? 0.93f : 1f, new Color32(196, 200, 206, 255));
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.36f, 0.88f, a + 0.62f, a + step - 0.62f, a + 0.30f, a + step - 0.30f, Hole);
                if (f.fine) Tapered(f, 0.42f, 0.86f, a - 0.05f, a + 0.05f, a - 0.035f, a + 0.035f, Hole);
            }
            Disc(f, 0.32f, new Color32(186, 190, 196, 255));
            if (f.fine)
            {
                Dots(f, 5, f.rim * 0.22f, f.rim * 0.05f, -Mathf.PI * 0.5f + Mathf.PI / 5f, Hole);
                Disc(f, 0.11f, new Color32(70, 74, 82, 255));
                Disc(f, 0.06f, new Color32(170, 174, 180, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Lancer Evolution IX 2006: roda Enkei de aro 17, prateada, com cinco pares de raios finos em V
        /// que saem juntos do miolo e se abrem até o aro, as janelas grandes entre os pares, a fresta em
        /// cunha dentro de cada par, cinco porcas e a tampinha central.
        /// </summary>
        public static PixelCanvas EvoTwinV(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.80f);
            Disc(f, 1f, new Color32(136, 140, 148, 255));
            Disc(f, f.fine ? 0.94f : 1f, new Color32(200, 204, 210, 255));
            int pairs = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / pairs;
            for (int i = 0; i < pairs; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                // Janela entre dois pares: larga junto do aro, onde os raios de cada par se abriram.
                Tapered(f, 0.34f, 0.90f, a + 0.22f, a + step - 0.22f, a + 0.31f, a + step - 0.31f, Hole);
                // Fresta em cunha dentro do par: fechada no miolo e aberta no aro.
                if (f.fine) Tapered(f, 0.46f, 0.90f, a - 0.01f, a + 0.01f, a - 0.12f, a + 0.12f, Hole);
            }
            Disc(f, 0.30f, new Color32(186, 190, 198, 255));
            if (f.fine)
            {
                Ring(f, 0.30f, new Color32(140, 144, 152, 255));
                Dots(f, 5, f.rim * 0.20f, f.rim * 0.045f, -Mathf.PI * 0.5f + Mathf.PI / 5f, new Color32(80, 84, 92, 255));
                Disc(f, 0.10f, new Color32(120, 124, 132, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>Janela com ângulos diferentes no miolo e no aro (raios que alargam ou afinam).</summary>
        private static void Tapered(WheelFrame f, float inner, float outer, float in0, float in1, float out0, float out1, Color32 color)
        {
            const int steps = 6;
            var points = new float[(steps + 1) * 4];
            int n = 0;
            for (int i = 0; i <= steps; i++)
            {
                float a = Mathf.Lerp(out0, out1, i / (float)steps);
                points[n++] = f.center + Mathf.Cos(a) * f.rim * outer;
                points[n++] = f.center + Mathf.Sin(a) * f.rim * outer;
            }
            for (int i = steps; i >= 0; i--)
            {
                float a = Mathf.Lerp(in0, in1, i / (float)steps);
                points[n++] = f.center + Mathf.Cos(a) * f.rim * inner;
                points[n++] = f.center + Mathf.Sin(a) * f.rim * inner;
            }
            f.canvas.FillPolygon(color, points);
        }

        /// <summary>Linha curva do miolo ao aro: friso de uma pá ou sombra num lado do raio.</summary>
        private static void Curve(WheelFrame f, float angleOuter, float swirl, float inner, float outer, Color32 color)
        {
            const int steps = 5;
            int px = 0, py = 0;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float r = Mathf.Lerp(outer, inner, t);
                float a = angleOuter + swirl * t;
                int x = Mathf.RoundToInt(f.center + Mathf.Cos(a) * f.rim * r);
                int y = Mathf.RoundToInt(f.center + Mathf.Sin(a) * f.rim * r);
                if (i > 0) f.canvas.Line(px, py, x, y, color);
                px = x; py = y;
            }
        }

        /// <summary>Contorno de um círculo do aro (borda da calota).</summary>
        private static void Ring(WheelFrame f, float fraction, Color32 color)
        {
            int count = Mathf.Max(12, Mathf.RoundToInt(f.rim * fraction * 6f));
            for (int i = 0; i < count; i++)
            {
                float a = i * 2f * Mathf.PI / count;
                f.canvas.SetPixel(Mathf.FloorToInt(f.center + Mathf.Cos(a) * f.rim * fraction),
                    Mathf.FloorToInt(f.center + Mathf.Sin(a) * f.rim * fraction), color);
            }
        }
    }
}
