using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Visão Lateral: a pista vista de lado, os dois carros lado a lado, fundo em parallax,
    /// pinheirinho na largada e fumaça do burnout.
    ///
    /// A cena é montada por código com 1 unidade = 1 metro. Eixo X = ao longo da pista; no eixo Y
    /// a largura da pista é "achatada" pela metade (<see cref="DepthScale"/>), então a pista do
    /// jogador fica embaixo (mais perto da câmera) e a do adversário em cima.
    /// </summary>
    public sealed class SideViewRig : MonoBehaviour
    {
        /// <summary>Quanto de Y vale cada metro de largura da pista.</summary>
        public const float DepthScale = 0.5f;

        private const float BaseOrthoSize = 4.6f;
        private const float MaxOrthoSize = 6.6f;
        private const float CameraCenterY = 1.0f;
        private const float ResultRiseM = 0.7f;

        // Ordem de desenho (quanto maior, mais na frente). O cenário usa SceneryOrder.
        private const int OrderRoadPaint = SceneryOrder.RoadPaint;
        private const int OrderFarLane = 10;
        private const int OrderTree = 30;
        private const int OrderNearLane = 50;

        private sealed class SideCar
        {
            public Transform root;
            public Transform pivot;
            public SpriteRenderer body;
            public SpriteRenderer rearWheel;
            public SpriteRenderer frontWheel;
            public SpriteRenderer chute;
            public SpriteRenderer flame;
            public SpriteRenderer nitroFlame;
        }

        private readonly SceneryView scenery = new SceneryView();
        private readonly List<SideCar> cars = new List<SideCar>();
        private SpriteRenderer[] smokeRenderers;
        private SpriteRenderer[] flameRenderers;
        private SpriteRenderer[] pieceRenderers;
        private SpriteRenderer[] sparkRenderers;
        private SpriteRenderer[] stainRenderers;
        private readonly SpriteRenderer[] puddleRenderers = new SpriteRenderer[2];
        private readonly SpriteRenderer[] fireGlows = new SpriteRenderer[2];
        private readonly int[] stainFluid = new int[WreckFx.StainCapacity];
        private Transform world;
        private Color carTint = Color.white;
        private float cameraX;
        private float viewWidth = 16f;
        private float viewHeight = 9f;
        private TreeView tree;
        private float orthoSize = BaseOrthoSize;
        private float lead = 2.5f;
        private float rise;

        public Camera Camera { get; private set; }

        private void Awake()
        {
            EnsureCamera();
        }

        private void EnsureCamera()
        {
            if (Camera != null) return;
            var go = new GameObject("Câmera Lateral");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, CameraCenterY, -10f);
            Camera = go.AddComponent<Camera>();
            Camera.orthographic = true;
            Camera.orthographicSize = BaseOrthoSize;
            Camera.clearFlags = CameraClearFlags.SolidColor;
            Camera.nearClipPlane = 0.1f;
            Camera.farClipPlane = 50f;
        }

        private static float LaneY(float lateralM)
        {
            return lateralM * DepthScale;
        }

        // =====================================================================
        //  MONTAGEM
        // =====================================================================

        /// <summary>Monta a pista e os carros de uma corrida nova.</summary>
        public void Build(DragRaceSession session, IList<LaneVisual> visuals)
        {
            EnsureCamera();
            if (world != null) Destroy(world.gameObject);
            cars.Clear();

            world = new GameObject("Pista").transform;
            world.SetParent(transform, false);

            TrackData track = session.Setup.track;
            float distance = session.RaceDistanceM;
            float shutdownEnd = distance + session.ShutdownLengthM;
            var context = new SceneryContext
            {
                raceDistanceM = distance,
                shutdownEndM = shutdownEnd,
                roadStartM = -60f,
                roadEndM = shutdownEnd + 80f,
                // Pista oficial segue o relógio de quem joga: à noite, com os refletores acesos.
                officialNight = LocalClock.IsNightNow
            };

            // ---- cenário da pista (céu, fundo, arquibancada, chão, placas, gente)
            scenery.Build(world, Camera, track, context);
            carTint = scenery.CarTint;

            Sprite water = scenery.WaterSprite;
            for (int i = 0; i < visuals.Count && water != null; i++)
            {
                // A poça fica embaixo das rodas de tração de cada carro.
                LaneVisual visual = visuals[i];
                float axle = visual.rearDriven && !visual.frontDriven ? visual.sideArt.rearAxle.x : visual.sideArt.frontAxle.x;
                SpriteRenderer puddle = SceneKit.Sprite(world, "Box de burnout", water, OrderRoadPaint + 2);
                puddle.transform.localPosition = new Vector3(RaceConstants.BurnoutBoxM - visual.LengthM * 0.5f + axle,
                    LaneY(visual.lateralM) - 0.05f, 0f);
            }

            // ---- pinheirinho
            tree = new TreeView(world, session.Setup.treeMode, scenery.Plan.light);
            tree.Root.localPosition = new Vector3(TrackLayout.TreeAlongM, 0f, 0f);
            tree.SetSortingOrder(OrderTree);

            // ---- carros
            for (int i = 0; i < visuals.Count; i++)
                cars.Add(CreateCar(visuals[i], i == 0 ? OrderNearLane : OrderFarLane));

            // ---- fumaça
            smokeRenderers = new SpriteRenderer[SmokeSystem.Capacity];
            for (int i = 0; i < smokeRenderers.Length; i++)
            {
                smokeRenderers[i] = SceneKit.Sprite(world, "Fumaça", PlaceholderArt.SmokePuff, OrderNearLane + 8);
                smokeRenderers[i].enabled = false;
            }

            BuildWreckRenderers();

            orthoSize = BaseOrthoSize;
            lead = 2.5f;
            rise = 0f;
        }

        /// <summary>Renderizadores das quebras (fogo, peças, faíscas, manchas), todos escondidos até precisar.</summary>
        private void BuildWreckRenderers()
        {
            flameRenderers = Pool("Fogo", WreckFx.FlameCapacity, WreckArt.Sprites.Flame(0), OrderNearLane + 7);
            pieceRenderers = Pool("Peça", WreckFx.PieceCapacity, WreckArt.Sprites.Debris(0), OrderNearLane + 9);
            sparkRenderers = Pool("Faísca", WreckFx.SparkCapacity, WreckArt.Sprites.Spark, OrderNearLane + 9);
            stainRenderers = Pool("Mancha", WreckFx.StainCapacity, WreckArt.Sprites.Drop(FluidKind.Oil), OrderRoadPaint + 3);
            for (int i = 0; i < stainFluid.Length; i++) stainFluid[i] = -1;
            for (int i = 0; i < puddleRenderers.Length; i++)
            {
                puddleRenderers[i] = SceneKit.Sprite(world, "Poça", WreckArt.Sprites.Puddle(FluidKind.Oil), OrderRoadPaint + 3);
                puddleRenderers[i].enabled = false;
                fireGlows[i] = SceneKit.Sprite(world, "Clarão do fogo", PlaceholderArt.SmokePuff, OrderNearLane + 6);
                fireGlows[i].enabled = false;
            }
        }

        private SpriteRenderer[] Pool(string name, int count, Sprite sprite, int order)
        {
            var renderers = new SpriteRenderer[count];
            for (int i = 0; i < count; i++)
            {
                renderers[i] = SceneKit.Sprite(world, name, sprite, order);
                renderers[i].enabled = false;
            }

            return renderers;
        }

        private SideCar CreateCar(LaneVisual visual, int order)
        {
            CarSideArt art = visual.sideArt;
            var car = new SideCar();
            car.root = new GameObject("Carro " + visual.lane.driverName).transform;
            car.root.SetParent(world, false);

            // A carroceria gira em torno do eixo traseiro (agacha e empina por ali).
            car.pivot = new GameObject("Carroceria").transform;
            car.pivot.SetParent(car.root, false);
            car.pivot.localPosition = new Vector3(art.rearAxle.x, art.rearAxle.y, 0f);
            car.body = SceneKit.Sprite(car.pivot, "Lataria", art.body, order + 2);
            car.body.transform.localPosition = new Vector3(-art.rearAxle.x, -art.rearAxle.y, 0f);

            car.rearWheel = SceneKit.Sprite(car.root, "Roda traseira", art.wheel, order + 3);
            car.rearWheel.transform.localPosition = new Vector3(art.rearAxle.x, art.rearAxle.y, 0f);
            car.frontWheel = SceneKit.Sprite(car.root, "Roda dianteira", art.wheel, order + 3);
            car.frontWheel.transform.localPosition = new Vector3(art.frontAxle.x, art.frontAxle.y, 0f);

            Sprite flameSprite = PlaceholderArt.Cached("flame", PlaceholderArt.DrawFlame, PlaceholderArt.SidePpu,
                new Vector2(1f, 0.5f));
            car.flame = SceneKit.Sprite(car.pivot, "Fogo do escape", flameSprite, order + 1);
            car.flame.transform.localPosition = new Vector3(-art.lengthM * 0.5f - art.rearAxle.x + 0.05f, 0.30f - art.rearAxle.y, 0f);
            car.flame.enabled = false;

            Sprite nitroSprite = PlaceholderArt.Cached("nitro_flame", PlaceholderArt.DrawNitroFlame, PlaceholderArt.SidePpu,
                new Vector2(1f, 0.5f));
            car.nitroFlame = SceneKit.Sprite(car.pivot, "Chama do nitro", nitroSprite, order + 2);
            car.nitroFlame.transform.localPosition = car.flame.transform.localPosition;
            car.nitroFlame.enabled = false;

            Sprite chuteSprite = PlaceholderArt.Cached("chute_side", PlaceholderArt.DrawChuteSide, PlaceholderArt.SidePpu,
                new Vector2(1f, 0.5f));
            car.chute = SceneKit.Sprite(car.root, "Paraquedas", chuteSprite, order + 1);
            car.chute.transform.localPosition = new Vector3(-art.lengthM * 0.5f, 0.75f, 0f);
            car.chute.enabled = false;

            // À noite o carro fica na luz do lugar (o fogo do escape não: ele é a luz).
            car.body.color = carTint;
            car.rearWheel.color = carTint;
            car.frontWheel.color = carTint;
            car.chute.color = carTint;
            return car;
        }

        // =====================================================================
        //  QUADRO A QUADRO
        // =====================================================================

        public void Render(DragRaceSession session, IList<LaneVisual> visuals, SmokeSystem smoke, WreckFx wreck, float dt)
        {
            if (world == null || visuals.Count == 0) return;

            for (int i = 0; i < visuals.Count && i < cars.Count; i++)
                ApplyCar(cars[i], visuals[i]);

            tree.Refresh(session.Tree);
            UpdateCamera(session, visuals, dt);
            scenery.Render(session, visuals, cameraX, viewWidth, viewHeight, dt);
            UpdateSmoke(smoke);
            UpdateWreck(wreck, visuals);
        }

        private void ApplyCar(SideCar car, LaneVisual visual)
        {
            // À noite o carro clareia quando passa embaixo de um poste ou refletor.
            Color light = scenery.Plan != null ? scenery.Plan.CarLightAt(visual.CenterM) : carTint;
            car.rearWheel.color = light;
            car.frontWheel.color = light;
            car.chute.color = light;
            // Lataria chamuscada pelo fogo.
            float scorch = 1f - 0.5f * visual.char01;
            car.body.color = new Color(light.r * scorch, light.g * scorch, light.b * scorch, light.a);

            CarSideArt art = visual.sideArt;
            float jitter = visual.shake01 > 0.02f ? Random.Range(-0.012f, 0.012f) * visual.shake01 : 0f;
            car.root.localPosition = new Vector3(visual.CenterM, LaneY(visual.lateralM) + jitter, 0f);
            car.pivot.localRotation = Quaternion.Euler(0f, 0f, visual.pitchDeg);

            car.rearWheel.transform.localRotation = Quaternion.Euler(0f, 0f,
                -(visual.rearDriven ? visual.drivenAngleDeg : visual.freeAngleDeg));
            car.frontWheel.transform.localRotation = Quaternion.Euler(0f, 0f,
                -(visual.frontDriven ? visual.drivenAngleDeg : visual.freeAngleDeg));

            // Empinando, a roda da frente sobe junto com a carroceria.
            float wheelbase = art.frontAxle.x - art.rearAxle.x;
            float lift = visual.wheelie01 * Mathf.Sin(Mathf.Max(0f, visual.pitchDeg) * Mathf.Deg2Rad) * wheelbase;
            car.frontWheel.transform.localPosition = new Vector3(art.frontAxle.x, art.frontAxle.y + lift, 0f);

            bool flame = visual.flame01 > 0.15f;
            car.flame.enabled = flame;
            if (flame)
            {
                float size = 0.6f + visual.flame01 * 0.9f;
                car.flame.transform.localScale = new Vector3(size, 0.7f + visual.flame01 * 0.5f, 1f);
            }

            // Nitro aberto: chama azul curta, tremendo.
            bool nitro = visual.nitro01 > 0.1f;
            car.nitroFlame.enabled = nitro;
            if (nitro)
            {
                float flicker = Mathf.PerlinNoise(Time.time * 26f, visual.lateralM * 3.7f);
                car.nitroFlame.transform.localScale = new Vector3(
                    visual.nitro01 * (1.15f + flicker * 0.5f), 1.05f + flicker * 0.4f, 1f);
            }

            bool chute = visual.chuteOpen01 > 0.02f;
            car.chute.enabled = chute;
            if (chute)
            {
                float open = visual.chuteOpen01;
                float flutter = 1f + Mathf.Sin(Time.time * 22f) * 0.05f * open;
                car.chute.transform.localScale = new Vector3(0.5f + open * 0.9f, open * 1.25f * flutter, 1f);
            }
        }

        private void UpdateCamera(DragRaceSession session, IList<LaneVisual> visuals, float dt)
        {
            if (UpdateResultCamera(session, visuals[0], dt)) return;

            LaneVisual player = visuals[0];
            float aspect = Mathf.Max(0.5f, Camera.aspect);
            float targetSize = BaseOrthoSize;
            // Sozinho, o carro fica um pouco atrás do centro para o jogador ver a pista à frente.
            float targetLead = 2.5f + Mathf.Clamp(player.speedMs * 0.05f, 0f, 3f);

            if (visuals.Count > 1)
            {
                // Enquanto a diferença é pequena, o quadro abre e centraliza para caberem os dois;
                // se o adversário sumiu na frente (ou ficou para trás), volta a fechar no jogador.
                float gap = visuals[1].positionM - player.positionM;
                float distance = Mathf.Abs(gap);
                float together = 1f - Mathf.InverseLerp(14f, 22f, distance);
                float fitSize = Mathf.Clamp((distance * 0.5f + 4.5f) / aspect, BaseOrthoSize, MaxOrthoSize);
                targetSize = Mathf.Lerp(BaseOrthoSize, fitSize, together);
                targetLead = Mathf.Lerp(targetLead, gap * 0.5f, together);
            }

            // Antes da largada, o quadro adianta um pouco para o pinheirinho aparecer inteiro.
            if (!player.lane.launched) targetLead = Mathf.Max(targetLead, 3.2f);

            // Com o paraquedas aberto, sobra espaço atrás do carro para ele aparecer.
            targetLead -= player.chuteOpen01 * 2.5f;

            // O carro do jogador nunca sai do quadro.
            float maxLead = targetSize * aspect - player.LengthM * 0.5f - 1.2f;
            targetLead = Mathf.Clamp(targetLead, -maxLead, maxLead);

            float blend = 1f - Mathf.Exp(-4f * dt);
            orthoSize = Mathf.Lerp(orthoSize, targetSize, blend);
            lead = Mathf.Lerp(lead, targetLead, blend);
            rise = Mathf.Lerp(rise, 0f, blend);
            PlaceCamera(player);
        }

        /// <summary>
        /// Com o resultado na tela, a câmera vai até o placar da chegada e o deixa na faixa da direita
        /// que o painel (deslocado para a esquerda) deixa livre. Sem placar, ou em tela estreita,
        /// segue o jogador como sempre.
        /// </summary>
        private bool UpdateResultCamera(DragRaceSession session, LaneVisual player, float dt)
        {
            SceneryPlan plan = scenery.Plan;
            if (session == null || !session.IsFinished || session.Result == null || plan == null || !plan.hasScoreboard)
                return false;

            float aspect = Mathf.Max(0.5f, Camera.aspect);
            float width = Ui.VirtualHeight * aspect;
            if (!ResultLayout.Fits(width)) return false;
            ResultLayout.MarkScoreboardShown();

            float viewW = BaseOrthoSize * 2f * aspect;
            float targetX = plan.scoreboardAlong - (ResultLayout.Scoreboard01(width) - 0.5f) * viewW;
            // Mais devagar que o acompanhamento normal: a câmera passeia até o placar.
            float blend = 1f - Mathf.Exp(-2.5f * dt);
            orthoSize = Mathf.Lerp(orthoSize, BaseOrthoSize, blend);
            lead = Mathf.Lerp(lead, targetX - player.CenterM, blend);
            // Sobe um pouco para o letreiro do placar (SEG / KM/H) não cortar na borda de cima.
            rise = Mathf.Lerp(rise, ResultRiseM, blend);
            PlaceCamera(player);
            return true;
        }

        private void PlaceCamera(LaneVisual player)
        {
            float aspect = Mathf.Max(0.5f, Camera.aspect);
            Camera.orthographicSize = orthoSize;
            float cameraX = player.CenterM + lead;
            // Mantém o chão no mesmo lugar da tela quando o quadro abre.
            float cameraY = CameraCenterY + (orthoSize - BaseOrthoSize) * 0.55f + rise;
            Camera.transform.localPosition = new Vector3(cameraX, cameraY, -10f);

            viewWidth = orthoSize * 2f * aspect;
            viewHeight = orthoSize * 2f;
            this.cameraX = cameraX;
        }

        private void UpdateSmoke(SmokeSystem smoke)
        {
            for (int i = 0; i < smokeRenderers.Length; i++)
            {
                SmokeSystem.Particle particle = smoke.particles[i];
                SpriteRenderer renderer = smokeRenderers[i];
                if (!particle.alive)
                {
                    if (renderer.enabled) renderer.enabled = false;
                    continue;
                }

                renderer.enabled = true;
                renderer.sortingOrder = (particle.lane == 0 ? OrderNearLane : OrderFarLane) + 8;
                renderer.transform.localPosition = new Vector3(particle.along, LaneY(particle.lateral) + particle.height, 0f);
                renderer.transform.localScale = new Vector3(particle.size, particle.size, 1f);
                float shade = Mathf.Lerp(0.92f - 0.25f * (particle.age / particle.life), 1f, particle.bright);
                Color tint = Color.Lerp(SmokeSystem.Tint(particle), particle.tint, particle.bright);
                // À noite a fumaça pega a cor da luz do lugar, como o resto (o vapor da purga, bem menos).
                Color light = Color.Lerp(carTint, Color.white, particle.bright);
                renderer.color = new Color(shade * tint.r * light.r, shade * tint.g * light.g, shade * tint.b * light.b,
                    SmokeSystem.Alpha(particle));
            }
        }

        // =====================================================================
        //  QUEBRAS
        // =====================================================================

        private void UpdateWreck(WreckFx wreck, IList<LaneVisual> visuals)
        {
            if (wreck == null || flameRenderers == null) return;

            // ---- fogo: é luz, não pega a cor da noite
            for (int i = 0; i < flameRenderers.Length; i++)
            {
                WreckFx.Flame flame = wreck.flames[i];
                SpriteRenderer renderer = flameRenderers[i];
                if (!flame.alive)
                {
                    if (renderer.enabled) renderer.enabled = false;
                    continue;
                }

                renderer.enabled = true;
                renderer.sprite = WreckArt.Sprites.Flame(flame.variant);
                renderer.sortingOrder = LaneOrder(flame.lane) + 7;
                renderer.transform.localPosition = new Vector3(flame.along, LaneY(flame.lateral) + flame.height, 0f);
                float scale = WreckFx.FlameScale(flame);
                renderer.transform.localScale = new Vector3(scale, scale, 1f);
                renderer.color = WreckFx.FlameColor(flame);
            }

            for (int lane = 0; lane < fireGlows.Length; lane++)
            {
                LaneVisual visual = lane < visuals.Count ? visuals[lane] : null;
                SpriteRenderer glow = fireGlows[lane];
                bool on = visual != null && visual.fire01 > 0.02f;
                glow.enabled = on;
                if (!on) continue;
                float flicker = 0.85f + 0.15f * Mathf.Sin(Time.time * 31f + lane * 2f) * Mathf.Sin(Time.time * 17f);
                float size = (1.4f + 1.2f * visual.fire01) * flicker;
                glow.sortingOrder = LaneOrder(lane) + 6;
                glow.transform.localPosition = new Vector3(visual.CenterM + visual.EngineX,
                    LaneY(visual.lateralM) + visual.HoodHeightM + 0.25f, 0f);
                glow.transform.localScale = new Vector3(size, size * 0.85f, 1f);
                float night = 1f - (carTint.r + carTint.g + carTint.b) / 3f;
                // De dia o clarão quase não aparece; à noite ilumina o carro e o chão em volta.
                glow.color = new Color(1f, 0.55f, 0.18f, (0.05f + 0.35f * night) * visual.fire01);
            }

            // ---- pedaços de motor: no ar, na frente de tudo; parados, no chão atrás do carro
            for (int i = 0; i < pieceRenderers.Length; i++)
            {
                WreckFx.Piece piece = wreck.pieces[i];
                SpriteRenderer renderer = pieceRenderers[i];
                if (!piece.alive)
                {
                    if (renderer.enabled) renderer.enabled = false;
                    continue;
                }

                renderer.enabled = true;
                renderer.sprite = WreckArt.Sprites.Debris(piece.variant);
                renderer.sortingOrder = LaneOrder(piece.lane) + (piece.height > 0.05f ? 9 : -1);
                renderer.transform.localPosition = new Vector3(piece.along, LaneY(piece.lateral) + piece.height, 0f);
                renderer.transform.localRotation = Quaternion.Euler(0f, 0f, piece.resting ? 0f : piece.angle);
                renderer.color = carTint;
            }

            // ---- faíscas: riscos espichados na direção em que voam
            for (int i = 0; i < sparkRenderers.Length; i++)
            {
                WreckFx.Spark spark = wreck.sparks[i];
                SpriteRenderer renderer = sparkRenderers[i];
                if (!spark.alive)
                {
                    if (renderer.enabled) renderer.enabled = false;
                    continue;
                }

                renderer.enabled = true;
                renderer.sortingOrder = LaneOrder(spark.lane) + 9;
                renderer.transform.localPosition = new Vector3(spark.along, LaneY(spark.lateral) + spark.height, 0f);
                float angle = Mathf.Atan2(spark.velocityHeight, spark.velocityAlong) * Mathf.Rad2Deg;
                renderer.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
                float speed = Mathf.Sqrt(spark.velocityAlong * spark.velocityAlong + spark.velocityHeight * spark.velocityHeight);
                renderer.transform.localScale = new Vector3(Mathf.Clamp(0.6f + speed * 0.12f, 0.6f, 2.4f), 1f, 1f);
                float fade = 1f - spark.age / spark.life;
                renderer.color = new Color(1f, 0.85f + 0.15f * fade, 0.6f + 0.4f * fade, Mathf.Clamp01(fade * 1.5f));
            }

            // ---- manchas no asfalto
            for (int i = 0; i < stainRenderers.Length; i++)
            {
                WreckFx.Stain stain = wreck.stains[i];
                SpriteRenderer renderer = stainRenderers[i];
                if (!stain.alive)
                {
                    if (renderer.enabled) renderer.enabled = false;
                    continue;
                }

                if (stainFluid[i] != (int)stain.fluid)
                {
                    renderer.sprite = WreckArt.Sprites.Drop(stain.fluid);
                    stainFluid[i] = (int)stain.fluid;
                }

                renderer.enabled = true;
                renderer.transform.localPosition = new Vector3(stain.along, LaneY(stain.lateral), 0f);
                float dropW = WreckArt.DropWidth / WreckArt.Ppu;
                float dropH = WreckArt.DropHeight / WreckArt.Ppu;
                renderer.transform.localScale = new Vector3(stain.length / dropW, stain.width * DepthScale / dropH, 1f);
                renderer.color = carTint;
            }

            for (int lane = 0; lane < puddleRenderers.Length; lane++)
            {
                WreckFx.Puddle puddle = wreck.puddles[lane];
                SpriteRenderer renderer = puddleRenderers[lane];
                renderer.enabled = puddle.active;
                if (!puddle.active) continue;
                renderer.sprite = WreckArt.Sprites.Puddle(puddle.fluid);
                renderer.transform.localPosition = new Vector3(puddle.along, LaneY(puddle.lateral), 0f);
                float scale = puddle.radiusM / WreckArt.PuddleRadiusM;
                renderer.transform.localScale = new Vector3(scale, scale, 1f);
                renderer.color = carTint;
            }
        }

        private static int LaneOrder(int lane)
        {
            return lane == 0 ? OrderNearLane : OrderFarLane;
        }
    }
}
