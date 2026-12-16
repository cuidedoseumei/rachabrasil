using System;

namespace RachaBrasil.Audio
{
    /// <summary>
    /// Sons das quebras: o instante de cada tipo de quebra, o "ôôô" da plateia, o fogo pegando, e
    /// os laços dos sintomas e do que fica soando depois (fogo, vapor, peças soltas). Quem decide o
    /// que toca em cada quebra é o <c>BreakdownEffects</c>.
    /// </summary>
    public static partial class SoundSynth
    {
        // =====================================================================
        //  INSTANTE DA QUEBRA
        // =====================================================================

        /// <summary>Som curto de quebra, ou null se o id não for de quebra.</summary>
        private static float[] CreateBreakdown(Sfx id, ref Rng rng)
        {
            float[] data;
            switch (id)
            {
                case Sfx.RodThrough:
                {
                    // Biela para fora do bloco: estalo seco, o "BÃO" grave do bloco abrindo, o bloco
                    // tocando como sino, ferro chovendo no asfalto e o motor moendo até parar.
                    data = Buffer(1.45f);
                    AddNoise(data, 0f, 0.030f, 1.1f, 90f, Filter.HighPass, 2500f, 2500f, 0.8f, ref rng);
                    AddNoise(data, 0f, 0.220f, 1.3f, 16f, Filter.LowPass, 3000f, 450f, 0.9f, ref rng);
                    AddTone(data, 0f, 0.260f, 170f, 52f, 1.1f, 11f, Wave.Triangle);
                    AddRing(data, 0.004f, 0.9f, new[] { 1430f, 2210f, 3170f }, 0.38f, 7f);
                    float at = 0.07f;
                    for (int i = 0; i < 12; i++)
                    {
                        at += rng.Range(0.03f, 0.11f);
                        AddMetalHit(data, at, rng.Range(0.12f, 0.42f) * (1f - i * 0.06f), rng.Range(1600f, 4800f), ref rng);
                    }

                    float[] grind = Buffer(1.0f);
                    AddNoise(grind, 0f, 1.0f, 0.35f, 2.2f, Filter.BandPass, 950f, 280f, 2f, ref rng);
                    Tremolo(grind, 0f, 1.0f, 23f, 0.8f);
                    Mix(data, grind, 0.10f);
                    AddNoise(data, 0.30f, 1.1f, 0.14f, 1.6f, Filter.HighPass, 3800f, 3800f, 0.8f, ref rng);
                    return data;
                }

                case Sfx.PistonHoled:
                {
                    // Pistão furado: baque abafado lá dentro, um pipoco no escape e o respiro do
                    // cárter soprando gás (blow-by) em golfadas.
                    data = Buffer(1.10f);
                    AddNoise(data, 0f, 0.150f, 1.1f, 20f, Filter.LowPass, 1100f, 240f, 0.9f, ref rng);
                    AddTone(data, 0f, 0.180f, 120f, 55f, 0.9f, 14f, Wave.Triangle);
                    AddTone(data, 0.005f, 0.080f, 880f, 840f, 0.25f, 45f, Wave.Triangle);
                    AddNoise(data, 0.055f, 0.070f, 0.7f, 50f, Filter.BandPass, 1300f, 700f, 1.2f, ref rng);
                    float[] puff = Buffer(1.0f);
                    AddNoise(puff, 0f, 1.0f, 0.55f, 2.4f, Filter.BandPass, 760f, 420f, 0.9f, ref rng);
                    Tremolo(puff, 0f, 1.0f, 28f, 0.75f);
                    Mix(data, puff, 0.08f);
                    return data;
                }

                case Sfx.GasketBlown:
                {
                    // Junta queimada: estalo e o "PSSSHHH" forte, borbulhando, da água virando vapor.
                    data = Buffer(1.35f);
                    AddNoise(data, 0f, 0.025f, 1.0f, 110f, Filter.HighPass, 2800f, 2800f, 0.8f, ref rng);
                    AddTone(data, 0f, 0.090f, 210f, 90f, 0.6f, 28f, Wave.Triangle);
                    float[] hiss = Buffer(1.30f);
                    AddNoise(hiss, 0f, 1.30f, 0.95f, 1.3f, Filter.BandPass, 4300f, 2600f, 0.8f, ref rng);
                    AddNoise(hiss, 0f, 1.30f, 0.30f, 1.0f, Filter.HighPass, 6000f, 6000f, 0.8f, ref rng);
                    Tremolo(hiss, 0.10f, 1.30f, 13f, 0.3f);
                    Mix(data, hiss, 0.015f);
                    return data;
                }

                case Sfx.ValveDropped:
                {
                    // Válvula caindo no cilindro: clanque agudo de aço com aço, três pipocos de
                    // escape (com fogo) e o resto batendo lá dentro.
                    data = Buffer(1.0f);
                    AddNoise(data, 0f, 0.030f, 0.9f, 90f, Filter.BandPass, 3200f, 2400f, 1.5f, ref rng);
                    AddRing(data, 0f, 0.5f, new[] { 2630f, 3910f, 5240f }, 0.45f, 16f);
                    AddExhaustBang(data, 0.06f, 1.0f, ref rng);
                    AddExhaustBang(data, 0.17f, 0.75f, ref rng);
                    AddExhaustBang(data, 0.25f, 0.55f, ref rng);
                    float at = 0.30f;
                    for (int i = 0; i < 7; i++)
                    {
                        at += rng.Range(0.05f, 0.09f);
                        AddMetalHit(data, at, rng.Range(0.10f, 0.25f) * (1f - i * 0.1f), rng.Range(2000f, 4200f), ref rng);
                    }

                    return data;
                }

                case Sfx.NitroExplosion:
                {
                    // Motor de nitrometano explodindo: estalo, estrondo grave que rola, o rugido da
                    // bola de fogo e muito ferro caindo na pista.
                    data = Buffer(1.50f);
                    AddNoise(data, 0f, 0.035f, 1.3f, 70f, Filter.HighPass, 2000f, 2000f, 0.8f, ref rng);
                    AddNoise(data, 0f, 0.900f, 1.6f, 5.5f, Filter.LowPass, 2200f, 220f, 0.9f, ref rng);
                    AddTone(data, 0f, 0.600f, 110f, 34f, 1.3f, 5f, Wave.Triangle);
                    AddTone(data, 0.012f, 0.300f, 240f, 70f, 0.6f, 9f, Wave.Triangle);
                    float[] roar = Buffer(1.40f);
                    AddNoise(roar, 0f, 1.40f, 0.6f, 1.6f, Filter.LowPass, 900f, 600f, 0.9f, ref rng);
                    Tremolo(roar, 0f, 1.40f, 9f, 0.5f);
                    Mix(data, roar, 0.08f);
                    float at = 0.12f;
                    for (int i = 0; i < 18; i++)
                    {
                        at += rng.Range(0.03f, 0.075f);
                        if (at > 1.40f) break;
                        AddMetalHit(data, at, rng.Range(0.10f, 0.35f) * (1f - i * 0.04f), rng.Range(1400f, 5200f), ref rng);
                    }

                    return data;
                }

                case Sfx.GearboxGrenade:
                {
                    // Câmbio estourando: os dentes moendo uns nos outros, o estalo da caixa
                    // abrindo, um baque e as lascas batendo lá dentro.
                    data = Buffer(1.25f);
                    float[] grind = Buffer(0.50f);
                    AddTone(grind, 0f, 0.50f, 190f, 95f, 0.55f, 3f, Wave.Saw);
                    AddNoise(grind, 0f, 0.50f, 0.6f, 3f, Filter.BandPass, 1900f, 1300f, 3f, ref rng);
                    Tremolo(grind, 0f, 0.50f, 47f, 0.85f);
                    Mix(data, grind, 0f);
                    AddNoise(data, 0.04f, 0.030f, 1.0f, 80f, Filter.HighPass, 2600f, 2600f, 0.8f, ref rng);
                    AddRing(data, 0.04f, 0.4f, new[] { 1870f, 2950f }, 0.3f, 14f);
                    AddTone(data, 0.32f, 0.200f, 140f, 60f, 0.9f, 15f, Wave.Triangle);
                    AddNoise(data, 0.32f, 0.120f, 0.6f, 25f, Filter.LowPass, 900f, 300f, 0.9f, ref rng);
                    float at = 0.40f;
                    for (int i = 0; i < 9; i++)
                    {
                        at += rng.Range(0.05f, 0.09f);
                        AddMetalHit(data, at, rng.Range(0.10f, 0.28f) * (1f - i * 0.08f), rng.Range(1800f, 4400f), ref rng);
                    }

                    return data;
                }

                case Sfx.AxleSnap:
                {
                    // Semieixo partindo: "CRÁ!" seco, o baque da roda soltando e o pedaço raspando.
                    data = Buffer(0.90f);
                    AddNoise(data, 0f, 0.025f, 1.2f, 120f, Filter.HighPass, 3000f, 3000f, 0.8f, ref rng);
                    AddRing(data, 0f, 0.25f, new[] { 2420f, 3630f }, 0.4f, 30f);
                    AddTone(data, 0.015f, 0.250f, 125f, 58f, 1.0f, 13f, Wave.Triangle);
                    AddNoise(data, 0.015f, 0.180f, 0.7f, 20f, Filter.LowPass, 1000f, 260f, 0.9f, ref rng);
                    float[] scrape = Buffer(0.60f);
                    AddNoise(scrape, 0f, 0.60f, 0.35f, 3.5f, Filter.BandPass, 2600f, 1900f, 2.5f, ref rng);
                    Tremolo(scrape, 0f, 0.60f, 31f, 0.7f);
                    Mix(data, scrape, 0.20f);
                    return data;
                }

                case Sfx.TurboGrenade:
                {
                    // Turbina estourando: o rotor gritando e despencando de rotação, raspando na
                    // carcaça, um estouro e o sopro de ar e óleo saindo.
                    data = Buffer(1.45f);
                    AddNoise(data, 0f, 0.030f, 0.9f, 90f, Filter.HighPass, 2400f, 2400f, 0.8f, ref rng);
                    AddTone(data, 0f, 0.95f, 8800f, 2300f, 0.40f, 2.2f, Wave.Sine);
                    AddTone(data, 0f, 0.95f, 5200f, 1400f, 0.30f, 2.6f, Wave.Sine);
                    float[] scrape = Buffer(0.80f);
                    AddNoise(scrape, 0f, 0.80f, 0.5f, 3f, Filter.BandPass, 5000f, 2600f, 4f, ref rng);
                    Tremolo(scrape, 0f, 0.80f, 61f, 0.8f);
                    Mix(data, scrape, 0.01f);
                    AddNoise(data, 0.06f, 1.35f, 0.55f, 1.6f, Filter.LowPass, 1700f, 380f, 0.9f, ref rng);
                    AddTone(data, 0f, 0.150f, 150f, 70f, 0.6f, 16f, Wave.Triangle);
                    return data;
                }

                case Sfx.CrankSnap:
                {
                    // Virabrequim partindo: estalo, um baque bem grave e o motor rangendo,
                    // travando, até parar.
                    data = Buffer(1.30f);
                    AddNoise(data, 0f, 0.025f, 0.9f, 110f, Filter.HighPass, 2600f, 2600f, 0.8f, ref rng);
                    AddTone(data, 0f, 0.400f, 82f, 36f, 1.2f, 7f, Wave.Triangle);
                    AddNoise(data, 0f, 0.300f, 1.0f, 10f, Filter.LowPass, 900f, 200f, 0.9f, ref rng);
                    float[] seize = Buffer(1.10f);
                    AddTone(seize, 0f, 1.10f, 110f, 38f, 0.5f, 1.8f, Wave.Saw);
                    AddNoise(seize, 0f, 1.10f, 0.4f, 2f, Filter.BandPass, 1300f, 500f, 2.2f, ref rng);
                    Tremolo(seize, 0f, 1.10f, 17f, 0.8f);
                    Mix(data, seize, 0.12f);
                    AddRing(data, 0.004f, 0.6f, new[] { 1180f, 1930f }, 0.25f, 9f);
                    return data;
                }

                case Sfx.BlockCrack:
                {
                    // Bloco rachando: dois trincos secos e a água com óleo borbulhando e chiando.
                    data = Buffer(1.25f);
                    AddNoise(data, 0f, 0.020f, 1.0f, 120f, Filter.HighPass, 3200f, 3200f, 0.8f, ref rng);
                    AddNoise(data, 0.035f, 0.020f, 0.8f, 120f, Filter.HighPass, 2700f, 2700f, 0.8f, ref rng);
                    AddTone(data, 0f, 0.220f, 140f, 60f, 0.8f, 14f, Wave.Triangle);
                    AddRing(data, 0.002f, 0.5f, new[] { 1650f, 2480f }, 0.25f, 12f);
                    float[] boil = Buffer(1.15f);
                    AddNoise(boil, 0f, 1.15f, 0.7f, 1.5f, Filter.BandPass, 3100f, 2400f, 0.9f, ref rng);
                    Tremolo(boil, 0f, 1.15f, 9f, 0.45f);
                    Mix(data, boil, 0.06f);
                    for (int i = 0; i < 10; i++)
                        AddBubble(data, rng.Range(0.12f, 1.1f), rng.Range(0.10f, 0.22f), rng.Range(380f, 900f));
                    return data;
                }

                case Sfx.HeadCrack:
                {
                    // Cabeçote trincando: estalo agudo de ferro fundido e vapor saindo pelo cofre.
                    data = Buffer(1.15f);
                    AddNoise(data, 0f, 0.020f, 1.0f, 120f, Filter.HighPass, 3600f, 3600f, 0.8f, ref rng);
                    AddRing(data, 0f, 0.4f, new[] { 3310f, 4720f }, 0.40f, 20f);
                    AddTone(data, 0f, 0.120f, 200f, 90f, 0.5f, 22f, Wave.Triangle);
                    float[] hiss = Buffer(1.10f);
                    AddNoise(hiss, 0f, 1.10f, 0.85f, 1.7f, Filter.BandPass, 3900f, 3000f, 0.8f, ref rng);
                    Tremolo(hiss, 0.05f, 1.10f, 11f, 0.25f);
                    Mix(data, hiss, 0.03f);
                    return data;
                }

                case Sfx.CrowdGasp:
                {
                    // A plateia vendo o carro quebrar: "ôôôô" coletivo caindo de tom, e um ou
                    // outro "uuuh" mais agudo.
                    data = Buffer(1.45f);
                    for (int v = 0; v < 18; v++)
                    {
                        bool high = v % 4 == 0;
                        float f0 = high ? rng.Range(260f, 360f) : rng.Range(130f, 260f);
                        float vowelF1 = high ? 320f : rng.Range(430f, 560f);
                        float vowelF2 = high ? 720f : rng.Range(780f, 920f);
                        AddGasp(data, rng.Range(0f, 0.18f), rng.Range(0.9f, 1.25f), f0, rng.Range(0.70f, 0.85f),
                            vowelF1, vowelF2, rng.Range(0.5f, 1f), ref rng);
                    }

                    float[] air = Buffer(1.3f);
                    AddNoise(air, 0f, 1.3f, 0.25f, 1.8f, Filter.BandPass, 800f, 600f, 0.7f, ref rng);
                    Mix(data, air, 0.02f);
                    LowPass(data, 4500f);
                    return data;
                }

                case Sfx.FireWhoosh:
                {
                    // O fogo pegando: "fuuum" que abre de grave para médio, e os primeiros estalos.
                    data = Buffer(1.0f);
                    float[] whoosh = Buffer(0.95f);
                    AddNoise(whoosh, 0f, 0.95f, 1.0f, 2.8f, Filter.LowPass, 260f, 1500f, 0.9f, ref rng);
                    AddNoise(whoosh, 0f, 0.95f, 0.4f, 3.5f, Filter.BandPass, 600f, 1800f, 0.8f, ref rng);
                    int attack = Samples(0.07f);
                    for (int i = 0; i < attack; i++) whoosh[i] *= (float)i / attack;
                    Mix(data, whoosh, 0f);
                    AddTone(data, 0f, 0.350f, 60f, 95f, 0.5f, 6f, Wave.Triangle);
                    for (int i = 0; i < 6; i++)
                        AddNoise(data, rng.Range(0.15f, 0.9f), 0.012f, rng.Range(0.15f, 0.3f), 200f, Filter.HighPass, 3000f, 3000f,
                            0.8f, ref rng);
                    return data;
                }

                default:
                    return null;
            }
        }

