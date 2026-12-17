using System.Globalization;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Tuning;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O acerto do preparador na oficina (tela da injeção e aba Acerto): o texto do botão, o estado do
    /// mapa e o orçamento antes de pagar.
    /// </summary>
    public static class PreparerOffer
    {
        /// <summary>Texto do botão: com o preço, ou dizendo que o mapa já está feito.</summary>
        public static string ButtonLabel(TuningManager workshop)
        {
            if (workshop.HasCurrentPreparerMap) return "MAPA DO PREPARADOR OK";
            PreparerQuote quote = workshop.PreparerQuote;
            if (quote == null) return "PREPARADOR";
            string verb = workshop.HasOutdatedPreparerMap ? "REFAZER ACERTO" : "ACERTO DO PREPARADOR";
            return verb + " · " + (quote.price > 0 ? EconomyRules.Money(quote.price) : "GRÁTIS");
        }

        /// <summary>Dá para chamar o preparador agora?</summary>
        public static bool Available(TuningManager workshop)
        {
            return workshop.PreparerQuote != null && !workshop.HasCurrentPreparerMap;
        }

        /// <summary>Uma frase sobre de quem é o mapa ("Mapa padrão.", "Mapa do preparador."...).</summary>
        public static string MapState(TuningManager workshop)
        {
            if (workshop.HasCurrentPreparerMap) return "Mapa do preparador.";
            if (workshop.HasOutdatedPreparerMap) return "Mapa do preparador feito para outro acerto do carro: refaça.";
            return workshop.Ecu.IsDefault ? "Mapa padrão." : "Mapa próprio.";
        }

        /// <summary>Selo curto do estado do mapa (cabeçalho da tela da injeção).</summary>
        public static string MapBadge(TuningManager workshop, out Color color)
        {
            if (workshop.HasCurrentPreparerMap)
            {
                color = UiTheme.Green;
                return "MAPA DO PREPARADOR";
            }

            if (workshop.HasOutdatedPreparerMap)
            {
                color = UiTheme.Orange;
                return "PREPARADOR: CARRO MUDOU";
            }

            color = workshop.Ecu.IsDefault ? UiTheme.TextFaint : UiTheme.Blue;
            return workshop.Ecu.IsDefault ? "MAPA PADRÃO" : "MAPA PRÓPRIO";
        }

        /// <summary>Mostra o orçamento e, se o jogador aceitar, paga e grava o mapa do preparador.</summary>
        public static void Open(GameApp app, TuningManager workshop)
        {
            PreparerQuote quote = workshop.PreparerQuote;
            if (quote == null) return;
            BuildComparison c = quote.comparison;

            var text = new System.Text.StringBuilder();
            text.Append("O preparador analisa as peças montadas e faz os mapas de injeção e ignição com 99% do que o motor dá, ")
                .Append("com uma folga até a detonação, e acerta a largada (two-step, pressão de largada e embreagem) para a potência nova.\n\n");
            text.Append(Mathf.RoundToInt(c.before.dyno.peakPowerCv)).Append(" → ").Append(Mathf.RoundToInt(c.after.dyno.peakPowerCv))
                .Append(" cv");
            if (c.before.predictedRun.finished && c.after.predictedRun.finished)
                text.Append(" · ").Append(Seconds(c.before.predictedRun.elapsedTime)).Append(" → ")
                    .Append(Seconds(c.after.predictedRun.elapsedTime)).Append(" s em ").Append(workshop.ReferenceTrack.displayName)
                    .Append(" (").Append(workshop.ReferenceDistance.ToLabel()).Append(")");
            text.Append(".\n");

            text.Append(quote.price > 0 ? "Preço: " + EconomyRules.Money(quote.price) : "De graça no modo livre (na carreira, " +
                                                                                          EconomyRules.Money(quote.careerPrice) + ")");
            text.Append(", pela potência (").Append(Mathf.RoundToInt(quote.tunedPowerCv)).Append(" cv)");
            if (quote.complexity.Count > 0) text.Append(" e pela complexidade: ").Append(string.Join(", ", quote.complexity.ToArray()));
            text.Append(".\n\n");
            text.Append("Compensações por pressão ficam zeradas; 2-step, compensações por tempo, pressão por marcha, shift light, ")
                .Append("corte e pressão do turbo não mudam. Trocar peça, combustível, pressão ou corte depois pede um acerto novo.");

            string yes = quote.price > 0 ? "PAGAR " + EconomyRules.Money(quote.price) : "FAZER O ACERTO";
            app.Confirm("Acerto do preparador", text.ToString(), yes, () =>
            {
                string reason;
                if (workshop.HirePreparer(out reason)) app.Toast("Mapa do preparador gravado.", UiTheme.Green);
                else app.Toast(reason ?? "Não deu para fazer o acerto.", UiTheme.Red);
            });
        }

        private static string Seconds(float value)
        {
            return value.ToString("0.000", CultureInfo.InvariantCulture).Replace('.', ',');
        }
    }
}
