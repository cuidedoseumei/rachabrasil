namespace RachaBrasil.Game
{
    /// <summary>
    /// A conta que é dona do save (ver <c>SaveSystem.Owner</c>). No computador com o Steam é a conta
    /// do Steam: o save de um jogador não abre na conta de outro. No Android fica vazio de propósito:
    /// amarrar ao aparelho faria o jogador perder tudo ao trocar de celular.
    /// </summary>
    public static class SaveOwner
    {
        public static string Current()
        {
#if RB_STEAMWORKS && UNITY_STANDALONE
            if (SteamBoot.Start()) return "steam:" + Steamworks.SteamUser.GetSteamID().m_SteamID;
#endif
            return null;
        }
    }

#if RB_STEAMWORKS && UNITY_STANDALONE
    /// <summary>Liga o Steam uma vez só; o save e a loja de dinheiro usam a mesma ligação.</summary>
    public static class SteamBoot
    {
        private static bool tried;
        private static bool started;

        public static bool Start()
        {
            if (tried) return started;
            tried = true;
            try
            {
                started = Steamworks.SteamAPI.Init();
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogWarning("[Racha Brasil] Steam não iniciou: " + e.Message);
            }

            if (started) UnityEngine.Application.quitting += Steamworks.SteamAPI.Shutdown;
            return started;
        }
    }
#endif
}
