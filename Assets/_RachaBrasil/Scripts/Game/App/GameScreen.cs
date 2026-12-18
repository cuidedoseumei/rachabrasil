using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Save;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Uma tela do jogo (menu, oficina, dinamômetro...). O <see cref="GameApp"/> mantém uma pilha
    /// delas: entrar numa tela empilha, "voltar" desempilha.
    ///
    /// As telas só desenham e traduzem cliques em chamadas para o núcleo (CareerManager,
    /// TuningManager, INetworkRaceService). Nenhuma regra de jogo mora aqui.
    /// </summary>
    public abstract class GameScreen
    {
        public GameApp App { get; internal set; }

        protected Ui Ui
        {
            get { return App.Ui; }
        }

        protected GameDatabase Database
        {
            get { return App.Database; }
        }

        protected PlayerProfile Profile
        {
            get { return App.Profile; }
        }

        protected CareerManager Career
        {
            get { return App.Career; }
        }

        protected GameSettings Settings
        {
            get { return App.Data.settings; }
        }

        /// <summary>Verdadeiro na tela da corrida: o fundo é a pista, não o fundo dos menus.</summary>
        public virtual bool ShowsWorld
        {
            get { return false; }
        }

        /// <summary>
        /// A música desta tela (ver <see cref="RachaBrasil.Audio.MusicCatalog"/>). Null = a mesma da tela
        /// de baixo: as telas de dentro de um menu (oficina, concessionária...) seguem a música dele.
        /// </summary>
        public virtual string MusicId
        {
            get { return null; }
        }

        /// <summary>
        /// Canto do posto que a câmera do fundo mostra nesta tela (id de <see cref="PostoShot"/>).
        /// Nulo = fica onde a tela anterior deixou.
        /// </summary>
        public virtual string BackdropShot
        {
            get { return null; }
        }

        /// <summary>Altura da música nesta tela, 0..1 (1 = normal). Só vale para a tela do topo.</summary>
        public virtual float MusicLevel
        {
            get { return 1f; }
        }

        /// <summary>Quanto o fundo é escurecido atrás da tela (0 = cena inteira à mostra; telas cheias de texto pedem mais).</summary>
        public virtual float BackdropDim
        {
            get { return 0.78f; }
        }

        /// <summary>Quanto o assunto da câmera vai para a direita, em fração da meia largura (o menu principal ocupa a esquerda).</summary>
        public virtual float BackdropAside
        {
            get { return 0f; }
        }

        /// <summary>A tela virou a do topo (entrou, ou a de cima foi fechada).</summary>
        public virtual void OnShow()
        {
        }

        /// <summary>A tela saiu do topo (foi fechada, ou outra entrou por cima).</summary>
        public virtual void OnHide()
        {
        }

        public virtual void Update(float deltaTime)
        {
        }

        public abstract void Draw();

        /// <summary>Esc / botão de voltar do Android.</summary>
        public virtual void OnBack()
        {
            App.Back();
        }

        /// <summary>Enter.</summary>
        public virtual void OnConfirm()
        {
        }

        // ------------------------------------------------------------ utilidades

        /// <summary>Área útil da tela abaixo do cabeçalho, já com margem e respeitando a área segura.</summary>
        protected Rect ContentArea
        {
            get { return App.ContentArea; }
        }

        protected static string Money(int value)
        {
            return EconomyRules.Money(value);
        }

        protected static string Num(float value, int decimals)
        {
            return RaceHud.Seconds(value, decimals);
        }

        protected static string Signed(float value, int decimals, string unit)
        {
            string text = Num(Mathf.Abs(value), decimals);
            return (value >= 0f ? "+" : "−") + text + unit;
        }
    }
}
