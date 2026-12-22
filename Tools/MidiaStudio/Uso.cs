using System.Collections.Generic;

namespace RachaBrasil.MidiaStudio
{
    /// <summary>
    /// Quais carros podem aparecer em divulgação. "evitar" = regra do dono (nome de modelo real por
    /// inteiro, como versão, ou marca estrangeira de luxo); "revisar" = o apelido contém por inteiro o
    /// nome de um modelo real; "livre" = nenhum dos dois.
    /// </summary>
    public static class Uso
    {
        private static readonly Dictionary<string, string> Evitar = new Dictionary<string, string>
        {
            { "miurao_saga", "o nome traz o modelo real Saga" },
            { "lancerao_evo", "remete a esportivo estrangeiro (Evo)" },
            { "beeme_m_tres", "remete a marca estrangeira de luxo" },
            { "audizao_rs_dois", "remete a marca estrangeira de luxo" },
            { "audizao_rs_tres", "remete a marca estrangeira de luxo" },
            { "porschao_nove_onze_turbo", "remete a marca estrangeira de luxo" },
            { "godzilla_gt_erre", "remete a esportivo estrangeiro e a personagem registrado" }
        };

        /// <summary>
        /// Id -> nome real que o apelido contém. Está vazia porque o dono trocou os apelidos no catálogo;
        /// serve para segurar um carro novo até ele decidir.
        /// </summary>
        private static readonly Dictionary<string, string> Revisar = new Dictionary<string, string>();

        public static string De(string id, out string motivo)
        {
            if (Evitar.TryGetValue(id, out motivo)) return "evitar";
            if (Revisar.TryGetValue(id, out string modelo))
            {
                motivo = "o apelido contém por inteiro o nome real \"" + modelo + "\"";
                return "revisar";
            }

            motivo = "";
            return "livre";
        }
    }
}
