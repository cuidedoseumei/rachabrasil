using System.Collections.Generic;
using System.Globalization;
using System.Text;
using RachaBrasil.Data;

namespace RachaBrasil.Race
{
    /// <summary>Uma linha da papeleta: o nome da marca e o valor de cada pista.</summary>
    public struct TimeSlipRow
    {
        public string label;
        public string left;
        public string right;
        /// <summary>Linha de destaque (reação, tempo e velocidade finais).</summary>
        public bool strong;

        public TimeSlipRow(string label, string left, string right, bool strong = false)
        {
            this.label = label;
            this.left = left;
            this.right = right;
            this.strong = strong;
        }
    }

    /// <summary>
    /// A papeleta da puxada: o cartão de tempos que a torre de cronometragem imprime no fim de cada
    /// corrida. Tem a reação, os 60 pés, as parciais de 100 m, 201 m (com velocidade) e 300 m, o tempo
    /// e a velocidade finais das duas pistas, e quem venceu.
    ///
    /// Só dados e texto, sem Unity: a tela (<c>TimeSlipScreen</c>) desenha em cima disto.
    /// O jogador é sempre a pista 1 (esquerda).
    /// </summary>
    public sealed class TimeSlip
    {
        public const string Missing = "—";

        public string trackName;
        public string distanceLabel;
        public string categoryLabel;
        /// <summary>Data e hora da puxada, já em texto (quem chama decide o formato).</summary>
        public string dateText;
        /// <summary>Número da puxada na sessão ("Nº 0007").</summary>
        public int number;

        public string leftDriver;
        public string leftCar;
        public string rightDriver;
        public string rightCar;
        /// <summary>Puxada solo: a pista 2 fica vazia.</summary>
        public bool solo;

        public readonly List<TimeSlipRow> rows = new List<TimeSlipRow>();

        /// <summary>Pista vencedora (0 ou 1). -1 = sem vencedor.</summary>
        public int winnerLane = -1;
        /// <summary>"VENCEDOR: PISTA 1 por 0,152 s", "PUXADA VÁLIDA"...</summary>
        public string verdict;
        /// <summary>O que tirou cada pista da disputa. Nulo quando não houve falta.</summary>
        public string leftFoul;
        public string rightFoul;

        public static TimeSlip Build(RaceSetup setup, RaceResult result, string dateText, int number)
        {
            LaneResult mine = result.Player;
            LaneResult theirs = result.Opponent;
            // As parciais vão até onde a pista vai: 201 m; 201 e 402 m; ou 201, 402 e 804 m.
            bool pastEighth = setup.distance != RaceDistance.M201;
            bool pastQuarter = setup.distance == RaceDistance.M804;

            var slip = new TimeSlip
            {
                trackName = setup.track != null ? setup.track.displayName : "",
                distanceLabel = setup.distance.ToLabel(),
                categoryLabel = setup.classLabel ??
                                (setup.track != null ? CategoryRules.ResolveCategory(setup.track, setup.category).ToLabel() : ""),
                dateText = dateText,
                number = number,
                leftDriver = mine.driverName,
                leftCar = mine.carName,
                rightDriver = theirs != null ? theirs.driverName : null,
                rightCar = theirs != null ? theirs.carName : null,
                solo = theirs == null,
                winnerLane = result.winnerLane
            };

            slip.Add("Reação", Reaction(mine), theirs != null ? Reaction(theirs) : null, true);
            slip.Add("Saída", Time(mine, mine.DisplayRolloutTime), theirs != null ? Time(theirs, theirs.DisplayRolloutTime) : null);
            slip.Add("60 pés", Time(mine, mine.time60ft), theirs != null ? Time(theirs, theirs.time60ft) : null);
            slip.Add("100 m", Time(mine, mine.time100), theirs != null ? Time(theirs, theirs.time100) : null);
            if (pastEighth)
            {
                slip.Add("201 m", Time(mine, mine.time201), theirs != null ? Time(theirs, theirs.time201) : null);
                slip.Add("km/h", Speed(mine, mine.time201, mine.speed201Kmh), theirs != null ? Speed(theirs, theirs.time201, theirs.speed201Kmh) : null);
            }

            if (pastQuarter)
            {
                slip.Add("402 m", Time(mine, mine.time402), theirs != null ? Time(theirs, theirs.time402) : null);
                slip.Add("km/h", Speed(mine, mine.time402, mine.speed402Kmh), theirs != null ? Speed(theirs, theirs.time402, theirs.speed402Kmh) : null);
            }

            slip.Add(setup.distance.ToLabel(), Final(mine), theirs != null ? Final(theirs) : null, true);
            slip.Add("km/h", mine.finished ? Number(mine.trapSpeedKmh, 2) : Missing,
                theirs != null ? (theirs.finished ? Number(theirs.trapSpeedKmh, 2) : Missing) : null, true);
            // Reação + saída + tempo de pista: é a conta que decide a corrida e dá a diferença do veredito.
            slip.Add("Total", Total(mine), theirs != null ? Total(theirs) : null, true);

            slip.leftFoul = Foul(mine);
            slip.rightFoul = theirs != null ? Foul(theirs) : null;
            slip.verdict = Verdict(result, slip);
            return slip;
        }

