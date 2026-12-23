using System;

namespace RachaBrasil.Audio
{
    /// <summary>Os sons curtos do jogo (tocam uma vez).</summary>
    public enum Sfx
    {
        UiClick = 0,
        /// <summary>Ação principal confirmada (botão amarelo).</summary>
        UiConfirm = 1,
        UiBack = 2,
        UiToggle = 3,
        /// <summary>Não pode: falta dinheiro, peça errada...</summary>
        UiDenied = 4,
        /// <summary>Dinheiro entrando ou saindo: compra, venda, prêmio.</summary>
        Cash = 5,
        /// <summary>Feixe de Pre-Stage/Stage acendendo.</summary>
        TreeStage = 6,
        TreeAmber = 7,
        TreeGreen = 8,
        /// <summary>Luz vermelha: queimou a largada.</summary>
        TreeRed = 9,
        Shift = 10,
        /// <summary>Válvula de alívio do turbo ao tirar o pé na troca.</summary>
        BlowOff = 11,
        /// <summary>Pneu mordendo o asfalto na largada.</summary>
        Launch = 12,
        FinishLine = 13,
        /// <summary>Motor ou câmbio quebrando.</summary>
        EngineBlow = 14,
        Parachute = 15,
        /// <summary>Passou da área de escape.</summary>
        Crash = 16,
        Win = 17,
        Lose = 18,

        // ---- Quebras: cada tipo tem o seu som (ver BreakdownEffects)
        /// <summary>Biela saindo pelo bloco: estouro, ferro batendo e peças caindo.</summary>
        RodThrough = 19,
        /// <summary>Pistão furado ou quebrado: baque abafado e o respiro soprando.</summary>
        PistonHoled = 20,
        /// <summary>Junta queimada: estalo e o chiado do vapor.</summary>
        GasketBlown = 21,
        /// <summary>Válvula batendo no pistão: clanque e pipocos no escape.</summary>
        ValveDropped = 22,
        /// <summary>Motor de nitrometano explodindo: estrondo, fogo e ferro chovendo.</summary>
        NitroExplosion = 23,
        /// <summary>Câmbio estourando: engrenagem moendo e o estalo da caixa.</summary>
        GearboxGrenade = 24,
        /// <summary>Semieixo partindo: estalo seco e baque.</summary>
        AxleSnap = 25,
        /// <summary>Turbina estourando: grito do rotor, raspado e o sopro.</summary>
        TurboGrenade = 26,
        /// <summary>Virabrequim partindo: baque grave e o motor rangendo até parar.</summary>
        CrankSnap = 27,
        /// <summary>Bloco rachando: trinco e água borbulhando.</summary>
        BlockCrack = 28,
        /// <summary>Cabeçote trincando: estalo agudo e vapor.</summary>
        HeadCrack = 29,
        /// <summary>Plateia fazendo "ôôô" quando um carro quebra.</summary>
        CrowdGasp = 30,
        /// <summary>O fogo pegando no cofre: "fuuum".</summary>
        FireWhoosh = 31,

        // ---- Nitro (óxido nitroso): ver NitroSoundModel
        /// <summary>Purga no alinhamento: estalo do solenoide e o jato de óxido (a nuvem branca).</summary>
        NitroPurge = 32,
        /// <summary>Nitro abrindo na puxada: estalo dos solenoides e o gás entrando de golpe.</summary>
        NitroOn = 33,
        /// <summary>Nitro fechando: o solenoide estala e o sopro corta seco.</summary>
        NitroOff = 34
    }

    /// <summary>Os sons contínuos. Todos emendam o fim no começo sem estalo.</summary>
    public enum SoundLoop
    {
        /// <summary>Fundo dos menus: oficina vazia, com o zumbido da rede elétrica.</summary>
        GarageAmbience = 0,
        /// <summary>Fundo da pista: arquibancada ao longe e vento.</summary>
        TrackAmbience = 1,
        TireScreech = 2,
        Wind = 3,
        /// <summary>Estouros do corte de giro e do two-step.</summary>
        LimiterPops = 4,
        TurboWhistle = 5,
        /// <summary>Plateia conversando na arquibancada.</summary>
        CrowdMurmur = 6,
        /// <summary>Plateia torcendo: gritos, assobios e palmas.</summary>
        CrowdCheer = 7,

        // ---- Sintomas (antes de quebrar) e o que continua soando depois da quebra
        /// <summary>Biela batendo: martelada metálica a cada volta (gravada a 3000 rpm).</summary>
        SymptomKnock = 8,
        /// <summary>Detonação: "grilo" metálico agudo, irregular (gravada a 3000 rpm).</summary>
        SymptomPing = 9,
        /// <summary>Câmbio uivando e estalando um dente lascado (gravado a 20 m/s de roda).</summary>
        SymptomGearWhine = 10,
        /// <summary>Rolamento da turbina indo embora: apito agudo tremendo e raspando.</summary>
        SymptomTurboScreech = 11,
        /// <summary>Pressão vazando pela junta: chiado pulsando.</summary>
        SymptomHiss = 12,
        /// <summary>Fogo crepitando no cofre.</summary>
        FireCrackle = 13,
        /// <summary>Vapor escapando do radiador e do bloco.</summary>
        SteamHiss = 14,
        /// <summary>Pedaços soltos batendo dentro do motor ou da caixa enquanto o carro rola.</summary>
        BrokenRattle = 15,
        /// <summary>Nitro aberto: o sopro do óxido entrando pela admissão, por baixo do motor.</summary>
        NitroFlow = 16
    }

    /// <summary>
    /// Todo o som do jogo, sintetizado em código: não existe nenhum arquivo de áudio no projeto.
    /// Cada método devolve as amostras (mono, -1..1, <see cref="SampleRate"/> Hz) e é determinístico:
    /// a mesma chamada devolve sempre o mesmo som, no editor, no celular e nos testes.
    ///
    /// Não depende do Unity. Quem transforma as amostras em <c>AudioClip</c> e decide quando tocar
    /// é o <c>GameAudio</c>, na camada do jogo.
    /// </summary>
    public static partial class SoundSynth
    {
        public const int SampleRate = 44100;

