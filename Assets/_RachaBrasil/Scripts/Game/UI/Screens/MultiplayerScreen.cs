using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// A tela do multiplayer, com o mínimo: o carro escolhido, criar sala e entrar com código (ver
    /// <see cref="LiveRoomScreen"/>). Desafios e ranking ficam numa tela à parte
    /// (<see cref="ChallengesScreen"/>), que só faz as contas dela quando é aberta.
    /// </summary>
    public sealed class MultiplayerScreen : GameScreen
    {
        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.Multiplayer; }
        }

        public override string BackdropShot
        {
            get { return "multiplayer"; }
        }

        public override void Draw()
        {
            App.Header("MULTIPLAYER");
            Rect area = ContentArea;
            CarBuild car = App.OnlineCar;
            const float gap = 16f;
            float side = Mathf.Min(400f, area.width * 0.42f);

            // ---- o carro
            var card = new Rect(area.x, area.y, area.width - side - gap, Mathf.Min(area.height, 400f));
            Ui.Panel(card);
            UiWidgets.DrawCar(Ui, new Rect(card.x + 24f, card.y + 16f, card.width - 48f, card.height - 128f), car);
            Ui.LabelLine(new Rect(card.x + 16f, card.yMax - 106f, card.width - 32f, 32f), car.car.NameWithYear, 20, UiTheme.Text,
                TextAnchor.MiddleCenter);
            if (Ui.Button(new Rect(card.x + 16f, card.yMax - 66f, card.width - 32f, 50f), "TROCAR CARRO", ButtonKind.Normal, true, 17, UiIcon.Swap))
                App.Push(new CarPickScreen(false));

            // ---- o que fazer
            float x = card.xMax + gap;
            float y = area.y;
            string unavailable = App.LiveConnector.UnavailableReason;
            if (Ui.Button(new Rect(x, y, side, 84f), "CRIAR SALA", ButtonKind.Primary, unavailable == null, 22, UiIcon.Flag))
                App.Push(new LiveRoomScreen(null));
            y += 84f + gap;
            if (Ui.Button(new Rect(x, y, side, 84f), "ENTRAR COM CÓDIGO", ButtonKind.Normal, unavailable == null, 20, UiIcon.People))
                App.Push(new JoinRoomScreen());
            y += 84f + gap;
            if (Ui.Button(new Rect(x, y, side, 54f), "DESAFIOS E RANKING", ButtonKind.Quiet, true, 16, UiIcon.Trophy))
                App.Push(new ChallengesScreen());
            y += 54f + gap;
            if (unavailable != null) Ui.Paragraph(x, ref y, side, unavailable, 15, UiTheme.Orange);
        }
    }
}