        private void Add(string label, string left, string right, bool strong = false)
        {
            rows.Add(new TimeSlipRow(label, left, right, strong));
        }

        private static string Reaction(LaneResult lane)
        {
            return lane.launched ? Number(lane.reactionTime, 3) : Missing;
        }

        /// <summary>Uma parcial só vale para quem largou e passou por ela.</summary>
        private static string Time(LaneResult lane, float seconds)
        {
            return lane.launched && seconds >= 0f ? Number(seconds, 3) : Missing;
        }

        private static string Speed(LaneResult lane, float seconds, float kmh)
        {
            return lane.launched && seconds >= 0f ? Number(kmh, 2) : Missing;
        }

        private static string Final(LaneResult lane)
        {
            return lane.finished && lane.elapsedTime >= 0f ? Number(lane.elapsedTime, 3) : Missing;
        }

        private static string Total(LaneResult lane)
        {
            return lane.finished && lane.totalTime >= 0f ? Number(lane.totalTime, 3) : Missing;
        }

        private static string Foul(LaneResult lane)
        {
            return lane.foul == LaneFoul.None ? null : DragRaceSession.DescribeFoul(lane.foul);
        }

        private static string Verdict(RaceResult result, TimeSlip slip)
        {
            if (slip.solo)
                return result.Player.finished && result.Player.foul == LaneFoul.None ? "PUXADA VÁLIDA" : "PUXADA INVALIDADA";
            if (result.winnerLane < 0) return "SEM VENCEDOR";

            string text = "VENCEDOR: PISTA " + (result.winnerLane + 1);
            if (result.marginSec > 0f) text += " por " + Number(result.marginSec, 3) + " s";
            return text;
        }

        /// <summary>Número com vírgula decimal, como na papeleta impressa daqui.</summary>
        public static string Number(float value, int decimals)
        {
            return value.ToString("F" + decimals, CultureInfo.InvariantCulture).Replace('.', ',');
        }

        /// <summary>A papeleta em texto de largura fixa (para testes, registro e conferência fora do jogo).</summary>
        public string ToText()
        {
            const int labelWidth = 9;
            const int column = 11;
            var text = new StringBuilder();
            text.AppendLine("RACHA BRASIL - PAPELETA Nº " + number.ToString("D4", CultureInfo.InvariantCulture));
            text.AppendLine(trackName + " - " + distanceLabel);
            if (!string.IsNullOrEmpty(categoryLabel)) text.AppendLine(categoryLabel);
            if (!string.IsNullOrEmpty(dateText)) text.AppendLine(dateText);
            text.AppendLine(new string('-', labelWidth + column * 2));
            text.AppendLine("".PadRight(labelWidth) + "PISTA 1".PadLeft(column) + (solo ? "" : "PISTA 2".PadLeft(column)));
            text.AppendLine("Piloto: " + leftDriver + (solo ? "" : " x " + rightDriver));
            text.AppendLine("Carro:  " + leftCar + (solo ? "" : " x " + rightCar));
            text.AppendLine(new string('-', labelWidth + column * 2));
            for (int i = 0; i < rows.Count; i++)
                text.AppendLine(rows[i].label.PadRight(labelWidth) + rows[i].left.PadLeft(column) +
                                (solo ? "" : rows[i].right.PadLeft(column)));
            text.AppendLine(new string('-', labelWidth + column * 2));
            if (leftFoul != null) text.AppendLine("Pista 1: " + leftFoul);
            if (rightFoul != null) text.AppendLine("Pista 2: " + rightFoul);
            text.Append(verdict);
            return text.ToString();
        }
    }
}
