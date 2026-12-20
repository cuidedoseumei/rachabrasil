using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Logo do jogo ("RACHA BRASIL" dourado e branco, com riscos de velocidade em ciano), o mesmo das
    /// peças de divulgação. As imagens são PNG guardados como <c>.bytes</c> em <c>Resources/Branding</c>
    /// e lidos com <see cref="ImageConversion.LoadImage(Texture2D, byte[])"/>: assim saem iguais em
    /// todas as plataformas, sem depender das opções de importação de textura.
    ///
    /// <see cref="Full"/> traz a faixa com o lema ("Do carro de rua à lenda das pistas");
    /// <see cref="Title"/> é só o letreiro, para a faixa baixa do menu no celular.
    /// </summary>
    public static class BrandLogo
    {
        /// <summary>O lema do jogo, como aparece nos textos da interface.</summary>
        public const string Slogan = "DO CARRO DE RUA À LENDA DAS PISTAS";

        private static Texture2D full;
        private static Texture2D title;
        private static bool loaded;

        /// <summary>Letreiro com a faixa do lema. Nulo se a imagem não pôde ser lida.</summary>
        public static Texture2D Full
        {
            get { Load(); return full; }
        }

        /// <summary>Só o letreiro, sem a faixa. Nulo se a imagem não pôde ser lida.</summary>
        public static Texture2D Title
        {
            get { Load(); return title; }
        }

        /// <summary>
        /// Desenha a imagem com a altura pedida, mantendo a proporção, a partir do canto superior
        /// esquerdo. Devolve a largura ocupada (zero se não havia imagem para desenhar).
        /// </summary>
        public static float Draw(Texture2D texture, float x, float y, float height)
        {
            if (texture == null) return 0f;
            float width = height * texture.width / texture.height;
            Color previous = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(x, y, width, height), texture, ScaleMode.StretchToFill, true);
            GUI.color = previous;
            return width;
        }

        private static void Load()
        {
            if (loaded) return;
            loaded = true;
            full = Read("Branding/logo");
            title = Read("Branding/logo_titulo");
        }

        private static Texture2D Read(string path)
        {
            TextAsset asset = Resources.Load<TextAsset>(path);
            if (asset == null) return null;
            // Com mipmaps: o logo é desenhado bem menor do que o arquivo e não pode serrilhar.
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true);
            if (!texture.LoadImage(asset.bytes, true))
            {
                Object.Destroy(texture);
                return null;
            }

            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Trilinear;
            texture.hideFlags = HideFlags.HideAndDontSave;
            return texture;
        }
    }
}
