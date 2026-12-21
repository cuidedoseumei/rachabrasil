using RachaBrasil.Race;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// A "sensação" da corrida num lugar só: o pulo do número da marcha na troca, o clarão do verde
    /// e da queimada, e o momento do resultado (clarão, manchete que entra com um pulinho e os
    /// números subindo). Os ajustes ficam todos aqui; quem desenha é o <see cref="RaceHud"/>.
    /// </summary>
    public sealed class GameFeel : MonoBehaviour
    {
        [Header("Troca de marcha")]
        [Tooltip("O número da marcha salta para este tamanho e volta a 1.")]
        public float gearPopScale = 1.25f;
        public float gearPopSeconds = 0.15f;

        [Header("Clarão na tela")]
        public float flashSeconds = 0.10f;
        [Range(0f, 1f)] public float greenFlashAlpha = 0.22f;
        [Range(0f, 1f)] public float redLightFlashAlpha = 0.45f;
        [Range(0f, 1f)] public float resultFlashAlpha = 0.60f;

        [Header("Resultado")]
        [Tooltip("Tempo para a manchete crescer de 0 até o tamanho normal.")]
        public float bannerSeconds = 0.35f;
        [Tooltip("Tempo para o tempo de pista e a velocidade contarem de zero até o valor.")]
        public float countSeconds = 0.60f;

        [Header("Dinheiro")]
        [Tooltip("Tempo para o saldo do cabeçalho e o saldo da corrida contarem até o valor novo.")]
        public float moneyCountSeconds = 0.60f;

        private const float Never = -1000f;

        private DragRaceManager manager;
        private float shiftAt = Never;
        private float flashAt = Never;
        private float resultAt = Never;
        private Color flashColor;
        private float flashAlpha;

        public void Bind(DragRaceManager raceManager)
        {
            Unbind();
            manager = raceManager;
            if (manager == null) return;
            manager.RaceStarted += OnRaceStarted;
            manager.RaceEventRaised += OnRaceEvent;
            manager.RaceFinished += OnRaceFinished;
        }

        private void Unbind()
        {
            if (manager == null) return;
            manager.RaceStarted -= OnRaceStarted;
            manager.RaceEventRaised -= OnRaceEvent;
            manager.RaceFinished -= OnRaceFinished;
            manager = null;
        }

        private void OnDestroy()
        {
            Unbind();
        }

        // =====================================================================
        //  O QUE O PAINEL LÊ
        // =====================================================================

        /// <summary>Escala do número da marcha (1 = parado).</summary>
        public float GearScale
        {
            get { return Ease.Pop(shiftAt, gearPopSeconds, gearPopScale); }
        }

        /// <summary>Escala da manchete do resultado: de 0 a 1, passando um pouco do ponto.</summary>
        public float BannerScale
        {
            get { return Ease.OutBack(Ease.Progress(resultAt, bannerSeconds)); }
        }

        /// <summary>Fração (0..1) dos números do resultado que já "contou".</summary>
        public float Count01
        {
            get { return Ease.OutCubic(Ease.Progress(resultAt, countSeconds)); }
        }

        /// <summary>Cor do clarão neste instante (alfa 0 = sem clarão).</summary>
        public Color Flash
        {
            get
            {
                float t = Ease.Progress(flashAt, flashSeconds);
                return new Color(flashColor.r, flashColor.g, flashColor.b, t >= 1f ? 0f : flashAlpha * (1f - t));
            }
        }

        // =====================================================================
        //  ACONTECIMENTOS
        // =====================================================================

        private void OnRaceStarted(DragRaceSession session)
        {
            shiftAt = flashAt = resultAt = Never;
        }

        private void OnRaceEvent(RaceEvent raceEvent)
        {
            if (manager.Skipping) return;
            switch (raceEvent.type)
            {
                case RaceEventType.Shifted:
                    if (raceEvent.lane == 0) shiftAt = Time.unscaledTime;
                    break;
                case RaceEventType.Green:
                    StartFlash(new Color(0.35f, 1f, 0.45f), greenFlashAlpha);
                    break;
                case RaceEventType.RedLight:
                    if (raceEvent.lane == 0) StartFlash(new Color(1f, 0.2f, 0.16f), redLightFlashAlpha);
                    break;
            }
        }

        private void OnRaceFinished(RaceResult result)
        {
            resultAt = Time.unscaledTime;
            bool solo = manager.Session != null && manager.Session.Setup.IsSolo;
            Color accent = result.playerWon ? new Color(0.4f, 1f, 0.5f) : (solo ? Color.white : new Color(1f, 0.35f, 0.3f));
            StartFlash(accent, resultFlashAlpha);
        }

        private void StartFlash(Color color, float alpha)
        {
            flashColor = color;
            flashAlpha = alpha;
            flashAt = Time.unscaledTime;
        }
    }
}
