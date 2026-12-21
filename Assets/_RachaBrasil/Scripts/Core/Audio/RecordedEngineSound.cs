using System;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.Audio
{
    /// <summary>Qual dos sons de motor gerados para o carro toca.</summary>
    public enum EngineSoundVariant
    {
        /// <summary>Motor como saiu de fábrica: escape abafado.</summary>
        Original = 0,
        /// <summary>Motor preparado: escape mais aberto.</summary>
        Esportivo = 1
    }

    /// <summary>
    /// Laços de motor gerados fora do jogo (com o enginesound, ver Tools/EngineAudio) para um carro
    /// específico. Ficam em Resources, em <see cref="ResourcesRoot"/>/&lt;id do carro&gt;/&lt;variante&gt;/,
    /// como WAV de 16 bits renomeado para .bytes: b0_carga, b0_solto, b1_carga... (faixa de giro de
    /// <see cref="EngineSoundModel.BandRpm"/>, pé embaixo ou pé fora). Carro sem laços gerados
    /// continua com o som sintetizado pelo <see cref="SoundSynth"/>.
    /// </summary>
    public static class RecordedEngineSound
    {
        public const string ResourcesRoot = "Audio/Motores";

        /// <summary>
        /// O som esportivo entra quando o motor deixa de ser original no que muda o escape e a
        /// admissão: cabeçote, comando, admissão, escape, injeção programável ou turbina acima da
        /// peça de fábrica. Miolo, molas, módulo só de corte, câmbio, suspensão e pneus não mudam o ronco.
        /// </summary>
        public static EngineSoundVariant VariantOf(CarBuild build)
        {
            if (build == null) return EngineSoundVariant.Original;
            PartData module = build.GetPart(PartSlot.Modulo);
            if (IsPrepared(build.GetPart(PartSlot.Cabecote)) || IsPrepared(build.GetPart(PartSlot.Comando)) ||
                IsPrepared(build.GetPart(PartSlot.Admissao)) || IsPrepared(build.GetPart(PartSlot.Escape)) ||
                IsPrepared(build.GetPart(PartSlot.ColetorEscape)) ||
                (module != null && module.isProgrammable) || IsPrepared(build.GetPart(PartSlot.Turbina)))
                return EngineSoundVariant.Esportivo;
            return EngineSoundVariant.Original;
        }

        private static bool IsPrepared(PartData part)
        {
            return part != null && part.tier > 0;
        }

        public static string VariantFolder(EngineSoundVariant variant)
        {
            return variant == EngineSoundVariant.Esportivo ? "esportivo" : "original";
        }

        /// <summary>Caminho em Resources (sem extensão) de um laço.</summary>
        public static string ResourcePath(string carId, EngineSoundVariant variant, int band, bool load)
        {
            return ResourcesRoot + "/" + LoopCarId(carId) + "/" + VariantFolder(variant) + "/b" + band + (load ? "_carga" : "_solto");
        }

        /// <summary>
        /// De que carro saem os laços: carro com o mesmo motor de outro usa os laços dele, sem
        /// repetir os arquivos. O Virtusão TSI tem o mesmo 1.0 TSI do Upzinho, e o Focão II o mesmo
        /// Duratec 2.0 do Focão.
        /// </summary>
        public static string LoopCarId(string carId)
        {
            if (carId == "virtusao_tsi") return "upzinho_tsi";
            if (carId == "focao_dois") return "focao_glx";
            return carId;
        }

        /// <summary>
        /// Rotação em que o laço foi gerado: o laço tem um número inteiro de ciclos do motor (duas
        /// voltas cada), então a rotação sai do tamanho dele, perto da faixa pedida.
        /// </summary>
        public static float LoopRpm(int sampleCount, int sampleRate, float bandRpm)
        {
            if (sampleCount <= 0 || sampleRate <= 0 || bandRpm <= 0f) return bandRpm;
            double cycles = Math.Round(sampleCount * (double)bandRpm / (120.0 * sampleRate));
            if (cycles < 1.0) cycles = 1.0;
            return (float)(cycles * 120.0 * sampleRate / sampleCount);
        }

        /// <summary>
        /// Lê um WAV PCM de 16 bits (mono; estéreo vira mono). Devolve false para qualquer outro
        /// formato ou arquivo quebrado.
        /// </summary>
        public static bool TryReadWav(byte[] bytes, out float[] samples, out int sampleRate)
        {
            samples = null;
            sampleRate = 0;
            if (bytes == null || bytes.Length < 44 || !Tag(bytes, 0, "RIFF") || !Tag(bytes, 8, "WAVE")) return false;

            int channels = 0;
            int bits = 0;
            int pos = 12;
            while (pos + 8 <= bytes.Length)
            {
                int size = BitConverter.ToInt32(bytes, pos + 4);
                int body = pos + 8;
                if (size < 0 || body + size > bytes.Length) size = bytes.Length - body;

                if (Tag(bytes, pos, "fmt ") && size >= 16)
                {
                    int format = BitConverter.ToUInt16(bytes, body);
                    channels = BitConverter.ToUInt16(bytes, body + 2);
                    sampleRate = BitConverter.ToInt32(bytes, body + 4);
                    bits = BitConverter.ToUInt16(bytes, body + 14);
                    if (format != 1 || bits != 16 || channels < 1 || channels > 2 || sampleRate <= 0) return false;
                }
                else if (Tag(bytes, pos, "data"))
                {
                    if (channels == 0) return false;
                    int frames = size / (2 * channels);
                    if (frames <= 0) return false;
                    samples = new float[frames];
                    for (int i = 0; i < frames; i++)
                    {
                        float sum = 0f;
                        for (int c = 0; c < channels; c++)
                            sum += BitConverter.ToInt16(bytes, body + (i * channels + c) * 2) / 32768f;
                        samples[i] = sum / channels;
                    }

                    return true;
                }

                pos = body + size + (size & 1);
            }

            return false;
        }

        private static bool Tag(byte[] bytes, int at, string tag)
        {
            for (int i = 0; i < 4; i++)
                if (bytes[at + i] != (byte)tag[i]) return false;
            return true;
        }
    }
}
