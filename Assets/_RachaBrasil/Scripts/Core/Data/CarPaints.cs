using System.Collections.Generic;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>Uma cor de pintura que o jogador pode escolher para o carro.</summary>
    public sealed class PaintChoice
    {
        public readonly string id;
        public readonly string displayName;
        public readonly Color color;

        public PaintChoice(string id, string displayName, Color color)
        {
            this.id = id;
            this.displayName = displayName;
            this.color = color;
        }
    }

    /// <summary>
    /// Cores de pintura do jogo. A primeira opção é sempre a cor de fábrica do modelo (id vazio);
    /// as outras são as cores clássicas dos nacionais. O save guarda só o id.
    /// </summary>
    public static class CarPaints
    {
        public const string FactoryName = "Cor de fábrica";

        public static readonly IReadOnlyList<PaintChoice> All = new List<PaintChoice>
        {
            new PaintChoice("vermelho", "Vermelho", new Color(0.78f, 0.08f, 0.08f, 1f)),
            new PaintChoice("vinho", "Vinho", new Color(0.42f, 0.06f, 0.10f, 1f)),
            new PaintChoice("laranja", "Laranja", new Color(0.92f, 0.42f, 0.06f, 1f)),
            new PaintChoice("amarelo", "Amarelo", new Color(0.95f, 0.78f, 0.10f, 1f)),
            new PaintChoice("bege", "Bege", new Color(0.85f, 0.78f, 0.60f, 1f)),
            new PaintChoice("marrom", "Marrom", new Color(0.40f, 0.25f, 0.14f, 1f)),
            new PaintChoice("verde", "Verde", new Color(0.10f, 0.42f, 0.20f, 1f)),
            new PaintChoice("azul_celeste", "Azul-celeste", new Color(0.40f, 0.62f, 0.85f, 1f)),
            new PaintChoice("azul", "Azul", new Color(0.12f, 0.25f, 0.62f, 1f)),
            new PaintChoice("branco", "Branco", new Color(0.94f, 0.94f, 0.92f, 1f)),
            new PaintChoice("prata", "Prata", new Color(0.70f, 0.72f, 0.75f, 1f)),
            new PaintChoice("grafite", "Cinza grafite", new Color(0.33f, 0.35f, 0.38f, 1f)),
            new PaintChoice("preto", "Preto", new Color(0.08f, 0.08f, 0.09f, 1f))
        };

        /// <summary>A cor pelo id, ou null (id vazio ou desconhecido = cor de fábrica).</summary>
        public static PaintChoice Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < All.Count; i++)
                if (All[i].id == id) return All[i];
            return null;
        }

        /// <summary>Nome da cor para a tela.</summary>
        public static string NameOf(string id)
        {
            PaintChoice paint = Find(id);
            return paint != null ? paint.displayName : FactoryName;
        }

        /// <summary>
        /// A próxima cor na lista (step +1) ou a anterior (-1), dando a volta e passando pela cor
        /// de fábrica, que fica antes da primeira.
        /// </summary>
        public static string Step(string id, int step)
        {
            int count = All.Count + 1; // posição 0 = cor de fábrica
            int index = 0;
            PaintChoice current = Find(id);
            if (current != null)
                for (int i = 0; i < All.Count; i++)
                    if (All[i] == current) index = i + 1;

            index = ((index + step) % count + count) % count;
            return index == 0 ? "" : All[index - 1].id;
        }
    }
}
