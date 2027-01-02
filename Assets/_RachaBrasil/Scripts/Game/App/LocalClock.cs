using System;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace RachaBrasil.Game
{
    /// <summary>
    /// Hora do relógio de quem está jogando. Decide se a pista oficial corre de dia ou à noite.
    /// </summary>
    public static class LocalClock
    {
        /// <summary>A noite vai das 18h às 6h.</summary>
        public const int NightStartsHour = 18;
        public const int NightEndsHour = 6;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern int RachaLocalHour();

        [DllImport("__Internal")]
        private static extern int RachaLocalDay();

        /// <summary>No navegador a data do C# é a de Londres: os desafios trocariam às 21h de Brasília.</summary>
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void UseBrowserDate()
        {
            RachaBrasil.Career.CareerManager.DaySource = () => RachaLocalDay();
        }
#endif

        /// <summary>Hora local, de 0 a 23.</summary>
        public static int Hour
        {
            get
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                // No navegador o fuso do C# é sempre UTC: a hora vem do JavaScript.
                return RachaLocalHour();
#else
                return DateTime.Now.Hour;
#endif
            }
        }

        public static bool IsNightHour(int hour)
        {
            return hour >= NightStartsHour || hour < NightEndsHour;
        }

        /// <summary>Se agora, no relógio de quem joga, é noite.</summary>
        public static bool IsNightNow
        {
            get { return IsNightHour(Hour); }
        }
    }
}
