namespace RachaBrasil.Game
{
    /// <summary>
    /// Medidas da pista para desenhar (metros). As duas câmeras usam os mesmos números, então o
    /// carro que está na pista da esquerda numa vista é o mesmo na outra.
    ///
    /// Eixos da pista: "along" = ao longo da reta (0 na linha de largada), "lateral" = de um lado
    /// ao outro (negativo = pista do jogador), "height" = altura do chão.
    /// </summary>
    public static class TrackLayout
    {
        /// <summary>Distância do centro de cada pista ao meio da reta.</summary>
        public const float LaneLateralM = 2.0f;
        public const float RoadHalfWidthM = 4.2f;
        public const float WallLateralM = 4.9f;
        public const float WallHeightM = 1.0f;
        /// <summary>Arquibancada / linha de árvores atrás da mureta.</summary>
        public const float BackdropLateralM = 12f;
        public const float BackdropHeightM = 6.5f;
        /// <summary>O pinheirinho fica alguns metros depois da linha de largada, entre as pistas.</summary>
        public const float TreeAlongM = 6f;
        /// <summary>Trecho molhado do box de burnout (cobre as rodas de tração de qualquer carro).</summary>
        public const float WaterBoxStartM = -16.8f;
        public const float WaterBoxEndM = -11.8f;

        /// <summary>Pista 0 (jogador) fica do lado negativo; pista 1 (adversário), do positivo.</summary>
        public static float LaneLateral(int lane)
        {
            return lane == 0 ? -LaneLateralM : LaneLateralM;
        }
    }
}
