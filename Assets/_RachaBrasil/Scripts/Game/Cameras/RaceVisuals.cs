using RachaBrasil.Data;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O que as duas câmeras precisam saber para desenhar um carro neste quadro. É calculado uma
    /// vez só pelo <see cref="CameraManager"/> — assim a roda gira igual e o carro agacha igual na
    /// vista lateral e na traseira.
    /// </summary>
    public sealed class LaneVisual
    {
        public RaceLane lane;
        public CarSideArt sideArt;
        public CarRearArt rearArt;
        public float lateralM;
        public bool rearDriven;
        public bool frontDriven;
        public bool slick;

        /// <summary>Posição do bico do carro ao longo da pista (m). É o bico que corta o feixe da largada.</summary>
        public float positionM;
        public float speedMs;
        /// <summary>Ângulo acumulado das rodas de tração e das rodas livres (graus).</summary>
        public float drivenAngleDeg;
        public float freeAngleDeg;
        /// <summary>Inclinação da carroceria (graus). Positivo = frente para cima (arrancando).</summary>
        public float pitchDeg;
        /// <summary>A frente saiu do chão (empinada).</summary>
        public float wheelie01;
        public float chuteOpen01;
        /// <summary>Fogo no escapamento (two-step e trocas de marcha de carro turbo), 0..1.</summary>
        public float flame01;
        /// <summary>Tremedeira do motor acelerando parado, 0..1.</summary>
        public float shake01;

        internal float lastPositionM;
        internal float smokeDebt;
        internal float exhaustDebt;

        public float LengthM
        {
            get { return sideArt.lengthM; }
        }

        /// <summary>Meio do carro ao longo da pista (m).</summary>
        public float CenterM
        {
            get { return positionM - sideArt.lengthM * 0.5f; }
        }

        /// <summary>Traseira do carro ao longo da pista (m).</summary>
        public float RearM
        {
            get { return positionM - sideArt.lengthM; }
        }
    }

    /// <summary>
    /// Fumaça de pneu. As partículas vivem em coordenadas da pista (along, lateral, height), e cada
    /// câmera desenha as mesmas partículas do seu jeito.
    /// </summary>
    public sealed class SmokeSystem
    {
        public struct Particle
        {
            public bool alive;
            public float along;
            public float lateral;
            public float height;
            public float velocityAlong;
            public float velocityHeight;
            public float age;
            public float life;
            public float size;
            public float growth;
            public int lane;
        }

        public const int Capacity = 110;
        public readonly Particle[] particles = new Particle[Capacity];
        private int cursor;

        public void Clear()
        {
            for (int i = 0; i < particles.Length; i++) particles[i].alive = false;
        }

        public void Emit(int lane, float along, float lateral, float carSpeedMs, float intensity)
        {
            cursor = (cursor + 1) % Capacity;
            particles[cursor] = new Particle
            {
                alive = true,
                lane = lane,
                along = along + Random.Range(-0.15f, 0.15f),
                lateral = lateral + Random.Range(-0.12f, 0.12f),
                height = 0.15f,
                // O carro vai embora e a fumaça fica: quase parada em relação à pista.
                velocityAlong = -Random.Range(0.6f, 2.2f) + carSpeedMs * 0.12f,
                velocityHeight = Random.Range(0.5f, 1.4f),
                life = Random.Range(0.8f, 1.7f) * (0.7f + 0.5f * intensity),
                size = Random.Range(0.30f, 0.55f),
                growth = Random.Range(0.6f, 1.2f)
            };
        }

        public void Update(float dt)
        {
            for (int i = 0; i < particles.Length; i++)
            {
                if (!particles[i].alive) continue;
                particles[i].age += dt;
                if (particles[i].age >= particles[i].life)
                {
                    particles[i].alive = false;
                    continue;
                }

                particles[i].along += particles[i].velocityAlong * dt;
                particles[i].height += particles[i].velocityHeight * dt;
                particles[i].velocityAlong *= Mathf.Max(0f, 1f - 1.6f * dt);
                particles[i].size += particles[i].growth * dt;
            }
        }

        /// <summary>Opacidade da partícula: aparece rápido e some devagar.</summary>
        public static float Alpha(Particle particle)
        {
            float t = particle.age / particle.life;
            return Mathf.Clamp01(t * 8f) * (1f - t) * 0.65f;
        }
    }

    /// <summary>
    /// O pinheirinho na cena: poste e luzes (ou o cara da lanterna, em No Prep). Medidas em metros,
    /// com o pé no chão; cada câmera coloca e escala o objeto do seu jeito.
    /// </summary>
    public sealed class TreeView
    {
        private static readonly Color Off = new Color(0.16f, 0.16f, 0.19f, 1f);
        private static readonly Color BeamOn = new Color(1f, 0.90f, 0.45f, 1f);
        private static readonly Color AmberOn = new Color(1f, 0.66f, 0.08f, 1f);
        private static readonly Color GreenOn = new Color(0.25f, 1f, 0.35f, 1f);
        private static readonly Color RedOn = new Color(1f, 0.2f, 0.16f, 1f);

        private readonly SpriteRenderer pole;
        private readonly SpriteRenderer[] preStage = new SpriteRenderer[2];
        private readonly SpriteRenderer[] stage = new SpriteRenderer[2];
        private readonly SpriteRenderer[] amber1 = new SpriteRenderer[2];
        private readonly SpriteRenderer[] amber2 = new SpriteRenderer[2];
        private readonly SpriteRenderer[] amber3 = new SpriteRenderer[2];
        private readonly SpriteRenderer[] green = new SpriteRenderer[2];
        private readonly SpriteRenderer[] red = new SpriteRenderer[2];
        private readonly SpriteRenderer lamp;
        private readonly SpriteRenderer lampGlow;
        private readonly bool flashlight;

        public Transform Root { get; private set; }

        public TreeView(Transform parent, TreeMode mode)
        {
            flashlight = mode == TreeMode.Lanterna;
            Root = new GameObject(flashlight ? "Lanterna" : "Pinheirinho").transform;
            Root.SetParent(parent, false);

            if (flashlight)
            {
                Sprite man = PlaceholderArt.Cached("flagman", PlaceholderArt.DrawFlagman, PlaceholderArt.SidePpu,
                    new Vector2(0.5f, 0f));
                pole = CreateRenderer("Sinaleiro", man, Vector2.zero, 1f);
                lampGlow = CreateRenderer("Clarão", PlaceholderArt.Bulb, new Vector2(0.26f, 1.82f), 5f);
                lamp = CreateRenderer("Luz", PlaceholderArt.Bulb, new Vector2(0.26f, 1.82f), 1.4f);
                return;
            }

            Sprite poleSprite = PlaceholderArt.Cached("tree_pole", PlaceholderArt.DrawTreePole, PlaceholderArt.SidePpu,
                new Vector2(0.5f, 0f));
            pole = CreateRenderer("Poste", poleSprite, Vector2.zero, 1f);
            for (int laneIndex = 0; laneIndex < 2; laneIndex++)
            {
                float x = (laneIndex == 0 ? -6.5f : 6.5f) / PlaceholderArt.SidePpu;
                preStage[laneIndex] = CreateBulb(x, 74f, 0.6f);
                stage[laneIndex] = CreateBulb(x, 68.5f, 0.6f);
                amber1[laneIndex] = CreateBulb(x, 61f, 0.9f);
                amber2[laneIndex] = CreateBulb(x, 53.5f, 0.9f);
                amber3[laneIndex] = CreateBulb(x, 46f, 0.9f);
                green[laneIndex] = CreateBulb(x, 38.5f, 0.9f);
                red[laneIndex] = CreateBulb(x, 33f, 0.6f);
            }
        }

        private SpriteRenderer CreateBulb(float x, float pixelY, float scale)
        {
            return CreateRenderer("Luz", PlaceholderArt.Bulb, new Vector2(x, pixelY / PlaceholderArt.SidePpu), scale);
        }

        private SpriteRenderer CreateRenderer(string name, Sprite sprite, Vector2 position, float scale)
        {
            var go = new GameObject(name);
            go.transform.SetParent(Root, false);
            go.transform.localPosition = new Vector3(position.x, position.y, 0f);
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            return renderer;
        }

        public void SetSortingOrder(int order)
        {
            pole.sortingOrder = order;
            if (flashlight)
            {
                lampGlow.sortingOrder = order + 1;
                lamp.sortingOrder = order + 2;
                return;
            }

            for (int i = 0; i < 2; i++)
            {
                preStage[i].sortingOrder = order + 1;
                stage[i].sortingOrder = order + 1;
                amber1[i].sortingOrder = order + 1;
                amber2[i].sortingOrder = order + 1;
                amber3[i].sortingOrder = order + 1;
                green[i].sortingOrder = order + 1;
                red[i].sortingOrder = order + 1;
            }
        }

        public void Refresh(ChristmasTree tree)
        {
            if (flashlight)
            {
                lamp.color = tree.Green ? Color.white : Off;
                lampGlow.color = tree.Green ? new Color(1f, 1f, 0.8f, 0.45f) : new Color(1f, 1f, 1f, 0f);
                return;
            }

            for (int i = 0; i < 2; i++)
            {
                preStage[i].color = tree.PreStage[i] ? BeamOn : Off;
                stage[i].color = tree.Stage[i] ? BeamOn : Off;
                amber1[i].color = tree.Amber1 ? AmberOn : Off;
                amber2[i].color = tree.Amber2 ? AmberOn : Off;
                amber3[i].color = tree.Amber3 ? AmberOn : Off;
                // Quem queimou vê o vermelho no lugar do verde.
                green[i].color = tree.Green && !tree.Red[i] ? GreenOn : Off;
                red[i].color = tree.Red[i] ? RedOn : Off;
            }
        }
    }

    /// <summary>Pequenas utilidades para montar a cena por código.</summary>
    internal static class SceneKit
    {
        public static SpriteRenderer Sprite(Transform parent, string name, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }

        /// <summary>Sprite repetido lado a lado (e para cima) até cobrir o tamanho pedido, em metros.</summary>
        public static SpriteRenderer Tiled(Transform parent, string name, Sprite sprite, Vector2 size, int order)
        {
            SpriteRenderer renderer = Sprite(parent, name, sprite, order);
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            renderer.size = size;
            return renderer;
        }

        /// <summary>Retângulo de uma cor só.</summary>
        public static SpriteRenderer Box(Transform parent, string name, Color color, Vector2 size, int order)
        {
            SpriteRenderer renderer = Sprite(parent, name, PlaceholderArt.White, order);
            renderer.color = color;
            renderer.transform.localScale = new Vector3(size.x, size.y, 1f);
            return renderer;
        }

        public static bool IsNight(TrackData track)
        {
            return track != null && track.isNoPrep;
        }
    }
}
