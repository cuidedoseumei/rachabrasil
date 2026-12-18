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

        /// <summary>Raio do rolo em frações do raio da roda; os dois rolos ficam a ±62% do raio para os lados.</summary>
        private const float RollerSize = 0.5f;
        private const float RollerSpread = 0.62f;
        /// <summary>Centro do rolo abaixo do piso (fração do raio da roda): assim o pneu encosta nos dois rolos.</summary>
        private const float RollerDrop = 0.37f;

        private readonly CarSideArt art;
        private readonly bool frontDriven;
        private readonly bool rearDriven;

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
            art = PlaceholderArt.CreateCarSide(build.car, build.TireType == TireType.Slick, build.PaintColor);
            frontDriven = drive != DrivetrainType.RWD;
            rearDriven = drive != DrivetrainType.FWD;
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
            rollerAngle -= Mathf.Min(omega / RollerSize, 40f) * deltaTime;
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

            spawnDebt += rate * deltaTime;
            while (spawnDebt >= 1f)
            {
                spawnDebt -= 1f;
                float push = throttle ? 1.6f : 0.6f;
                puffs.Add(new Puff
                {
                    offset = Vector2.zero,
                    velocity = new Vector2(-(30f + Next() * 50f) * push, -(6f + Next() * 14f)),
                    max = 0.7f + Next() * 0.8f,
                    size = 2f + Next() * 2f
                });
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

            // Escala (px da tela por metro): cabe na altura (carro + fosso dos rolos) e em ~60% da largura.
            const float topMargin = 10f;
            const float pitExtra = 10f;
            float scale = Mathf.Min((zone.height - topMargin - pitExtra) / (heightM + wheelM * (RollerDrop + RollerSize)), zone.width * 0.6f / lengthM);
            scale = Mathf.Min(scale, ppu * 2f);
            if (scale >= ppu) scale = Mathf.Floor(scale / ppu * 4f) / 4f * ppu; // passos de 1/4 de pixel: pixel mais regular
            if (scale <= 1f) return;

            float wheelR = wheelM * scale;
            float rollerR = Mathf.Max(4f, wheelR * RollerSize);
            float floorY = Mathf.Round(zone.yMax - (wheelR * RollerDrop + rollerR + pitExtra));
            float carCenterX = zone.x + zone.width * 0.45f;
            float pivotX = Mathf.Round(carCenterX - bounds.center.x * scale);
            float bodyLeft = pivotX + bounds.min.x * scale;
            float bodyRight = pivotX + bounds.max.x * scale;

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
            var body = new Rect(bodyLeft, floorY - bounds.max.y * scale + shake, lengthM * scale, bounds.size.y * scale);

            // Reflexo no piso.
            DrawSprite(new Rect(body.x, floorY + (floorY - body.yMax) - shake, body.width, body.height), art.body, new Color(1f, 1f, 1f, 0.16f), true);

            // Rolos (eixo de tração) e calços (o outro).
            DrawAxleBase(pivotX + art.rearAxle.x * scale, floorY, wheelR, rollerR, rearDriven);
            DrawAxleBase(pivotX + art.frontAxle.x * scale, floorY, wheelR, rollerR, frontDriven);

            // Cintas amarelas presas no chão.
            float strapTop = floorY - Mathf.Min(body.height * 0.32f, 30f * Texel * 0.5f) + shake;
            float strapSpread = 13f * Texel;
            Strap(new Vector2(body.x + 10f * Texel * 0.5f, strapTop), new Vector2(body.x + 10f * Texel * 0.5f - strapSpread, floorY + 6f));
            Strap(new Vector2(body.xMax - 12f * Texel * 0.5f, strapTop), new Vector2(body.xMax - 12f * Texel * 0.5f + strapSpread, floorY + 6f));

            DrawSprite(body, art.body, Color.white, false);

            if (art.wheel != null)
            {
                Vector3 size = art.wheel.bounds.size;
                DrawWheel(new Vector2(pivotX + art.rearAxle.x * scale, floorY - art.rearAxle.y * scale + (rearDriven ? 0f : shake)),
                    size.x * scale, size.y * scale, rearDriven);
                DrawWheel(new Vector2(pivotX + art.frontAxle.x * scale, floorY - art.frontAxle.y * scale + (frontDriven ? 0f : shake)),
                    size.x * scale, size.y * scale, frontDriven);
            }

            // Escapamento na traseira (o carro olha para a direita), perto do chão.
            var tail = new Vector2(body.x + 2f * Texel, floorY - Mathf.Max(0.24f * scale, 6f) + shake);
            DrawSmoke(tail);
            if (Popping) DrawPop(tail);

            if (fan) DrawFan(fanCenter, fanR, floorY);
        }

        private void DrawAxleBase(float x, float floorY, float wheelR, float rollerR, bool driven)
        {
            if (!driven)
            {
                // Calços vermelhos na frente e atrás da roda.
                float chock = Mathf.Max(6f, wheelR * 0.22f);
                UiSkin.Flat(new Rect(x - wheelR * 0.9f, floorY - chock * 0.5f, chock, chock * 0.5f), new Color32(184, 50, 42, 255));
                UiSkin.Flat(new Rect(x + wheelR * 0.9f - chock, floorY - chock * 0.5f, chock, chock * 0.5f), new Color32(184, 50, 42, 255));
                return;
            }

            float pad = 5f * Texel;
            float halfWidth = wheelR * RollerSpread + rollerR + pad;
            float depth = wheelR * RollerDrop + rollerR + 4f;
            var pit = new Rect(x - halfWidth, floorY, halfWidth * 2f, depth);
            UiSkin.Flat(pit, new Color32(7, 9, 12, 255));
            UiSkin.Flat(new Rect(pit.x, pit.yMax - 3f, pit.width, 3f), new Color32(40, 44, 52, 255));
            for (int side = -1; side <= 1; side += 2)
            {
                var center = new Vector2(x + side * wheelR * RollerSpread, floorY + wheelR * RollerDrop);
                DrawRotated(roller, center, rollerR * 2f, rollerR * 2f, rollerAngle, Color.white);
            }

            // Faixa zebrada amarela e preta no piso, dos dois lados da boca do fosso.
            float stripe = 4f * Texel;
            Zebra(new Rect(pit.x - stripe * 4f, floorY - 3f, stripe * 4f, 3f), stripe);
            Zebra(new Rect(pit.xMax, floorY - 3f, stripe * 4f, 3f), stripe);
        }

        private static void Zebra(Rect rect, float stripe)
        {
            for (float sx = rect.x; sx < rect.xMax; sx += stripe * 2f)
            {
                UiSkin.Flat(new Rect(sx, rect.y, Mathf.Min(stripe, rect.xMax - sx), rect.height), new Color32(212, 172, 34, 255));
                UiSkin.Flat(new Rect(sx + stripe, rect.y, Mathf.Max(0f, Mathf.Min(stripe, rect.xMax - sx - stripe)), rect.height), new Color32(27, 27, 27, 255));
            }
        }

        private void DrawWheel(Vector2 center, float width, float height, bool driven)
        {
            float angle = driven ? wheelAngle : 0f;
            if (driven && speedKmh > 50f)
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

        private static void DrawPop(Vector2 tail)
        {
            UiSkin.Flat(new Rect(tail.x - 12f * Texel, tail.y - 3f * Texel, 12f * Texel, 6f * Texel), new Color32(255, 138, 31, 255));
            UiSkin.Flat(new Rect(tail.x - 18f * Texel, tail.y - 2f * Texel, 8f * Texel, 4f * Texel), new Color32(255, 210, 63, 255));
            UiSkin.Flat(new Rect(tail.x - 7f * Texel, tail.y - 1f * Texel, 6f * Texel, 2f * Texel), new Color32(255, 247, 194, 255));
        }

        private void DrawFan(Vector2 center, float radius, float floorY)
        {
            // Pé e base.
            UiSkin.Flat(new Rect(center.x - 4f, center.y + radius * 0.7f, 8f, floorY - center.y - radius * 0.7f), new Color32(58, 63, 72, 255));
            UiSkin.Flat(new Rect(center.x - radius * 0.6f, floorY - 6f, radius * 1.2f, 6f), new Color32(42, 46, 53, 255));
            DrawRotated(fanBlades, center, radius * 2f, radius * 2f, fanAngle, Color.white);
            GUI.DrawTexture(new Rect(center.x - radius, center.y - radius, radius * 2f, radius * 2f), fanCage);
        }

        private static void Strap(Vector2 from, Vector2 to)
        {
            Line(from, to, 2f * Texel * 0.5f + 1f, new Color32(224, 178, 31, 255));
            Line(from + new Vector2(1.5f, 0f), to + new Vector2(1.5f, 0f), 1f, new Color32(166, 127, 16, 255));
            UiSkin.Flat(new Rect(to.x - 4f * Texel * 0.5f - 4f, to.y - 1f, 8f * Texel * 0.5f + 4f, 3f * Texel * 0.5f + 2f), new Color32(85, 85, 85, 255));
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

        private static Texture2D PaintRoller()
        {
            var canvas = new PixelCanvas(24, 24);
            canvas.Clear(Clear);
            canvas.FillCircle(12f, 12f, 12f, new Color32(89, 96, 107, 255));
            canvas.FillCircle(12f, 12f, 10f, new Color32(139, 147, 159, 255));
            for (int k = 0; k < 4; k++)
            {
                float a = k * Mathf.PI * 0.5f;
                canvas.Line(12, 12, 12 + Mathf.RoundToInt(Mathf.Cos(a) * 9f), 12 + Mathf.RoundToInt(Mathf.Sin(a) * 9f), new Color32(61, 67, 76, 255));
                canvas.Line(11, 12, 11 + Mathf.RoundToInt(Mathf.Cos(a) * 9f), 12 + Mathf.RoundToInt(Mathf.Sin(a) * 9f), new Color32(61, 67, 76, 255));
            }

            canvas.FillCircle(12f, 12f, 2.5f, new Color32(42, 46, 53, 255));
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
                    canvas.FillCircle(20f + Mathf.Cos(b) * r, 20f + Mathf.Sin(b) * r, w, new Color32(154, 163, 174, 255));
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

            // Piso.
            paint.Rect(0, floor, width, height - floor, new Color32(54, 59, 69, 255));
            paint.Rect(0, floor, width, 1, new Color32(43, 48, 56, 255));
            for (int y = floor + 8; y < height; y += 10) paint.Rect(0, y, width, 1, new Color32(61, 67, 78, 255));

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