        // =====================================================================
        //  LAÇOS DE SINTOMA E DE DEPOIS DA QUEBRA
        // =====================================================================

        /// <summary>Laço de quebra, ou null se o id não for de quebra.</summary>
        private static float[] CreateBreakdownLoop(SoundLoop id, ref Rng rng)
        {
            float[] data;
            switch (id)
            {
                case SoundLoop.SymptomKnock:
                {
                    // Biela batendo a 3000 rpm: uma martelada por volta (50 por segundo), uma forte e
                    // uma fraca, com o "tóc" metálico do mancal folgado. Somadas dando a volta no fim
                    // do vetor: o laço fecha por construção.
                    const float seconds = 1.0f;
                    data = new float[Samples(seconds)];
                    float period = 60f / 3000f;
                    int count = (int)Math.Round(seconds / period);
                    for (int k = 0; k < count; k++)
                    {
                        float amp = (k % 2 == 0 ? 1f : 0.55f) * rng.Range(0.75f, 1f);
                        AddKnockWrapped(data, k * period + rng.Range(-0.0006f, 0.0006f), amp, 1150f, 2350f, ref rng);
                    }

                    LowPassLoop(data, 6000f);
                    RemoveDc(data);
                    Normalize(data, 0.8f);
                    return data;
                }

                case SoundLoop.SymptomPing:
                {
                    // Detonação: pinos agudos ("grilo") em rajadas irregulares, mais fortes a cada
                    // explosão (quatro cilindros a 3000 rpm = 100 por segundo).
                    const float seconds = 1.0f;
                    data = new float[Samples(seconds)];
                    float period = 0.010f;
                    int count = (int)Math.Round(seconds / period);
                    for (int k = 0; k < count; k++)
                    {
                        if (rng.Next01() < 0.45f) continue;
                        float amp = rng.Range(0.3f, 1f);
                        AddKnockWrapped(data, k * period + rng.Range(0f, 0.002f), amp, rng.Range(5600f, 6800f),
                            rng.Range(8200f, 9400f), ref rng);
                    }

                    RemoveDc(data);
                    Normalize(data, 0.75f);
                    return data;
                }

                case SoundLoop.SymptomGearWhine:
                {
                    // Câmbio pedindo socorro: o uivo das engrenagens (um tom e o dobro, ciclos inteiros
                    // no laço) e, a cada volta do eixo, o estalo do dente lascado.
                    const float seconds = 1.0f;
                    data = new float[Samples(seconds)];
                    int n = data.Length;
                    for (int i = 0; i < n; i++)
                    {
                        double t = (double)i / n;
                        double wobble = 0.8 + 0.2 * Math.Sin(TwoPi * 5.0 * t);
                        data[i] = (float)((Math.Sin(TwoPi * 880.0 * t) * 0.5 + Math.Sin(TwoPi * 1760.0 * t + 0.4) * 0.22
                                           + Math.Sin(TwoPi * 2640.0 * t + 1.1) * 0.08) * wobble);
                    }

                    float[] hiss = White(seconds + 0.2f, ref rng);
                    Sweep(hiss, Filter.BandPass, 2200f, 2200f, 2f);
                    Normalize(hiss, 0.12f);
                    float[] grit = MakeLoop(hiss, n);
                    for (int i = 0; i < n; i++) data[i] += grit[i];
                    for (int k = 0; k < 12; k++)
                        AddKnockWrapped(data, k / 12f + rng.Range(0f, 0.004f), rng.Range(0.8f, 1.3f), 1900f, 3300f, ref rng);
                    RemoveDc(data);
                    Normalize(data, 0.75f);
                    return data;
                }

                case SoundLoop.SymptomTurboScreech:
                {
                    // Rolamento da turbina indo embora: o apito sobe e treme, e o rotor raspa na carcaça.
                    const float seconds = 1.0f;
                    float[] raw = White(seconds + 0.25f, ref rng);
                    Sweep(raw, Filter.BandPass, 4600f, 4600f, 6f);
                    Normalize(raw, 0.5f);
                    data = MakeLoop(raw, Samples(seconds));
                    int n = data.Length;
                    double phase = 0.0;
                    for (int i = 0; i < n; i++)
                    {
                        double t = (double)i / n;
                        // 6400 Hz * 1 s = ciclos inteiros; o tremor (7 Hz) também fecha no laço.
                        double hz = 6400.0 + 260.0 * Math.Sin(TwoPi * 7.0 * t);
                        phase += TwoPi * hz / SampleRate;
                        double rub = 0.6 + 0.4 * Math.Sin(TwoPi * 23.0 * t);
                        data[i] = (float)(data[i] * rub + Math.Sin(phase) * 0.35);
                    }

                    RemoveDc(data);
                    Normalize(data, 0.7f);
                    return data;
                }

                case SoundLoop.SymptomHiss:
                {
                    // Compressão vazando pela junta: chiado que pulsa a cada explosão.
                    const float seconds = 1.0f;
                    float[] raw = White(seconds + 0.25f, ref rng);
                    Sweep(raw, Filter.BandPass, 3600f, 3600f, 0.9f);
                    data = MakeLoop(raw, Samples(seconds));
                    int n = data.Length;
                    for (int i = 0; i < n; i++)
                    {
                        double t = (double)i / n;
                        double pulse = 0.45 + 0.55 * Math.Pow(0.5 + 0.5 * Math.Sin(TwoPi * 25.0 * t), 3.0);
                        data[i] *= (float)pulse;
                    }

                    RemoveDc(data);
                    Normalize(data, 0.7f);
                    return data;
                }

                case SoundLoop.FireCrackle:
                {
                    // Fogo: o ronco grave das chamas e estalos secos aqui e ali.
                    const float seconds = 3.0f;
                    float[] raw = White(seconds + 0.4f, ref rng);
                    Sweep(raw, Filter.LowPass, 650f, 650f, 0.8f);
                    float[] flutter = White(seconds + 0.4f, ref rng);
                    Sweep(flutter, Filter.BandPass, 1400f, 1400f, 0.7f);
                    Normalize(raw, 0.7f);
                    Normalize(flutter, 0.18f);
                    for (int i = 0; i < raw.Length; i++) raw[i] += flutter[i];
                    data = MakeLoop(raw, Samples(seconds));
                    int n = data.Length;
                    for (int i = 0; i < n; i++)
                    {
                        double t = (double)i / n;
                        data[i] *= (float)(0.75 + 0.15 * Math.Sin(TwoPi * 4.0 * t) + 0.10 * Math.Sin(TwoPi * 11.0 * t + 0.6));
                    }

                    for (int k = 0; k < 45; k++)
                        AddCrackleWrapped(data, rng.Range(0f, seconds), rng.Range(0.25f, 0.9f), ref rng);
                    RemoveDc(data);
                    Normalize(data, 0.75f);
                    return data;
                }

                case SoundLoop.SteamHiss:
                {
                    // Vapor: chiado largo e forte, tremendo de leve.
                    const float seconds = 2.5f;
                    float[] raw = White(seconds + 0.4f, ref rng);
                    float[] high = (float[])raw.Clone();
                    Sweep(raw, Filter.BandPass, 3300f, 3300f, 0.7f);
                    Sweep(high, Filter.HighPass, 6500f, 6500f, 0.8f);
                    Normalize(raw, 0.7f);
                    Normalize(high, 0.25f);
                    for (int i = 0; i < raw.Length; i++) raw[i] += high[i];
                    data = MakeLoop(raw, Samples(seconds));
                    int n = data.Length;
                    for (int i = 0; i < n; i++)
                    {
                        double t = (double)i / n;
                        data[i] *= (float)(0.85 + 0.15 * Math.Sin(TwoPi * 30.0 * t));
                    }

                    RemoveDc(data);
                    Normalize(data, 0.7f);
                    return data;
                }

                case SoundLoop.BrokenRattle:
                {
                    // Pedaços soltos batendo no cárter (ou na caixa) a cada volta da roda, e o
                    // raspado do que ficou travado.
                    const float seconds = 1.0f;
                    float[] raw = White(seconds + 0.25f, ref rng);
                    Sweep(raw, Filter.BandPass, 850f, 850f, 1.6f);
                    Normalize(raw, 0.25f);
                    data = MakeLoop(raw, Samples(seconds));
                    int n = data.Length;
                    for (int i = 0; i < n; i++)
                    {
                        double t = (double)i / n;
                        data[i] *= (float)(0.6 + 0.4 * Math.Sin(TwoPi * 14.0 * t));
                    }

                    float at = 0f;
                    while (at < seconds)
                    {
                        AddKnockWrapped(data, at, rng.Range(0.35f, 1f), rng.Range(1500f, 2600f), rng.Range(3200f, 4800f), ref rng);
                        at += rng.Range(0.035f, 0.085f);
                    }

                    RemoveDc(data);
                    Normalize(data, 0.75f);
                    return data;
                }

                default:
                    return null;
            }
        }

