using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Curvas de animação. Todas recebem o andamento de 0 a 1 e devolvem o valor animado, que também
    /// vai de 0 a 1 (as "Out" chegam rápido e assentam; Back e Elastic passam um pouco do ponto).
    /// </summary>
    public static class Ease
    {
        public static float OutCubic(float t)
        {
            t = 1f - Mathf.Clamp01(t);
            return 1f - t * t * t;
        }

        /// <summary>Passa ~10% do alvo e volta: dá o "pulinho" de coisa que encaixou.</summary>
        public static float OutBack(float t)
        {
            const float overshoot = 1.70158f;
            t = Mathf.Clamp01(t) - 1f;
            return 1f + (overshoot + 1f) * t * t * t + overshoot * t * t;
        }

        /// <summary>Chega e balança como mola.</summary>
        public static float OutElastic(float t)
        {
            t = Mathf.Clamp01(t);
            if (t <= 0f) return 0f;
            if (t >= 1f) return 1f;
            return Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * (2f * Mathf.PI / 3f)) + 1f;
        }

        /// <summary>
        /// Andamento (0..1) de uma animação que começou em <paramref name="startedAt"/> e dura
        /// <paramref name="seconds"/>, no relógio que não para na pausa.
        /// </summary>
        public static float Progress(float startedAt, float seconds)
        {
            if (seconds <= 0f) return 1f;
            return Mathf.Clamp01((Time.unscaledTime - startedAt) / seconds);
        }

        /// <summary>
        /// "Pop": o valor salta para <paramref name="peak"/> e assenta em 1 (o número da marcha
        /// na troca, por exemplo).
        /// </summary>
        public static float Pop(float startedAt, float seconds, float peak)
        {
            float t = Progress(startedAt, seconds);
            return t >= 1f ? 1f : Mathf.LerpUnclamped(peak, 1f, OutBack(t));
        }
    }
}