        /// <summary>Toda ponta de som curto entra e sai em rampa: ponta seca estala.</summary>
        public const float FadeMs = 5f;

        private const double TwoPi = Math.PI * 2.0;

        private enum Wave
        {
            Sine,
            Triangle,
            /// <summary>Quadrada de cantos arredondados (menos áspera que a quadrada pura).</summary>
            SoftSquare,
            /// <summary>Dente de serra com oito harmônicos (sem o chiado de serrilhado).</summary>
            Saw
        }

        private enum Filter
        {
            LowPass,
            BandPass,
            HighPass
        }

        /// <summary>Gerador de ruído próprio: igual em qualquer plataforma (o <c>System.Random</c> não é).</summary>
        private struct Rng
        {
            private uint state;

            public Rng(uint seed)
            {
                state = seed == 0u ? 0x9E3779B9u : seed;
            }

            public float Next01()
            {
                state ^= state << 13;
                state ^= state >> 17;
                state ^= state << 5;
                return (state & 0xFFFFFFu) / 16777216f;
            }

            /// <summary>-1..1.</summary>
            public float Signed()
            {
                return Next01() * 2f - 1f;
            }

            public float Range(float min, float max)
            {
                return min + (max - min) * Next01();
            }
        }

        // =====================================================================
        //  SONS CURTOS
        // =====================================================================

