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
            { "dodjao_charger", "o nome traz o modelo real Charger" },
            { "passatao_gts", "o nome traz o modelo real Pointer" },
            { "opalao_diplomata", "o nome traz a versão real Diplomata" },
            { "miurao_saga", "o nome traz o modelo real Saga" },
            { "lancerao_evo", "remete a esportivo estrangeiro (Evo)" },
            { "beeme_m_tres", "remete a marca estrangeira de luxo" },
            { "audizao_rs_dois", "remete a marca estrangeira de luxo" },
            { "audizao_rs_tres", "remete a marca estrangeira de luxo" },
            { "porschao_nove_onze_turbo", "remete a marca estrangeira de luxo" },
            { "godzilla_gt_erre", "remete a esportivo estrangeiro e a personagem registrado" }
        };

        private static readonly Dictionary<string, string> Revisar = new Dictionary<string, string>
        {
            { "voyageira_gl", "Voyage" }, { "kadettao_gsi", "Kadett" }, { "civiczao_vti", "Civic" },
            { "civiczao_si", "Civic" }, { "corcelao_gt", "Corcel" }, { "corcelao_dois_gt", "Corcel" },
            { "golfao_gti", "Golf" }, { "dusterzao_4x4", "Duster" }, { "upzinho_tsi", "Up" },
            { "virtusao_tsi", "Virtus" }, { "passatao_ts", "Passat" }, { "landauzao_v8", "Landau" },
            { "ogginho_css", "Oggi" }, { "escortao_xr3", "Escort" }, { "paratizona_gls", "Parati" },
            { "paratizona_gti", "Parati" }, { "pointerzao_gti", "Pointer" }, { "paliozinho_16v", "Palio" }
        };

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
