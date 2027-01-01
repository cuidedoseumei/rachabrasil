using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using RachaBrasil.Data;
using RachaBrasil.Race;

namespace RachaBrasil.Network
{
    public enum LiveMessage : byte
    {
        /// <summary>Primeira mensagem dos dois lados: versões, nome.</summary>
        Hello = 1,
        /// <summary>Pista, distância e pinheirinho (só quem criou a sala manda).</summary>
        Track = 2,
        Car = 3,
        Ready = 4,
        Start = 5,
        Status = 6,
        Tree = 7,
        Launch = 8,
        Samples = 9,
        Marks = 10,
        Result = 11,
        /// <summary>Só para o outro saber que a conexão está viva.</summary>
        Ping = 12,
        Bye = 13
    }

    /// <summary>
    /// O formato das mensagens do x1 ao vivo. Binário e enxuto: uma amostra de telemetria tem 14 bytes, e
    /// uma puxada inteira passa em poucos kB. Mensagem maior que um pacote (o carro com os mapas da
    /// injeção) vai em pedaços.
    /// </summary>
    public static class LiveProtocol
    {
        /// <summary>Aumente quando o formato mudar: versões diferentes não se conectam.</summary>
        public const int Version = 2;
        /// <summary>Cabe num pacote de internet com folga para o cabeçalho do serviço.</summary>
        public const int MaxPacketBytes = 1000;
        /// <summary>Nada legítimo chega perto disto.</summary>
        public const int MaxMessageBytes = 64 * 1024;
        public const int MaxNameLength = 24;

        // ------------------------------------------------------------ pedaços

        /// <summary>Corta a mensagem em pacotes: 1 byte (1 = último pedaço) + conteúdo.</summary>
        public static void Send(ILiveLink link, byte[] message, byte[] packet)
        {
            int offset = 0;
            do
            {
                int size = Math.Min(MaxPacketBytes - 1, message.Length - offset);
                packet[0] = (byte)(offset + size >= message.Length ? 1 : 0);
                Buffer.BlockCopy(message, offset, packet, 1, size);
                link.Send(packet, size + 1);
                offset += size;
            } while (offset < message.Length);
        }

        // ------------------------------------------------------------- corrida

        public static void Write(BinaryWriter w, LiveStatus s)
        {
            w.Write((byte)s.stage);
            w.Write(s.armed);
            w.Write(s.throttle);
            w.Write(s.tireTemp01);
            w.Write(s.rpm);
            w.Write(s.boostBar);
        }

        public static LiveStatus ReadStatus(BinaryReader r)
        {
            return new LiveStatus
            {
                stage = (LaneStage)Range(r.ReadByte(), 0, (int)LaneStage.Done),
                armed = r.ReadBoolean(),
                throttle = Number(r, 0f, 1f),
                tireTemp01 = Number(r, 0f, 1.5f),
                rpm = Number(r, 0f, 30000f),
                boostBar = Number(r, -2f, 20f)
            };
        }

        public static void Write(BinaryWriter w, int firstIndex, GhostSample[] samples, int count)
        {
            w.Write((ushort)firstIndex);
            w.Write((ushort)count);
            for (int i = 0; i < count; i++)
            {
                GhostSample s = samples[i];
                w.Write(s.distanceCm);
                w.Write((ushort)Clamp(s.speedCms, 0, ushort.MaxValue));
                w.Write((ushort)Clamp(s.rpm, 0, ushort.MaxValue));
                w.Write((ushort)Clamp(s.gearAndFlags, 0, ushort.MaxValue));
                w.Write((short)Clamp(s.boostCentibar, short.MinValue, short.MaxValue));
                w.Write((short)Clamp(s.slipPercent, short.MinValue, short.MaxValue));
            }
        }