        public static float[] Create(Sfx id)
        {
            float[] data;
            var rng = new Rng(0xA53C9E11u + (uint)id * 7919u);

            switch (id)
            {
                case Sfx.UiClick:
                    // Estalo de 20 ms de ruído filtrado.
                    data = Buffer(0.030f);
                    AddNoise(data, 0f, 0.020f, 0.9f, 170f, Filter.BandPass, 2600f, 1800f, 1.4f, ref rng);
                    break;

                case Sfx.UiConfirm:
                    // Seno subindo de 880 para 1320 Hz em 90 ms, caindo rápido.
                    data = Buffer(0.110f);
                    AddTone(data, 0f, 0.090f, 880f, 1320f, 0.8f, 26f, Wave.Sine);
                    AddTone(data, 0f, 0.090f, 1760f, 2640f, 0.18f, 34f, Wave.Sine);
                    break;

                case Sfx.UiBack:
                    data = Buffer(0.110f);
                    AddTone(data, 0f, 0.090f, 620f, 410f, 0.75f, 24f, Wave.Sine);
                    break;

                case Sfx.UiToggle:
                    data = Buffer(0.060f);
                    AddTone(data, 0f, 0.045f, 990f, 990f, 0.6f, 60f, Wave.Triangle);
                    AddNoise(data, 0f, 0.008f, 0.35f, 300f, Filter.HighPass, 3000f, 3000f, 0.8f, ref rng);
                    break;

                case Sfx.UiDenied:
                    // Dois toques graves e ásperos: "não pode".
                    data = Buffer(0.300f);
                    AddTone(data, 0f, 0.110f, 233f, 220f, 0.7f, 9f, Wave.SoftSquare);
                    AddTone(data, 0.140f, 0.140f, 196f, 175f, 0.7f, 8f, Wave.SoftSquare);
                    LowPass(data, 2800f);
                    break;

                case Sfx.Cash:
                    // Caixa registradora: dois sinos agudos em sequência.
                    data = Buffer(0.420f);
                    AddTone(data, 0f, 0.090f, 1568f, 1568f, 0.55f, 30f, Wave.Sine);
                    AddTone(data, 0f, 0.090f, 3136f, 3136f, 0.14f, 40f, Wave.Sine);
                    AddTone(data, 0.075f, 0.330f, 2093f, 2093f, 0.7f, 11f, Wave.Sine);
                    AddTone(data, 0.075f, 0.330f, 4186f, 4186f, 0.16f, 16f, Wave.Sine);
                    AddNoise(data, 0f, 0.012f, 0.25f, 260f, Filter.HighPass, 4000f, 4000f, 0.8f, ref rng);
                    break;

                case Sfx.TreeStage:
                    // Relé da lâmpada de alinhamento.
                    data = Buffer(0.080f);
                    AddNoise(data, 0f, 0.012f, 0.6f, 260f, Filter.BandPass, 1900f, 1400f, 1.2f, ref rng);
                    AddTone(data, 0.004f, 0.060f, 660f, 640f, 0.45f, 42f, Wave.Triangle);
                    break;

                case Sfx.TreeAmber:
                    data = Buffer(0.200f);
                    AddTone(data, 0f, 0.160f, 523.25f, 523.25f, 0.6f, 9f, Wave.SoftSquare);
                    LowPass(data, 3200f);
                    break;

                case Sfx.TreeGreen:
                    // Uma oitava acima dos amarelos e bem mais longo: é a hora.
                    data = Buffer(0.520f);
                    AddTone(data, 0f, 0.480f, 1046.5f, 1046.5f, 0.6f, 5.5f, Wave.SoftSquare);
                    AddTone(data, 0f, 0.480f, 1568f, 1568f, 0.2f, 8f, Wave.Sine);
                    LowPass(data, 5200f);
                    break;

                case Sfx.TreeRed:
                    // Buzina de reprovação.
                    data = Buffer(0.620f);
                    AddTone(data, 0f, 0.580f, 155f, 150f, 0.55f, 1.6f, Wave.Saw);
                    AddTone(data, 0f, 0.580f, 233f, 226f, 0.4f, 1.6f, Wave.Saw);
                    LowPass(data, 2000f);
                    break;

                case Sfx.Shift:
                    // Tranco de câmbio: baque grave e estalo metálico.
                    data = Buffer(0.120f);
                    AddTone(data, 0f, 0.085f, 240f, 95f, 0.8f, 34f, Wave.Triangle);
                    AddNoise(data, 0f, 0.022f, 0.75f, 170f, Filter.BandPass, 2200f, 1300f, 1.6f, ref rng);
                    AddTone(data, 0.006f, 0.060f, 1250f, 1180f, 0.26f, 60f, Wave.Triangle);
                    break;

                case Sfx.BlowOff:
                    // "Psssh" do turbo: chiado que desce de tom e termina tremendo.
                    data = Buffer(0.380f);
                    AddNoise(data, 0f, 0.340f, 0.9f, 9f, Filter.BandPass, 3400f, 1100f, 1.1f, ref rng);
                    Tremolo(data, 0.110f, 0.340f, 34f, 0.6f);
                    break;

                case Sfx.Launch:
                    // Pneu mordendo o asfalto: cantada curta e o baque do tranco.
                    data = Buffer(0.320f);
                    AddNoise(data, 0f, 0.280f, 0.75f, 10f, Filter.BandPass, 1500f, 950f, 7f, ref rng);
                    AddNoise(data, 0f, 0.200f, 0.3f, 14f, Filter.HighPass, 3200f, 3200f, 0.9f, ref rng);
                    AddTone(data, 0f, 0.110f, 170f, 70f, 0.7f, 26f, Wave.Triangle);
                    break;

                case Sfx.FinishLine:
                    // Passagem pela fotocélula: sopro e um bipe agudo.
                    data = Buffer(0.360f);
                    AddNoise(data, 0f, 0.320f, 0.55f, 7f, Filter.BandPass, 500f, 2600f, 1.5f, ref rng);
                    AddTone(data, 0.020f, 0.130f, 1975f, 1975f, 0.4f, 20f, Wave.Sine);
                    break;

                case Sfx.EngineBlow:
                    // Estouro, peças batendo e o vapor escapando.
                    data = Buffer(1.300f);
                    AddNoise(data, 0f, 0.260f, 1.3f, 15f, Filter.LowPass, 2600f, 500f, 0.9f, ref rng);
                    AddTone(data, 0f, 0.220f, 180f, 60f, 1f, 13f, Wave.Triangle);
                    for (int i = 0; i < 7; i++)
                    {
                        float at = 0.060f + i * rng.Range(0.045f, 0.090f);
                        float pitch = rng.Range(900f, 3400f);
                        AddTone(data, at, 0.110f, pitch, pitch * 0.97f, rng.Range(0.12f, 0.30f), 38f, Wave.Triangle);
                    }

                    AddNoise(data, 0.120f, 1.150f, 0.3f, 2.8f, Filter.BandPass, 3200f, 1500f, 0.8f, ref rng);
                    break;

                case Sfx.Parachute:
                    // Tecido abrindo de uma vez e batendo no vento.
                    data = Buffer(0.700f);
                    AddNoise(data, 0f, 0.650f, 0.9f, 5f, Filter.LowPass, 1700f, 320f, 0.9f, ref rng);
                    AddTone(data, 0f, 0.140f, 85f, 46f, 0.7f, 20f, Wave.Sine);
                    Tremolo(data, 0.140f, 0.650f, 17f, 0.45f);
                    break;

                case Sfx.Crash:
                    data = Buffer(0.650f);
                    AddTone(data, 0f, 0.240f, 150f, 50f, 1f, 13f, Wave.Triangle);
                    AddNoise(data, 0f, 0.560f, 0.85f, 7f, Filter.LowPass, 2600f, 380f, 0.9f, ref rng);
                    for (int i = 0; i < 5; i++)
                    {
                        float at = 0.050f + i * rng.Range(0.050f, 0.090f);
                        AddNoise(data, at, 0.050f, rng.Range(0.2f, 0.4f), 60f, Filter.BandPass, rng.Range(1200f, 3600f), 900f, 3f, ref rng);
                    }

                    break;

                case Sfx.Win:
                    // Tríade maior subindo (dó, mi, sol) e a oitava segurando.
                    data = Buffer(0.980f);
                    AddNote(data, 0f, 0.150f, 523.25f, 0.5f, 11f);
                    AddNote(data, 0.120f, 0.150f, 659.25f, 0.5f, 11f);
                    AddNote(data, 0.240f, 0.150f, 783.99f, 0.5f, 11f);
                    AddNote(data, 0.360f, 0.580f, 1046.5f, 0.55f, 4.2f);
                    AddNote(data, 0.360f, 0.580f, 783.99f, 0.25f, 4.2f);
                    LowPass(data, 5200f);
                    break;

                case Sfx.Lose:
                    // Três notas descendo em menor (sol, mi bemol, dó), sem pressa.
                    data = Buffer(0.950f);
                    AddTone(data, 0f, 0.230f, 392f, 392f, 0.5f, 7f, Wave.Triangle);
                    AddTone(data, 0.200f, 0.230f, 311.13f, 311.13f, 0.5f, 7f, Wave.Triangle);
                    AddTone(data, 0.400f, 0.520f, 261.63f, 247f, 0.55f, 4f, Wave.Triangle);
                    break;

                case Sfx.NitroPurge:
                case Sfx.NitroOn:
                case Sfx.NitroOff:
                    data = CreateNitro(id, ref rng);
                    break;

                default:
                    data = CreateBreakdown(id, ref rng) ?? Buffer(0.020f);
                    break;
            }

            Fade(data, FadeMs);
            Normalize(data, 0.89f);
            return data;
        }

        // =====================================================================
        //  SONS CONTÍNUOS
        // =====================================================================

