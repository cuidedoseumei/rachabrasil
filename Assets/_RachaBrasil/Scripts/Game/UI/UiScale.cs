using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Tamanho da interface. No computador tudo é medido numa tela virtual de 720 de altura. No
    /// celular a tela é pequena na mão, então a tela virtual encolhe (até 540 de altura): o mesmo
    /// botão e a mesma letra ocupam mais pixels, até um terço maiores. A altura não encolhe além do
    /// ponto em que a largura útil ficaria menor do que as telas aguentam (tablets 4:3 ampliam menos).
    /// </summary>
    public static class UiScale
    {
        public const float BaseHeight = 720f;
        public const float CompactHeight = 540f;
        /// <summary>Largura útil mínima (dentro da área segura) com a interface ampliada.</summary>
        public const float MinCompactWidth = 1120f;

        /// <summary>Interface ampliada também no computador (opção do jogador ou linha de comando).</summary>
        public static bool ForceLarge;

        /// <summary>A interface está no tamanho de celular?</summary>
        public static bool Large
        {
            get { return ForceLarge || Application.isMobilePlatform; }
        }

        /// <summary>Altura da tela virtual agora.</summary>
        public static float Height
        {
            get
            {
                if (!Large) return BaseHeight;
                float safeWidth = Screen.safeArea.width;
                if (safeWidth < 1f) safeWidth = Mathf.Max(1, Screen.width);
                return HeightFor(safeWidth, Mathf.Max(1, Screen.height));
            }
        }

        public static float HeightFor(float safeWidthPixels, float heightPixels)
        {
            float needed = MinCompactWidth * heightPixels / Mathf.Max(1f, safeWidthPixels);
            return Mathf.Clamp(needed, CompactHeight, BaseHeight);
        }

        /// <summary>Escolhe o valor do computador ou o do celular (para as telas que mudam de arranjo).</summary>
        public static float Pick(float normal, float large)
        {
            return Large ? large : normal;
        }
    }
}