        public static GhostSample[] ReadSamples(BinaryReader r, out int firstIndex)
        {
            firstIndex = r.ReadUInt16();
            int count = Range(r.ReadUInt16(), 1, GhostRecorder.MaxSamples + 1);
            var samples = new GhostSample[count];
            for (int i = 0; i < count; i++)
                samples[i] = new GhostSample
                {
                    distanceCm = Range(r.ReadInt32(), -1000, 1000000),
                    speedCms = r.ReadUInt16(),
                    rpm = r.ReadUInt16(),
                    gearAndFlags = r.ReadUInt16(),
                    boostCentibar = r.ReadInt16(),
                    slipPercent = r.ReadInt16()
                };
            return samples;
        }

        public static void Write(BinaryWriter w, GhostTrace t)
        {
            w.Write(t.finished);
            w.Write((byte)t.failure);
            w.Write(t.failureDistanceM);
            w.Write(t.time60ft);
            w.Write(t.time100);
            w.Write(t.time201);
            w.Write(t.speed201Ms);
            w.Write(t.time300);
            w.Write(t.time402);
            w.Write(t.speed402Ms);
            w.Write(t.finishTime);
            w.Write(t.finishSpeedMs);
        }

        public static GhostTrace ReadMarks(BinaryReader r)
        {
            return new GhostTrace
            {
                finished = r.ReadBoolean(),
                failure = ReadEnum<FailureType>(r),
                failureDistanceM = Number(r),
                time60ft = Number(r),
                time100 = Number(r),
                time201 = Number(r),
                speed201Ms = Number(r),
                time300 = Number(r),
                time402 = Number(r),
                speed402Ms = Number(r),
                finishTime = Number(r),
                finishSpeedMs = Number(r)
            };
        }

        public static void Write(BinaryWriter w, LaneResult r)
        {
            w.Write(r.launched);
            w.Write(r.reactionTime);
            w.Write(r.exactReaction);
            w.Write(r.exactTotal);
            w.Write(r.finished);
            w.Write(r.elapsedTime);
            w.Write(r.time60ft);
            w.Write(r.time100);
            w.Write(r.time201);
            w.Write(r.speed201Kmh);
            w.Write(r.time300);
            w.Write(r.time402);
            w.Write(r.speed402Kmh);
            w.Write(r.trapSpeedKmh);
            w.Write(r.totalTime);
            w.Write((byte)r.failure);
            w.Write(r.failureDistanceM);
            w.Write((byte)r.foul);
            w.Write(r.parachuteRequired);
            w.Write(r.parachuteDeployed);
            w.Write(r.overran);
            w.Write(r.gaveUp);
            w.Write(r.tireTempAtLaunch);
        }

        public static LaneResult ReadResult(BinaryReader r)
        {
            return new LaneResult
            {
                launched = r.ReadBoolean(),
                reactionTime = Number(r),
                exactReaction = Number(r),
                exactTotal = Number(r),
                finished = r.ReadBoolean(),
                elapsedTime = Number(r),
                time60ft = Number(r),
                time100 = Number(r),
                time201 = Number(r),
                speed201Kmh = Number(r),
                time300 = Number(r),
                time402 = Number(r),
                speed402Kmh = Number(r),
                trapSpeedKmh = Number(r),
                totalTime = Number(r),
                failure = (FailureType)ReadEnum<FailureType>(r),
                failureDistanceM = Number(r),
                foul = (LaneFoul)ReadEnum<LaneFoul>(r),
                parachuteRequired = r.ReadBoolean(),
                parachuteDeployed = r.ReadBoolean(),
                overran = r.ReadBoolean(),
                gaveUp = r.ReadBoolean(),
                tireTempAtLaunch = Number(r)
            };
        }

        // --------------------------------------------------------- conferência

        /// <summary>Um número de verdade (o outro lado pode mandar qualquer coisa).</summary>
        public static float Number(BinaryReader r, float min = -100000f, float max = 100000f)
        {
            float value = r.ReadSingle();
            if (!(value >= min && value <= max)) throw new InvalidDataException("número fora da faixa");
            return value;
        }

        public static int Range(int value, int min, int max)
        {
            if (value < min || value > max) throw new InvalidDataException("valor fora da faixa");
            return value;
        }

