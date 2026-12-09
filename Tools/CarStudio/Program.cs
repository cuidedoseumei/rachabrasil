using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using RachaBrasil.Data;
using RachaBrasil.Game;
using UnityEngine;

namespace RachaBrasil.CarStudio
{
    /// <summary>
    /// Estúdio de carros: desenha cada carro do catálogo (perfil com rodas e traseira com pneus)
    /// do mesmo jeito que o jogo desenha e grava em PNG ampliado, para conferir contra as fotos.
    ///
    ///   dotnet run --project Tools/CarStudio -- [pasta de saída] [id do carro]
    ///
    /// Gera um PNG por carro (<c>id.png</c>) e a folha <c>todos.png</c> com o perfil de todos.
    /// </summary>
    public static class Program
    {
        private static readonly Color32 Backdrop = new Color32(86, 90, 98, 255);
        private static readonly Color32 Floor = new Color32(58, 60, 66, 255);

        public static int Main(string[] args)
        {
            string outDir = args.Length > 0 ? args[0] : "car-studio";
            string only = args.Length > 1 ? args[1] : null;
            Directory.CreateDirectory(outDir);

            List<CarData> cars = StarterCatalog.CreateCars();
            var sides = new List<PixelCanvas>();
            int done = 0;
            foreach (CarData car in cars)
            {
                if (only != null && car.id != only) continue;
                CarBlueprint blueprint = CarBlueprints.Find(car.id);
                PixelCanvas side = ComposeSide(car, false);
                PixelCanvas rear = ComposeRear(car, false);
                sides.Add(Scale(side, blueprint != null ? 2 : 4));

                int zoom = blueprint != null ? 4 : 8;
                PixelCanvas sheet = Stack(Backdrop, 12 * zoom / 4, Scale(side, zoom),
                    Scale(ComposeSide(car, true), zoom), Scale(rear, zoom * 3 / 4));
                WritePng(Path.Combine(outDir, car.id + ".png"), sheet);
                done++;

                string kind = blueprint != null ? "projeto: " + blueprint.inspiration : "silhueta genérica (" + car.bodyStyle + ")";
                Console.WriteLine("{0,-28} {1}", car.id, kind);
                if (blueprint != null && Math.Abs(blueprint.wheelbaseM - car.chassis.wheelbaseM) > 0.05f)
                    Console.WriteLine("  AVISO: entre-eixos do projeto ({0:0.00} m) difere da ficha ({1:0.00} m)",
                        blueprint.wheelbaseM, car.chassis.wheelbaseM);
            }

            foreach (CarBlueprint blueprint in CarBlueprints.All)
                if (cars.Find(c => c.id == blueprint.carId) == null)
                    Console.WriteLine("AVISO: projeto '{0}' não tem carro com esse id no catálogo", blueprint.carId);

            if (only == null) WritePng(Path.Combine(outDir, "todos.png"), Grid(sides, 3, 10));
            Console.WriteLine("{0} carro(s) em {1}", done, Path.GetFullPath(outDir));
            return 0;
        }

        // ----------------------------------------------------------- composição

        /// <summary>Carroceria de lado com as duas rodas no lugar, sobre o chão.</summary>
        private static PixelCanvas ComposeSide(CarData car, bool slick)
        {
            CarSideArt art = PlaceholderArt.CreateCarSide(car, slick);
            Sprite body = art.body;
            Sprite wheel = art.wheel;
            float ppu = body.pixelsPerUnit;
            int pad = 6;
            var canvas = new PixelCanvas(body.texture.width + pad * 2, body.texture.height + pad + 3);
            canvas.Clear(Backdrop);
            canvas.FillRect(0, 0, canvas.Width, 3, Floor);

            float pivotX = pad + body.normalizedPivot.x * body.texture.width;
            float groundY = 3f;
            Blit(canvas, body.texture, pad, Mathf.RoundToInt(groundY - body.normalizedPivot.y * body.texture.height));
            BlitCentered(canvas, wheel.texture, pivotX + art.rearAxle.x * ppu, groundY + art.rearAxle.y * ppu);
            BlitCentered(canvas, wheel.texture, pivotX + art.frontAxle.x * ppu, groundY + art.frontAxle.y * ppu);
            return canvas;
        }

        /// <summary>Traseira com os pneus atrás da carroceria, sobre o chão.</summary>
        private static PixelCanvas ComposeRear(CarData car, bool slick)
        {
            CarRearArt art = PlaceholderArt.CreateCarRear(car, car.chassis.stockTireWidthMm, slick);
            Texture2D body = art.body.texture;
            Texture2D tires = art.tires.texture;
            int pad = 8;
            int width = Mathf.Max(body.width, tires.width) + pad * 2;
            var canvas = new PixelCanvas(width, body.height + pad + 3);
            canvas.Clear(Backdrop);
            canvas.FillRect(0, 0, canvas.Width, 3, Floor);
            Blit(canvas, tires, (width - tires.width) / 2, 3);
            Blit(canvas, body, (width - body.width) / 2, Mathf.RoundToInt(3f - art.body.normalizedPivot.y * body.height));
            return canvas;
        }

        private static void Blit(PixelCanvas target, Texture2D source, int x0, int y0)
        {
            for (int y = 0; y < source.height; y++)
                for (int x = 0; x < source.width; x++)
                    target.Blend(x0 + x, y0 + y, source.pixels[y * source.width + x]);
        }

