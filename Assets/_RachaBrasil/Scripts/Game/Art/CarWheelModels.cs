using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Rodas próprias de cada modelo revisado pela vista de lado: o desenho de cada uma segue a roda da
    /// vista gerada para o carro (número e forma dos raios, cor da face, tamanho do aro), no lugar das
    /// rodas genéricas que esses carros usavam.
    /// </summary>
    public static partial class CarWheelArt
    {
        private static readonly Color32 FaceSilver = new Color32(200, 204, 210, 255);
        private static readonly Color32 LipGrey = new Color32(140, 144, 152, 255);
        private static readonly Color32 NutGrey = new Color32(80, 84, 92, 255);

        /// <summary>
        /// Omegão CD 4.1 1995: roda de liga prateada de quinze raios finos e retos saindo do miolo largo,
        /// com a gravata da Chevrolet na tampa.
        /// </summary>
        public static PixelCanvas OmegaFifteen(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.74f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int spokes = f.fine ? 15 : 5;
            float step = 2f * Mathf.PI / spokes;
            float gap = f.fine ? 0.065f : 0.30f;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Window(f, 0.38f, 0.88f, a + gap, a + step - gap, 0f, Hole);
            }
            Disc(f, 0.36f, new Color32(214, 218, 224, 255));
            if (f.fine)
            {
                Ring(f, 0.36f, new Color32(150, 154, 162, 255));
                Disc(f, 0.20f, new Color32(190, 194, 200, 255));
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.12f), Mathf.FloorToInt(f.center), Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.24f)),
                    Mathf.Max(1, Mathf.RoundToInt(f.k)), new Color32(120, 110, 70, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Mareão Turbo 2005: liga prateada de cinco raios largos, cada um com o vinco no meio, as
        /// janelas em triângulo junto do aro, quatro porcas e a tampinha azul da Fiat.
        /// </summary>
        public static PixelCanvas MareaFiveSplit(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.74f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.93f : 1f, FaceSilver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.36f, 0.88f, a + 0.52f, a + step - 0.52f, a + 0.30f, a + step - 0.30f, Hole);
                if (f.fine) Spine(f, a, 0.40f, 0.86f);
            }
            Disc(f, 0.32f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.20f, f.rim * 0.045f, Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.10f, new Color32(40, 64, 130, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Temprão Turbo 1994: liga prateada de cinco raios curvos, que saem do miolo e entortam até o
        /// aro, as janelas grandes entre eles, quatro porcas e a tampinha azul da Fiat.
        /// </summary>
        public static PixelCanvas TempraFiveCurve(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.72f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.93f : 1f, FaceSilver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Window(f, 0.36f, 0.88f, a + 0.36f, a + step - 0.30f, 0.38f, Hole);
            }
            Disc(f, 0.32f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.20f, f.rim * 0.045f, Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.10f, new Color32(40, 64, 130, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Audizão RS-Dois 1994: roda "Cup" de aro 17, prateada, de cinco raios finos e um pouco curvos,
        /// as janelas grandes entre eles, cinco porcas e a tampa com as argolas da Audi.
        /// </summary>
        public static PixelCanvas Rs2Cup(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.78f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.34f, 0.89f, a + 0.40f, a + step - 0.32f, a + 0.34f, a + step - 0.20f, Hole);
            }
            Disc(f, 0.32f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 5, f.rim * 0.21f, f.rim * 0.045f, -Mathf.PI * 0.5f + Mathf.PI / 5f, NutGrey);
                Disc(f, 0.10f, new Color32(150, 154, 162, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Cento e Quarentinha Rallye 1980: roda de aço prateada com a fileira de furos redondos perto do
        /// aro e o miolo escuro com as quatro porcas.
        /// </summary>
        public static PixelCanvas SteelRoundHoles(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.70f);
            Disc(f, 1f, new Color32(150, 154, 160, 255));
            Disc(f, f.fine ? 0.92f : 1f, new Color32(190, 194, 200, 255));
            Dots(f, f.fine ? 10 : 5, f.rim * 0.68f, f.rim * 0.075f, 0.2f, Hole);
            if (f.fine) Ring(f, 0.52f, new Color32(150, 154, 160, 255));
            Disc(f, 0.36f, new Color32(44, 46, 52, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.22f, f.rim * 0.05f, Mathf.PI * 0.25f, new Color32(170, 174, 180, 255));
                Disc(f, 0.10f, new Color32(26, 26, 30, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Chevettinho S/R 1981: roda esportiva de cinco raios finos prateados sobre o fundo escuro, com o
        /// aro polido e o miolo prateado com a tampinha escura.
        /// </summary>
        public static PixelCanvas SrFiveSpoke(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.70f);
            Disc(f, 1f, new Color32(206, 210, 216, 255));
            Disc(f, f.fine ? 0.92f : 1f, new Color32(176, 180, 188, 255));
            var dark = new Color32(36, 38, 44, 255);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.30f, 0.86f, a + 0.20f, a + step - 0.20f, a + 0.11f, a + step - 0.11f, dark);
            }
            Disc(f, 0.30f, new Color32(190, 194, 200, 255));
            if (f.fine) Disc(f, 0.14f, dark);
            return Finish(f, slick);
        }

        /// <summary>
        /// Dodjão Charger 1975: roda de aço prateada com a fileira de furos ovais, o miolo saltado com as
        /// cinco porcas e a calotinha cromada no centro.
        /// </summary>
        public static PixelCanvas ChargerSteel(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.66f);
            Disc(f, 1f, new Color32(150, 154, 160, 255));
            Disc(f, f.fine ? 0.92f : 1f, new Color32(184, 188, 194, 255));
            int slots = f.fine ? 10 : 5;
            float step = 2f * Mathf.PI / slots;
            for (int i = 0; i < slots; i++)
            {
                float a = i * step;
                if (f.fine) Window(f, 0.56f, 0.74f, a - 0.10f, a + 0.10f, 0f, Hole);
                else Dots(f, 1, f.rim * 0.64f, 0.5f, a, Hole);
            }
            Disc(f, 0.44f, new Color32(204, 208, 214, 255));
            if (f.fine)
            {
                Ring(f, 0.44f, new Color32(140, 144, 150, 255));
                Dots(f, 5, f.rim * 0.30f, f.rim * 0.045f, -Mathf.PI * 0.5f, NutGrey);
                Disc(f, 0.17f, new Color32(236, 240, 244, 255));
            }
            return Finish(f, slick);
        }
    }
}
