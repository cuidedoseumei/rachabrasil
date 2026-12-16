using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O que sobra de uma quebra na pista: línguas de fogo no cofre, pedaços de motor voando e
    /// parando no asfalto, faíscas, pingos de óleo (ou água) e a poça embaixo do carro parado.
    /// Tudo em coordenadas da pista (along, lateral, height), como a fumaça; o
    /// <see cref="SideViewRig"/> projeta na tela.
    /// </summary>
    public sealed class WreckFx
    {
        public const float Gravity = 9.8f;

        public struct Flame
        {
            public bool alive;
            public int lane;
            public float along;
            public float lateral;
            public float height;
            public float velocityAlong;
            public float velocityHeight;
            public float age;
            public float life;
            public float size;
            public int variant;
        }

        public struct Piece
        {
            public bool alive;
            public int lane;
            public float along;
            public float lateral;
            public float height;
            public float velocityAlong;
            public float velocityHeight;
            public float angle;
            public float spin;
            public bool resting;
            public int variant;
        }

        public struct Spark
        {
            public bool alive;
            public int lane;
            public float along;
            public float lateral;
            public float height;
            public float velocityAlong;
            public float velocityHeight;
            public float age;
            public float life;
        }

        public struct Stain
        {
            public bool alive;
            public float along;
            public float lateral;
            /// <summary>Comprimento do risco (m): pingo rápido vira risco.</summary>
            public float length;
            public float width;
            public FluidKind fluid;
        }

        /// <summary>Poça embaixo do carro parado (uma por pista).</summary>
        public struct Puddle
        {
            public bool active;
            public float along;
            public float lateral;
            public float radiusM;
            public FluidKind fluid;
        }

        public const int FlameCapacity = 80;
        public const int PieceCapacity = 40;
        public const int SparkCapacity = 90;
        public const int StainCapacity = 200;

        public readonly Flame[] flames = new Flame[FlameCapacity];
        public readonly Piece[] pieces = new Piece[PieceCapacity];
        public readonly Spark[] sparks = new Spark[SparkCapacity];
        public readonly Stain[] stains = new Stain[StainCapacity];
        public readonly Puddle[] puddles = new Puddle[2];

        private int flameCursor;
        private int pieceCursor;
        private int sparkCursor;
        private int stainCursor;

        public void Clear()
        {
            for (int i = 0; i < flames.Length; i++) flames[i].alive = false;
            for (int i = 0; i < pieces.Length; i++) pieces[i].alive = false;
            for (int i = 0; i < sparks.Length; i++) sparks[i].alive = false;
            for (int i = 0; i < stains.Length; i++) stains[i].alive = false;
            for (int i = 0; i < puddles.Length; i++) puddles[i].active = false;
        }

        public void EmitFlame(int lane, float along, float lateral, float height, float velocityAlong, float velocityHeight,
            float life, float size)
        {
            flameCursor = (flameCursor + 1) % FlameCapacity;
            flames[flameCursor] = new Flame
            {
                alive = true,
                lane = lane,
                along = along,
                lateral = lateral,
                height = height,
                velocityAlong = velocityAlong,
                velocityHeight = velocityHeight,
                life = life,
                size = size,
                variant = Random.Range(0, WreckArt.FlameVariants)
            };
        }

        public void EmitPiece(int lane, float along, float lateral, float height, float velocityAlong, float velocityHeight)
        {
            pieceCursor = (pieceCursor + 1) % PieceCapacity;
            pieces[pieceCursor] = new Piece
            {
                alive = true,
                lane = lane,
                along = along,
                lateral = lateral,
                height = height,
                velocityAlong = velocityAlong,
                velocityHeight = velocityHeight,
                angle = Random.Range(0f, 360f),
                spin = Random.Range(-900f, 900f),
                variant = Random.Range(0, WreckArt.DebrisVariants)
            };
        }

        public void EmitSpark(int lane, float along, float lateral, float height, float velocityAlong, float velocityHeight)
        {
            sparkCursor = (sparkCursor + 1) % SparkCapacity;
            sparks[sparkCursor] = new Spark
            {
                alive = true,
                lane = lane,
                along = along,
                lateral = lateral,
                height = height,
                velocityAlong = velocityAlong,
                velocityHeight = velocityHeight,
                life = Random.Range(0.2f, 0.55f)
            };
        }

        public void EmitStain(float along, float lateral, float length, float width, FluidKind fluid)
        {
            stainCursor = (stainCursor + 1) % StainCapacity;
            stains[stainCursor] = new Stain
            {
                alive = true,
                along = along,
                lateral = lateral,
                length = length,
                width = width,
                fluid = fluid
            };
        }

        public void SetPuddle(int lane, float along, float lateral, float radiusM, FluidKind fluid)
        {
            if (lane < 0 || lane >= puddles.Length) return;
            puddles[lane] = new Puddle { active = radiusM > 0.01f, along = along, lateral = lateral, radiusM = radiusM, fluid = fluid };
        }

        public void Update(float dt)
        {
            if (dt <= 0f) return;

            for (int i = 0; i < flames.Length; i++)
            {
                if (!flames[i].alive) continue;
                flames[i].age += dt;
                if (flames[i].age >= flames[i].life)
                {
                    flames[i].alive = false;
                    continue;
                }

                flames[i].along += flames[i].velocityAlong * dt;
                flames[i].height += flames[i].velocityHeight * dt;
            }

            for (int i = 0; i < pieces.Length; i++)
            {
                if (!pieces[i].alive || pieces[i].resting) continue;
                pieces[i].velocityHeight -= Gravity * dt;
                pieces[i].along += pieces[i].velocityAlong * dt;
                pieces[i].height += pieces[i].velocityHeight * dt;
                pieces[i].angle += pieces[i].spin * dt;
                if (pieces[i].height > 0f) continue;

                pieces[i].height = 0f;
                if (pieces[i].velocityHeight < -1.4f)
                {
                    // Quica no asfalto, perdendo força.
                    pieces[i].velocityHeight = -pieces[i].velocityHeight * 0.3f;
                    pieces[i].velocityAlong *= 0.55f;
                    pieces[i].spin *= 0.5f;
                    continue;
                }

                // Escorrega até parar.
                pieces[i].velocityHeight = 0f;
                float slide = Mathf.Abs(pieces[i].velocityAlong);
                slide = Mathf.Max(0f, slide - 9f * dt);
                pieces[i].velocityAlong = Mathf.Sign(pieces[i].velocityAlong) * slide;
                pieces[i].spin = Mathf.MoveTowards(pieces[i].spin, 0f, 2000f * dt);
                if (slide <= 0.01f) pieces[i].resting = true;
            }

            for (int i = 0; i < sparks.Length; i++)
            {
                if (!sparks[i].alive) continue;
                sparks[i].age += dt;
                if (sparks[i].age >= sparks[i].life)
                {
                    sparks[i].alive = false;
                    continue;
                }

                sparks[i].velocityHeight -= Gravity * dt;
                sparks[i].along += sparks[i].velocityAlong * dt;
                sparks[i].height += sparks[i].velocityHeight * dt;
                if (sparks[i].height < 0f)
                {
                    sparks[i].height = 0f;
                    sparks[i].velocityHeight = Mathf.Abs(sparks[i].velocityHeight) * 0.25f;
                    sparks[i].velocityAlong *= 0.7f;
                }
            }
        }

        /// <summary>Cor da língua de fogo conforme envelhece: amarela, laranja, vermelha e some.</summary>
        public static Color FlameColor(Flame flame)
        {
            float t = flame.age / flame.life;
            float alpha = Mathf.Clamp01((1f - t) * 1.6f);
            return new Color(1f, Mathf.Lerp(1f, 0.55f, t), Mathf.Lerp(1f, 0.4f, t), alpha);
        }

        /// <summary>Tamanho da língua de fogo: cresce rápido e afina subindo.</summary>
        public static float FlameScale(Flame flame)
        {
            float t = flame.age / flame.life;
            return flame.size * Mathf.Clamp01(t * 6f) * (1f - 0.55f * t);
        }
    }
}
