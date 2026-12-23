using System.Collections.Generic;
using RachaBrasil.Audio;
using RachaBrasil.Data;
using RachaBrasil.Physics;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Põe na cena o cenário de uma pista (<see cref="SceneryPlan"/>, o mesmo que o TrackStudio
    /// desenha em PNG): faixas em parallax, objetos, a plateia animada e o placar. Os desenhos
    /// ficam guardados entre corridas na mesma pista.
    /// </summary>
    public sealed class SceneryView
    {
        /// <summary>Cópias do ladrilho da plateia lado a lado (cobre a tela com folga).</summary>
        private const int CrowdCopies = 7;

        // Cada objeto anda um tiquinho para a câmera, na ordem do plano: entre dois da mesma ordem,
        // o que foi posto depois fica na frente (igual ao TrackStudio).
        private const float DepthStep = 0.0001f;

        private static readonly int PoseCount = System.Enum.GetValues(typeof(CrowdPose)).Length;
        private static readonly int NearPoseCount = System.Enum.GetValues(typeof(NearPose)).Length;

        // ------------------------------------------------------------------ desenhos guardados

        private sealed class Assets
        {
            public string key;
            public readonly Dictionary<string, Sprite> strips = new Dictionary<string, Sprite>();
            public readonly Dictionary<string, Sprite> props = new Dictionary<string, Sprite>();
            /// <summary>[aparência][pose]; nulo = pose que essa pessoa não usa.</summary>
            public Sprite[][] crowd;
            public Sprite[][] nearBack;
            public Sprite[][] nearFront;
            public Sprite[] digits;
            public Sprite sky;
            public Sprite water;
            public readonly List<Texture2D> textures = new List<Texture2D>();
            public readonly List<Sprite> sprites = new List<Sprite>();

            public void Release()
            {
                for (int i = 0; i < sprites.Count; i++)
                    if (sprites[i] != null) Object.Destroy(sprites[i]);
                for (int i = 0; i < textures.Count; i++)
                    if (textures[i] != null) Object.Destroy(textures[i]);
                sprites.Clear();
                textures.Clear();
            }
        }

        private static Assets assets;

        // ------------------------------------------------------------------ objetos na cena

        private sealed class StripView
        {
            public Transform transform;
            public float parallax;
            public float tile;
            public float y;
            public int copies;
            public float z;
        }

        private sealed class PropView
        {
            public SceneryProp prop;
            public SpriteRenderer renderer;
            public Sprite[] frames;
            public float flash;
            public float cooldown;
            public int current;
        }

        private sealed class PersonView
        {
            public CrowdSpot spot;
            public SpriteRenderer renderer;
            public Sprite[] poses;
            public PersonLook look;
            public float excitement;
            /// <summary>Ladrilho da arquibancada em que está (plateia em parallax).</summary>
            public int tile = int.MinValue;
            public float z;
        }

        private sealed class ScoreLine
        {
            public SpriteRenderer[] time;
            public SpriteRenderer[] speed;
            public string shown;
        }

        private readonly List<StripView> strips = new List<StripView>();
        private readonly List<PropView> movingProps = new List<PropView>();
        private readonly List<PersonView> crowd = new List<PersonView>();
        private readonly List<PersonView> people = new List<PersonView>();
        private readonly ScoreLine[] scoreLines = new ScoreLine[2];
        private readonly CrowdCar[] crowdCars = new CrowdCar[2];
        private readonly char[] timeChars = new char[5];
        private readonly char[] speedChars = new char[3];

        private SceneryPlan plan;
        private SpriteRenderer skyRenderer;
        private CrowdMix crowdMix;
        private float finishSec = -1f;
        private float clock;

        public SceneryPlan Plan
        {
            get { return plan; }
        }

        /// <summary>Cor que tinge os carros (a luz do lugar, mais fraca: os carros têm farol e reflexo).</summary>
        public Color CarTint
        {
            get
            {
                if (plan == null || !plan.night) return Color.white;
                return Color.Lerp(plan.light, Color.white, 0.35f);
            }
        }

        public Sprite WaterSprite
        {
            get { return assets != null ? assets.water : null; }
        }

        // =====================================================================
        //  MONTAGEM
        // =====================================================================

        /// <summary>Monta o cenário da pista dentro de <paramref name="world"/>; o céu vai com a câmera.</summary>
        public void Build(Transform world, Camera camera, TrackData track, SceneryContext context)
        {
            strips.Clear();
            movingProps.Clear();
            crowd.Clear();
            people.Clear();
            scoreLines[0] = scoreLines[1] = null;
            crowdMix = new CrowdMix(0f, 0f);
            finishSec = -1f;
            clock = 0f;

            plan = TrackScenery.Build(track, context);
            string key = plan.themeId + "|" + context.raceDistanceM + "|" + context.shutdownEndM + "|" + context.roadStartM +
                         "|" + context.roadEndM + "|" + plan.night;
            // Texturas criadas em jogo podem ser descarregadas (troca de cena): aí desenha de novo.
            if (assets == null || assets.key != key || assets.sky == null || assets.water == null)
            {
                if (assets != null) assets.Release();
                assets = CreateAssets(plan, key);
            }

            camera.backgroundColor = plan.skyBottom;
            if (skyRenderer != null) Object.Destroy(skyRenderer.gameObject);
            skyRenderer = SceneKit.Sprite(camera.transform, "Céu", assets.sky, SceneryOrder.Sky);
            skyRenderer.transform.localPosition = new Vector3(0f, 0f, 20f);

            int seq = 0;
            foreach (SceneryStrip strip in plan.strips) AddStrip(world, strip, context, seq++);
            foreach (SceneryProp prop in plan.props) AddProp(world, prop, seq++);

            for (int copy = 0; copy < CrowdCopies; copy++)
            {
                foreach (CrowdSpot spot in plan.crowd)
                {
                    PersonView view = AddPerson(world, spot, seq++);
                    if (view != null) crowd.Add(view);
                }
            }

            foreach (CrowdSpot spot in plan.people)
            {
                PersonView view = AddPerson(world, spot, seq++);
                if (view == null) continue;
                view.renderer.transform.localPosition = new Vector3(spot.x, spot.y, view.z);
                people.Add(view);
            }

            if (plan.hasScoreboard) AddScoreboard(world);
        }

        private void AddStrip(Transform world, SceneryStrip strip, SceneryContext context, int seq)
        {
            Sprite sprite = assets.strips[strip.key];
            float tile = sprite.rect.width / SceneryArt.Ppu;
            float height = sprite.rect.height / SceneryArt.Ppu;
            float z = -seq * DepthStep;
            if (strip.parallax <= 0f)
            {
                float from = strip.toM > strip.fromM ? strip.fromM : context.roadStartM - 120f;
                float to = strip.toM > strip.fromM ? strip.toM : context.roadEndM + 120f;
                SpriteRenderer fixedStrip = SceneKit.Tiled(world, strip.key, sprite, new Vector2(to - from, height), strip.order);
                fixedStrip.transform.localPosition = new Vector3(from, strip.y, z);
                return;
            }

            // Em parallax: uma tira de vários ladrilhos que a câmera reposiciona a cada quadro.
            int copies = Mathf.Max(9, Mathf.CeilToInt(90f / tile)) | 1;
            SpriteRenderer moving = SceneKit.Tiled(world, strip.key, sprite, new Vector2(tile * copies, height), strip.order);
            strips.Add(new StripView
            {
                transform = moving.transform,
                parallax = strip.parallax,
                tile = tile,
                y = strip.y,
                copies = copies,
                z = z
            });
        }

        private void AddProp(Transform world, SceneryProp prop, int seq)
        {
            var frames = new Sprite[prop.frames.Length];
            for (int i = 0; i < frames.Length; i++) frames[i] = assets.props[FrameKey(prop, i)];
            SpriteRenderer renderer = SceneKit.Sprite(world, prop.key, frames[0], prop.order);
            renderer.transform.localPosition = new Vector3(prop.along, prop.y, -seq * DepthStep);
            if (prop.scale != 1f) renderer.transform.localScale = new Vector3(prop.scale, prop.scale, 1f);
            if (prop.parallax > 0f || prop.motion != PropMotion.None)
                movingProps.Add(new PropView { prop = prop, renderer = renderer, frames = frames });
        }

        private PersonView AddPerson(Transform world, CrowdSpot spot, int seq)
        {
            int look = CrowdBehavior.LookIndex(spot);
            Sprite[] poses = spot.near ? (spot.front ? assets.nearFront[look] : assets.nearBack[look]) : assets.crowd[look];
            if (poses == null) return null;
            Sprite first = null;
            for (int i = 0; i < poses.Length && first == null; i++) first = poses[i];
            if (first == null) return null;
            SpriteRenderer renderer = SceneKit.Sprite(world, spot.near ? "Pessoa" : "Plateia", first, spot.order);
            return new PersonView
            {
                spot = spot,
                renderer = renderer,
                poses = poses,
                look = CrowdBehavior.Look(look),
                z = -seq * DepthStep
            };
        }

        private void AddScoreboard(Transform world)
        {
            // Mesmas medidas de PropArt.DrawScoreboard: dois lados (tempo e km/h), uma linha por pista.
            float width = SceneryArt.Px(5.2f);
            float height = SceneryArt.Px(3.3f);
            float boardY = SceneryArt.Px(1.1f);
            float innerBottom = boardY + 10f;
            float innerTop = height - 42f;
            float half = (width - 20f) * 0.5f;
            float left = plan.scoreboardAlong - width * 0.5f / SceneryArt.Ppu;
            const float pitch = 26f;
            for (int lane = 0; lane < 2; lane++)
            {
                // Pista de lá (adversário) em cima; a do jogador embaixo.
                float rowY = lane == 0 ? innerBottom + 20f : innerTop - 36f - 20f;
                var line = new ScoreLine { time = new SpriteRenderer[5], speed = new SpriteRenderer[3] };
                float timeX = 10f + (half - 5 * pitch) * 0.5f;
                float speedX = 10f + half + (half - 3 * pitch) * 0.5f;
                for (int i = 0; i < 5; i++) line.time[i] = Digit(world, left, timeX + i * pitch, rowY);
                for (int i = 0; i < 3; i++) line.speed[i] = Digit(world, left, speedX + i * pitch, rowY);
                scoreLines[lane] = line;
            }
        }

        private SpriteRenderer Digit(Transform world, float left, float pixelX, float pixelY)
        {
            SpriteRenderer renderer = SceneKit.Sprite(world, "Dígito", assets.digits[11], SceneryOrder.BehindWall + 1);
            renderer.transform.localPosition = new Vector3(left + pixelX / SceneryArt.Ppu,
                plan.scoreboardY + pixelY / SceneryArt.Ppu, 0f);
            return renderer;
        }

        // =====================================================================
        //  DESENHOS
        // =====================================================================

        private static string FrameKey(SceneryProp prop, int frame)
        {
            return prop.frames.Length == 1 ? prop.key : prop.key + "#" + frame;
        }

        private static Assets CreateAssets(SceneryPlan plan, string key)
        {
            var result = new Assets { key = key };
            var atlas = new RuntimeAtlas();
            var pending = new List<KeyValuePair<string, int>>();

            Sprite sky = BackdropArt.DrawSky(plan.skyTop, plan.skyBottom).ToSprite(1f, new Vector2(0.5f, 0.5f));
            result.sky = Keep(result, sky);

            foreach (SceneryStrip strip in plan.strips)
            {
                if (result.strips.ContainsKey(strip.key)) continue;
                // Sem as linhas vazias de cima (céu com poucas nuvens, morros baixos): metade da memória.
                float pivotY = strip.pivotY;
                PixelCanvas canvas = SceneryArt.TrimRows(strip.draw(), ref pivotY);
                Sprite sprite = canvas.ToSprite(SceneryArt.Ppu, new Vector2(0f, pivotY));
                sprite.name = strip.key;
                result.strips[strip.key] = Keep(result, sprite);
            }

            var seen = new HashSet<string>();
            foreach (SceneryProp prop in plan.props)
            {
                for (int i = 0; i < prop.frames.Length; i++)
                {
                    string frameKey = FrameKey(prop, i);
                    if (!seen.Add(frameKey)) continue;
                    PixelCanvas canvas = prop.frames[i]();
                    float ppu = SceneryArt.Ppu;
                    if (SceneryArt.WantsHalfSize(canvas, prop.glow))
                    {
                        canvas = SceneryArt.HalfSize(canvas);
                        ppu *= 0.5f;
                    }

                    pending.Add(new KeyValuePair<string, int>(frameKey, atlas.Add(canvas, prop.pivot, ppu)));
                }
            }

            // Plateia: só as poses que cada um pode fazer.
            int looks = CrowdBehavior.LookCount;
            var crowdIndex = NewIndex(looks, PoseCount);
            var backIndex = NewIndex(looks, NearPoseCount);
            var frontIndex = NewIndex(looks, NearPoseCount);
            var crowdPivot = new Vector2((float)PersonArt.CrowdCenterX / PersonArt.CrowdWidth,
                (float)PersonArt.CrowdSeatY / PersonArt.CrowdHeight);
            var nearPivot = new Vector2(0.5f, (float)PersonArt.NearFootY / PersonArt.NearHeight);
            AddPeople(plan, plan.crowd, atlas, crowdIndex, backIndex, frontIndex, crowdPivot, nearPivot);
            AddPeople(plan, plan.people, atlas, crowdIndex, backIndex, frontIndex, crowdPivot, nearPivot);

            var digitIndex = new int[12];
            var led = new Color32(255, 176, 40, 255);
            for (int i = 0; i < digitIndex.Length; i++)
                digitIndex[i] = atlas.Add(PropArt.DrawLedDigit(i, led), Vector2.zero, SceneryArt.Ppu);

            int waterIndex = atlas.Add(GroundArt.DrawWaterBox(plan.skyBottom), new Vector2(0.5f, 0.5f), SceneryArt.Ppu);

            Sprite[] sprites = atlas.Build(result.textures);
            result.sprites.AddRange(sprites);
            foreach (KeyValuePair<string, int> entry in pending)
            {
                sprites[entry.Value].name = entry.Key;
                result.props[entry.Key] = sprites[entry.Value];
            }

            result.crowd = Resolve(crowdIndex, sprites);
            result.nearBack = Resolve(backIndex, sprites);
            result.nearFront = Resolve(frontIndex, sprites);
            result.digits = new Sprite[digitIndex.Length];
            for (int i = 0; i < digitIndex.Length; i++) result.digits[i] = sprites[digitIndex[i]];
            result.water = sprites[waterIndex];
            return result;
        }

        private static void AddPeople(SceneryPlan plan, List<CrowdSpot> spots, RuntimeAtlas atlas, int[][] crowdIndex,
            int[][] backIndex, int[][] frontIndex, Vector2 crowdPivot, Vector2 nearPivot)
        {
            foreach (CrowdSpot spot in spots)
            {
                int lookIndex = CrowdBehavior.LookIndex(spot);
                PersonLook look = CrowdBehavior.Look(lookIndex);
                PersonLook lit = look.Lit(plan.light);
                if (spot.near)
                {
                    int[] row = spot.front ? frontIndex[lookIndex] : backIndex[lookIndex];
                    for (int pose = 0; pose < row.Length; pose++)
                    {
                        if (row[pose] >= 0 || !CrowdBehavior.MayUse((NearPose)pose, look.prop)) continue;
                        row[pose] = atlas.Add(PersonArt.DrawNear(lit, (NearPose)pose, plan.screenLight, spot.front), nearPivot,
                            SceneryArt.Ppu);
                    }

                    continue;
                }

                int[] poses = crowdIndex[lookIndex];
                for (int pose = 0; pose < poses.Length; pose++)
                {
                    if (poses[pose] >= 0 || !CrowdBehavior.MayUse((CrowdPose)pose, spot.seated, look.prop)) continue;
                    poses[pose] = atlas.Add(PersonArt.DrawCrowd(lit, (CrowdPose)pose, plan.screenLight), crowdPivot,
                        SceneryArt.Ppu);
                }
            }
        }

        private static int[][] NewIndex(int looks, int poses)
        {
            var index = new int[looks][];
            for (int i = 0; i < looks; i++)
            {
                index[i] = new int[poses];
                for (int p = 0; p < poses; p++) index[i][p] = -1;
            }

            return index;
        }

        private static Sprite[][] Resolve(int[][] index, Sprite[] sprites)
        {
            var result = new Sprite[index.Length][];
            for (int i = 0; i < index.Length; i++)
            {
                bool any = false;
                var row = new Sprite[index[i].Length];
                for (int p = 0; p < row.Length; p++)
                {
                    if (index[i][p] < 0) continue;
                    row[p] = sprites[index[i][p]];
                    any = true;
                }

                if (any) result[i] = row;
            }

            return result;
        }

        private static Sprite Keep(Assets result, Sprite sprite)
        {
            result.sprites.Add(sprite);
            result.textures.Add(sprite.texture);
            return sprite;
        }

        // =====================================================================
        //  QUADRO A QUADRO
        // =====================================================================

        public void Render(DragRaceSession session, IList<LaneVisual> visuals, float cameraX, float viewWidth,
            float viewHeight, float dt)
        {
            if (plan == null) return;
            clock += dt;

            skyRenderer.transform.localScale = new Vector3(viewWidth + 1f, viewHeight / 64f, 1f);

            for (int i = 0; i < strips.Count; i++)
            {
                StripView strip = strips[i];
                float group = Snap(cameraX, strip.parallax, strip.tile);
                strip.transform.localPosition = new Vector3(group - (strip.copies / 2) * strip.tile, strip.y, strip.z);
            }

            int carCount = 0;
            for (int i = 0; i < visuals.Count && i < crowdCars.Length; i++)
            {
                LaneVisual visual = visuals[i];
                crowdCars[i] = new CrowdCar
                {
                    x = visual.CenterM,
                    speedMs = visual.speedMs,
                    smoke01 = Mathf.Clamp01(visual.lane.Smoke)
                };
                carCount++;
            }

            float halfView = viewWidth * 0.5f + 2f;
            UpdateProps(cameraX, halfView, carCount, dt);

            float cheer = GlobalCheer(session, dt);
            UpdateCrowd(cameraX, halfView, cheer, carCount, dt);
            for (int i = 0; i < people.Count; i++)
            {
                PersonView view = people[i];
                bool visible = Mathf.Abs(view.spot.x - cameraX) < halfView;
                if (view.renderer.enabled != visible) view.renderer.enabled = visible;
                if (visible) Animate(view, view.spot.x, cheer, carCount, dt);
            }

            UpdateScoreboard(session);
        }

        public static float Snap(float cameraX, float factor, float tile)
        {
            float anchor = cameraX * factor;
            return anchor + Mathf.Round((cameraX - anchor) / tile) * tile;
        }

        /// <summary>O mesmo clima do som da plateia (<see cref="CrowdSoundModel"/>), de 0 a 1.</summary>
        private float GlobalCheer(DragRaceSession session, float dt)
        {
            ChristmasTree tree = session.Tree;
            bool counting = tree != null && tree.IsActive && !tree.IsGreen;
            float sinceGreen = tree != null && tree.IsGreen ? tree.TimeSinceGreen : -1f;
            bool done = session.IsFinished || session.Player.stage == LaneStage.Done;
            finishSec = done ? Mathf.Max(0f, finishSec) + dt : -1f;
            CrowdMix target = CrowdSoundModel.Target(session.Player.stage, counting, sinceGreen, finishSec);
            crowdMix = CrowdSoundModel.Approach(crowdMix, target, dt);
            return Mathf.Clamp01(crowdMix.cheer * 0.85f + crowdMix.murmur * 0.25f);
        }

        private void UpdateProps(float cameraX, float halfView, int carCount, float dt)
        {
            for (int i = 0; i < movingProps.Count; i++)
            {
                PropView view = movingProps[i];
                SceneryProp prop = view.prop;
                float x = prop.along + prop.parallax * (cameraX - prop.along);
                if (prop.parallax > 0f)
                {
                    Vector3 position = view.renderer.transform.localPosition;
                    view.renderer.transform.localPosition = new Vector3(x, position.y, position.z);
                }

                if (Mathf.Abs(x - cameraX) > halfView + 6f) continue;

                int frame = 0;
                switch (prop.motion)
                {
                    case PropMotion.Wave:
                        frame = Mod(Mathf.FloorToInt(clock * 4f + prop.phase * 7f), view.frames.Length);
                        break;
                    case PropMotion.Blink:
                    {
                        bool on = LampOn(prop.phase);
                        if (prop.glow || view.frames.Length == 1)
                        {
                            Color color = view.renderer.color;
                            color.a = on ? 1f : 0.06f;
                            view.renderer.color = color;
                        }
                        else
                        {
                            frame = on ? 0 : 1;
                        }

                        break;
                    }
                    case PropMotion.FlashOnPass:
                        frame = Flash(view, x, carCount, dt) ? 1 : 0;
                        break;
                }

                frame = Mathf.Min(frame, view.frames.Length - 1);
                if (frame != view.current)
                {
                    view.current = frame;
                    view.renderer.sprite = view.frames[frame];
                }
            }
        }

        /// <summary>Lâmpada ruim: acesa quase sempre, com apagões curtos e uma tremedeira antes.</summary>
        private bool LampOn(float phase)
        {
            float slow = Mathf.PerlinNoise(clock * 0.9f + phase * 0.37f, phase * 0.11f);
            if (slow > 0.38f) return true;
            if (slow < 0.3f) return false;
            return Mathf.PerlinNoise(clock * 18f, phase) > 0.5f;
        }

        /// <summary>Fotógrafo: dispara quando um carro passa na frente (ou no meio da fumaça do burnout).</summary>
        private bool Flash(PropView view, float x, int carCount, float dt)
        {
            view.flash -= dt;
            view.cooldown -= dt;
            if (view.cooldown <= 0f)
            {
                for (int i = 0; i < carCount; i++)
                {
                    float distance = Mathf.Abs(crowdCars[i].x - x);
                    bool passing = distance < 4f && crowdCars[i].speedMs > 2f;
                    bool burnout = distance < 9f && crowdCars[i].smoke01 > 0.5f;
                    if (!passing && !burnout) continue;
                    view.flash = 0.08f;
                    view.cooldown = passing ? 0.28f : 0.6f + Mathf.PerlinNoise(clock * 3f, x) * 0.9f;
                    break;
                }
            }

            return view.flash > 0f;
        }

        private void UpdateCrowd(float cameraX, float halfView, float cheer, int carCount, float dt)
        {
            int spots = plan.crowd.Count;
            if (spots == 0 || crowd.Count == 0) return;
            float tile = plan.crowdTileM;
            float anchor = cameraX * plan.crowdParallax;
            int middle = Mathf.RoundToInt((cameraX - anchor) / tile);
            // Cada ladrilho da arquibancada usa sempre as mesmas pessoas: quem sai por um lado volta
            // pelo outro, e quem continua na tela não perde o embalo.
            for (int t = middle - CrowdCopies / 2; t <= middle + CrowdCopies / 2; t++)
            {
                int slot = Mod(t, CrowdCopies);
                float baseX = anchor + t * tile;
                for (int i = 0; i < spots; i++)
                {
                    int index = slot * spots + i;
                    if (index >= crowd.Count) break;
                    PersonView view = crowd[index];
                    float x = baseX + view.spot.x;
                    bool visible = Mathf.Abs(x - cameraX) < halfView;
                    if (view.renderer.enabled != visible) view.renderer.enabled = visible;
                    if (view.tile != t)
                    {
                        view.tile = t;
                        view.excitement = CrowdBehavior.Target(x, view.spot.temper, cheer, crowdCars, carCount);
                    }

                    if (visible) Animate(view, x, cheer, carCount, dt);
                }
            }
        }

        private void Animate(PersonView view, float x, float cheer, int carCount, float dt)
        {
            CrowdSpot spot = view.spot;
            float target = CrowdBehavior.Target(x, spot.temper, cheer, crowdCars, carCount);
            view.excitement = CrowdBehavior.Approach(view.excitement, target, dt);
            CrowdFrame frame = CrowdBehavior.Frame(view.excitement, clock, spot.lookSeed, spot.seated, view.look.prop);
            int pose = spot.near ? (int)frame.nearPose : (int)frame.pose;
            Sprite sprite = pose < view.poses.Length ? view.poses[pose] : null;
            if (sprite != null && view.renderer.sprite != sprite) view.renderer.sprite = sprite;

            Transform transform = view.renderer.transform;
            transform.localPosition = new Vector3(x, spot.y + frame.jumpPx / SceneryArt.Ppu, view.z);
        }

        // ------------------------------------------------------------------ placar

        private void UpdateScoreboard(DragRaceSession session)
        {
            if (scoreLines[0] == null) return;
            for (int lane = 0; lane < 2 && lane < session.Lanes.Length; lane++)
            {
                RaceLane raceLane = session.Lanes[lane];
                RunState state = raceLane.state;
                float time = -1f;
                float speedKmh = -1f;
                // Queimou a largada: o placar mostra o tempo do mesmo jeito (o vermelho fica no pinheirinho).
                if (raceLane.launched && !raceLane.gaveUp && state != null && !state.broken)
                {
                    if (state.finished)
                    {
                        time = state.finishTime;
                        speedKmh = state.finishSpeedMs * 3.6f;
                    }
                    else if (raceLane.launchClock >= 0f)
                    {
                        // Correndo: o relógio gira e a velocidade sobe ao vivo.
                        time = Mathf.Max(0f, session.Clock - raceLane.launchClock);
                        speedKmh = raceLane.SpeedMs * 3.6f;
                    }
                }

                ShowLine(scoreLines[lane], time, speedKmh);
            }
        }

        private void ShowLine(ScoreLine line, float time, float speedKmh)
        {
            FormatTime(time, timeChars);
            FormatSpeed(speedKmh, speedChars);
            for (int i = 0; i < line.time.Length; i++) SetDigit(line.time[i], timeChars[i]);
            for (int i = 0; i < line.speed.Length; i++) SetDigit(line.speed[i], speedChars[i]);
        }

        private void SetDigit(SpriteRenderer renderer, char c)
        {
            int index = c == '.' ? 10 : c >= '0' && c <= '9' ? c - '0' : 11;
            Sprite sprite = assets.digits[index];
            if (renderer.sprite != sprite) renderer.sprite = sprite;
        }

        /// <summary>Tempo em 5 casas: "8.912", "12.34", "123.4"; apagado se negativo.</summary>
        public static void FormatTime(float seconds, char[] into)
        {
            for (int i = 0; i < into.Length; i++) into[i] = ' ';
            if (seconds < 0f) return;
            seconds = Mathf.Min(seconds, 999.9f);
            int decimals = seconds < 10f ? 3 : seconds < 100f ? 2 : 1;
            int scale = decimals == 3 ? 1000 : decimals == 2 ? 100 : 10;
            int value = Mathf.FloorToInt(seconds * scale);
            int position = into.Length - 1;
            for (int d = 0; d < decimals; d++)
            {
                into[position--] = (char)('0' + value % 10);
                value /= 10;
            }

            into[position--] = '.';
            do
            {
                into[position--] = (char)('0' + value % 10);
                value /= 10;
            } while (value > 0 && position >= 0);
        }

        /// <summary>Velocidade em 3 casas, alinhada à direita; apagada se negativa.</summary>
        public static void FormatSpeed(float kmh, char[] into)
        {
            for (int i = 0; i < into.Length; i++) into[i] = ' ';
            if (kmh < 0f) return;
            // Arredonda a partir do valor com uma casa que o painel de resultado mostra (109,46 → 109,5 → 110),
            // para o placar e o painel nunca discordarem.
            float tenth = Mathf.Round(kmh * 10f) / 10f;
            int value = Mathf.Clamp(Mathf.FloorToInt(tenth + 0.5f), 0, 999);
            int position = into.Length - 1;
            do
            {
                into[position--] = (char)('0' + value % 10);
                value /= 10;
            } while (value > 0 && position >= 0);
        }

        private static int Mod(int value, int m)
        {
            int r = value % m;
            return r < 0 ? r + m : r;
        }
    }
}
