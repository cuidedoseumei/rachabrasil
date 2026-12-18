using UnityEngine;

namespace RachaBrasil.Game
{
    public enum HairStyle
    {
        Short,
        Long,
        Curly,
        Bald,
        Cap,
        Bun,
        Hat
    }

    public enum ShirtStyle
    {
        Plain,
        Stripes,
        /// <summary>Camisa de time / da seleção: gola e mangas de outra cor.</summary>
        Jersey,
        Tank,
        /// <summary>Colete refletivo da equipe de pista.</summary>
        Vest
    }

    /// <summary>O que a pessoa segura nas poses que mostram objeto.</summary>
    public enum PersonProp
    {
        None,
        Phone,
        Flag
    }

    /// <summary>Poses de quem está na plateia (vista de frente, olhando a pista).</summary>
    public enum CrowdPose
    {
        SitIdle,
        SitLean,
        SitClap,
        SitPhone,
        StandIdle,
        StandIdle2,
        StandClap,
        StandCheer,
        StandCheer2,
        StandFist,
        StandFilm,
        StandFlagA,
        StandFlagB
    }

    /// <summary>Poses de quem está perto da câmera, de costas (olhando a pista).</summary>
    public enum NearPose
    {
        Idle,
        HandsOnHips,
        ArmsUp,
        ArmsUp2,
        Film,
        Point,
        /// <summary>Braços cruzados (quem está encostado, de papo).</summary>
        Crossed
    }

    /// <summary>O que os braços fazem em quem é visto de lado.</summary>
    public enum SidePose
    {
        Stand,
        Gesture,
        Point,
        Phone,
        Crossed
    }

    /// <summary>A aparência de uma pessoa: pele, cabelo, roupa e o que ela carrega.</summary>
    public struct PersonLook
    {
        public Color32 skin;
        public Color32 hair;
        public HairStyle hairStyle;
        public Color32 shirt;
        public Color32 trim;
        public ShirtStyle shirtStyle;
        public Color32 pants;
        public bool shorts;
        public Color32 shoes;
        public Color32 cap;
        public PersonProp prop;
        public Color32 flagA;
        public Color32 flagB;
        /// <summary>Texto nas costas (equipe de pista), em maiúsculas.</summary>
        public string backText;

        public static readonly Color32[] Skins =
        {
            new Color32(244, 208, 176, 255),
            new Color32(226, 182, 146, 255),
            new Color32(200, 150, 110, 255),
            new Color32(168, 116, 80, 255),
            new Color32(128, 84, 56, 255),
            new Color32(92, 60, 42, 255)
        };

        private static readonly Color32[] Hairs =
        {
            new Color32(24, 20, 18, 255),
            new Color32(44, 30, 22, 255),
            new Color32(78, 52, 32, 255),
            new Color32(120, 84, 46, 255),
            new Color32(196, 156, 92, 255),
            new Color32(150, 150, 150, 255),
            new Color32(132, 48, 34, 255)
        };

        private static readonly Color32[] Shirts =
        {
            new Color32(236, 236, 230, 255), // branca
            new Color32(30, 30, 36, 255), // preta
            new Color32(250, 214, 40, 255), // amarela
            new Color32(28, 140, 70, 255), // verde
            new Color32(40, 80, 170, 255), // azul
            new Color32(200, 40, 44, 255), // vermelha
            new Color32(240, 120, 30, 255), // laranja
            new Color32(120, 120, 128, 255), // cinza
            new Color32(110, 50, 140, 255), // roxa
            new Color32(60, 170, 200, 255), // azul-claro
            new Color32(230, 120, 150, 255) // rosa
        };

        private static readonly Color32[] Pants =
        {
            new Color32(44, 62, 110, 255), // jeans
            new Color32(60, 80, 130, 255), // jeans claro
            new Color32(30, 30, 34, 255), // preta
            new Color32(150, 130, 96, 255), // bege
            new Color32(76, 84, 64, 255) // verde-oliva
        };

        private static readonly Color32[] Caps =
        {
            new Color32(200, 40, 44, 255),
            new Color32(30, 30, 36, 255),
            new Color32(236, 236, 230, 255),
            new Color32(40, 80, 170, 255),
            new Color32(250, 214, 40, 255)
        };

        /// <summary>Pessoa comum da plateia, sorteada pela semente.</summary>
        public static PersonLook Random(int seed)
        {
            var dice = new SceneryArt.Dice(seed);
            var look = new PersonLook
            {
                skin = dice.Pick(Skins),
                hair = dice.Pick(Hairs),
                shirt = dice.Pick(Shirts),
                trim = dice.Pick(Shirts),
                pants = dice.Pick(Pants),
                shorts = dice.Chance(0.35f),
                shoes = dice.Chance(0.5f) ? new Color32(236, 236, 230, 255) : new Color32(36, 34, 38, 255),
                cap = dice.Pick(Caps)
            };

            int hair = dice.Range(0, 100);
            look.hairStyle = hair < 34 ? HairStyle.Short
                : hair < 52 ? HairStyle.Long
                : hair < 64 ? HairStyle.Curly
                : hair < 72 ? HairStyle.Bald
                : hair < 92 ? HairStyle.Cap
                : HairStyle.Bun;

            int shirt = dice.Range(0, 100);
            look.shirtStyle = shirt < 58 ? ShirtStyle.Plain
                : shirt < 72 ? ShirtStyle.Stripes
                : shirt < 92 ? ShirtStyle.Jersey
                : ShirtStyle.Tank;

            // Camisa amarela da seleção, com gola verde.
            if (dice.Chance(0.12f))
            {
                look.shirt = new Color32(250, 214, 40, 255);
                look.trim = new Color32(28, 140, 70, 255);
                look.shirtStyle = ShirtStyle.Jersey;
            }

            int prop = dice.Range(0, 100);
            look.prop = prop < 22 ? PersonProp.Phone : prop < 30 ? PersonProp.Flag : PersonProp.None;
            int flag = dice.Range(0, 4);
            switch (flag)
            {
                case 0: // quadriculada
                    look.flagA = new Color32(240, 240, 236, 255);
                    look.flagB = new Color32(20, 20, 24, 255);
                    break;
                case 1: // verde e amarela
                    look.flagA = new Color32(28, 140, 70, 255);
                    look.flagB = new Color32(250, 214, 40, 255);
                    break;
                case 2:
                    look.flagA = new Color32(200, 40, 44, 255);
                    look.flagB = new Color32(240, 240, 236, 255);
                    break;
                default:
                    look.flagA = new Color32(40, 80, 170, 255);
                    look.flagB = new Color32(250, 214, 40, 255);
                    break;
            }

            return look;
        }

        /// <summary>Equipe de pista: colete refletivo com o nome da função nas costas.</summary>
        public static PersonLook Staff(int seed, Color32 vest, string backText)
        {
            PersonLook look = Random(seed);
            look.shirt = vest;
            look.trim = new Color32(230, 230, 220, 255);
            look.shirtStyle = ShirtStyle.Vest;
            look.pants = new Color32(30, 30, 36, 255);
            look.shorts = false;
            look.prop = PersonProp.None;
            look.backText = backText;
            if (look.hairStyle == HairStyle.Bun || look.hairStyle == HairStyle.Long) look.hairStyle = HairStyle.Cap;
            look.cap = new Color32(30, 30, 36, 255);
            return look;
        }

