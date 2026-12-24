using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Pista de arrancada. Define aderência (tratamento/VHT), condições atmosféricas
    /// (altitude e temperatura afetam potência e arrasto) e as regras do evento.
    /// </summary>
    [CreateAssetMenu(fileName = "Track_Nova", menuName = "Racha Brasil/Pista", order = 2)]
    public sealed class TrackData : ScriptableObject
    {
        [Header("Identidade")]
        [Tooltip("ID estável usado no save. Nunca altere depois de publicar.")]
        public string id = "pista_nova";

        public string displayName = "Pista Nova";

        [Tooltip("Cidade e UF, ex.: 'Campanha gaúcha - RS'.")]
        public string location = "";

        [TextArea(2, 4)]
        public string description = "";

        [Header("Distâncias")]
        public bool supports201 = true;
        public bool supports402 = true;

        [Tooltip("Pista comprida o bastante para a meia milha (804 m), dos eventos especiais.")]
        public bool supports804;

        [Tooltip("Comprimento da área de escape após a chegada dos 201 m (m).")]
        public float shutdownLength201M = 600f;

        [Tooltip("Comprimento da área de escape após a chegada dos 402 m (m).")]
        public float shutdownLength402M = 500f;

        [Tooltip("Comprimento da área de escape após a chegada dos 804 m (m).")]
        public float shutdownLength804M = 800f;

        [Header("Aderência")]
        public TrackPrepLevel prepLevel = TrackPrepLevel.Alto;

        [Range(0.4f, 1f)]
        [Tooltip("Aderência da pista. 1,00 = VHT perfeito (Tchê Park); ~0,62 = asfalto sem tratamento.")]
        public float gripCoefficient = 0.9f;

        [Range(0f, 1f)]
        [Tooltip("Irregularidade do piso. Alto em No Prep: pune suspensão original.")]
        public float bumpiness = 0.1f;

        [Header("Atmosfera")]
        [Tooltip("Altitude (m). Ar rarefeito tira potência dos aspirados e reduz o arrasto.")]
        public float altitudeM = 0f;

        [Tooltip("Temperatura ambiente típica (°C).")]
        public float ambientTempC = 25f;

        [Header("Regras")]
        [Tooltip("Pista sem tratamento / clandestina.")]
        public bool isNoPrep;

        [Tooltip("Exige que o carro se enquadre em uma categoria oficial (DA, TA, DTC, TTC, DTB, TTB, DTA, TTA).")]
        public bool enforcesCategories = true;

        [Tooltip("Queimar a largada (sair antes do verde ou da lanterna) desclassifica. Vale em todas as pistas do jogo.")]
        public bool redLightDisqualifies = true;

        [Tooltip("Velocidade final (km/h) a partir da qual o paraquedas é obrigatório.")]
        public float parachuteRequiredSpeedKmh = 240f;

        [Header("Economia / Carreira")]
        [Tooltip("Inscrição do evento (R$).")]
        public int entryFeeBRL = 200;

        [Tooltip("Prêmio base por vitória (R$), antes dos multiplicadores do evento.")]
        public int basePrizeBRL = 800;

        [Range(1, 6)]
        [Tooltip("Degrau da carreira em que a pista é liberada.")]
        public int careerTier = 1;

        public bool Supports(RaceDistance distance)
        {
            return distance == RaceDistance.M201 ? supports201 : (distance == RaceDistance.M804 ? supports804 : supports402);
        }

        /// <summary>Quantas distâncias a pista oferece (201, 402 e 804 m).</summary>
        public int DistanceCount
        {
            get { return (supports201 ? 1 : 0) + (supports402 ? 1 : 0) + (supports804 ? 1 : 0); }
        }

        /// <summary>A próxima distância que a pista oferece, em roda: 201 → 402 → 804 → 201.</summary>
        public RaceDistance NextDistance(RaceDistance current)
        {
            for (int step = 1; step <= 3; step++)
            {
                var next = (RaceDistance)(((int)current + step) % 3);
                if (Supports(next)) return next;
            }

            return current;
        }

        public float GetShutdownLengthM(RaceDistance distance)
        {
            return distance == RaceDistance.M201 ? shutdownLength201M : (distance == RaceDistance.M804 ? shutdownLength804M : shutdownLength402M);
        }
    }
}