        public static float[] Create(SoundLoop id)
        {
            var rng = new Rng(0x51F2D6C7u + (uint)id * 104729u);
            float[] data;

            switch (id)
            {
                case SoundLoop.GarageAmbience:
                {
                    // Tom de sala: um "ar" macio e baixo e, por baixo, um acorde grave (lá e mi)
                    // respirando devagar. É fundo: tem de dar para esquecer que está tocando.
                    const float seconds = 6f;
                    float[] raw = White(seconds + 0.5f, ref rng);
                    Sweep(raw, Filter.BandPass, 420f, 420f, 0.7f);
                    LowPass(raw, 900f);
                    data = MakeLoop(raw, Samples(seconds));
                    Normalize(data, 0.5f);
                    int n = data.Length;
                    for (int i = 0; i < n; i++)
                    {
                        double t = (double)i / n;
                        // Ciclos inteiros dentro do laço (110 Hz e 165 Hz em 6 s): a emenda continua perfeita.
                        double swell = 0.5 - 0.5 * Math.Cos(TwoPi * t);
                        double slow = 0.5 - 0.5 * Math.Cos(TwoPi * 2.0 * t + 1.0);
                        data[i] += (float)(Math.Sin(TwoPi * 660.0 * t) * (0.10 + 0.14 * swell));
                        data[i] += (float)(Math.Sin(TwoPi * 990.0 * t + 0.7) * (0.05 + 0.10 * slow));
                        data[i] += (float)(Math.Sin(TwoPi * 1320.0 * t + 1.9) * 0.04 * swell);
                    }

                    RemoveDc(data);
                    Normalize(data, 0.7f);
                    return data;
                }

                case SoundLoop.TrackAmbience:
                {
                    // Arquibancada ao longe: ruído na faixa da voz, subindo e descendo, e vento grave.
                    const float seconds = 6f;
                    float[] raw = White(seconds + 0.5f, ref rng);
                    float[] crowd = (float[])raw.Clone();
                    Sweep(crowd, Filter.BandPass, 620f, 620f, 0.9f);
                    float[] air = White(seconds + 0.5f, ref rng);
                    Sweep(air, Filter.BandPass, 260f, 260f, 0.7f);
                    Normalize(crowd, 0.6f);
                    Normalize(air, 0.35f);
                    for (int i = 0; i < raw.Length; i++) raw[i] = crowd[i] + air[i];
                    data = MakeLoop(raw, Samples(seconds));
                    int n = data.Length;
                    for (int i = 0; i < n; i++)
                    {
                        double t = (double)i / n;
                        double murmur = 0.72 + 0.16 * Math.Sin(TwoPi * 2.0 * t) + 0.12 * Math.Sin(TwoPi * 5.0 * t + 1.3);
                        data[i] *= (float)murmur;
                    }

                    RemoveDc(data);
                    Normalize(data, 0.7f);
                    return data;
                }

                case SoundLoop.TireScreech:
                {
                    // Cantada de pneu: duas ressonâncias estreitas em cima de um chiado.
                    const float seconds = 2f;
                    float[] raw = White(seconds + 0.3f, ref rng);
                    float[] low = (float[])raw.Clone();
                    float[] high = (float[])raw.Clone();
                    float[] hiss = (float[])raw.Clone();
                    Sweep(low, Filter.BandPass, 980f, 980f, 14f);
                    Sweep(high, Filter.BandPass, 1520f, 1520f, 11f);
                    Sweep(hiss, Filter.HighPass, 3000f, 3000f, 0.8f);
                    Normalize(low, 1f);
                    Normalize(high, 0.7f);
                    Normalize(hiss, 0.28f);
                    for (int i = 0; i < raw.Length; i++) raw[i] = low[i] + high[i] + hiss[i];
                    data = MakeLoop(raw, Samples(seconds));
                    int n = data.Length;
                    for (int i = 0; i < n; i++)
                    {
                        double t = (double)i / n;
                        data[i] *= (float)(0.8 + 0.2 * Math.Sin(TwoPi * 9.0 * t));
                    }

                    Normalize(data, 0.8f);
                    return data;
                }

                case SoundLoop.Wind:
                {
                    // Vento na carroceria: sopro largo em torno de 500 Hz e um assobio mais agudo.
                    const float seconds = 3f;
                    float[] raw = White(seconds + 0.4f, ref rng);
                    float[] whistle = (float[])raw.Clone();
                    Sweep(raw, Filter.BandPass, 480f, 480f, 0.8f);
                    LowPass(raw, 1600f);
                    Sweep(whistle, Filter.BandPass, 1250f, 1250f, 2.4f);
                    Normalize(raw, 0.8f);
                    Normalize(whistle, 0.2f);
                    for (int i = 0; i < raw.Length; i++) raw[i] += whistle[i];
                    data = MakeLoop(raw, Samples(seconds));
                    int n = data.Length;
                    for (int i = 0; i < n; i++)
                    {
                        double t = (double)i / n;
                        data[i] *= (float)(0.8 + 0.2 * Math.Sin(TwoPi * 2.0 * t));
                    }

                    RemoveDc(data);
                    Normalize(data, 0.8f);
                    return data;
                }

                case SoundLoop.LimiterPops:
                {
                    // Estouros de escape em sequência irregular. Tudo é somado dando a volta no fim
                    // do vetor, então o laço é periódico por construção.
                    const float seconds = 0.9f;
                    data = new float[Samples(seconds)];
                    float at = 0f;
                    while (at < seconds - 0.02f)
                    {
                        float amp = rng.Range(0.55f, 1f);
                        AddPopWrapped(data, at, amp, ref rng);
                        at += rng.Range(0.048f, 0.085f);
                    }

                    for (int i = 0; i < data.Length; i++) data[i] = (float)Math.Tanh(data[i] * 1.6);
                    RemoveDc(data);
                    Normalize(data, 0.88f);
                    return data;
                }

                case SoundLoop.TurboWhistle:
                {
                    // Apito de turbina: faixa estreita de ruído e um seno com um leve vibrato.
                    const float seconds = 1.5f;
                    float[] raw = White(seconds + 0.3f, ref rng);
                    Sweep(raw, Filter.BandPass, 2700f, 2700f, 26f);
                    Normalize(raw, 0.6f);
                    data = MakeLoop(raw, Samples(seconds));
                    int n = data.Length;
                    double phase = 0.0;
                    for (int i = 0; i < n; i++)
                    {
                        double t = (double)i / n;
                        // 2700 Hz * 1,5 s = 4050 ciclos inteiros; o vibrato também fecha no laço.
                        double hz = 2700.0 + 20.0 * Math.Sin(TwoPi * 6.0 * t);
                        phase += TwoPi * hz / SampleRate;
                        data[i] += (float)(Math.Sin(phase) * 0.35);
                    }

                    Normalize(data, 0.7f);
                    return data;
                }

                case SoundLoop.CrowdMurmur:
                {
                    // Arquibancada conversando: muitas vozes falando sílabas curtas, cada uma no seu
                    // tom, com pausas, e por baixo o "mar" de vozes longe demais para separar.
                    const float seconds = 8f;
                    float[] raw = Buffer(seconds + 0.6f);
                    for (int v = 0; v < 14; v++)
                        AddVoice(raw, ref rng, 95f, 240f, 0.09f, 0.22f, 0.03f, 0.12f, 0.18f, 0.3f, 1.2f, false,
                            rng.Range(0.45f, 1f));
                    Normalize(raw, 0.8f);

                    float[] far = White(seconds + 0.6f, ref rng);
                    Sweep(far, Filter.BandPass, 700f, 700f, 0.8f);
                    Normalize(far, 0.22f);
                    for (int i = 0; i < raw.Length; i++) raw[i] += far[i];

                    LowPass(raw, 4200f); // está longe, na arquibancada: dois polos tiram o chiado
                    LowPass(raw, 4200f);
                    data = MakeLoop(raw, Samples(seconds));
                    RemoveDc(data);
                    Normalize(data, 0.7f);
                    return data;
                }

                case SoundLoop.CrowdCheer:
                {
                    // Torcida: vozes gritando vogais longas e subindo o tom ("êêê", "uhuu"), palmas
                    // desencontradas, alguns assobios de fiu-fiu e o rugido de fundo.
                    const float seconds = 8f;
                    float[] raw = Buffer(seconds + 0.6f);
                    for (int v = 0; v < 16; v++)
                        AddVoice(raw, ref rng, 170f, 380f, 0.35f, 1.3f, 0.05f, 0.4f, 0.1f, 0.2f, 0.6f, true,
                            rng.Range(0.5f, 1f));
                    Normalize(raw, 0.75f);

                    for (int c = 0; c < 7; c++)
                    {
                        float period = rng.Range(0.22f, 0.33f);
                        float loud = rng.Range(0.08f, 0.18f);
                        for (float t = rng.Range(0f, period); t < seconds + 0.5f; t += period + rng.Range(-0.03f, 0.03f))
                            AddNoise(raw, t, 0.05f, loud * rng.Range(0.7f, 1f), 70f, Filter.BandPass, 1500f, 1500f, 1.4f, ref rng);
                    }

                    for (int w = 0; w < 5; w++)
                        AddWolfWhistle(raw, rng.Range(0.2f, seconds - 0.8f), rng.Range(0.9f, 1.15f), rng.Range(0.08f, 0.14f));

                    float[] bed = White(seconds + 0.6f, ref rng);
                    Sweep(bed, Filter.BandPass, 900f, 900f, 0.6f);
                    Normalize(bed, 0.3f);
                    for (int i = 0; i < raw.Length; i++)
                    {
                        float roar = 0.85f + 0.15f * (float)Math.Sin(TwoPi * 0.4 * i / SampleRate);
                        raw[i] += bed[i] * roar;
                    }

                    LowPass(raw, 5200f);
                    LowPass(raw, 5200f);
                    data = MakeLoop(raw, Samples(seconds));
                    RemoveDc(data);
                    Normalize(data, 0.7f);
                    return data;
                }

                case SoundLoop.NitroFlow:
                    return CreateNitroFlowLoop(ref rng);

                default:
                    return CreateBreakdownLoop(id, ref rng) ?? new float[Samples(0.1f)];
            }
        }

