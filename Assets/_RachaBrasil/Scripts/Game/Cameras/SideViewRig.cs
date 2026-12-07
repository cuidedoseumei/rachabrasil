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

        // Ordem de desenho (quanto maior, mais na frente).
        private const int OrderSky = -100;
        private const int OrderSkyline = -90;
        private const int OrderStands = -80;
        private const int OrderWall = -60;
        private const int OrderRoad = -50;
        private const int OrderRoadPaint = -45;
        private const int OrderFarLane = 10;
        private const int OrderTree = 30;
        private const int OrderNearLane = 50;
        private const int OrderForeground = 90;

        private sealed class ParallaxLayer
        {
            public Transform transform;
            public float factor;
            public float tileWidth;
            public float y;
        }

        private sealed class SideCar
        {
            public Transform root;
            public Transform pivot;
            public SpriteRenderer body;
            public SpriteRenderer rearWheel;
            public SpriteRenderer frontWheel;
            public SpriteRenderer chute;
            public SpriteRenderer flame;
        }

        private readonly List<ParallaxLayer> layers = new List<ParallaxLayer>();
        private readonly List<SideCar> cars = new List<SideCar>();
        private SpriteRenderer[] smokeRenderers;
        private Transform world;
        private Transform sky;
        private TreeView tree;
        private float orthoSize = BaseOrthoSize;
        private float lead = 2.5f;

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
            if (sky != null) Destroy(sky.gameObject);
            layers.Clear();
            cars.Clear();

            world = new GameObject("Pista").transform;
            world.SetParent(transform, false);

            TrackData track = session.Setup.track;
            bool noPrep = track.isNoPrep;
            bool night = SceneKit.IsNight(track);
            float distance = session.RaceDistanceM;
            float shutdownEnd = distance + session.ShutdownLengthM;
            float roadStart = -60f;
            float roadEnd = shutdownEnd + 80f;
            float roadLength = roadEnd - roadStart;
            float roadMiddle = (roadStart + roadEnd) * 0.5f;
            float roadHalf = TrackLayout.RoadHalfWidthM * DepthScale;
            float roadHeight = roadHalf * 2f;
            int roadPixels = Mathf.RoundToInt(roadHeight * PlaceholderArt.SidePpu);
            string suffix = noPrep ? "_noprep" : "_oficial";

            Camera.backgroundColor = night ? new Color32(44, 38, 72, 255) : new Color32(196, 224, 240, 255);

            // ---- céu (acompanha a câmera)
            Sprite skySprite = PlaceholderArt.Cached("sky" + (night ? "_noite" : "_dia"),
                () => PlaceholderArt.DrawSky(night), 1f, new Vector2(0.5f, 0.5f));
            SpriteRenderer skyRenderer = SceneKit.Sprite(Camera.transform, "Céu", skySprite, OrderSky);
            skyRenderer.transform.localPosition = new Vector3(0f, 0f, 20f);
            sky = skyRenderer.transform;

            // ---- fundo em parallax
            float wallTop = roadHalf + TrackLayout.WallHeightM;
            Sprite skyline = PlaceholderArt.Cached("skyline" + (night ? "_noite" : "_dia"),
                () => PlaceholderArt.DrawSkyline(night), 10f, new Vector2(0.5f, 0f));
            AddLayer("Horizonte", skyline, 0.90f, 24f, wallTop + 0.4f, OrderSkyline);

            Sprite stands = PlaceholderArt.Cached("stands" + suffix,
                () => PlaceholderArt.DrawStands(noPrep), 32f, new Vector2(0.5f, 0f));
            AddLayer("Arquibancada", stands, 0.30f, 6f, wallTop - 0.05f, OrderStands);

            // ---- pista, mureta e a faixa da frente (paradas no mundo)
            Sprite asphalt = PlaceholderArt.Cached("asphalt" + suffix + roadPixels,
                () => PlaceholderArt.DrawAsphaltTile(noPrep, roadPixels, TrackLayout.RoadHalfWidthM, TrackLayout.LaneLateralM),
                PlaceholderArt.SidePpu, new Vector2(0.5f, 0.5f));
            SpriteRenderer road = SceneKit.Tiled(world, "Asfalto", asphalt, new Vector2(roadLength, roadHeight), OrderRoad);
            road.transform.localPosition = new Vector3(roadMiddle, 0f, 0f);

            Sprite wallSprite = PlaceholderArt.Cached("wall" + suffix, () => PlaceholderArt.DrawWallTile(noPrep),
                PlaceholderArt.SidePpu, new Vector2(0.5f, 0f));
            SpriteRenderer wall = SceneKit.Tiled(world, "Mureta", wallSprite,
                new Vector2(roadLength, TrackLayout.WallHeightM), OrderWall);
            wall.transform.localPosition = new Vector3(roadMiddle, roadHalf, 0f);

            Sprite apronSprite = PlaceholderArt.Cached("apron" + suffix, () => PlaceholderArt.DrawApronTile(noPrep),
                PlaceholderArt.SidePpu, new Vector2(0.5f, 1f));
            SpriteRenderer apron = SceneKit.Tiled(world, "Beira da pista", apronSprite,
                new Vector2(roadLength, 4f), OrderForeground);
            apron.transform.localPosition = new Vector3(roadMiddle, -roadHalf, 0f);

            // ---- pintura do chão
            SpriteRenderer startLine = SceneKit.Box(world, "Linha de largada", new Color32(232, 232, 226, 255),
                new Vector2(0.3f, roadHeight), OrderRoadPaint);
            startLine.transform.localPosition = new Vector3(0f, 0f, 0f);

            Sprite finishSprite = PlaceholderArt.Cached("finish" + roadPixels,
                () => PlaceholderArt.DrawFinishStripe(roadPixels), PlaceholderArt.SidePpu, new Vector2(0.5f, 0.5f));
            SpriteRenderer finish = SceneKit.Sprite(world, "Linha de chegada", finishSprite, OrderRoadPaint);
            finish.transform.localPosition = new Vector3(distance, 0f, 0f);

            Sprite sandSprite = PlaceholderArt.Cached("sand" + roadPixels, () => PlaceholderArt.DrawSandTile(roadPixels),
                PlaceholderArt.SidePpu, new Vector2(0.5f, 0.5f));
            SpriteRenderer sand = SceneKit.Tiled(world, "Caixa de brita", sandSprite, new Vector2(80f, roadHeight), OrderRoadPaint);
            sand.transform.localPosition = new Vector3(shutdownEnd + 40f, 0f, 0f);

            Sprite water = PlaceholderArt.Cached("water", PlaceholderArt.DrawWaterBox, PlaceholderArt.SidePpu,
                new Vector2(0.5f, 0.5f));
            for (int i = 0; i < visuals.Count; i++)
            {
                // A poça fica embaixo das rodas de tração de cada carro.
                LaneVisual visual = visuals[i];
                float axle = visual.rearDriven && !visual.frontDriven ? visual.sideArt.rearAxle.x : visual.sideArt.frontAxle.x;
                SpriteRenderer puddle = SceneKit.Sprite(world, "Box de burnout", water, OrderRoadPaint);
                puddle.transform.localPosition = new Vector3(RaceConstants.BurnoutBoxM - visual.LengthM * 0.5f + axle,
                    LaneY(visual.lateralM) - 0.05f, 0f);
            }

            // ---- placas e postes da chegada
            AddSign(100, 100f, distance, roadHalf);
            AddSign(201, 201f, distance, roadHalf);
            AddSign(402, 402f, distance, roadHalf);
            SpriteRenderer farPost = SceneKit.Box(world, "Poste da chegada", new Color32(110, 112, 122, 255),
                new Vector2(0.18f, 5.2f), OrderWall + 1);
            farPost.transform.localPosition = new Vector3(distance, roadHalf + 2.6f, 0f);
            SpriteRenderer nearPost = SceneKit.Box(world, "Poste da chegada", new Color32(110, 112, 122, 255),
                new Vector2(0.22f, 5.6f), OrderForeground + 1);
            nearPost.transform.localPosition = new Vector3(distance, -roadHalf + 2.8f, 0f);
            Sprite banner = PlaceholderArt.Cached("finish_banner", () => PlaceholderArt.DrawFinishStripe(48),
                PlaceholderArt.SidePpu, new Vector2(0.5f, 0.5f));
            SpriteRenderer flag = SceneKit.Sprite(world, "Faixa da chegada", banner, OrderForeground + 2);
            flag.transform.localPosition = new Vector3(distance, -roadHalf + 5.2f, 0f);
            flag.transform.localScale = new Vector3(0.6f, 0.5f, 1f);

            // ---- pinheirinho
            tree = new TreeView(world, session.Setup.treeMode);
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

            orthoSize = BaseOrthoSize;
            lead = 2.5f;
        }

        private void AddLayer(string name, Sprite sprite, float factor, float tileWidth, float y, int order)
        {
            float height = sprite.bounds.size.y;
            SpriteRenderer renderer = SceneKit.Tiled(world, name, sprite, new Vector2(tileWidth * 9f, height), order);
            layers.Add(new ParallaxLayer { transform = renderer.transform, factor = factor, tileWidth = tileWidth, y = y });
        }

        private void AddSign(int number, float along, float raceDistance, float roadHalf)
        {
            if (along > raceDistance + 0.5f) return;
            Sprite sprite = PlaceholderArt.Cached("sign_" + number, () => PlaceholderArt.DrawSign(number),
                PlaceholderArt.SidePpu, new Vector2(0.5f, 0f));
            SpriteRenderer sign = SceneKit.Sprite(world, "Placa " + number, sprite, OrderWall + 1);
            sign.transform.localPosition = new Vector3(along - 2.5f, roadHalf + 0.6f, 0f);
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

            Sprite chuteSprite = PlaceholderArt.Cached("chute_side", PlaceholderArt.DrawChuteSide, PlaceholderArt.SidePpu,
                new Vector2(1f, 0.5f));
            car.chute = SceneKit.Sprite(car.root, "Paraquedas", chuteSprite, order + 1);
            car.chute.transform.localPosition = new Vector3(-art.lengthM * 0.5f, 0.75f, 0f);
            car.chute.enabled = false;
            return car;
        }

        // =====================================================================
        //  QUADRO A QUADRO
        // =====================================================================

        public void Render(DragRaceSession session, IList<LaneVisual> visuals, SmokeSystem smoke, float dt)
        {
            if (world == null || visuals.Count == 0) return;

            for (int i = 0; i < visuals.Count && i < cars.Count; i++)
                ApplyCar(cars[i], visuals[i]);

            tree.Refresh(session.Tree);
            UpdateCamera(visuals, dt);
            UpdateSmoke(smoke);
        }

        private static void ApplyCar(SideCar car, LaneVisual visual)
        {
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

            bool chute = visual.chuteOpen01 > 0.02f;
            car.chute.enabled = chute;
            if (chute)
            {
                float open = visual.chuteOpen01;
                float flutter = 1f + Mathf.Sin(Time.time * 22f) * 0.05f * open;
                car.chute.transform.localScale = new Vector3(0.5f + open * 0.9f, open * 1.25f * flutter, 1f);
            }
        }

        private void UpdateCamera(IList<LaneVisual> visuals, float dt)
        {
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

            Camera.orthographicSize = orthoSize;
            float cameraX = player.CenterM + lead;
            // Mantém o chão no mesmo lugar da tela quando o quadro abre.
            float cameraY = CameraCenterY + (orthoSize - BaseOrthoSize) * 0.55f;
            Camera.transform.localPosition = new Vector3(cameraX, cameraY, -10f);

            float viewHeight = orthoSize * 2f;
            float viewWidth = viewHeight * aspect;
            sky.localScale = new Vector3(viewWidth + 1f, viewHeight / 64f, 1f);

            for (int i = 0; i < layers.Count; i++)
            {
                ParallaxLayer layer = layers[i];
                // A camada anda com a câmera numa fração da velocidade; o "pulo" de um ladrilho
                // inteiro mantém o desenho sempre embaixo da câmera sem dar salto visível.
                float anchor = cameraX * layer.factor;
                float snapped = anchor + Mathf.Round((cameraX - anchor) / layer.tileWidth) * layer.tileWidth;
                layer.transform.localPosition = new Vector3(snapped, layer.y, 0f);
            }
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
                float shade = 0.92f - 0.25f * (particle.age / particle.life);
                renderer.color = new Color(shade, shade, shade, SmokeSystem.Alpha(particle));
            }
        }
    }
}
