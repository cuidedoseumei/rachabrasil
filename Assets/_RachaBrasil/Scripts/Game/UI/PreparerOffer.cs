using System.Globalization;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Tuning;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// O acerto do preparador na oficina (tela da injeção e aba Acerto): o texto do botão, o estado do
    /// mapa, a escolha com garantia (até 1% de quebra por puxada) ou sem garantia (até 5%) e o
    /// orçamento antes de pagar.
    /// </summary>
    public static class PreparerOffer
    {
        /// <summary>Texto do botão: com o preço, ou dizendo que o mapa já está feito.</summary>
        /// <summary>
        /// Texto do botão. O preço muda com a opção (com ou sem garantia), então ele só aparece na
        /// escolha; com o mapa feito, o botão diz qual opção está no carro e deixa trocar pela outra.
        /// </summary>
        public static string ButtonLabel(TuningManager workshop)
        {
            if (workshop.HasCurrentPreparerMap)
                return "PREPARADOR " + PreparerTuner.Label(workshop.CurrentPreparerWarranty).ToUpperInvariant();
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

        /// <summary>Uma frase sobre de quem é o mapa ("Mapa padrão.", "Mapa do preparador com garantia."...).</summary>
        public static string MapState(TuningManager workshop)
        {
            if (workshop.HasCurrentPreparerMap)
                return "Mapa do preparador " + PreparerTuner.Label(workshop.CurrentPreparerWarranty) + ".";
            if (workshop.HasOutdatedPreparerMap) return "Mapa do preparador feito para outro acerto do carro: refaça.";
            return workshop.Ecu.IsDefault ? "Mapa padrão." : "Mapa próprio.";
        }

        /// <summary>Selo curto do estado do mapa (cabeçalho da tela da injeção).</summary>
        public static string MapBadge(TuningManager workshop, out Color color)
        {
            if (workshop.HasCurrentPreparerMap)
            {
                bool noWarranty = workshop.CurrentPreparerWarranty == PreparerWarranty.SemGarantia;
                color = noWarranty ? UiTheme.Yellow : UiTheme.Green;
                return noWarranty ? "PREPARADOR SEM GARANTIA" : "PREPARADOR COM GARANTIA";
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
        /// Chama o preparador: primeiro o jogador escolhe com garantia (até 1% de quebra por puxada) ou
        /// sem garantia (até 5%); ele acerta uma cópia do carro (com a tela de espera), depois mostra o
        /// que mudou, o ganho, o risco e o preço; se o jogador aceitar, paga e o acerto vai para o carro.
        /// </summary>
        public static void Open(GameApp app, TuningManager workshop)
        {
            PreparerQuote with = workshop.GetPreparerQuote(PreparerWarranty.ComGarantia);
            PreparerQuote without = workshop.GetPreparerQuote(PreparerWarranty.SemGarantia);
            if (with == null || without == null) return;
            bool hasWith = workshop.HasCurrentPreparerMapFor(PreparerWarranty.ComGarantia);
            bool hasWithout = workshop.HasCurrentPreparerMapFor(PreparerWarranty.SemGarantia);

            var text = new System.Text.StringBuilder();
            text.Append("Ele acerta o carro inteiro para ")
                .Append(workshop.ReferenceTrack != null ? workshop.ReferenceTrack.displayName : "a pista")
                .Append(" (").Append(workshop.ReferenceDistance.ToLabel()).Append("). Escolha até onde ele pode ir:\n\n");
            text.Append("COM GARANTIA: no máximo ").Append(Percent(PreparerTuner.WarrantyMaxRisk))
                .Append(" de chance de quebrar o motor ou o câmbio por puxada. ").Append(PriceText(with))
                .Append(hasWith ? " (já está no carro)" : "").Append(".\n");
            text.Append("SEM GARANTIA: ele puxa mais o carro, até ").Append(Percent(PreparerTuner.NoWarrantyMaxRisk))
                .Append(" de chance de quebra por puxada. ").Append(PriceText(without))
                .Append(hasWithout ? " (já está no carro)" : "").Append(".\n\n");
            text.Append("O preço sai da potência que o carro ficar. O risco próprio do combustível e o desgaste das peças não entram na conta.");

            var labels = new System.Collections.Generic.List<string> { "CANCELAR" };
            var kinds = new System.Collections.Generic.List<ButtonKind> { ButtonKind.Normal };
            var actions = new System.Collections.Generic.List<System.Action> { null };
            if (!hasWith)
            {
                labels.Add("COM GARANTIA");
                kinds.Add(ButtonKind.Primary);
                actions.Add(() => Start(app, workshop, PreparerWarranty.ComGarantia));
            }

            if (!hasWithout)
            {
                labels.Add("SEM GARANTIA");
                kinds.Add(ButtonKind.Danger);
                actions.Add(() => Start(app, workshop, PreparerWarranty.SemGarantia));
            }

            app.Choose("Acerto do preparador", text.ToString(), labels.ToArray(), kinds.ToArray(), actions.ToArray());
        }

        private static void Start(GameApp app, TuningManager workshop, PreparerWarranty warranty)
        {
            PreparerJob job = workshop.StartPreparer(warranty);
            if (job == null) return;
            app.RunBusy("Preparador acertando " + PreparerTuner.Label(warranty), job.Step,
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
                .Append(" (").Append(workshop.ReferenceDistance.ToLabel()).Append("), ").Append(PreparerTuner.Label(job.Warranty))
                .Append(":\n");
            foreach (string line in job.Changes) text.Append("· ").Append(line).Append('\n');

            text.Append("\nDe ").Append(Mathf.RoundToInt(c.before.dyno.peakPowerCv)).Append(" para ")
                .Append(Mathf.RoundToInt(c.after.dyno.peakPowerCv)).Append(" cv");
            if (c.before.predictedRun.finished && c.after.predictedRun.finished)
                text.Append(" · de ").Append(Seconds(c.before.predictedRun.elapsedTime)).Append(" para ")
                    .Append(Seconds(c.after.predictedRun.elapsedTime)).Append(" s");
            text.Append(".\n");

            text.Append("Chance de quebrar o motor ou o câmbio por puxada: ").Append(Percent(job.TuneRisk))
                .Append(" (").Append(PreparerTuner.Label(job.Warranty)).Append(", no máximo ")
                .Append(Percent(PreparerTuner.MaxRiskFor(job.Warranty))).Append(")");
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
