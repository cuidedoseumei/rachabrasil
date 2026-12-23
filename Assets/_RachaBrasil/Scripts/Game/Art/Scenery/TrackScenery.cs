using System.Collections.Generic;
using RachaBrasil.Data;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Medidas da corrida que o cenário precisa para pôr cada coisa no lugar.</summary>
    public struct SceneryContext
    {
        public float raceDistanceM;
        public float shutdownEndM;
        public float roadStartM;
        public float roadEndM;
        /// <summary>Pista oficial corrida à noite (pelo relógio de quem joga), com os refletores acesos.</summary>
        public bool officialNight;
    }

    /// <summary>Como as luzes da pista aparecem à noite (prévias de 2026-12-20; no jogo vai Feixes).</summary>
    public enum NightLightStyle
    {
        /// <summary>Sódio laranja na rua e halogênio nos refletores, luz macia no chão.</summary>
        Sodio,
        /// <summary>As mesmas cores, com o feixe de cada lâmpada descendo até o chão.</summary>
        Feixes,
        /// <summary>LED branco na rua e nos refletores, luz fria.</summary>
        LedBranco
    }

    /// <summary>
    /// Onde ficam os postes à noite, para a lâmpada aparecer na câmera da corrida (que vê só uns
    /// 2,5 m acima da mureta). Prévias de 2026-12-20; o usuário escolheu Perto.
    /// </summary>
    public enum NightPostPlace
    {
        /// <summary>Do lado de cá da pista, na frente dos carros, com a altura de verdade.</summary>
        Perto,
        /// <summary>Do lado de lá, atrás da mureta, mais baixos para a lâmpada caber no quadro.</summary>
        Baixo,
        /// <summary>Dos dois lados, alternando: um do lado de cá, outro do lado de lá.</summary>
        DoisLados
    }

    /// <summary>
    /// O cenário de cada pista na câmera lateral: céu, fundo, arquibancada e plateia, chão, mureta,
    /// estrutura e equipe. Cada pista tem o seu; pistas novas sem cenário próprio usam o autódromo
    /// genérico (ou o racha de rua, se forem No Prep).
    /// </summary>
    public static class TrackScenery
    {
        /// <summary>Quanto de Y da tela vale cada metro de largura da pista (igual à câmera lateral).</summary>
        public const float DepthScale = 0.5f;

        public static float RoadHalfY
        {
            get { return TrackLayout.RoadHalfWidthM * DepthScale; }
        }

        public static float WallTopY
        {
            get { return RoadHalfY + TrackLayout.WallHeightM; }
        }

        public static int RoadPixels
        {
            get { return Mathf.RoundToInt(RoadHalfY * 2f * SceneryArt.Ppu); }
        }

        private static readonly Color32 Day = new Color32(255, 255, 255, 255);
        private static readonly Color32 NightLight = new Color32(92, 100, 150, 255);
        private static readonly Color32 Sodium = new Color32(255, 170, 70, 255);
        private static readonly Color32 Halogen = new Color32(255, 246, 214, 255);
        private static readonly Color32 LedStreet = new Color32(224, 236, 255, 255);
        private static readonly Color32 LedFlood = new Color32(236, 244, 255, 255);
        /// <summary>Luz de fundo da pista oficial à noite (o resto vem dos refletores).</summary>
        private static readonly Color32 OfficialNightLight = new Color32(112, 116, 150, 255);


        /// <summary>Estilo das luzes da noite.</summary>
        public static NightLightStyle NightStyle = NightLightStyle.Feixes;

        /// <summary>Onde ficam os postes à noite.</summary>
        public static NightPostPlace PostPlace = NightPostPlace.Perto;

        /// <summary>Altura (Y da tela) em que a lâmpada fica na câmera da corrida, que vai até uns 5,6.</summary>
        private const float LampOnScreenY = 4.6f;
        private const float LowLampOnScreenY = 5.0f;

        /// <summary>Pé dos postes do lado de cá (na calçada ou na grama da frente).</summary>
        private static float NearBaseY
        {
            get { return -RoadHalfY - 0.9f; }
        }

        private static Color32 StreetLampColor
        {
            get { return NightStyle == NightLightStyle.LedBranco ? LedStreet : Sodium; }
        }

        private static Color32 FloodColor
        {
            get { return NightStyle == NightLightStyle.LedBranco ? LedFlood : Halogen; }
        }

        /// <summary>Estilo das placas da mureta (o usuário escolheu a Nova nas prévias de 2026-12-18).</summary>
        public static SponsorLook BoardLook = SponsorLook.Nova;

        public static readonly string[] Sponsors =
        {
            "TURBÃO PEÇAS", "PNEUS RODÃO", "ÓLEO BRAVO", "RETÍFICA SÃO JORGE", "NITRO SUL", "ESCAPES TORNADO",
            "INJEÇÃO PRO", "RACHA BRASIL", "GUINCHO JÁ", "AÇAÍ DO PISTÃO", "BORRACHARIA 24H", "CÂMBIO BRUTO"
        };

        private static readonly string[] Banners =
        {
            "ACELERA!", "PÉ NO FUNDO", "É NÓIS NA RETA", "VAI QUE É TUA", "RONCA, MOTOR!", "FUSQUETA É VIDA",
            "SAUDADE DO CARBURADOR", "402 DE EMOÇÃO", "TURBINADO!"
        };

        /// <summary>Qual cenário a pista usa.</summary>
        public static string ThemeOf(TrackData track)
        {
            if (track == null) return "autodromo";
            switch (track.id)
            {
                case "velopark":
                case "curitiba_aic":
                case "interlagos":
                case "ecpa_piracicaba":
                case "londrina":
                case "reta_011":
                case "aeroporto_abandonado":
                    return track.id;
            }

            return track.isNoPrep ? "reta_011" : "autodromo";
        }

        public static bool IsNight(string theme)
        {
            return theme == "reta_011" || theme == "aeroporto_abandonado";
        }

        public static SceneryPlan Build(TrackData track, SceneryContext ctx)
        {
            string theme = ThemeOf(track);
            bool officialNight = ctx.officialNight && !IsNight(theme);
            var plan = new SceneryPlan { themeId = theme, night = IsNight(theme) || officialNight };
            switch (theme)
            {
                case "velopark": Velopark(plan, ctx); break;
                case "curitiba_aic": Curitiba(plan, ctx); break;
                case "interlagos": Interlagos(plan, ctx); break;
                case "ecpa_piracicaba": Piracicaba(plan, ctx); break;
                case "londrina": Londrina(plan, ctx); break;
                case "reta_011": Reta011(plan, ctx); break;
                case "aeroporto_abandonado": Aeroporto(plan, ctx); break;
                default: Generic(plan, ctx); break;
            }

            if (officialNight) OfficialAtNight(plan, ctx);
            return plan;
        }

        // =====================================================================
        //  PISTAS
        // =====================================================================

        private static void Velopark(SceneryPlan plan, SceneryContext ctx)
        {
            Sky(plan, new Color32(64, 140, 220, 255), new Color32(190, 222, 242, 255), new Color32(250, 250, 250, 255), 11);
            var stands = new StandsSpec
            {
                rows = 6,
                rowStepM = 0.31f,
                occupancy = 0.9f,
                roof = true,
                concrete = new Color32(160, 160, 156, 255),
                seat = new Color32(196, 36, 40, 255),
                seatAlt = new Color32(240, 240, 236, 255),
                roofColor = new Color32(214, 214, 210, 255),
                fascia = new Color32(196, 30, 36, 255),
                fasciaText = "RACHA BRASIL",
                banners = new[] { Banners[0], Banners[2], Banners[7] }
            };
            float standsY = WallTopY - 0.05f;
            Far(plan, "velopark", new Color32(132, 170, 140, 255), new Color32(96, 146, 96, 255), 0, new Color32(0, 0, 0, 0),
                standsY + stands.TopM - 0.9f, 0.9f, false);
            Trees(plan, "velopark_eucaliptos", 0.62f, standsY + stands.TopM - 1.4f, 4.2f,
                new[] { TreeKind.Eucalyptus, TreeKind.Eucalyptus, TreeKind.Broadleaf }, 9f, new Color32(84, 128, 84, 255),
                new Color32(110, 90, 70, 255), 31);
            Stands(plan, "velopark", stands, 0.3f, standsY, 101);
            Ground(plan, ctx, "velopark", RoadStyle.DragStrip, WallStyle.Barrier, ApronStyle.Grass, OfficialGround(
                new Color32(54, 54, 60, 255), new Color32(196, 36, 40, 255), new Color32(240, 240, 236, 255),
                new Color32(66, 122, 58, 255), new Color32(250, 230, 90, 255)), ctx.raceDistanceM + 80f, 1f);
            Official(plan, ctx, new Color32(240, 240, 236, 255), new Color32(196, 30, 36, 255), "CRONOMETRAGEM", 1, true);
        }

        private static void Curitiba(SceneryPlan plan, SceneryContext ctx)
        {
            Sky(plan, new Color32(96, 140, 190, 255), new Color32(206, 220, 230, 255), new Color32(236, 240, 244, 255), 23);
            var stands = new StandsSpec
            {
                rows = 5,
                rowStepM = 0.32f,
                occupancy = 0.72f,
                roof = true,
                concrete = new Color32(140, 142, 146, 255),
                seat = new Color32(40, 90, 170, 255),
                seatAlt = new Color32(40, 90, 170, 255),
                roofColor = new Color32(196, 200, 206, 255),
                fascia = new Color32(30, 70, 140, 255),
                fasciaText = "RACHA BRASIL",
                aisleEveryM = 5.33f,
                banners = new[] { Banners[4], Banners[1] }
            };
            float standsY = WallTopY - 0.05f;
            Far(plan, "curitiba", new Color32(120, 146, 150, 255), new Color32(86, 120, 104, 255), 10,
                new Color32(150, 160, 176, 255), standsY + stands.TopM - 1.0f, 0.8f, false);
            Trees(plan, "curitiba_araucarias", 0.6f, standsY + stands.TopM - 1.9f, 5.2f,
                new[] { TreeKind.Araucaria, TreeKind.Araucaria, TreeKind.Araucaria, TreeKind.Broadleaf }, 6f,
                new Color32(52, 92, 64, 255), new Color32(90, 70, 56, 255), 41);
            Stands(plan, "curitiba", stands, 0.3f, standsY, 102);
            Ground(plan, ctx, "curitiba", RoadStyle.DragStrip, WallStyle.Barrier, ApronStyle.Grass, OfficialGround(
                new Color32(58, 58, 64, 255), new Color32(30, 70, 150, 255), new Color32(236, 236, 230, 255),
                new Color32(62, 112, 64, 255), new Color32(236, 236, 240, 255)), 120f, 0.9f);
            Official(plan, ctx, new Color32(214, 218, 224, 255), new Color32(30, 70, 140, 255), "TEMPO", 2, true);
        }

        private static void Interlagos(SceneryPlan plan, SceneryContext ctx)
        {
            Sky(plan, new Color32(110, 150, 196, 255), new Color32(214, 214, 210, 255), new Color32(236, 236, 236, 255), 37);
            var stands = new StandsSpec
            {
                rows = 7,
                rowStepM = 0.28f,
                firstRowM = 0.34f,
                occupancy = 0.82f,
                roof = false,
                concrete = new Color32(170, 168, 160, 255),
                seat = new Color32(170, 168, 160, 255),
                seatAlt = new Color32(170, 168, 160, 255),
                aisleEveryM = 8f,
                banners = new[] { Banners[3], Banners[6], Banners[8] }
            };
            float standsY = WallTopY - 0.05f;
            Far(plan, "interlagos", new Color32(150, 160, 170, 255), new Color32(120, 140, 130, 255), 46,
                new Color32(156, 160, 172, 255), standsY + stands.TopM - 1.5f, 0.6f, false);
            Trees(plan, "interlagos_arvores", 0.55f, standsY + stands.TopM - 1.2f, 2.8f,
                new[] { TreeKind.Broadleaf, TreeKind.Palm, TreeKind.Broadleaf }, 7f, new Color32(70, 120, 70, 255),
                new Color32(100, 80, 64, 255), 43);
            Stands(plan, "interlagos", stands, 0.3f, standsY, 103);
            Ground(plan, ctx, "interlagos", RoadStyle.DragStrip, WallStyle.Barrier, ApronStyle.Grass, OfficialGround(
                new Color32(60, 60, 66, 255), new Color32(40, 40, 46, 255), new Color32(250, 214, 40, 255),
                new Color32(70, 118, 60, 255), new Color32(250, 250, 250, 255)), 100f, 0.95f);
            Official(plan, ctx, new Color32(230, 230, 226, 255), new Color32(30, 30, 36, 255), "CRONOMETRAGEM", 3, true);
        }

        private static void Piracicaba(SceneryPlan plan, SceneryContext ctx)
        {
            Sky(plan, new Color32(80, 150, 220, 255), new Color32(236, 226, 196, 255), new Color32(255, 252, 244, 255), 53);
            var stands = new StandsSpec
            {
                rows = 4,
                rowStepM = 0.3f,
                firstRowM = 0.3f,
                tileM = 16f,
                aisleEveryM = 16f,
                aisleWidthM = 0.1f,
                occupancy = 0.6f,
                roof = false,
                steel = true,
                banners = new[] { Banners[5] }
            };
            float standsY = WallTopY - 0.05f;
            Far(plan, "piracicaba", new Color32(150, 176, 150, 255), new Color32(120, 156, 96, 255), 0, new Color32(0, 0, 0, 0),
                standsY + 0.9f, 0.7f, false);
            plan.Strip("piracicaba_cana", () => BackdropArt.DrawCaneField(16f, 1.2f, new Color32(150, 176, 70, 255)), 0.7f,
                standsY + 0.55f, SceneryOrder.Mid - 1);
            Trees(plan, "piracicaba_ipes", 0.5f, standsY + 0.4f, 3.4f,
                new[] { TreeKind.Ipe, TreeKind.Broadleaf, TreeKind.Broadleaf, TreeKind.Palm }, 4f,
                new Color32(76, 130, 64, 255), new Color32(110, 84, 60, 255), 57, 0.45f);
            // Barracas de comida atrás da arquibancada, na mesma escala da plateia.
            plan.Strip("piracicaba_tendas", () => TentRow(new[] { "PASTEL", "CALDO DE CANA", "ESPETINHO" }, 16f, false,
                Day, 0.55f), 0.3f, standsY + 1.15f, SceneryOrder.StandsBack - 1);
            Stands(plan, "piracicaba", stands, 0.3f, standsY + 0.1f, 104);
            Ground(plan, ctx, "piracicaba", RoadStyle.DragStrip, WallStyle.Barrier, ApronStyle.Grass, OfficialGround(
                new Color32(68, 66, 64, 255), new Color32(240, 120, 30, 255), new Color32(236, 236, 230, 255),
                new Color32(98, 130, 58, 255), new Color32(250, 214, 40, 255)), 25f, 0.8f);
            Official(plan, ctx, new Color32(240, 236, 226, 255), new Color32(240, 120, 30, 255), "TEMPO", 4, false);
        }

        private static void Londrina(SceneryPlan plan, SceneryContext ctx)
        {
            Sky(plan, new Color32(76, 140, 214, 255), new Color32(210, 224, 228, 255), new Color32(250, 250, 250, 255), 61);
            var stands = new StandsSpec
            {
                rows = 5,
                rowStepM = 0.3f,
                tileM = 16f,
                occupancy = 0.66f,
                roof = false,
                concrete = new Color32(176, 160, 150, 255),
                seat = new Color32(176, 160, 150, 255),
                seatAlt = new Color32(176, 160, 150, 255),
                aisleEveryM = 8f,
                banners = new[] { Banners[1], Banners[4] }
            };
            float standsY = WallTopY - 0.05f;
            Far(plan, "londrina", new Color32(150, 160, 150, 255), new Color32(120, 140, 100, 255), 6,
                new Color32(170, 166, 160, 255), standsY + stands.TopM - 0.4f, 0.7f, false);
            plan.Strip("londrina_cafe", () => BackdropArt.DrawCoffeeRows(16f, 1.4f, new Color32(150, 64, 44, 255),
                new Color32(56, 100, 50, 255)), 0.65f, standsY + stands.TopM - 0.35f, SceneryOrder.Mid - 1);
            Trees(plan, "londrina_arvores", 0.55f, standsY + stands.TopM + 0.4f, 3f,
                new[] { TreeKind.Broadleaf, TreeKind.Ipe, TreeKind.Eucalyptus }, 3f, new Color32(64, 116, 60, 255),
                new Color32(110, 84, 60, 255), 67, 0.5f);
            Stands(plan, "londrina", stands, 0.3f, standsY, 105);
            Ground(plan, ctx, "londrina", RoadStyle.DragStrip, WallStyle.Barrier, ApronStyle.Grass, OfficialGround(
                new Color32(66, 62, 62, 255), new Color32(150, 50, 40, 255), new Color32(236, 236, 230, 255),
                new Color32(86, 120, 58, 255), new Color32(170, 70, 50, 255)), 25f, 0.8f);
            Official(plan, ctx, new Color32(236, 232, 226, 255), new Color32(150, 50, 40, 255), "TEMPO", 5, false);
        }

        private static void Reta011(SceneryPlan plan, SceneryContext ctx)
        {
            plan.light = new Color32(96, 88, 112, 255);
            plan.screenLight = new Color32(200, 236, 255, 255);
            Sky(plan, new Color32(10, 10, 26, 255), new Color32(64, 46, 70, 255), new Color32(0, 0, 0, 0), 71);
            float baseY = WallTopY;
            Far(plan, "reta011", new Color32(26, 26, 40, 255), new Color32(30, 30, 44, 255), 60, new Color32(36, 36, 52, 255),
                baseY + 1.6f, 0.7f, true);
            plan.Strip("reta011_lojas", () => PropArt.DrawStorefronts(7, plan.light, true), 0.12f, baseY + 0.05f,
                SceneryOrder.Mid);

            var ground = new GroundColors
            {
                asphalt = new Color32(58, 56, 56, 255),
                rubber = new Color32(28, 28, 30, 255),
                line = new Color32(230, 190, 40, 255),
                wall = new Color32(170, 168, 160, 255),
                wallTrimA = new Color32(236, 236, 230, 255),
                wallTrimB = new Color32(230, 190, 40, 255),
                apron = new Color32(170, 168, 160, 255),
                apronDetail = new Color32(90, 110, 60, 255)
            };
            Ground(plan, ctx, "reta011", RoadStyle.Street, WallStyle.Curb, ApronStyle.Sidewalk, ground, 0f, 0.7f, plan.light);
            RoadClutter(plan, ctx, Lit(ground.asphalt, plan.light), true, 3);

            // Postes de rua com luz de sódio e os fios entre eles.
            const float span = 24f;
            // Dos dois lados, um poste a cada meio vão, alternando o lado (cada lado continua com o vão inteiro).
            bool both = PostPlace == NightPostPlace.DoisLados;
            int index = 0;
            for (float x = ctx.roadStartM + 6f; x < ctx.roadEndM; x += both ? span * 0.5f : span, index++)
            {
                // Um poste de vez em quando com a lâmpada ruim, piscando.
                PropMotion blink = Mathf.Abs(Mathf.Repeat(x, 160f)) < span ? PropMotion.Blink : PropMotion.None;
                bool near = PostPlace == NightPostPlace.Perto || (both && index % 2 == 0);
                StreetPost(plan, x, near, blink, span);
            }

            // Carros parados na guia de lá, com o pessoal em volta.
            ParkedCars(plan, ctx, new[] { -48f, -36f, 34f, 52f, ctx.raceDistanceM + 22f, ctx.raceDistanceM + 36f },
                RoadHalfY + 0.38f, true);
            NightPeople(plan, ctx, true);
            plan.Prop("paredao", PropArt.DrawSpeakerWall, -26f, RoadHalfY + 0.55f, SceneryOrder.BehindWallFront,
                new Vector2(0.5f, 0f));
        }

        private static void Aeroporto(SceneryPlan plan, SceneryContext ctx)
        {
            plan.light = new Color32(110, 118, 160, 255);
            plan.screenLight = new Color32(200, 236, 255, 255);
            Sky(plan, new Color32(6, 10, 30, 255), new Color32(36, 40, 74, 255), new Color32(0, 0, 0, 0), 81);
            float baseY = WallTopY;
            Far(plan, "aeroporto", new Color32(20, 24, 40, 255), new Color32(24, 30, 40, 255), 0, new Color32(0, 0, 0, 0),
                baseY + 0.9f, 0.6f, true);
            plan.Strip("aeroporto_cerrado", () => Lit(BackdropArt.DrawTreeRow(24f, 2.2f,
                new[] { TreeKind.Cerrado, TreeKind.Cerrado, TreeKind.Cerrado, TreeKind.Palm }, 4f, 83, new Color32(70, 96, 60, 255),
                new Color32(90, 70, 56, 255), 0.45f), plan.light), 0.55f, baseY + 0.7f, SceneryOrder.Mid);
            SceneryProp hangar = plan.Prop("hangar", () => PropArt.DrawHangar(new Color32(150, 150, 146, 255), true, plan.light),
                -40f, baseY + 0.3f, SceneryOrder.MidProps, new Vector2(0.5f, 0f));
            hangar.parallax = 0.35f;
            SceneryProp tower = plan.Prop("torre_controle", () => PropArt.DrawControlTower(new Color32(170, 166, 156, 255), true,
                plan.light), ctx.raceDistanceM * 0.6f, baseY + 0.3f, SceneryOrder.MidProps, new Vector2(0.5f, 0f));
            tower.parallax = 0.35f;
            // Gente de pé no mato, longe.
            BackdropArt.FillStandingCrowd(plan, 24f, baseY + 0.35f, 2, 0.75f, 0.55f, 84, SceneryOrder.CrowdFirstRow);
            plan.crowdParallax = 0.2f;

            var ground = new GroundColors
            {
                asphalt = new Color32(150, 146, 136, 255),
                rubber = new Color32(40, 40, 42, 255),
                line = new Color32(236, 236, 226, 255),
                wall = new Color32(150, 150, 150, 255),
                wallTrimA = new Color32(236, 236, 230, 255),
                wallTrimB = new Color32(200, 40, 40, 255),
                apron = new Color32(120, 96, 64, 255),
                apronDetail = new Color32(170, 160, 90, 255)
            };
            Ground(plan, ctx, "aeroporto", RoadStyle.Runway, WallStyle.Guardrail, ApronStyle.Dirt, ground, 0f, 0.6f, plan.light);
            RoadClutter(plan, ctx, Lit(ground.asphalt, plan.light), false, 4);

            // Torres de luz de gerador iluminando a largada e a chegada.
            float[] towers = PostPlace == NightPostPlace.DoisLados
                ? new[] { -14f, 30f, ctx.raceDistanceM * 0.5f, ctx.raceDistanceM - 6f }
                : new[] { -14f, ctx.raceDistanceM - 6f };
            for (int i = 0; i < towers.Length; i++)
            {
                bool near = PostPlace == NightPostPlace.Perto || (PostPlace == NightPostPlace.DoisLados && i % 2 == 1);
                LightTower(plan, towers[i], near);
            }

            ParkedCars(plan, ctx, new[] { -44f, -30f, 26f, 44f, ctx.raceDistanceM + 18f, ctx.raceDistanceM + 30f },
                RoadHalfY + 0.42f, true);
            plan.Prop("churrasco", () => TentRow(new[] { "CHURRASQUINHO" }, 3.6f, true, plan.light), -60f, RoadHalfY + 0.5f,
                SceneryOrder.BehindWall, new Vector2(0f, 0f));
            NightPeople(plan, ctx, false);
        }

        private static void Generic(SceneryPlan plan, SceneryContext ctx)
        {
            Velopark(plan, ctx);
        }

        // =====================================================================
        //  PEÇAS EM COMUM
        // =====================================================================

        private static GroundColors OfficialGround(Color32 asphalt, Color32 trimA, Color32 trimB, Color32 grass, Color32 flowers)
        {
            return new GroundColors
            {
                asphalt = asphalt,
                rubber = new Color32(24, 24, 28, 255),
                line = new Color32(236, 236, 230, 255),
                wall = new Color32(166, 166, 162, 255),
                wallTrimA = trimA,
                wallTrimB = trimB,
                apron = grass,
                apronDetail = flowers
            };
        }

        private static void Sky(SceneryPlan plan, Color32 top, Color32 bottom, Color32 cloud, int seed)
        {
            plan.skyTop = top;
            plan.skyBottom = bottom;
            bool night = plan.night;
            plan.Strip("sky_" + plan.themeId, () => BackdropArt.DrawSkyDecor(night, cloud, seed), 0.97f, WallTopY + 1.2f,
                SceneryOrder.SkyDecor);
        }

        private static void Far(SceneryPlan plan, string key, Color32 back, Color32 front, int buildings, Color32 buildingColor,
            float y, float hillHeight, bool night)
        {
            plan.Strip("far_" + key, () => BackdropArt.DrawFar(back, front, key.GetHashCode() & 0xFFFF, buildings, night,
                buildingColor, hillHeight), 0.92f, y, SceneryOrder.Far);
        }

        private static void Trees(SceneryPlan plan, string key, float parallax, float y, float heightM, TreeKind[] kinds,
            float density, Color32 leaf, Color32 trunk, int seed, float minScale = 0.6f)
        {
            Color32 light = plan.light;
            plan.Strip(key, () => Lit(BackdropArt.DrawTreeRow(24f, heightM, kinds, density, seed, leaf, trunk, minScale), light),
                parallax, y, SceneryOrder.Mid);
        }

        private static void Stands(SceneryPlan plan, string key, StandsSpec spec, float parallax, float y, int seed)
        {
            spec.light = plan.light;
            plan.Strip("stands_back_" + key, () => BackdropArt.DrawStandsBack(spec), parallax, y, SceneryOrder.StandsBack);
            plan.Strip("stands_front_" + key, () => BackdropArt.DrawStandsFront(spec, seed), parallax, y, SceneryOrder.StandsFront);
            BackdropArt.FillStands(plan, spec, y, seed);
            plan.crowdParallax = parallax;
        }

        private static void Ground(SceneryPlan plan, SceneryContext ctx, string key, RoadStyle road, WallStyle wall,
            ApronStyle apron, GroundColors colors, float glueToM, float rubber)
        {
            Ground(plan, ctx, key, road, wall, apron, colors, glueToM, rubber, plan.light);
        }

        private static void Ground(SceneryPlan plan, SceneryContext ctx, string key, RoadStyle road, WallStyle wall,
            ApronStyle apron, GroundColors colors, float glueToM, float rubber, Color32 light)
        {
            int roadPx = RoadPixels;
            float half = TrackLayout.RoadHalfWidthM;
            float lane = TrackLayout.LaneLateralM;
            SceneryStrip asphalt = plan.Strip("road_" + key, () => Lit(GroundArt.DrawRoad(road, colors, roadPx, half, lane), light),
                0f, 0f, SceneryOrder.Road, 0.5f);
            Cover(asphalt, ctx);
            SceneryStrip wallStrip = plan.Strip("wall_" + key, () => Lit(GroundArt.DrawWall(wall, colors), light), 0f, RoadHalfY,
                SceneryOrder.Wall);
            Cover(wallStrip, ctx);
            SceneryStrip apronStrip = plan.Strip("apron_" + key, () => Lit(GroundArt.DrawApron(apron, colors), light), 0f,
                -RoadHalfY, SceneryOrder.Foreground, 1f);
            Cover(apronStrip, ctx);

            if (glueToM > 0f)
            {
                SceneryStrip glue = plan.Strip("glue", () => GroundArt.DrawGlue(roadPx, half, lane), 0f, 0f,
                    SceneryOrder.RoadMarks, 0.5f);
                glue.fromM = -12f + GroundArt.TileM;
                plan.Prop("glue_inicio", () => GroundArt.DrawGlue(roadPx, half, lane, false, true), -12f, 0f,
                    SceneryOrder.RoadMarks, new Vector2(0f, 0.5f));
                glue.toM = glueToM - GroundArt.TileM;
                plan.Prop("glue_fim", () => GroundArt.DrawGlue(roadPx, half, lane, true), glueToM - GroundArt.TileM, 0f,
                    SceneryOrder.RoadMarks, new Vector2(0f, 0.5f));
            }

            Color32 rubberColor = colors.rubber;
            plan.Prop("rubber_" + key, () => GroundArt.DrawLaunchRubber(roadPx, half, lane, 64f, -18f, rubberColor, rubber),
                -18f, 0f, SceneryOrder.RoadMarks + 1, new Vector2(0f, 0.5f));

            // Linhas pintadas: largada, chegada e a caixa de brita no fim.
            plan.Prop("start_line", () => StartLine(roadPx), 0f, 0f, SceneryOrder.RoadPaint, new Vector2(0.5f, 0.5f));
            plan.Prop("finish_line", () => FinishLine(roadPx), ctx.raceDistanceM, 0f, SceneryOrder.RoadPaint,
                new Vector2(0.5f, 0.5f));
            if (ctx.roadEndM > ctx.shutdownEndM)
            {
                SceneryStrip gravel = plan.Strip("brita_" + key, () => GroundArt.DrawGravel(roadPx, light), 0f, 0f,
                    SceneryOrder.RoadPaint, 0.5f);
                gravel.fromM = ctx.shutdownEndM;
                gravel.toM = ctx.roadEndM;
            }
        }

        private static void Cover(SceneryStrip strip, SceneryContext ctx)
        {
            strip.fromM = ctx.roadStartM;
            strip.toM = ctx.roadEndM;
        }

        private static PixelCanvas StartLine(int roadPx)
        {
            var c = new PixelCanvas(24, roadPx);
            for (int y = 0; y < roadPx; y++)
                for (int x = 0; x < 24; x++)
                    c.Pixels[y * 24 + x] = PlaceholderArt.Shade(new Color32(232, 232, 226, 255),
                        0.92f + SceneryArt.Grain(x, y, 97) / 255f * 0.08f);
            return c;
        }

        private static PixelCanvas FinishLine(int roadPx)
        {
            const int width = 96;
            var c = new PixelCanvas(width, roadPx);
            for (int y = 0; y < roadPx; y++)
                for (int x = 0; x < width; x++)
                    c.Pixels[y * width + x] = ((x / 24) + (y / 24)) % 2 == 0
                        ? new Color32(236, 236, 230, 255)
                        : new Color32(20, 20, 24, 255);
            return c;
        }

        /// <summary>Remendos, manchas, buracos e bueiros espalhados pelo asfalto.</summary>
        private static void RoadClutter(SceneryPlan plan, SceneryContext ctx, Color32 asphalt, bool street, int seed)
        {
            var dice = new SceneryArt.Dice(seed * 101);
            float lateral = TrackLayout.RoadHalfWidthM - 0.4f;
            for (float x = ctx.roadStartM + 5f; x < ctx.roadEndM; x += dice.Range(7f, 19f))
            {
                float y = dice.Range(-lateral, lateral) * DepthScale;
                int kind = dice.Range(0, 10);
                int s = dice.Range(0, 6);
                if (kind < 4)
                    plan.Prop("oil_" + s, () => GroundArt.DrawOilStain(s), x, y, SceneryOrder.RoadMarks + 2, new Vector2(0.5f, 0.5f));
                else if (kind < 7)
                    plan.Prop("patch_" + plan.themeId + s, () => GroundArt.DrawPatch(s, asphalt), x, y, SceneryOrder.RoadMarks,
                        new Vector2(0.5f, 0.5f));
                else if (kind < 9)
                    plan.Prop("hole_" + plan.themeId + s, () => GroundArt.DrawPothole(s, asphalt), x, y, SceneryOrder.RoadMarks + 2,
                        new Vector2(0.5f, 0.5f));
                else if (street)
                    plan.Prop("manhole", GroundArt.DrawManhole, x, y, SceneryOrder.RoadMarks + 2, new Vector2(0.5f, 0.5f));
            }
        }

        /// <summary>Estrutura de autódromo: placas, postes, torre, placar, bandeiras, resgate e equipe.</summary>
        private static void Official(SceneryPlan plan, SceneryContext ctx, Color32 towerBody, Color32 trim, string towerLabel,
            int seed, bool floodlights)
        {
            var dice = new SceneryArt.Dice(seed * 7919);
            float behind = RoadHalfY + 0.5f;

            // Placas de patrocinador na mureta.
            Color32[][] palettes =
            {
                new[] { new Color32(250, 214, 40, 255), new Color32(30, 30, 36, 255), new Color32(200, 30, 36, 255) },
                new[] { new Color32(30, 30, 36, 255), new Color32(250, 214, 40, 255), new Color32(240, 120, 30, 255) },
                new[] { new Color32(240, 240, 234, 255), new Color32(30, 70, 150, 255), new Color32(200, 30, 36, 255) },
                new[] { new Color32(200, 30, 36, 255), new Color32(250, 250, 244, 255), new Color32(30, 30, 36, 255) },
                new[] { new Color32(30, 120, 64, 255), new Color32(250, 250, 244, 255), new Color32(250, 214, 40, 255) },
                new[] { new Color32(30, 70, 150, 255), new Color32(250, 250, 244, 255), new Color32(60, 170, 220, 255) }
            };
            int sponsor = seed * 3;
            for (float x = ctx.roadStartM + 14f; x < ctx.shutdownEndM; x += 9f)
            {
                if (Mathf.Abs(x - ctx.raceDistanceM) < 5f) continue;
                int index = sponsor % Sponsors.Length;
                if (BoardLook != SponsorLook.Atual)
                {
                    SponsorLook look = BoardLook;
                    SponsorArt.Sponsor who = SponsorArt.Sponsors[index];
                    // Só a gasta varia de uma placa para outra; as outras repetem o mesmo desenho
                    // por patrocinador (12 sprites no atlas em vez de um por placa).
                    int boardSeed = look == SponsorLook.Gasta ? sponsor * 13 + seed : index * 13 + 1;
                    // Acende quando a pista é de noite (lido na hora de desenhar).
                    plan.Prop("board_" + look + "_" + index + "_" + boardSeed + (plan.night ? "_n" : ""),
                        () => SponsorArt.Draw(who, look, boardSeed, plan.night, plan.light), x, RoadHalfY + 0.12f,
                        SceneryOrder.WallProps, SponsorArt.Pivot(look));
                    sponsor++;
                    continue;
                }

                Color32[] p = palettes[(sponsor * 5 + seed) % palettes.Length];
                string text = Sponsors[index];
                int style = sponsor;
                plan.Prop("board_" + index + "_" + style % 4 + "_" + (sponsor * 5 + seed) % palettes.Length,
                    () => PropArt.DrawSponsorBoard(text, p[0], p[1], p[2], 3.2f, style), x, RoadHalfY + 0.12f,
                    SceneryOrder.WallProps, new Vector2(0.5f, 0f));
                sponsor++;
            }

            // Postes de iluminação.
            if (floodlights && !plan.night)
            {
                for (float x = ctx.roadStartM + 20f; x < ctx.roadEndM; x += 64f)
                    plan.Prop("refletor", () => PropArt.DrawFloodlightPole(6.2f, false, Halogen), x, behind,
                        SceneryOrder.BehindWall, new Vector2(0.5f, 0f));
            }

            // Torre de cronometragem atrás da largada.
            plan.Prop("torre_" + plan.themeId, () => PropArt.DrawTimingTower(towerBody, trim, towerLabel), -30f, behind - 0.1f,
                SceneryOrder.BehindWall, new Vector2(0.5f, 0f));

            // Sem placar eletrônico na pista: o tempo e a velocidade ficam só no painel de resultado,
            // que abre no meio da tela (plan.hasScoreboard continua falso).

            // Bandeiras na largada e na chegada.
            Flag(plan, -8f, behind, new Color32(28, 140, 70, 255), new Color32(250, 214, 40, 255), false, 0f);
            Flag(plan, -4f, behind, new Color32(240, 240, 234, 255), new Color32(20, 20, 24, 255), true, 0.4f);
            Flag(plan, ctx.raceDistanceM + 4f, behind, new Color32(240, 240, 234, 255), new Color32(20, 20, 24, 255), true, 0.8f);
            Flag(plan, ctx.raceDistanceM + 8f, behind, trim, new Color32(240, 240, 234, 255), false, 1.3f);

            // Postes e faixa da chegada.
            plan.Prop("poste_chegada_longe", () => Post(2.9f), ctx.raceDistanceM, behind - 0.3f, SceneryOrder.BehindWallFront,
                new Vector2(0.5f, 0f));
            plan.Prop("poste_chegada_perto", () => Post(8.3f), ctx.raceDistanceM + 0.2f, -RoadHalfY - 1.4f,
                SceneryOrder.ForegroundProps + 2, new Vector2(0.5f, 0f));
            plan.Prop("faixa_chegada", PropArt.DrawFinishBanner, ctx.raceDistanceM, WallTopY + 1.75f, SceneryOrder.ForegroundProps + 3,
                new Vector2(0.5f, 0.5f));

            // Placas de distância.
            foreach (int number in new[] { 100, 201, 402, 804 })
            {
                if (number > ctx.raceDistanceM + 0.5f) continue;
                int n = number;
                plan.Prop("dist_" + n, () => PropArt.DrawDistanceSign(n), number - 2.5f, RoadHalfY + 0.55f,
                    SceneryOrder.WallProps + 1, new Vector2(0.5f, 0f));
            }

            // Resgate e bombeiros estacionados atrás da mureta, guincho no fim.
            plan.Prop("ambulancia", () => PropArt.DrawRescueVan(new Color32(240, 240, 234, 255), new Color32(200, 30, 36, 255),
                "RESGATE", false), -52f, behind, SceneryOrder.BehindWall, new Vector2(0.5f, 0f));
            plan.Prop("bombeiros", PropArt.DrawFireTruck, ctx.raceDistanceM + 70f, behind, SceneryOrder.BehindWall,
                new Vector2(0.5f, 0f));
            plan.Prop("guincho", () => PropArt.DrawPickup(new Color32(240, 240, 234, 255), true, false), ctx.raceDistanceM + 130f,
                behind, SceneryOrder.BehindWall, new Vector2(0.5f, 0f));

            // Equipe atrás da mureta (de frente, só a metade de cima aparece).
            Staff(plan, "fiscal_mureta", 11, new Color32(250, 120, 20, 255), "FISCAL", NearPose.HandsOnHips, 22f,
                RoadHalfY + 0.42f, SceneryOrder.BehindWallFront, true);
            Staff(plan, "fiscal_chegada", 12, new Color32(250, 120, 20, 255), "FISCAL", NearPose.Idle, ctx.raceDistanceM - 12f,
                RoadHalfY + 0.42f, SceneryOrder.BehindWallFront, true);
            Staff(plan, "equipe_guincho", 15, new Color32(240, 180, 20, 255), "APOIO", NearPose.Idle, ctx.raceDistanceM + 126f,
                RoadHalfY + 0.42f, SceneryOrder.BehindWallFront, true);

            // Na beira, perto da câmera (de costas): largador, bombeiro, fotógrafos e o fiscal da chegada.
            float front = -RoadHalfY - 0.95f;
            Staff(plan, "largador", 21, new Color32(30, 30, 36, 255), "LARGADA", NearPose.HandsOnHips, 9.5f, front,
                SceneryOrder.ForegroundProps, false);
            Staff(plan, "bombeiro", 22, new Color32(200, 28, 30, 255), "BOMBEIRO", NearPose.Idle, -9f, front,
                SceneryOrder.ForegroundProps, false);
            plan.Prop("extintor", PropArt.DrawExtinguisher, -8.2f, front, SceneryOrder.ForegroundProps + 1, new Vector2(0.5f, 0f));
            Photographer(plan, 36f, front - 0.05f, 31);
            Photographer(plan, ctx.raceDistanceM - 30f, front - 0.05f, 32);
            SceneryProp flagger = plan.Prop("fiscal_bandeira", () => StaffCanvas(23, new Color32(250, 120, 20, 255), "FISCAL",
                NearPose.Idle, false), ctx.raceDistanceM + 8f, front, SceneryOrder.ForegroundProps, new Vector2(0.5f, NearPivotY));
            flagger.frames = new System.Func<PixelCanvas>[]
            {
                () => StaffCanvas(23, new Color32(250, 120, 20, 255), "FISCAL", NearPose.ArmsUp, false),
                () => StaffCanvas(23, new Color32(250, 120, 20, 255), "FISCAL", NearPose.ArmsUp2, false)
            };
            flagger.motion = PropMotion.Wave;

            // Pneus e cones no fim da área de escape.
            for (int i = 0; i < 4; i++)
            {
                int count = 3 + i % 2;
                plan.Prop("pneus_" + count, () => PropArt.DrawTireStack(count, trim), ctx.shutdownEndM + 6f + i * 1.1f, behind - 0.2f,
                    SceneryOrder.BehindWallFront, new Vector2(0.5f, 0f));
            }

            for (float x = ctx.shutdownEndM - 30f; x < ctx.shutdownEndM; x += 6f)
                plan.Prop("cone", PropArt.DrawCone, x, front + 0.5f, SceneryOrder.ForegroundProps, new Vector2(0.5f, 0f));
        }

        private const float NearPivotY = PersonArt.NearFootY / (float)PersonArt.NearHeight;

        private static PixelCanvas StaffCanvas(int seed, Color32 vest, string text, NearPose pose, bool front)
        {
            return PersonArt.DrawNear(PersonLook.Staff(seed, vest, text), pose, new Color32(170, 220, 255, 255), front);
        }

        private static void Staff(SceneryPlan plan, string key, int seed, Color32 vest, string text, NearPose pose, float along,
            float y, int order, bool front)
        {
            Color32 light = plan.light;
            plan.Prop(key, () => Lit(StaffCanvas(seed, vest, text, pose, front), light), along, y, order,
                new Vector2(0.5f, NearPivotY));
        }

        private static void Photographer(SceneryPlan plan, float along, float y, int seed)
        {
            PersonLook look = PersonLook.Staff(seed, new Color32(40, 40, 46, 255), "FOTO");
            SceneryProp prop = plan.Prop("fotografo_" + seed, () => PersonArt.DrawPhotographer(look, false), along, y,
                SceneryOrder.ForegroundProps, new Vector2(0.5f, 4f / 140f));
            prop.frames = new System.Func<PixelCanvas>[]
            {
                () => PersonArt.DrawPhotographer(look, false),
                () => PersonArt.DrawPhotographer(look, true)
            };
            prop.motion = PropMotion.FlashOnPass;
        }

        private static void Flag(SceneryPlan plan, float along, float y, Color32 a, Color32 b, bool checker, float phase)
        {
            string key = "flag_" + a.r + "_" + a.g + "_" + b.r + (checker ? "_q" : "");
            SceneryProp prop = plan.Prop(key + "_0", () => PropArt.DrawFlagPole(a, b, checker, 0, 3.4f), along, y,
                SceneryOrder.BehindWall, new Vector2(20f / 150f, 0f));
            prop.frames = new System.Func<PixelCanvas>[]
            {
                () => PropArt.DrawFlagPole(a, b, checker, 0, 3.4f),
                () => PropArt.DrawFlagPole(a, b, checker, 1, 3.4f),
                () => PropArt.DrawFlagPole(a, b, checker, 2, 3.4f)
            };
            prop.motion = PropMotion.Wave;
            prop.phase = phase;
        }

        private static PixelCanvas Post(float heightM)
        {
            int h = SceneryArt.Px(heightM);
            var c = new PixelCanvas(24, h);
            var steel = new Color32(110, 112, 122, 255);
            c.FillRect(4, 0, 16, h, steel);
            c.FillRect(14, 0, 4, h, PlaceholderArt.Shade(steel, 0.7f));
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Carros dos amigos parados do outro lado (projetos do jogo, em cores sorteadas).</summary>
        private static void ParkedCars(SceneryPlan plan, SceneryContext ctx, float[] spots, float y, bool headlights)
        {
            var blueprints = new List<CarBlueprint>(CarBlueprints.All);
            if (blueprints.Count == 0) return;
            Color32[] paints =
            {
                new Color32(30, 30, 36, 255), new Color32(220, 220, 214, 255), new Color32(170, 30, 30, 255),
                new Color32(40, 70, 140, 255), new Color32(200, 160, 40, 255), new Color32(90, 100, 110, 255)
            };
            Color32 light = plan.light;
            for (int i = 0; i < spots.Length; i++)
            {
                CarBlueprint blueprint = blueprints[(i * 3 + 1) % blueprints.Count];
                Color32 paint = paints[(i * 5 + 2) % paints.Length];
                bool facingRight = i % 2 == 0;
                plan.Prop("parado_" + blueprint.carId + "_" + i, () => ParkedCar(blueprint, paint, light, !facingRight),
                    spots[i], y, SceneryOrder.BehindWallFront - 1, new Vector2(0.5f, 0f));
                if (headlights && i % 3 == 0)
                {
                    float noseX = spots[i] + (facingRight ? 1f : -1f) * blueprint.wheelbaseM * 0.85f;
                    SceneryProp glow = plan.Prop("farol_brilho", () => PropArt.DrawGlow(40, Halogen, 0.9f), noseX, y + 0.62f,
                        SceneryOrder.Glow, new Vector2(0.5f, 0.5f));
                    glow.glow = true;
                }
            }
        }

        public static PixelCanvas ParkedCar(CarBlueprint blueprint, Color32 paint, Color32 light, bool mirror)
        {
            CarSideMetrics metrics;
            PixelCanvas body = CarBlueprints.DrawSide(blueprint, paint, 0.6f, CarBlueprints.SidePpu, out metrics);
            PixelCanvas wheel = blueprint.DrawWheel(0.6f, false, CarBlueprints.SidePpu, paint)
                ?? PlaceholderArt.DrawWheel(0.6f, false);
            var c = new PixelCanvas(body.Width, body.Height);
            SceneryArt.Blit(c, body, 0, 0);
            foreach (float axle in new[] { metrics.rearAxleX, metrics.frontAxleX })
                SceneryArt.Blit(c, wheel, Mathf.RoundToInt(axle - wheel.Width * 0.5f), Mathf.RoundToInt(metrics.axleY - wheel.Height * 0.5f));
            // Recorta para o chão ficar na base do desenho.
            int ground = Mathf.RoundToInt(metrics.groundY);
            var cut = new PixelCanvas(c.Width, c.Height - ground);
            for (int y = 0; y < cut.Height; y++)
                for (int x = 0; x < cut.Width; x++)
                    cut.Pixels[y * cut.Width + x] = c.Pixels[(y + ground) * c.Width + (mirror ? c.Width - 1 - x : x)];
            return Lit(cut, light);
        }

        /// <summary>Galera do racha: perto da câmera (de costas) e do outro lado (de frente), na largada e na chegada.</summary>
        private static void NightPeople(SceneryPlan plan, SceneryContext ctx, bool street)
        {
            var dice = new SceneryArt.Dice(street ? 811 : 823);
            float nearY = -RoadHalfY - 0.85f;
            float farY = RoadHalfY + (street ? 0.62f : 0.6f);
            float[][] groups =
            {
                new[] { -34f, 22f },
                new[] { ctx.raceDistanceM - 26f, ctx.raceDistanceM + 30f }
            };
            foreach (float[] group in groups)
            {
                for (float x = group[0]; x < group[1]; x += dice.Range(0.55f, 1.3f))
                {
                    if (dice.Chance(0.18f)) continue;
                    // O meio da largada fica livre (o largador e o pinheirinho estão ali).
                    bool nearSide = dice.Chance(0.5f);
                    if (nearSide && x > 2f && x < 12f) continue;
                    plan.people.Add(new CrowdSpot
                    {
                        x = x,
                        y = nearSide ? nearY - dice.Range(0f, 0.35f) : farY + dice.Range(0f, 0.12f),
                        order = nearSide ? SceneryOrder.ForegroundCrowd : SceneryOrder.BehindWallFront,
                        lookSeed = dice.Range(0, 100000),
                        near = true,
                        front = !nearSide,
                        temper = dice.Range(0.7f, 1.4f)
                    });
                }
            }
        }

        private static PixelCanvas TentRow(string[] signs, float widthM, bool lit, Color32 light, float size = 1f)
        {
            int width = SceneryArt.Px(widthM);
            var c = new PixelCanvas(width, SceneryArt.Px(3f * size));
            Color32[] colors =
            {
                new Color32(240, 240, 234, 255), new Color32(250, 214, 40, 255), new Color32(30, 90, 170, 255)
            };
            for (int i = 0; i < signs.Length; i++)
            {
                PixelCanvas tent = PropArt.DrawTent(colors[i % colors.Length], new Color32(200, 30, 36, 255), signs[i], true, lit, size);
                int x = Mathf.RoundToInt((i + 0.5f) / signs.Length * width) - tent.Width / 2;
                SceneryArt.Blit(c, tent, x, 0);
            }

            if (light.r < 250) SceneryArt.Tint(c, light);
            return c;
        }

        // =====================================================================

        /// <summary>
        /// Uma lâmpada da pista à noite: o brilho dela, a luz no chão da pista embaixo e, no estilo
        /// <see cref="NightLightStyle.Feixes"/>, o feixe descendo. Também clareia o carro que passa
        /// (<see cref="SceneryPlan.lights"/>).
        /// </summary>
        private static void NightLamp(SceneryPlan plan, string key, float x, float headY, Color32 color, float poolWidthM,
            float poolStrength, int coneTopPx, int glowRadiusPx, PropMotion motion, float carStrength, float carReachM,
            bool near = false)
        {
            string style = "_" + NightStyle;
            float pool = NightStyle == NightLightStyle.LedBranco ? poolStrength * 1.1f : poolStrength;
            // A lâmpada do lado de cá brilha na frente dos carros.
            SceneryProp glow = plan.Prop(key + "_brilho" + style, () => PropArt.DrawGlow(glowRadiusPx, color, 0.9f), x, headY,
                near ? SceneryOrder.ForegroundGlow : SceneryOrder.Glow, new Vector2(0.5f, 0.5f));
            glow.glow = true;
            glow.motion = motion;
            glow.phase = x;

            float poolHeight = RoadHalfY * 2f + 0.8f;
            SceneryProp ground = plan.Prop(key + "_chao" + style + "_" + poolWidthM, () => PropArt.DrawLightPool(SceneryArt.Px(poolWidthM),
                SceneryArt.Px(poolHeight), color, pool), x, 0.2f, SceneryOrder.RoadPaint + 1, new Vector2(0.5f, 0.5f));
            ground.glow = true;
            ground.motion = motion;
            ground.phase = x;

            if (NightStyle == NightLightStyle.Feixes)
            {
                // O feixe desce até a faixa do lado da lâmpada.
                float coneHeight = headY + RoadHalfY * (near ? 0.6f : 0.3f);
                SceneryProp cone = plan.Prop(key + "_feixe" + "_" + poolWidthM + "_" + Mathf.RoundToInt(coneHeight * 10f), () => PropArt.DrawLightCone(coneTopPx,
                    SceneryArt.Px(poolWidthM * 0.75f), SceneryArt.Px(coneHeight), color, 0.2f), x, headY, SceneryOrder.Glow,
                    new Vector2(0.5f, 1f));
                cone.glow = true;
                cone.motion = motion;
                cone.phase = x;
            }

            plan.lights.Add(new SceneryLight { along = x, color = color, reachM = carReachM, strength = carStrength });
        }

        /// <summary>
        /// Pista oficial à noite: o cenário montado de dia escurece (menos o céu e as placas, que já
        /// acendem sozinhas), o céu vira noite e os refletores acendem ao longo da pista.
        /// </summary>
        private static void OfficialAtNight(SceneryPlan plan, SceneryContext ctx)
        {
            Color32 light = OfficialNightLight;
            plan.skyTop = new Color32(8, 12, 32, 255);
            plan.skyBottom = new Color32(54, 56, 88, 255);
            foreach (SceneryStrip strip in plan.strips)
            {
                if (strip.key.StartsWith("sky_")) continue;
                System.Func<PixelCanvas> day = strip.draw;
                strip.draw = () => Lit(day(), light);
                strip.key += "_n";
            }

            foreach (SceneryProp prop in plan.props)
            {
                if (prop.glow || prop.key.StartsWith("board_")) continue;
                for (int i = 0; i < prop.frames.Length; i++)
                {
                    System.Func<PixelCanvas> day = prop.frames[i];
                    prop.frames[i] = () => Lit(day(), light);
                }

                prop.key += "_n";
            }

            plan.light = light;

            // Refletores atrás da mureta, de ponta a ponta da pista.
            Color32 flood = FloodColor;
            var poleLight = new Color32((byte)(light.r + (255 - light.r) * 0.45f), (byte)(light.g + (255 - light.g) * 0.45f),
                (byte)(light.b + (255 - light.b) * 0.45f), 255);
            float behind = RoadHalfY + 0.5f;
            float step = PostPlace == NightPostPlace.DoisLados ? 18f : 36f;
            int index = 0;
            for (float x = ctx.roadStartM + 12f; x < ctx.roadEndM; x += step, index++)
            {
                bool near = PostPlace == NightPostPlace.Perto || (PostPlace == NightPostPlace.DoisLados && index % 2 == 0);
                float baseY = near ? NearBaseY : behind;
                // A grade de refletores fica uns 0,2 m acima do topo do mastro.
                float height = (near ? LampOnScreenY : LowLampOnScreenY) - 0.2f - baseY;
                plan.Prop("refletor_noite_" + NightStyle + (near ? "_perto" : "_baixo"), () => Lit(PropArt.DrawFloodlightPole(height,
                    true, flood), poleLight), x, baseY, near ? SceneryOrder.ForegroundProps : SceneryOrder.BehindWall,
                    new Vector2(0.5f, 0f));
                NightLamp(plan, "refletor", x, baseY + height + 0.2f, flood, 30f, 0.34f, 90, 120, PropMotion.None, 0.6f, 20f, near);
            }
        }

        /// <summary>Poste de rua com a luminária e os fios até o próximo poste do mesmo lado.</summary>
        private static void StreetPost(SceneryPlan plan, float x, bool near, PropMotion blink, float wireSpan)
        {
            Color32 lamp = StreetLampColor;
            float baseY = near ? NearBaseY : RoadHalfY + 0.7f;
            // A luminária fica uns 0,15 m acima do topo do poste.
            float height = (near ? LampOnScreenY : LowLampOnScreenY) - 0.15f - baseY;
            Color32 light = plan.light;
            plan.Prop("poste_rua_" + NightStyle + (near ? "_perto" : "_baixo"), () => PropArt.DrawStreetLamp(height,
                Lit(new Color32(160, 158, 150, 255), light), lamp), x, baseY,
                near ? SceneryOrder.ForegroundProps : SceneryOrder.BehindWallFront, new Vector2(40f / 200f, 0f));
            NightLamp(plan, "poste", x + 1.15f, baseY + height + 0.15f, lamp, 12f, 0.38f, 14, 70, blink, 0.55f, 9f, near);
            plan.Prop("fios" + (near ? "_perto" : "_baixo") + "_" + wireSpan, () => PropArt.DrawWires(wireSpan,
                new Color32(20, 20, 26, 255), 5), x - 0.2f, baseY + height - 1f,
                near ? SceneryOrder.ForegroundProps - 1 : SceneryOrder.BehindWall - 1, new Vector2(0f, 0f));
        }

        /// <summary>Torre de luz de gerador (de aluguel) no racha do aeroporto.</summary>
        private static void LightTower(SceneryPlan plan, float x, bool near)
        {
            Color32 flood = FloodColor;
            float baseY = near ? NearBaseY : RoadHalfY + 0.55f;
            // Os refletores ficam uns 0,45 m abaixo do topo da torre.
            float height = (near ? LampOnScreenY : LowLampOnScreenY) + 0.45f - baseY;
            Color32 light = plan.light;
            plan.Prop("torre_luz_" + NightStyle + (near ? "_perto" : "_baixo"), () => Lit(PropArt.DrawLightTower(
                new Color32(240, 190, 30, 255), flood, height), light), x, baseY,
                near ? SceneryOrder.ForegroundProps : SceneryOrder.BehindWallFront, new Vector2(0.5f, 0f));
            NightLamp(plan, "torre_luz", x, baseY + height - 0.45f, flood, 28f, 0.36f, 150, 110, PropMotion.None, 0.7f, 18f, near);
        }

        public static PixelCanvas Lit(PixelCanvas canvas, Color32 light)
        {
            if (light.r >= 255 && light.g >= 255 && light.b >= 255) return canvas;
            SceneryArt.Tint(canvas, light);
            return canvas;
        }

        public static Color32 Lit(Color32 color, Color32 light)
        {
            return SceneryArt.Multiply(color, light);
        }
    }
}
