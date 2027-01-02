using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Escolher o carro do multiplayer: a garagem da carreira em uso, com cada carro preparado como está. Sem
    /// carreira (ou com a garagem vazia) valem os carros do modo livre. Um toque escolhe e segue.
    /// </summary>
    public sealed class CarPickScreen : GameScreen
    {
        /// <summary>Verdadeiro ao abrir o multiplayer pelo menu: depois da escolha vai para ele, não para trás.</summary>
        private readonly bool opening;
        private float scroll;

        public CarPickScreen(bool opening)
        {
            this.opening = opening;
        }

        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.Multiplayer; }
        }

        public override string BackdropShot
        {
            get { return "multiplayer"; }
        }

        /// <summary>A primeira tela do multiplayer: a escolha do carro, ou direto nele se só há um carro.</summary>
        public static GameScreen ForOpening(GameApp app)
        {
            return app.OnlineUsesCareer && app.Profile.garage.Count == 1 ? (GameScreen)new MultiplayerScreen() : new CarPickScreen(true);
        }

        public override void Draw()
        {
            App.Header("ESCOLHA O CARRO");
            Rect area = ContentArea;
            bool career = App.OnlineUsesCareer;
            List<CarBuild> garage = career ? Profile.garage : null;
            List<CarData> models = career ? null : Database.AvailableCars;
            int count = career ? garage.Count : models.Count;
            CarBuild current = App.OnlineCar;

            const float gap = 10f;
            const float height = 168f;
            float width = area.width - 12f;
            int columns = Mathf.Max(2, Mathf.FloorToInt((width + gap) / 270f));
            float cardWidth = (width - gap * (columns - 1)) / columns;
            int rows = (count + columns - 1) / columns;
            Ui.BeginScroll(area, ref scroll, rows * (height + gap));
            for (int i = 0; i < count; i++)
            {
                float y = i / columns * (height + gap);
                // Carro fora da vista não é desenhado: a arte de cada um custa na primeira vez.
                if (y + height < scroll || y > scroll + area.height) continue;
                var rect = new Rect(i % columns * (cardWidth + gap), y, cardWidth, height);
                CarBuild build = career ? garage[i] : null;
                CarData car = career ? build.car : models[i];
                bool selected = career ? build == current : car == current.car;
                bool broken = career && build.HasBrokenPart;

                Ui.Panel(rect);
                if (selected || Ui.Hover(rect)) Ui.Outline(rect, selected ? UiTheme.Yellow : UiTheme.Blue);
                var picture = new Rect(rect.x + 14f, rect.y + 12f, rect.width - 28f, rect.height - 54f);
                if (career) UiWidgets.DrawCar(Ui, picture, build);
                else UiWidgets.DrawCar(Ui, picture, car);
                Ui.LabelLine(new Rect(rect.x + 10f, rect.yMax - 36f, rect.width - 20f, 28f), car.NameWithYear + (broken ? " · QUEBRADO" : ""), broken ? 14 : 16,
                    broken ? UiTheme.Red : UiTheme.Text, TextAnchor.MiddleCenter);
                if (!Ui.Clicked(rect)) continue;
                if (broken) App.Toast("Este carro está quebrado. Conserte na oficina da carreira.", UiTheme.Red);
                else Pick(car, build);
            }

            Ui.EndScroll();
        }

        public override void OnConfirm()
        {
            if (opening) App.Replace(new MultiplayerScreen());
            else App.Back();
        }

        private void Pick(CarData car, CarBuild build)
        {
            App.SetOnlineCar(car, build);
            App.Sound.Play(RachaBrasil.Audio.Sfx.UiConfirm);
            OnConfirm();
        }
    }
}
