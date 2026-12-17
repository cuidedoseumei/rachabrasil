using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Os eventos especiais da carreira, lado a lado: o Apocalipse (mata-mata de 16) e a Meia Milha
    /// (velocidade em 804 m, por tração). Mostra a inscrição, os prêmios e por que o carro pode (ou
    /// não) entrar. Ficam fora dos degraus: valem dinheiro, não liberam nada.
    /// </summary>
    public sealed class SpecialEventsScreen : GameScreen
    {
        public override void Draw()
        {
            int tier = Career.CurrentTier;
            App.Header("EVENTOS ESPECIAIS", "Fora dos degraus: valem dinheiro · rivais e prêmios do degrau " + tier + " — " +
                                            CareerEvents.TierName(tier), true);
            Rect area = ContentArea;
            float half = (area.width - 16f) * 0.5f;
            DrawApocalipse(new Rect(area.x, area.y, half, area.height), tier);
            DrawHalfMile(new Rect(area.x + half + 16f, area.y, half, area.height), tier);
        }

        private void DrawApocalipse(Rect rect, int tier)
        {
            TrackData track = Database.GetTrack(SpecialEvents.ApocalipseTrackId);
            Rect inner = Ui.Panel(rect, Tournament.Name.ToUpper());
            if (track == null) return;
            float y = inner.y;
            float w = inner.width;
            int fee = SpecialEvents.ApocalipseEntryFee(track, tier);

            Ui.Label(new Rect(inner.x, y, w, 20f), UiWidgets.TrackLine(track), 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 28f;
            Ui.Paragraph(inner.x, ref y, w, "Mata-mata de 16 pilotos em " + SpecialEvents.ApocalipseDistance.ToLabel() +
                                            " de pista tratada, com todo tipo de tração.", 16, UiTheme.Text, true);
            Ui.Paragraph(inner.x, ref y, w,
                "Uma tomada de tempo monta a chave (1º × 16º) e quem perde uma bateria está fora: são até cinco puxadas.", 14,
                UiTheme.TextDim);
            Ui.Paragraph(inner.x, ref y, w,
                "Do começo ao fim não há conserto nem troca de peças, só acerto. O carro é o seu: o desgaste fica nele, e " +
                "carro quebrado perde por W.O.", 14, UiTheme.Yellow);
            y += 6f;

            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Rivais", SpecialEvents.PrepForTier(tier).ToLabel(), UiTheme.Text, 14);
            y += 22f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Inscrição", Money(fee), UiTheme.Text, 14);
            y += 22f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Campeão", Money(SpecialEvents.ApocalipsePrizeFor(track, tier, 1)), UiTheme.Green, 14);
            y += 22f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Vice", Money(SpecialEvents.ApocalipsePrizeFor(track, tier, 2)), UiTheme.Green, 14);
            y += 22f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Semifinalista", Money(SpecialEvents.ApocalipsePrizeFor(track, tier, 3)), UiTheme.Green, 14);
            y += 22f;
            Wins(inner, ref y, SpecialEvents.ApocalipseId, "Títulos");

            string reason;
            bool canEnter = Career.CanEnterSpecial(track, SpecialEvents.ApocalipseDistance, fee, out reason);
            if (EnterButton(rect, inner, canEnter, reason, fee)) EnterApocalipse(track, tier, fee);
        }

        private void DrawHalfMile(Rect rect, int tier)
        {
            TrackData track = Database.GetTrack(SpecialEvents.HalfMileTrackId);
            Rect inner = Ui.Panel(rect, HalfMileEvent.Name.ToUpper());
            if (track == null) return;
            float y = inner.y;
            float w = inner.width;
            int fee = SpecialEvents.HalfMileEntryFee(track, tier);
            CarBuild build = Profile.ActiveCar;

            Ui.Label(new Rect(inner.x, y, w, 20f), UiWidgets.TrackLine(track), 12, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            y += 28f;
            Ui.Paragraph(inner.x, ref y, w, "804 metros de pista de pouso: vale a maior velocidade na chegada.", 16, UiTheme.Text, true);
            Ui.Paragraph(inner.x, ref y, w,
                "Sem mata-mata: são " + HalfMileEvent.Passes + " passadas sozinho e conta a melhor. Entre as passadas a oficina fica aberta.", 14,
                UiTheme.TextDim);
            Ui.Paragraph(inner.x, ref y, w,
                "Os carros são divididos por tração (dianteira, traseira e 4x4). Tem prêmio para os três primeiros de cada " +
                "categoria e para os três primeiros da geral, e um soma com o outro.", 14, UiTheme.Yellow);
            y += 6f;

            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Rivais", SpecialEvents.PrepForTier(tier).ToLabel(), UiTheme.Text, 14);
            y += 22f;
            if (build != null)
            {
                UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Sua categoria", HalfMileEvent.CategoryLabel(build.car.Drivetrain), UiTheme.Blue, 14);
                y += 22f;
            }

            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Inscrição", Money(fee), UiTheme.Text, 14);
            y += 22f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Categoria (1º · 2º · 3º)", Prizes(track, tier, true), UiTheme.Green, 14);
            y += 22f;
            UiWidgets.Stat(Ui, new Rect(inner.x, y, w, 22f), "Geral (1º · 2º · 3º)", Prizes(track, tier, false), UiTheme.Green, 14);
            y += 22f;
            Wins(inner, ref y, SpecialEvents.HalfMileId, "Vitórias na geral");

            string reason = SpecialEvents.HalfMileTrackBlock(track);
            bool canEnter = reason == null && Career.CanEnterSpecial(track, HalfMileEvent.Distance, fee, out reason);
            if (EnterButton(rect, inner, canEnter, reason, fee)) EnterHalfMile(track, tier, fee);
        }

        private void Wins(Rect inner, ref float y, string eventId, string label)
        {
            int wins = Profile.GetWins(eventId);
            UiWidgets.Stat(Ui, new Rect(inner.x, y, inner.width, 22f), label, wins > 0 ? wins + "x" : "nenhum ainda",
                wins > 0 ? UiTheme.Yellow : UiTheme.TextFaint, 14);
            y += 22f;
        }

        private string Prizes(TrackData track, int tier, bool category)
        {
            string text = "";
            for (int position = 1; position <= 3; position++)
            {
                int prize = category
                    ? SpecialEvents.HalfMileCategoryPrizeFor(track, tier, position)
                    : SpecialEvents.HalfMileOverallPrizeFor(track, tier, position);
                text += (position > 1 ? " · " : "") + Money(prize);
            }

            return text;
        }

        private bool EnterButton(Rect rect, Rect inner, bool canEnter, string reason, int fee)
        {
            var button = new Rect(inner.x, rect.yMax - 66f, inner.width, 54f);
            if (!canEnter && reason != null)
            {
                float height = Ui.TextHeight(reason, 13, inner.width, false);
                Ui.Label(new Rect(inner.x, button.y - height - 8f, inner.width, height), reason, 13, UiTheme.Orange, TextAnchor.UpperLeft, false);
            }

            return Ui.Button(button, canEnter ? "INSCREVER  ·  " + Money(fee) : "NÃO PODE ENTRAR", ButtonKind.Primary, canEnter, 18,
                icon: UiIcon.Trophy);
        }

        private void EnterApocalipse(TrackData track, int tier, int fee)
        {
            Career.EnterSpecial(SpecialEvents.ApocalipseId, fee);
            App.SaveNow(); // inscrição paga: fechar o jogo no meio não devolve o dinheiro
            CarPrep prep = SpecialEvents.PrepForTier(tier);
            Tournament tournament = TournamentField.Create(Database, Profile.ActiveCar, Profile.playerName, track,
                SpecialEvents.ApocalipseDistance, prep, SpecialEvents.SkillForTier(tier), App.NextSeed());
            App.Push(new TournamentScreen(tournament, prep.ToLabel(), tier));
        }

        private void EnterHalfMile(TrackData track, int tier, int fee)
        {
            Career.EnterSpecial(SpecialEvents.HalfMileId, fee);
            App.SaveNow();
            CarPrep prep = SpecialEvents.PrepForTier(tier);
            HalfMileEvent halfMile = SpecialEvents.CreateHalfMile(Database, Profile.ActiveCar, Profile.playerName, track, prep,
                SpecialEvents.SkillForTier(tier), App.NextSeed());
            App.Push(new HalfMileScreen(halfMile, prep.ToLabel(), tier));
        }
    }
}
