using System;
using System.Collections.Generic;
using UnityEngine;

namespace RachaBrasil.Game
{
    /// <summary>Tons da pintura de um carro, derivados da cor de fábrica.</summary>
    public struct CarPaint
    {
        public Color32 Base;
        public Color32 Light;
        public Color32 Lighter;
        public Color32 Dark;
        public Color32 Darker;

        public CarPaint(Color32 paint)
        {
            Base = paint;
            Light = PlaceholderArt.Shade(paint, 1.12f);
            Lighter = PlaceholderArt.Mix(PlaceholderArt.Shade(paint, 1.28f), new Color32(255, 255, 255, 255), 0.22f);
            Dark = PlaceholderArt.Shade(paint, 0.80f);
            Darker = PlaceholderArt.Shade(paint, 0.60f);
        }
    }

    /// <summary>
    /// Projeto de um carro específico, desenhado com as medidas do carro de verdade.
    ///
    /// Diferente da arte por <see cref="RachaBrasil.Data.CarBodyStyle"/> (uma silhueta genérica para
    /// vários carros), cada projeto descreve um único carro em <b>metros</b>: contorno, vidros,
    /// para-choques, lanternas e roda. Como as medidas são reais, o mesmo projeto pode ser
    /// rasterizado em qualquer resolução (pixels por metro).
    ///
    /// Vista lateral: x = 0 na ponta do para-choque traseiro, crescendo para a frente; y = 0 no chão.
    /// </summary>
    public sealed class CarBlueprint
    {
        /// <summary>ID do carro em <c>CarData.id</c>.</summary>
        public string carId;

        /// <summary>Carro real que serviu de referência (só documentação; o nome do jogo é paródia).</summary>
        public string inspiration;

        public float widthM;
        public float heightM;
        public float wheelbaseM;
        public float rearOverhangM;
        public float frontOverhangM;

        public Action<BlueprintPainter, CarPaint> drawSide;

        /// <summary>Roda de lado: (diâmetro do pneu em metros, slick, pixels por metro).</summary>
        public Func<float, bool, float, PixelCanvas> drawWheel;

        /// <summary>
        /// Roda que leva a cor do carro (ex.: miolo da calota pintado): (diâmetro, slick, pixels
        /// por metro, cor da lataria). Quando existe, vale no lugar de <see cref="drawWheel"/>.
        /// </summary>
        public Func<float, bool, float, Color32, PixelCanvas> drawPaintedWheel;

        /// <summary>Desenha a roda do carro, com a cor da lataria se a roda usar.</summary>
        public PixelCanvas DrawWheel(float tireDiameterM, bool slick, float ppu, Color32 paint)
        {
            if (drawPaintedWheel != null) return drawPaintedWheel(tireDiameterM, slick, ppu, paint);
            return drawWheel != null ? drawWheel(tireDiameterM, slick, ppu) : null;
        }

        public float LengthM
        {
            get { return rearOverhangM + wheelbaseM + frontOverhangM; }
        }
    }

    /// <summary>
    /// Pincel que desenha em metros sobre um <see cref="PixelCanvas"/>. Converte as medidas do
    /// projeto para pixels na resolução pedida, então o desenho do carro não depende dela.
    /// </summary>
    public sealed class BlueprintPainter
    {
        public readonly PixelCanvas Canvas;
        public readonly float Ppu;

        /// <summary>Posições das rodas (m), preenchidas na vista lateral.</summary>
        public float RearAxleX;
        public float FrontAxleX;
        public float AxleY;
        public float TireRadius;

        private readonly float originX;
        private readonly float originY;
        private bool[] body;

        public BlueprintPainter(PixelCanvas canvas, float ppu, float originXPx, float originYPx)
        {
            Canvas = canvas;
            Ppu = ppu;
            originX = originXPx;
            originY = originYPx;
        }

