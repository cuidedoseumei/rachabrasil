using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Em que ponto da puxada o carro está (manda na fumaça, no tremor e nos estouros).</summary>
    public enum DynoPhase
    {
        Idle,
        Pull,
        Limiter,
        Coast
    }

    /// <summary>
    /// A cena do dinamômetro: a oficina ao fundo, o carro preso por cintas, as rodas de tração em
    /// cima dos rolos (as outras com calço), o carro tremendo, fumaça e estouro no escapamento e um
    /// ventilador na frente. O carro é a mesma arte da corrida (<see cref="PlaceholderArt.CreateCarSide"/>).
    ///
    /// A cena ocupa só o retângulo que a tela der para ela (<see cref="Draw"/>): quem chama põe o
    /// gráfico e os números fora dele, e o carro nunca fica por baixo de painel.
    /// O cenário é pintado em pixels a meia resolução, como o gráfico.
    /// </summary>
    public sealed class DynoStage
    {
        /// <summary>Um pixel do cenário vale 2 px da tela virtual.</summary>
        private const float Texel = 2f;

        private static readonly Color32 Clear = new Color32(0, 0, 0, 0);

        /// <summary>
        /// Dinamômetro 4x4 embutido no chão, como os nacionais: dois rolos pretos debaixo de cada roda
        /// (o pneu assenta entre eles), tampas de chapa xadrez vermelha rentes ao piso e grade preta de
        /// ripas entre os eixos. Os conjuntos de trás e da frente são ligados por um cardã; o da frente
        /// anda num trilho para acertar o entre-eixos.
        /// </summary>
        private const float RollerRadiusM = 0.135f;
        /// <summary>Meia distância entre os dois rolos de uma roda (m), de centro a centro.</summary>
        private const float RollerHalfGapM = 0.2f;
        /// <summary>Quanto do rolo sobe acima da tampa (fração do raio dele).</summary>
        private const float RollerProud = 0.4f;
        /// <summary>Fundo do fosso abaixo dos rolos (m): mancais, cardã e trilho.</summary>
        private const float PitBelowRollersM = 0.32f;

        private readonly CarSideArt art;

        private Texture2D background;
        private string backgroundKey;
        private Texture2D roller;
        private Texture2D puff;
        private Texture2D fanBlades;
        private Texture2D fanCage;

        private float time;
        private float wheelAngle;
        private float rollerAngle;
        private float fanAngle;
        private float speedKmh;
        private float coastTime;
        private DynoPhase phase = DynoPhase.Idle;
        private readonly List<Puff> puffs = new List<Puff>();
        /// <summary>Jato da purga do nitro, saindo da frente do carro (deslocamento em texels).</summary>
        private readonly List<Puff> purge = new List<Puff>();
        private float purgeDebt;

        /// <summary>O kit de nitro está fazendo a purga (antes da puxada com nitro).</summary>
        public bool Purging { get; set; }

        /// <summary>O nitro está aberto agora: chama azul no escapamento e mais fumaça.</summary>
        public bool NitroOpen { get; set; }
        private readonly System.Random random = new System.Random(7);
        private float spawnDebt;

        private struct Puff
        {
            /// <summary>Posição a partir da ponta do escapamento, em pixels do cenário.</summary>
            public Vector2 offset;
            public Vector2 velocity;
            public float life;
            public float max;
            public float size;
        }

        public DynoStage(CarBuild build, DrivetrainType drive)
        {
            // Os rolos da frente e de trás são ligados: as quatro rodas giram, qualquer que seja a tração.
            art = PlaceholderArt.CreateCarSide(build.car, build.TireType == TireType.Slick, build.PaintColor);
        }

        public void Dispose()
        {
            Destroy(ref background);
            Destroy(ref roller);
            Destroy(ref puff);
            Destroy(ref fanBlades);
            Destroy(ref fanCage);
            backgroundKey = null;
        }

        private static void Destroy(ref Texture2D texture)
        {
            if (texture != null) Object.Destroy(texture);
            texture = null;
        }

        // =====================================================================
        //  ANIMAÇÃO
        // =====================================================================

        /// <param name="rollerKmh">Velocidade da roda no rolo (km/h).</param>
        public void Tick(float deltaTime, DynoPhase newPhase, float rollerKmh)
        {
            time += deltaTime;
            if (newPhase == DynoPhase.Coast && phase != DynoPhase.Coast) coastTime = 0f;
            if (newPhase == DynoPhase.Coast) coastTime += deltaTime;
            phase = newPhase;
            speedKmh = Mathf.Max(0f, rollerKmh);

            // Giro "de desenho": a roda de verdade giraria rápido demais para o olho (efeito estroboscópico).
            float wheelRadius = art != null ? Mathf.Max(0.15f, art.wheelRadiusM) : 0.3f;
            float omega = Mathf.Min(speedKmh / 3.6f / wheelRadius * 0.18f, 26f);
            wheelAngle += omega * deltaTime;
            rollerAngle -= Mathf.Min(omega * wheelRadius / RollerRadiusM, 40f) * deltaTime;
            bool throttle = phase == DynoPhase.Pull || phase == DynoPhase.Limiter;
            fanAngle += (throttle ? 22f : 7f) * deltaTime;

            float rate;
            switch (phase)
            {
                case DynoPhase.Pull: rate = 60f; break;
                case DynoPhase.Limiter: rate = 90f; break;
                case DynoPhase.Coast: rate = coastTime < 1.9f ? 14f : 6f; break;
                default: rate = 6f; break;
            }

            if (NitroOpen) rate += 40f;
            spawnDebt += rate * deltaTime;
            while (spawnDebt >= 1f)
            {
                spawnDebt -= 1f;
                float push = throttle ? (NitroOpen ? 2f : 1.6f) : 0.6f;
                puffs.Add(new Puff
                {
                    offset = Vector2.zero,
                    velocity = new Vector2(-(30f + Next() * 50f) * push, -(6f + Next() * 14f)),
                    max = 0.7f + Next() * 0.8f,
                    size = (NitroOpen ? 3f : 2f) + Next() * 2f
                });
            }

            // Purga: jato branco para cima e para a frente, que abre e some.
            if (Purging)
            {
                purgeDebt += 110f * deltaTime;
                while (purgeDebt >= 1f)
                {
                    purgeDebt -= 1f;
                    purge.Add(new Puff
                    {
                        offset = new Vector2(Next() * 2f - 1f, Next() * 2f),
                        velocity = new Vector2(10f + Next() * 30f, -(110f + Next() * 70f)),
                        max = 0.45f + Next() * 0.55f,
                        size = 1.5f + Next() * 1.5f
                    });
                }
            }

            float purgeDrag = Mathf.Pow(0.975f, deltaTime * 60f);
            for (int i = purge.Count - 1; i >= 0; i--)
            {
                Puff p = purge[i];
                p.life += deltaTime;
                if (p.life >= p.max)
                {
                    purge.RemoveAt(i);
                    continue;
                }

                p.offset += p.velocity * deltaTime;
                p.velocity *= purgeDrag;
                p.size += deltaTime * 11f;
                purge[i] = p;
            }

            float drag = Mathf.Pow(0.97f, deltaTime * 60f);
            for (int i = puffs.Count - 1; i >= 0; i--)
            {
                Puff p = puffs[i];
                p.life += deltaTime;
                if (p.life >= p.max)
                {
                    puffs.RemoveAt(i);
                    continue;
                }

                p.offset += p.velocity * deltaTime;
                p.velocity.x *= drag;
                p.size += deltaTime * 10f;
                puffs[i] = p;
            }
        }

        private float Next()
        {
            return (float)random.NextDouble();
        }

        /// <summary>Estouro no escapamento: batendo no corte e logo depois de tirar o pé.</summary>
        private bool Popping
        {
            get
            {
                if (phase == DynoPhase.Limiter) return Mathf.FloorToInt(time * 14f) % 3 == 0;
                return phase == DynoPhase.Coast && coastTime < 0.5f && Mathf.FloorToInt(time * 10f) % 3 == 0;
            }
        }

        // =====================================================================
        //  DESENHO
        // =====================================================================

        /// <param name="screen">A tela inteira (o cenário cobre tudo, por trás dos painéis).</param>
        /// <param name="zone">Onde o carro pode ficar: nada da tela é desenhado por cima deste retângulo.</param>
        public void Draw(Rect screen, Rect zone)
        {
            if (art == null || art.body == null || zone.width < 40f || zone.height < 40f) return;

            Bounds bounds = art.body.bounds;
            float heightM = Mathf.Max(0.5f, bounds.max.y);
            float lengthM = Mathf.Max(1f, bounds.size.x);
            float wheelM = Mathf.Max(0.15f, art.wheelRadiusM);
            float ppu = art.body.pixelsPerUnit;

            // Escala (px da tela por metro): cabe na altura (carro + fosso com o rolo inteiro) e em ~60% da largura.
            const float topMargin = 10f;
            const float pitExtra = 12f;
            float pitM = RollerRadiusM * (1f - RollerProud) + RollerRadiusM + PitBelowRollersM;
            float scale = Mathf.Min((zone.height - topMargin - pitExtra) / (heightM + pitM), zone.width * 0.6f / lengthM);
            scale = Mathf.Min(scale, ppu * 2f);
            if (scale >= ppu) scale = Mathf.Floor(scale / ppu * 4f) / 4f * ppu; // passos de 1/4 de pixel: pixel mais regular
            if (scale <= 1f) return;

            float wheelR = wheelM * scale;
            float rollerR = Mathf.Max(4f, RollerRadiusM * scale);
            float floorY = Mathf.Round(zone.yMax - (pitM * scale + pitExtra));
            // O pneu assenta entre os dois rolos: a roda desce um pouco abaixo do piso.
            float rollerCenterY = floorY + rollerR * (1f - RollerProud);
            float gap = RollerHalfGapM * scale;
            float touch = wheelR + rollerR;
            float wheelCenterY = rollerCenterY - Mathf.Sqrt(Mathf.Max(1f, touch * touch - gap * gap));
            float sink = Mathf.Max(0f, wheelCenterY - (floorY - wheelR));
            float carCenterX = zone.x + zone.width * 0.45f;
            float pivotX = Mathf.Round(carCenterX - bounds.center.x * scale);
            float bodyLeft = pivotX + bounds.min.x * scale;
            float bodyRight = pivotX + bounds.max.x * scale;
            float rearX = pivotX + art.rearAxle.x * scale;
            float frontX = pivotX + art.frontAxle.x * scale;

            // Ventilador na frente do carro, se couber.
            float fanSpace = zone.xMax - bodyRight;
            float fanR = Mathf.Min(70f, fanSpace * 0.36f, (floorY - zone.y) * 0.34f);
            bool fan = fanR >= 26f;
            var fanCenter = new Vector2(bodyRight + fanSpace * 0.5f, floorY - fanR - Mathf.Max(18f, fanR * 0.5f));

            EnsureTextures();
            PaintBackground(screen, zone, floorY, bodyLeft, bodyRight, fan ? fanCenter.x - fanR - 8f : zone.xMax);
            GUI.DrawTexture(new Rect(0f, 0f, background.width * Texel, background.height * Texel), background);

            // Tremor do carro.
            float shake = 0f;
            switch (phase)
            {
                case DynoPhase.Pull: shake = Mathf.FloorToInt(time * 22f) % 3 == 0 ? -1f : 0f; break;
                case DynoPhase.Limiter: shake = Mathf.FloorToInt(time * 30f) % 2 == 1 ? -1f : 0f; break;
                case DynoPhase.Idle: shake = Mathf.FloorToInt(time * 9f) % 4 == 0 ? -1f : 0f; break;
            }

            shake *= Mathf.Max(1f, Mathf.Round(scale / ppu));
            var body = new Rect(bodyLeft, floorY + sink - bounds.max.y * scale + shake, lengthM * scale, bounds.size.y * scale);

            // O dinamômetro embutido, em corte: fosso, cardã, rolos, freio e as tampas no nível do piso.
            DrawPit(rearX, frontX, floorY, rollerR, rollerCenterY, gap);

            // Cintas amarelas presas nas argolas do piso.
            float strapTop = floorY - Mathf.Min(body.height * 0.32f, 30f * Texel * 0.5f) + shake;
            float strapSpread = 13f * Texel;
            var rearAnchor = new Vector2(body.x + 5f - strapSpread, floorY);
            var frontAnchor = new Vector2(body.xMax - 6f + strapSpread, floorY);
            Strap(new Vector2(body.x + 5f, strapTop), rearAnchor);
            Strap(new Vector2(body.xMax - 6f, strapTop), frontAnchor);

            DrawSprite(body, art.body, Color.white, false);

            if (art.wheel != null)
            {
                Vector3 size = art.wheel.bounds.size;
                DrawWheel(new Vector2(rearX, floorY + sink - art.rearAxle.y * scale), size.x * scale, size.y * scale);
                DrawWheel(new Vector2(frontX, floorY + sink - art.frontAxle.y * scale), size.x * scale, size.y * scale);
            }

            // Escapamento na traseira (o carro olha para a direita), perto do chão.
            var tail = new Vector2(body.x + 2f * Texel, floorY - Mathf.Max(0.24f * scale, 6f) + shake);
            DrawSmoke(tail);
            if (NitroOpen) DrawNitroFlame(tail);
            else if (Popping) DrawPop(tail);

            // Purga do nitro: sai de baixo do para-choque da frente.
            if (purge.Count > 0) DrawPurge(new Vector2(body.xMax - 3f * Texel, floorY - Mathf.Max(0.3f * scale, 8f) + shake));

            if (fan) DrawFan(fanCenter, fanR, floorY);
        }

        private static readonly Color32 PitDark = new Color32(14, 16, 21, 255);
        private static readonly Color32 PitWall = new Color32(26, 29, 36, 255);
        private static readonly Color32 PitLine = new Color32(34, 38, 46, 255);
        private static readonly Color32 Steel = new Color32(112, 119, 130, 255);
        private static readonly Color32 SteelDark = new Color32(70, 76, 86, 255);
        private static readonly Color32 SteelLight = new Color32(150, 158, 170, 255);
        private static readonly Color32 Frame = new Color32(46, 98, 168, 255);
        private static readonly Color32 FrameDark = new Color32(30, 66, 118, 255);
        private static readonly Color32 HazardYellow = new Color32(212, 172, 34, 255);

        /// <summary>
        /// Fosso do dinamômetro 4x4 visto em corte: dois rolos pretos por roda com o topo um pouco acima
        /// da tampa, o conjunto de trás num berço fixo ao lado da caixa preta do freio (com ventoinha), o
        /// da frente num carrinho sobre trilho, os dois ligados por um cardã. Por cima, tampas de chapa
        /// xadrez vermelha com a abertura dos rolos e, entre os eixos, a grade preta de ripas.
        /// </summary>
        private void DrawPit(float rearX, float frontX, float floorY, float rollerR, float rollerCenterY, float gap)
        {
            float u = Texel;
            float plate = 3f * u;
            float open = gap + rollerR + u * 2f;
            float left = Mathf.Round(rearX - open - 8f * u);
            float right = Mathf.Round(frontX + open + 8f * u);
            float bottom = rollerCenterY + rollerR + PitBelowRollersM * (rollerR / RollerRadiusM);
            var pit = new Rect(left, floorY, right - left, bottom - floorY);

            // Paredes e fundo do fosso.
            UiSkin.Flat(pit, PitDark);
            UiSkin.Flat(new Rect(pit.x + u * 2f, pit.y + plate, pit.width - u * 4f, pit.height - plate - u * 3f), PitWall);
            for (float x = pit.x + 24f * u; x < pit.xMax - 4f * u; x += 24f * u)
                UiSkin.Flat(new Rect(x, pit.y + plate, u, pit.height - plate - u * 3f), PitLine);
            UiSkin.Flat(new Rect(pit.x, bottom - u * 3f, pit.width, u * 3f), new Color32(52, 56, 64, 255));
            UiSkin.Flat(new Rect(pit.x + u * 6f, pit.y + plate + u, pit.width - u * 12f, u), new Color32(170, 205, 235, 110));

            float rail = bottom - u * 3f;

            // Trilho do carrinho da frente (o entre-eixos se acerta deslizando o conjunto da frente).
            float railLeft = (rearX + frontX) * 0.5f - open * 0.3f;
            UiSkin.Flat(new Rect(railLeft, rail - u * 2f, frontX + open - railLeft, u * 2f), SteelLight);
            UiSkin.Flat(new Rect(railLeft, rail - u, frontX + open - railLeft, u), SteelDark);

            // Caixa preta do freio (unidade de absorção) com a ventoinha, ao lado do conjunto de trás.
            float boxH = Mathf.Min(rail - (floorY + plate) - u * 2f, rollerR * 3.2f);
            float boxW = Mathf.Max(boxH * 1.25f, open * 1.1f);
            var box = new Rect(rearX + open + u * 6f, rail - boxH, boxW, boxH);
            bool showBox = box.xMax < railLeft - u * 2f;
            if (showBox)
            {
                UiSkin.Flat(box, new Color32(22, 23, 27, 255));
                UiSkin.Flat(new Rect(box.x, box.y, box.width, u), new Color32(60, 62, 70, 255));
                for (float y = box.y + u * 3f; y < box.yMax - u * 2f; y += u * 2f)
                    UiSkin.Flat(new Rect(box.x + u * 2f, y, box.width * 0.3f, u * 0.5f + 0.5f), new Color32(48, 50, 58, 255));
                float fanR = Mathf.Min(box.height * 0.38f, box.width * 0.24f);
                var fanAt = new Vector2(box.xMax - fanR - u * 3f, box.center.y);
                DrawRotated(fanBlades, fanAt, fanR * 2f, fanR * 2f, -rollerAngle * 0.5f, new Color(0.35f, 0.37f, 0.42f, 1f));
                GUI.DrawTexture(new Rect(fanAt.x - fanR, fanAt.y - fanR, fanR * 2f, fanR * 2f), fanCage);
                UiSkin.Flat(new Rect(box.x + u * 2f, box.yMax - u * 5f, box.width * 0.4f, u * 2f), new Color32(184, 40, 36, 255));
            }

            // Cardã entre os conjuntos, girando (faixas andando), com a luva deslizante no meio.
            float shaftH = Mathf.Max(4f, rollerR * 0.3f);
            float shaftY = rail - u * 6f - shaftH * 0.5f;
            var shaft = new Rect(rearX, shaftY - shaftH * 0.5f, frontX - rearX, shaftH);
            UiSkin.Flat(shaft, Steel);
            float band = 6f * u;
            float phaseOffset = Mathf.Repeat(-rollerAngle * rollerR * 0.5f, band * 2f);
            for (float x = shaft.x - band * 2f + phaseOffset; x < shaft.xMax; x += band * 2f)
            {
                float x0 = Mathf.Max(x, shaft.x);
                float x1 = Mathf.Min(x + band, shaft.xMax);
                if (x1 > x0) UiSkin.Flat(new Rect(x0, shaft.y, x1 - x0, shaft.height * 0.45f), SteelLight);
            }

            UiSkin.Flat(new Rect(shaft.x, shaft.yMax - 1f, shaft.width, 1f), SteelDark);
            float sleeveX = (rearX + frontX) * 0.5f - 12f * u;
            UiSkin.Flat(new Rect(sleeveX, shaft.y - u, 24f * u, shaft.height + u * 2f), SteelDark);
            UiSkin.Flat(new Rect(sleeveX + u, shaft.y, 22f * u, u), Steel);
            if (showBox) UiSkin.Flat(new Rect(box.x - u, box.y, u, box.height), new Color32(10, 10, 12, 255));

            // Berços dos rolos (o da frente sobre rodinhas no trilho) e caixas do cardã.
            DrawCradle(rearX, rollerCenterY, gap, rollerR, rail, false);
            DrawCradle(frontX, rollerCenterY, gap, rollerR, rail, true);
            DrawGearbox(rearX, shaftY, rollerR);
            DrawGearbox(frontX, shaftY, rollerR);

            // Os dois rolos de cada roda.
            foreach (float x in new[] { rearX, frontX })
            {
                DrawRotated(roller, new Vector2(x - gap, rollerCenterY), rollerR * 2f, rollerR * 2f, rollerAngle, Color.white);
                DrawRotated(roller, new Vector2(x + gap, rollerCenterY), rollerR * 2f, rollerR * 2f, rollerAngle + 0.7f, Color.white);
            }

            // Tampas vermelhas nas pontas e grade preta de ripas entre os eixos, rentes ao piso.
            DrawPlate(new Rect(left - 6f * u, floorY, rearX - open - (left - 6f * u), plate));
            DrawPlate(new Rect(frontX + open, floorY, right + 6f * u - (frontX + open), plate));
            float midLeft = rearX + open;
            float midRight = frontX - open;
            float plateW = Mathf.Min(14f * u, (midRight - midLeft) * 0.2f);
            DrawPlate(new Rect(midLeft, floorY, plateW, plate));
            DrawPlate(new Rect(midRight - plateW, floorY, plateW, plate));
            DrawGrating(new Rect(midLeft + plateW, floorY, midRight - midLeft - plateW * 2f, plate));
        }

        /// <summary>Grade de ripas pretas (as que correm junto quando o entre-eixos muda).</summary>
        private static void DrawGrating(Rect rect)
        {
            if (rect.width <= 0f) return;
            float u = Texel;
            UiSkin.Flat(rect, new Color32(8, 9, 11, 255));
            for (float x = rect.x + u * 0.5f; x < rect.xMax - u; x += u * 3f)
            {
                UiSkin.Flat(new Rect(x, rect.y, u * 2f, rect.height - u), new Color32(34, 36, 41, 255));
                UiSkin.Flat(new Rect(x, rect.y, u * 2f, u * 0.5f + 0.5f), new Color32(70, 73, 80, 255));
            }
        }

        /// <summary>Tampa de chapa xadrez vermelha, rente ao piso.</summary>
        private static void DrawPlate(Rect rect)
        {
            if (rect.width <= 0f) return;
            float u = Texel;
            UiSkin.Flat(rect, new Color32(168, 36, 34, 255));
            UiSkin.Flat(new Rect(rect.x, rect.y, rect.width, u), new Color32(214, 74, 66, 255));
            UiSkin.Flat(new Rect(rect.x, rect.yMax - u, rect.width, u), new Color32(104, 20, 20, 255));
            // Relevo da chapa xadrez: tracinhos alternados.
            int i = 0;
            for (float x = rect.x + u; x < rect.xMax - u * 2f; x += u * 3f, i++)
                UiSkin.Flat(new Rect(x, rect.y + u * (i % 2 == 0 ? 1f : 1.5f), u * 1.5f, u * 0.5f + 0.5f), new Color32(226, 110, 100, 255));
        }

        private static void DrawGearbox(float x, float shaftY, float rollerR)
        {
            float w = Mathf.Max(10f, rollerR * 1.3f);
            float h = Mathf.Max(8f, rollerR * 0.8f);
            var box = new Rect(x - w * 0.5f, shaftY - h * 0.5f, w, h);
            UiSkin.Flat(box, SteelDark);
            UiSkin.Flat(new Rect(box.x + 2f, box.y + 2f, box.width - 4f, 2f), Steel);
        }

        private static void DrawCradle(float x, float rollerCenterY, float gap, float rollerR, float rail, bool carriage)
        {
            float u = Texel;
            float width = gap * 2f + rollerR * 2f;
            float baseY = carriage ? rail - u * 5f : rail;
            UiSkin.Flat(new Rect(x - width * 0.5f, baseY - u * 3f, width, u * 3f), FrameDark);
            foreach (float side in new[] { -1f, 1f })
            {
                float rx = x + side * gap;
                UiSkin.Flat(new Rect(rx - u * 2f, rollerCenterY, u * 4f, baseY - rollerCenterY), FrameDark);
                Line(new Vector2(rx, rollerCenterY + u), new Vector2(rx - side * rollerR * 0.9f, baseY - u * 2f), u * 2f, Frame);
            }

            if (carriage)
            {
                UiSkin.Disc(new Vector2(x - width * 0.35f, rail - u * 3.5f), u * 2f, SteelLight);
                UiSkin.Disc(new Vector2(x + width * 0.35f, rail - u * 3.5f), u * 2f, SteelLight);
            }
        }

        private void DrawWheel(Vector2 center, float width, float height)
        {
            float angle = wheelAngle;
            if (speedKmh > 50f)
            {
                // Rastro do giro.
                DrawRotated(art.wheel, center, width, height, angle - 0.09f, new Color(1f, 1f, 1f, 0.35f));
                DrawRotated(art.wheel, center, width, height, angle + 0.09f, new Color(1f, 1f, 1f, 0.35f));
            }

            DrawRotated(art.wheel, center, width, height, angle, Color.white);
        }

        private void DrawSmoke(Vector2 tail)
        {
            Color smoke = new Color32(201, 204, 210, 255);
            for (int i = 0; i < puffs.Count; i++)
            {
                Puff p = puffs[i];
                float alpha = (1f - p.life / p.max) * 0.45f;
                float radius = Mathf.Round(p.size) * Texel;
                Vector2 at = tail + p.offset * Texel;
                GUI.color = new Color(smoke.r, smoke.g, smoke.b, alpha);
                GUI.DrawTexture(new Rect(at.x - radius, at.y - radius, radius * 2f, radius * 2f), puff);
            }

            GUI.color = Color.white;
        }

        /// <summary>Chama azul do nitro no escapamento, tremendo.</summary>
        private void DrawNitroFlame(Vector2 tail)
        {
            int flicker = Mathf.FloorToInt(time * 24f) % 3;
            float length = Mathf.Round(18f * (0.8f + 0.25f * flicker)) * Texel;
            float y = tail.y;
            UiSkin.Flat(new Rect(tail.x - length - 6f * Texel, y - 6f * Texel, length + 8f * Texel, 12f * Texel), new Color32(122, 92, 255, 64));
            UiSkin.Flat(new Rect(tail.x - length, y - 3f * Texel, length, 6f * Texel), new Color32(91, 77, 255, 255));
            UiSkin.Flat(new Rect(tail.x - length * 0.8f, y - 2f * Texel, length * 0.8f, 4f * Texel), new Color32(69, 182, 255, 255));
            UiSkin.Flat(new Rect(tail.x - length * 0.45f, y - 1f * Texel, length * 0.45f, 2f * Texel), new Color32(234, 247, 255, 255));
            UiSkin.Flat(new Rect(tail.x - length - 3f * Texel, y - 1.5f * Texel, 3f * Texel, 3f * Texel), new Color32(91, 77, 255, 255));
        }

        private void DrawPurge(Vector2 nozzle)
        {
            for (int i = 0; i < purge.Count; i++)
            {
                Puff p = purge[i];
                float alpha = (1f - p.life / p.max) * 0.6f;
                float radius = Mathf.Round(p.size) * Texel;
                Vector2 at = nozzle + p.offset * Texel;
                GUI.color = p.life < 0.12f ? new Color(0.91f, 0.96f, 1f, alpha) : new Color(0.96f, 0.97f, 0.98f, alpha);
                GUI.DrawTexture(new Rect(at.x - radius, at.y - radius, radius * 2f, radius * 2f), puff);
            }

            GUI.color = Color.white;
        }

        private static void DrawPop(Vector2 tail)
        {
            UiSkin.Flat(new Rect(tail.x - 12f * Texel, tail.y - 3f * Texel, 12f * Texel, 6f * Texel), new Color32(255, 138, 31, 255));
            UiSkin.Flat(new Rect(tail.x - 18f * Texel, tail.y - 2f * Texel, 8f * Texel, 4f * Texel), new Color32(255, 210, 63, 255));
            UiSkin.Flat(new Rect(tail.x - 7f * Texel, tail.y - 1f * Texel, 6f * Texel, 2f * Texel), new Color32(255, 247, 194, 255));
        }

        private void DrawFan(Vector2 center, float radius, float floorY)
        {
            // Ventilador de pé de oficina: haste e pés abertos em X.
            var leg = new Color32(42, 46, 53, 255);
            UiSkin.Flat(new Rect(center.x - 3f, center.y + radius * 0.7f, 6f, floorY - center.y - radius * 0.7f - 10f), new Color32(58, 63, 72, 255));
            Line(new Vector2(center.x, floorY - 12f), new Vector2(center.x - radius * 0.75f, floorY), 5f, leg);
            Line(new Vector2(center.x, floorY - 12f), new Vector2(center.x + radius * 0.75f, floorY), 5f, leg);
            DrawRotated(fanBlades, center, radius * 2f, radius * 2f, fanAngle, Color.white);
            GUI.DrawTexture(new Rect(center.x - radius, center.y - radius, radius * 2f, radius * 2f), fanCage);
        }

        private static void Strap(Vector2 from, Vector2 to)
        {
            Line(from, to, 2f * Texel * 0.5f + 1f, new Color32(224, 178, 31, 255));
            Line(from + new Vector2(1.5f, 0f), to + new Vector2(1.5f, 0f), 1f, new Color32(166, 127, 16, 255));
            // Argola chumbada no piso.
            UiSkin.Ring(new Vector2(to.x, to.y - 3f), 4f, 2f, new Color32(150, 158, 170, 255));
            UiSkin.Flat(new Rect(to.x - 6f, to.y - 1f, 12f, 2f), new Color32(70, 76, 86, 255));
        }

        private static void Line(Vector2 from, Vector2 to, float thickness, Color color)
        {
            Vector2 delta = to - from;
            float length = delta.magnitude;
            if (length < 0.5f) return;
            float degrees = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            Matrix4x4 saved = GUI.matrix;
            RotateAround(degrees, from);
            UiSkin.Flat(new Rect(from.x, from.y - thickness * 0.5f, length, thickness), color);
            GUI.matrix = saved;
        }

        /// <summary>
        /// Gira o que vier depois em volta de um ponto da tela virtual. O GUIUtility.RotateAroundPivot
        /// erra o ponto quando a tela virtual está em escala (janela com altura diferente de 720).
        /// </summary>
        private static void RotateAround(float degrees, Vector2 pivot)
        {
            var at = new Vector3(pivot.x, pivot.y, 0f);
            GUI.matrix = GUI.matrix * Matrix4x4.TRS(at, Quaternion.Euler(0f, 0f, degrees), Vector3.one) *
                         Matrix4x4.TRS(-at, Quaternion.identity, Vector3.one);
        }

        private static void DrawRotated(Sprite sprite, Vector2 center, float width, float height, float radians, Color tint)
        {
            if (sprite == null || sprite.texture == null) return;
            Matrix4x4 saved = GUI.matrix;
            RotateAround(radians * Mathf.Rad2Deg, center);
            DrawSprite(new Rect(center.x - width * 0.5f, center.y - height * 0.5f, width, height), sprite, tint, false);
            GUI.matrix = saved;
        }

        private static void DrawRotated(Texture texture, Vector2 center, float width, float height, float radians, Color tint)
        {
            if (texture == null) return;
            Matrix4x4 saved = GUI.matrix;
            RotateAround(radians * Mathf.Rad2Deg, center);
            Color previous = GUI.color;
            GUI.color = tint;
            GUI.DrawTexture(new Rect(center.x - width * 0.5f, center.y - height * 0.5f, width, height), texture);
            GUI.color = previous;
            GUI.matrix = saved;
        }

        private static void DrawSprite(Rect rect, Sprite sprite, Color tint, bool flipVertical)
        {
            Texture2D texture = sprite.texture;
            Rect source = sprite.textureRect;
            var uv = new Rect(source.x / texture.width, source.y / texture.height, source.width / texture.width, source.height / texture.height);
            if (flipVertical) uv = new Rect(uv.x, uv.yMax, uv.width, -uv.height);
            Color previous = GUI.color;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(rect, texture, uv);
            GUI.color = previous;
        }

        // =====================================================================
        //  TEXTURAS (pintadas uma vez)
        // =====================================================================

        private void EnsureTextures()
        {
            if (roller == null) roller = PaintRoller();
            if (puff == null) puff = PaintPuff();
            if (fanBlades == null) fanBlades = PaintFanBlades();
            if (fanCage == null) fanCage = PaintFanCage();
        }

        private static Texture2D Finish(PixelCanvas canvas)
        {
            Texture2D texture = canvas.ToTexture();
            texture.hideFlags = HideFlags.HideAndDontSave;
            return texture;
        }

        /// <summary>Rolo preto serrilhado, com a tampa da ponta e uma marca para ver o giro.</summary>
        private static Texture2D PaintRoller()
        {
            const int size = 28;
            const float c = size * 0.5f;
            var canvas = new PixelCanvas(size, size);
            canvas.Clear(Clear);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - c;
                    float dy = y + 0.5f - c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > c) continue;
                    Color32 color;
                    if (d > c - 2f)
                    {
                        int tooth = Mathf.FloorToInt((Mathf.Atan2(dy, dx) + Mathf.PI) / (2f * Mathf.PI) * 28f);
                        color = tooth % 2 == 0 ? new Color32(58, 60, 66, 255) : new Color32(44, 46, 51, 255);
                    }
                    else if (d > c - 3f) color = new Color32(26, 27, 31, 255);
                    else if (d > 5f) color = new Color32(40, 42, 47, 255);
                    else if (d > 3f) color = new Color32(120, 126, 136, 255);
                    else color = new Color32(60, 64, 72, 255);
                    canvas.SetPixel(x, y, color);
                }
            }

            // Brilho e marca de tinta vermelha.
            canvas.FillRect(Mathf.RoundToInt(c) - 6, size - 6, 4, 2, new Color32(96, 100, 108, 255));
            canvas.FillRect(Mathf.RoundToInt(c) - 1, 3, 3, 4, new Color32(214, 60, 50, 255));
            return Finish(canvas);
        }

        private static Texture2D PaintPuff()
        {
            var canvas = new PixelCanvas(12, 12);
            canvas.Clear(Clear);
            canvas.FillCircle(6f, 6f, 6f, new Color32(255, 255, 255, 255));
            return Finish(canvas);
        }

        private static Texture2D PaintFanBlades()
        {
            var canvas = new PixelCanvas(40, 40);
            canvas.Clear(Clear);
            for (int k = 0; k < 3; k++)
            {
                float b = k * 2.094f;
                for (float r = 6f; r < 17f; r += 1f)
                {
                    float w = Mathf.Max(1.5f, r * 0.2f);
                    canvas.FillCircle(20f + Mathf.Cos(b) * r, 20f + Mathf.Sin(b) * r, w, new Color32(43, 111, 214, 255));
                }
            }

            canvas.FillCircle(20f, 20f, 3.5f, new Color32(29, 32, 38, 255));
            return Finish(canvas);
        }

        private static Texture2D PaintFanCage()
        {
            var canvas = new PixelCanvas(40, 40);
            canvas.Clear(Clear);
            var rim = new Color32(39, 43, 49, 255);
            var grill = new Color32(20, 22, 26, 140);
            for (int y = 0; y < 40; y++)
            {
                for (int x = 0; x < 40; x++)
                {
                    float dx = x + 0.5f - 20f;
                    float dy = y + 0.5f - 20f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > 20f) continue;
                    if (d >= 18f) canvas.SetPixel(x, y, rim);
                    else if (x % 4 == 0) canvas.SetPixel(x, y, grill);
                }
            }

            return Finish(canvas);
        }

        /// <summary>Oficina de dia: parede de chapa, luminárias, painel de ferramentas, caixa vermelha e piso.</summary>
        private void PaintBackground(Rect screen, Rect zone, float floorY, float carLeft, float carRight, float freeRight)
        {
            int width = Mathf.CeilToInt(screen.xMax / Texel);
            int height = Mathf.CeilToInt(screen.yMax / Texel);
            int floor = Mathf.RoundToInt(floorY / Texel);
            int zoneLeft = Mathf.RoundToInt(zone.x / Texel);
            int zoneTop = Mathf.RoundToInt(zone.y / Texel);
            int left = Mathf.RoundToInt(carLeft / Texel);
            int right = Mathf.RoundToInt(carRight / Texel);
            int free = Mathf.RoundToInt(freeRight / Texel);
            string key = width + "x" + height + ":" + floor + ":" + zoneLeft + ":" + zoneTop + ":" + left + ":" + right + ":" + free;
            if (background != null && key == backgroundKey) return;
            backgroundKey = key;

            var canvas = new PixelCanvas(width, height);
            var paint = new TopDown(canvas);

            paint.Rect(0, 0, width, floor, new Color32(95, 103, 118, 255));
            for (int x = 0; x < width; x += 32) paint.Rect(x, 9, 1, floor - 9, new Color32(85, 92, 105, 255));
            paint.Rect(0, 0, width, 9, new Color32(58, 64, 75, 255));
            for (int x = 30; x < width; x += 190)
            {
                paint.Rect(x, 9, 96, 2, new Color32(233, 244, 255, 255));
                paint.Blend(x - 30, 11, 156, 20, new Color32(233, 244, 255, 26));
            }

            // Rodapé de chapa mais escura.
            paint.Rect(0, floor - 26, width, 26, new Color32(76, 82, 94, 255));
            paint.Rect(0, floor - 26, width, 1, new Color32(109, 117, 130, 255));

            // Painel de ferramentas atrás da traseira do carro, quando sobra parede.
            int boardRight = left - 12;
            int boardLeft = Mathf.Max(zoneLeft + 6, boardRight - 110);
            int boardTop = Mathf.Max(zoneTop + 4, floor - 96);
            if (boardRight - boardLeft >= 40 && floor - 34 - boardTop >= 24)
            {
                int boardHeight = floor - 34 - boardTop;
                paint.Rect(boardLeft, boardTop, boardRight - boardLeft, boardHeight, new Color32(139, 123, 93, 255));
                for (int y = boardTop + 4; y < boardTop + boardHeight - 2; y += 6)
                    for (int x = boardLeft + 4; x < boardRight - 2; x += 6)
                        paint.Rect(x, y, 1, 1, new Color32(108, 95, 71, 255));
                int tx = boardLeft + 8;
                int[] lengths = { 26, 34, 20, 30, 24, 18 };
                var colors = new[]
                {
                    new Color32(170, 178, 191, 255), new Color32(170, 178, 191, 255), new Color32(204, 51, 51, 255),
                    new Color32(170, 178, 191, 255), new Color32(45, 111, 181, 255), new Color32(170, 178, 191, 255)
                };
                for (int i = 0; i < lengths.Length && tx < boardRight - 8; i++)
                {
                    int toolHeight = Mathf.Min(lengths[i], boardHeight - 8);
                    paint.Rect(tx, boardTop + 5, 3, toolHeight, colors[i]);
                    paint.Rect(tx - 1, boardTop + 4, 5, 3, new Color32(80, 84, 92, 255));
                    tx += 14;
                }
            }

            // Caixa de ferramentas vermelha no canto, de pé no chão.
            if (left - zoneLeft >= 64)
            {
                int boxLeft = zoneLeft + 6;
                int boxWidth = Mathf.Min(46, left - zoneLeft - 18);
                int boxTop = Mathf.Max(zoneTop + 4, floor - 44);
                paint.Rect(boxLeft, boxTop, boxWidth, floor - boxTop, new Color32(184, 50, 42, 255));
                paint.Rect(boxLeft, boxTop - 3, boxWidth, 3, new Color32(210, 61, 51, 255));
                for (int y = boxTop + 8; y < floor - 4; y += 10)
                {
                    paint.Rect(boxLeft + 3, y, boxWidth - 6, 1, new Color32(124, 31, 25, 255));
                    paint.Rect(boxLeft + boxWidth / 2 - 6, y + 3, 12, 2, new Color32(216, 221, 229, 255));
                }
            }

            // Porta de enrolar depois do ventilador, se a parede chegar até lá.
            int doorLeft = Mathf.Max(right + 10, free + 4);
            int doorRight = Mathf.RoundToInt(zone.xMax / Texel) - 4;
            if (doorRight - doorLeft >= 30)
            {
                int doorTop = Mathf.Max(zoneTop + 2, floor - 110);
                paint.Rect(doorLeft, doorTop, doorRight - doorLeft, floor - doorTop, new Color32(125, 133, 147, 255));
                for (int y = doorTop + 4; y < floor; y += 7) paint.Rect(doorLeft, y, doorRight - doorLeft, 1, new Color32(100, 107, 120, 255));
            }

            // Piso em corte: o contrapiso de concreto, onde o dinamômetro fica embutido.
            paint.Rect(0, floor, width, height - floor, new Color32(46, 50, 58, 255));
            paint.Rect(0, floor, width, 3, new Color32(88, 94, 106, 255));
            paint.Rect(0, floor + 3, width, 1, new Color32(36, 40, 47, 255));
            var speck = new Color32(58, 63, 72, 255);
            var dark = new Color32(38, 42, 49, 255);
            for (int y = floor + 6; y < height; y += 4)
            {
                for (int x = (y * 7) % 9; x < width; x += 9)
                {
                    paint.Rect(x, y, 1, 1, ((x + y) & 3) == 0 ? dark : speck);
                }
            }

            if (background != null && (background.width != width || background.height != height)) Destroy(ref background);
            if (background == null)
            {
                background = new Texture2D(width, height, TextureFormat.RGBA32, false);
                background.filterMode = FilterMode.Point;
                background.wrapMode = TextureWrapMode.Clamp;
                background.hideFlags = HideFlags.HideAndDontSave;
            }

            background.SetPixels32(canvas.Pixels);
            background.Apply(false, false);
        }

        /// <summary>Pinta com y crescendo para baixo (como a tela), numa textura que cresce para cima.</summary>
        private struct TopDown
        {
            private readonly PixelCanvas canvas;

            public TopDown(PixelCanvas canvas)
            {
                this.canvas = canvas;
            }

            public void Rect(int x, int y, int width, int height, Color32 color)
            {
                if (width <= 0 || height <= 0) return;
                canvas.FillRect(x, canvas.Height - y - height, width, height, color);
            }

            public void Blend(int x, int y, int width, int height, Color32 color)
            {
                if (width <= 0 || height <= 0) return;
                canvas.BlendRect(x, canvas.Height - y - height, width, height, color);
            }
        }
    }
}