        private static int ReadEnum<T>(BinaryReader r)
        {
            int value = r.ReadByte();
            if (!Enum.IsDefined(typeof(T), value)) throw new InvalidDataException("valor desconhecido");
            return value;
        }

        private static int Clamp(int value, int min, int max)
        {
            return value < min ? min : (value > max ? max : value);
        }

        /// <summary>O nome do outro sem quebras de linha nem marcas de texto rico, e de tamanho razoável.</summary>
        public static string CleanName(string name)
        {
            var text = new StringBuilder();
            for (int i = 0; name != null && i < name.Length && text.Length < MaxNameLength; i++)
                if (!char.IsControl(name[i]) && "<>{}".IndexOf(name[i]) < 0)
                    text.Append(name[i]);
            string clean = text.ToString().Trim();
            return clean.Length > 0 ? clean : "Adversário";
        }

        /// <summary>A marca do catálogo deste jogo, para comparar com a do outro (ver <see cref="CatalogMark"/>).</summary>
        public static CatalogMark MarkOf(GameDatabase database)
        {
            var mark = new CatalogMark { ids = 17 };
            Mix(ref mark, database.cars);
            Mix(ref mark, database.parts);
            Mix(ref mark, database.tracks);
            return mark;
        }

        // Um texto entre aspas (com os dois-pontos, se for nome de campo) ou um número.
        private static readonly Regex JsonToken = new Regex(
            "\"(?:[^\"\\\\]|\\\\.)*\"(\\s*:)?|-?[0-9]+(?:\\.[0-9]+)?(?:[eE][+-]?[0-9]+)?", RegexOptions.CultureInvariant);

        private static void Mix<T>(ref CatalogMark mark, List<T> items)
        {
            unchecked
            {
                for (int i = 0; i < items.Count; i++)
                {
                    // Referência de imagem é um número que muda a cada vez que o jogo abre: fica de fora.
                    string json = Regex.Replace(UnityEngine.JsonUtility.ToJson(items[i]),
                        "\"(sideSprite|wheelSprite)\":(\\{[^}]*\\}|null),?", "");
                    bool isId = false;
                    int position = 0;
                    for (Match token = JsonToken.Match(json); token.Success; token = token.NextMatch())
                    {
                        string text = token.Value;
                        if (text[0] == '"')
                        {
                            bool field = token.Groups[1].Success;
                            // Dos textos só contam os nomes dos campos e os IDs: descrição pode trazer número
                            // escrito do jeito do idioma do aparelho.
                            if (field || isId)
                                for (int c = 0; c < text.Length; c++) mark.ids = mark.ids * 31 + text[c];
                            isId = field && text.StartsWith("\"id\"", StringComparison.Ordinal);
                            continue;
                        }

                        isId = false;
                        double value = double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
                        double size = Math.Log(1.0 + Math.Abs(value));
                        // O peso pela posição evita que dois números trocados de lugar passem por iguais.
                        mark.numbers += (value < 0.0 ? -size : size) * (1.0 + position++ % 13 * 0.1);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Diz se dois jogos têm a mesma ficha de carros, peças e pistas (com fichas diferentes a corrida não seria
    /// justa). Os números entram numa soma comparada com folga: a última casa de uma conta pode sair diferente no
    /// PC e no celular mesmo com o código igual, e comparar tudo ao pé da letra recusava jogos da mesma versão.
    /// </summary>
    public struct CatalogMark
    {
        /// <summary>Pega uma mudança de 0,1% num número qualquer; o arredondamento fica muito abaixo disso.</summary>
        private const double Tolerance = 0.001;

        public int ids;
        public double numbers;

        public bool Matches(CatalogMark other)
        {
            return ids == other.ids && Math.Abs(numbers - other.numbers) < Tolerance;
        }

        public override string ToString()
        {
            return ids.ToString("X8") + "/" + numbers.ToString("F5", CultureInfo.InvariantCulture);
        }
    }
}