        // =====================================================================
        //  BLOCOS DE SOM DAS QUEBRAS
        // =====================================================================

        /// <summary>Soma <paramref name="layer"/> em <paramref name="data"/> a partir de um instante.</summary>
        private static void Mix(float[] data, float[] layer, float startSec)
        {
            int start = startSec <= 0f ? 0 : Samples(startSec);
            int edge = Math.Max(1, Samples(0.004f));
            for (int i = 0; i < layer.Length && start + i < data.Length; i++)
            {
                float gain = 1f;
                if (i < edge) gain = (float)i / edge;
                int left = layer.Length - 1 - i;
                if (left < edge) gain *= (float)left / edge;
                data[start + i] += layer[i] * gain;
            }
        }

        /// <summary>Ferro tocando como sino: senos fora de harmonia caindo devagar.</summary>
        private static void AddRing(float[] data, float startSec, float lengthSec, float[] partials, float amp, float decay)
        {
            for (int i = 0; i < partials.Length; i++)
                AddTone(data, startSec, lengthSec, partials[i], partials[i] * 0.995f, amp / (1f + i * 0.6f), decay * (1f + i * 0.4f),
                    Wave.Sine);
        }

        /// <summary>Um pedaço de metal batendo no asfalto (ou na carcaça).</summary>
        private static void AddMetalHit(float[] data, float startSec, float amp, float hz, ref Rng rng)
        {
            AddNoise(data, startSec, 0.030f, amp, 110f, Filter.BandPass, hz, hz * 0.8f, 2.5f, ref rng);
            AddTone(data, startSec, 0.090f, hz * 1.13f, hz * 1.1f, amp * 0.5f, 45f, Wave.Sine);
            AddTone(data, startSec, 0.070f, hz * 1.71f, hz * 1.69f, amp * 0.25f, 60f, Wave.Sine);
        }

