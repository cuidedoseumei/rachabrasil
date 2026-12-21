using System;
using System.IO;
using System.IO.Compression;
using RachaBrasil.Game;
using UnityEngine;

namespace RachaBrasil.TrackStudio
{
    /// <summary>Grava uma <see cref="PixelCanvas"/> em PNG (mesmo código do CarStudio).</summary>
    public static class Png
    {
        public static void WritePng(string path, PixelCanvas canvas)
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
