using System.Collections.Generic;
using RachaBrasil.Audio;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// A música de fundo. Cada tela diz qual música quer (<see cref="GameScreen.MusicId"/>) e em que
    /// altura (<see cref="GameScreen.MusicLevel"/>); o <see cref="GameApp"/> passa isso para cá a
    /// cada quadro. Trocar de música faz uma passagem suave entre as duas; mudar a altura também é
    /// gradual. As músicas são lidas de Resources (ver <see cref="MusicCatalog"/>) na primeira vez.
    /// </summary>
    [DefaultExecutionOrder(-40)]
    public sealed class GameMusic : MonoBehaviour
    {
        /// <summary>Controle "Volume da música" das Opções, 0..1.</summary>
        public static float MusicGain = 0.7f;

        [Range(0f, 1f)] public float volume = 0.5f;
        /// <summary>Segundos da passagem de uma música para outra.</summary>
        public float crossfadeSec = 1.2f;
        /// <summary>Segundos para ir de uma altura à outra (subir ou baixar na pista).</summary>
        public float levelChangeSec = 0.8f;

        private sealed class Deck
        {
            public AudioSource source;
            public string songId;
            public float fade;
        }

        private readonly Deck[] decks = new Deck[2];
        private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        private readonly HashSet<string> missing = new HashSet<string>();
        private int active;
        private float level = 1f;
        private float targetLevel = 1f;

        /// <summary>A música que está tocando (ou entrando).</summary>
        public string Current
        {
            get { return decks[active].songId; }
        }

        private void Awake()
        {
            var host = new GameObject("Música");
            host.transform.SetParent(transform, false);
            for (int i = 0; i < decks.Length; i++)
            {
                AudioSource source = host.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = true;
                source.spatialBlend = 0f;
                source.dopplerLevel = 0f;
                source.volume = 0f;
                source.priority = 0;
                decks[i] = new Deck { source = source };
            }
        }

        /// <summary>Pede a música (null = silêncio) e a altura dela, 0..1.</summary>
        public void Request(string songId, float levelWanted)
        {
            targetLevel = Mathf.Clamp01(levelWanted);
            if (songId == decks[active].songId) return;

            AudioClip clip = songId != null ? Load(songId) : null;
            if (songId != null && clip == null) songId = null;
            if (songId == decks[active].songId) return;

            Deck other = decks[1 - active];
            if (other.songId == songId && songId != null)
            {
                active = 1 - active;                       // voltou para a que estava saindo
                return;
            }

            active = 1 - active;
            Deck deck = decks[active];
            deck.songId = songId;
            deck.fade = 0f;
            deck.source.Stop();
            deck.source.clip = clip;
            if (clip != null) deck.source.Play();
        }

        private AudioClip Load(string songId)
        {
            AudioClip clip;
            if (clips.TryGetValue(songId, out clip)) return clip;
            if (missing.Contains(songId)) return null;
            clip = Resources.Load<AudioClip>(MusicCatalog.ResourcePath(songId));
            if (clip == null)
            {
                missing.Add(songId);
                return null;
            }

            // Sem isto o navegador (WebGL) às vezes nunca chega a decodificar a música.
            if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
            clips[songId] = clip;
            return clip;
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            level = Mathf.MoveTowards(level, targetLevel, dt / Mathf.Max(0.05f, levelChangeSec));
            float fadeStep = dt / Mathf.Max(0.05f, crossfadeSec);
            for (int i = 0; i < decks.Length; i++)
            {
                Deck deck = decks[i];
                deck.fade = Mathf.MoveTowards(deck.fade, i == active && deck.songId != null ? 1f : 0f, fadeStep);
                if (deck.fade <= 0f && i != active && deck.source.isPlaying)
                {
                    deck.source.Stop();
                    deck.songId = null;
                }

                // Curva de potência igual: no meio da passagem as duas somam o mesmo volume.
                float fadeGain = Mathf.Sin(deck.fade * Mathf.PI * 0.5f);
                deck.source.volume = volume * MusicGain * level * fadeGain;
            }
        }
    }
}