        /// <summary>Estouro de escapamento (pipoco) num som curto.</summary>
        private static void AddExhaustBang(float[] data, float startSec, float amp, ref Rng rng)
        {
            AddTone(data, startSec, 0.090f, 180f, 70f, amp * 0.9f, 30f, Wave.Triangle);
            AddNoise(data, startSec, 0.060f, amp, 55f, Filter.LowPass, 2600f, 900f, 0.9f, ref rng);
        }

        /// <summary>Bolha estourando: um seno curto subindo de tom.</summary>
        private static void AddBubble(float[] data, float startSec, float amp, float hz)
        {
            AddTone(data, startSec, 0.035f, hz, hz * 1.8f, amp, 60f, Wave.Sine);
        }

        /// <summary>
        /// Batida curta e metálica (duas ressonâncias e um estalo de ruído), somada dando a volta no
        /// fim do vetor, para laços.
        /// </summary>
        private static void AddKnockWrapped(float[] data, float startSec, float amp, float hzA, float hzB, ref Rng rng)
        {
            int n = data.Length;
            int start = (int)Math.Round(startSec * SampleRate);
            int count = Samples(0.018f);
            double phaseA = rng.Next01() * TwoPi;
            double phaseB = rng.Next01() * TwoPi;
            double stepA = TwoPi * hzA / SampleRate;
            double stepB = TwoPi * hzB / SampleRate;
            for (int i = 0; i < count; i++)
            {
                double t = (double)i / SampleRate;
                double attack = 1.0 - Math.Exp(-t / 0.0003);
                double ring = Math.Sin(phaseA + stepA * i) * Math.Exp(-t * 260.0) + 0.6 * Math.Sin(phaseB + stepB * i) * Math.Exp(-t * 340.0);
                double click = rng.Signed() * Math.Exp(-t * 900.0) * 0.8;
                int index = ((start + i) % n + n) % n;
                data[index] += (float)((ring + click) * attack * amp);
            }
        }

