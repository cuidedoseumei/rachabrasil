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

        /// <summary>
        /// Civiczão Si 2007: roda de liga de aro 17, prata-escuro, de cinco pares de raios largos, cada par
        /// separado por um rasgo estreito que vai quase até o miolo, as janelas em gota entre os pares,
        /// cinco porcas e o "H" da Honda na tampa.
        /// </summary>
        public static PixelCanvas CivicSiTwin(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.80f);
            var face = new Color32(178, 182, 190, 255);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, face);
            int pairs = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / pairs;
            for (int i = 0; i < pairs; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.40f, 0.89f, a + 0.46f, a + step - 0.46f, a + 0.37f, a + step - 0.37f, Hole);
                if (f.fine) Tapered(f, 0.42f, 0.87f, a - 0.025f, a + 0.025f, a - 0.075f, a + 0.075f, Hole);
            }
            Disc(f, 0.30f, new Color32(196, 200, 208, 255));
            if (f.fine)
            {
                Ring(f, 0.30f, LipGrey);
                Dots(f, 5, f.rim * 0.20f, f.rim * 0.04f, -Mathf.PI * 0.5f + Mathf.PI / 5f, NutGrey);
                Disc(f, 0.10f, new Color32(214, 218, 224, 255));
                int c = Mathf.FloorToInt(f.center), h = Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.07f));
                int t = Mathf.Max(1, Mathf.RoundToInt(f.k));
                var ink = new Color32(40, 44, 52, 255);
                f.canvas.FillRect(c - h, c - h, t, 2 * h, ink);
                f.canvas.FillRect(c + h - t + 1, c - h, t, 2 * h, ink);
                f.canvas.FillRect(c - h, c, 2 * h, t, ink);
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Corollão XEi 2008: roda de liga prateada de aro 16 com dez raios finos e iguais, as janelas
        /// em triângulo abrindo para o aro, cinco porcas e o emblema da Toyota na tampa.
        /// </summary>
        public static PixelCanvas CorollaTenSpoke(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.76f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int spokes = f.fine ? 10 : 5;
            float step = 2f * Mathf.PI / spokes;
            float inGap = f.fine ? 0.21f : 0.30f, outGap = f.fine ? 0.15f : 0.24f;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.36f, 0.89f, a + inGap, a + step - inGap, a + outGap, a + step - outGap, Hole);
            }
            Disc(f, 0.32f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Ring(f, 0.32f, LipGrey);
                Dots(f, 5, f.rim * 0.20f, f.rim * 0.04f, -Mathf.PI * 0.5f, NutGrey);
                Disc(f, 0.10f, new Color32(150, 154, 162, 255));
                Ring(f, 0.07f, new Color32(220, 224, 230, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Dusterzão 4x4 2015: roda de liga cinza-escuro de aro 16 com cinco raios largos e retos, as
        /// janelas em trapézio de borda reta junto do aro, cinco porcas e o losango da Renault na tampa.
        /// </summary>
        public static PixelCanvas DusterFiveGrey(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.70f);
            var face = new Color32(104, 106, 112, 255);
            Disc(f, 1f, new Color32(128, 130, 136, 255));
            Disc(f, f.fine ? 0.93f : 1f, face);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.38f, 0.85f, a + 0.40f, a + step - 0.40f, a + 0.26f, a + step - 0.26f, Hole);
                if (f.fine) Spine(f, a, 0.36f, 0.86f);
            }
            Disc(f, 0.34f, new Color32(116, 118, 124, 255));
            if (f.fine)
            {
                Dots(f, 5, f.rim * 0.22f, f.rim * 0.05f, -Mathf.PI * 0.5f + Mathf.PI / 5f, new Color32(40, 42, 48, 255));
                Disc(f, 0.11f, new Color32(150, 152, 158, 255));
                Dots(f, 1, 0f, f.rim * 0.04f, 0f, new Color32(220, 222, 226, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Etiozinho 1.5 2016: roda de liga prateada de aro 15 com doze raios finos e iguais, as janelas
        /// estreitas abrindo para o aro, quatro porcas e o emblema da Toyota na tampa.
        /// </summary>
        public static PixelCanvas EtiosTwelve(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.74f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int spokes = f.fine ? 12 : 6;
            float step = 2f * Mathf.PI / spokes;
            float inGap = f.fine ? 0.16f : 0.26f, outGap = f.fine ? 0.10f : 0.20f;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.36f, 0.89f, a + inGap, a + step - inGap, a + outGap, a + step - outGap, Hole);
            }
            Disc(f, 0.32f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Ring(f, 0.32f, LipGrey);
                Dots(f, 4, f.rim * 0.20f, f.rim * 0.045f, Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.10f, new Color32(170, 174, 182, 255));
                Ring(f, 0.07f, new Color32(220, 224, 230, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Upzinho TSI 2017: roda de liga prateada de aro 15 com seis pares de raios abrindo em V até o
        /// aro, as janelas entre os pares e a tampa grande escura com o emblema da VW cobrindo as porcas.
        /// </summary>
        public static PixelCanvas UpSixTwin(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.74f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int pairs = f.fine ? 6 : 3;
            float step = 2f * Mathf.PI / pairs;
            for (int i = 0; i < pairs; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.42f, 0.89f, a + 0.29f, a + step - 0.29f, a + 0.23f, a + step - 0.23f, Hole);
                if (f.fine) Tapered(f, 0.52f, 0.86f, a - 0.012f, a + 0.012f, a - 0.05f, a + 0.05f, Hole);
            }
            Disc(f, 0.44f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Disc(f, 0.36f, new Color32(44, 46, 54, 255));
                Disc(f, 0.28f, new Color32(214, 218, 224, 255));
                Disc(f, 0.22f, new Color32(60, 64, 74, 255));
                Disc(f, 0.10f, new Color32(214, 218, 224, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Virtusão TSI 2023: roda de liga diamantada de aro 17 com cinco pares de raios inclinados, um
        /// largo e um fino em cada par, a face polida com o fundo grafite, cinco porcas e o emblema da VW.
        /// </summary>
        public static PixelCanvas VirtusFiveTwin(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.74f);
            var graphite = new Color32(62, 64, 72, 255);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, new Color32(40, 42, 48, 255));
            int pairs = 5;
            float step = 2f * Mathf.PI / pairs;
            for (int i = 0; i < pairs; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.28f, 0.95f, a - 0.12f, a + 0.15f, a - 0.06f, a + 0.27f, graphite);
                Tapered(f, 0.28f, 0.95f, a - 0.12f, a + 0.10f, a - 0.06f, a + 0.20f, FaceSilver);
                if (f.fine)
                {
                    Tapered(f, 0.30f, 0.95f, a - 0.30f, a - 0.20f, a - 0.52f, a - 0.36f, graphite);
                    Tapered(f, 0.30f, 0.95f, a - 0.26f, a - 0.20f, a - 0.46f, a - 0.36f, FaceSilver);
                }
            }
            Disc(f, 0.30f, graphite);
            if (f.fine)
            {
                Dots(f, 5, f.rim * 0.20f, f.rim * 0.035f, -Mathf.PI * 0.5f + Mathf.PI / 5f, NutGrey);
                Disc(f, 0.12f, new Color32(214, 218, 224, 255));
                Ring(f, 0.12f, NutGrey);
                Dots(f, 1, 0f, f.rim * 0.05f, 0f, new Color32(60, 64, 74, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Golzera G4 2006: calota de plástico prateada de aro 13 com dez raios vincados no meio e as
        /// fendas escuras entre eles, o miolo liso com as quatro porcas à mostra e o emblema da VW.
        /// </summary>
        public static PixelCanvas GolG4Hubcap(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.70f);
            var face = new Color32(194, 198, 204, 255);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.95f : 1f, face);
            int spokes = f.fine ? 10 : 5;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                if (f.fine)
                {
                    Tapered(f, 0.48f, 0.88f, a + step * 0.5f - 0.06f, a + step * 0.5f + 0.06f,
                        a + step * 0.5f - 0.11f, a + step * 0.5f + 0.11f, Hole);
                    Tapered(f, 0.46f, 0.92f, a - 0.02f, a + 0.02f, a - 0.04f, a + 0.04f, LipGrey);
                }
                else Dots(f, 1, f.rim * 0.68f, 0.5f, a + step * 0.5f, Hole);
            }
            Disc(f, 0.42f, CapFace);
            if (f.fine)
            {
                Ring(f, 0.42f, LipGrey);
                Dots(f, 4, f.rim * 0.24f, f.rim * 0.045f, -Mathf.PI * 0.5f, NutGrey);
                Disc(f, 0.13f, new Color32(214, 218, 224, 255));
                Ring(f, 0.13f, NutGrey);
                Dots(f, 1, 0f, f.rim * 0.05f, 0f, NutGrey);
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Bêeme M-Três 2022: roda de liga diamantada de aro 19 com cinco raios em Y (cada um abrindo
        /// em dois braços até o aro), a face polida com o fundo grafite, o disco de freio atrás e o
        /// emblema azul e branco da BMW no centro.
        /// </summary>
        public static PixelCanvas M3YSpoke(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.78f);
            var graphite = new Color32(52, 54, 60, 255);
            Disc(f, 1f, FaceSilver);
            Disc(f, f.fine ? 0.95f : 1f, new Color32(60, 62, 68, 255));
            if (f.fine) Ring(f, 0.70f, new Color32(84, 86, 92, 255));
            int spokes = 5;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.20f, 0.60f, a - 0.60f, a + 0.60f, a - 0.30f, a + 0.30f, graphite);
                Tapered(f, 0.20f, 0.60f, a - 0.48f, a + 0.48f, a - 0.21f, a + 0.21f, FaceSilver);
                if (f.fine)
                {
                    Tapered(f, 0.54f, 0.96f, a - 0.20f, a - 0.01f, a - 0.42f, a - 0.14f, graphite);
                    Tapered(f, 0.54f, 0.96f, a + 0.01f, a + 0.20f, a + 0.14f, a + 0.42f, graphite);
                    Tapered(f, 0.54f, 0.96f, a - 0.15f, a - 0.03f, a - 0.36f, a - 0.20f, FaceSilver);
                    Tapered(f, 0.54f, 0.96f, a + 0.03f, a + 0.15f, a + 0.20f, a + 0.36f, FaceSilver);
                }
                else Tapered(f, 0.52f, 0.96f, a - 0.10f, a + 0.10f, a - 0.12f, a + 0.12f, FaceSilver);
            }
            Disc(f, 0.22f, graphite);
            if (f.fine)
            {
                Disc(f, 0.13f, new Color32(30, 30, 34, 255));
                Disc(f, 0.09f, new Color32(232, 236, 240, 255));
                Tapered(f, 0f, 0.09f, 0f, Mathf.PI * 0.5f, 0f, Mathf.PI * 0.5f, new Color32(60, 120, 210, 255));
                Tapered(f, 0f, 0.09f, Mathf.PI, Mathf.PI * 1.5f, Mathf.PI, Mathf.PI * 1.5f, new Color32(60, 120, 210, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Audizão RS-Três 2022: roda grafite fosca de cinco pares de raios finos em V, abertos para fora
        /// e juntos no miolo, com o disco de freio cinza aparecendo atrás e a calota preta com as argolas.
        /// </summary>
        public static PixelCanvas Rs3FiveV(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.80f);
            var gunmetal = new Color32(64, 66, 72, 255);
            var edge = new Color32(104, 106, 112, 255);
            Disc(f, 1f, gunmetal);
            Disc(f, f.fine ? 0.95f : 1f, new Color32(30, 31, 36, 255));
            if (f.fine)
            {
                Disc(f, 0.70f, new Color32(126, 128, 134, 255));
                Ring(f, 0.62f, new Color32(100, 102, 108, 255));
                Disc(f, 0.36f, new Color32(66, 68, 74, 255));
            }
            int pairs = 5;
            float step = 2f * Mathf.PI / pairs;
            for (int i = 0; i < pairs; i++)
            {
                float a = i * step + Mathf.PI * 0.5f;
                if (f.fine)
                {
                    Tapered(f, 0.22f, 0.44f, a - 0.24f, a + 0.24f, a - 0.13f, a + 0.13f, gunmetal);
                    Tapered(f, 0.42f, 0.97f, a - 0.13f, a + 0.01f, a - 0.36f, a - 0.25f, gunmetal);
                    Tapered(f, 0.42f, 0.97f, a - 0.01f, a + 0.13f, a + 0.25f, a + 0.36f, gunmetal);
                    Curve(f, a - 0.35f, 0.22f, 0.42f, 0.95f, edge);
                    Curve(f, a + 0.35f, -0.22f, 0.42f, 0.95f, edge);
                }
                else Tapered(f, 0.20f, 0.97f, a - 0.16f, a + 0.16f, a - 0.18f, a + 0.18f, gunmetal);
            }
            Disc(f, 0.26f, gunmetal);
            if (f.fine)
            {
                Dots(f, 5, f.rim * 0.19f, 0.7f, Mathf.PI * 0.5f + step * 0.5f, new Color32(30, 31, 36, 255));
                Disc(f, 0.13f, new Color32(24, 24, 28, 255));
                var ring = new Color32(214, 218, 224, 255);
                float r = f.rim * 0.035f;
                for (int j = 0; j < 4; j++)
                {
                    float cx = f.center + (j - 1.5f) * r * 1.4f;
                    for (int s = 0; s < 12; s++)
                    {
                        float t = s * 2f * Mathf.PI / 12;
                        f.canvas.SetPixel(Mathf.FloorToInt(cx + Mathf.Cos(t) * r), Mathf.FloorToInt(f.center + Mathf.Sin(t) * r), ring);
                    }
                }
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Porschão Nove-Onze Turbo 2023: roda de cinco pares de raios abertos em V, com a face prateada
        /// e os lados grafite, o disco de freio escuro furado atrás e a calota preta com o brasão dourado.
        /// </summary>
        public static PixelCanvas Turbo992Split(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.78f);
            var graphite = new Color32(70, 72, 78, 255);
            Disc(f, 1f, FaceSilver);
            Disc(f, f.fine ? 0.95f : 1f, new Color32(30, 31, 36, 255));
            if (f.fine)
            {
                Disc(f, 0.72f, new Color32(96, 98, 104, 255));
                Ring(f, 0.64f, new Color32(72, 74, 80, 255));
                Disc(f, 0.36f, new Color32(52, 54, 60, 255));
            }
            int pairs = 5;
            float step = 2f * Mathf.PI / pairs;
            for (int i = 0; i < pairs; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                if (f.fine)
                {
                    Tapered(f, 0.22f, 0.42f, a - 0.24f, a + 0.24f, a - 0.13f, a + 0.13f, graphite);
                    Tapered(f, 0.40f, 0.97f, a - 0.13f, a + 0.01f, a - 0.32f, a - 0.20f, graphite);
                    Tapered(f, 0.40f, 0.97f, a - 0.01f, a + 0.13f, a + 0.20f, a + 0.32f, graphite);
                    Tapered(f, 0.24f, 0.42f, a - 0.16f, a + 0.16f, a - 0.09f, a + 0.09f, FaceSilver);
                    Tapered(f, 0.40f, 0.95f, a - 0.10f, a - 0.02f, a - 0.29f, a - 0.23f, FaceSilver);
                    Tapered(f, 0.40f, 0.95f, a + 0.02f, a + 0.10f, a + 0.23f, a + 0.29f, FaceSilver);
                }
                else Tapered(f, 0.20f, 0.97f, a - 0.16f, a + 0.16f, a - 0.18f, a + 0.18f, FaceSilver);
            }
            Disc(f, 0.24f, graphite);
            if (f.fine)
            {
                Disc(f, 0.16f, new Color32(24, 24, 28, 255));
                Disc(f, 0.09f, new Color32(200, 164, 64, 255));
                Disc(f, 0.04f, new Color32(150, 44, 34, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Godzilla GT-Erre 2020: roda grafite de cinco raios grossos que saem do miolo e se abrem em
        /// quinze pontas no aro (cada raio em V, mais um braço fino que encontra o do vizinho), com o
        /// disco de freio escuro atrás e a calota com o emblema da Nissan.
        /// </summary>
        public static PixelCanvas GtrFifteen(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.80f);
            var gunmetal = new Color32(66, 68, 74, 255);
            var edge = new Color32(108, 110, 116, 255);
            Disc(f, 1f, gunmetal);
            Disc(f, f.fine ? 0.95f : 1f, new Color32(28, 29, 34, 255));
            if (f.fine)
            {
                Disc(f, 0.72f, new Color32(86, 88, 94, 255));
                Ring(f, 0.64f, new Color32(64, 66, 72, 255));
                Disc(f, 0.36f, new Color32(48, 50, 56, 255));
            }
            int stems = 5;
            float step = 2f * Mathf.PI / stems;
            for (int i = 0; i < stems; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                if (f.fine)
                {
                    Tapered(f, 0.20f, 0.46f, a - 0.30f, a + 0.30f, a - 0.15f, a + 0.15f, gunmetal);
                    Tapered(f, 0.42f, 0.97f, a - 0.12f, a + 0.01f, a - 0.37f, a - 0.26f, gunmetal);
                    Tapered(f, 0.42f, 0.97f, a - 0.01f, a + 0.12f, a + 0.26f, a + 0.37f, gunmetal);
                    Tapered(f, 0.42f, 0.97f, a - 0.16f, a - 0.09f, a - 0.66f, a - 0.60f, gunmetal);
                    Tapered(f, 0.42f, 0.97f, a + 0.09f, a + 0.16f, a + 0.60f, a + 0.66f, gunmetal);
                    Curve(f, a - 0.31f, 0.25f, 0.46f, 0.95f, edge);
                    Curve(f, a + 0.31f, -0.25f, 0.46f, 0.95f, edge);
                }
                else Tapered(f, 0.20f, 0.97f, a - 0.18f, a + 0.18f, a - 0.20f, a + 0.20f, gunmetal);
            }
            Disc(f, 0.22f, gunmetal);
            if (f.fine)
            {
                Dots(f, 5, f.rim * 0.17f, 0.7f, Mathf.PI * 0.5f, new Color32(28, 29, 34, 255));
                Disc(f, 0.12f, new Color32(30, 30, 34, 255));
                Ring(f, 0.10f, Chrome);
                Tapered(f, 0f, 0.10f, -0.25f, 0.25f, -0.25f, 0.25f, Chrome);
                Tapered(f, 0f, 0.10f, Mathf.PI - 0.25f, Mathf.PI + 0.25f, Mathf.PI - 0.25f, Mathf.PI + 0.25f, Chrome);
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Karmanguinha TC 1972: roda de aço pintada de prata com a borda mais escura, a fileira de dez
        /// furos compridos deitados perto do aro e a calota cromada em cúpula com o emblema da VW no meio.
        /// </summary>
        public static PixelCanvas KarmannSteelDome(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.69f);
            Disc(f, 1f, new Color32(146, 150, 158, 255));
            Disc(f, f.fine ? 0.93f : 1f, new Color32(198, 202, 208, 255));
            int slots = f.fine ? 10 : 5;
            float step = 2f * Mathf.PI / slots;
            for (int i = 0; i < slots; i++)
            {
                float a = i * step + Mathf.PI * 0.5f;
                if (f.fine) Window(f, 0.765f, 0.835f, a - 0.10f, a + 0.10f, 0f, Hole);
                else Dots(f, 1, f.rim * 0.80f, 0.5f, a, Hole);
            }
            Disc(f, 0.63f, ChromeDark);
            Disc(f, 0.59f, Chrome);
            if (f.fine)
            {
                Window(f, 0.26f, 0.50f, Mathf.PI * 0.55f, Mathf.PI * 0.85f, 0f, ChromeLight);
                Disc(f, 0.21f, ChromeDark);
                Disc(f, 0.16f, Chrome);
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Espezão Dois (SP2 1973): roda de aço pintada de prata, a fileira de dez furos compridos perto do
        /// aro e o miolo estampado à mostra, sem calota: oito nervuras em volta das quatro porcas e a
        /// tampinha do cubo no centro.
        /// </summary>
        public static PixelCanvas Sp2SteelHub(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.67f);
            Disc(f, 1f, new Color32(146, 150, 158, 255));
            Disc(f, f.fine ? 0.93f : 1f, new Color32(190, 194, 200, 255));
            int slots = f.fine ? 10 : 5;
            float step = 2f * Mathf.PI / slots;
            for (int i = 0; i < slots; i++)
            {
                float a = i * step + Mathf.PI * 0.5f;
                if (f.fine) Window(f, 0.745f, 0.855f, a - 0.11f, a + 0.11f, 0f, Hole);
                else Dots(f, 1, f.rim * 0.80f, 0.5f, a, Hole);
            }
            if (f.fine)
            {
                Disc(f, 0.60f, new Color32(150, 154, 162, 255));
                Disc(f, 0.56f, new Color32(132, 136, 144, 255));
                for (int i = 0; i < 8; i++)
                {
                    float a = i * Mathf.PI / 4f + Mathf.PI / 8f;
                    Window(f, 0.26f, 0.53f, a - 0.12f, a + 0.12f, 0f, new Color32(214, 218, 224, 255));
                }
                Disc(f, 0.25f, new Color32(132, 136, 144, 255));
                Dots(f, 4, f.rim * 0.33f, f.rim * 0.06f, Mathf.PI * 0.25f, new Color32(70, 72, 80, 255));
                Disc(f, 0.15f, Chrome);
                Disc(f, 0.07f, ChromeDark);
            }
            else
            {
                Disc(f, 0.30f, new Color32(150, 154, 162, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Corcelão GT 1973: roda esportiva de quatro raios largos em X, aro prateado, as janelas escuras
        /// entre os raios com as porcas aparecendo e o miolo com a tampinha escura.
        /// </summary>
        public static PixelCanvas CorcelGtFourSpoke(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.66f);
            var silver = new Color32(188, 192, 198, 255);
            Disc(f, 1f, new Color32(150, 154, 162, 255));
            Disc(f, f.fine ? 0.92f : 1f, silver);
            Disc(f, f.fine ? 0.84f : 0.80f, new Color32(30, 32, 38, 255));
            for (int i = 0; i < 4; i++)
            {
                float a = Mathf.PI * 0.25f + i * Mathf.PI * 0.5f;
                Window(f, 0.18f, f.fine ? 0.86f : 0.82f, a - 0.22f, a + 0.22f, 0f, silver);
                if (f.fine) Window(f, 0.30f, 0.84f, a - 0.22f, a - 0.14f, 0f, new Color32(150, 154, 162, 255));
            }
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.46f, f.rim * 0.06f, 0f, new Color32(150, 154, 162, 255));
                Disc(f, 0.30f, silver);
                Disc(f, 0.20f, ChromeDark);
                Disc(f, 0.13f, new Color32(50, 52, 58, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Passatão TS 1976: roda de aço pintada de prata com a fileira de doze furos retangulares, o
        /// miolo saltado à mostra com as quatro porcas e a tampinha escura do cubo no centro.
        /// </summary>
        public static PixelCanvas PassatSteelHub(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.70f);
            Disc(f, 1f, new Color32(146, 150, 158, 255));
            Disc(f, f.fine ? 0.92f : 1f, new Color32(192, 196, 202, 255));
            int slots = f.fine ? 12 : 6;
            float step = 2f * Mathf.PI / slots;
            for (int i = 0; i < slots; i++)
            {
                float a = i * step + Mathf.PI * 0.5f;
                if (f.fine) Window(f, 0.66f, 0.82f, a - 0.11f, a + 0.11f, 0f, Hole);
                else Dots(f, 1, f.rim * 0.74f, 0.5f, a, Hole);
            }
            if (f.fine)
            {
                Disc(f, 0.48f, new Color32(150, 154, 162, 255));
                Disc(f, 0.44f, new Color32(204, 208, 214, 255));
                Dots(f, 4, f.rim * 0.30f, f.rim * 0.06f, Mathf.PI * 0.25f, new Color32(120, 124, 132, 255));
                Disc(f, 0.16f, new Color32(40, 42, 48, 255));
            }
            else
            {
                Disc(f, 0.30f, new Color32(150, 154, 162, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Landauzão V8 1976: pneu de faixa branca e a calota cheia cromada, com a coroa de aletas escuras
        /// em volta, o meio liso e o emblema oval escuro no centro.
        /// </summary>
        public static PixelCanvas LandauFinCap(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.66f);
            if (!slick)
            {
                f.canvas.FillCircle(f.center, f.center, f.radius * 0.79f, new Color32(226, 222, 204, 255));
                f.canvas.FillCircle(f.center, f.center, f.radius * 0.715f, Rubber);
            }
            Disc(f, 1f, ChromeDark);
            Disc(f, 0.95f, Chrome);
            if (f.fine)
            {
                Disc(f, 0.90f, new Color32(62, 66, 74, 255));
                int fins = f.k >= 2f ? 36 : 18;
                float step = 2f * Mathf.PI / fins;
                for (int i = 0; i < fins; i++)
                {
                    float a = i * step;
                    Window(f, 0.70f, 0.90f, a, a + step * 0.45f, 0f, new Color32(176, 180, 188, 255));
                }
                Disc(f, 0.70f, new Color32(164, 168, 176, 255));
                Disc(f, 0.66f, new Color32(206, 210, 216, 255));
                Window(f, 0.30f, 0.62f, Mathf.PI * 1.10f, Mathf.PI * 1.45f, 0f, new Color32(232, 236, 240, 255));
                Disc(f, 0.24f, ChromeDark);
                Disc(f, 0.18f, new Color32(40, 42, 50, 255));
                Disc(f, 0.08f, new Color32(150, 154, 162, 255));
            }
            else
            {
                Disc(f, 0.80f, new Color32(120, 124, 132, 255));
                Disc(f, 0.62f, new Color32(206, 210, 216, 255));
                Disc(f, 0.22f, new Color32(40, 42, 50, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Puminha GTE 1976: roda de liga com a borda prateada larga, seis raios pretos de bordas prateadas,
        /// o freio aparecendo nas janelas e o miolo prateado com as quatro porcas e o emblema escuro.
        /// </summary>
        public static PixelCanvas PumaSixSpoke(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.66f);
            var silver = new Color32(176, 178, 184, 255);
            var dark = new Color32(30, 30, 34, 255);
            Disc(f, 1f, new Color32(136, 138, 146, 255));
            Disc(f, f.fine ? 0.95f : 1f, silver);
            Disc(f, 0.86f, dark);
            if (f.fine)
            {
                Disc(f, 0.72f, new Color32(72, 72, 78, 255));
                Disc(f, 0.56f, dark);
            }
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                Window(f, 0.36f, 0.88f, a - 0.27f, a + 0.27f, 0f, silver);
                if (f.fine) Window(f, 0.42f, 0.84f, a - 0.21f, a + 0.21f, 0f, new Color32(26, 26, 30, 255));
            }
            Disc(f, 0.40f, silver);
            if (f.fine)
            {
                Disc(f, 0.36f, new Color32(150, 152, 158, 255));
                Dots(f, 4, f.rim * 0.26f, f.rim * 0.05f, Mathf.PI * 0.25f, new Color32(96, 98, 106, 255));
                Disc(f, 0.15f, silver);
                Disc(f, 0.11f, new Color32(40, 40, 46, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Pumão GTB 1978: roda de liga com a borda prateada, cinco raios finos um pouco torcidos, o fundo
        /// escuro e o miolo prateado com as cinco porcas do Opala e o emblema no centro.
        /// </summary>
        public static PixelCanvas PumaGtbFiveSpoke(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.67f);
            var silver = new Color32(178, 180, 186, 255);
            Disc(f, 1f, new Color32(136, 138, 146, 255));
            Disc(f, f.fine ? 0.95f : 1f, silver);
            Disc(f, 0.88f, new Color32(30, 30, 34, 255));
            for (int i = 0; i < 5; i++)
            {
                float a = -Mathf.PI * 0.5f + i * 2f * Mathf.PI / 5f;
                Window(f, 0.36f, 0.90f, a - 0.11f, a + 0.11f, 0.14f, silver);
            }
            Disc(f, 0.40f, silver);
            if (f.fine)
            {
                Disc(f, 0.36f, new Color32(150, 152, 158, 255));
                Dots(f, 5, f.rim * 0.25f, f.rim * 0.05f, -Mathf.PI * 0.5f, new Color32(96, 98, 106, 255));
                Disc(f, 0.13f, silver);
                Disc(f, 0.09f, new Color32(40, 40, 46, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Santa Matildona 4.1 1978: roda de liga prateada de quinze raios finos e retos, a borda prateada,
        /// o miolo largo com as cinco porcas do Opala e a tampinha escura no centro.
        /// </summary>
        public static PixelCanvas SantaMatildeFifteen(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.67f);
            var silver = new Color32(184, 186, 192, 255);
            Disc(f, 1f, new Color32(138, 140, 148, 255));
            Disc(f, f.fine ? 0.94f : 1f, silver);
            int spokes = f.fine ? 15 : 5;
            float step = 2f * Mathf.PI / spokes;
            float gap = f.fine ? 0.07f : 0.30f;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Window(f, 0.42f, 0.88f, a + gap, a + step - gap, 0f, new Color32(30, 30, 34, 255));
            }
            Disc(f, 0.42f, silver);
            if (f.fine)
            {
                Disc(f, 0.37f, new Color32(160, 162, 168, 255));
                Dots(f, 5, f.rim * 0.25f, f.rim * 0.05f, -Mathf.PI * 0.5f, new Color32(96, 98, 106, 255));
                Disc(f, 0.12f, new Color32(70, 72, 80, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Corcelão II GT 1980: roda preta com o aro cromado por fora, o anel cromado no meio, seis raios
        /// prateados saindo da tampa central com o oval da Ford e os parafusos entre os raios.
        /// </summary>
        public static PixelCanvas CorcelIiGtSixSpoke(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.66f);
            var black = new Color32(26, 26, 30, 255);
            var silver = new Color32(184, 186, 192, 255);
            Disc(f, 1f, ChromeDark);
            Disc(f, f.fine ? 0.96f : 1f, Chrome);
            Disc(f, 0.87f, black);
            if (f.fine)
            {
                Disc(f, 0.68f, Chrome);
                Disc(f, 0.63f, black);
            }
            for (int i = 0; i < 6; i++)
            {
                float a = -Mathf.PI * 0.5f + i * Mathf.PI / 3f;
                Window(f, 0.22f, f.fine ? 0.65f : 0.80f, a - 0.13f, a + 0.13f, 0f, silver);
            }
            Disc(f, 0.27f, Chrome);
            if (f.fine)
            {
                Dots(f, 6, f.rim * 0.47f, f.rim * 0.045f, -Mathf.PI * 0.5f + Mathf.PI / 6f, silver);
                Disc(f, 0.17f, new Color32(40, 56, 104, 255));
                Disc(f, 0.08f, new Color32(150, 160, 190, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Ogginho CSS 1984: roda de aço prateada com a borda polida, o anel de dezesseis furos ovais, o
        /// miolo com as nervuras, as quatro porcas e a tampinha preta no meio.
        /// </summary>
        public static PixelCanvas OggiSteelHoles(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.68f);
            var steel = new Color32(178, 182, 188, 255);
            var steelDark = new Color32(128, 132, 140, 255);
            var steelLight = new Color32(206, 210, 216, 255);
            Disc(f, 1f, steelDark);
            Disc(f, f.fine ? 0.95f : 1f, steelLight);
            Disc(f, 0.86f, steel);
            if (f.fine)
            {
                for (int i = 0; i < 16; i++)
                {
                    float a = -Mathf.PI * 0.5f + i * Mathf.PI / 8f;
                    Window(f, 0.56f, 0.80f, a - 0.11f, a + 0.11f, 0f, Hole);
                }
                Ring(f, 0.47f, steelDark);
                Disc(f, 0.45f, steelLight);
                Dots(f, 4, f.rim * 0.30f, f.rim * 0.065f, -Mathf.PI * 0.25f, steelDark);
                Disc(f, 0.15f, new Color32(26, 26, 30, 255));
            }
            else
            {
                Dots(f, 8, f.rim * 0.68f, f.rim * 0.08f, -Mathf.PI * 0.5f, Hole);
                Disc(f, 0.18f, new Color32(26, 26, 30, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Passatão GTS Pointer 1984: roda de liga prateada de dez raios em cinco pares, com a borda polida,
        /// o anel prateado do miolo, o fundo escuro com as quatro porcas e a tampinha escura no meio.
        /// </summary>
        public static PixelCanvas PointerTenSpoke(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.69f);
            var silver = new Color32(176, 180, 186, 255);
            var silverDark = new Color32(122, 126, 134, 255);
            var black = new Color32(24, 24, 28, 255);
            Disc(f, 1f, silverDark);
            Disc(f, f.fine ? 0.95f : 1f, new Color32(204, 208, 214, 255));
            Disc(f, 0.90f, black);
            int pairs = 5;
            for (int i = 0; i < pairs; i++)
            {
                float a = -Mathf.PI * 0.5f + i * 2f * Mathf.PI / pairs;
                if (f.fine)
                {
                    Window(f, 0.44f, 0.92f, a - 0.27f, a - 0.11f, 0f, silver);
                    Window(f, 0.44f, 0.92f, a + 0.11f, a + 0.27f, 0f, silver);
                }
                else Window(f, 0.40f, 0.92f, a - 0.20f, a + 0.20f, 0f, silver);
            }
            Disc(f, 0.49f, silver);
            if (f.fine)
            {
                Ring(f, 0.49f, silverDark);
                Disc(f, 0.36f, new Color32(62, 64, 70, 255));
                Dots(f, 4, f.rim * 0.26f, f.rim * 0.055f, -Mathf.PI * 0.5f, black);
                Disc(f, 0.14f, new Color32(36, 36, 40, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Escortão XR3 1984: roda de liga prateada de quatro furos redondos grandes com a borda saltada,
        /// a borda polida, as quatro porcas para dentro dos furos e a tampa central com o oval da Ford.
        /// </summary>
        public static PixelCanvas Xr3FourHole(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.70f);
            var silver = new Color32(178, 182, 188, 255);
            var silverDark = new Color32(122, 126, 134, 255);
            var silverLight = new Color32(212, 216, 222, 255);
            Disc(f, 1f, silverDark);
            Disc(f, f.fine ? 0.95f : 1f, silverLight);
            Disc(f, 0.90f, silver);
            if (f.fine)
            {
                Ring(f, 0.90f, silverDark);
                Dots(f, 4, f.rim * 0.56f, f.rim * 0.29f, Mathf.PI * 0.25f, silverLight);
                Dots(f, 4, f.rim * 0.57f, f.rim * 0.21f, Mathf.PI * 0.25f, Hole);
                Dots(f, 4, f.rim * 0.29f, f.rim * 0.065f, Mathf.PI * 0.25f, silverDark);
                Disc(f, 0.19f, silverDark);
                Disc(f, 0.16f, silverLight);
                Disc(f, 0.07f, new Color32(40, 56, 104, 255));
            }
            else
            {
                Dots(f, 4, f.rim * 0.56f, f.rim * 0.20f, Mathf.PI * 0.25f, Hole);
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Miurão Saga 1986: roda de liga prateada de vinte raios finos sobre o fundo escuro, com a borda
        /// polida, o miolo liso com as quatro porcas e a tampinha no meio.
        /// </summary>
        public static PixelCanvas SagaTwentySpoke(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.675f);
            var silver = new Color32(176, 180, 186, 255);
            var silverDark = new Color32(120, 124, 132, 255);
            var silverLight = new Color32(206, 210, 216, 255);
            Disc(f, 1f, silverDark);
            Disc(f, f.fine ? 0.95f : 1f, silverLight);
            Disc(f, 0.88f, new Color32(30, 30, 34, 255));
            int spokes = f.fine ? 20 : 10;
            float step = 2f * Mathf.PI / spokes;
            float half = f.fine ? 0.05f : 0.10f;
            for (int i = 0; i < spokes; i++)
            {
                float a = -Mathf.PI * 0.5f + i * step;
                Window(f, 0.38f, 0.89f, a - half, a + half, 0f, silver);
            }
            Disc(f, 0.42f, silver);
            if (f.fine)
            {
                Ring(f, 0.42f, silverDark);
                Dots(f, 4, f.rim * 0.28f, f.rim * 0.06f, -Mathf.PI * 0.5f, new Color32(40, 40, 46, 255));
                Disc(f, 0.13f, silverLight);
                Disc(f, 0.05f, silverDark);
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Monzão S/R 1987: roda de disco prateado com quatro pares de rasgos pretos em curva que formam
        /// um X, a borda polida e o miolo liso com a gravata da Chevrolet.
        /// </summary>
        public static PixelCanvas MonzaSrX(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.68f);
            var silver = new Color32(184, 188, 194, 255);
            var silverDark = new Color32(122, 126, 134, 255);
            Disc(f, 1f, silverDark);
            Disc(f, f.fine ? 0.95f : 1f, new Color32(210, 214, 220, 255));
            Disc(f, 0.90f, silver);
            for (int i = 0; i < 4; i++)
            {
                float c = -Mathf.PI * 0.5f + i * Mathf.PI * 0.5f;
                if (f.fine)
                {
                    Window(f, 0.62f, 0.86f, c - 0.70f, c - 0.40f, 0.18f, Hole);
                    Window(f, 0.40f, 0.64f, c - 0.56f, c - 0.18f, 0.19f, Hole);
                    Window(f, 0.62f, 0.86f, c + 0.40f, c + 0.70f, -0.18f, Hole);
                    Window(f, 0.40f, 0.64f, c + 0.18f, c + 0.56f, -0.19f, Hole);
                }
                else Window(f, 0.40f, 0.86f, c + Mathf.PI * 0.25f - 0.15f, c + Mathf.PI * 0.25f + 0.15f, 0f, Hole);
            }
            if (f.fine)
            {
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.13f), Mathf.FloorToInt(f.center), Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.26f)),
                    Mathf.Max(1, Mathf.RoundToInt(f.k)), new Color32(96, 100, 108, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Santanão GLS 2000 1988: roda de liga prateada de malha cruzada, dezesseis raios que se abrem em V
        /// e se cruzam até o aro, o miolo liso com as quatro porcas e a tampa escura com o logo da VW.
        /// </summary>
        public static PixelCanvas SantanaCrossLace(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.69f);
            var silver = new Color32(190, 194, 200, 255);
            Disc(f, 1f, new Color32(126, 130, 138, 255));
            Disc(f, f.fine ? 0.95f : 1f, new Color32(212, 216, 222, 255));
            Disc(f, 0.89f, new Color32(34, 34, 40, 255));
            if (f.fine)
            {
                for (int i = 0; i < 16; i++)
                {
                    float a = i * Mathf.PI / 8f;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float b = a + side * 0.30f;
                        f.canvas.Line(Mathf.RoundToInt(f.center + Mathf.Cos(a) * f.rim * 0.34f),
                            Mathf.RoundToInt(f.center + Mathf.Sin(a) * f.rim * 0.34f),
                            Mathf.RoundToInt(f.center + Mathf.Cos(b) * f.rim * 0.89f),
                            Mathf.RoundToInt(f.center + Mathf.Sin(b) * f.rim * 0.89f), silver);
                    }
                }
            }
            else
            {
                for (int i = 0; i < 6; i++) Window(f, 0.36f, 0.88f, i * 1.0472f + 0.15f, i * 1.0472f + 0.90f, 0f, silver);
            }
            Disc(f, 0.36f, silver);
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.25f, f.rim * 0.05f, -Mathf.PI * 0.5f, new Color32(60, 62, 70, 255));
                Disc(f, 0.15f, new Color32(40, 42, 50, 255));
                Disc(f, 0.10f, new Color32(150, 154, 162, 255));
                Disc(f, 0.06f, new Color32(40, 42, 50, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Opalão Diplomata SE 1988: roda de liga prateada de vinte raios largos com as frestas escuras,
        /// a borda polida, o miolo liso com as cinco porcas e a gravata da Chevrolet no meio.
        /// </summary>
        public static PixelCanvas DiplomataTwenty(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.695f);
            var silver = new Color32(186, 190, 196, 255);
            Disc(f, 1f, new Color32(124, 128, 136, 255));
            Disc(f, f.fine ? 0.95f : 1f, new Color32(212, 216, 222, 255));
            Disc(f, 0.90f, silver);
            int spokes = f.fine ? 20 : 8;
            float step = 2f * Mathf.PI / spokes;
            float half = f.fine ? 0.045f : 0.16f;
            for (int i = 0; i < spokes; i++)
            {
                float a = -Mathf.PI * 0.5f + (i + 0.5f) * step;
                Window(f, 0.42f, 0.88f, a - half, a + half, 0f, Hole);
            }
            Disc(f, 0.42f, silver);
            if (f.fine)
            {
                Ring(f, 0.42f, new Color32(140, 144, 152, 255));
                Dots(f, 5, f.rim * 0.28f, f.rim * 0.055f, -Mathf.PI * 0.5f, new Color32(50, 52, 58, 255));
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.11f), Mathf.FloorToInt(f.center), Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.22f)),
                    Mathf.Max(1, Mathf.RoundToInt(f.k)), new Color32(110, 114, 122, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Paratizona GLS 1988: roda de liga prateada com oito pares de raios em V que se abrem para a borda,
        /// o miolo liso com as quatro porcas e a calota pequena da Volkswagen.
        /// </summary>
        public static PixelCanvas ParatiEightPair(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.69f);
            var silver = new Color32(192, 196, 202, 255);
            Disc(f, 1f, new Color32(126, 130, 138, 255));
            Disc(f, f.fine ? 0.95f : 1f, new Color32(214, 218, 224, 255));
            Disc(f, 0.89f, new Color32(34, 34, 40, 255));
            for (int i = 0; i < 8; i++)
            {
                float c = -Mathf.PI * 0.5f + i * Mathf.PI * 0.25f;
                if (f.fine)
                {
                    Window(f, 0.36f, 0.90f, c + 0.05f, c + 0.25f, -0.06f, silver);
                    Window(f, 0.36f, 0.90f, c - 0.25f, c - 0.05f, 0.06f, silver);
                }
                else
                {
                    Window(f, 0.34f, 0.90f, c - 0.20f, c + 0.20f, 0f, silver);
                }
            }
            Disc(f, 0.38f, silver);
            if (f.fine)
            {
                Ring(f, 0.38f, new Color32(150, 154, 162, 255));
                Dots(f, 4, f.rim * 0.23f, f.rim * 0.05f, -Mathf.PI * 0.5f, new Color32(56, 58, 66, 255));
                Disc(f, 0.13f, new Color32(40, 42, 50, 255));
                Disc(f, 0.09f, new Color32(176, 180, 188, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Monzão Classic SE 1991: roda de liga prateada de face lisa com dezesseis janelas perto da borda,
        /// o miolo com as quatro porcas num rebaixo e a gravata da Chevrolet no meio.
        /// </summary>
        public static PixelCanvas MonzaClassicSixteen(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.65f);
            var silver = new Color32(194, 198, 204, 255);
            Disc(f, 1f, new Color32(126, 130, 138, 255));
            Disc(f, f.fine ? 0.95f : 1f, new Color32(214, 218, 224, 255));
            Disc(f, 0.91f, silver);
            int windows = f.fine ? 16 : 8;
            float step = 2f * Mathf.PI / windows;
            float half = f.fine ? 0.135f : 0.22f;
            for (int i = 0; i < windows; i++)
            {
                float a = -Mathf.PI * 0.5f + i * step;
                Window(f, 0.50f, 0.875f, a - half, a + half, 0f, new Color32(38, 38, 44, 255));
                if (f.fine) Window(f, 0.50f, 0.56f, a - half * 0.85f, a + half * 0.85f, 0f, new Color32(96, 98, 106, 255));
            }
            if (f.fine)
            {
                Ring(f, 0.33f, new Color32(150, 154, 162, 255));
                Dots(f, 4, f.rim * 0.27f, f.rim * 0.06f, -Mathf.PI * 0.5f, new Color32(50, 52, 58, 255));
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.10f), Mathf.FloorToInt(f.center), Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.20f)),
                    Mathf.Max(1, Mathf.RoundToInt(f.k)), new Color32(120, 124, 132, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Veronão GLX 1993: roda de liga prateada de dezoito raios finos, a calota grande e lisa no meio e o
        /// oval azul da Ford.
        /// </summary>
        public static PixelCanvas VeronaEighteen(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.675f);
            var silver = new Color32(194, 198, 204, 255);
            Disc(f, 1f, new Color32(126, 130, 138, 255));
            Disc(f, f.fine ? 0.95f : 1f, new Color32(214, 218, 224, 255));
            Disc(f, 0.89f, new Color32(34, 34, 40, 255));
            int spokes = f.fine ? 18 : 8;
            float step = 2f * Mathf.PI / spokes;
            float half = f.fine ? 0.085f : 0.16f;
            for (int i = 0; i < spokes; i++)
            {
                float a = -Mathf.PI * 0.5f + i * step;
                Window(f, 0.40f, 0.90f, a - half, a + half, 0f, silver);
            }
            Disc(f, 0.42f, silver);
            if (f.fine)
            {
                Ring(f, 0.42f, new Color32(150, 154, 162, 255));
                var blue = new Color32(36, 58, 120, 255);
                float h = f.rim * 0.08f;
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.10f), Mathf.FloorToInt(f.center - h), Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.20f)),
                    Mathf.Max(1, Mathf.RoundToInt(h * 2f)), blue);
                f.canvas.FillCircle(f.center - f.rim * 0.10f, f.center, h, blue);
                f.canvas.FillCircle(f.center + f.rim * 0.10f, f.center, h, blue);
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Uninho Turbo 1994: roda de liga prateada de cinco raios largos e curvos com as janelas pequenas, as
        /// quatro porcas e a calota azul da Fiat.
        /// </summary>
        public static PixelCanvas UnoTurboFiveCurve(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.69f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.93f : 1f, FaceSilver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Window(f, 0.42f, 0.86f, a + 0.38f, a + step - 0.34f, 0.32f, Hole);
            }
            Disc(f, 0.34f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.24f, f.rim * 0.05f, Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.11f, new Color32(40, 64, 130, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Vectrão GSi 1994: roda de liga prateada em leque com oito janelas em triângulo que giram para o
        /// mesmo lado, largas junto da borda e finas no miolo, as quatro porcas e a gravata cinza da Chevrolet.
        /// </summary>
        public static PixelCanvas VectraGsiEight(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.695f);
            var silver = new Color32(198, 202, 208, 255);
            Disc(f, 1f, new Color32(126, 130, 138, 255));
            Disc(f, f.fine ? 0.94f : 1f, silver);
            int windows = f.fine ? 8 : 4;
            float step = 2f * Mathf.PI / windows;
            for (int i = 0; i < windows; i++)
            {
                float a = -Mathf.PI * 0.5f + i * step;
                if (f.fine) Tapered(f, 0.40f, 0.88f, a - 0.56f, a - 0.40f, a - 0.12f, a + 0.38f, Hole);
                else Window(f, 0.44f, 0.88f, a, a + 0.6f, -0.4f, Hole);
            }
            Disc(f, 0.34f, silver);
            if (f.fine)
            {
                Ring(f, 0.34f, new Color32(160, 164, 172, 255));
                Dots(f, 4, f.rim * 0.22f, f.rim * 0.055f, Mathf.PI * 0.25f, new Color32(50, 52, 58, 255));
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.09f), Mathf.FloorToInt(f.center), Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.18f)),
                    Mathf.Max(1, Mathf.RoundToInt(f.k)), new Color32(140, 144, 152, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Pointerzão GTI 1994: roda de liga prateada de cinco raios largos com as janelas em triângulo de borda
        /// curva, as quatro porcas e a calota escura com o VW.
        /// </summary>
        public static PixelCanvas PointerGtiFive(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.69f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.42f, 0.88f, a + 0.62f, a + step - 0.58f, a + 0.30f, a + step - 0.26f, Hole);
            }
            Disc(f, 0.34f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.23f, f.rim * 0.05f, -Mathf.PI * 0.5f, NutGrey);
                Disc(f, 0.13f, new Color32(60, 62, 70, 255));
                Disc(f, 0.08f, new Color32(176, 180, 188, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Paliozinho 16V 1997: roda de liga prateada com oito pares de raios finos em V que se abrem para a
        /// borda, as quatro porcas e a calota azul da Fiat.
        /// </summary>
        public static PixelCanvas PalioEightPair(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.678f);
            var silver = new Color32(196, 200, 206, 255);
            Disc(f, 1f, new Color32(126, 130, 138, 255));
            Disc(f, f.fine ? 0.95f : 1f, new Color32(214, 218, 224, 255));
            Disc(f, 0.90f, new Color32(34, 34, 40, 255));
            for (int i = 0; i < 8; i++)
            {
                float c = -Mathf.PI * 0.5f + i * Mathf.PI * 0.25f;
                if (f.fine)
                {
                    Window(f, 0.36f, 0.91f, c + 0.09f, c + 0.24f, -0.10f, silver);
                    Window(f, 0.36f, 0.91f, c - 0.24f, c - 0.09f, 0.10f, silver);
                }
                else
                {
                    Window(f, 0.36f, 0.91f, c - 0.20f, c + 0.20f, 0f, silver);
                }
            }
            Disc(f, 0.38f, silver);
            if (f.fine)
            {
                Ring(f, 0.38f, new Color32(150, 154, 162, 255));
                Dots(f, 4, f.rim * 0.25f, f.rim * 0.055f, -Mathf.PI * 0.5f, new Color32(56, 58, 66, 255));
                Disc(f, 0.12f, new Color32(40, 64, 130, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Astrinha GSi 2003: roda de liga prateada aro 16 de cinco raios finos, um pouco torcidos, com as
        /// janelas grandes em triângulo, as quatro porcas e a calota com a gravata da Chevrolet.
        /// </summary>
        public static PixelCanvas AstraGsiFive(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.725f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.36f, 0.89f, a + 0.54f, a + step - 0.54f, a + 0.24f, a + step - 0.16f, Hole);
            }
            Disc(f, 0.30f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.20f, f.rim * 0.045f, Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.11f, new Color32(176, 180, 188, 255));
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.08f), Mathf.FloorToInt(f.center), Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.16f)),
                    Mathf.Max(1, Mathf.RoundToInt(f.k)), new Color32(140, 144, 152, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Golfão GTI 2003: roda de liga prateada de raios cruzados, dez raios que se abrem em Y no meio e
        /// encontram os vizinhos perto do aro formando a trama fina de janelas, o miolo com cinco porcas e a
        /// tampa da VW.
        /// </summary>
        public static PixelCanvas GolfGtiCross(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.70f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.93f : 1f, FaceSilver);
            if (f.fine)
            {
                Disc(f, 0.88f, Hole);
                int groups = 10;
                float step = 2f * Mathf.PI / groups;
                float w = Mathf.Max(0.8f, f.rim * 0.042f);
                for (int i = 0; i < groups; i++)
                {
                    float a = i * step - Mathf.PI * 0.5f;
                    Bar(f, 0.33f, a, 0.58f, a, w * 1.2f, FaceSilver);
                    Bar(f, 0.58f, a, 0.90f, a - 0.22f, w, FaceSilver);
                    Bar(f, 0.58f, a, 0.90f, a + 0.22f, w, FaceSilver);
                }
            }
            else
            {
                for (int i = 0; i < 6; i++) Window(f, 0.36f, 0.88f, i * 1.0472f + 0.25f, i * 1.0472f + 0.80f, 0f, Hole);
            }
            Disc(f, 0.35f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 5, f.rim * 0.23f, f.rim * 0.04f, -Mathf.PI * 0.5f, NutGrey);
                Disc(f, 0.12f, new Color32(150, 154, 162, 255));
                Disc(f, 0.08f, new Color32(60, 64, 74, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Golzera Bola GTI 16V 1996: roda de liga prateada de cinco raios retos com as janelas em triângulo
        /// de borda curva, o miolo largo com as quatro porcas e a tampa escura da VW.
        /// </summary>
        public static PixelCanvas GolBolaFive(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.73f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.37f, 0.90f, a + 0.46f, a + step - 0.46f, a + 0.15f, a + step - 0.15f, Hole);
            }
            Disc(f, 0.36f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.24f, f.rim * 0.05f, Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.14f, new Color32(60, 62, 70, 255));
                Disc(f, 0.08f, new Color32(176, 180, 188, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Corsinha GSi 1995: roda de liga prateada aro 14 de cinco raios largos levemente torcidos com as
        /// janelas em triângulo, as quatro porcas e a calota com a gravata da Chevrolet.
        /// </summary>
        public static PixelCanvas CorsaGsiFive(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.65f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.38f, 0.88f, a + 0.50f, a + step - 0.44f, a + 0.28f, a + step - 0.16f, Hole);
            }
            Disc(f, 0.34f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.22f, f.rim * 0.05f, Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.12f, new Color32(176, 180, 188, 255));
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.09f), Mathf.FloorToInt(f.center), Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.18f)),
                    Mathf.Max(1, Mathf.RoundToInt(f.k)), new Color32(140, 144, 152, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Astrão GSi 1995: roda de liga prateada de cinco raios largos e curvos, com as janelas estreitas que
        /// giram para o lado, as quatro porcas e a calota com a gravata da Chevrolet.
        /// </summary>
        public static PixelCanvas AstraFCurveFive(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.74f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Window(f, 0.42f, 0.88f, a + 0.42f, a + step - 0.36f, 0.42f, Hole);
            }
            Disc(f, 0.36f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.22f, f.rim * 0.05f, Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.11f, new Color32(176, 180, 188, 255));
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.08f), Mathf.FloorToInt(f.center), Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.16f)),
                    Mathf.Max(1, Mathf.RoundToInt(f.k)), new Color32(140, 144, 152, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Focão II 2009: roda de liga prateada de aro 16 com sete pares de raios retos, as janelas escuras
        /// entre os pares, o miolo com as cinco porcas e a calota azul com a oval da Ford.
        /// </summary>
        public static PixelCanvas FocusSevenTwin(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.70f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, Hole);
            int pairs = 7;
            float step = 2f * Mathf.PI / pairs;
            for (int i = 0; i < pairs; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                if (f.fine)
                {
                    Tapered(f, 0.28f, 0.95f, a - 0.17f, a - 0.015f, a - 0.23f, a - 0.025f, FaceSilver);
                    Tapered(f, 0.28f, 0.95f, a + 0.015f, a + 0.17f, a + 0.025f, a + 0.23f, FaceSilver);
                }
                else
                {
                    Tapered(f, 0.28f, 0.95f, a - 0.17f, a + 0.17f, a - 0.23f, a + 0.23f, FaceSilver);
                }
            }
            Disc(f, 0.32f, FaceSilver);
            if (f.fine)
            {
                Dots(f, 5, f.rim * 0.21f, f.rim * 0.04f, -Mathf.PI * 0.5f, NutGrey);
                Disc(f, 0.12f, new Color32(32, 62, 140, 255));
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.07f), Mathf.FloorToInt(f.center),
                    Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.14f)), Mathf.Max(1, Mathf.RoundToInt(f.k)),
                    new Color32(190, 200, 220, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Focão 2.0 16V 2008: roda de liga prateada aro 15 com dezesseis raios finos em quatro leques
        /// (em cima, embaixo e dos lados), as quatro porcas nas diagonais e a tampa azul da Ford.
        /// </summary>
        public static PixelCanvas FocusFourFans(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.70f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, Hole);
            for (int i = 0; i < 4; i++)
            {
                float c = i * Mathf.PI * 0.5f - Mathf.PI * 0.5f;
                for (int s = -1; s <= 1; s += 2)
                {
                    if (f.fine)
                    {
                        Tapered(f, 0.30f, 0.95f, c + s * 0.015f, c + s * 0.10f, c + s * 0.05f, c + s * 0.20f, FaceSilver);
                        Tapered(f, 0.30f, 0.95f, c + s * 0.13f, c + s * 0.25f, c + s * 0.29f, c + s * 0.50f, FaceSilver);
                    }
                    else
                    {
                        float lo = Mathf.Min(s * 0.04f, s * 0.20f), hi = Mathf.Max(s * 0.04f, s * 0.20f);
                        float olo = Mathf.Min(s * 0.12f, s * 0.42f), ohi = Mathf.Max(s * 0.12f, s * 0.42f);
                        Tapered(f, 0.30f, 0.95f, c + lo, c + hi, c + olo, c + ohi, FaceSilver);
                    }
                }
            }
            Disc(f, 0.36f, FaceSilver);
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.24f, f.rim * 0.045f, -Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.13f, new Color32(32, 62, 140, 255));
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.07f), Mathf.FloorToInt(f.center),
                    Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.14f)), Mathf.Max(1, Mathf.RoundToInt(f.k)),
                    new Color32(190, 200, 220, 255));
            }
            return Finish(f, slick);
        }

        private static readonly Color32 SteelRing = new Color32(150, 154, 162, 255);
        private static readonly Color32 CapEdge = new Color32(150, 154, 160, 255);
        private static readonly Color32 CapFace = new Color32(206, 210, 216, 255);
        private static readonly Color32 CapShine = new Color32(232, 236, 240, 255);

        /// <summary>
        /// Voyageira GL 1987: roda de aço prateada de aro 13 com oito furos compridos deitados no meio da
        /// roda e a calotinha lisa no miolo com o emblema da VW.
        /// </summary>
        public static PixelCanvas VoyageSteelCap(float tireDiameterM, bool slick, float ppu)
        {
            var f = SteelWithCap(tireDiameterM, slick, ppu, 0.70f);
            if (f.fine)
            {
                Disc(f, 0.86f, new Color32(176, 180, 188, 255));
                Ring(f, 0.86f, new Color32(124, 128, 136, 255));
            }
            int slots = f.fine ? 8 : 4;
            float step = 2f * Mathf.PI / slots;
            for (int i = 0; i < slots; i++)
            {
                float a = i * step + Mathf.PI * 0.5f;
                if (f.fine) Window(f, 0.58f, 0.76f, a - 0.20f, a + 0.20f, 0f, Hole);
                else Dots(f, 1, f.rim * 0.70f, 0.5f, a, Hole);
            }
            PlainCap(f, 0.48f);
            if (f.fine)
            {
                Ring(f, 0.22f, CapEdge);
                Dots(f, 1, 0f, f.rim * 0.06f, 0f, CapEdge);
            }
            return Finish(f, slick);
        }

        /// <summary>Roda de aço com a calota lisa no meio: aro prateado e a borda da calota.</summary>
        private static WheelFrame SteelWithCap(float tireDiameterM, bool slick, float ppu, float rimFraction)
        {
            var f = Tire(tireDiameterM, slick, ppu, rimFraction);
            Disc(f, 1f, new Color32(212, 216, 222, 255));
            Disc(f, f.fine ? 0.92f : 1f, SteelRing);
            return f;
        }

        /// <summary>Calota lisa polida com o brilho de cima e a borda escura.</summary>
        private static void PlainCap(WheelFrame f, float fraction)
        {
            Disc(f, fraction, CapShine);
            Disc(f, fraction - (f.fine ? 0.05f : 0f), CapFace);
            if (f.fine) Window(f, fraction * 0.60f, fraction - 0.10f, Mathf.PI * 0.55f, Mathf.PI * 0.80f, 0f, CapShine);
        }

        /// <summary>
        /// Raio reto de largura <paramref name="halfWidthPx"/> (em cada lado) entre um ponto perto do miolo e
        /// outro perto do aro: as rodas de raios cruzados se montam com eles sobre o fundo escuro.
        /// </summary>
        private static void Bar(WheelFrame f, float r0, float a0, float r1, float a1, float halfWidthPx, Color32 color)
        {
            float x0 = f.center + Mathf.Cos(a0) * f.rim * r0, y0 = f.center + Mathf.Sin(a0) * f.rim * r0;
            float x1 = f.center + Mathf.Cos(a1) * f.rim * r1, y1 = f.center + Mathf.Sin(a1) * f.rim * r1;
            float dx = x1 - x0, dy = y1 - y0, len = Mathf.Max(0.001f, Mathf.Sqrt(dx * dx + dy * dy));
            float nx = -dy / len * halfWidthPx, ny = dx / len * halfWidthPx;
            f.canvas.FillPolygon(color, new[] { x0 + nx, y0 + ny, x1 + nx, y1 + ny, x1 - nx, y1 - ny, x0 - nx, y0 - ny });
        }

        /// <summary>
        /// Opalão 4100 1975: roda de aço prateada com oito furos compridos perto do aro e a calota lisa
        /// polida cobrindo o miolo, com a gravata da Chevrolet no centro.
        /// </summary>
        public static PixelCanvas OpalaSteelCap(float tireDiameterM, bool slick, float ppu)
        {
            var f = SteelWithCap(tireDiameterM, slick, ppu, 0.72f);
            int slots = f.fine ? 8 : 4;
            float step = 2f * Mathf.PI / slots;
            for (int i = 0; i < slots; i++)
            {
                float a = i * step + step * 0.5f;
                if (f.fine) Window(f, 0.72f, 0.84f, a - 0.17f, a + 0.17f, 0f, Hole);
                else Dots(f, 1, f.rim * 0.80f, 0.5f, a, Hole);
            }
            PlainCap(f, 0.64f);
            if (f.fine)
            {
                Disc(f, 0.20f, CapEdge);
                f.canvas.FillRect(Mathf.FloorToInt(f.center - f.rim * 0.12f), Mathf.FloorToInt(f.center), Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.24f)),
                    Mathf.Max(1, Mathf.RoundToInt(f.k)), new Color32(40, 44, 52, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Mavericão V8 1974: roda de aço prateada com seis fendas estreitas junto do aro e a calota lisa
        /// grande, com o círculo de dentinhos no centro.
        /// </summary>
        public static PixelCanvas MaverickSteelCap(float tireDiameterM, bool slick, float ppu)
        {
            var f = SteelWithCap(tireDiameterM, slick, ppu, 0.74f);
            int slots = f.fine ? 6 : 3;
            float step = 2f * Mathf.PI / slots;
            for (int i = 0; i < slots; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                if (f.fine) Window(f, 0.75f, 0.86f, a - 0.12f, a + 0.12f, 0f, Hole);
                else Dots(f, 1, f.rim * 0.82f, 0.5f, a, Hole);
            }
            PlainCap(f, 0.68f);
            if (f.fine)
            {
                Ring(f, 0.24f, CapEdge);
                Dots(f, 10, f.rim * 0.24f, f.rim * 0.03f, 0f, CapEdge);
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Chevettão Tubarão 1974: roda de aço prateada com a fileira de furos redondos em volta e a calota
        /// lisa no meio, com a cúpula pequena no centro; pneu preto, como na vista do carro.
        /// </summary>
        public static PixelCanvas ChevetteSteelCap(float tireDiameterM, bool slick, float ppu)
        {
            var f = SteelWithCap(tireDiameterM, slick, ppu, 0.74f);
            Dots(f, f.fine ? 16 : 6, f.rim * 0.76f, f.rim * 0.055f, 0.1f, Hole);
            PlainCap(f, 0.62f);
            if (f.fine)
            {
                Ring(f, 0.20f, CapEdge);
                Disc(f, 0.16f, CapShine);
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Golzera Quadrado AP (Gol GTS 1989): roda de liga prateada de raios cruzados, dez raios retos que
        /// se cruzam em pares formando a trama de janelas, o miolo com quatro porcas e a tampa escura da VW.
        /// </summary>
        public static PixelCanvas GtsCrossSpoke(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.76f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.93f : 1f, FaceSilver);
            if (f.fine)
            {
                Disc(f, 0.88f, Hole);
                int groups = 5;
                float step = 2f * Mathf.PI / groups;
                float w = Mathf.Max(0.8f, f.rim * 0.055f);
                for (int i = 0; i < groups; i++)
                {
                    float a = i * step - Mathf.PI * 0.5f;
                    Bar(f, 0.30f, a, 0.90f, a - 0.36f, w, FaceSilver);
                    Bar(f, 0.30f, a, 0.90f, a + 0.36f, w, FaceSilver);
                    Bar(f, 0.50f, a + step * 0.5f, 0.90f, a + step * 0.5f, w, FaceSilver);
                }
            }
            else
            {
                for (int i = 0; i < 5; i++) Window(f, 0.36f, 0.88f, i * 1.2566f + 0.25f, i * 1.2566f + 0.95f, 0f, Hole);
            }
            Disc(f, 0.32f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.21f, f.rim * 0.045f, Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.12f, new Color32(60, 64, 74, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Civiczão VTi 1994: roda de liga prateada de muitos raios finos cruzados em X, formando a trama
        /// fina até o aro, quatro porcas e o "H" da Honda na tampa.
        /// </summary>
        public static PixelCanvas CivicLattice(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.80f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            if (f.fine)
            {
                Disc(f, 0.89f, Hole);
                int pairs = 8;
                float step = 2f * Mathf.PI / pairs;
                float w = Mathf.Max(0.6f, f.rim * 0.035f);
                for (int i = 0; i < pairs; i++)
                {
                    float a = i * step - Mathf.PI * 0.5f;
                    Bar(f, 0.30f, a, 0.91f, a - 0.42f, w, FaceSilver);
                    Bar(f, 0.30f, a, 0.91f, a + 0.42f, w, FaceSilver);
                }
            }
            else
            {
                for (int i = 0; i < 6; i++) Window(f, 0.36f, 0.88f, i * 1.0472f + 0.2f, i * 1.0472f + 0.85f, 0f, Hole);
            }
            Disc(f, 0.32f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.21f, f.rim * 0.04f, Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.11f, new Color32(220, 224, 230, 255));
                int c = Mathf.FloorToInt(f.center), h = Mathf.Max(2, Mathf.RoundToInt(f.rim * 0.08f));
                var ink = new Color32(40, 44, 52, 255);
                f.canvas.FillRect(c - h, c - h, Mathf.Max(1, Mathf.RoundToInt(f.k)), 2 * h, ink);
                f.canvas.FillRect(c + h - Mathf.Max(1, Mathf.RoundToInt(f.k)) + 1, c - h, Mathf.Max(1, Mathf.RoundToInt(f.k)), 2 * h, ink);
                f.canvas.FillRect(c - h, c, 2 * h, Mathf.Max(1, Mathf.RoundToInt(f.k)), ink);
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Kadettão GSi 1992: roda de liga prateada de cinco raios largos e retos, as janelas em
        /// triângulo de borda curva, quatro porcas e a tampinha com a gravata da Chevrolet.
        /// </summary>
        public static PixelCanvas KadettFiveSpoke(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.78f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Tapered(f, 0.40f, 0.90f, a + 0.70f, a + step - 0.55f, a + 0.22f, a + step - 0.14f, Hole);
            }
            Disc(f, 0.34f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 4, f.rim * 0.22f, f.rim * 0.045f, Mathf.PI * 0.25f, NutGrey);
                Disc(f, 0.11f, new Color32(176, 180, 188, 255));
            }
            return Finish(f, slick);
        }

        /// <summary>
        /// Calibrão 16V 1994: roda de liga prateada de cinco raios que entortam do miolo ao aro, as janelas
        /// em gota entre eles, cinco porcas e a tampinha com a gravata da Chevrolet.
        /// </summary>
        public static PixelCanvas CalibraFiveCurve(float tireDiameterM, bool slick, float ppu)
        {
            var f = Tire(tireDiameterM, slick, ppu, 0.76f);
            Disc(f, 1f, LipGrey);
            Disc(f, f.fine ? 0.94f : 1f, FaceSilver);
            int spokes = f.fine ? 5 : 3;
            float step = 2f * Mathf.PI / spokes;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * step - Mathf.PI * 0.5f;
                Window(f, 0.38f, 0.89f, a + 0.30f, a + step - 0.22f, 0.36f, Hole);
            }
            Disc(f, 0.36f, new Color32(206, 210, 216, 255));
            if (f.fine)
            {
                Dots(f, 5, f.rim * 0.23f, f.rim * 0.045f, -Mathf.PI * 0.5f, NutGrey);
                Disc(f, 0.12f, new Color32(176, 180, 188, 255));
            }
            return Finish(f, slick);
        }
    }
}
