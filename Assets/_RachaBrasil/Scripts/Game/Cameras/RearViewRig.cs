using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Visão Traseira em pseudo-3D: a câmera fica atrás do carro do jogador, olhando para o fim da
    /// reta. A pista é pintada pixel a pixel numa tela de baixa resolução
    /// (<see cref="RearRoadRenderer"/>); os carros, o pinheirinho, as placas, a fumaça e o
    /// paraquedas são sprites colocados por cima com a mesma projeção, crescendo e encolhendo
    /// conforme a distância ("escala dinâmica").
    ///
    /// Aqui 1 unidade da cena = 1 pixel da tela de baixa resolução (altura fixa de 180 px).
    /// </summary>
    public sealed class RearViewRig : MonoBehaviour
    {
        public const int ViewHeight = 180;
        private const float BaseFocalPx = 150f;
        private const float CameraHeightM = 1.15f;
        private const float BaseFollowM = 3.4f;
        private const float BaseHorizonY = 104f;
        /// <summary>A câmera fica entre o carro do jogador e o meio da pista, para o adversário caber no quadro.</summary>
        private const float CameraLateralM = -0.6f;

        private sealed class RearCar
        {
            public Transform root;
            public Transform bodyPivot;
            public SpriteRenderer body;
            public SpriteRenderer tires;
            public SpriteRenderer chute;
            public SpriteRenderer flame;
        }

        private sealed class Prop
        {
            public Transform transform;
            public SpriteRenderer renderer;
            public float along;
            public float lateral;
            /// <summary>Exagero de tamanho (o pinheirinho é desenhado maior para dar para ler as luzes).</summary>
            public float size = 1f;
        }

        private readonly List<RearCar> cars = new List<RearCar>();
        private readonly List<Prop> props = new List<Prop>();
        private SpriteRenderer[] smokeRenderers;
        private Transform world;
        private SpriteRenderer screen;
        private Texture2D screenTexture;
        private RearRoadRenderer road;
        private TreeView tree;
        private RoadView view;
        private int viewWidth;
        private float follow = BaseFollowM;
        private float focal = BaseFocalPx;
        private bool noPrep;
        private bool night;
        private float bumpiness;

        public Camera Camera { get; private set; }

        private void Awake()
        {
            EnsureCamera();
        }

        private void EnsureCamera()
        {
            if (Camera != null) return;
            var go = new GameObject("Câmera Traseira");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 0f, -10f);
            Camera = go.AddComponent<Camera>();
            Camera.orthographic = true;
            Camera.orthographicSize = ViewHeight * 0.5f;
            Camera.clearFlags = CameraClearFlags.SolidColor;
            Camera.backgroundColor = Color.black;
            Camera.nearClipPlane = 0.1f;
            Camera.farClipPlane = 50f;
        }

        // =====================================================================
        //  MONTAGEM
        // =====================================================================

        public void Build(DragRaceSession session, IList<LaneVisual> visuals)
        {
            EnsureCamera();
            if (world != null) Destroy(world.gameObject);
            cars.Clear();
            props.Clear();

            world = new GameObject("Pista (traseira)").transform;
            world.SetParent(transform, false);

            TrackData track = session.Setup.track;
            noPrep = track.isNoPrep;
            night = SceneKit.IsNight(track);
            bumpiness = track.bumpiness;
            float distance = session.RaceDistanceM;

            view = new RoadView
            {
                horizonY = BaseHorizonY,
                focalPx = BaseFocalPx,
                cameraHeightM = CameraHeightM,
                cameraLateralM = CameraLateralM,
                raceDistanceM = distance,
                shutdownEndM = distance + session.ShutdownLengthM,
                noPrep = noPrep,
                night = night
            };

            screen = SceneKit.Sprite(world, "Tela da pista", null, -1000);
            screen.transform.localPosition = new Vector3(0f, 0f, 5f);
            viewWidth = 0;
            EnsureScreen();

            // ---- pinheirinho, placas e pórtico
            tree = new TreeView(world, session.Setup.treeMode);
            AddProp(tree.Root, null, TrackLayout.TreeAlongM, 0f).size = 1.5f;

            float signLateral = -(TrackLayout.RoadHalfWidthM + 0.35f);
            AddSign(100, 100f, distance, signLateral);
            AddSign(201, 201f, distance, signLateral);
            AddSign(402, 402f, distance, signLateral);

            float span = TrackLayout.RoadHalfWidthM * 2f + 0.6f;
            Sprite gantry = PlaceholderArt.Cached("gantry", () => PlaceholderArt.DrawGantry(span), 12f, new Vector2(0.5f, 0f));
            SpriteRenderer gantryRenderer = SceneKit.Sprite(world, "Pórtico da chegada", gantry, 0);
            AddProp(gantryRenderer.transform, gantryRenderer, distance, 0f);

            // ---- carros (o do jogador por último na lista de desenho: fica na frente)
            for (int i = 0; i < visuals.Count; i++)
                cars.Add(CreateCar(visuals[i]));

            smokeRenderers = new SpriteRenderer[SmokeSystem.Capacity];
            for (int i = 0; i < smokeRenderers.Length; i++)
            {
                smokeRenderers[i] = SceneKit.Sprite(world, "Fumaça", PlaceholderArt.SmokePuff, 0);
                smokeRenderers[i].enabled = false;
            }

            follow = BaseFollowM;
            focal = BaseFocalPx;
        }

        private void AddSign(int number, float along, float raceDistance, float lateral)
        {
            if (along > raceDistance + 0.5f) return;
            Sprite sprite = PlaceholderArt.Cached("sign_" + number, () => PlaceholderArt.DrawSign(number),
                PlaceholderArt.SidePpu, new Vector2(0.5f, 0f));
            SpriteRenderer renderer = SceneKit.Sprite(world, "Placa " + number, sprite, 0);
            AddProp(renderer.transform, renderer, along, lateral);
        }

        private Prop AddProp(Transform propTransform, SpriteRenderer renderer, float along, float lateral)
        {
            var prop = new Prop { transform = propTransform, renderer = renderer, along = along, lateral = lateral };
            props.Add(prop);
            return prop;
        }

        private RearCar CreateCar(LaneVisual visual)
        {
            CarRearArt art = visual.rearArt;
            var car = new RearCar();
            car.root = new GameObject("Carro " + visual.lane.driverName).transform;
            car.root.SetParent(world, false);

            car.tires = SceneKit.Sprite(car.root, "Pneus", art.tires, 0);
            car.bodyPivot = new GameObject("Carroceria").transform;
            car.bodyPivot.SetParent(car.root, false);
            car.body = SceneKit.Sprite(car.bodyPivot, "Lataria", art.body, 1);

            Sprite flameSprite = PlaceholderArt.Cached("flame_rear", PlaceholderArt.DrawSmokePuff, 40f, new Vector2(0.5f, 0.5f));
            car.flame = SceneKit.Sprite(car.bodyPivot, "Fogo do escape", flameSprite, 2);
            car.flame.transform.localPosition = new Vector3(art.widthM * 0.26f, 0.24f, 0f);
            car.flame.color = new Color(1f, 0.62f, 0.12f, 1f);
            car.flame.enabled = false;

            Sprite chuteSprite = PlaceholderArt.Cached("chute_rear", PlaceholderArt.DrawChuteRear, 40f, new Vector2(0.5f, 0.5f));
            car.chute = SceneKit.Sprite(world, "Paraquedas", chuteSprite, 3);
            car.chute.enabled = false;
            return car;
        }

        /// <summary>A tela de baixa resolução acompanha o formato da janela (mais larga em celular "esticado").</summary>
        private void EnsureScreen()
        {
            int width = Mathf.Clamp(Mathf.CeilToInt(ViewHeight * Mathf.Max(0.5f, Camera.aspect)), 200, 480);
            if ((width & 1) == 1) width++;
            if (width == viewWidth && screenTexture != null) return;

            viewWidth = width;
            if (road == null) road = new RearRoadRenderer(width, ViewHeight);
            else road.Resize(width, ViewHeight);

            if (screenTexture != null) Destroy(screenTexture);
            if (screen.sprite != null) Destroy(screen.sprite);
            screenTexture = new Texture2D(width, ViewHeight, TextureFormat.RGBA32, false);
            screenTexture.filterMode = FilterMode.Point;
            screenTexture.wrapMode = TextureWrapMode.Clamp;
            screen.sprite = Sprite.Create(screenTexture, new Rect(0f, 0f, width, ViewHeight), new Vector2(0.5f, 0.5f), 1f,
                0u, SpriteMeshType.FullRect);
        }

        // =====================================================================
        //  QUADRO A QUADRO
        // =====================================================================

        public void Render(DragRaceSession session, IList<LaneVisual> visuals, SmokeSystem smoke, float dt)
        {
            if (world == null || visuals.Count == 0) return;
            EnsureScreen();

            LaneVisual player = visuals[0];
            float accelG = player.lane.state != null && player.lane.launched ? player.lane.state.AccelG : 0f;
            float speedKmh = player.speedMs * 3.6f;

            // Escala dinâmica: na arrancada o carro "foge" da câmera e a lente abre com a velocidade.
            float blend = 1f - Mathf.Exp(-5f * dt);
            float targetFollow = BaseFollowM + Mathf.Clamp(accelG, -1.2f, 1.6f) * 0.5f + speedKmh * 0.003f;
            follow = Mathf.Lerp(follow, targetFollow, blend);
            focal = Mathf.Lerp(focal, BaseFocalPx - Mathf.Min(34f, speedKmh * 0.13f), blend);

            // Trepidação: cresce com a velocidade e com o piso ruim.
            float shake = Mathf.Clamp01(speedKmh / 260f) * (0.5f + bumpiness * 3f) + player.shake01 * 0.35f;
            view.horizonY = BaseHorizonY + Mathf.Round(Random.Range(-1f, 1f) * shake);
            view.focalPx = focal;
            view.cameraLateralM = CameraLateralM + Random.Range(-0.012f, 0.012f) * shake;
            view.cameraAlongM = player.RearM - follow;

            road.Render(view);
            screenTexture.SetPixels32(road.Canvas.Pixels);
            screenTexture.Apply(false);

            for (int i = 0; i < visuals.Count && i < cars.Count; i++)
                ApplyCar(cars[i], visuals[i], i == 0);

            tree.Refresh(session.Tree);
            for (int i = 0; i < props.Count; i++)
                ApplyProp(props[i]);

            UpdateSmoke(smoke);
        }

        /// <summary>Coloca um objeto da pista na tela. Devolve falso se ficou atrás da câmera.</summary>
        private bool Place(Transform target, float along, float lateral, float height, float sizeM, out float depth)
        {
            float x, y, pixelsPerMeter;
            depth = along - view.cameraAlongM;
            if (!RearRoadRenderer.Project(view, viewWidth, along, lateral, height, out x, out y, out pixelsPerMeter))
                return false;

            float scale = pixelsPerMeter * sizeM;
            target.localPosition = new Vector3(x - viewWidth * 0.5f, y - ViewHeight * 0.5f, 0f);
            target.localScale = new Vector3(scale, scale, 1f);
            return true;
        }

        /// <summary>Quem está mais perto da câmera é desenhado por cima.</summary>
        private static int DepthOrder(float depth)
        {
            return 2000 - Mathf.Clamp(Mathf.RoundToInt(depth * 20f), 0, 2900);
        }

        private void ApplyCar(RearCar car, LaneVisual visual, bool isPlayer)
        {
            float depth;
            bool visible = Place(car.root, visual.RearM, visual.lateralM, 0f, 1f, out depth) && depth < 900f;
            car.root.gameObject.SetActive(visible);
            if (!visible)
            {
                car.chute.enabled = false;
                return;
            }

            int order = DepthOrder(depth);
            car.tires.sortingOrder = order;
            car.body.sortingOrder = order + 1;
            car.flame.sortingOrder = order + 2;

            // Agachamento, empinada e torção da carroceria.
            float pitch = visual.pitchDeg;
            float squat = Mathf.Clamp(pitch, 0f, 6f) * -0.012f + visual.wheelie01 * 0.07f;
            float roll = visual.rearDriven ? Mathf.Clamp(pitch, -2f, 6f) * 0.45f : 0f;
            float jitter = visual.shake01 > 0.02f ? Random.Range(-0.01f, 0.01f) * visual.shake01 : 0f;
            car.bodyPivot.localPosition = new Vector3(jitter, squat + jitter, 0f);
            car.bodyPivot.localRotation = Quaternion.Euler(0f, 0f, roll);
            car.bodyPivot.localScale = new Vector3(1f, 1f + Mathf.Clamp(pitch, -3f, 10f) * 0.008f, 1f);

            bool flame = visual.flame01 > 0.15f;
            car.flame.enabled = flame;
            if (flame)
            {
                float size = 0.25f + visual.flame01 * 0.35f;
                car.flame.transform.localScale = new Vector3(size, size, 1f);
            }

            // Paraquedas: abre vindo na direção da câmera.
            bool chute = visual.chuteOpen01 > 0.02f;
            car.chute.enabled = chute;
            if (chute)
            {
                float open = visual.chuteOpen01;
                float chuteAlong = visual.RearM - 0.25f - 0.65f * open;
                float flutter = 1f + Mathf.Sin(Time.time * 20f) * 0.04f;
                float chuteDepth;
                if (Place(car.chute.transform, chuteAlong, visual.lateralM, 0.75f + open * 0.35f, 0.95f * open * flutter, out chuteDepth))
                    car.chute.sortingOrder = DepthOrder(chuteDepth) + 3;
                else
                    car.chute.enabled = false;
            }
        }

        private void ApplyProp(Prop prop)
        {
            float depth;
            bool visible = Place(prop.transform, prop.along, prop.lateral, 0f, prop.size, out depth) && depth < 700f;
            prop.transform.gameObject.SetActive(visible);
            if (!visible) return;

            int order = DepthOrder(depth);
            if (prop.renderer != null) prop.renderer.sortingOrder = order;
            else tree.SetSortingOrder(order);
        }

        private void UpdateSmoke(SmokeSystem smoke)
        {
            for (int i = 0; i < smokeRenderers.Length; i++)
            {
                SmokeSystem.Particle particle = smoke.particles[i];
                SpriteRenderer renderer = smokeRenderers[i];
                float depth;
                if (!particle.alive ||
                    !Place(renderer.transform, particle.along, particle.lateral, particle.height, particle.size, out depth) ||
                    depth > 400f)
                {
                    if (renderer.enabled) renderer.enabled = false;
                    continue;
                }

                renderer.enabled = true;
                renderer.sortingOrder = DepthOrder(depth) + 4;
                float shade = 0.92f - 0.25f * (particle.age / particle.life);
                if (night) shade *= 0.8f;
                renderer.color = new Color(shade, shade, shade, SmokeSystem.Alpha(particle));
            }
        }

        private void OnDestroy()
        {
            if (screenTexture != null) Destroy(screenTexture);
        }
    }
}