        // =====================================================================
        //  PLATEIA
        // =====================================================================

        /// <summary>Primeiro e segundo formante (Hz) das vogais: a, é, ê, i, ó, ô, u.</summary>
        private static readonly float[,] Vowels =
        {
            { 750f, 1250f }, { 600f, 1800f }, { 450f, 1950f }, { 300f, 2250f },
            { 550f, 900f }, { 450f, 800f }, { 320f, 700f }
        };

        /// <summary>Filtro passa-faixa de estado variável, que guarda o estado entre amostras.</summary>
        private struct Formant
        {
            private float low;
            private float band;

            public float Next(float input, float coefficient, float damping)
            {
                low += coefficient * band;
                float high = input - low - damping * band;
                band += coefficient * high;
                return band;
            }
        }

        /// <summary>
        /// Soma uma pessoa da plateia: pregas vocais (dente de serra com um pouco de sopro) passando
        /// por dois formantes de vogal, em sílabas com pausas. Falando, as sílabas são curtas; gritando
        /// (<paramref name="shout"/>), as vogais são longas, com ataque forte e o tom subindo.
        /// </summary>
        private static void AddVoice(float[] data, ref Rng rng, float f0Min, float f0Max, float syllableMin,
            float syllableMax, float gapMin, float gapMax, float pauseChance, float pauseMin, float pauseMax,
            bool shout, float amp)
        {
            int n = data.Length;
            float f0 = rng.Range(f0Min, f0Max);
            double phase = rng.Next01();
            var first = new Formant();
            var second = new Formant();
            int attack = Samples(shout ? 0.05f : 0.02f);
            int index = Samples(rng.Range(0f, 0.6f));
            while (index < n)
            {
                int length = Samples(rng.Range(syllableMin, syllableMax));
                int vowel = Math.Min(Vowels.GetLength(0) - 1, (int)(rng.Next01() * Vowels.GetLength(0)));
                float bright = shout ? 1.12f : 1f; // grito abre a boca: formantes mais altos
                float f1 = Vowels[vowel, 0] * bright * rng.Range(0.92f, 1.08f);
                float f2 = Vowels[vowel, 1] * bright * rng.Range(0.92f, 1.08f);
                float c1 = (float)(2.0 * Math.Sin(Math.PI * f1 / SampleRate));
                float c2 = (float)(2.0 * Math.Sin(Math.PI * f2 / SampleRate));
                float loud = amp * rng.Range(0.6f, 1f);
                float glide = shout ? rng.Range(0.08f, 0.35f) : rng.Range(-0.12f, 0.15f);
                float drift = rng.Range(0.97f, 1.03f); // cada sílaba num tom um pouco diferente

                for (int k = 0; k < length; k++)
                {
                    int i = index + k;
                    if (i >= n) break;
                    double t = (double)k / length;
                    double envelope = shout
                        ? Math.Min(1.0, (double)k / attack) * (1.0 - Math.Pow(t, 4.0))
                        : Math.Pow(Math.Sin(Math.PI * t), 0.6);
                    double hz = f0 * drift * (1.0 + glide * Math.Sin(Math.PI * t));
                    phase += hz / SampleRate;
                    if (phase >= 1.0) phase -= 1.0;
                    float source = (float)(2.0 * phase - 1.0) * 0.8f + rng.Signed() * 0.25f;
                    float voice = first.Next(source, c1, 0.22f) + 0.6f * second.Next(source, c2, 0.28f);
                    data[i] += (float)(voice * envelope * loud);
                }

                index += length + Samples(rng.Range(gapMin, gapMax));
                if (rng.Next01() < pauseChance) index += Samples(rng.Range(pauseMin, pauseMax));
            }
        }