        private static void BlitCentered(PixelCanvas target, Texture2D source, float cx, float cy)
        {
            Blit(target, source, Mathf.RoundToInt(cx - source.width * 0.5f), Mathf.RoundToInt(cy - source.height * 0.5f));
        }

        private static PixelCanvas Scale(PixelCanvas source, int factor)
        {
            var canvas = new PixelCanvas(source.Width * factor, source.Height * factor);
            for (int y = 0; y < canvas.Height; y++)
                for (int x = 0; x < canvas.Width; x++)
                    canvas.Pixels[y * canvas.Width + x] = source.Pixels[(y / factor) * source.Width + x / factor];
            return canvas;
        }

        /// <summary>Empilha as imagens de cima para baixo, centralizadas.</summary>
        private static PixelCanvas Stack(Color32 background, int gap, params PixelCanvas[] parts)
        {
            int width = 0;
            int height = gap;
            foreach (PixelCanvas part in parts)
            {
                width = Mathf.Max(width, part.Width);
                height += part.Height + gap;
            }

            var canvas = new PixelCanvas(width + gap * 2, height);
            canvas.Clear(background);
            int y = height - gap;
            foreach (PixelCanvas part in parts)
            {
                y -= part.Height;
                BlitCanvas(canvas, part, (canvas.Width - part.Width) / 2, y);
                y -= gap;
            }

            return canvas;
        }

        private static PixelCanvas Grid(List<PixelCanvas> parts, int columns, int gap)
        {
            int cellW = 0;
            int cellH = 0;
            foreach (PixelCanvas part in parts)
            {
                cellW = Mathf.Max(cellW, part.Width);
                cellH = Mathf.Max(cellH, part.Height);
            }

            int rows = (parts.Count + columns - 1) / columns;
            var canvas = new PixelCanvas(columns * (cellW + gap) + gap, rows * (cellH + gap) + gap);
            canvas.Clear(Backdrop);
            for (int i = 0; i < parts.Count; i++)
            {
                int column = i % columns;
                int row = i / columns;
                int x = gap + column * (cellW + gap) + (cellW - parts[i].Width) / 2;
                int y = canvas.Height - (row + 1) * (cellH + gap);
                BlitCanvas(canvas, parts[i], x, y);
            }

            return canvas;
        }

        private static void BlitCanvas(PixelCanvas target, PixelCanvas source, int x0, int y0)
        {
            for (int y = 0; y < source.Height; y++)
                for (int x = 0; x < source.Width; x++)
                    target.Blend(x0 + x, y0 + y, source.Pixels[y * source.Width + x]);
        }

        // ------------------------------------------------------------------ PNG

        private static void WritePng(string path, PixelCanvas canvas)
        {
            using (var file = File.Create(path))
            {
                file.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, 0, 8);

                var header = new byte[13];
                WriteInt(header, 0, canvas.Width);
                WriteInt(header, 4, canvas.Height);
                header[8] = 8;  // 8 bits por canal
                header[9] = 6;  // RGBA
                WriteChunk(file, "IHDR", header);

                using (var data = new MemoryStream())
                {
                    using (var zlib = new ZLibStream(data, CompressionLevel.Optimal, true))
                    {
                        var row = new byte[1 + canvas.Width * 4];
                        // O PNG começa pela linha de cima; a tela de pixels, pela de baixo.
                        for (int y = canvas.Height - 1; y >= 0; y--)
                        {
                            for (int x = 0; x < canvas.Width; x++)
                            {
                                Color32 color = canvas.Pixels[y * canvas.Width + x];
                                row[1 + x * 4] = color.r;
                                row[2 + x * 4] = color.g;
                                row[3 + x * 4] = color.b;
                                row[4 + x * 4] = color.a;
                            }

                            zlib.Write(row, 0, row.Length);
                        }
                    }

                    WriteChunk(file, "IDAT", data.ToArray());
                }

                WriteChunk(file, "IEND", new byte[0]);
            }
        }

        private static void WriteInt(byte[] buffer, int offset, int value)
        {
            buffer[offset] = (byte)(value >> 24);
            buffer[offset + 1] = (byte)(value >> 16);
            buffer[offset + 2] = (byte)(value >> 8);
            buffer[offset + 3] = (byte)value;
        }

        private static void WriteChunk(Stream stream, string type, byte[] data)
        {
            var length = new byte[4];
            WriteInt(length, 0, data.Length);
            stream.Write(length, 0, 4);

            var typed = new byte[4 + data.Length];
            for (int i = 0; i < 4; i++) typed[i] = (byte)type[i];
            Buffer.BlockCopy(data, 0, typed, 4, data.Length);
            stream.Write(typed, 0, typed.Length);

            var crc = new byte[4];
            WriteInt(crc, 0, (int)Crc32(typed));
            stream.Write(crc, 0, 4);
        }

        private static uint[] crcTable;

        private static uint Crc32(byte[] bytes)
        {
            if (crcTable == null)
            {
                crcTable = new uint[256];
                for (uint n = 0; n < 256; n++)
                {
                    uint c = n;
                    for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
                    crcTable[n] = c;
                }
            }

            uint crc = 0xFFFFFFFFu;
            foreach (byte b in bytes) crc = crcTable[(crc ^ b) & 0xFF] ^ (crc >> 8);
            return crc ^ 0xFFFFFFFFu;
        }
    }
}