        /// <summary>
        /// Tamanho de um "pixel do desenho", em metros: a espessura de frisos, cromados e emendas.
        /// Os projetos foram desenhados a <see cref="CarBlueprints.ArtPpu"/>; numa resolução maior
        /// esses detalhes mantêm a mesma espessura em metros em vez de afinar.
        /// </summary>
        public float Pixel
        {
            get { return 1f / Mathf.Min(Ppu, CarBlueprints.ArtPpu); }
        }

        /// <summary>Espessura, em pixels, das linhas, do brilho de cima e do contorno.</summary>
        public int Stroke
        {
            get { return CarBlueprints.StrokeFor(Ppu); }
        }

        public float Px(float xM)
        {
            return originX + xM * Ppu;
        }

        public float Py(float yM)
        {
            return originY + yM * Ppu;
        }

        /// <summary>Polígono preenchido; pontos em metros (x, y, x, y...).</summary>
        public void Poly(Color32 color, params float[] pointsM)
        {
            var px = new float[pointsM.Length];
            for (int i = 0; i + 1 < pointsM.Length; i += 2)
            {
                px[i] = Px(pointsM[i]);
                px[i + 1] = Py(pointsM[i + 1]);
            }

            Canvas.FillPolygon(color, px);
        }

        /// <summary>Retângulo em metros. Nunca some: tem pelo menos 1 pixel em cada direção.</summary>
        public void Rect(Color32 color, float x0, float y0, float x1, float y1)
        {
            int px0 = Mathf.RoundToInt(Px(Mathf.Min(x0, x1)));
            int px1 = Mathf.RoundToInt(Px(Mathf.Max(x0, x1)));
            int py0 = Mathf.RoundToInt(Py(Mathf.Min(y0, y1)));
            int py1 = Mathf.RoundToInt(Py(Mathf.Max(y0, y1)));
            if (px1 <= px0) px1 = px0 + 1;
            if (py1 <= py0) py1 = py0 + 1;
            Canvas.FillRect(px0, py0, px1 - px0, py1 - py0, color);
        }

        public void Ellipse(Color32 color, float cx, float cy, float rx, float ry)
        {
            Canvas.FillEllipse(Px(cx), Py(cy), rx * Ppu, ry * Ppu, color);
        }

        /// <summary>Linha de um pixel do desenho (<see cref="Stroke"/> pixels) entre dois pontos em metros.</summary>
        public void Line(Color32 color, float x0, float y0, float x1, float y1)
        {
            int ax = Mathf.FloorToInt(Px(x0));
            int ay = Mathf.FloorToInt(Py(y0));
            int bx = Mathf.FloorToInt(Px(x1));
            int by = Mathf.FloorToInt(Py(y1));
            int stroke = Stroke;
            for (int oy = 0; oy < stroke; oy++)
                for (int ox = 0; ox < stroke; ox++)
                    Canvas.Line(ax + ox, ay - oy, bx + ox, by - oy, color);
        }

        /// <summary>Guarda a silhueta pintada até aqui como "a lataria".</summary>
        public void SealBody()
        {
            body = new bool[Canvas.Pixels.Length];
            for (int i = 0; i < body.Length; i++) body[i] = Canvas.Pixels[i].a != 0;
        }

        /// <summary>Apaga tudo que foi pintado fora da lataria desde <see cref="SealBody"/>.</summary>
        public void ClipToBody()
        {
            if (body == null) return;
            var clear = new Color32(0, 0, 0, 0);
            for (int i = 0; i < body.Length; i++)
                if (!body[i]) Canvas.Pixels[i] = clear;
        }

