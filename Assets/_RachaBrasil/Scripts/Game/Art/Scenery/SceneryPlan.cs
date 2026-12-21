using System;
using System.Collections.Generic;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>
    /// Ordem de desenho da câmera lateral (quanto maior, mais na frente). Os carros, o pinheirinho e
    /// a fumaça ficam entre <see cref="Road"/> e <see cref="Foreground"/>.
    /// </summary>
    public static class SceneryOrder
    {
        public const int Sky = -100;
        public const int SkyDecor = -98;
        public const int Far = -94;
        public const int Mid = -90;
        public const int MidProps = -88;
        public const int StandsBack = -84;
        /// <summary>Plateia: uma ordem por fileira, de trás para a frente.</summary>
        public const int CrowdFirstRow = -82;
        public const int StandsFront = -72;
        public const int BehindWall = -68;
        public const int BehindWallFront = -64;
        public const int Wall = -60;
        public const int WallProps = -58;
        public const int Road = -50;
        public const int RoadMarks = -48;
        public const int RoadPaint = -45;
        public const int Glow = -40;
        public const int Foreground = 90;
        public const int ForegroundProps = 92;
        public const int ForegroundCrowd = 94;
        public const int ForegroundGlow = 98;
    }

    /// <summary>Faixa de cenário repetida na horizontal (chão, mureta, fundo).</summary>
    public sealed class SceneryStrip
    {
        public string key;
        public Func<PixelCanvas> draw;
        /// <summary>0 = presa na pista; perto de 1 = longe (quase acompanha a câmera).</summary>
        public float parallax;
        /// <summary>Altura da base na tela (m).</summary>
        public float y;
        public int order;
        /// <summary>Faixas presas à pista cobrem de <see cref="fromM"/> a <see cref="toM"/>.</summary>
        public float fromM;
        public float toM;
        /// <summary>Pivô vertical (0 = a base fica em <see cref="y"/>; 0,5 = o meio; 1 = o topo).</summary>
        public float pivotY;
    }

    public enum PropMotion
    {
        None,
        /// <summary>Alterna os quadros devagar (bandeira, fumaça de churrasco).</summary>
        Wave,
        /// <summary>Pisca de vez em quando (lâmpada ruim, giroflex).</summary>
        Blink,
        /// <summary>Flash quando um carro passa na frente (fotógrafo).</summary>
        FlashOnPass,
        /// <summary>Troca de pose de vez em quando, cada um no seu tempo (gente conversando no posto).</summary>
        Talk
    }

    /// <summary>Objeto do cenário num lugar fixo da pista (ou de uma faixa em parallax).</summary>
    public sealed class SceneryProp
    {
        public string key;
        public Func<PixelCanvas>[] frames;
        public Vector2 pivot;
        public float along;
        public float y;
        public int order;
        public float parallax;
        public PropMotion motion;
        /// <summary>Luz macia (brilho): desenhada com transparência por cima do resto.</summary>
        public bool glow;
        /// <summary>Fase da animação, para os iguais não mexerem juntos.</summary>
        public float phase;
        /// <summary>Escala (1 = tamanho do desenho).</summary>
        public float scale = 1f;
        /// <summary>Grupo de peças que a cena liga e desliga junto (no posto, "encostado"); nulo = sempre à vista.</summary>
        public string group;
    }

    /// <summary>Lugar de uma pessoa da plateia.</summary>
    public sealed class CrowdSpot
    {
        /// <summary>Posição ao longo da faixa (m). Em parallax, dentro de um ladrilho de <see cref="SceneryPlan.crowdTileM"/>.</summary>
        public float x;
        /// <summary>Altura na tela do assento (plateia) ou dos pés (perto da câmera), m.</summary>
        public float y;
        public int order;
        public int lookSeed;
        /// <summary>Fica sentado quando está calmo (arquibancada).</summary>
        public bool seated;
        /// <summary>Em tamanho real (pessoa na beira da pista), não na arquibancada.</summary>
        public bool near;
        /// <summary>Em tamanho real e de frente (do outro lado da pista); senão, de costas (perto da câmera).</summary>
        public bool front;
        /// <summary>Quanto se anima com a corrida (0,4 = tranquilo, 1,3 = fanático).</summary>
        public float temper = 1f;
    }

    /// <summary>Uma luz da pista à noite (poste, refletor): ilumina o carro que passa embaixo.</summary>
    public sealed class SceneryLight
    {
        /// <summary>Onde a luz cai na pista (m).</summary>
        public float along;
        public Color32 color;
        /// <summary>Até onde, para cada lado, ela ainda ilumina o carro (m).</summary>
        public float reachM;
        /// <summary>Quanto ela clareia o carro bem embaixo (0 a 1).</summary>
        public float strength;
    }

    /// <summary>Tudo o que a câmera lateral desenha de uma pista, sem depender do Unity.</summary>
    public sealed class SceneryPlan
    {
        public string themeId;
        public bool night;
        public Color32 skyTop;
        public Color32 skyBottom;
        /// <summary>Luz que tinge pessoas e objetos (branco de dia).</summary>
        public Color32 light = new Color32(255, 255, 255, 255);
        /// <summary>Cor da tela do celular (acende à noite).</summary>
        public Color32 screenLight = new Color32(170, 220, 255, 255);

        /// <summary>Luzes da pista à noite (vazio de dia).</summary>
        public readonly List<SceneryLight> lights = new List<SceneryLight>();

        public readonly List<SceneryStrip> strips = new List<SceneryStrip>();
        public readonly List<SceneryProp> props = new List<SceneryProp>();

        /// <summary>Plateia ao fundo: ladrilho que se repete na faixa da arquibancada.</summary>
        public readonly List<CrowdSpot> crowd = new List<CrowdSpot>();
        public float crowdParallax;
        public float crowdTileM = 16f;

        /// <summary>Gente perto da câmera e atrás da mureta, presa à pista.</summary>
        public readonly List<CrowdSpot> people = new List<CrowdSpot>();

        /// <summary>Placar eletrônico (tempo e velocidade). Sem placar: <see cref="hasScoreboard"/> falso.</summary>
        public bool hasScoreboard;
        public float scoreboardAlong;
        public float scoreboardY;

        /// <summary>
        /// A cor que tinge o carro na posição <paramref name="along"/>: a luz do lugar e, à noite, a dos
        /// postes e refletores perto dele (branco de dia).
        /// </summary>
        public Color CarLightAt(float along)
        {
            if (!night) return new Color(1f, 1f, 1f, 1f);
            // A luz do lugar, um pouco mais clara (o carro tem lataria que reflete).
            float r = 0.25f + 0.75f * light.r / 255f;
            float g = 0.25f + 0.75f * light.g / 255f;
            float b = 0.25f + 0.75f * light.b / 255f;
            for (int i = 0; i < lights.Count; i++)
            {
                SceneryLight l = lights[i];
                float d = Mathf.Abs(along - l.along) / l.reachM;
                if (d >= 1f) continue;
                float k = (1f - d * d) * l.strength;
                r += l.color.r / 255f * k;
                g += l.color.g / 255f * k;
                b += l.color.b / 255f * k;
            }

            return new Color(Mathf.Min(1f, r), Mathf.Min(1f, g), Mathf.Min(1f, b), 1f);
        }

        public SceneryStrip Strip(string key, Func<PixelCanvas> draw, float parallax, float y, int order, float pivotY = 0f)
        {
            var strip = new SceneryStrip { key = key, draw = draw, parallax = parallax, y = y, order = order, pivotY = pivotY };
            strips.Add(strip);
            return strip;
        }

        public SceneryProp Prop(string key, Func<PixelCanvas> draw, float along, float y, int order, Vector2 pivot)
        {
            var prop = new SceneryProp
            {
                key = key,
                frames = new[] { draw },
                pivot = pivot,
                along = along,
                y = y,
                order = order
            };
            props.Add(prop);
            return prop;
        }
    }
}