        /// <summary>A mesma pessoa vista sob outra luz (noite, fim de tarde).</summary>
        public PersonLook Lit(Color32 light)
        {
            PersonLook look = this;
            look.skin = SceneryArt.Multiply(skin, light);
            look.hair = SceneryArt.Multiply(hair, light);
            look.shirt = SceneryArt.Multiply(shirt, light);
            look.trim = SceneryArt.Multiply(trim, light);
            look.pants = SceneryArt.Multiply(pants, light);
            look.shoes = SceneryArt.Multiply(shoes, light);
            look.cap = SceneryArt.Multiply(cap, light);
            look.flagA = SceneryArt.Multiply(flagA, light);
            look.flagB = SceneryArt.Multiply(flagB, light);
            return look;
        }
    }

    /// <summary>
    /// Pessoas desenhadas por código, a 96 px/m. Na plateia (longe) a pessoa aparece de frente e
    /// menor; perto da câmera, em tamanho real e de costas, olhando a pista.
    /// </summary>
    public static class PersonArt
    {
        // ------------------------------------------------------------ plateia

        public const int CrowdWidth = 64;
        /// <summary>Meio do corpo dentro do desenho (sobra espaço à direita para a bandeira).</summary>
        public const int CrowdCenterX = 24;
        public const int CrowdHeight = 84;
        /// <summary>Altura do assento dentro do desenho da plateia (o pivô fica aqui).</summary>
        public const int CrowdSeatY = 22;
        /// <summary>Quanto a pessoa sobe ao ficar de pé (pixels).</summary>
        public const int StandRise = 15;

        private static readonly Color32 Mouth = new Color32(70, 26, 26, 255);
        private static readonly Color32 Eye = new Color32(20, 16, 16, 255);
        private static readonly Color32 PhoneBody = new Color32(26, 26, 30, 255);
        private static readonly Color32 PhoneScreen = new Color32(170, 220, 255, 255);

        public static bool IsStanding(CrowdPose pose)
        {
            return pose >= CrowdPose.StandIdle;
        }

        /// <summary>Pessoa da plateia vista de frente. Pivô: <see cref="CrowdCenterX"/>, <see cref="CrowdSeatY"/>.</summary>
        public static PixelCanvas DrawCrowd(PersonLook look, CrowdPose pose, Color32 screenLight)
        {
            var c = new PixelCanvas(CrowdWidth, CrowdHeight);
            int cx = CrowdCenterX;
            bool standing = IsStanding(pose);
            int hip = CrowdSeatY + (standing ? StandRise : 0);
            int lean = pose == CrowdPose.SitLean || pose == CrowdPose.StandIdle2 ? 1 : 0;

            // Pernas.
            if (standing)
            {
                int legTop = hip;
                int legBottom = hip - 27;
                for (int side = -1; side <= 1; side += 2)
                {
                    int x = side < 0 ? cx - 6 : cx + 1;
                    c.FillRect(x, legBottom, 5, legTop - legBottom, look.pants);
                    if (look.shorts) c.FillRect(x + 1, legBottom, 3, 15, look.skin);
                    c.FillRect(x, legBottom, 5, 2, look.shoes);
                }
            }
            else
            {
                // Sentado: as coxas vêm para a frente; o resto fica escondido pela fileira da frente.
                c.FillRect(cx - 7, hip - 6, 14, 7, look.pants);
                if (look.shorts) c.FillRect(cx - 7, hip - 6, 14, 3, look.skin);
            }

            int bodyX = cx + lean;
            DrawCrowdTorso(c, look, bodyX, hip);
            DrawCrowdArms(c, look, pose, bodyX, hip, screenLight);
            DrawCrowdHead(c, look, pose, bodyX, hip);
            if (pose == CrowdPose.StandFilm) DrawPhoneFront(c, bodyX, hip + 26, screenLight);
            SceneryArt.OutlineAll(c, 1, SceneryArt.Outline);
            return c;
        }

        private static void DrawCrowdTorso(PixelCanvas c, PersonLook look, int cx, int hip)
        {
            int top = hip + 18;
            c.FillRect(cx - 6, hip, 13, 17, look.shirt);
            c.FillRect(cx - 5, top - 1, 11, 1, look.shirt);
            switch (look.shirtStyle)
            {
                case ShirtStyle.Stripes:
                    for (int y = hip + 1; y < top - 1; y += 4) c.FillRect(cx - 6, y, 13, 2, look.trim);
                    break;
                case ShirtStyle.Jersey:
                    c.FillRect(cx - 2, top - 4, 5, 3, look.trim);
                    c.FillRect(cx - 1, top - 5, 3, 1, look.trim);
                    c.FillRect(cx - 6, top - 6, 2, 2, look.trim);
                    c.FillRect(cx + 5, top - 6, 2, 2, look.trim);
                    break;
                case ShirtStyle.Tank:
                    c.FillRect(cx - 6, top - 6, 3, 6, look.skin);
                    c.FillRect(cx + 4, top - 6, 3, 6, look.skin);
                    break;
                case ShirtStyle.Vest:
                    c.FillRect(cx - 6, hip + 5, 13, 2, look.trim);
                    c.FillRect(cx - 6, hip + 10, 13, 2, look.trim);
                    break;
            }

            // Sombra do lado direito.
            SceneryArt.ShadeRect(c, cx + 4, hip, 3, 18, 0.84f);
            // Pescoço.
            c.FillRect(cx - 1, top, 3, 2, PlaceholderArt.Shade(look.skin, 0.86f));
        }