        /// <summary>Assobio de "fiu-fiu": uma subida curta e outra longa que sobe e cai.</summary>
        private static void AddWolfWhistle(float[] data, float startSec, float pitch, float amp)
        {
            AddTone(data, startSec, 0.16f, 1700f * pitch, 2700f * pitch, amp, 1f, Wave.Sine);
            AddTone(data, startSec + 0.26f, 0.22f, 1600f * pitch, 3000f * pitch, amp, 0.5f, Wave.Sine);
            AddTone(data, startSec + 0.48f, 0.30f, 3000f * pitch, 1900f * pitch, amp, 3f, Wave.Sine);
        }

        // =====================================================================
        //  MOTOR
        // =====================================================================

        /// <summary>
        /// Um laço de motor girando em rotação constante. O som é a soma dos pulsos de escape de
        /// cada cilindro (um a cada 720°/cilindros); cada cilindro tem a sua força e o seu atraso,
        /// o que dá o "galope" de marcha lenta. O jogo afina o laço pela rotação de verdade.
        /// </summary>
        /// <param name="cylinders">Número de cilindros (define o tom e o timbre).</param>
        /// <param name="rpm">Rotação do laço.</param>
        /// <param name="load">Verdadeiro = pé embaixo (áspero e cheio); falso = pé fora (abafado).</param>
        /// <param name="actualRpm">A rotação exata do laço, depois de arredondar para um número inteiro de amostras.</param>
        public static float[] CreateEngineLoop(int cylinders, float rpm, bool load, out float actualRpm)
        {
            if (cylinders < 1) cylinders = 1;
            if (cylinders > 12) cylinders = 12;
            if (rpm < 300f) rpm = 300f;

            double cycleSec = 120.0 / rpm; // quatro tempos: um ciclo = duas voltas
            int cycles = (int)Math.Ceiling(0.7 / cycleSec);
            if (cycles < 4) cycles = 4;
            int n = (int)Math.Round(cycles * cycleSec * SampleRate);
            actualRpm = (float)(cycles * 120.0 * SampleRate / n);
            cycleSec = (double)n / SampleRate / cycles;

            var data = new float[n];
            var rng = new Rng(0x7F4A7C15u + (uint)cylinders * 2654435761u + (uint)rpm * 40503u + (load ? 977u : 0u));

            // O caráter de cada cilindro é fixo: é isso que faz o motor ter "voz".
            var cylinderAmp = new float[cylinders];
            var cylinderShift = new float[cylinders];
            for (int c = 0; c < cylinders; c++)
            {
                cylinderAmp[c] = 1f + 0.15f * rng.Signed();
                cylinderShift[c] = 0.045f * rng.Signed();
            }

            // Motor maior, escape mais grave.
            double resonanceHz = cylinders >= 8 ? 118.0 : (cylinders >= 6 ? 150.0 : (cylinders >= 4 ? 185.0 : 205.0));
            if (!load) resonanceHz *= 0.88;
            double firingHz = cylinders / cycleSec;
            double tau = 0.9 / firingHz;
            if (tau < 0.0035) tau = 0.0035;
            if (tau > 0.028) tau = 0.028;
            int pulseSamples = (int)(tau * 7.0 * SampleRate);

            // O corpo do som (os pulsos de escape) e, à parte, a "pressão" de cada instante, que
            // depois modula o rasgado do escape.
            var pressure = new float[n];
            for (int cycle = 0; cycle < cycles; cycle++)
            {
                for (int c = 0; c < cylinders; c++)
                {
                    double at = (cycle + (c + cylinderShift[c]) / cylinders) * cycleSec;
                    int start = (int)(at * SampleRate);
                    float amp = cylinderAmp[c] * (1f + 0.06f * rng.Signed());
                    for (int k = 0; k < pulseSamples; k++)
                    {
                        double t = (double)k / SampleRate;
                        double envelope = Math.Exp(-t / tau) * (1.0 - Math.Exp(-t / 0.0007));
                        // Os parciais altos são o que se ouve em alto-falante pequeno (celular).
                        double body = Math.Sin(TwoPi * resonanceHz * t)
                                      + 0.50 * Math.Sin(TwoPi * resonanceHz * 2.1 * t + 0.4)
                                      + 0.38 * Math.Sin(TwoPi * resonanceHz * 4.7 * t + 1.1)
                                      + 0.22 * Math.Sin(TwoPi * resonanceHz * 8.3 * t + 2.0)
                                      + (load ? 0.30 * Math.Sin(TwoPi * resonanceHz * 3.3 * t + 0.9) : 0.0);

                        int index = (start + k) % n;
                        if (index < 0) index += n;
                        data[index] += (float)(amp * envelope * body);
                        pressure[index] += (float)(amp * envelope);
                    }
                }
            }

            // O rasgado: ruído entre ~600 Hz e ~3 kHz, pulsando junto com o escape.
            var rasp = new float[n];
            for (int i = 0; i < n; i++) rasp[i] = rng.Signed() * pressure[i];
            LowPassLoop(rasp, 3000f);
            var raspLow = (float[])rasp.Clone();
            LowPassLoop(raspLow, 600f);
            for (int i = 0; i < n; i++) rasp[i] -= raspLow[i];
            float bodyRms = RootMeanSquare(data);
            float raspRms = RootMeanSquare(rasp);
            if (raspRms > 1e-6f)
            {
                float gain = bodyRms / raspRms * (load ? 0.42f : 0.07f);
                for (int i = 0; i < n; i++) data[i] += rasp[i] * gain;
            }

            Normalize(data, 1f);
            double drive = load ? 2.4 : 1.2;
            for (int i = 0; i < n; i++) data[i] = (float)Math.Tanh(data[i] * drive);
            LowPassLoop(data, load ? 5200f : 2300f);
            RemoveDc(data);
            Normalize(data, 0.86f);
            return data;
        }

