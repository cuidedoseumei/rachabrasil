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
        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.MainMenu; }
        }

        private CarData showcase;
        private Color showcasePaint;
        /// <summary>Modo sob o ponteiro: a câmera do posto vai até o canto dele.</summary>
        private string hoverShot;
        private string hoverSeen;

        public override string BackdropShot
        {
            get { return hoverShot ?? "menu"; }
        }

        public override float BackdropDim
        {
            get { return 0f; }
        }

        public override float BackdropAside
        {
            get { return hoverShot != null ? 0.36f : 0f; }
        }

        public override void OnShow()
        {
            CarBuild active = Profile != null ? Profile.ActiveCar : null;
            CarBuild build = active ?? App.GetSandboxCar(App.Data.quickRace.carId);
            showcase = build.car;
            showcasePaint = build.PaintColor;
            hoverShot = null;
        }

        public override void OnBack()
        {
            // No menu principal o "voltar" não faz nada (não fecha o jogo sem querer).
        }

        public override void Draw()
        {
            Rect safe = Ui.Safe;
            bool large = UiScale.Large;
            float left = safe.x + Mathf.Max(large ? 20f : 28f, (safe.width - 1280f) * 0.5f + 28f);
            float columnWidth = Mathf.Min(large ? 470f : 430f, safe.width * 0.42f);

            // Faixa do título: alta no computador; no celular, uma linha só, com o lema à direita.
            hoverSeen = null;
            float bar = large ? 66f : 150f;
            UiSkin.Gradient(new Rect(0f, 0f, Ui.Width, bar), new Color(0.07f, 0.105f, 0.19f, 0.85f), new Color(0.03f, 0.05f, 0.10f, 0.92f), 0f);
            Ui.Flat(new Rect(0f, bar, Ui.Width, 2f), UiTheme.WithAlpha(UiTheme.Blue, 0.75f));
            UiSkin.Gradient(new Rect(0f, bar + 2f, Ui.Width, 12f), UiTheme.WithAlpha(UiTheme.Blue, 0.16f), Color.clear, 0f);
            // Logo do jogo (o mesmo da divulgação). Sem a imagem, o título volta a ser texto.
            if (large)
            {
                if (BrandLogo.Draw(BrandLogo.Title, left, 6f, 54f) <= 0f)
                    Ui.Label(new Rect(left, 4f, 460f, 58f), "RACHA BRASIL", 44, UiTheme.Yellow);
                Ui.Label(new Rect(left + 380f, 20f, safe.xMax - 20f - left - 380f, 30f),
                    "ARRANCADA · 201 m e 402 m · " + BrandLogo.Slogan, 15, UiTheme.TextDim, TextAnchor.MiddleRight);
            }
            else
            {
                float logoWidth = BrandLogo.Draw(BrandLogo.Full, left, 14f, 122f);
                if (logoWidth > 0f)
                {
                    Ui.Label(new Rect(left + logoWidth + 20f, 99f, 420f, 30f), "ARRANCADA · 201 m e 402 m", 16, UiTheme.TextDim);
                }
                else
                {
                    Ui.Label(new Rect(left + 3f, 26f, 760f, 76f), "RACHA BRASIL", 62, new Color(0f, 0f, 0f, 0.55f));
                    Ui.Label(new Rect(left, 22f, 760f, 76f), "RACHA BRASIL", 62, UiTheme.Yellow);
                    Ui.Label(new Rect(left + 4f, 98f, 760f, 30f), "ARRANCADA · 201 m e 402 m · " + BrandLogo.Slogan, 16, UiTheme.TextDim);
                }
            }

            float top = bar + (large ? 16f : 26f);
            float y = top;
            float height = large ? 76f : 68f;
            float gap = large ? 8f : 10f;

            int shelved = App.Data.shelvedCareers.Count;
            string careerLine = Profile != null
                ? Money(Profile.money) + " · Nível " + Career.CurrentLevel + " — " + CareerEvents.LevelName(Career.CurrentLevel)
                : shelved > 0
                    ? (shelved == 1 ? "1 carreira salva" : shelved + " carreiras salvas") + " · continue ou comece outra"
                    : "Compre um nacional velho com " + Money(EconomyRules.StartingMoney) + " e suba de nível";
            // Com carreira em andamento, um botão ao lado abre a lista: trocar, apagar ou começar outra.
            float sideWidth = Profile != null ? (large ? 132f : 122f) : 0f;
            if (Profile != null)
            {
                var side = new Rect(left + columnWidth - sideWidth, y, sideWidth, height);
                if (Ui.Hover(side)) hoverSeen = "carreira";
                bool open = Ui.Button(side, "", ButtonKind.Normal);
                Ui.Icon(new Rect(side.x + side.width * 0.5f - 13f, side.y + 10f, 26f, 26f), UiIcon.Swap, UiTheme.Yellow);
                Ui.Label(new Rect(side.x, side.yMax - 34f, side.width, 22f), "CARREIRAS", 14, UiTheme.Text, TextAnchor.MiddleCenter);
                if (open) App.Push(new CareersScreen());
            }

            if (MenuButton(new Rect(left, y, columnWidth - (sideWidth > 0f ? sideWidth + 8f : 0f), height),
                    Profile == null ? "CARREIRA" : "CONTINUAR", careerLine, ButtonKind.Primary, UiIcon.Trophy, "carreira"))
            {
                if (Profile != null) App.Push(new CareerHubScreen());
                else if (shelved > 0) App.Push(new CareersScreen());
                else if (!Settings.tutorialDone)
                    App.Push(RaceScreen.ForTutorial(() => App.Replace(new NewCareerScreen()), "COMEÇAR A CARREIRA"));
                else App.Push(new NewCareerScreen());
            }

            y += height + gap;
            if (MenuButton(new Rect(left, y, columnWidth, height), "CORRIDA RÁPIDA", "Escolha carro e pista e corra, sem gastar nada",
                    ButtonKind.Normal, UiIcon.Bolt, "corrida"))
                App.Push(new QuickRaceScreen());

            y += height + gap;
            if (MenuButton(new Rect(left, y, columnWidth, height), "DINAMÔMETRO", "Monte o carro na oficina livre e meça cv e kgfm",
                    ButtonKind.Normal, UiIcon.Gauge, "dinamometro"))
            {
                CarBuild build = App.GetSandboxCar(App.Data.quickRace.carId);
                App.Push(new WorkshopScreen(build, null, "OFICINA LIVRE"));
                App.Push(new DynoScreen(build, Database.GetTrack(App.Data.quickRace.trackId), "Modo livre"));
            }

            y += height + gap;
            if (MenuButton(new Rect(left, y, columnWidth, height), "MULTIPLAYER", "Desafie o tempo de outros pilotos · ao vivo em breve",
                    ButtonKind.Normal, UiIcon.People, "multiplayer"))
                App.Push(new MultiplayerScreen());

            y += height + gap;
            if (MenuButton(new Rect(left, y, columnWidth, height), "OPÇÕES", "Câmbio automático, botões de toque, som e save",
                    ButtonKind.Normal, UiIcon.Gear, "opcoes"))
                App.Push(new SettingsScreen());

            float noteY = Ui.Height - (large ? 28f : 46f);

            // ---- vitrine à direita
            float showX = left + columnWidth + (large ? 16f : 40f);
            float showWidth = Mathf.Min(safe.xMax - (large ? 20f : 28f), left + 1224f) - showX;
            if (showWidth > 260f && showcase != null)
            {
                // O carro em si está estacionado no posto, na vaga da frente: aqui fica só a ficha dele.
                float cardWidth = Mathf.Min(showWidth, 460f);
                var panel = new Rect(showX + showWidth - cardWidth, noteY - (large ? 104f : 112f), cardWidth, 96f);
                UiSkin.Glass(panel, UiSkin.Radius, 0.86f);
                Ui.Label(new Rect(panel.x + 20f, panel.yMax - 90f, panel.width - 40f, 34f), showcase.NameWithYear, 24, UiTheme.Text);
                Ui.Label(new Rect(panel.x + 20f, panel.yMax - 56f, panel.width - 40f, 22f), UiWidgets.FactoryLine(showcase), 14,
                    UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                Ui.Label(new Rect(panel.x + 20f, panel.yMax - 34f, panel.width - 40f, 22f),
                    Profile != null && Profile.ActiveCar != null ? "Seu carro na carreira" : "Carro do modo livre", 13,
                    UiTheme.Yellow, TextAnchor.MiddleLeft, false);

                if (Profile != null)
                {
                    Ui.Label(new Rect(panel.x, noteY, panel.width, 22f),
                        Profile.playerName + " · " + Profile.stats.wins + " vitórias em " + Profile.stats.races + " corridas", 14,
                        UiTheme.TextDim, TextAnchor.MiddleRight, false);
                }
            }

            // ---- avisos do save e saída
            if (App.LoadWarnings.Count > 0)
                Ui.Label(new Rect(left, noteY - 26f, safe.width - 56f, 22f), "Aviso: " + App.LoadWarnings[0], 13, UiTheme.Orange,
                    TextAnchor.MiddleLeft, false);

            hoverShot = hoverSeen;
            Ui.Label(new Rect(left, noteY, 600f, 22f), (large ? "Protótipo · " : "Etapa 3 · protótipo com arte provisória · ") + BuildLabel(), 12, UiTheme.TextDim,
                TextAnchor.MiddleLeft, false);

            if (!Application.isMobilePlatform && Application.platform != RuntimePlatform.WebGLPlayer)
            {
                Rect quit = large && Profile == null
                    ? new Rect(safe.xMax - 130f, noteY - 8f, 110f, 32f)
                    : new Rect(left + columnWidth - 110f, large ? noteY - 8f : y + height + 14f, 110f, large ? 32f : 36f);
                if (Ui.Button(quit, "SAIR", ButtonKind.Quiet, true, 14, UiIcon.Exit))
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

        private bool MenuButton(Rect rect, string title, string subtitle, ButtonKind kind, UiIcon icon, string shot)
        {
            if (Ui.Hover(rect)) hoverSeen = shot;
            bool clicked = Ui.Button(rect, "", kind);
            bool primary = kind == ButtonKind.Primary;
            bool large = UiScale.Large;
            float iconSize = large ? 44f : 38f;
            float textX = rect.x + 18f + iconSize + 16f;
            float textWidth = rect.xMax - textX - 12f;
            float mid = rect.y + (rect.height - 3f) * 0.5f;
            Ui.Icon(new Rect(rect.x + 18f, mid - iconSize * 0.5f, iconSize, iconSize), icon, primary ? UiTheme.Dark : UiTheme.Yellow);
            Ui.Label(new Rect(textX, mid - (large ? 30f : 27f), textWidth, 30f), title, large ? 24 : 22, primary ? UiTheme.Dark : UiTheme.Text);
            Ui.Label(new Rect(textX, mid + (large ? 3f : 2f), textWidth, 22f), subtitle, large ? 14 : 13,
                primary ? new Color(0.25f, 0.2f, 0.05f, 1f) : UiTheme.TextDim, TextAnchor.MiddleLeft, false);
            return clicked;
        }
    }

    /// <summary>Começo da carreira: explica a proposta e deixa escolher o apelido do piloto.</summary>
    public sealed class NewCareerScreen : GameScreen
    {
        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.Career; }
        }

        public override string BackdropShot
        {
            get { return "carreira"; }
        }

        private static readonly string[] Nicknames =
        {
            "Piloto", "Zé da Turbina", "Tonho do APzão", "Mari Pé de Chumbo", "Bia do Burnout",
            "Carlão do Opalão", "Duda Dois Tempos", "Juca Bala"
        };

        private int nickname;

        public override void OnShow()
        {
            // Começa num apelido que nenhuma carreira salva usa, para elas não se confundirem na lista.
            for (int i = 0; i < Nicknames.Length; i++)
            {
                if (NameTaken(Nicknames[i])) continue;
                nickname = i;
                break;
            }
        }

        private bool NameTaken(string name)
        {
            if (Profile != null && Profile.playerName == name) return true;
            foreach (SavedCareer saved in App.Data.shelvedCareers)
                if (saved.playerName == name) return true;
            return false;
        }

        public override void Draw()
        {
            App.Header("NOVA CARREIRA");
            Rect area = ContentArea;
            float width = Mathf.Min(area.width, 820f);
            var panel = new Rect(area.x + (area.width - width) * 0.5f, area.y + UiScale.Pick(10f, 0f), width, Mathf.Min(500f, area.height - UiScale.Pick(10f, 0f)));
            Rect inner = Ui.Panel(panel, "DO NACIONAL VELHO AO BÓLIDO");

            float y = inner.y;
            Ui.Paragraph(inner.x, ref y, inner.width,
                "Você começa com " + Money(EconomyRules.StartingMoney) + ". Dá para comprar um carro nacional antigo e pagar as " +
                "primeiras inscrições — e mais nada.", 17, UiTheme.Text);
            y += 6f;
            Ui.Paragraph(inner.x, ref y, inner.width,
                "São 6 níveis, de Estreante a Lenda, com 8 etapas cada: 4 rachas de rua e 4 provas em pista tratada. " +
                "Cada etapa tem um ritmo, e ele sobe: carro original ganha o começo, mas para seguir é preciso preparar o carro. " +
                "Acima do ritmo, o seu carro anda um pouco mais que o do adversário; essa folga diminui e o piloto " +
                "do outro lado fica mais experiente. " +
                "Vencer a final do nível libera o próximo e carros melhores.", 16, UiTheme.TextDim);
            y += 6f;
            Ui.Paragraph(inner.x, ref y, inner.width,
                "Aqui tudo gasta: cada puxada desgasta as peças, e peça errada quebra. Motor quebrado só volta a correr " +
                "depois do conserto. Nas pistas oficiais vale a categoria (aspirada DA/TA, Turbo C DTC/TTC, Turbo B DTB/TTB ou Turbo A DTA/TTA); na rua é livre.", 16,
                UiTheme.TextDim);

            if (Profile != null)
            {
                y += 6f;
                Ui.Paragraph(inner.x, ref y, inner.width,
                    "A carreira de " + Profile.playerName + " fica guardada: dá para voltar a ela pelo botão CARREIRAS do menu.", 15,
                    UiTheme.Yellow);
            }

            y += 18f;
            Ui.Label(new Rect(inner.x, y, 200f, 44f), "Apelido do piloto", 16, UiTheme.Text);
            int step = Ui.Stepper(new Rect(inner.x + 200f, y, Mathf.Min(420f, inner.width - 200f), 44f), Nicknames[nickname]);
            if (step != 0) nickname = (nickname + step + Nicknames.Length) % Nicknames.Length;

            if (Ui.Button(new Rect(inner.xMax - 300f, panel.yMax - 72f, 300f, 54f), "COMEÇAR A CARREIRA", ButtonKind.Primary, icon: UiIcon.Flag))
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

    /// <summary>
    /// Carreiras salvas: continuar uma, apagar uma ou começar outra sem perder as que já existem.
    /// </summary>
    public sealed class CareersScreen : GameScreen
    {
        private sealed class Row
        {
            /// <summary>Posição entre as guardadas; -1 = a carreira em uso.</summary>
            public int index;
            public string name;
            public string line1;
            public string line2;
        }

        private readonly System.Collections.Generic.List<Row> rows = new System.Collections.Generic.List<Row>();
        private float scroll;

        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.Career; }
        }

        public override string BackdropShot
        {
            get { return "carreira"; }
        }

        public override void OnShow()
        {
            Refresh();
        }

        private void Refresh()
        {
            rows.Clear();
            if (Profile != null) rows.Add(Describe(-1, Profile, null));
            for (int i = 0; i < App.Data.shelvedCareers.Count; i++)
            {
                SavedCareer saved = App.Data.shelvedCareers[i];
                PlayerProfile profile = SaveMapper.ToProfile(saved, Database);
                if (profile != null) rows.Add(Describe(i, profile, saved.lastPlayedUtc));
            }
        }

        private Row Describe(int index, PlayerProfile profile, string lastPlayedUtc)
        {
            int level = new CareerManager(Database, profile).CurrentLevel;
            CarBuild car = profile.ActiveCar;
            string garage = profile.garage.Count == 0
                ? "Sem carro ainda"
                : (car != null ? car.car.NameWithYear : "Sem carro escolhido") +
                  (profile.garage.Count > 1 ? " · " + profile.garage.Count + " carros na garagem" : "");
            string when = "";
            System.DateTime played;
            if (!string.IsNullOrEmpty(lastPlayedUtc) && System.DateTime.TryParse(lastPlayedUtc,
                    System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind, out played))
                when = " · jogada em " + played.ToLocalTime().ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            return new Row
            {
                index = index,
                name = profile.playerName,
                line1 = Money(profile.money) + " · Nível " + level + " — " + CareerEvents.LevelName(level) + " · " + profile.stats.wins +
                        " vitórias em " + profile.stats.races + " corridas",
                line2 = garage + when
            };
        }

        public override void Draw()
        {
            App.Header("CARREIRAS");
            Rect area = ContentArea;
            float width = Mathf.Min(area.width, 920f);
            float x = area.x + (area.width - width) * 0.5f;
            float footer = 108f;
            float rowHeight = 92f;

            var view = new Rect(x, area.y, width, area.height - footer);
            Ui.BeginScroll(view, ref scroll, Mathf.Max(rowHeight, rows.Count * (rowHeight + 8f)));
            float w = view.width - 12f;
            float y = 0f;
            if (rows.Count == 0)
                Ui.Label(new Rect(0f, 0f, w, rowHeight), "Nenhuma carreira salva ainda.", 17, UiTheme.TextDim, TextAnchor.MiddleCenter);
            for (int i = 0; i < rows.Count; i++)
            {
                Row row = rows[i];
                bool active = row.index < 0;
                var box = new Rect(0f, y, w, rowHeight);
                Ui.Box(box, UiTheme.Panel);
                if (active) Ui.Flat(new Rect(0f, y, 5f, rowHeight), UiTheme.Yellow);
                float textWidth = w - 350f;
                Ui.Label(new Rect(18f, y + 8f, textWidth, 30f), row.name + (active ? "  ·  EM USO" : ""), 21, active ? UiTheme.Yellow : UiTheme.Text);
                Ui.Label(new Rect(18f, y + 40f, textWidth, 22f), row.line1, 14, UiTheme.Text, TextAnchor.MiddleLeft, false);
                Ui.Label(new Rect(18f, y + 62f, textWidth, 22f), row.line2, 13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
                if (Ui.Button(new Rect(w - 322f, y + 20f, 176f, 52f), "CONTINUAR", active ? ButtonKind.Primary : ButtonKind.Normal, true, 16, UiIcon.Play))
                    Continue(row);
                if (Ui.Button(new Rect(w - 138f, y + 20f, 128f, 52f), "APAGAR", ButtonKind.Danger, true, 15, UiIcon.Trash))
                    AskDelete(row);
                y += rowHeight + 8f;
            }

            Ui.EndScroll();

            // ---- rodapé: carreira nova e gravação
            float fy = area.yMax - footer + 10f;
            int count = CareerSlots.Count(App.Data);
            bool room = CareerSlots.CanStartAnother(App.Data);
            if (Ui.Button(new Rect(x, fy, 300f, 54f), "NOVA CARREIRA", ButtonKind.Primary, room, 17, UiIcon.Flag))
                App.Replace(new NewCareerScreen());
            if (Ui.Button(new Rect(x + width - 232f, fy, 220f, 54f), "SALVAR AGORA", ButtonKind.Normal, true, 16, UiIcon.Check))
            {
                App.SaveNow();
                Refresh();
                if (App.Saves.LastError == null) App.Toast("Jogo salvo.", UiTheme.Yellow);
                else App.Toast("Não deu para salvar: " + App.Saves.LastError, UiTheme.Orange, 4f);
            }

            Ui.Label(new Rect(x, fy + 60f, width, 22f),
                room
                    ? count + " de " + CareerSlots.MaxCareers + " carreiras · começar outra não apaga nenhuma · o jogo salva sozinho a cada mudança"
                    : "Limite de " + CareerSlots.MaxCareers + " carreiras: apague uma para começar outra · o jogo salva sozinho a cada mudança",
                13, UiTheme.TextDim, TextAnchor.MiddleLeft, false);
        }

        private void Continue(Row row)
        {
            if (row.index >= 0)
            {
                if (!App.SwitchCareer(row.index))
                {
                    App.Toast("Essa carreira não pôde ser aberta.", UiTheme.Orange, 4f);
                    return;
                }

                App.Toast("Carreira de " + row.name + " em uso. A anterior ficou guardada.", UiTheme.Yellow, 3.5f);
            }

            App.Replace(new CareerHubScreen());
        }

        private void AskDelete(Row row)
        {
            App.Confirm("Apagar a carreira de " + row.name + "?",
                "Dinheiro, garagem e progresso dessa carreira serão apagados. As outras carreiras, o modo livre e as opções ficam. " +
                BoughtMoneyWarning(App.BoughtMoneyIn(row.index)) + "Não dá para desfazer.",
                "APAGAR CARREIRA", () => Delete(row), ButtonKind.Danger);
        }

        /// <summary>Aviso para a confirmação de apagar: o dinheiro comprado com dinheiro de verdade vai junto.</summary>
        public static string BoughtMoneyWarning(int boughtMoney)
        {
            return boughtMoney > 0
                ? "ATENÇÃO: " + RachaBrasil.Career.EconomyRules.Money(boughtMoney) + " do jogo foram comprados com dinheiro de verdade e vão junto, sem reembolso. "
                : "";
        }

        private void Delete(Row row)
        {
            if (row.index < 0) App.DeleteActiveCareer();
            else App.DeleteShelvedCareer(row.index);
            Refresh();
            App.Toast("Carreira de " + row.name + " apagada.", UiTheme.Yellow);
        }
    }

    /// <summary>Opções do jogo.</summary>
    public sealed class SettingsScreen : GameScreen
    {
        public override string MusicId
        {
            get { return RachaBrasil.Audio.MusicCatalog.Settings; }
        }

        public override string BackdropShot
        {
            get { return "opcoes"; }
        }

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

            Ui.BeginScroll(view, ref scroll, App.Perf != null ? 1125f : 1040f);
            float y = 0f;
            float w = view.width - 12f;

            Section(ref y, w, "PILOTAGEM");
            settings.autoShift = Ui.Toggle(new Rect(0f, y, w, 50f), "Câmbio automático", settings.autoShift);
            Note(ref y, w, "Ligado, o carro troca de marcha sozinho no ponto. Desligado, você troca quando a shift light acender.");
            settings.launchHint = Ui.Toggle(new Rect(0f, y, w, 50f), "Dica do giro de largada", settings.launchHint);
            Note(ref y, w, "Mostra no painel o giro em que o seu carro sai melhor com o pneu daquela puxada.");
            settings.proTree = Ui.Toggle(new Rect(0f, y, w, 50f), "Pinheirinho Pro (os três amarelos juntos)", settings.proTree);
            Note(ref y, w, "Vale nas pistas oficiais. Na No Prep a largada é sempre na lanterna.");

            Ui.Box(new Rect(0f, y, w, 60f), UiTheme.Panel);
            Ui.Label(new Rect(14f, y, w - 260f, 60f), "Tutorial: uma corrida guiada, do burnout à chegada", 16, UiTheme.Text);
            if (Ui.Button(new Rect(w - 230f, y + 8f, 220f, 44f), "VER O TUTORIAL", ButtonKind.Normal, true, 15, UiIcon.Flag))
                App.Push(RaceScreen.ForTutorial(null, "VOLTAR ÀS OPÇÕES"));
            y += 68f;

            Section(ref y, w, "SOM");
            Volume(y, w, "Volume dos efeitos", ref settings.sfxVolume);
            Note(ref y, w, "Motor, pneus, pinheirinho e os cliques dos menus.");
            Volume(y, w, "Volume do som ambiente", ref settings.ambienceVolume);
            Note(ref y, w, "O fundo da oficina nos menus e o da pista durante a corrida.");
            Volume(y, w, "Volume da música", ref settings.musicVolume);
            Note(ref y, w, "Uma música em cada menu e em cada pista. Na pista ela só sobe antes do burnout e antes do alinhamento.");

            Section(ref y, w, "TELA E CONTROLES");
            if (!Application.isMobilePlatform)
            {
                settings.alwaysShowTouchButtons = Ui.Toggle(new Rect(0f, y, w, 50f), "Mostrar os botões de toque no computador",
                    settings.alwaysShowTouchButtons);
                Note(ref y, w, "No celular eles aparecem sempre. No computador, ligue para pilotar com o mouse.");
            }
            else
            {
                // No celular não há o que escolher aqui: os botões de toque e a interface grande são fixos.
                Ui.Box(new Rect(0f, y, w, 50f), UiTheme.Panel);
                Ui.Label(new Rect(14f, y, w - 28f, 50f), "Botões de toque e interface grande: sempre ligados no celular", 15, UiTheme.TextDim);
                y += 58f;
            }

            if (!Application.isMobilePlatform)
            {
                bool large = Ui.Toggle(new Rect(0f, y, w, 50f), "Interface grande (letras e botões maiores)", settings.largeUi);
                if (large != settings.largeUi)
                {
                    settings.largeUi = large;
                    App.ApplySettings();
                }

                Note(ref y, w, "No celular é sempre assim. No computador serve para telas pequenas ou para jogar de longe.");
            }

            if (App.Perf != null)
            {
                bool perf = Ui.Toggle(new Rect(0f, y, w, 50f), "Mostrar desempenho (tecla F3)", settings.showPerf);
                if (perf != settings.showPerf)
                {
                    settings.showPerf = perf;
                    App.Perf.Visible = perf;
                    App.MarkDirty();
                }

                Note(ref y, w, "Só no build de teste: quadros por segundo e quanto cada parte do jogo gasta, no canto da tela.");
            }

            Section(ref y, w, "SAVE");
            Ui.Box(new Rect(0f, y, w, 70f), UiTheme.Panel);
            Ui.Label(new Rect(14f, y + 6f, w - 250f, 24f), "Apagar todo o progresso (para apagar só uma carreira, use CARREIRAS no menu)", 16, UiTheme.Text);
            Ui.Label(new Rect(14f, y + 30f, w - 250f, 34f), App.Saves.FilePath, 11, UiTheme.TextFaint, TextAnchor.UpperLeft, false);
            if (Ui.Button(new Rect(w - 220f, y + 13f, 210f, 44f), "APAGAR SAVE", ButtonKind.Danger, icon: UiIcon.Trash))
            {
                App.Confirm("Apagar o save?",
                    "Todas as carreiras, garagens, carros do modo livre, fantasmas e opções serão apagados. " +
                    CareersScreen.BoughtMoneyWarning(App.BoughtMoneyInAllCareers()) + "Não dá para desfazer.",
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