        /// <summary>
        /// Brilho na borda de cima da lataria (capô, teto, tampa do porta-malas): pinta os pixels
        /// da silhueta que não têm lataria logo acima, da altura mínima para cima.
        /// </summary>
        public void TopLight(Color32 color, float minYM)
        {
            if (body == null) return;
            int width = Canvas.Width;
            int height = Canvas.Height;
            int minRow = Mathf.RoundToInt(Py(minYM));
            int stroke = Stroke;
            for (int y = Mathf.Max(0, minRow); y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (!body[y * width + x]) continue;
                    bool covered = true;
                    for (int k = 1; k <= stroke && covered; k++)
                        covered = y + k < height && body[(y + k) * width + x];
                    if (covered) continue;
                    Canvas.Pixels[y * width + x] = color;
                }
            }
        }
    }

    /// <summary>Catálogo dos projetos de carro. Carro sem projeto usa a silhueta genérica.</summary>
    public static class CarBlueprints
    {
        /// <summary>Resolução dos carros com projeto na vista lateral (pixels por metro).</summary>
        public const float SidePpu = 96f;

        /// <summary>
        /// Resolução em que os projetos foram desenhados. Acima dela as curvas ficam mais lisas,
        /// mas linhas, frisos e contorno engrossam junto para manter o peso do desenho.
        /// </summary>
        public const float ArtPpu = 48f;

        /// <summary>Quantos pixels tem um traço de 1 pixel do desenho nesta resolução.</summary>
        public static int StrokeFor(float ppu)
        {
            return Mathf.Max(1, Mathf.RoundToInt(ppu / ArtPpu));
        }

        private static readonly Color32 OutlineColor = new Color32(14, 14, 20, 255);
        private static Dictionary<string, CarBlueprint> byId;

        private static Dictionary<string, CarBlueprint> Loaded
        {
            get
            {
                if (byId != null) return byId;
                byId = new Dictionary<string, CarBlueprint>();
                Register(FusquetaArt.Create());
                Register(ChevettaoTubaraoArt.Create());
                Register(OpalaoArt.Create());
                Register(MavericaoArt.Create());
                Register(DodjaoChargerArt.Create());
                Register(KadettaoGsiArt.Create());
                Register(GolzeraQuadradoArt.Create());
                Register(UninhoBotaArt.Create());
                Register(CiviczaoVtiArt.Create());
                Register(LanceraoEvoArt.Create());
                Register(ChevettinhoSrArt.Create());
                Register(BrasilinhaArt.Create());
                Register(CentoQuarentinhaArt.Create());
                Register(AudizaoRsDoisArt.Create());
                Register(TempraoTurboArt.Create());
                Register(CalibraoArt.Create());
                Register(AstraoGsiArt.Create());
                Register(CorsinhaGsiArt.Create());
                Register(OmegaoCdArt.Create());
                Register(GolzeraBolaGtiArt.Create());
                Register(GolfaoGtiArt.Create());
                Register(MareaoTurboArt.Create());
                Register(CiviczaoSiArt.Create());
                Register(CorollaoXeiArt.Create());
                Register(DusterzaoArt.Create());
                Register(EtiozinhoArt.Create());
                Register(UpzinhoTsiArt.Create());
                Register(VirtusaoTsiArt.Create());
                Register(VoyageiraGlArt.Create());
                Register(GolzeraG4Art.Create());
                Register(BeemeMTresArt.Create());
                Register(AudizaoRsTresArt.Create());
                Register(PorschaoNoveOnzeTurboArt.Create());
                Register(GodzillaGtErreArt.Create());
                Register(KarmanguinhaTcArt.Create());
                Register(EspezaoDoisArt.Create());
                Register(CorcelaoGtArt.Create());
                Register(PassataoTsArt.Create());
                Register(LandauzaoV8Art.Create());
                Register(PuminhaGteArt.Create());
                Register(PumaoGtbArt.Create());
                Register(SantaMatildonaArt.Create());
                Register(CorcelaoDoisGtArt.Create());
                Register(OgginhoCssArt.Create());
                Register(PassataoGtsArt.Create());
                Register(EscortaoXr3Art.Create());
                Register(MiuraoSagaArt.Create());
                Register(MonzaoSrArt.Create());
                Register(SantanaoGlsArt.Create());
                Register(OpalaoDiplomataArt.Create());
                Register(ParatizonaGlsArt.Create());
                Register(MonzaoClassicArt.Create());
                Register(VeronaoGlxArt.Create());
                Register(UninhoTurboArt.Create());
                Register(VectraoGsiArt.Create());
                Register(PointerzaoGtiArt.Create());
                Register(PaliozinhoArt.Create());
                Register(ParatizonaGtiArt.Create());
                Register(AstrinhaGsiArt.Create());
                Register(FocaoDoisArt.Create());
                Register(FocaoGlxArt.Create());
                return byId;
            }
        }

        private static void Register(CarBlueprint blueprint)
        {
            byId[blueprint.carId] = blueprint;
        }

        public static CarBlueprint Find(string carId)
        {
            if (string.IsNullOrEmpty(carId)) return null;
            CarBlueprint blueprint;
            return Loaded.TryGetValue(carId, out blueprint) ? blueprint : null;
        }

        public static IEnumerable<CarBlueprint> All
        {
            get { return Loaded.Values; }
        }

        /// <summary>Desenha a carroceria de lado (sem as rodas), virada para a direita.</summary>
        public static PixelCanvas DrawSide(CarBlueprint blueprint, Color32 paint, float tireDiameterM, float ppu,
            out CarSideMetrics metrics)
        {
            const int margin = 2;
            const int ground = 1;
            int lengthPx = Mathf.RoundToInt(blueprint.LengthM * ppu);
            int heightPx = Mathf.CeilToInt(blueprint.heightM * ppu);
            var canvas = new PixelCanvas(lengthPx + margin * 2, ground + heightPx + 3);

            float tireRadiusM = Mathf.Max(4f / ppu, tireDiameterM * 0.5f);
            var painter = new BlueprintPainter(canvas, ppu, margin, ground)
            {
                RearAxleX = blueprint.rearOverhangM,
                FrontAxleX = blueprint.rearOverhangM + blueprint.wheelbaseM,
                AxleY = tireRadiusM,
                TireRadius = tireRadiusM
            };
            blueprint.drawSide(painter, new CarPaint(paint));
            for (int i = 0; i < painter.Stroke; i++) canvas.Outline(OutlineColor);

            metrics = new CarSideMetrics
            {
                groundY = ground,
                centerX = margin + lengthPx * 0.5f,
                rearAxleX = margin + painter.RearAxleX * ppu,
                frontAxleX = margin + painter.FrontAxleX * ppu,
                axleY = ground + tireRadiusM * ppu,
                tireRadiusPx = tireRadiusM * ppu,
                rearEndX = margin,
                lengthM = lengthPx / ppu,
                heightM = heightPx / ppu
            };
            return canvas;
        }
    }

    /// <summary>Rodas de lado dos carros com projeto.</summary>
    public static partial class CarWheelArt
    {
        private static readonly Color32 Rubber = new Color32(26, 26, 30, 255);
        private static readonly Color32 RubberLight = new Color32(44, 44, 50, 255);

        /// <summary>
        /// Roda de aço com calota cromada: aro, anel de furos e miolo. Era a roda de fábrica dos
        /// compactos nacionais dos anos 70.
        /// </summary>
        public static PixelCanvas Hubcap(float tireDiameterM, bool slick, float ppu)
        {
            int diameter = Mathf.Max(8, Mathf.RoundToInt(tireDiameterM * ppu));
            var canvas = new PixelCanvas(diameter + 2, diameter + 2);
            float center = (diameter + 2) * 0.5f;
            float radius = diameter * 0.5f;
            float rimRadius = radius * (slick ? 0.50f : 0.62f);
            bool fine = radius >= 11f;
            float k = Mathf.Max(1f, ppu / CarBlueprints.ArtPpu); // detalhes com a espessura do desenho

            canvas.FillCircle(center, center, radius, Rubber);
            if (fine)
            {
                // Flanco do pneu um pouco mais claro que a banda.
                canvas.FillCircle(center, center, radius - 1.5f * k, RubberLight);
                canvas.FillCircle(center, center, rimRadius + 1.5f * k, Rubber);
            }

            var rimEdge = new Color32(104, 108, 118, 255);
            var cap = new Color32(196, 200, 208, 255);
            var capLight = new Color32(236, 240, 244, 255);
            var slot = new Color32(52, 54, 62, 255);
            canvas.FillCircle(center, center, rimRadius, rimEdge);
            canvas.FillCircle(center, center, rimRadius - (fine ? 1.2f : 0.9f) * k, cap);

            // Anel de furos: também é o que deixa a rotação visível.
            int slots = fine ? 12 : 6;
            float slotRadius = rimRadius * (fine ? 0.70f : 0.62f);
            for (int i = 0; i < slots; i++)
            {
                float angle = i * 2f * Mathf.PI / slots;
                float sx = center + Mathf.Cos(angle) * slotRadius;
                float sy = center + Mathf.Sin(angle) * slotRadius;
                if (fine) canvas.FillCircle(sx, sy, 0.9f * k, slot);
                else canvas.SetPixel(Mathf.FloorToInt(sx), Mathf.FloorToInt(sy), slot);
            }

            canvas.FillCircle(center, center, rimRadius * (fine ? 0.40f : 0.36f), capLight);
            if (fine)
            {
                canvas.FillCircle(center, center, rimRadius * 0.26f, cap);
                canvas.FillCircle(center, center, 1.1f * k, slot);
            }

            // Marca de giz na lateral do pneu: ajuda a ver a roda girando.
            int c = Mathf.FloorToInt(center);
            var chalk = new Color32(225, 225, 215, 255);
            int chalkSize = Mathf.RoundToInt((fine ? 2 : 1) * k);
            canvas.FillRect(Mathf.FloorToInt(center + radius * 0.80f) - chalkSize + 1, c - chalkSize + 1, chalkSize, chalkSize, chalk);
            if (slick)
                canvas.FillRect(Mathf.FloorToInt(center - radius * 0.80f), c - chalkSize + 1, chalkSize, chalkSize, chalk);
            return canvas;
        }

        /// <summary>
        /// Roda de liga prateada de cinco raios largos dos esportivos japoneses dos anos 90: aro
        /// polido, cinco janelas escuras entre os raios e o miolo com a tampinha central.
        /// </summary>
        public static PixelCanvas Alloy5(float tireDiameterM, bool slick, float ppu)
        {
            int diameter = Mathf.Max(8, Mathf.RoundToInt(tireDiameterM * ppu));
            var canvas = new PixelCanvas(diameter + 2, diameter + 2);
            float center = (diameter + 2) * 0.5f;
            float radius = diameter * 0.5f;
            float rimRadius = radius * (slick ? 0.54f : 0.66f);
            bool fine = radius >= 11f;
            float k = Mathf.Max(1f, ppu / CarBlueprints.ArtPpu); // detalhes com a espessura do desenho

            canvas.FillCircle(center, center, radius, Rubber);
            if (fine)
            {
                canvas.FillCircle(center, center, radius - 1.5f * k, RubberLight);
                canvas.FillCircle(center, center, rimRadius + 1.5f * k, Rubber);
            }

            var lip = new Color32(214, 218, 224, 255);
            var lipDark = new Color32(128, 132, 140, 255);
            var spoke = new Color32(176, 180, 188, 255);
            var spokeLight = new Color32(226, 230, 236, 255);
            var window = new Color32(30, 30, 36, 255);
            var cap = new Color32(96, 100, 110, 255);
            canvas.FillCircle(center, center, rimRadius, lip);
            canvas.FillCircle(center, center, rimRadius - (fine ? 1.2f : 0.8f) * k, lipDark);
            canvas.FillCircle(center, center, rimRadius - (fine ? 1.8f : 1.1f) * k, spoke);

            // Janelas entre os raios: também deixam a rotação visível.
            float windowRadius = rimRadius * (fine ? 0.22f : 0.24f);
            float windowOrbit = rimRadius * 0.52f;
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 2f * Mathf.PI / 5f + 0.63f;
                float sx = center + Mathf.Cos(angle) * windowOrbit;
                float sy = center + Mathf.Sin(angle) * windowOrbit;
                if (fine)
                {
                    // Janela em gota: mais larga perto do aro, afinando para o miolo.
                    canvas.FillCircle(sx, sy, windowRadius, window);
                    float ox = center + Mathf.Cos(angle) * rimRadius * 0.66f;
                    float oy = center + Mathf.Sin(angle) * rimRadius * 0.66f;
                    canvas.FillCircle(ox, oy, windowRadius * 1.15f, window);
                }
                else canvas.SetPixel(Mathf.FloorToInt(sx), Mathf.FloorToInt(sy), window);
            }

            canvas.FillCircle(center, center, rimRadius * 0.27f, spokeLight);
            if (fine) canvas.FillCircle(center, center, rimRadius * 0.15f, cap);

            int c = Mathf.FloorToInt(center);
            var chalk = new Color32(225, 225, 215, 255);
            int chalkSize = Mathf.RoundToInt((fine ? 2 : 1) * k);
            canvas.FillRect(Mathf.FloorToInt(center + radius * 0.80f) - chalkSize + 1, c - chalkSize + 1, chalkSize, chalkSize, chalk);
            if (slick)
                canvas.FillRect(Mathf.FloorToInt(center - radius * 0.80f), c - chalkSize + 1, chalkSize, chalkSize, chalk);
            return canvas;
        }

        /// <summary>
        /// Roda de liga cinza-chumbo de muitos raios finos dos sedãs de rali dos anos 2000: aro
        /// fino, dez raios retos saindo do miolo e o fundo escuro aparecendo entre eles.
        /// </summary>
        public static PixelCanvas MultiSpoke(float tireDiameterM, bool slick, float ppu)
        {
            int diameter = Mathf.Max(8, Mathf.RoundToInt(tireDiameterM * ppu));
            var canvas = new PixelCanvas(diameter + 2, diameter + 2);
            float center = (diameter + 2) * 0.5f;
            float radius = diameter * 0.5f;
            float rimRadius = radius * (slick ? 0.58f : 0.72f);
            bool fine = radius >= 11f;
            float k = Mathf.Max(1f, ppu / CarBlueprints.ArtPpu); // detalhes com a espessura do desenho

            canvas.FillCircle(center, center, radius, Rubber);
            if (fine)
            {
                canvas.FillCircle(center, center, radius - 1.5f * k, RubberLight);
                canvas.FillCircle(center, center, rimRadius + 1.0f * k, Rubber);
            }

            var lip = new Color32(150, 154, 160, 255);
            var spoke = new Color32(112, 116, 124, 255);
            var barrel = new Color32(26, 26, 32, 255);
            var hub = new Color32(136, 140, 148, 255);
            var nut = new Color32(60, 62, 70, 255);
            canvas.FillCircle(center, center, rimRadius, lip);
            canvas.FillCircle(center, center, rimRadius - (fine ? 1.2f : 0.8f) * k, barrel);

            // Raios finos: também deixam a rotação visível.
            int spokes = fine ? 10 : 5;
            int width = fine ? Mathf.Max(1, Mathf.RoundToInt(k)) : 1;
            float inner = rimRadius * 0.22f;
            float outer = rimRadius - (fine ? 1.0f : 0.6f) * k;
            for (int i = 0; i < spokes; i++)
            {
                float angle = i * 2f * Mathf.PI / spokes + 0.2f;
                float cos = Mathf.Cos(angle);
                float sin = Mathf.Sin(angle);
                for (int w = 0; w < width; w++)
                {
                    float off = w - (width - 1) * 0.5f;
                    float ox = -sin * off;
                    float oy = cos * off;
                    canvas.Line(Mathf.RoundToInt(center + cos * inner + ox), Mathf.RoundToInt(center + sin * inner + oy),
                        Mathf.RoundToInt(center + cos * outer + ox), Mathf.RoundToInt(center + sin * outer + oy), spoke);
                }
            }

            canvas.FillCircle(center, center, rimRadius * 0.26f, hub);
            if (fine) canvas.FillCircle(center, center, rimRadius * 0.11f, nut);

            int c = Mathf.FloorToInt(center);
            var chalk = new Color32(225, 225, 215, 255);
            int chalkSize = Mathf.RoundToInt((fine ? 2 : 1) * k);
            canvas.FillRect(Mathf.FloorToInt(center + radius * 0.80f) - chalkSize + 1, c - chalkSize + 1, chalkSize, chalkSize, chalk);
            if (slick)
                canvas.FillRect(Mathf.FloorToInt(center - radius * 0.80f), c - chalkSize + 1, chalkSize, chalkSize, chalk);
            return canvas;
        }

        /// <summary>
        /// Roda de aço "rally" dos esportivos americanos e nacionais dos anos 70: miolo pintado de
        /// preto com furos ovais, anel de acabamento cromado por fora e calotinha cromada no centro.
        /// </summary>
        public static PixelCanvas Rally(float tireDiameterM, bool slick, float ppu)
        {
            int diameter = Mathf.Max(8, Mathf.RoundToInt(tireDiameterM * ppu));
            var canvas = new PixelCanvas(diameter + 2, diameter + 2);
            float center = (diameter + 2) * 0.5f;
            float radius = diameter * 0.5f;
            float rimRadius = radius * (slick ? 0.52f : 0.64f);
            bool fine = radius >= 11f;
            float k = Mathf.Max(1f, ppu / CarBlueprints.ArtPpu); // detalhes com a espessura do desenho

            canvas.FillCircle(center, center, radius, Rubber);
            if (fine)
            {
                canvas.FillCircle(center, center, radius - 1.5f * k, RubberLight);
                canvas.FillCircle(center, center, rimRadius + 1.5f * k, Rubber);
            }

            var trim = new Color32(206, 210, 218, 255);
            var trimDark = new Color32(120, 124, 134, 255);
            var steel = new Color32(40, 42, 48, 255);
            var steelLight = new Color32(66, 68, 76, 255);
            var slot = new Color32(12, 12, 16, 255);
            var capLight = new Color32(236, 240, 244, 255);
            canvas.FillCircle(center, center, rimRadius, trim);
            canvas.FillCircle(center, center, rimRadius - (fine ? 1.6f : 1.0f) * k, trimDark);
            canvas.FillCircle(center, center, rimRadius - (fine ? 2.4f : 1.4f) * k, steel);
            canvas.FillCircle(center, center, rimRadius * 0.62f, steelLight);

            // Furos ovais do miolo: também deixam a rotação visível.
            int slots = fine ? 5 : 4;
            float slotRadius = rimRadius * 0.66f;
            for (int i = 0; i < slots; i++)
            {
                float angle = i * 2f * Mathf.PI / slots + 0.3f;
                float sx = center + Mathf.Cos(angle) * slotRadius;
                float sy = center + Mathf.Sin(angle) * slotRadius;
                if (fine) canvas.FillCircle(sx, sy, 1.2f * k, slot);
                else canvas.SetPixel(Mathf.FloorToInt(sx), Mathf.FloorToInt(sy), slot);
            }

            canvas.FillCircle(center, center, rimRadius * 0.32f, trim);
            if (fine) canvas.FillCircle(center - 0.6f * k, center + 0.6f * k, rimRadius * 0.14f, capLight);

            int c = Mathf.FloorToInt(center);
            var chalk = new Color32(225, 225, 215, 255);
            int chalkSize = Mathf.RoundToInt((fine ? 2 : 1) * k);
            canvas.FillRect(Mathf.FloorToInt(center + radius * 0.80f) - chalkSize + 1, c - chalkSize + 1, chalkSize, chalkSize, chalk);
            if (slick)
                canvas.FillRect(Mathf.FloorToInt(center - radius * 0.80f), c - chalkSize + 1, chalkSize, chalkSize, chalk);
            return canvas;
        }
    }
}