        // =====================================================================
        //  BLOCOS DE SOM
        // =====================================================================

        private static int Samples(float seconds)
        {
            return Math.Max(1, (int)Math.Round(seconds * SampleRate));
        }

        private static float[] Buffer(float seconds)
        {
            return new float[Samples(seconds)];
        }

        private static double Shape(Wave wave, double phase)
        {
            switch (wave)
            {
                case Wave.Triangle:
                    return 2.0 / Math.PI * Math.Asin(Math.Sin(phase));
                case Wave.SoftSquare:
                    return Math.Tanh(Math.Sin(phase) * 3.0);
                case Wave.Saw:
                {
                    double sum = 0.0;
                    for (int k = 1; k <= 8; k++) sum += Math.Sin(phase * k) / k;
                    return sum * 0.6;
                }
                default:
                    return Math.Sin(phase);
            }
        }

        /// <summary>
        /// Soma uma nota: o tom vai de <paramref name="hzStart"/> a <paramref name="hzEnd"/> ao longo da
        /// duração e o volume cai em exponencial (<paramref name="decay"/> = quantas vezes "e" por segundo).
        /// </summary>
        private static void AddTone(float[] data, float startSec, float lengthSec, float hzStart, float hzEnd, float amp,
            float decay, Wave wave)
        {
            int start = Samples(startSec);
            if (startSec <= 0f) start = 0;
            int count = Samples(lengthSec);
            double phase = 0.0;
            double ratio = hzEnd / hzStart;
            int edge = Math.Max(1, (int)(0.003f * SampleRate));
            for (int i = 0; i < count; i++)
            {
                int index = start + i;
                if (index >= data.Length) break;
                double progress = (double)i / count;
                double hz = hzStart * Math.Pow(ratio, progress);
                phase += TwoPi * hz / SampleRate;
                double t = (double)i / SampleRate;
                double envelope = Math.Exp(-decay * t);
                if (i < edge) envelope *= (double)i / edge;
                int left = count - 1 - i;
                if (left < edge) envelope *= (double)left / edge;
                data[index] += (float)(Shape(wave, phase) * envelope * amp);
            }
        }

        /// <summary>Nota de "videogame": quadrada macia com um seno por baixo.</summary>
        private static void AddNote(float[] data, float startSec, float lengthSec, float hz, float amp, float decay)
        {
            AddTone(data, startSec, lengthSec, hz, hz, amp * 0.7f, decay, Wave.SoftSquare);
            AddTone(data, startSec, lengthSec, hz, hz, amp * 0.5f, decay, Wave.Sine);
        }

        /// <summary>Soma um sopro de ruído filtrado; o filtro pode andar de um tom a outro.</summary>
        private static void AddNoise(float[] data, float startSec, float lengthSec, float amp, float decay, Filter filter,
            float hzStart, float hzEnd, float q, ref Rng rng)
        {
            int start = startSec <= 0f ? 0 : Samples(startSec);
            int count = Samples(lengthSec);
            if (start >= data.Length) return;
            if (start + count > data.Length) count = data.Length - start;
            if (count <= 0) return;

            var burst = new float[count];
            for (int i = 0; i < count; i++) burst[i] = rng.Signed();
            Sweep(burst, filter, hzStart, hzEnd, q);
            Normalize(burst, 1f);
            int edge = Math.Max(1, (int)(0.002f * SampleRate));
            for (int i = 0; i < count; i++)
            {
                double envelope = Math.Exp(-decay * i / SampleRate);
                if (i < edge) envelope *= (double)i / edge;
                int left = count - 1 - i;
                if (left < edge) envelope *= (double)left / edge;
                data[start + i] += (float)(burst[i] * envelope * amp);
            }
        }

        /// <summary>Um estouro de escape, somado dando a volta no fim do vetor (para laços).</summary>
        private static void AddPopWrapped(float[] data, float startSec, float amp, ref Rng rng)
        {
            int n = data.Length;
            int start = (int)(startSec * SampleRate);
            int count = Samples(0.060f);
            double phase = 0.0;
            float low = 0f;
            double cutoff = 1.0 - Math.Exp(-TwoPi * 2600.0 / SampleRate);
            for (int i = 0; i < count; i++)
            {
                double t = (double)i / SampleRate;
                double hz = 190.0 * Math.Pow(0.5, t / 0.060);
                phase += TwoPi * hz / SampleRate;
                double thump = Math.Sin(phase) * Math.Exp(-t * 60.0) * 0.8;
                low += (float)(cutoff * (rng.Signed() - low));
                double crack = low * Math.Exp(-t * 80.0) * 3.2;
                double attack = 1.0 - Math.Exp(-t / 0.0004);
                data[(start + i) % n] += (float)((thump + crack) * attack * amp);
            }
        }

