using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>O que a plateia vê de um carro neste quadro.</summary>
    public struct CrowdCar
    {
        /// <summary>Meio do carro ao longo da pista (m).</summary>
        public float x;
        public float speedMs;
        /// <summary>Queimando pneu (burnout ou largada patinando), 0..1.</summary>
        public float smoke01;
    }

    /// <summary>Como uma pessoa da plateia está se mexendo neste quadro.</summary>
    public struct CrowdFrame
    {
        public CrowdPose pose;
        public NearPose nearPose;
        /// <summary>Pulo (pixels do desenho para cima).</summary>
        public int jumpPx;
    }

    /// <summary>
    /// A plateia por pessoa: cada um se anima com o clima da corrida (o mesmo do som da plateia) e,
    /// mais ainda, com o carro passando na frente dele. Sem Unity: o jogo e o estúdio usam o mesmo
    /// cálculo.
    /// </summary>
    public static class CrowdBehavior
    {
        /// <summary>Até quantos metros de distância um carro passando anima a pessoa.</summary>
        public const float ReachM = 16f;
        public const float RisePerSec = 3.5f;
        public const float FallPerSec = 0.45f;

        /// <summary>Quantas aparências diferentes a plateia usa (a semente do lugar escolhe uma).</summary>
        public const int LookCount = 48;

        /// <summary>Aparência (0..<see cref="LookCount"/>) de quem ocupa o lugar.</summary>
        public static int LookIndex(CrowdSpot spot)
        {
            return (spot.lookSeed & 0x7FFFFFFF) % LookCount;
        }

        public static PersonLook Look(int lookIndex)
        {
            return PersonLook.Random(lookIndex * 131 + 7);
        }

        /// <summary>
        /// Se <see cref="Frame"/> pode chegar a esta pose para alguém assim (o jogo só desenha as
        /// poses que vai usar). Pode dizer sim a mais, nunca a menos.
        /// </summary>
        public static bool MayUse(CrowdPose pose, bool seated, PersonProp prop)
        {
            switch (pose)
            {
                case CrowdPose.SitIdle:
                case CrowdPose.SitLean:
                case CrowdPose.SitClap:
                    return seated;
                case CrowdPose.SitPhone:
                    return seated && prop == PersonProp.Phone;
                case CrowdPose.StandIdle:
                case CrowdPose.StandIdle2:
                case CrowdPose.StandClap:
                    return !seated;
                case CrowdPose.StandFilm:
                    return prop == PersonProp.Phone;
                case CrowdPose.StandFlagA:
                case CrowdPose.StandFlagB:
                    return prop == PersonProp.Flag;
                default:
                    return prop == PersonProp.None;
            }
        }

        public static bool MayUse(NearPose pose, PersonProp prop)
        {
            return pose != NearPose.Film || prop == PersonProp.Phone;
        }

        /// <summary>Animação alvo da pessoa em <paramref name="x"/> (m na pista, já com parallax).</summary>
        public static float Target(float x, float temper, float globalCheer, CrowdCar[] cars, int carCount)
        {
            float local = 0f;
            for (int i = 0; i < carCount; i++)
            {
                float distance = Mathf.Abs(cars[i].x - x);
                if (distance >= ReachM) continue;
                float near = 1f - distance / ReachM;
                float speed = Mathf.Clamp01(cars[i].speedMs / 18f);
                float show = Mathf.Max(speed, cars[i].smoke01 * 0.9f);
                local = Mathf.Max(local, near * near * (0.35f + 0.85f * show));
            }

            return Mathf.Clamp01((globalCheer * 0.55f + local) * temper);
        }

        /// <summary>Sobe rápido quando o carro chega e baixa devagar depois que ele passa.</summary>
        public static float Approach(float current, float target, float dt)
        {
            if (target > current) return Mathf.Min(target, current + RisePerSec * dt);
            return Mathf.Max(target, current - FallPerSec * dt);
        }

        /// <summary>Pose da pessoa para o nível de animação e o tempo (s).</summary>
        public static CrowdFrame Frame(float excitement, float time, int seed, bool seated, PersonProp prop)
        {
            var frame = new CrowdFrame();
            float phase = (seed % 997) * 0.173f;
            // Cada um num ritmo um pouco diferente.
            float rate = 0.9f + (seed % 7) * 0.06f;
            float t = time * rate + phase;
            bool slowTick = Mathf.Sin(t * 1.3f) > 0f;
            bool fastTick = Mathf.Sin(t * 13f) > 0f;

            if (excitement < 0.28f)
            {
                if (prop == PersonProp.Phone && (seed % 3 == 0)) frame.pose = seated ? CrowdPose.SitPhone : CrowdPose.StandFilm;
                else if (seated) frame.pose = slowTick ? CrowdPose.SitIdle : CrowdPose.SitLean;
                else frame.pose = slowTick ? CrowdPose.StandIdle : CrowdPose.StandIdle2;
                if (prop == PersonProp.Flag && !seated) frame.pose = Mathf.Sin(t * 5f) > 0f ? CrowdPose.StandFlagA : CrowdPose.StandFlagB;
                frame.nearPose = seed % 4 == 0 ? NearPose.HandsOnHips : NearPose.Idle;
                if (prop == PersonProp.Phone && seed % 2 == 0) frame.nearPose = NearPose.Film;
                return frame;
            }

            if (excitement < 0.55f)
            {
                frame.pose = fastTick ? (seated ? CrowdPose.SitClap : CrowdPose.StandClap) : (seated ? CrowdPose.SitIdle : CrowdPose.StandIdle);
                if (prop == PersonProp.Phone) frame.pose = CrowdPose.StandFilm;
                if (prop == PersonProp.Flag) frame.pose = Mathf.Sin(t * 8f) > 0f ? CrowdPose.StandFlagA : CrowdPose.StandFlagB;
                frame.nearPose = prop == PersonProp.Phone ? NearPose.Film : seed % 3 == 0 ? NearPose.Point : NearPose.ArmsUp2;
                if (frame.nearPose == NearPose.ArmsUp2 && !slowTick) frame.nearPose = NearPose.Idle;
                return frame;
            }

            switch (prop)
            {
                case PersonProp.Phone:
                    frame.pose = CrowdPose.StandFilm;
                    frame.nearPose = NearPose.Film;
                    break;
                case PersonProp.Flag:
                    frame.pose = Mathf.Sin(t * 11f) > 0f ? CrowdPose.StandFlagA : CrowdPose.StandFlagB;
                    frame.nearPose = NearPose.ArmsUp;
                    break;
                default:
                {
                    bool alt = Mathf.Sin(t * 9f) > 0f;
                    frame.pose = seed % 5 == 0 ? CrowdPose.StandFist : alt ? CrowdPose.StandCheer : CrowdPose.StandCheer2;
                    frame.nearPose = alt ? NearPose.ArmsUp : NearPose.ArmsUp2;
                    break;
                }
            }

            if (excitement > 0.8f && prop != PersonProp.Phone)
            {
                // Pulando.
                frame.jumpPx = Mathf.RoundToInt(Mathf.Abs(Mathf.Sin(t * 7.5f)) * 5f * (excitement - 0.6f) * 2.5f);
            }

            return frame;
        }
    }
}