        private static void DrawCrowdHead(PixelCanvas c, PersonLook look, CrowdPose pose, int cx, int hip)
        {
            float hy = hip + 25.5f;
            bool down = pose == CrowdPose.SitPhone;
            if (down) hy -= 1f;
            c.FillEllipse(cx + 0.5f, hy, 4.6f, 5.6f, look.skin);
            SceneryArt.ShadeRect(c, cx + 3, (int)hy - 5, 2, 11, 0.88f);

            int eyeY = Mathf.RoundToInt(hy) + (down ? -1 : 0);
            if (pose != CrowdPose.StandFilm)
            {
                c.SetPixel(cx - 1, eyeY, Eye);
                c.SetPixel(cx + 2, eyeY, Eye);
            }

            bool shouting = pose == CrowdPose.StandCheer || pose == CrowdPose.StandCheer2 || pose == CrowdPose.StandFist;
            if (shouting) c.FillRect(cx, eyeY - 3, 2, 2, Mouth);

            int top = Mathf.RoundToInt(hy + 5.6f);
            switch (look.hairStyle)
            {
                case HairStyle.Short:
                    c.FillRect(cx - 4, top - 3, 10, 3, look.hair);
                    c.FillRect(cx - 3, top, 8, 1, look.hair);
                    c.SetPixel(cx - 4, top - 4, look.hair);
                    c.SetPixel(cx + 5, top - 4, look.hair);
                    break;
                case HairStyle.Long:
                    c.FillRect(cx - 4, top - 3, 10, 3, look.hair);
                    c.FillRect(cx - 3, top, 8, 1, look.hair);
                    c.FillRect(cx - 5, top - 13, 2, 11, look.hair);
                    c.FillRect(cx + 4, top - 13, 2, 11, look.hair);
                    break;
                case HairStyle.Curly:
                    c.FillEllipse(cx + 0.5f, top - 1f, 6.4f, 4.2f, look.hair);
                    c.FillRect(cx - 5, top - 7, 2, 4, look.hair);
                    c.FillRect(cx + 4, top - 7, 2, 4, look.hair);
                    break;
                case HairStyle.Bald:
                    c.SetPixel(cx - 2, top - 2, PlaceholderArt.Shade(look.skin, 1.2f));
                    break;
                case HairStyle.Cap:
                    c.FillRect(cx - 4, top - 3, 10, 4, look.cap);
                    c.FillRect(cx - 6, top - 4, 14, 2, PlaceholderArt.Shade(look.cap, 0.8f));
                    break;
                case HairStyle.Bun:
                    c.FillRect(cx - 4, top - 3, 10, 3, look.hair);
                    c.FillRect(cx - 3, top, 8, 1, look.hair);
                    c.FillCircle(cx + 0.5f, top + 2.5f, 2.6f, look.hair);
                    break;
                case HairStyle.Hat:
                    c.FillRect(cx - 7, top - 3, 16, 2, look.cap);
                    c.FillRect(cx - 4, top - 1, 10, 4, look.cap);
                    c.FillRect(cx - 4, top, 10, 1, PlaceholderArt.Shade(look.cap, 0.7f));
                    break;
            }
        }

        private static void DrawCrowdArms(PixelCanvas c, PersonLook look, CrowdPose pose, int cx, int hip,
            Color32 screenLight)
        {
            float shoulder = hip + 15.5f;
            float leftX = cx - 7.5f;
            float rightX = cx + 8f;
            Color32 sleeve = look.shirtStyle == ShirtStyle.Tank ? look.skin : look.shirt;
            const float radius = 1.6f;

            switch (pose)
            {
                case CrowdPose.SitIdle:
                case CrowdPose.SitLean:
                case CrowdPose.StandIdle:
                case CrowdPose.StandIdle2:
                    Arm(c, leftX, shoulder, leftX - 0.5f, hip + 7f, leftX + 1f, hip + 1f, sleeve, look.skin, radius);
                    Arm(c, rightX, shoulder, rightX + 0.5f, hip + 7f, rightX - 1f, hip + 1f, sleeve, look.skin, radius);
                    break;
                case CrowdPose.SitClap:
                case CrowdPose.StandClap:
                    Arm(c, leftX, shoulder, leftX - 1f, hip + 7f, cx - 0.5f, hip + 11f, sleeve, look.skin, radius);
                    Arm(c, rightX, shoulder, rightX + 1f, hip + 7f, cx + 1.5f, hip + 11f, sleeve, look.skin, radius);
                    break;
                case CrowdPose.SitPhone:
                    Arm(c, leftX, shoulder, leftX - 0.5f, hip + 6f, cx - 1f, hip + 8f, sleeve, look.skin, radius);
                    Arm(c, rightX, shoulder, rightX + 0.5f, hip + 6f, cx + 2f, hip + 8f, sleeve, look.skin, radius);
                    c.FillRect(cx - 1, hip + 7, 4, 5, PhoneBody);
                    c.FillRect(cx, hip + 8, 2, 3, screenLight);
                    break;
                case CrowdPose.StandCheer:
                    Arm(c, leftX, shoulder, leftX - 4f, shoulder + 8f, leftX - 6f, shoulder + 17f, sleeve, look.skin, radius);
                    Arm(c, rightX, shoulder, rightX + 4f, shoulder + 8f, rightX + 6f, shoulder + 17f, sleeve, look.skin, radius);
                    break;
                case CrowdPose.StandCheer2:
                    Arm(c, leftX, shoulder, leftX - 1.5f, shoulder + 9f, leftX - 1f, shoulder + 19f, sleeve, look.skin, radius);
                    Arm(c, rightX, shoulder, rightX + 1.5f, shoulder + 9f, rightX + 1f, shoulder + 19f, sleeve, look.skin, radius);
                    break;
                case CrowdPose.StandFist:
                    Arm(c, leftX, shoulder, leftX - 0.5f, hip + 7f, leftX + 1f, hip + 1f, sleeve, look.skin, radius);
                    Arm(c, rightX, shoulder, rightX + 3f, shoulder + 8f, rightX + 2f, shoulder + 18f, sleeve, look.skin, radius);
                    c.FillCircle(rightX + 2f, shoulder + 18.5f, 2.2f, look.skin);
                    break;
                case CrowdPose.StandFilm:
                    Arm(c, leftX, shoulder, leftX - 1f, shoulder + 3f, cx - 2.5f, shoulder + 10f, sleeve, look.skin, radius);
                    Arm(c, rightX, shoulder, rightX + 1f, shoulder + 3f, cx + 3.5f, shoulder + 10f, sleeve, look.skin, radius);
                    break;
                case CrowdPose.StandFlagA:
                case CrowdPose.StandFlagB:
                    Arm(c, leftX, shoulder, leftX - 0.5f, hip + 7f, leftX + 1f, hip + 1f, sleeve, look.skin, radius);
                    Arm(c, rightX, shoulder, rightX + 3f, shoulder + 7f, rightX + 3f, shoulder + 14f, sleeve, look.skin, radius);
                    DrawFlag(c, look, Mathf.RoundToInt(rightX + 3f), Mathf.RoundToInt(shoulder + 8f), pose == CrowdPose.StandFlagB);
                    break;
            }
        }

        private static void Arm(PixelCanvas c, float sx, float sy, float ex, float ey, float hx, float hy, Color32 sleeve,
            Color32 skin, float radius)
        {
            SceneryArt.Capsule(c, sx, sy, ex, ey, radius, sleeve);
            SceneryArt.Capsule(c, ex, ey, hx, hy, radius * 0.9f, skin);
            c.FillCircle(hx, hy, radius + 0.3f, skin);
        }

        private static void DrawFlag(PixelCanvas c, PersonLook look, int poleX, int poleBottom, bool frameB)
        {
            var pole = new Color32(200, 200, 196, 255);
            int poleTop = poleBottom + 34;
            c.FillRect(poleX, poleBottom, 1, poleTop - poleBottom, pole);
            const int width = 16;
            const int height = 11;
            for (int x = 0; x < width; x++)
            {
                float phase = x / (float)width * Mathf.PI * 1.6f + (frameB ? Mathf.PI : 0f);
                int wave = Mathf.RoundToInt(Mathf.Sin(phase) * 1.6f * (x / (float)width));
                for (int y = 0; y < height; y++)
                {
                    bool checker = look.flagA.r > 230 && look.flagB.r < 40;
                    Color32 color = checker
                        ? ((x / 3 + y / 3) % 2 == 0 ? look.flagA : look.flagB)
                        : (y < height / 2 ? look.flagA : look.flagB);
                    if (!checker && look.flagA.g > 120 && look.flagB.r > 200 && look.flagA.r < 60)
                    {
                        // Verde com losango amarelo.
                        float dx = Mathf.Abs(x - width * 0.5f) / (width * 0.42f);
                        float dy = Mathf.Abs(y - height * 0.5f) / (height * 0.42f);
                        color = dx + dy < 1f ? look.flagB : look.flagA;
                    }

                    c.SetPixel(poleX + 1 + x, poleTop - height + y + wave, PlaceholderArt.Shade(color, 0.92f + (wave + 1) * 0.05f));
                }
            }
        }

