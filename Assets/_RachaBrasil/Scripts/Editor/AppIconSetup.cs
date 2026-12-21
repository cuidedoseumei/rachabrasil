using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace RachaBrasil.EditorTools
{
    /// <summary>
    /// Ícone do aplicativo ("RB") no Android. O ícone padrão do projeto não basta: sem os ícones
    /// próprios do Android preenchidos, o .apk saía com o cubo do Unity no lançador.
    ///
    /// Preenche o ícone adaptável (o único tipo que este Unity lista para o Android): fundo
    /// (<c>icone_fundo</c>) e frente (<c>icone_frente</c>, com o desenho dentro da área que o
    /// lançador nunca corta). Um tipo de uma camada só, se o editor listar, recebe o <c>icone</c>.
    ///
    /// Os builds de Android chamam <see cref="Apply"/> antes de compilar. O menu grava a escolha nas
    /// opções do projeto, para valer também num build feito direto pelo editor.
    /// </summary>
    public static class AppIconSetup
    {
        private const string Folder = "Assets/_RachaBrasil/Branding/";

        [MenuItem("Racha Brasil/Aplicar Ícone do App (Android)", priority = 60)]
        public static void ApplyFromMenu()
        {
            if (Apply()) AssetDatabase.SaveAssets();
        }

        /// <summary>Entrada da linha de comando: aplica e grava nas opções do projeto.</summary>
        public static void ApplyAndSave()
        {
            bool ok = Apply();
            AssetDatabase.SaveAssets();
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        /// <summary>Aponta os ícones do Android para as imagens de Branding. Falso se faltar imagem.</summary>
        public static bool Apply()
        {
            Texture2D legacy = Load("icone.png");
            Texture2D background = Load("icone_fundo.png");
            Texture2D foreground = Load("icone_frente.png");
            if (legacy == null || background == null || foreground == null)
            {
                Debug.LogError("[Racha Brasil] Ícone do app: faltam imagens em " + Folder +
                               " (icone " + (legacy != null) +
                               ", fundo " + (background != null) + ", frente " + (foreground != null) + ")");
                return false;
            }

            // Os tipos vêm da lista do editor, sem citar AndroidPlatformIconKind: esse tipo só existe
            // com o módulo do Android instalado, e este arquivo tem de compilar também sem ele.
            NamedBuildTarget android = NamedBuildTarget.Android;
            int filled = 0;
            foreach (PlatformIconKind kind in PlayerSettings.GetSupportedIconKinds(android))
            {
                PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(android, kind);
                if (icons == null || icons.Length == 0) continue;
                // Duas camadas = adaptável; uma só = ícone inteiro.
                Texture2D[] layers = icons[0].maxLayerCount >= 2 ? new[] { background, foreground } : new[] { legacy };
                foreach (PlatformIcon icon in icons) icon.SetTextures(layers);
                PlayerSettings.SetPlatformIcons(android, kind, icons);
                Debug.Log("[Racha Brasil] Ícone do app: tipo \"" + kind + "\" com " + layers.Length + " camada(s), " + icons.Length + " tamanhos.");
                filled++;
            }

            if (filled == 0)
            {
                Debug.LogError("[Racha Brasil] Ícone do app: o editor não listou os ícones do Android (módulo instalado?).");
                return false;
            }

            Debug.Log("[Racha Brasil] Ícone do app aplicado ao Android (" + filled + " tipos).");
            return true;
        }

        private static Texture2D Load(string file)
        {
            return AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + file);
        }
    }
}