        /// <summary>Estalo de madeira/óleo no fogo, somado dando a volta no fim do vetor.</summary>
        private static void AddCrackleWrapped(float[] data, float startSec, float amp, ref Rng rng)
        {
            int n = data.Length;
            int start = (int)Math.Round(startSec * SampleRate);
            int count = Samples(0.006f);
            float last = 0f;
            for (int i = 0; i < count; i++)
            {
                double t = (double)i / SampleRate;
                float noise = rng.Signed();
                float high = noise - last; // derivada: estalo agudo
                last = noise;
                int index = ((start + i) % n + n) % n;
                data[index] += (float)(high * Math.Exp(-t * 700.0) * amp);
            }
        }

        /// <summary>
        /// Uma pessoa da plateia fazendo "ôôô": vogal fechada, ataque macio, o tom caindo até o fim.
        /// </summary>
        private static void AddGasp(float[] data, float startSec, float lengthSec, float f0, float fall, float f1, float f2,
            float amp, ref Rng rng)
        {
            int start = Samples(startSec);
            int count = Samples(lengthSec);
            var first = new Formant();
            var second = new Formant();
            float c1 = (float)(2.0 * Math.Sin(Math.PI * f1 / SampleRate));
            float c2 = (float)(2.0 * Math.Sin(Math.PI * f2 / SampleRate));
            double phase = rng.Next01();
            for (int k = 0; k < count; k++)
            {
                int i = start + k;
                if (i >= data.Length) break;
                double t = (double)k / count;
                double envelope = Math.Min(1.0, t / 0.12) * Math.Pow(1.0 - t, 1.6);
                double hz = f0 * (1.0 - (1.0 - fall) * t) * (1.0 + 0.012 * Math.Sin(TwoPi * 5.5 * k / SampleRate));
                phase += hz / SampleRate;
                if (phase >= 1.0) phase -= 1.0;
                float source = (float)(2.0 * phase - 1.0) * 0.8f + rng.Signed() * 0.3f;
                float voice = first.Next(source, c1, 0.22f) + 0.5f * second.Next(source, c2, 0.3f);
                data[i] += (float)(voice * envelope * amp);
            }
        }
    }
}
