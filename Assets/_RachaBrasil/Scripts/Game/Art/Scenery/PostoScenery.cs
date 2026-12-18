using System.Collections.Generic;
using RachaBrasil.Data;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Hora do dia no posto do menu.</summary>
    public enum PostoMood
    {
        Noite,
        FimDeTarde,
        Dia
    }

    /// <summary>Um enquadramento da câmera no posto (uma "página" do menu).</summary>
    public sealed class PostoShot
    {
        public string id;
        /// <summary>Centro da câmera (m).</summary>
        public float x;
        public float y;
        /// <summary>Meia altura da câmera (m): menor = mais perto.</summary>
        public float ortho;
        /// <summary>Quanto a câmera passeia para os lados enquanto fica neste enquadramento (m).</summary>
        public float drift;

        public PostoShot(string id, float x, float y, float ortho, float drift)
        {
            this.id = id;
            this.x = x;
            this.y = y;
            this.ortho = ortho;
            this.drift = drift;
        }
    }

    /// <summary>
    /// A cena do menu: os carros com projeto estacionados num posto, com a turma conversando em
    /// volta. Monta um <see cref="SceneryPlan"/> igual ao das pistas (mesmas camadas e parallax),
    /// para o jogo e o estúdio desenharem do mesmo jeito.
    /// </summary>
    public static class PostoScenery
    {
        /// <summary>Altura de tela (m) do pé do muro do fundo.</summary>
        public const float BackY = 2.3f;
        public const float IslandY = 1.45f;
        public const float HalfWidthM = 48f;

        private static readonly float[] IslandX = { -8.5f, 0f, 8.5f };

        /// <summary>Enquadramentos: o geral do menu e um para cada modo.</summary>
        public static readonly PostoShot[] Shots =
        {
            new PostoShot("menu", 0f, 2.55f, 5.4f, 5.5f),
            new PostoShot("carreira", 0.6f, -0.35f, 3.0f, 0.8f),
            new PostoShot("corrida", 16.8f, 2.7f, 5.0f, 1.2f),
            new PostoShot("dinamometro", -19.8f, 2.7f, 3.9f, 1.0f),
            new PostoShot("multiplayer", 5.2f, 1.9f, 3.7f, 1.4f),
            new PostoShot("opcoes", -9.5f, 1.5f, 3.2f, 1.0f)
        };

        /// <summary>Grupo das peças de quem está encostado nos carros.</summary>
        public const string LeanGroup = "encostado";

        /// <summary>
        /// Nos três primeiros modos do menu (Carreira, Corrida Rápida, Dinamômetro) ninguém fica
        /// encostado nos carros: eles aparecem inteiros.
        /// </summary>
        public static bool HidesLeaners(string shotId)
        {
            return shotId == "carreira" || shotId == "corrida" || shotId == "dinamometro";
        }

        public static PostoShot Shot(string id)
        {
            foreach (PostoShot shot in Shots)
                if (shot.id == id) return shot;
            return Shots[0];
        }

        private struct Slot
        {
            public float x;
            public float y;
            public bool faceLeft;

            public Slot(float x, float y, bool faceLeft)
            {
                this.x = x;
                this.y = y;
                this.faceLeft = faceLeft;
            }
        }

        // Vagas: a primeira é a de destaque (o carro do jogador), na frente e no meio.
        private static readonly Slot[] Slots =
        {
            new Slot(0f, -1.55f, false),
            new Slot(-4.25f, 0.45f, false),
            new Slot(4.25f, 0.45f, true),
            new Slot(-8.6f, -1.5f, false),
            new Slot(8.7f, -1.5f, true),
            new Slot(-12.6f, 0.5f, true),
            new Slot(12.7f, 0.45f, false),
            new Slot(-20.6f, 1.0f, false),
            new Slot(19.6f, 0.7f, true),
            new Slot(-17.4f, -1.6f, true)
        };

        private static readonly Color32 Sodium = new Color32(255, 170, 70, 255);
        private static readonly Color32 Halogen = new Color32(255, 246, 214, 255);
        private static readonly Color32 CanopyLamp = new Color32(226, 238, 255, 255);

        /// <summary>
        /// Monta o posto. <paramref name="cars"/> é o catálogo (só entram os que têm projeto);
        /// <paramref name="featuredCarId"/> vai para a vaga de destaque com <paramref name="featuredPaint"/>.
        /// </summary>
        public static SceneryPlan Build(PostoMood mood, IList<CarData> cars, string featuredCarId = null,
            Color32? featuredPaint = null)
        {
            bool night = mood == PostoMood.Noite;
            bool lit = mood != PostoMood.Dia;
            var plan = new SceneryPlan { themeId = "posto_" + mood, night = night };

            Color32 ambient;
            Color32 covered;
            Color32 cloud;
            switch (mood)
            {
                case PostoMood.Noite:
                    ambient = new Color32(96, 100, 142, 255);
                    covered = new Color32(232, 238, 255, 255);
                    plan.skyTop = new Color32(8, 10, 28, 255);
                    plan.skyBottom = new Color32(50, 40, 78, 255);
                    cloud = new Color32(0, 0, 0, 0);
                    break;
                case PostoMood.FimDeTarde:
                    ambient = new Color32(240, 196, 168, 255);
                    covered = new Color32(250, 220, 190, 255);
                    plan.skyTop = new Color32(58, 52, 120, 255);
                    plan.skyBottom = new Color32(255, 150, 76, 255);
                    cloud = new Color32(255, 176, 150, 255);
                    break;
                default:
                    ambient = new Color32(255, 255, 255, 255);
                    covered = new Color32(226, 230, 240, 255);
                    plan.skyTop = new Color32(60, 132, 220, 255);
                    plan.skyBottom = new Color32(176, 220, 246, 255);
                    cloud = new Color32(255, 255, 255, 255);
                    break;
            }

            plan.light = ambient;
            plan.screenLight = new Color32(200, 236, 255, 255);
            string k = "posto_" + mood + "_";

            // ---- fundo: céu, cidade, casas do bairro e árvores atrás do muro
            plan.Strip(k + "ceu", () => BackdropArt.DrawSkyDecor(night, cloud, 53), 0.97f, 3.4f, SceneryOrder.SkyDecor);
            Color32 hillBack = SceneryArt.Multiply(new Color32(96, 110, 150, 255), ambient);
            Color32 hillFront = SceneryArt.Multiply(new Color32(80, 96, 130, 255), ambient);
            Color32 building = SceneryArt.Multiply(new Color32(120, 126, 150, 255), ambient);
            plan.Strip(k + "cidade", () => BackdropArt.DrawFar(hillBack, hillFront, 911, 70, lit, building, 0.6f), 0.9f, 4.3f,
                SceneryOrder.Far);
            plan.Strip(k + "bairro", () => PropArt.DrawStorefronts(23, ambient, night), 0.3f, 2.9f, SceneryOrder.Mid);
            Color32 leaf = mood == PostoMood.FimDeTarde ? new Color32(70, 110, 60, 255) : new Color32(56, 124, 62, 255);
            plan.Strip(k + "arvores", () => TrackScenery.Lit(BackdropArt.DrawTreeRow(24f, 4.6f,
                    new[] { TreeKind.Palm, TreeKind.Broadleaf, TreeKind.Palm, TreeKind.Ipe }, 1.6f, 77, leaf,
                    new Color32(96, 72, 50, 255), 0.7f), ambient), 0.16f, 3.5f, SceneryOrder.MidProps);

            // ---- chão e muro
            SceneryStrip ground = plan.Strip(k + "chao", () => PostoArt.DrawGround(ambient, night), 0f, BackY, SceneryOrder.Road, 1f);
            ground.fromM = -HalfWidthM;
            ground.toM = HalfWidthM;
            SceneryStrip wall = plan.Strip(k + "muro", () => PostoArt.DrawBackWall(ambient), 0f, BackY, SceneryOrder.Wall);
            wall.fromM = -HalfWidthM;
            wall.toM = HalfWidthM;

            // ---- construções
            Color32 facade = night ? new Color32(150, 156, 196, 255) : ambient;
            plan.Prop(k + "loja", () => PostoArt.DrawStore(facade, lit), 4.6f, BackY, SceneryOrder.WallProps, new Vector2(0.5f, 0f));
            plan.Prop(k + "oleo", () => PostoArt.DrawOilBay(facade, lit), -20.5f, BackY, SceneryOrder.WallProps, new Vector2(0.5f, 0f));

            // ---- cobertura e ilhas
            Color32 canopyTint = night ? new Color32(168, 172, 206, 255) : ambient;
            plan.Prop(k + "cobertura", () => PostoArt.DrawCanopy(canopyTint, lit, "POSTO RACHA BRASIL"), 0f,
                IslandY + PostoArt.CanopyClearM - 0.04f, 82, new Vector2(0.5f, 0f));
            for (int i = 0; i < IslandX.Length; i++)
            {
                int number = i + 1;
                Color32 islandLight = night ? covered : ambient;
                plan.Prop(k + "ilha" + number, () => PostoArt.DrawIsland(islandLight, lit, number), IslandX[i], IslandY,
                    Depth(IslandY), new Vector2(0.5f, 0f));
                plan.Prop(k + "faixa", () => PostoArt.DrawBayPaint(ambient), IslandX[i], IslandY - 0.1f, SceneryOrder.RoadPaint,
                    new Vector2(0.5f, 0.5f));
            }

            // ---- totem, calibrador, palmeiras e poste
            plan.Prop(k + "totem", () => PostoArt.DrawTotem(facade, lit), 17.2f, 1.7f, Depth(1.7f), new Vector2(0.5f, 0f));
            plan.Prop(k + "calibrador", () => PostoArt.DrawAirTower(ambient, lit), 23.2f, 1.9f, Depth(1.9f), new Vector2(0.5f, 0f));
            foreach (float x in new[] { -30.5f, -27.4f, 26.5f, 29.6f })
            {
                float palmX = x;
                int seed = Mathf.RoundToInt(x * 7f) + 400;
                plan.Prop(k + "palmeira" + seed, () => TrackScenery.Lit(BackdropArt.DrawTree(TreeKind.Palm, SceneryArt.Px(5.6f), seed,
                    leaf, new Color32(110, 84, 58, 255)), ambient), palmX, 2.0f, Depth(2.0f), new Vector2(0.5f, 0f));
            }

            // Na calçada, bem perto da câmera: anda mais que o resto e dá profundidade.
            foreach (float x in new[] { -14f, 13f })
            {
                float lampX = x;
                SceneryProp lamp = plan.Prop(k + "poste", () => PropArt.DrawStreetLamp(5.2f,
                    SceneryArt.Multiply(new Color32(150, 148, 142, 255), ambient), lit ? Sodium : new Color32(200, 200, 196, 255)),
                    lampX, -3.45f, SceneryOrder.ForegroundProps, new Vector2(40f / 200f, 0f));
                lamp.parallax = -0.35f;
                if (!lit) continue;
                SceneryProp glow = plan.Prop("posto_poste_luz", () => PropArt.DrawGlow(70, Sodium, 0.9f), lampX + 1.15f,
                    -3.45f + 5.35f, SceneryOrder.ForegroundGlow, new Vector2(0.5f, 0.5f));
                glow.glow = true;
                glow.parallax = -0.35f;
            }

            if (lit) Lights(plan, night);
            Cars(plan, k, cars, featuredCarId, featuredPaint, ambient, covered, night, lit);
            People(plan, k, ambient, covered, night);
            return plan;
        }

        /// <summary>Ordem de desenho de quem está no pátio: quem está mais na frente cobre quem está atrás.</summary>
        public static int Depth(float y)
        {
            return Mathf.RoundToInt(30f - y * 12f);
        }

        private static bool Covered(float x, float y)
        {
            return Mathf.Abs(x) < PostoArt.CanopyWidthM * 0.5f + 0.8f && y > -2.4f;
        }

        private static void Lights(SceneryPlan plan, bool night)
        {
            float strength = night ? 1f : 0.45f;
            // Luminárias da cobertura e a luz que elas jogam no pátio.
            float lampY = IslandY + PostoArt.CanopyClearM + 0.12f;
            for (float x = -11f; x <= 11.01f; x += 2.75f)
            {
                SceneryProp glow = plan.Prop("posto_led", () => PropArt.DrawGlow(60, CanopyLamp, 0.8f * strength), x, lampY, 84,
                    new Vector2(0.5f, 0.5f));
                glow.glow = true;
            }

            SceneryProp pool = plan.Prop("posto_patio_luz" + night, () => PropArt.DrawLightPool(SceneryArt.Px(31f), SceneryArt.Px(5.6f),
                CanopyLamp, 0.2f * strength), 0f, -0.35f, SceneryOrder.RoadPaint + 1, new Vector2(0.5f, 0.5f));
            pool.glow = true;
            // Vitrine da loja e boxes da troca de óleo.
            SceneryProp store = plan.Prop("posto_loja_luz" + night, () => PropArt.DrawLightPool(SceneryArt.Px(12f), SceneryArt.Px(1.6f),
                new Color32(255, 232, 180, 255), 0.26f * strength), 4.6f, BackY - 0.5f, SceneryOrder.RoadPaint + 1, new Vector2(0.5f, 0.5f));
            store.glow = true;
            SceneryProp bay = plan.Prop("posto_oleo_luz" + night, () => PropArt.DrawLightPool(SceneryArt.Px(8f), SceneryArt.Px(1.8f),
                new Color32(255, 240, 210, 255), 0.22f * strength), -20.5f, BackY - 0.6f, SceneryOrder.RoadPaint + 1, new Vector2(0.5f, 0.5f));
            bay.glow = true;
            // Totem.
            SceneryProp totem = plan.Prop("posto_totem_luz" + night, () => PropArt.DrawGlow(120, new Color32(255, 214, 90, 255), 0.5f * strength),
                17.2f, 1.7f + 5.4f, 85, new Vector2(0.5f, 0.5f));
            totem.glow = true;
        }

        private static void Cars(SceneryPlan plan, string k, IList<CarData> cars, string featuredCarId, Color32? featuredPaint,
            Color32 ambient, Color32 covered, bool night, bool lit)
        {
            var parked = new List<CarData>();
            if (cars != null)
            {
                foreach (CarData car in cars)
                    if (CarBlueprints.Find(car.id) != null) parked.Add(car);
            }

            if (parked.Count == 0) return;
            int featured = parked.FindIndex(c => c.id == featuredCarId);
            if (featured > 0)
            {
                CarData first = parked[featured];
                parked.RemoveAt(featured);
                parked.Insert(0, first);
            }

            for (int i = 0; i < Slots.Length && i < parked.Count; i++)
            {
                CarData car = parked[i];
                Slot slot = Slots[i];
                CarBlueprint blueprint = CarBlueprints.Find(car.id);
                Color32 paint = PlaceholderArt.ToColor32(car.paintColor);
                if (i == 0 && featured >= 0 && featuredPaint.HasValue) paint = featuredPaint.Value;
                Color32 light = night && Covered(slot.x, slot.y) ? covered : ambient;
                bool faceLeft = slot.faceLeft;
                string key = k + "carro_" + car.id + "_" + paint.r + "_" + paint.g + "_" + paint.b + (faceLeft ? "_e" : "_d");
                plan.Prop(key, () => TrackScenery.ParkedCar(blueprint, paint, light, faceLeft), slot.x, slot.y, Depth(slot.y),
                    new Vector2(0.5f, 0f));
                // Sombra embaixo do carro.
                float length = blueprint.LengthM;
                SceneryProp shadow = plan.Prop("posto_sombra_" + Mathf.RoundToInt(length * 10f), () => PropArt.DrawLightPool(
                    SceneryArt.Px(length * 1.04f), SceneryArt.Px(0.34f), new Color32(0, 0, 0, 255), 0.55f), slot.x, slot.y + 0.02f,
                    SceneryOrder.RoadPaint + 2, new Vector2(0.5f, 0.5f));
                shadow.glow = true;
                Leaners(plan, k, i, slot, length, light);
                // Fora da cobertura, alguns ficam de farol aceso.
                if (lit && !Covered(slot.x, slot.y) && i % 2 == 1)
                {
                    float nose = slot.x + (faceLeft ? -1f : 1f) * (length * 0.5f - 0.1f);
                    SceneryProp glow = plan.Prop("posto_farol", () => PropArt.DrawGlow(44, Halogen, 0.9f), nose, slot.y + 0.62f,
                        Depth(slot.y) + 1, new Vector2(0.5f, 0.5f));
                    glow.glow = true;
                }
            }
        }

        /// <summary>Uma roda de conversa: quem está do lado de lá aparece de frente, quem está do lado de cá, de costas.</summary>
        private struct Circle
        {
            public float x;
            public float y;
            public int people;
            public bool extras;

            public Circle(float x, float y, int people, bool extras = false)
            {
                this.x = x;
                this.y = y;
                this.people = people;
                this.extras = extras;
            }
        }

        private static readonly Circle[] Circles =
        {
            new Circle(-3.5f, -1.2f, 5, true),
            new Circle(3.6f, -1.3f, 4),
            new Circle(-0.2f, 0.75f, 4),
            new Circle(8.4f, 0.7f, 5, true),
            new Circle(-8.6f, 0.7f, 4),
            new Circle(-13.2f, -1.4f, 4),
            new Circle(13.4f, -1.3f, 5),
            new Circle(-16.6f, 0.9f, 3),
            new Circle(16.3f, 0.5f, 3),
            new Circle(22.3f, 0.4f, 4, true),
            new Circle(-22.4f, -0.9f, 3),
            new Circle(4.6f, 1.95f, 3)
        };

        private static readonly NearPose[][] Talk =
        {
            new[] { NearPose.Idle, NearPose.Point, NearPose.Idle, NearPose.HandsOnHips },
            new[] { NearPose.HandsOnHips, NearPose.Idle },
            new[] { NearPose.Idle, NearPose.HandsOnHips, NearPose.Point },
            new[] { NearPose.Idle, NearPose.Idle, NearPose.Film }
        };

        /// <summary>Distância da cadeira de praia ao centro da roda (m).</summary>
        private const float ChairX = 1.75f;

        /// <summary>De que lado da roda fica a cadeira: à esquerda (−1) na roda ao lado do carro de destaque, para não ficar atrás dele.</summary>
        private static float ChairSide(Circle circle)
        {
            return circle.x > -5f && circle.x < 0f && circle.y < 0f ? -1f : 1f;
        }

        private static readonly SidePose[][] SideTalk =
        {
            new[] { SidePose.Stand, SidePose.Gesture, SidePose.Stand },
            new[] { SidePose.Crossed, SidePose.Gesture },
            new[] { SidePose.Stand, SidePose.Point, SidePose.Gesture },
            new[] { SidePose.Stand, SidePose.Phone, SidePose.Phone }
        };

        private static readonly SidePose[][] LeanTalk =
        {
            new[] { SidePose.Crossed, SidePose.Crossed, SidePose.Gesture },
            new[] { SidePose.Crossed, SidePose.Phone },
            new[] { SidePose.Stand, SidePose.Gesture, SidePose.Crossed }
        };

        /// <summary>Quem encosta em cada vaga: na frente do carro, na traseira e de costas na porta (deslocamento em m; NaN = ninguém).</summary>
        private struct Lean
        {
            public bool nose;
            public bool tail;
            public float door;

            public Lean(bool nose, bool tail, float door = float.NaN)
            {
                this.nose = nose;
                this.tail = tail;
                this.door = door;
            }
        }

        // Na mesma ordem das vagas. O carro de destaque fica com a lateral livre.
        private static readonly Lean[] Leans =
        {
            new Lean(false, true, 0.45f),
            new Lean(true, false, -0.55f),
            new Lean(false, true),
            new Lean(true, false, 0.5f),
            new Lean(false, true, -0.4f),
            new Lean(true, false),
            new Lean(false, true, 0.35f),
            new Lean(false, true),
            new Lean(true, false, 0.2f),
            new Lean(false, false, -0.3f)
        };

        /// <summary>Gente encostada no carro: de lado no capô ou na traseira, de frente para a câmera com as costas na porta.</summary>
        private static void Leaners(SceneryPlan plan, string k, int index, Slot slot, float length, Color32 light)
        {
            if (index >= Leans.Length) return;
            Lean lean = Leans[index];
            var dice = new SceneryArt.Dice(4100 + index * 17);
            Color32 screen = plan.screenLight;
            float y = slot.y - 0.06f;
            for (int end = 0; end < 2; end++)
            {
                bool atNose = end == 0;
                if (atNose ? !lean.nose : !lean.tail) continue;
                // A ponta do carro onde a pessoa encosta; ela olha para fora.
                bool right = atNose != slot.faceLeft;
                float x = slot.x + (right ? 1f : -1f) * (length * 0.5f + 0.02f);
                PersonLook look = PersonLook.Random(dice.Range(0, 100000)).Lit(light);
                SidePose[] poses = look.prop == PersonProp.Phone ? LeanTalk[1] : LeanTalk[dice.Range(0, LeanTalk.Length)];
                if (look.prop != PersonProp.Phone && poses == LeanTalk[1]) poses = LeanTalk[0];
                look.prop = PersonProp.None;
                SidePerson(plan, k + "encostado" + index + (atNose ? "f" : "t"), look, poses, screen, !right, true, x, y,
                    dice.Range(0f, 40f)).group = LeanGroup;
            }

            if (float.IsNaN(lean.door)) return;
            PersonLook doorLook = PersonLook.Random(dice.Range(0, 100000)).Lit(light);
            doorLook.prop = PersonProp.None;
            Person(plan, k + "porta" + index, doorLook, new[] { NearPose.Crossed, NearPose.Crossed, NearPose.HandsOnHips }, screen, true,
                slot.x + lean.door, slot.y - 0.1f, dice.Range(0f, 40f)).group = LeanGroup;
        }

        private static void People(SceneryPlan plan, string k, Color32 ambient, Color32 covered, bool night)
        {
            var dice = new SceneryArt.Dice(1989);
            Color32 screen = plan.screenLight;
            int id = 0;
            foreach (Circle circle in Circles)
            {
                Color32 light = night && Covered(circle.x, circle.y) ? covered : ambient;
                for (int i = 0; i < circle.people; i++)
                {
                    // Metade de lá (de frente), metade de cá (de costas), em volta do centro.
                    bool front = i % 2 == 0;
                    float spread = (i / 2 - (circle.people - 1) / 4f) * 0.7f + dice.Range(-0.1f, 0.1f);
                    float x = circle.x + spread + (front ? 0.16f : -0.16f);
                    float y = circle.y + (front ? 0.24f : -0.3f) + dice.Range(-0.05f, 0.05f);
                    PersonLook look = PersonLook.Random(dice.Range(0, 100000)).Lit(light);
                    if (look.prop == PersonProp.Flag) look.prop = PersonProp.None;
                    // Quem fecha a roda nas pontas aparece de lado, virado para o meio.
                    bool rightEnd = circle.people >= 4 && i == circle.people - 1;
                    bool leftEnd = circle.people >= 5 && i == circle.people - 2;
                    if (rightEnd || leftEnd)
                    {
                        float reach = (circle.people - 1) / 4f * 0.7f + 0.62f;
                        SidePose[] side = look.prop == PersonProp.Phone ? SideTalk[SideTalk.Length - 1] : SideTalk[dice.Range(0, SideTalk.Length - 1)];
                        // Nas rodas com isopor, quem fecha a ponta do lado da cadeira de praia está sentado nela.
                        bool chairLeft = ChairSide(circle) < 0f;
                        if (circle.extras && (chairLeft ? leftEnd : rightEnd))
                        {
                            SidePerson(plan, k + "p" + (id++), look, side, screen, !chairLeft, false,
                                circle.x + ChairSide(circle) * (ChairX + 0.12f), circle.y - 0.22f, dice.Range(0f, 40f), true);
                            continue;
                        }

                        SidePerson(plan, k + "p" + (id++), look, side, screen, rightEnd, false, circle.x + (rightEnd ? reach : -reach),
                            circle.y - 0.04f + dice.Range(-0.05f, 0.05f), dice.Range(0f, 40f));
                        continue;
                    }

                    NearPose[] poses = Talk[dice.Range(0, Talk.Length)];
                    if (look.prop != PersonProp.Phone) poses = Talk[dice.Range(0, Talk.Length - 1)];
                    Person(plan, k + "p" + (id++), look, poses, screen, front, x, y, dice.Range(0f, 40f));
                }

                if (!circle.extras) continue;
                plan.Prop(k + "isopor" + id, () => PostoArt.DrawCooler(light), circle.x + 0.1f, circle.y - 0.05f, Depth(circle.y - 0.05f),
                    new Vector2(0.5f, 0f));
                Color32 cloth = dice.Pick(new[] { PostoArt.Blue, PostoArt.Orange, new Color32(40, 150, 90, 255) });
                float chairX = circle.x + ChairSide(circle) * ChairX;
                bool mirror = ChairSide(circle) > 0f;
                plan.Prop(k + "cadeira" + id, () => PostoArt.DrawBeachChair(light, cloth, mirror), chairX, circle.y - 0.2f,
                    Depth(circle.y - 0.2f), new Vector2(0.5f, 0f));
            }

            // Mais cadeiras de praia com gente sentada, do lado esquerdo de algumas rodas.
            foreach (int index in new[] { 4, 6, 8, 10 })
            {
                Circle circle = Circles[index];
                Color32 light = night && Covered(circle.x, circle.y) ? covered : ambient;
                float x = circle.x - ((circle.people - 1) / 4f * 0.7f + (circle.people >= 5 ? 1.5f : 0.95f));
                float y = circle.y - 0.18f;
                Color32 cloth = dice.Pick(new[] { PostoArt.Yellow, PostoArt.Orange, new Color32(40, 150, 90, 255) });
                plan.Prop(k + "cadeiraE" + index, () => PostoArt.DrawBeachChair(light, cloth, false), x, y, Depth(y), new Vector2(0.5f, 0f));
                PersonLook look = PersonLook.Random(dice.Range(0, 100000)).Lit(light);
                SidePose[] poses = look.prop == PersonProp.Phone ? SideTalk[SideTalk.Length - 1] : SideTalk[dice.Range(0, SideTalk.Length - 1)];
                look.prop = PersonProp.None;
                SidePerson(plan, k + "sentadoE" + index, look, poses, screen, false, false, x - 0.12f, y - 0.02f, dice.Range(0f, 40f), true);
            }

            // Bancos encostados na parede, com gente sentada de frente.
            foreach (Vector3 bench in new[] { new Vector3(1.9f, 2f, 3f), new Vector3(-13.9f, 2f, 2f), new Vector3(12.6f, 2f, 2f) })
            {
                float benchX = bench.x;
                int seats = Mathf.RoundToInt(bench.z);
                float y = BackY - 0.22f;
                Color32 light = night && Covered(benchX, y) ? covered : ambient;
                plan.Prop(k + "banco" + seats, () => PostoArt.DrawBench(light, seats * 0.62f + 0.2f), benchX, y, Depth(y), new Vector2(0.5f, 0f));
                for (int i = 0; i < seats; i++)
                {
                    PersonLook look = PersonLook.Random(dice.Range(0, 100000)).Lit(light);
                    NearPose[] poses = look.prop == PersonProp.Phone
                        ? new[] { NearPose.Idle, NearPose.Film, NearPose.Idle }
                        : dice.Pick(new[] { new[] { NearPose.Idle, NearPose.Crossed }, new[] { NearPose.Idle, NearPose.Point, NearPose.Idle } });
                    look.prop = PersonProp.None;
                    Person(plan, k + "banco" + (id++), look, poses, screen, true, benchX + (i - (seats - 1) * 0.5f) * 0.62f, y - 0.03f,
                        dice.Range(0f, 40f), true);
                }
            }

            // Frentistas, de uniforme amarelo e azul.
            Color32 staffLight = night ? covered : ambient;
            PersonLook attendant = PersonLook.Staff(12, PostoArt.Yellow, "POSTO").Lit(staffLight);
            Person(plan, k + "frentista1", attendant, new[] { NearPose.Idle, NearPose.HandsOnHips }, screen, true, -6.9f, IslandY - 0.25f, 3f);
            PersonLook attendant2 = PersonLook.Staff(31, PostoArt.Yellow, "POSTO").Lit(staffLight);
            Person(plan, k + "frentista2", attendant2, new[] { NearPose.Idle, NearPose.Point, NearPose.Idle }, screen, false, 9.9f,
                IslandY - 0.4f, 11f);

            // Gente passando na calçada, de costas para a câmera.
            foreach (float x in new[] { -6.2f, -5.5f, 6.9f, 20.4f, 21.1f, -24.5f })
            {
                PersonLook look = PersonLook.Random(dice.Range(0, 100000)).Lit(ambient);
                look.prop = PersonProp.None;
                Person(plan, k + "calcada" + (id++), look, Talk[dice.Range(0, 3)], screen, false, x, -3.4f + dice.Range(-0.08f, 0.08f),
                    dice.Range(0f, 40f));
            }
        }

        private static SceneryProp Person(SceneryPlan plan, string key, PersonLook look, NearPose[] poses, Color32 screen, bool front,
            float x, float y, float phase, bool sit = false)
        {
            var frames = new System.Func<PixelCanvas>[poses.Length];
            for (int i = 0; i < poses.Length; i++)
            {
                NearPose pose = poses[i];
                frames[i] = () => PersonArt.DrawNear(look, pose, screen, front, 164, sit);
            }

            return AddPerson(plan, key, frames, x, y, phase);
        }

        /// <summary>Pessoa de perfil; com <paramref name="lean"/>, encostada no que está atrás dela.</summary>
        private static SceneryProp SidePerson(SceneryPlan plan, string key, PersonLook look, SidePose[] poses, Color32 screen, bool faceLeft,
            bool lean, float x, float y, float phase, bool sit = false)
        {
            var frames = new System.Func<PixelCanvas>[poses.Length];
            for (int i = 0; i < poses.Length; i++)
            {
                SidePose pose = poses[i];
                frames[i] = () => PersonArt.DrawSide(look, pose, screen, faceLeft, lean, sit);
            }

            return AddPerson(plan, key, frames, x, y, phase);
        }

        private static SceneryProp AddPerson(SceneryPlan plan, string key, System.Func<PixelCanvas>[] frames, float x, float y, float phase)
        {
            var person = new SceneryProp
            {
                key = key,
                frames = frames,
                pivot = new Vector2(0.5f, PersonArt.NearFootY / (float)PersonArt.NearHeight),
                along = x,
                y = y,
                order = Depth(y),
                motion = PropMotion.Talk,
                phase = phase
            };
            plan.props.Add(person);
            return person;
        }

        /// <summary>
        /// Qual pose mostrar agora para quem está conversando: cada pessoa segura a pose por uns
        /// segundos e troca no seu próprio tempo.
        /// </summary>
        public static int TalkFrame(float clock, float phase, int frames)
        {
            if (frames <= 1) return 0;
            float period = 1.6f + Mathf.Repeat(phase * 0.37f, 1.9f);
            int step = Mathf.FloorToInt((clock + phase) / period);
            return PlaceholderArt.Hash(step, Mathf.RoundToInt(phase * 10f)) % frames;
        }
    }
}