        private static void DrawPhoneFront(PixelCanvas c, int cx, int y, Color32 screenLight)
        {
            // De frente vemos as costas do celular e o flash.
            c.FillRect(cx - 2, y - 1, 6, 9, PhoneBody);
            c.SetPixel(cx + 2, y + 6, new Color32(240, 240, 240, 255));
            c.SetPixel(cx - 1, y + 6, screenLight);
        }

        // ------------------------------------------------------------ perto da câmera

        public const int NearWidth = 96;
        public const int NearHeight = 236;
        /// <summary>Pés no chão dentro do desenho de perto (pivô).</summary>
        public const int NearFootY = 4;
        /// <summary>Altura do assento (px acima dos pés) de quem é desenhado sentado.</summary>
        public const int SeatPx = 38;

        /// <summary>
        /// Pessoa em tamanho real (1,70 m), de costas olhando a pista (perto da câmera) ou de frente
        /// (do outro lado da pista). Pivô: <see cref="NearWidth"/>/2, <see cref="NearFootY"/>.
        /// </summary>
        public static PixelCanvas DrawNear(PersonLook look, NearPose pose, Color32 screenLight, bool front = false,
            int heightPx = 164, bool sit = false)
        {
            var c = new PixelCanvas(NearWidth, NearHeight);
            int cx = NearWidth / 2;
            float k = heightPx / 164f;
            int foot = NearFootY;
            int hip = foot + Mathf.RoundToInt((sit ? SeatPx + 6 : 80) * k);
            int shoulder = hip + Mathf.RoundToInt(48 * k);
            int headY = shoulder + Mathf.RoundToInt(16 * k);
            Color32 shadow = PlaceholderArt.Shade(look.pants, 0.78f);

            // Pernas e tênis.
            int legW = Mathf.RoundToInt(15 * k);
            for (int side = -1; sit && side <= 1; side += 2)
            {
                // Sentado, de frente: canela em pé, joelho e a coxa encurtada vindo para a câmera.
                int x = side < 0 ? cx - legW - 5 : cx + 5;
                int knee = hip - 4;
                c.FillRect(x, foot + 6, legW, knee - foot - 6, look.shorts ? look.skin : look.pants);
                SceneryArt.ShadeRect(c, x + legW - 4, foot + 6, 3, knee - foot - 6, 0.86f);
                c.FillRect(x - 1, knee - 12, legW + 2, 16, look.pants);
                c.FillRect(x - 1, knee - 12, legW + 2, 3, shadow);
                c.FillRect(x - 1, foot, legW + 3, 7, look.shoes);
                c.FillRect(x - 1, foot, legW + 3, 2, PlaceholderArt.Shade(look.shoes, 0.6f));
            }

            for (int side = -1; !sit && side <= 1; side += 2)
            {
                int x = side < 0 ? cx - legW - 1 : cx + 1;
                c.FillRect(x, foot + 6, legW, hip - foot - 6 + 2, look.pants);
                if (look.shorts)
                {
                    c.FillRect(x + 1, foot + 6, legW - 2, Mathf.RoundToInt(48 * k), look.skin);
                    SceneryArt.ShadeRect(c, x + legW - 4, foot + 6, 3, Mathf.RoundToInt(48 * k), 0.86f);
                }
                else
                {
                    c.FillRect(x + legW - 3, foot + 6, 2, hip - foot - 8, shadow);
                }

                c.FillRect(x - 1, foot, legW + 3, 7, look.shoes);
                c.FillRect(x - 1, foot, legW + 3, 2, PlaceholderArt.Shade(look.shoes, 0.6f));
            }

            // Tronco (de costas).
            int torsoW = Mathf.RoundToInt(40 * k);
            int torsoX = cx - torsoW / 2;
            c.FillRect(torsoX, hip - 4, torsoW, shoulder - hip + 4, look.shirt);
            c.FillRect(torsoX + 3, shoulder, torsoW - 6, 3, look.shirt);
            switch (look.shirtStyle)
            {
                case ShirtStyle.Stripes:
                    for (int y = hip; y < shoulder; y += 10) c.FillRect(torsoX, y, torsoW, 4, look.trim);
                    break;
                case ShirtStyle.Jersey:
                    if (front)
                    {
                        c.FillPolygon(look.trim, cx - 9, shoulder + 3, cx + 9, shoulder + 3, cx, shoulder - 10);
                        c.FillPolygon(look.shirt, cx - 5, shoulder + 3, cx + 5, shoulder + 3, cx, shoulder - 5);
                        c.FillRect(torsoX + 6, hip + 26, 8, 8, look.trim);
                    }
                    else
                    {
                        c.FillRect(torsoX + torsoW / 2 - 7, shoulder - 1, 14, 4, look.trim);
                        PixelFont.DrawCentered(c, (10 + (look.skin.r + look.shirt.g) % 9).ToString(), cx, hip + 16, look.trim, 2);
                    }

                    break;
                case ShirtStyle.Tank:
                    c.FillRect(torsoX, shoulder - 14, 8, 17, look.skin);
                    c.FillRect(torsoX + torsoW - 8, shoulder - 14, 8, 17, look.skin);
                    break;
                case ShirtStyle.Vest:
                    c.FillRect(torsoX, hip + 8, torsoW, 4, look.trim);
                    c.FillRect(torsoX, hip + 30, torsoW, 4, look.trim);
                    if (!front && !string.IsNullOrEmpty(look.backText))
                    {
                        int spacing = PixelFont.Measure(look.backText) > torsoW - 4 ? 0 : 1;
                        PixelFont.DrawCentered(c, look.backText, cx, hip + 17, new Color32(20, 20, 24, 255), 1, spacing);
                    }
                    break;
            }

            // Cinto e dobra da camisa.
            c.FillRect(torsoX + 1, hip - 4, torsoW - 2, 2, PlaceholderArt.Shade(look.shirt, 0.8f));
            SceneryArt.ShadeRect(c, torsoX + torsoW - 6, hip - 4, 6, shoulder - hip + 7, 0.84f);

            // Pescoço e cabeça (vista de trás: cabelo, orelhas).
            c.FillRect(cx - 5, shoulder, 10, 8, PlaceholderArt.Shade(look.skin, 0.88f));
            float hx = cx;
            float hy = headY + 11 * k;
            c.FillEllipse(hx, hy, 11.5f * k, 13f * k, look.skin);
            c.FillRect(Mathf.RoundToInt(hx - 13.5f * k), Mathf.RoundToInt(hy - 3), 3, 6, look.skin);
            c.FillRect(Mathf.RoundToInt(hx + 10.5f * k), Mathf.RoundToInt(hy - 3), 3, 6, look.skin);
            DrawNearHair(c, look, hx, hy, k * 1.15f);
            if (front) DrawNearFace(c, look, pose, hx, hy, k);

            DrawNearArms(c, look, pose, cx, hip, shoulder, torsoW, k, screenLight, front);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Rosto por cima do cabelo desenhado de trás: sobra a franja e os lados.</summary>
        private static void DrawNearFace(PixelCanvas c, PersonLook look, NearPose pose, float hx, float hy, float k)
        {
            float faceTop = look.hairStyle == HairStyle.Bald ? 13f : look.hairStyle == HairStyle.Cap ? 5f : 7f;
            for (int y = Mathf.FloorToInt(hy - 13f * k); y <= Mathf.CeilToInt(hy + faceTop * k); y++)
            {
                for (int x = Mathf.FloorToInt(hx - 11f * k); x <= Mathf.CeilToInt(hx + 11f * k); x++)
                {
                    float dx = (x + 0.5f - hx) / (10f * k);
                    float dy = (y + 0.5f - (hy - 1f)) / (12.5f * k);
                    if (dx * dx + dy * dy > 1f) continue;
                    c.SetPixel(x, y, x > hx + 5f * k ? PlaceholderArt.Shade(look.skin, 0.9f) : look.skin);
                }
            }

            if (look.hairStyle == HairStyle.Cap)
                c.FillRect(Mathf.RoundToInt(hx - 13f * k), Mathf.RoundToInt(hy + 4f * k), Mathf.RoundToInt(26f * k), 4,
                    PlaceholderArt.Shade(look.cap, 0.7f));

            int ey = Mathf.RoundToInt(hy);
            int ex = Mathf.RoundToInt(hx);
            c.FillRect(ex - 6, ey, 3, 3, Eye);
            c.FillRect(ex + 3, ey, 3, 3, Eye);
            c.FillRect(ex - 7, ey + 4, 5, 2, PlaceholderArt.Shade(look.hair, 0.9f));
            c.FillRect(ex + 2, ey + 4, 5, 2, PlaceholderArt.Shade(look.hair, 0.9f));
            c.FillRect(ex, ey - 5, 2, 4, PlaceholderArt.Shade(look.skin, 0.8f));
            bool shouting = pose == NearPose.ArmsUp || pose == NearPose.ArmsUp2 || pose == NearPose.Point;
            if (shouting) c.FillRect(ex - 3, ey - 12, 6, 5, Mouth);
            else c.FillRect(ex - 3, ey - 10, 6, 2, PlaceholderArt.Shade(look.skin, 0.7f));
        }

        private static void DrawNearHair(PixelCanvas c, PersonLook look, float hx, float hy, float k)
        {
            switch (look.hairStyle)
            {
                case HairStyle.Short:
                    c.FillEllipse(hx, hy + 2, 10.5f * k, 10.5f * k, look.hair);
                    c.FillRect(Mathf.RoundToInt(hx - 9 * k), Mathf.RoundToInt(hy - 8 * k), Mathf.RoundToInt(18 * k), 6,
                        PlaceholderArt.Shade(look.hair, 0.85f));
                    break;
                case HairStyle.Long:
                    c.FillEllipse(hx, hy + 2, 11f * k, 11f * k, look.hair);
                    c.FillRect(Mathf.RoundToInt(hx - 11 * k), Mathf.RoundToInt(hy - 26 * k), Mathf.RoundToInt(22 * k),
                        Mathf.RoundToInt(28 * k), look.hair);
                    break;
                case HairStyle.Curly:
                    c.FillEllipse(hx, hy + 2, 14f * k, 13f * k, look.hair);
                    for (int i = 0; i < 14; i++)
                    {
                        float a = i / 14f * Mathf.PI * 2f;
                        c.FillCircle(hx + Mathf.Cos(a) * 13f * k, hy + 2 + Mathf.Sin(a) * 12f * k, 2.4f,
                            PlaceholderArt.Shade(look.hair, 1.15f));
                    }

                    break;
                case HairStyle.Bald:
                    c.FillRect(Mathf.RoundToInt(hx - 4), Mathf.RoundToInt(hy + 6), 4, 2, PlaceholderArt.Shade(look.skin, 1.18f));
                    break;
                case HairStyle.Cap:
                    c.FillEllipse(hx, hy + 4, 11f * k, 9.5f * k, look.cap);
                    c.FillRect(Mathf.RoundToInt(hx - 5), Mathf.RoundToInt(hy - 2), 10, 3, PlaceholderArt.Shade(look.cap, 0.7f));
                    c.FillRect(Mathf.RoundToInt(hx - 10 * k), Mathf.RoundToInt(hy - 6 * k), Mathf.RoundToInt(20 * k), 3, look.hair);
                    break;
                case HairStyle.Bun:
                    c.FillEllipse(hx, hy + 2, 10.5f * k, 10.5f * k, look.hair);
                    c.FillCircle(hx, hy + 6 * k, 5f * k, PlaceholderArt.Shade(look.hair, 0.8f));
                    break;
                case HairStyle.Hat:
                    c.FillRect(Mathf.RoundToInt(hx - 18 * k), Mathf.RoundToInt(hy + 4 * k), Mathf.RoundToInt(36 * k), 4, look.cap);
                    c.FillRect(Mathf.RoundToInt(hx - 10 * k), Mathf.RoundToInt(hy + 6 * k), Mathf.RoundToInt(20 * k),
                        Mathf.RoundToInt(10 * k), look.cap);
                    break;
            }
        }

        private static void DrawNearArms(PixelCanvas c, PersonLook look, NearPose pose, int cx, int hip, int shoulder,
            int torsoW, float k, Color32 screenLight, bool front)
        {
            float r = 4.6f * k;
            float lx = cx - torsoW / 2f - 2f;
            float rx = cx + torsoW / 2f + 2f;
            float sy = shoulder - 4f;
            Color32 sleeve = look.shirtStyle == ShirtStyle.Tank ? look.skin : look.shirt;
            float upper = 30f * k;
            float fore = 30f * k;

            switch (pose)
            {
                case NearPose.Idle:
                    NearArm(c, lx, sy, lx - 2f, sy - upper, lx - 1f, sy - upper - fore, sleeve, look.skin, r);
                    NearArm(c, rx, sy, rx + 2f, sy - upper, rx + 1f, sy - upper - fore, sleeve, look.skin, r);
                    break;
                case NearPose.HandsOnHips:
                    NearArm(c, lx, sy, lx - 12f * k, sy - upper * 0.8f, lx + 4f, hip + 4f, sleeve, look.skin, r);
                    NearArm(c, rx, sy, rx + 12f * k, sy - upper * 0.8f, rx - 4f, hip + 4f, sleeve, look.skin, r);
                    break;
                case NearPose.ArmsUp:
                    NearArm(c, lx, sy, lx - 12f * k, sy + upper * 0.85f, lx - 18f * k, sy + upper + fore * 0.85f, sleeve, look.skin, r);
                    NearArm(c, rx, sy, rx + 12f * k, sy + upper * 0.85f, rx + 18f * k, sy + upper + fore * 0.85f, sleeve, look.skin, r);
                    break;
                case NearPose.ArmsUp2:
                    NearArm(c, lx, sy, lx - 4f * k, sy + upper, lx - 2f * k, sy + upper + fore, sleeve, look.skin, r);
                    NearArm(c, rx, sy, rx + 4f * k, sy + upper, rx + 2f * k, sy + upper + fore, sleeve, look.skin, r);
                    break;
                case NearPose.Point:
                    NearArm(c, lx, sy, lx - 2f, sy - upper, lx - 1f, sy - upper - fore, sleeve, look.skin, r);
                    NearArm(c, rx, sy, rx + upper * 0.9f, sy + 8f * k, rx + upper * 0.9f + fore * 0.8f, sy + 14f * k, sleeve,
                        look.skin, r);
                    break;
                case NearPose.Crossed:
                    NearArm(c, lx, sy, lx - 3f, sy - upper * 0.9f, cx + 9f * k, sy - upper * 0.78f, sleeve, look.skin, r);
                    NearArm(c, rx, sy, rx + 3f, sy - upper * 0.9f, cx - 9f * k, sy - upper * 0.98f, sleeve, look.skin, r);
                    break;
                case NearPose.Film:
                {
                    // Celular erguido: de costas, a gente vê a tela acesa.
                    float px = cx + 6f;
                    float py = shoulder + 40f * k;
                    NearArm(c, lx, sy, lx + 2f, sy + upper * 0.7f, px - 9f, py - 6f, sleeve, look.skin, r);
                    NearArm(c, rx, sy, rx + 4f, sy + upper * 0.7f, px + 9f, py - 6f, sleeve, look.skin, r);
                    int phoneX = Mathf.RoundToInt(px - 9);
                    int phoneY = Mathf.RoundToInt(py - 8);
                    c.FillRect(phoneX, phoneY, 18, 28, PhoneBody);
                    if (front)
                    {
                        // De frente: as costas do celular, com a câmera.
                        c.FillRect(phoneX + 3, phoneY + 19, 6, 6, new Color32(60, 60, 70, 255));
                        c.FillRect(phoneX + 11, phoneY + 21, 3, 3, new Color32(250, 250, 230, 255));
                        break;
                    }

                    c.FillRect(phoneX + 2, phoneY + 3, 14, 22, screenLight);
                    // Na tela, a pista que ele está filmando.
                    c.FillRect(phoneX + 2, phoneY + 3, 14, 7, PlaceholderArt.Shade(screenLight, 0.55f));
                    c.FillRect(phoneX + 4, phoneY + 9, 8, 4, PlaceholderArt.Shade(screenLight, 0.35f));
                    break;
                }
            }
        }

        private static void NearArm(PixelCanvas c, float sx, float sy, float ex, float ey, float hx, float hy, Color32 sleeve,
            Color32 skin, float radius)
        {
            SceneryArt.Capsule(c, sx, sy, ex, ey, radius, sleeve);
            SceneryArt.Capsule(c, ex, ey, hx, hy, radius * 0.85f, skin);
            c.FillCircle(hx, hy, radius + 0.6f, skin);
        }

        // ------------------------------------------------------------ de lado

        /// <summary>
        /// Pessoa em tamanho real vista de perfil, olhando para a direita (ou para a esquerda com
        /// <paramref name="faceLeft"/>). Com <paramref name="lean"/> ela está encostada em algo que
        /// fica atrás dela (um carro): quadril para trás, pés à frente. Mesmo tamanho e pivô de
        /// <see cref="DrawNear"/>; encostada, o quadril fica 10 px atrás do pivô.
        /// </summary>
        public static PixelCanvas DrawSide(PersonLook look, SidePose pose, Color32 screenLight, bool faceLeft = false,
            bool lean = false, bool sit = false)
        {
            var c = new PixelCanvas(NearWidth, NearHeight);
            int cx = NearWidth / 2;
            int foot = NearFootY;
            int hipX = lean ? cx - 10 : sit ? cx - 8 : cx;
            int hip = foot + (lean ? 77 : sit ? SeatPx + 7 : 80);
            int shX = lean ? hipX - 4 : sit ? hipX - 3 : hipX;
            int shoulder = hip + 48;
            Color32 farPants = PlaceholderArt.Shade(look.pants, 0.74f);
            Color32 farSkin = PlaceholderArt.Shade(look.skin, 0.8f);
            Color32 sleeve = look.shirtStyle == ShirtStyle.Tank ? look.skin : look.shirt;
            Color32 farSleeve = PlaceholderArt.Shade(sleeve, 0.78f);

            // Pernas: a de trás primeiro, mais escura.
            float nearFootX = lean ? cx + 5 : hipX - 2;
            float farFootX = lean ? cx + 12 : hipX + 5;
            if (sit) SideSeatLeg(c, look, hipX + 2, hip, 3, foot, farPants, farSkin, PlaceholderArt.Shade(look.shoes, 0.75f));
            else SideLeg(c, look, hipX + 2, hip, farFootX, foot, farPants, farSkin, PlaceholderArt.Shade(look.shoes, 0.75f));

            // Braço de trás, por baixo do tronco.
            float sx = shX + 1;
            float sy = shoulder - 6;
            switch (pose)
            {
                case SidePose.Crossed:
                    NearArm(c, sx + 2, sy, sx + 7, sy - 27, sx + 17, sy - 31, farSleeve, farSkin, 4.4f);
                    break;
                case SidePose.Phone:
                    NearArm(c, sx + 2, sy, sx + 5, sy - 28, sx + 16, sy - 12, farSleeve, farSkin, 4.4f);
                    break;
                default:
                    if (sit) NearArm(c, sx + 2, sy, sx + 6, sy - 27, sx + 22, sy - 38, farSleeve, farSkin, 4.4f);
                    else NearArm(c, sx + 2, sy, sx + 5, sy - 29, sx + 8, sy - 56, farSleeve, farSkin, 4.4f);
                    break;
            }

            if (sit) SideSeatLeg(c, look, hipX - 1, hip, 0, foot, look.pants, look.skin, look.shoes);
            else SideLeg(c, look, hipX - 1, hip, nearFootX, foot, look.pants, look.skin, look.shoes);

            // Tronco.
            SceneryArt.Capsule(c, hipX, hip + 7, shX, shoulder - 11, 12f, look.shirt);
            c.FillRect(hipX - 11, hip - 3, 23, 10, look.shirt);
            int bandX = Mathf.Min(hipX, shX) - 16;
            switch (look.shirtStyle)
            {
                case ShirtStyle.Stripes:
                    for (int y = hip; y < shoulder; y += 10) Recolor(c, bandX, y, 34, 4, look.shirt, look.trim);
                    break;
                case ShirtStyle.Jersey:
                    Recolor(c, bandX, shoulder - 3, 34, 4, look.shirt, look.trim);
                    Recolor(c, shX - 2, hip - 3, 4, 44, look.shirt, look.trim);
                    break;
                case ShirtStyle.Vest:
                    Recolor(c, bandX, hip + 8, 34, 4, look.shirt, look.trim);
                    Recolor(c, bandX, hip + 30, 34, 4, look.shirt, look.trim);
                    break;
            }

            Recolor(c, bandX, hip - 3, 34, 2, look.shirt, PlaceholderArt.Shade(look.shirt, 0.8f));

            // Pescoço e cabeça de perfil.
            c.FillRect(shX - 2, shoulder - 1, 9, 9, PlaceholderArt.Shade(look.skin, 0.88f));
            float hx = shX + 3;
            float hy = shoulder + 27;
            c.FillEllipse(hx, hy, 11.5f, 13f, look.skin);
            c.FillRect(Mathf.RoundToInt(hx + 10), Mathf.RoundToInt(hy - 4), 4, 5, look.skin); // nariz
            c.FillRect(Mathf.RoundToInt(hx + 8), Mathf.RoundToInt(hy - 11), 3, 4, look.skin); // queixo
            c.FillRect(Mathf.RoundToInt(hx - 3), Mathf.RoundToInt(hy - 3), 3, 6, PlaceholderArt.Shade(look.skin, 0.82f)); // orelha
            DrawSideHair(c, look, hx, hy);
            int ex = Mathf.RoundToInt(hx);
            int ey = Mathf.RoundToInt(hy);
            c.FillRect(ex + 5, ey, 3, 3, Eye);
            c.FillRect(ex + 4, ey + 4, 6, 2, PlaceholderArt.Shade(look.hair, 0.9f));
            bool talking = pose == SidePose.Gesture || pose == SidePose.Point;
            if (talking) c.FillRect(ex + 6, ey - 10, 5, 4, Mouth);
            else c.FillRect(ex + 6, ey - 8, 5, 2, PlaceholderArt.Shade(look.skin, 0.7f));

            // Braço da frente, por cima do tronco.
            switch (pose)
            {
                case SidePose.Stand:
                    // Sentado, a mão descansa na coxa.
                    if (sit) NearArm(c, sx, sy, sx + 1, sy - 28, sx + 19, sy - 40, sleeve, look.skin, 4.6f);
                    else NearArm(c, sx, sy, sx - 1, sy - 30, sx + 2, sy - 58, sleeve, look.skin, 4.6f);
                    break;
                case SidePose.Gesture:
                    NearArm(c, sx, sy, sx + 4, sy - 28, sx + 25, sy - 13, sleeve, look.skin, 4.6f);
                    break;
                case SidePose.Point:
                    NearArm(c, sx, sy, sx + 20, sy - 9, sx + 40, sy - 2, sleeve, look.skin, 4.6f);
                    break;
                case SidePose.Phone:
                {
                    float px = sx + 19;
                    float py = sy - 8;
                    NearArm(c, sx, sy, sx + 2, sy - 28, px, py, sleeve, look.skin, 4.6f);
                    c.FillRect(Mathf.RoundToInt(px) + 1, Mathf.RoundToInt(py) - 1, 4, 17, PhoneBody);
                    c.FillRect(Mathf.RoundToInt(px), Mathf.RoundToInt(py) + 1, 2, 13, screenLight);
                    break;
                }
                case SidePose.Crossed:
                    NearArm(c, sx, sy, sx + 2, sy - 28, sx + 17, sy - 24, sleeve, look.skin, 4.6f);
                    break;
            }

            if (faceLeft) MirrorX(c);
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        private static void SideLeg(PixelCanvas c, PersonLook look, float hipX, float hipY, float footX, int foot, Color32 pants,
            Color32 skin, Color32 shoes)
        {
            float ankleY = foot + 8;
            if (look.shorts)
            {
                float kx = Mathf.Lerp(hipX, footX, 0.45f);
                float ky = Mathf.Lerp(hipY, ankleY, 0.45f);
                SceneryArt.Capsule(c, kx, ky, footX, ankleY, 5.6f, skin);
                SceneryArt.Capsule(c, hipX, hipY, kx, ky, 7.2f, pants);
            }
            else
            {
                SceneryArt.Capsule(c, hipX, hipY, footX, ankleY, 7f, pants);
            }

            int fx = Mathf.RoundToInt(footX);
            c.FillRect(fx - 7, foot, 20, 7, shoes);
            c.FillRect(fx - 7, foot, 20, 2, PlaceholderArt.Shade(shoes, 0.6f));
        }

        /// <summary>Perna de quem está sentado de lado: coxa deitada para a frente, canela em pé.</summary>
        private static void SideSeatLeg(PixelCanvas c, PersonLook look, float hipX, float hipY, float shift, int foot, Color32 pants,
            Color32 skin, Color32 shoes)
        {
            float kneeX = hipX + 30 + shift;
            float kneeY = hipY + 1;
            float footX = kneeX + 2;
            SceneryArt.Capsule(c, kneeX, kneeY, footX, foot + 8, look.shorts ? 5.6f : 6.4f, look.shorts ? skin : pants);
            SceneryArt.Capsule(c, hipX, hipY, kneeX, kneeY, 7.2f, pants);
            int fx = Mathf.RoundToInt(footX);
            c.FillRect(fx - 7, foot, 20, 7, shoes);
            c.FillRect(fx - 7, foot, 20, 2, PlaceholderArt.Shade(shoes, 0.6f));
        }

        private static void DrawSideHair(PixelCanvas c, PersonLook look, float hx, float hy)
        {
            HairStyle style = look.hairStyle;
            if (style == HairStyle.Bald) return;
            bool cap = style == HairStyle.Cap;
            float rx = style == HairStyle.Curly ? 15f : 12.6f;
            float ry = style == HairStyle.Curly ? 16f : 14.2f;
            for (int y = Mathf.FloorToInt(hy - ry); y <= Mathf.CeilToInt(hy + ry + 1); y++)
            {
                for (int x = Mathf.FloorToInt(hx - rx - 1); x <= Mathf.CeilToInt(hx + rx); x++)
                {
                    float dx = x + 0.5f - hx;
                    float dy = y + 0.5f - (hy + 1f);
                    if (dx * dx / (rx * rx) + dy * dy / (ry * ry) > 1f) continue;
                    bool top = dy > 6f && dx < 10f;
                    bool back = dx < -4f && dy > -7f;
                    if (cap)
                    {
                        if (dy > 4f) c.SetPixel(x, y, look.cap);
                        else if (back) c.SetPixel(x, y, look.hair);
                    }
                    else if (style == HairStyle.Hat)
                    {
                        if (back && dy < 5f) c.SetPixel(x, y, look.hair);
                    }
                    else if (top || back)
                    {
                        c.SetPixel(x, y, look.hair);
                    }
                }
            }

            int ix = Mathf.RoundToInt(hx);
            int iy = Mathf.RoundToInt(hy);
            switch (style)
            {
                case HairStyle.Long:
                    c.FillRect(ix - 14, iy - 26, 9, 30, look.hair);
                    break;
                case HairStyle.Curly:
                    for (int i = 0; i < 9; i++)
                    {
                        float a = Mathf.Lerp(0.25f, 1.25f, i / 8f) * Mathf.PI;
                        c.FillCircle(hx + Mathf.Cos(a) * 14f, hy + 2 + Mathf.Sin(a) * 14f, 2.6f, PlaceholderArt.Shade(look.hair, 1.15f));
                    }

                    break;
                case HairStyle.Bun:
                    c.FillCircle(hx - 13, hy + 7, 5f, PlaceholderArt.Shade(look.hair, 0.8f));
                    break;
                case HairStyle.Cap:
                    c.FillRect(ix + 7, iy + 5, 14, 3, PlaceholderArt.Shade(look.cap, 0.7f));
                    break;
                case HairStyle.Hat:
                    c.FillRect(ix - 11, iy + 6, 22, 11, look.cap);
                    c.FillRect(ix - 19, iy + 4, 38, 4, look.cap);
                    c.FillRect(ix - 11, iy + 8, 22, 2, PlaceholderArt.Shade(look.cap, 0.7f));
                    break;
            }
        }

        /// <summary>Troca uma cor por outra dentro de um retângulo (listras e faixas por cima da roupa já desenhada).</summary>
        private static void Recolor(PixelCanvas c, int x0, int y0, int width, int height, Color32 from, Color32 to)
        {
            for (int y = Mathf.Max(0, y0); y < Mathf.Min(c.Height, y0 + height); y++)
            {
                for (int x = Mathf.Max(0, x0); x < Mathf.Min(c.Width, x0 + width); x++)
                {
                    Color32 p = c.Pixels[y * c.Width + x];
                    if (p.a == from.a && p.r == from.r && p.g == from.g && p.b == from.b) c.Pixels[y * c.Width + x] = to;
                }
            }
        }

        private static void MirrorX(PixelCanvas c)
        {
            for (int y = 0; y < c.Height; y++)
            {
                int row = y * c.Width;
                for (int x = 0; x < c.Width / 2; x++)
                {
                    Color32 t = c.Pixels[row + x];
                    c.Pixels[row + x] = c.Pixels[row + c.Width - 1 - x];
                    c.Pixels[row + c.Width - 1 - x] = t;
                }
            }
        }

        // ------------------------------------------------------------ equipe

        /// <summary>Fotógrafo agachado de lado, com a lente virada para a esquerda (para onde vêm os carros).</summary>
        public static PixelCanvas DrawPhotographer(PersonLook look, bool flash)
        {
            var c = new PixelCanvas(120, 140);
            const int foot = 4;
            var lens = new Color32(30, 30, 34, 255);
            // Perna de trás ajoelhada e a da frente dobrada.
            SceneryArt.Capsule(c, 74, foot + 6, 50, foot + 6, 7f, look.pants);
            SceneryArt.Capsule(c, 74, foot + 6, 70, foot + 44, 8f, look.pants);
            SceneryArt.Capsule(c, 50, foot + 8, 52, foot + 40, 7.5f, PlaceholderArt.Shade(look.pants, 0.86f));
            SceneryArt.Capsule(c, 52, foot + 40, 72, foot + 44, 8f, PlaceholderArt.Shade(look.pants, 0.86f));
            c.FillRect(40, foot, 16, 7, look.shoes);
            c.FillRect(78, foot, 14, 6, look.shoes);
            // Tronco inclinado para a frente.
            c.FillPolygon(look.shirt, 62, foot + 40, 86, foot + 44, 76, foot + 88, 52, foot + 84);
            if (look.shirtStyle == ShirtStyle.Vest)
            {
                SceneryArt.Capsule(c, 60, foot + 56, 82, foot + 60, 1.6f, look.trim);
                SceneryArt.Capsule(c, 57, foot + 70, 79, foot + 74, 1.6f, look.trim);
            }

            // Cabeça colada na câmera.
            c.FillCircle(60, foot + 98, 11f, look.skin);
            c.FillEllipse(64, foot + 103, 11f, 8f, look.hairStyle == HairStyle.Cap ? look.cap : look.hair);
            if (look.hairStyle == HairStyle.Cap) c.FillRect(40, foot + 101, 14, 3, PlaceholderArt.Shade(look.cap, 0.7f));
            // Braços segurando a câmera.
            SceneryArt.Capsule(c, 64, foot + 80, 46, foot + 76, 4.4f, look.shirt);
            SceneryArt.Capsule(c, 46, foot + 76, 34, foot + 92, 4f, look.skin);
            // Câmera e a lente comprida.
            c.FillRect(36, foot + 88, 18, 16, lens);
            c.FillRect(8, foot + 90, 30, 11, PlaceholderArt.Shade(lens, 1.3f));
            c.FillRect(6, foot + 89, 6, 13, lens);
            c.FillRect(18, foot + 90, 3, 11, new Color32(200, 40, 44, 255));
            c.FillRect(40, foot + 104, 8, 4, lens);
            if (flash) c.FillRect(41, foot + 104, 6, 3, new Color32(255, 255, 240, 255));
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }

        /// <summary>Largador de No Prep, de lado, com a lanterna erguida (as luzes são sprites à parte).</summary>
        public static PixelCanvas DrawFlagman(PersonLook look)
        {
            var c = new PixelCanvas(80, 196);
            const int foot = 4;
            const int cx = 40;
            // Pernas de lado, um pé à frente.
            SceneryArt.Capsule(c, cx - 4, foot + 6, cx - 2, foot + 84, 7.4f, look.pants);
            SceneryArt.Capsule(c, cx + 8, foot + 6, cx + 2, foot + 84, 7.4f, PlaceholderArt.Shade(look.pants, 0.86f));
            c.FillRect(cx - 14, foot, 20, 7, look.shoes);
            c.FillRect(cx + 2, foot, 20, 7, PlaceholderArt.Shade(look.shoes, 0.85f));
            // Tronco.
            c.FillRect(cx - 12, foot + 82, 24, 50, look.shirt);
            SceneryArt.ShadeRect(c, cx + 6, foot + 82, 6, 50, 0.84f);
            // Cabeça de perfil (olhando para a esquerda, para os carros).
            c.FillRect(cx - 4, foot + 130, 9, 8, PlaceholderArt.Shade(look.skin, 0.88f));
            c.FillCircle(cx, foot + 148, 11f, look.skin);
            c.FillRect(cx - 13, foot + 144, 4, 4, look.skin); // nariz
            c.SetPixel(cx - 6, foot + 151, Eye);
            c.SetPixel(cx - 7, foot + 151, Eye);
            c.FillEllipse(cx + 3, foot + 154, 10f, 7f, look.hairStyle == HairStyle.Cap ? look.cap : look.hair);
            if (look.hairStyle == HairStyle.Cap) c.FillRect(cx - 18, foot + 151, 14, 3, PlaceholderArt.Shade(look.cap, 0.7f));
            // Braço de trás para baixo; o da frente erguido segurando a lanterna.
            SceneryArt.Capsule(c, cx + 4, foot + 126, cx + 6, foot + 92, 4.4f, PlaceholderArt.Shade(look.shirt, 0.86f));
            SceneryArt.Capsule(c, cx - 2, foot + 126, cx - 14, foot + 152, 4.6f, look.shirt);
            SceneryArt.Capsule(c, cx - 14, foot + 152, cx - 14, foot + 174, 4f, look.skin);
            c.FillRect(cx - 20, foot + 174, 12, 10, new Color32(60, 60, 68, 255));
            c.FillRect(cx - 21, foot + 182, 14, 3, new Color32(110, 110, 118, 255));
            SceneryArt.OutlineAll(c, 2, SceneryArt.Outline);
            return c;
        }
    }
}