        private static float[] White(float seconds, ref Rng rng)
        {
            var data = new float[Samples(seconds)];
            for (int i = 0; i < data.Length; i++) data[i] = rng.Signed();
            return data;
        }

        /// <summary>Ruído marrom (ruído branco integrado, com vazamento para não fugir do zero).</summary>
        private static float[] Brown(float seconds, float step, ref Rng rng)
        {
            var data = new float[Samples(seconds)];
            float value = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                value = value * 0.998f + rng.Signed() * step;
                data[i] = value;
            }

            return data;
        }

        // =====================================================================
        //  FILTROS E ACABAMENTO
        // =====================================================================

        /// <summary>Passa-baixa de um polo.</summary>
        private static void LowPass(float[] data, float cutoffHz)
        {
            float k = (float)(1.0 - Math.Exp(-TwoPi * cutoffHz / SampleRate));
            float value = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                value += k * (data[i] - value);
                data[i] = value;
            }
        }

        /// <summary>
        /// Passa-baixa para um laço: roda o vetor uma vez só para "aquecer" o filtro, e só então
        /// grava. Assim a saída continua periódica e a emenda não estala.
        /// </summary>
        private static void LowPassLoop(float[] data, float cutoffHz)
        {
            float k = (float)(1.0 - Math.Exp(-TwoPi * cutoffHz / SampleRate));
            float value = 0f;
            for (int i = 0; i < data.Length; i++) value += k * (data[i] - value);
            for (int i = 0; i < data.Length; i++)
            {
                value += k * (data[i] - value);
                data[i] = value;
            }
        }

        /// <summary>Filtro de estado variável (Chamberlin); a frequência anda de um valor a outro ao longo do vetor.</summary>
        private static void Sweep(float[] data, Filter filter, float hzStart, float hzEnd, float q)
        {
            float low = 0f;
            float band = 0f;
            float damping = 1f / Math.Max(0.5f, q);
            int n = data.Length;
            double ratio = hzEnd / hzStart;
            bool moving = Math.Abs(hzEnd - hzStart) > 0.5f;
            float f = (float)(2.0 * Math.Sin(Math.PI * Math.Min(hzStart, SampleRate / 6.5f) / SampleRate));
            for (int i = 0; i < n; i++)
            {
                if (moving && (i & 31) == 0)
                {
                    double hz = hzStart * Math.Pow(ratio, (double)i / n);
                    if (hz > SampleRate / 6.5) hz = SampleRate / 6.5; // limite de estabilidade do filtro
                    f = (float)(2.0 * Math.Sin(Math.PI * hz / SampleRate));
                }

                low += f * band;
                float high = data[i] - low - damping * band;
                band += f * high;
                data[i] = filter == Filter.LowPass ? low : (filter == Filter.BandPass ? band : high);
            }
        }

        /// <summary>Faz o volume tremer a partir de <paramref name="fromSec"/> (válvula de alívio, tecido no vento).</summary>
        private static void Tremolo(float[] data, float fromSec, float toSec, float hz, float depth)
        {
            int from = Samples(fromSec);
            int to = Math.Min(data.Length, Samples(toSec));
            for (int i = from; i < to; i++)
            {
                double t = (double)(i - from) / SampleRate;
                double blend = Math.Min(1.0, t / 0.03);
                double wobble = 1.0 - depth * blend * (0.5 - 0.5 * Math.Cos(TwoPi * hz * t));
                data[i] *= (float)wobble;
            }
        }

        /// <summary>
        /// Fecha um trecho de ruído em laço: os últimos instantes do trecho são misturados por cima
        /// do começo, de modo que a última amostra emenda na primeira.
        /// </summary>
        private static float[] MakeLoop(float[] raw, int length)
        {
            if (length > raw.Length) length = raw.Length;
            int overlap = raw.Length - length;
            var data = new float[length];
            Array.Copy(raw, data, length);
            for (int i = 0; i < overlap && i < length; i++)
            {
                double t = (i + 0.5) / overlap;
                // Mistura de potência constante: o ruído não "afunda" no meio da emenda.
                double fadeIn = Math.Sin(t * Math.PI * 0.5);
                double fadeOut = Math.Cos(t * Math.PI * 0.5);
                data[i] = (float)(raw[i] * fadeIn + raw[length + i] * fadeOut);
            }

            return data;
        }

        private static float RootMeanSquare(float[] data)
        {
            double sum = 0.0;
            for (int i = 0; i < data.Length; i++) sum += data[i] * data[i];
            return (float)Math.Sqrt(sum / Math.Max(1, data.Length));
        }

        private static void RemoveDc(float[] data)
        {
            double sum = 0.0;
            for (int i = 0; i < data.Length; i++) sum += data[i];
            float mean = (float)(sum / data.Length);
            for (int i = 0; i < data.Length; i++) data[i] -= mean;
        }

        /// <summary>Rampa de entrada e de saída.</summary>
        private static void Fade(float[] data, float milliseconds)
        {
            int edge = Math.Min(data.Length / 2, Math.Max(1, (int)(milliseconds * 0.001f * SampleRate)));
            for (int i = 0; i < edge; i++)
            {
                float gain = (float)i / edge;
                data[i] *= gain;
                data[data.Length - 1 - i] *= gain;
            }
        }

        /// <summary>Leva o pico do som para <paramref name="peak"/>.</summary>
        private static void Normalize(float[] data, float peak)
        {
            float max = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float value = Math.Abs(data[i]);
                if (value > max) max = value;
            }

            if (max < 1e-6f) return;
            float gain = peak / max;
            for (int i = 0; i < data.Length; i++) data[i] *= gain;
        }
    }
}
