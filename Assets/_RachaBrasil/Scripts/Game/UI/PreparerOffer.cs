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

        /// <summary>
        /// Chama o preparador: ele acerta uma cópia do carro (com a tela de espera), depois mostra o que
        /// mudou, o ganho e o preço; se o jogador aceitar, paga e o acerto vai para o carro.
        /// </summary>
        public static void Open(GameApp app, TuningManager workshop)
        {
            PreparerJob job = workshop.StartPreparer();
            if (job == null) return;
            app.RunBusy("Preparador acertando o carro", job.Step, () => job.Done ? "Pronto" : "Acertando " + job.Stage, () => job.Progress,
                () => ShowResult(app, workshop, job));
        }

        private static void ShowResult(GameApp app, TuningManager workshop, PreparerJob job)
        {
            PreparerQuote quote = job.quote;
            BuildComparison c = job.Comparison;

            var text = new System.Text.StringBuilder();
            text.Append("Acerto para ").Append(workshop.ReferenceTrack != null ? workshop.ReferenceTrack.displayName : "a pista")
                .Append(" (").Append(workshop.ReferenceDistance.ToLabel()).Append("), dentro da margem de segurança:\n");
            foreach (string line in job.Changes) text.Append("· ").Append(line).Append('\n');

            text.Append("\nDe ").Append(Mathf.RoundToInt(c.before.dyno.peakPowerCv)).Append(" para ")
                .Append(Mathf.RoundToInt(c.after.dyno.peakPowerCv)).Append(" cv");
            if (c.before.predictedRun.finished && c.after.predictedRun.finished)
                text.Append(" · de ").Append(Seconds(c.before.predictedRun.elapsedTime)).Append(" para ")
                    .Append(Seconds(c.after.predictedRun.elapsedTime)).Append(" s");
            text.Append(".\n");

            text.Append(job.Price > 0 ? "Preço: " + EconomyRules.Money(job.Price) : "De graça no modo livre (na carreira, " +
                                                                                     EconomyRules.Money(job.CareerPrice) + ")");
            text.Append(", pela potência (").Append(Mathf.RoundToInt(c.after.dyno.peakPowerCv)).Append(" cv)");
            if (quote.complexity.Count > 0) text.Append(" e pela complexidade: ").Append(string.Join(", ", quote.complexity.ToArray()));
            text.Append(".\nTrocar peça, combustível, pressão ou corte depois pede um acerto novo.");

            string yes = job.Price > 0 ? "PAGAR " + EconomyRules.Money(job.Price) : "GRAVAR O ACERTO";
            app.Confirm("Acerto do preparador", text.ToString(), yes, () =>
            {
                string reason;
                if (workshop.HirePreparer(job, out reason)) app.Toast("Acerto do preparador gravado.", UiTheme.Green);
                else app.Toast(reason ?? "Não deu para fazer o acerto.", UiTheme.Red);
            });
        }

        private static string Seconds(float value)
        {
            return value.ToString("0.000", CultureInfo.InvariantCulture).Replace('.', ',');
        }
    }
}
