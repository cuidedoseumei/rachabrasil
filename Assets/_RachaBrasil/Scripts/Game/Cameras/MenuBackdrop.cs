using System.Collections.Generic;
using RachaBrasil.Data;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O fundo dos menus: o posto de gasolina (<see cref="PostoScenery"/>) com os carros
    /// estacionados e a turma conversando, visto por uma câmera própria que passeia devagar e vai
    /// até um canto do posto conforme a tela (<see cref="PostoShot"/>).
    ///
    /// Fica num canto afastado do mundo, fora do alcance da câmera da corrida.
    /// </summary>
    public sealed class MenuBackdrop
    {
        private const float DepthStep = 0.0001f;
        private const float WorldOffsetY = 600f;
        /// <summary>Rapidez com que a câmera vai de um enquadramento a outro (maior = mais rápido).</summary>
        private const float TravelRate = 2.2f;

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
            public int current;
        }

        private readonly List<StripView> strips = new List<StripView>();
        private readonly List<PropView> moving = new List<PropView>();
        private readonly List<SpriteRenderer> leaners = new List<SpriteRenderer>();
        private float leanersShown = 1f;
        private readonly List<Texture2D> textures = new List<Texture2D>();
        private readonly List<Sprite> sprites = new List<Sprite>();

        private Transform root;
        private Transform world;
        private Camera camera;
        private SpriteRenderer sky;
        private string builtKey;
        private float clock;
        private float camX;
        private float camY = 3f;
        private float ortho = 5.4f;
        private bool placed;

        /// <summary>Verdadeiro quando a cena está montada e pode ser mostrada.</summary>
        public bool Ready
        {
            get { return camera != null && builtKey != null; }
        }

        public bool Visible
        {
            get { return camera != null && camera.enabled; }
        }

        /// <summary>
        /// Monta (ou remonta, se o carro em destaque mudou) o posto. <paramref name="featured"/> é o
        /// carro que vai para a vaga da frente, com a pintura <paramref name="paint"/>.
        /// </summary>
        public void Build(Transform parent, IList<CarData> cars, CarData featured, Color paint)
        {
            Color32 paint32 = PlaceholderArt.ToColor32(paint);
            string featuredId = featured != null ? featured.id : "";
            string key = featuredId + "|" + paint32.r + "|" + paint32.g + "|" + paint32.b;
            if (key == builtKey && root != null) return;

            Clear();
            if (root == null)
            {
                var rootObject = new GameObject("Posto do Menu");
                rootObject.transform.SetParent(parent, false);
                rootObject.transform.localPosition = new Vector3(0f, WorldOffsetY, 0f);
                root = rootObject.transform;

                var cameraObject = new GameObject("Câmera do Menu");
                cameraObject.transform.SetParent(root, false);
                camera = cameraObject.AddComponent<Camera>();
                camera.orthographic = true;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.nearClipPlane = 0.1f;
                camera.farClipPlane = 50f;
                camera.depth = 5f;
                camera.enabled = false;
            }

            var worldObject = new GameObject("Cena");
            worldObject.transform.SetParent(root, false);
            world = worldObject.transform;

            SceneryPlan plan = PostoScenery.Build(PostoMood.Noite, cars, featuredId, paint32);
            camera.backgroundColor = plan.skyBottom;

            Sprite skySprite = BackdropArt.DrawSky(plan.skyTop, plan.skyBottom).ToSprite(1f, new Vector2(0.5f, 0.5f));
            Keep(skySprite);
            sky = SceneKit.Sprite(camera.transform, "Céu", skySprite, SceneryOrder.Sky);
            sky.transform.localPosition = new Vector3(0f, 0f, 20f);

            int seq = 0;
            var stripSprites = new Dictionary<string, Sprite>();
            foreach (SceneryStrip strip in plan.strips)
            {
                Sprite sprite;
                if (!stripSprites.TryGetValue(strip.key, out sprite))
                {
                    float pivotY = strip.pivotY;
                    PixelCanvas canvas = SceneryArt.TrimRows(strip.draw(), ref pivotY);
                    sprite = canvas.ToSprite(SceneryArt.Ppu, new Vector2(0f, pivotY));
                    sprite.name = strip.key;
                    Keep(sprite);
                    stripSprites[strip.key] = sprite;
                }

                AddStrip(strip, sprite, seq++);
            }

            // Peças soltas num atlas só, como no cenário das pistas.
            var atlas = new RuntimeAtlas();
            var index = new Dictionary<string, int>();
            foreach (SceneryProp prop in plan.props)
            {
                for (int i = 0; i < prop.frames.Length; i++)
                {
                    string frameKey = FrameKey(prop, i);
                    if (index.ContainsKey(frameKey)) continue;
                    PixelCanvas canvas = prop.frames[i]();
                    float ppu = SceneryArt.Ppu;
                    // Brilhos são manchas macias: metade da resolução não se nota e poupa memória.
                    if (prop.glow)
                    {
                        canvas = SceneryArt.HalfSize(canvas);
                        ppu *= 0.5f;
                    }

                    index[frameKey] = atlas.Add(canvas, prop.pivot, ppu);
                }
            }

            Sprite[] built = atlas.Build(textures);
            sprites.AddRange(built);
            foreach (SceneryProp prop in plan.props)
            {
                var frames = new Sprite[prop.frames.Length];
                for (int i = 0; i < frames.Length; i++) frames[i] = built[index[FrameKey(prop, i)]];
                SpriteRenderer renderer = SceneKit.Sprite(world, prop.key, frames[0], prop.order);
                renderer.transform.localPosition = new Vector3(prop.along, prop.y, -seq * DepthStep);
                seq++;
                if (prop.group == PostoScenery.LeanGroup) leaners.Add(renderer);
                if (prop.parallax != 0f || prop.motion == PropMotion.Talk)
                    moving.Add(new PropView { prop = prop, renderer = renderer, frames = frames });
            }

            builtKey = key;
        }

        private static string FrameKey(SceneryProp prop, int frame)
        {
            return prop.frames.Length == 1 ? prop.key : prop.key + "#" + frame;
        }

        private void AddStrip(SceneryStrip strip, Sprite sprite, int seq)
        {
            float tile = sprite.rect.width / SceneryArt.Ppu;
            float height = sprite.rect.height / SceneryArt.Ppu;
            float z = -seq * DepthStep;
            if (strip.parallax <= 0f)
            {
                float from = strip.toM > strip.fromM ? strip.fromM : -PostoScenery.HalfWidthM;
                float to = strip.toM > strip.fromM ? strip.toM : PostoScenery.HalfWidthM;
                SpriteRenderer fixedStrip = SceneKit.Tiled(world, strip.key, sprite, new Vector2(to - from, height), strip.order);
                fixedStrip.transform.localPosition = new Vector3(from, strip.y, z);
                return;
            }

            int copies = Mathf.Max(9, Mathf.CeilToInt(90f / tile)) | 1;
            SpriteRenderer renderer = SceneKit.Tiled(world, strip.key, sprite, new Vector2(tile * copies, height), strip.order);
            strips.Add(new StripView
            {
                transform = renderer.transform,
                parallax = strip.parallax,
                tile = tile,
                y = strip.y,
                copies = copies,
                z = z
            });
        }

        private void Keep(Sprite sprite)
        {
            sprites.Add(sprite);
            textures.Add(sprite.texture);
        }

        private void Clear()
        {
            strips.Clear();
            moving.Clear();
            leaners.Clear();
            leanersShown = 1f;
            if (sky != null) Object.Destroy(sky.gameObject);
            sky = null;
            if (world != null) Object.Destroy(world.gameObject);
            world = null;
            for (int i = 0; i < sprites.Count; i++)
                if (sprites[i] != null) Object.Destroy(sprites[i]);
            for (int i = 0; i < textures.Count; i++)
                if (textures[i] != null) Object.Destroy(textures[i]);
            sprites.Clear();
            textures.Clear();
            builtKey = null;
        }

        /// <summary>Liga ou desliga a câmera do menu (desligada durante a corrida).</summary>
        public void SetVisible(bool visible)
        {
            if (camera != null && camera.enabled != visible) camera.enabled = visible;
        }

        /// <summary>
        /// Um quadro do menu: leva a câmera para <paramref name="shot"/> e mexe a cena.
        /// <paramref name="aside01"/> desloca o assunto para a direita, em fração da meia largura da
        /// tela (o menu principal ocupa a esquerda).
        /// </summary>
        public void Tick(float dt, PostoShot shot, float aside01)
        {
            if (!Ready || shot == null) return;
            clock += dt;
            float aspect = Mathf.Max(0.5f, camera.aspect);
            // Tela mais estreita que 16:9 (celular em pé, janela quadrada): afasta para caber a mesma largura.
            float targetOrtho = shot.ortho * Mathf.Max(1f, (16f / 9f) / aspect);
            float drift = Mathf.Sin(clock * (shot.drift > 3f ? 0.11f : 0.35f)) * shot.drift;
            float targetX = shot.x + drift - aside01 * targetOrtho * aspect;
            float limit = Mathf.Max(0f, PostoScenery.HalfWidthM - targetOrtho * aspect - 1f);
            targetX = Mathf.Clamp(targetX, -limit, limit);
            float targetY = shot.y + (targetOrtho - shot.ortho) * 0.5f;

            float k = placed ? 1f - Mathf.Exp(-dt * TravelRate) : 1f;
            placed = true;
            camX += (targetX - camX) * k;
            camY += (targetY - camY) * k;
            ortho += (targetOrtho - ortho) * k;

            camera.orthographicSize = ortho;
            camera.transform.localPosition = new Vector3(camX, camY, -10f);
            float viewWidth = ortho * 2f * aspect;
            sky.transform.localScale = new Vector3(viewWidth + 1f, ortho * 2f / 64f, 1f);

            for (int i = 0; i < strips.Count; i++)
            {
                StripView strip = strips[i];
                float group = SceneryView.Snap(camX, strip.parallax, strip.tile);
                strip.transform.localPosition = new Vector3(group - (strip.copies / 2) * strip.tile, strip.y, strip.z);
            }

            // Quem está encostado nos carros sai de cena nos modos que mostram os carros inteiros.
            float wanted = PostoScenery.HidesLeaners(shot.id) ? 0f : 1f;
            if (!Mathf.Approximately(leanersShown, wanted) || dt <= 0f)
            {
                leanersShown = Mathf.MoveTowards(leanersShown, wanted, dt * 3.5f);
                var tint = new Color(1f, 1f, 1f, leanersShown);
                for (int i = 0; i < leaners.Count; i++)
                {
                    leaners[i].color = tint;
                    leaners[i].enabled = leanersShown > 0.01f;
                }
            }

            for (int i = 0; i < moving.Count; i++)
            {
                PropView view = moving[i];
                SceneryProp prop = view.prop;
                if (prop.parallax != 0f)
                {
                    Vector3 position = view.renderer.transform.localPosition;
                    position.x = prop.along + prop.parallax * (camX - prop.along);
                    view.renderer.transform.localPosition = position;
                }

                if (prop.motion != PropMotion.Talk) continue;
                int frame = PostoScenery.TalkFrame(clock, prop.phase, view.frames.Length);
                if (frame == view.current) continue;
                view.current = frame;
                view.renderer.sprite = view.frames[frame];
            }
        }
    }
}
