using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Rodas de época de cada carro com projeto, tiradas das fotos de referência: a calota de
    /// cúpula do Fusca, a faixa branca do Chevette, a calota grande do Opala, a calota raiada e o
    /// pneu de letras brancas do Maverick, a turbina do Kadett, a "orbital" do Gol, a de quatro
    /// janelas do Uno. Todas giram como sprite, então só levam desenho que gira junto.
    /// </summary>
    public static partial class CarWheelArt
    {
        private static readonly Color32 Chrome = new Color32(214, 218, 226, 255);
        private static readonly Color32 ChromeLight = new Color32(244, 246, 250, 255);
        private static readonly Color32 ChromeDark = new Color32(128, 132, 142, 255);
        private static readonly Color32 Hole = new Color32(22, 22, 28, 255);

        /// <summary>Medidas comuns de uma roda desenhada: tela, centro, raios e espessura do traço.</summary>
        private struct WheelFrame
        {
            public PixelCanvas canvas;
            public float center;
            public float radius;
            public float rim;
            public bool fine;
            public float k;
        }

        /// <summary>Pneu com o flanco um pouco mais claro; <paramref name="rimFraction"/> é o aro em fração do pneu.</summary>
        private static WheelFrame Tire(float tireDiameterM, bool slick, float ppu, float rimFraction)
        {
            int diameter = Mathf.Max(8, Mathf.RoundToInt(tireDiameterM * ppu));
            var f = new WheelFrame
            {
                canvas = new PixelCanvas(diameter + 2, diameter + 2),
                center = (diameter + 2) * 0.5f,
                radius = diameter * 0.5f
            };
            f.rim = f.radius * (slick ? rimFraction - 0.12f : rimFraction);
            f.fine = f.radius >= 11f;
            f.k = Mathf.Max(1f, ppu / CarBlueprints.ArtPpu);
            f.canvas.FillCircle(f.center, f.center, f.radius, Rubber);
            if (f.fine)
            {
                f.canvas.FillCircle(f.center, f.center, f.radius - 1.5f * f.k, RubberLight);
                f.canvas.FillCircle(f.center, f.center, f.rim + 1.2f * f.k, Rubber);
            }
            return f;
        }

        /// <summary>Marca de giz no pneu (as duas no slick): ajuda a ver a roda girando.</summary>
        private static PixelCanvas Finish(WheelFrame f, bool slick)
        {
            int c = Mathf.FloorToInt(f.center);
            var chalk = new Color32(225, 225, 215, 255);
            int size = Mathf.RoundToInt((f.fine ? 2 : 1) * f.k);
            f.canvas.FillRect(Mathf.FloorToInt(f.center + f.radius * 0.84f) - size + 1, c - size + 1, size, size, chalk);
            if (slick)
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.radius * 0.84f), c - size + 1, size, size, chalk);
            return f.canvas;
        }

        private static void Disc(WheelFrame f, float fraction, Color32 color)
        {
            f.canvas.FillCircle(f.center, f.center, f.rim * fraction, color);
        }

        /// <summary>
        /// Janela entre dois raios do aro (frações do aro) e dois ângulos; <paramref name="swirl"/>
        /// gira a borda de dentro, deixando a janela em curva como as das rodas turbina.
        /// </summary>
        private static void Window(WheelFrame f, float inner, float outer, float a0, float a1, float swirl, Color32 color)
        {
            const int steps = 5;
            var points = new float[(steps + 1) * 4];
            int n = 0;
            for (int i = 0; i <= steps; i++)
            {
                float a = Mathf.Lerp(a0, a1, i / (float)steps);
                points[n++] = f.center + Mathf.Cos(a) * f.rim * outer;
                points[n++] = f.center + Mathf.Sin(a) * f.rim * outer;
            }
            for (int i = steps; i >= 0; i--)
            {
                float a = Mathf.Lerp(a0, a1, i / (float)steps) + swirl;
                points[n++] = f.center + Mathf.Cos(a) * f.rim * inner;
                points[n++] = f.center + Mathf.Sin(a) * f.rim * inner;
            }
            f.canvas.FillPolygon(color, points);
        }

        /// <summary>Pontinhos em círculo (furos do aro, porcas, letras do pneu).</summary>
        private static void Dots(WheelFrame f, int count, float orbitPx, float dotPx, float phase, Color32 color)
        {
            for (int i = 0; i < count; i++)
            {
                float a = phase + i * 2f * Mathf.PI / count;
                float x = f.center + Mathf.Cos(a) * orbitPx;
                float y = f.center + Mathf.Sin(a) * orbitPx;
                if (f.fine && dotPx >= 0.6f) f.canvas.FillCircle(x, y, dotPx, color);
                else f.canvas.SetPixel(Mathf.FloorToInt(x), Mathf.FloorToInt(y), color);
            }
        }

        /// <summary>
        /// Fusca 1974: aro de aço pintado de prata com a fileira de furos de ventilação perto da
        /// borda e a calota cromada em cúpula com o emblema no meio.
        /// </summary>
        public static PixelCanvas VwDome(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.66f);
            Disc(f, 1f, new Color32(150, 154, 160, 255));
            Disc(f, f.fine ? 0.92f : 1f, new Color32(196, 200, 206, 255));
            Dots(f, f.fine ? 10 : 5, f.rim * 0.80f, f.rim * 0.07f, 0f, new Color32(40, 42, 48, 255));
            Disc(f, 0.64f, ChromeDark);
            Disc(f, 0.58f, Chrome);
            if (f.fine)
            {
                Disc(f, 0.36f, ChromeLight);
                Disc(f, 0.16f, ChromeDark);
                Disc(f, 0.10f, Chrome);
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Chevettão 1974: pneu de faixa branca larga, aro de aço prateado com as quatro porcas e a
        /// calotinha cromada no centro.
        /// </summary>
        public static PixelCanvas Whitewall(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.56f);
            if (!slick)
            {
                f.canvas.FillCircle(f.center, f.center, f.rim + (f.radius - f.rim) * 0.62f, new Color32(236, 236, 230, 255));
                f.canvas.FillCircle(f.center, f.center, f.rim + 0.8f * f.k, Rubber);
            }
            Disc(f, 1f, new Color32(204, 208, 214, 255));
            Disc(f, 0.80f, new Color32(168, 172, 180, 255));
            Disc(f, 0.70f, new Color32(190, 194, 200, 255));
            Dots(f, 4, f.rim * 0.44f, f.rim * 0.07f, 0.4f, new Color32(80, 84, 92, 255));
            Disc(f, 0.30f, Chrome);
            if (f.fine) Disc(f, 0.14f, ChromeLight);
            return Finish(f, slick);
        }

        /// <summary>
        /// Opalão 1975: aro de aço escuro com o anel de acabamento cromado por fora e a calota
        /// central cromada com o emblema cor de bronze.
        /// </summary>
        public static PixelCanvas ChromeRingCap(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.66f);
            Disc(f, 1f, Chrome);
            Disc(f, 0.92f, ChromeDark);
            Disc(f, 0.86f, new Color32(34, 34, 40, 255));
            Disc(f, 0.58f, ChromeDark);
            Disc(f, 0.53f, Chrome);
            if (f.fine) Disc(f, 0.38f, ChromeLight);
            Disc(f, 0.22f, new Color32(150, 98, 52, 255));
            if (f.fine) Disc(f, 0.12f, new Color32(196, 150, 86, 255));
            return Finish(f, slick);
        }

        /// <summary>
        /// Opalão 1975: calota cromada grande, em cúpula, cobrindo a roda toda, com o miolo pintado
        /// da cor do carro.
        /// </summary>
        public static PixelCanvas FullDomeCap(float tireDiameterM, bool slick, float ppu, Color32 paint)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.68f);
            Disc(f, 1f, ChromeDark);
            Disc(f, 0.94f, Chrome);
            Disc(f, 0.80f, new Color32(196, 200, 208, 255));
            Disc(f, 0.62f, Chrome);
            if (f.fine) Disc(f, 0.48f, ChromeLight);
            Disc(f, 0.36f, ChromeDark);
            Disc(f, f.fine ? 0.32f : 0.36f, paint);
            if (f.fine) Disc(f, 0.14f, PlaceholderArt.Shade(paint, 1.25f));
            return Finish(f, slick);
        }

        /// <summary>Calota grande do Opalão com o miolo cromado (quando não se sabe a cor do carro).</summary>
        public static PixelCanvas FullDomeCap(float tireDiameterM, bool slick, float ppu)
        {
            return FullDomeCap(tireDiameterM, slick, ppu, Chrome);
        }

        /// <summary>
        /// Mavericão 1974: pneu de letras brancas, anel cromado largo, o aço escuro e a calota
        /// cromada raiada no meio.
        /// </summary>
        public static PixelCanvas RibbedCap(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.62f);
            if (f.fine && !slick)
            {
                // Letras brancas em relevo: dois arcos de tracinhos no flanco, em cima e embaixo.
                var letter = new Color32(232, 232, 226, 255);
                float orbit = f.rim + (f.radius - f.rim) * 0.52f;
                for (int arc = 0; arc < 2; arc++)
                {
                    for (int i = 0; i < 9; i++)
                    {
                        float a = arc * Mathf.PI + 0.55f + i * 0.255f;
                        float x = f.center + Mathf.Cos(a) * orbit;
                        float y = f.center + Mathf.Sin(a) * orbit;
                        f.canvas.FillCircle(x, y, (i % 3 == 1 ? 0.9f : 0.7f) * f.k, letter);
                    }
                }
            }
            Disc(f, 1f, ChromeLight);
            Disc(f, 0.90f, Chrome);
            Disc(f, 0.80f, new Color32(34, 34, 40, 255));
            Disc(f, 0.66f, ChromeDark);
            Disc(f, 0.61f, Chrome);
            if (f.fine)
            {
                int ribs = 12;
                for (int i = 0; i < ribs; i++)
                {
                    float a = i * 2f * Mathf.PI / ribs;
                    float c = Mathf.Cos(a), s = Mathf.Sin(a);
                    f.canvas.Line(Mathf.RoundToInt(f.center + c * f.rim * 0.24f), Mathf.RoundToInt(f.center + s * f.rim * 0.24f),
                        Mathf.RoundToInt(f.center + c * f.rim * 0.56f), Mathf.RoundToInt(f.center + s * f.rim * 0.56f), ChromeDark);
                }
            }
            Disc(f, 0.22f, ChromeLight);
            if (f.fine) Disc(f, 0.10f, ChromeDark);
            return Finish(f, slick);
        }

        /// <summary>
        /// Kadettão GSi 1992: roda "turbina" branca com seis janelas curvas varrendo para o centro.
        /// </summary>
        public static PixelCanvas Turbine(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.66f);
            Disc(f, 1f, new Color32(168, 172, 180, 255));
            Disc(f, f.fine ? 0.94f : 1f, new Color32(228, 230, 234, 255));
            int slots = f.fine ? 6 : 3;
            for (int i = 0; i < slots; i++)
            {
                float a = i * 2f * Mathf.PI / slots;
                Window(f, 0.40f, 0.84f, a, a + 0.42f, 0.55f, new Color32(46, 48, 56, 255));
            }
            Disc(f, 0.30f, new Color32(206, 208, 214, 255));
            if (f.fine)
            {
                Disc(f, 0.16f, new Color32(150, 154, 162, 255));
                Disc(f, 0.10f, new Color32(206, 208, 214, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Golzera GTS 1989: a roda de liga "orbital", com o disco liso grande no meio e as cinco
        /// janelas curvas em volta, junto do aro.
        /// </summary>
        public static PixelCanvas Orbital(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.68f);
            Disc(f, 1f, new Color32(150, 154, 162, 255));
            Disc(f, f.fine ? 0.93f : 1f, new Color32(204, 208, 214, 255));
            int slots = f.fine ? 5 : 3;
            for (int i = 0; i < slots; i++)
            {
                float a = i * 2f * Mathf.PI / slots;
                Window(f, 0.60f, 0.86f, a, a + 0.62f, 0.35f, new Color32(40, 42, 50, 255));
            }
            Disc(f, 0.56f, new Color32(150, 154, 162, 255));
            Disc(f, 0.52f, new Color32(220, 222, 228, 255));
            if (f.fine) Disc(f, 0.22f, new Color32(200, 204, 210, 255));
            return Finish(f, slick);
        }

        /// <summary>Golzera (outra opção): roda de liga de malha cruzada, prata.</summary>
        public static PixelCanvas Mesh(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.68f);
            var silver = new Color32(196, 200, 208, 255);
            Disc(f, 1f, silver);
            Disc(f, f.fine ? 0.92f : 0.90f, new Color32(40, 42, 50, 255));
            int spokes = f.fine ? 16 : 6;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * 2f * Mathf.PI / spokes;
                for (int side = -1; side <= 1; side += 2)
                {
                    float b = a + side * 0.55f;
                    f.canvas.Line(Mathf.RoundToInt(f.center + Mathf.Cos(a) * f.rim * 0.26f),
                        Mathf.RoundToInt(f.center + Mathf.Sin(a) * f.rim * 0.26f),
                        Mathf.RoundToInt(f.center + Mathf.Cos(b) * f.rim * 0.88f),
                        Mathf.RoundToInt(f.center + Mathf.Sin(b) * f.rim * 0.88f), silver);
                }
            }
            Disc(f, 0.28f, silver);
            if (f.fine) Disc(f, 0.14f, ChromeDark);
            return Finish(f, slick);
        }

        /// <summary>Golzera (outra opção): calota lisa prata cobrindo a roda toda.</summary>
        public static PixelCanvas FlatCap(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.70f);
            Disc(f, 1f, new Color32(160, 164, 172, 255));
            Disc(f, 0.94f, new Color32(214, 218, 224, 255));
            if (f.fine) Disc(f, 0.70f, new Color32(200, 204, 210, 255));
            Disc(f, 0.64f, new Color32(220, 224, 230, 255));
            if (f.fine) Disc(f, 0.16f, new Color32(170, 174, 182, 255));
            return Finish(f, slick);
        }

        /// <summary>
        /// Uninho 1.5R 1990: roda de liga prata de quatro janelas largas e o miolo com as quatro
        /// porcas.
        /// </summary>
        public static PixelCanvas FourWindow(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.72f);
            Disc(f, 1f, new Color32(150, 154, 162, 255));
            Disc(f, f.fine ? 0.92f : 1f, new Color32(196, 200, 206, 255));
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f + 0.25f;
                Window(f, 0.42f, 0.82f, a, a + 0.95f, 0f, Hole);
            }
            Disc(f, 0.34f, new Color32(210, 214, 220, 255));
            Dots(f, 4, f.rim * 0.20f, f.rim * 0.05f, Mathf.PI * 0.25f, new Color32(70, 74, 82, 255));
            return Finish(f, slick);
        }

        /// <summary>
        /// Corollão XEi 2008 (opção A): liga de 16" com seis raios largos, cada um com um vinco no
        /// meio, como a do Corolla Altis 1.8 G de 2008 a 2010.
        /// </summary>
        public static PixelCanvas CorollaSixSplit(float tireDiameterM, bool slick, float ppu)
        {
            var f = CorollaFace(tireDiameterM, slick, ppu);
            const int spokes = 6;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step + 0.30f;
                Window(f, 0.40f, 0.86f, a + 0.27f, a + step - 0.27f, 0f, Hole);
                if (f.fine) Spine(f, a, 0.38f, 0.88f);
            }
            return CorollaHub(f, slick);
        }

        /// <summary>
        /// Corollão XEi 2008 (opção B): liga de 16" com sete raios que se abrem em Y perto do aro,
        /// como a do Corolla Altis 1.8 G de 2008.
        /// </summary>
        public static PixelCanvas CorollaSevenY(float tireDiameterM, bool slick, float ppu)
        {
            var f = CorollaFace(tireDiameterM, slick, ppu);
            const int spokes = 7;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step + 0.20f;
                Window(f, 0.34f, 0.88f, a + 0.16f, a + step - 0.16f, 0f, Hole);
                // A forquilha: janelinha no meio do raio, encostada no aro.
                if (f.fine) Window(f, 0.66f, 0.88f, a - 0.07f, a + 0.07f, 0f, Hole);
            }
            return CorollaHub(f, slick);
        }

        /// <summary>
        /// Corollão XEi 2008 (opção C): liga de 16" com cinco pares de raios finos, como a do
        /// Corolla XLE e S americanos de 2009 e do Altis 2.0 V.
        /// </summary>
        public static PixelCanvas CorollaFiveDouble(float tireDiameterM, bool slick, float ppu)
        {
            var f = CorollaFace(tireDiameterM, slick, ppu);
            const int pairs = 5;
            float step = 2f * Mathf.PI / pairs;
            for (int i = 0; i < pairs; i++)
            {
                float a = i * step + 0.40f;
                // Janela larga entre os pares e a fresta estreita dentro de cada par.
                Window(f, 0.34f, 0.88f, a + 0.26f, a + step - 0.26f, 0f, Hole);
                if (f.fine) Window(f, 0.40f, 0.88f, a - 0.07f, a + 0.07f, 0f, Hole);
            }
            return CorollaHub(f, slick);
        }

        /// <summary>Aro e face prateados das rodas do Corolla.</summary>
        private static WheelFrame CorollaFace(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.70f);
            Disc(f, 1f, new Color32(150, 154, 162, 255));
            Disc(f, f.fine ? 0.93f : 1f, new Color32(200, 204, 212, 255));
            return f;
        }

        /// <summary>Miolo com o emblema e as cinco porcas.</summary>
        private static PixelCanvas CorollaHub(WheelFrame f, bool slick)
        {
            Disc(f, 0.32f, new Color32(214, 218, 224, 255));
            Dots(f, 5, f.rim * 0.21f, f.rim * 0.04f, 0.3f, new Color32(90, 94, 102, 255));
            if (f.fine) Disc(f, 0.11f, ChromeDark);
            return Finish(f, slick);
        }

        /// <summary>Vinco escuro descendo pelo meio de um raio.</summary>
        private static void Spine(WheelFrame f, float angle, float inner, float outer)
        {
            float c = Mathf.Cos(angle), s = Mathf.Sin(angle);
            f.canvas.Line(Mathf.RoundToInt(f.center + c * f.rim * inner), Mathf.RoundToInt(f.center + s * f.rim * inner),
                Mathf.RoundToInt(f.center + c * f.rim * outer), Mathf.RoundToInt(f.center + s * f.rim * outer),
                new Color32(140, 144, 152, 255));
        }
    }
}
