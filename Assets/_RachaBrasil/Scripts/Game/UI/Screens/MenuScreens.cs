using RachaBrasil.Audio;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Save;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Menu principal: Carreira, Corrida Rápida, Dinamômetro, Multiplayer e Opções.</summary>
    public sealed class MainMenuScreen : GameScreen
    {
        private CarData showcase;
        private Color showcasePaint;

        public override void OnShow()
        {
            CarBuild active = Profile != null ? Profile.ActiveCar : null;
            CarBuild build = active ?? App.GetSandboxCar(App.Data.quickRace.carId);
            showcase = build.car;
            showcasePaint = build.PaintColor;
        }

        public override void OnBack()
        {
            // No menu principal o "voltar" não faz nada (não fecha o jogo sem querer).
        }

        public override void Draw()
        {
            Rect safe = Ui.Safe;
            float left = safe.x + Mathf.Max(28f, (safe.width - 1280f) * 0.5f + 28f);
            float columnWidth = Mathf.Min(430f, safe.width * 0.42f);

            Ui.Box(new Rect(0f, 0f, Ui.Width, 150f), UiTheme.PanelDark);
            Ui.Box(new Rect(0f, 150f, Ui.Width, 4f), UiTheme.Yellow);
            Ui.Label(new Rect(left, 22f, 760f, 76f), "RACHA BRASIL", 62, UiTheme.Yellow);
            Ui.Label(new Rect(left + 4f, 98f, 760f, 30f), "ARRANCADA · 201 m e 402 m · DO CARRO DE RUA AO BÓLIDO", 16, UiTheme.TextDim);

            float y = 176f;
            const float height = 68f;
            const float gap = 10f;

            string careerLine = Profile == null
                ? "Comece com " + Money(EconomyRules.StartingMoney) + " e um nacional velho"
                : Money(Profile.money) + " · Degrau " + Career.CurrentTier + " — " + CareerEvents.TierName(Career.CurrentTier);
            if (MenuButton(new Rect(left, y, columnWidth, height), Profile == null ? "CARREIRA" : "CONTINUAR CARREIRA", careerLine, ButtonKind.Primary))
            {
                if (Profile == null) App.Push(new NewCareerScreen());
                else App.Push(new CareerHubScreen());
            }

            y += height + gap;
            if (MenuButton(new Rect(left, y, columnWidth, height), "CORRIDA RÁPIDA", "Qualquer carro, qualquer pista, sem gastar nada", ButtonKind.Normal))
                App.Push(new QuickRaceScreen());

            y += height + gap;
            if (MenuButton(new Rect(left, y, columnWidth, height), "DINAMÔMETRO", "Monte o carro livremente e meça cv e kgfm", ButtonKind.Normal))
            {
                CarBuild build = App.GetSandboxCar(App.Data.quickRace.carId);
                App.Push(new WorkshopScreen(build, null, "OFICINA LIVRE"));
                App.Push(new DynoScreen(build, Database.GetTrack(App.Data.quickRace.trackId), "Modo livre"));
            }

            y += height + gap;
            if (MenuButton(new Rect(left, y, columnWidth, height), "MULTIPLAYER", "Desafios contra fantasmas · tempo real em breve", ButtonKind.Normal))
                App.Push(new MultiplayerScreen());

            y += height + gap;
            if (MenuButton(new Rect(left, y, columnWidth, height), "OPÇÕES", "Câmbio automático, botões de toque, som, save", ButtonKind.Normal))
                App.Push(new SettingsScreen());

            // ---- vitrine à direita
            float showX = left + columnWidth + 40f;
            float showWidth = Mathf.Min(safe.xMax - 28f, left + 1224f) - showX;
            if (showWidth > 260f && showcase != null)
            {
                var panel = new Rect(showX, 176f, showWidth, 380f);
                Ui.Panel(panel);
                Ui.Box(new Rect(panel.x, panel.yMax - 96f, panel.width, 96f), UiTheme.PanelDark);
                Ui.Box(new Rect(panel.x, panel.yMax - 100f, panel.width, 4f), new Color(1f, 1f, 1f, 0.12f));
                UiWidgets.DrawCar(Ui, new Rect(panel.x + 30f, panel.y + 40f, panel.width - 60f, panel.height - 150f), showcase, false, showcasePaint);
                Ui.Label(new Rect(panel.x + 20f, panel.yMax - 90f, panel.width - 40f, 34f), showcase.NameWithYear, 24, UiTheme.Text);
                Ui.Label(new Rect(panel.x + 20f, panel.yMax - 56f, panel.width - 40f, 22f), UiWidgets.FactoryLine(showcase), 14,
                    UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                Ui.Label(new Rect(panel.x + 20f, panel.yMax - 34f, panel.width - 40f, 22f),
                    Profile != null && Profile.ActiveCar != null ? "Seu carro na carreira" : "Carro do modo livre", 13,
                    UiTheme.Yellow, TextAnchor.MiddleLeft, false);

                if (Profile != null)
                {
                    Ui.Label(new Rect(panel.x, panel.yMax + 12f, panel.width, 22f),
                        Profile.playerName + " · " + Profile.stats.wins + " vitórias em " + Profile.stats.races + " corridas", 14,
                        UiTheme.TextDim, TextAnchor.MiddleRight, false);
                }
            }

            // ---- avisos do save e saída
            float noteY = Ui.Height - 46f;
            if (App.LoadWarnings.Count > 0)
                Ui.Label(new Rect(left, noteY - 26f, safe.width - 56f, 22f), "Aviso: " + App.LoadWarnings[0], 13, UiTheme.Orange,
                    TextAnchor.MiddleLeft, false);

            Ui.Label(new Rect(left, noteY, 600f, 22f), "Etapa 3 · protótipo com arte provisória · " + BuildLabel(), 12, UiTheme.TextFaint,
                TextAnchor.MiddleLeft, false);

            if (!Application.isMobilePlatform && Application.platform != RuntimePlatform.WebGLPlayer)
            {
                if (Ui.Button(new Rect(left + columnWidth - 110f, y + height + 14f, 110f, 36f), "SAIR", ButtonKind.Quiet, true, 14))
                    App.Confirm("Sair do jogo", "O progresso já está salvo. Fechar o Racha Brasil?", "SAIR", QuitGame, ButtonKind.Danger);
            }
        }

        /// <summary>Plataforma e carimbo do build ("Android teste-2026.12.16-0ce3fc4"), para conferir qual versão está em teste.</summary>
        private static string BuildLabel()
        {
            string platform;
            switch (Application.platform)
            {
                case RuntimePlatform.Android: platform = "Android"; break;
                case RuntimePlatform.IPhonePlayer: platform = "iOS"; break;
                case RuntimePlatform.WebGLPlayer: platform = "Web"; break;
                case RuntimePlatform.WindowsPlayer: platform = "Windows"; break;
                case RuntimePlatform.OSXPlayer: platform = "Mac"; break;
                case RuntimePlatform.LinuxPlayer: platform = "Linux"; break;
                default: platform = "Editor"; break;
            }

            return platform + " " + Application.version;
        }

        private void QuitGame()
        {
            App.SaveNow();
            Application.Quit();
        }

        private bool MenuButton(Rect rect, string title, string subtitle, ButtonKind kind)
        {
            bool clicked = Ui.Button(rect, "", kind);
            bool primary = kind == ButtonKind.Primary;
            Ui.Label(new Rect(rect.x + 20f, rect.y + 8f, rect.width - 40f, 30f), title, 22, primary ? UiTheme.Dark : UiTheme.Text);
            Ui.Label(new Rect(rect.x + 20f, rect.y + 37f, rect.width - 40f, 20f), subtitle, 13,
                primary ? new Color(0.25f, 0.2f, 0.05f, 1f) : UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            return clicked;
        }
    }

    /// <summary>Começo da carreira: explica a proposta e deixa escolher o apelido do piloto.</summary>
    public sealed class NewCareerScreen : GameScreen
    {
        private static readonly string[] Nicknames =
        {
            "Piloto", "Zé da Turbina", "Tonho do AP", "Mari Pé de Chumbo", "Bia do Burnout",
            "Carlão Opaleiro", "Duda Dois Tempos", "Juca Bala"
        };

        private int nickname;

        public override void Draw()
        {
            App.Header("NOVA CARREIRA");
            Rect area = ContentArea;
            float width = Mathf.Min(area.width, 820f);
            var panel = new Rect(area.x + (area.width - width) * 0.5f, area.y + 10f, width, 500f);
            Rect inner = Ui.Panel(panel, "DO NACIONAL VELHO AO BÓLIDO");

            float y = inner.y;
            Ui.Paragraph(inner.x, ref y, inner.width,
                "Você começa com " + Money(EconomyRules.StartingMoney) + ". Dá para comprar um carro nacional antigo e pagar as " +
                "primeiras inscrições — e mais nada.", 17, UiTheme.Text);
            y += 6f;
            Ui.Paragraph(inner.x, ref y, inner.width,
                "Ganhe corridas para juntar dinheiro, prepare o carro na oficina e suba de degrau: de Rua até Lendas. " +
                "Cada degrau libera pistas, adversários e carros melhores.", 16, UiTheme.TextDim);
            y += 6f;
            Ui.Paragraph(inner.x, ref y, inner.width,
                "Aqui tudo gasta: cada puxada desgasta as peças, e peça errada quebra. Motor quebrado só volta a correr " +
                "depois do conserto. Nas pistas oficiais vale a categoria (DA, TA, DTR, TTR, DTS, TTS); na No Prep é livre " +
                "e ainda dá para apostar.", 16, UiTheme.TextDim);

            y += 18f;
            Ui.Label(new Rect(inner.x, y, 200f, 44f), "Apelido do piloto", 16, UiTheme.Text);
            int step = Ui.Stepper(new Rect(inner.x + 200f, y, Mathf.Min(420f, inner.width - 200f), 44f), Nicknames[nickname]);
            if (step != 0) nickname = (nickname + step + Nicknames.Length) % Nicknames.Length;

            if (Ui.Button(new Rect(inner.xMax - 300f, panel.yMax - 72f, 300f, 54f), "COMEÇAR A CARREIRA", ButtonKind.Primary))
                Begin();
        }

        public override void OnConfirm()
        {
            Begin();
        }

        private void Begin()
        {
            App.StartNewCareer(Nicknames[nickname]);
            App.Replace(new CareerHubScreen());
            App.Push(new DealershipScreen());
            App.Toast("Escolha o seu primeiro carro na concessionária.", UiTheme.Yellow, 4f);
        }
    }

    /// <summary>Opções do jogo.</summary>
    public sealed class SettingsScreen : GameScreen
    {
        private float scroll;

        public override void OnHide()
        {
            App.ApplySettings();
            App.MarkDirty();
        }

        public override void Draw()
        {
            App.Header("OPÇÕES");
            Rect area = ContentArea;
            float width = Mathf.Min(area.width, 860f);
            var view = new Rect(area.x + (area.width - width) * 0.5f, area.y, width, area.height);
            GameSettings settings = Settings;

            Ui.BeginScroll(view, ref scroll, 850f);
            float y = 0f;
            float w = view.width - 12f;

            Section(ref y, w, "PILOTAGEM");
            settings.autoShift = Ui.Toggle(new Rect(0f, y, w, 50f), "Câmbio automático", settings.autoShift);
            Note(ref y, w, "Ligado, o carro troca de marcha sozinho no ponto. Desligado, você troca quando a shift light acender.");
            settings.launchHint = Ui.Toggle(new Rect(0f, y, w, 50f), "Dica do giro de largada", settings.launchHint);
            Note(ref y, w, "Mostra no painel o giro em que o seu carro sai melhor com o pneu daquela puxada.");
            settings.proTree = Ui.Toggle(new Rect(0f, y, w, 50f), "Pinheirinho Pro (os três amarelos juntos)", settings.proTree);
            Note(ref y, w, "Vale nas pistas oficiais. Na No Prep a largada é sempre na lanterna.");

            Section(ref y, w, "SOM");
            Volume(y, w, "Volume dos efeitos", ref settings.sfxVolume);
            Note(ref y, w, "Motor, pneus, pinheirinho e os cliques dos menus.");
            Volume(y, w, "Volume do som ambiente", ref settings.ambienceVolume);
            Note(ref y, w, "O fundo da oficina nos menus e o da pista durante a corrida.");

            Section(ref y, w, "TELA E CONTROLES");
            settings.alwaysShowTouchButtons = Ui.Toggle(new Rect(0f, y, w, 50f), "Mostrar os botões de toque no computador",
                settings.alwaysShowTouchButtons);
            Note(ref y, w, "No celular eles aparecem sempre. No computador, ligue para pilotar com o mouse.");

            Section(ref y, w, "SAVE");
            Ui.Box(new Rect(0f, y, w, 70f), UiTheme.Panel);
            Ui.Label(new Rect(14f, y + 6f, w - 250f, 24f), "Apagar todo o progresso", 16, UiTheme.Text);
            Ui.Label(new Rect(14f, y + 30f, w - 250f, 34f), App.Saves.FilePath, 11, UiTheme.TextFaint, TextAnchor.UpperLeft, false);
            if (Ui.Button(new Rect(w - 220f, y + 13f, 210f, 44f), "APAGAR SAVE", ButtonKind.Danger))
            {
                App.Confirm("Apagar o save?",
                    "Carreira, garagem, carros do modo livre, fantasmas e opções serão apagados. Não dá para desfazer.",
                    "APAGAR TUDO", Wipe, ButtonKind.Danger);
            }

            Ui.EndScroll();
        }

        private void Wipe()
        {
            App.DeleteAllData();
            App.GoHome();
            App.Toast("Save apagado.", UiTheme.Yellow);
        }

        /// <summary>Linha com um controle de volume. O som muda na hora, para o jogador ouvir o que escolheu.</summary>
        private void Volume(float y, float width, string label, ref float value)
        {
            Ui.Box(new Rect(0f, y, width, 50f), UiTheme.Panel);
            Ui.Label(new Rect(14f, y, width - 380f, 50f), label, 16, UiTheme.Text);
            float chosen = Ui.Slider(new Rect(width - 340f, y + 14f, 250f, 22f), value, 0f, 1f, 0.05f);
            Ui.Label(new Rect(width - 80f, y, 66f, 50f), Mathf.RoundToInt(chosen * 100f) + "%", 15, UiTheme.TextDim, TextAnchor.MiddleRight);
            if (Mathf.Approximately(chosen, value)) return;

            value = chosen;
            App.ApplySettings();
            App.Sound.Play(Sfx.UiClick);
        }

        private void Section(ref float y, float width, string title)
        {
            y += 8f;
            Ui.Label(new Rect(0f, y, width, 28f), title, 14, UiTheme.Yellow);
            y += 32f;
        }

        private void Note(ref float y, float width, string text)
        {
            y += 52f;
            Ui.Label(new Rect(14f, y, width - 28f, 20f), text, 12, UiTheme.TextFaint, TextAnchor.UpperLeft, false);
            y += 30f;
        }
    }
}
