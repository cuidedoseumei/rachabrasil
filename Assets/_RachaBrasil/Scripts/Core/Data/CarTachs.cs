using System.Collections.Generic;

namespace RachaBrasil.Data
{
    /// <summary>Um conta-giros de arrancada que o jogador pode comprar para o painel da corrida.</summary>
    public sealed class TachChoice
    {
        public readonly string id;
        public readonly string displayName;
        /// <summary>Mostrador preto com traços brancos (falso = mostrador branco com traços pretos).</summary>
        public readonly bool darkFace;

        public TachChoice(string id, string displayName, bool darkFace)
        {
            this.id = id;
            this.displayName = displayName;
            this.darkFace = darkFace;
        }
    }

    /// <summary>
    /// Conta-giros grande de arrancada, com shift light, no meio do painel da corrida. É um
    /// acessório comprado na oficina: sem ele (id vazio) o carro corre com o painel digital de série,
    /// que mostra o giro numa barra. Existe com fundo claro ou escuro. O save guarda só o id.
    /// </summary>
    public static class CarTachs
    {
        public const string NoneName = "Painel de série";
        public const string LightId = "claro";
        public const string DarkId = "escuro";

        public static readonly IReadOnlyList<TachChoice> All = new List<TachChoice>
        {
            new TachChoice(LightId, "Conta-giros fundo claro", false),
            new TachChoice(DarkId, "Conta-giros fundo escuro", true)
        };

        /// <summary>O conta-giros pelo id, ou null (id vazio ou desconhecido = painel de série).</summary>
        public static TachChoice Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < All.Count; i++)
                if (All[i].id == id) return All[i];
            return null;
        }

        /// <summary>Nome para a tela.</summary>
        public static string NameOf(string id)
        {
            TachChoice tach = Find(id);
            return tach != null ? tach.displayName : NoneName;
        }

        /// <summary>
        /// A próxima opção na lista (step +1) ou a anterior (-1), dando a volta e passando pelo
        /// painel de série, que fica antes da primeira.
        /// </summary>
        public static string Step(string id, int step)
        {
            int count = All.Count + 1; // posição 0 = painel de série
            int index = 0;
            TachChoice current = Find(id);
            if (current != null)
                for (int i = 0; i < All.Count; i++)
                    if (All[i] == current) index = i + 1;

            index = ((index + step) % count + count) % count;
            return index == 0 ? "" : All[index - 1].id;
        }
    }
}
