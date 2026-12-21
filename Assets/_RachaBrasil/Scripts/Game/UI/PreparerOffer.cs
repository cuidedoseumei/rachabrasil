using System.Globalization;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Tuning;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O acerto do preparador na oficina (tela da injeção e aba Acerto): o texto do botão, o estado do
    /// mapa, a escolha do preparador novato (mapa com 96%) ou experiente (98%, 50% mais caro) e o
    /// orçamento antes de pagar.
    /// </summary>
    public static class PreparerOffer
    {
        /// <summary>
        /// Texto do botão. O preço muda com o preparador (novato ou experiente), então ele só aparece na
        /// escolha; com o mapa feito, o botão diz qual opção está no carro e deixa trocar pela outra.
        /// </summary>
        public static string ButtonLabel(TuningManager workshop)
        {
            if (workshop.HasCurrentPreparerMap)
                return "PREPARADOR " + PreparerTuner.Label(workshop.CurrentPreparerLevel).ToUpperInvariant();
            PreparerQuote quote = workshop.PreparerQuote;
            if (quote == null) return "PREPARADOR";
            string verb = workshop.HasOutdatedPreparerMap ? "REFAZER ACERTO" : "ACERTO DO PREPARADOR";
            return quote.price > 0 ? verb : verb + " · GRÁTIS";
        }

        /// <summary>Dá para chamar o preparador agora (também para trocar a opção do acerto que está no carro)?</summary>
        public static bool Available(TuningManager workshop)
        {
            return workshop.PreparerQuote != null;
        }

        /// <summary>Uma frase sobre de quem é o mapa ("Mapa padrão.", "Mapa do preparador novato."...).</summary>
        public static string MapState(TuningManager workshop)
        {
            if (workshop.HasCurrentPreparerMap)
                return "Mapa do preparador " + PreparerTuner.Label(workshop.CurrentPreparerLevel) + ".";
            if (workshop.HasOutdatedPreparerMap) return "Mapa do preparador feito para outro acerto do carro: refaça.";
            return workshop.Ecu.IsDefault ? "Mapa padrão." : "Mapa próprio.";
        }

        /// <summary>Selo curto do estado do mapa (cabeçalho da tela da injeção).</summary>
        public static string MapBadge(TuningManager workshop, out Color color)
        {
            if (workshop.HasCurrentPreparerMap)
            {
                color = UiTheme.Green;
                return "PREPARADOR " + PreparerTuner.Label(workshop.CurrentPreparerLevel).ToUpperInvariant();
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
        /// Chama o preparador: primeiro o jogador escolhe o novato (mapa com 96% do potencial) ou o
        /// experiente (98%, 50% mais caro); ele acerta uma cópia do carro (com a tela de espera), depois
        /// mostra o que mudou, o ganho, o risco e o preço; se o jogador aceitar, paga e o acerto vai
        /// para o carro.
        /// </summary>
        public static void Open(GameApp app, TuningManager workshop)
        {
            PreparerQuote novato = workshop.GetPreparerQuote(PreparerLevel.Novato);
            PreparerQuote experiente = workshop.GetPreparerQuote(PreparerLevel.Experiente);
            if (novato == null || experiente == null) return;
            bool hasNovato = workshop.HasCurrentPreparerMapFor(PreparerLevel.Novato);
            bool hasExperiente = workshop.HasCurrentPreparerMapFor(PreparerLevel.Experiente);

            var text = new System.Text.StringBuilder();
            text.Append("Ele acerta o carro inteiro para ")
                .Append(workshop.ReferenceTrack != null ? workshop.ReferenceTrack.displayName : "a pista")
                .Append(" (").Append(workshop.ReferenceDistance.ToLabel()).Append("). Escolha o preparador:\n\n");
            text.Append("NOVATO: deixa os mapas com ").Append(Whole(PreparerTuner.PerformanceFor(PreparerLevel.Novato)))
                .Append(" do potencial do carro. ").Append(PriceText(novato))
                .Append(hasNovato ? " (já está no carro)" : "").Append(".\n");
            text.Append("EXPERIENTE: chega a ").Append(Whole(PreparerTuner.PerformanceFor(PreparerLevel.Experiente)))
                .Append(" do potencial e cobra 50% a mais. ").Append(PriceText(experiente))
                .Append(hasExperiente ? " (já está no carro)" : "").Append(".\n\n");
            text.Append("Os dois acertam com no máximo ").Append(Percent(PreparerTuner.MaxRisk))
                .Append(" de chance de quebrar o motor ou o câmbio por puxada (sem contar o risco próprio do combustível e o desgaste das peças). O preço sai da potência que o carro ficar.");

            var labels = new System.Collections.Generic.List<string> { "CANCELAR" };
            var kinds = new System.Collections.Generic.List<ButtonKind> { ButtonKind.Normal };
            var actions = new System.Collections.Generic.List<System.Action> { null };
            if (!hasNovato)
            {
                labels.Add("NOVATO");
                kinds.Add(ButtonKind.Normal);
                actions.Add(() => Start(app, workshop, PreparerLevel.Novato));
            }

            if (!hasExperiente)
            {
                labels.Add("EXPERIENTE");
                kinds.Add(ButtonKind.Primary);
                actions.Add(() => Start(app, workshop, PreparerLevel.Experiente));
            }

            app.Choose("Acerto do preparador", text.ToString(), labels.ToArray(), kinds.ToArray(), actions.ToArray());
        }

        private static void Start(GameApp app, TuningManager workshop, PreparerLevel level)
        {
            PreparerJob job = workshop.StartPreparer(level);
            if (job == null) return;
            app.RunBusy("Preparador " + PreparerTuner.Label(level) + " acertando", job.Step,
                () => job.Done ? "Pronto" : "Acertando " + job.Stage, () => job.Progress, () => ShowResult(app, workshop, job));
        }

        /// <summary>"Até R$ 4.300" na carreira; "grátis no modo livre (na carreira, até R$ 4.300)" no modo livre.</summary>
        private static string PriceText(PreparerQuote quote)
        {
            string career = EconomyRules.Money(quote.careerPrice);
            return quote.price > 0 ? "Até " + career : "Grátis no modo livre (na carreira, até " + career + ")";
        }

        private static void ShowResult(GameApp app, TuningManager workshop, PreparerJob job)
        {
            PreparerQuote quote = job.quote;
            BuildComparison c = job.Comparison;

            var text = new System.Text.StringBuilder();
            text.Append("Acerto para ").Append(workshop.ReferenceTrack != null ? workshop.ReferenceTrack.displayName : "a pista")
                .Append(" (").Append(workshop.ReferenceDistance.ToLabel()).Append("), preparador ").Append(PreparerTuner.Label(job.Level))
                .Append(":\n");
            foreach (string line in job.Changes) text.Append("· ").Append(line).Append('\n');

            text.Append("\nDe ").Append(Mathf.RoundToInt(c.before.dyno.peakPowerCv)).Append(" para ")
                .Append(Mathf.RoundToInt(c.after.dyno.peakPowerCv)).Append(" cv");
            if (c.before.predictedRun.finished && c.after.predictedRun.finished)
                text.Append(" · de ").Append(Seconds(c.before.predictedRun.elapsedTime)).Append(" para ")
                    .Append(Seconds(c.after.predictedRun.elapsedTime)).Append(" s");
            text.Append(".\n");

            text.Append("Chance de quebrar o motor ou o câmbio por puxada: ").Append(Percent(job.TuneRisk))
                .Append(" (no máximo ").Append(Percent(PreparerTuner.MaxRisk)).Append(")");
            float total = c.after.breakdown.totalRisk;
            if (total > job.TuneRisk + 0.0005f) text.Append("; com o combustível e o desgaste, ").Append(Percent(total));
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

        private static string Whole(float fraction)
        {
            return Mathf.RoundToInt(fraction * 100f) + "%";
        }

        private static string Percent(float risk)
        {
            float pct = risk * 100f;
            return (pct < 10f ? pct.ToString("0.0", CultureInfo.InvariantCulture) : pct.ToString("0", CultureInfo.InvariantCulture))
                .Replace('.', ',') + "%";
        }

        private static string Seconds(float value)
        {
            return value.ToString("0.000", CultureInfo.InvariantCulture).Replace('.', ',');
        }
    }
}
