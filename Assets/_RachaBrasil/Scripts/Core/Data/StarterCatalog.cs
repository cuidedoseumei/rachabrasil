using System.Collections.Generic;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Catálogo inicial do jogo definido em código: 17 carros (anos 50 aos atuais, nomes paródia),
    /// peças por componente (cerca de 90), 7 pistas. Serve a três propósitos:
    ///   1. O menu "Racha Brasil > Gerar Banco de Dados Inicial" grava tudo como assets (.asset).
    ///   2. Fallback em runtime quando o asset GameDatabase ainda não existe.
    ///   3. Base dos testes automatizados de balanceamento.
    /// Todos os nomes de carros e marcas são fictícios (paródias).
    /// </summary>
    public static class StarterCatalog
    {
        public static GameDatabase CreateDatabase()
        {
            var database = ScriptableObject.CreateInstance<GameDatabase>();
            database.name = "GameDatabase";
            database.cars = CreateCars();
            database.parts = CreateParts();
            database.tracks = CreateTracks();
            database.RebuildIndex();
            return database;
        }

        // =====================================================================
        //  CARROS
        // =====================================================================

        public static List<CarData> CreateCars()
        {
            var cars = new List<CarData>();

            // ------------------------------------------------- Anos 50-70
            cars.Add(Car("fusqueta_1600", "Fusqueta 1600", 1974, CarEra.Classicos50a70, 6500, 1, 1.0f,
                "O besouro que motorizou o Brasil. Motor a ar lá atrás: pouco cavalo, muita tração.",
                Engine("Boxer 1600 a ar", 1584, 4, 54f, 4200f, 10.8f, 2800f, 4800f, 17f, 0.6f, 1f),
                Gearbox(4.125f, 0.50f, 16f, 3.80f, 2.06f, 1.32f, 0.89f),
                Chassis(DrivetrainType.RWD, 780f, 0.40f, 2.40f, 0.50f, 0.48f, 1.80f, 0.645f, 165f, 225f, 0.90f)));

            cars.Add(Car("chevettao_tubarao", "Chevettão Tubarão", 1974, CarEra.Classicos50a70, 8000, 1, 1.0f,
                "Tração traseira leve e barata. A escola de arrancada de muita gente.",
                Engine("1.4 Carburado", 1398, 4, 62f, 5400f, 9.8f, 3200f, 6000f, 18f, 0.6f, 1f),
                Gearbox(3.90f, 0.48f, 16f, 3.75f, 2.16f, 1.38f, 1.00f),
                Chassis(DrivetrainType.RWD, 870f, 0.54f, 2.39f, 0.50f, 0.44f, 1.80f, 0.578f, 155f, 235f, 0.90f)));

            cars.Add(Car("opalao_4100", "Opalão 4100", 1975, CarEra.Classicos50a70, 38000, 3, 1.3f,
                "Seis cilindros em linha de 4,1 litros. Torque de trator e bloco que aguenta desaforo.",
                Engine("Seis-em-linha 4100", 4093, 6, 135f, 4000f, 28.5f, 2400f, 4800f, 56f, 0.8f, 0f),
                Gearbox(3.08f, 0.50f, 42f, 3.07f, 2.02f, 1.39f, 1.00f),
                Chassis(DrivetrainType.RWD, 1180f, 0.56f, 2.67f, 0.52f, 0.44f, 1.95f, 0.615f, 185f, 275f, 0.90f)));

            cars.Add(Car("mavericao_v8", "Mavericão V8", 1974, CarEra.Classicos50a70, 85000, 3, 1.3f,
                "Cupê americano com V8 de 5 litros. O ronco que para o posto de gasolina.",
                Engine("V8 302", 4942, 8, 142f, 4400f, 32f, 2400f, 5200f, 62f, 0.8f, 0f),
                Gearbox(3.07f, 0.50f, 48f, 2.78f, 1.93f, 1.36f, 1.00f),
                Chassis(DrivetrainType.RWD, 1390f, 0.56f, 2.62f, 0.52f, 0.45f, 1.95f, 0.629f, 195f, 295f, 0.90f)));

            cars.Add(Car("dodjao_charger", "Dodjão Charger", 1975, CarEra.Classicos50a70, 110000, 3, 1.3f,
                "O maior V8 nacional: 5,2 litros de torque bruto em uma carroceria pesada.",
                Engine("V8 318", 5212, 8, 165f, 4400f, 36f, 2400f, 5000f, 70f, 0.8f, 0f),
                Gearbox(3.15f, 0.50f, 52f, 2.67f, 1.86f, 1.30f, 1.00f),
                Chassis(DrivetrainType.RWD, 1560f, 0.56f, 2.82f, 0.53f, 0.46f, 2.05f, 0.643f, 205f, 295f, 0.90f)));

            // ------------------------------------------------- Anos 80-90
            cars.Add(Car("golzera_quadrado_ap", "Golzera Quadrado AP", 1989, CarEra.Anos80e90, 16000, 2, 1.0f,
                "O quadrado com o motor mais preparado do Brasil. Aceita turbina como ninguém.",
                Engine("APzão 1.8", 1781, 4, 96f, 5200f, 15.2f, 3400f, 6400f, 34f, 1.2f, 0f),
                Gearbox(4.11f, 0.45f, 22f, 3.45f, 1.94f, 1.29f, 0.97f, 0.80f),
                Chassis(DrivetrainType.FWD, 900f, 0.61f, 2.36f, 0.50f, 0.42f, 1.85f, 0.578f, 185f, 225f, 0.96f)));

            cars.Add(Car("voyageira_gl", "Voyageira GL", 1987, CarEra.Anos80e90, 11000, 1, 1.0f,
                "Sedã de família com o mesmo coração do Golzera. Discreta até a turbina encher.",
                Engine("APzão 1.6", 1596, 4, 80f, 5600f, 12.5f, 2600f, 6200f, 30f, 1.2f, 0f),
                Gearbox(4.11f, 0.45f, 20f, 3.45f, 1.94f, 1.29f, 0.91f),
                Chassis(DrivetrainType.FWD, 920f, 0.60f, 2.36f, 0.50f, 0.44f, 1.83f, 0.575f, 175f, 225f, 0.95f)));

            cars.Add(Car("uninho_bota", "Uninho Bota", 1990, CarEra.Anos80e90, 12000, 1, 1.0f,
                "A botinha ortopédica: leve, valente e mais rápida do que parece.",
                Engine("Sevelzinho 1.5", 1497, 4, 85f, 5600f, 12.9f, 3000f, 6300f, 22f, 0.8f, 0f),
                Gearbox(3.76f, 0.45f, 18f, 4.09f, 2.24f, 1.47f, 1.04f, 0.86f),
                Chassis(DrivetrainType.FWD, 830f, 0.62f, 2.36f, 0.52f, 0.36f, 1.83f, 0.545f, 165f, 205f, 0.95f)));

            cars.Add(Car("kadettao_gsi", "Kadettão GSi", 1992, CarEra.Anos80e90, 24000, 2, 1.0f,
                "Esportivo dos anos 90 com 2 litros de injeção e câmbio curtinho.",
                Engine("Família Dois 2.0", 1998, 4, 121f, 5400f, 17.6f, 3000f, 6400f, 32f, 0.9f, 0f),
                Gearbox(3.72f, 0.45f, 26f, 3.55f, 2.16f, 1.48f, 1.13f, 0.89f),
                Chassis(DrivetrainType.FWD, 1040f, 0.61f, 2.52f, 0.50f, 0.32f, 1.90f, 0.578f, 185f, 225f, 0.98f)));

            cars.Add(Car("civiczao_vti", "Civiczão VTi", 1994, CarEra.Anos80e90, 55000, 3, 1.5f,
                "Japonês que gira 8 mil rpm. Aspirado de 100 cv por litro: taxa alta, detona fácil com turbo.",
                Engine("Vetequi 1.6 16V", 1595, 4, 160f, 7600f, 15.3f, 7000f, 8200f, 30f, 0.8f, 2f),
                Gearbox(4.40f, 0.40f, 24f, 3.23f, 2.105f, 1.458f, 1.107f, 0.848f),
                Chassis(DrivetrainType.FWD, 1070f, 0.61f, 2.57f, 0.48f, 0.32f, 1.86f, 0.596f, 195f, 235f, 1.02f)));

            // ------------------------------------------------- Anos 2000-atuais
            cars.Add(Car("golzera_g4", "Golzera G4", 2006, CarEra.Anos2000Atuais, 22000, 2, 1.0f,
                "A geração bolinha com o velho APzão flex. Base favorita das dianteiras turbo.",
                Engine("APzão 1.8 Flex", 1781, 4, 103f, 5250f, 15.5f, 3000f, 6400f, 34f, 1.2f, 0f),
                Gearbox(4.11f, 0.45f, 22f, 3.45f, 1.94f, 1.29f, 0.97f, 0.80f),
                Chassis(DrivetrainType.FWD, 950f, 0.61f, 2.47f, 0.50f, 0.34f, 1.93f, 0.578f, 185f, 225f, 1.00f)));

            cars.Add(Car("corsinha_wind", "Corsinha Wind", 1996, CarEra.Anos2000Atuais, 9000, 1, 1.0f,
                "Popular 1.0 de 60 cv. Motor pequeno: turbina grande aqui só faz barulho.",
                Engine("Milzinho 1.0", 999, 4, 60f, 6000f, 8.3f, 3000f, 6500f, 14f, 0.7f, 0f),
                Gearbox(4.87f, 0.45f, 14f, 3.73f, 2.14f, 1.41f, 1.12f, 0.89f),
                Chassis(DrivetrainType.FWD, 865f, 0.62f, 2.44f, 0.51f, 0.35f, 1.88f, 0.561f, 165f, 205f, 0.97f)));

            cars.Add(Car("lancerao_evo", "Lancerão Evo", 2006, CarEra.Anos2000Atuais, 260000, 4, 2.2f,
                "Sedã de rali com tração integral e 2 litros turbo. Larga como um foguete em qualquer piso.",
                FactoryTurboEngine("Quatro-G 2.0 Turbo", 1997, 4, 286f, 6500f, 40f, 3500f, 7200f,
                    1.25f, 3300f, false, 58f, 1.7f, -4f),
                Gearbox(4.529f, 0.35f, 60f, 2.909f, 1.944f, 1.434f, 1.100f, 0.868f),
                Chassis(DrivetrainType.AWD, 1400f, 0.60f, 2.625f, 0.50f, 0.36f, 2.10f, 0.643f, 235f, 275f, 1.10f)));

            cars.Add(Car("beeme_m_tres", "Bêeme M-Três", 2022, CarEra.Anos2000Atuais, 620000, 5, 3.0f,
                "Sedã alemão com seis cilindros biturbo e tração traseira. 510 cv tentando achar chão.",
                FactoryTurboEngine("Seis-em-linha 3.0 Biturbo", 2993, 6, 510f, 6250f, 66.3f, 4000f, 7200f,
                    1.30f, 2600f, true, 100f, 1.8f, -5f),
                Gearbox(3.154f, 0.12f, 95f, 5.00f, 3.20f, 2.143f, 1.72f, 1.313f, 1.00f, 0.823f, 0.64f),
                Chassis(DrivetrainType.RWD, 1730f, 0.53f, 2.857f, 0.49f, 0.34f, 2.30f, 0.679f, 285f, 325f, 1.18f)));

            cars.Add(Car("audizao_rs_tres", "Audizão RS-Três", 2022, CarEra.Anos2000Atuais, 480000, 5, 3.0f,
                "Hatch de cinco cilindros turbo e tração integral. O ronco mais bonito do paddock.",
                FactoryTurboEngine("Cinco-em-linha 2.5 Turbo", 2480, 5, 400f, 6000f, 51f, 3800f, 7000f,
                    1.35f, 2500f, true, 88f, 1.8f, -5f),
                Gearbox(4.06f, 0.10f, 75f, 3.56f, 2.28f, 1.52f, 1.02f, 0.79f, 0.64f, 0.53f),
                Chassis(DrivetrainType.AWD, 1570f, 0.59f, 2.631f, 0.50f, 0.33f, 2.17f, 0.654f, 245f, 275f, 1.15f)));

            cars.Add(Car("porschao_nove_onze_turbo", "Porschão Nove-Onze Turbo", 2023, CarEra.Anos2000Atuais, 1600000, 6, 4.0f,
                "Boxer biturbo pendurado atrás do eixo e tração integral. A largada mais violenta de fábrica.",
                FactoryTurboEngine("Boxer 3.7 Biturbo", 3745, 6, 650f, 6750f, 81.6f, 3800f, 7200f,
                    1.50f, 2500f, true, 118f, 2.0f, -5f),
                Gearbox(3.02f, 0.08f, 110f, 4.89f, 3.17f, 2.15f, 1.56f, 1.18f, 0.94f, 0.76f, 0.61f),
                Chassis(DrivetrainType.AWD, 1640f, 0.38f, 2.45f, 0.46f, 0.33f, 2.10f, 0.722f, 315f, 345f, 1.22f)));

            cars.Add(Car("godzilla_gt_erre", "Godzilla GT-Erre", 2020, CarEra.Anos2000Atuais, 950000, 6, 4.0f,
                "O monstro japonês: V6 biturbo montado à mão e tração integral. Aguenta 1000 cv com miolo forjado.",
                FactoryTurboEngine("V6 3.8 Biturbo", 3799, 6, 570f, 6800f, 65f, 4400f, 7100f,
                    1.00f, 3200f, true, 105f, 1.6f, -4f),
                Gearbox(3.70f, 0.15f, 85f, 4.056f, 2.301f, 1.595f, 1.248f, 1.001f, 0.796f),
                Chassis(DrivetrainType.AWD, 1750f, 0.54f, 2.78f, 0.49f, 0.27f, 2.30f, 0.708f, 285f, 325f, 1.20f)));

            // Aparência provisória: silhueta e cor de fábrica.
            Look(cars, "fusqueta_1600", CarBodyStyle.Besouro, 0.93f, 0.90f, 0.78f);
            Look(cars, "chevettao_tubarao", CarBodyStyle.Seda, 0.85f, 0.55f, 0.10f);
            Look(cars, "opalao_4100", CarBodyStyle.Fastback, 0.10f, 0.10f, 0.12f);
            Look(cars, "mavericao_v8", CarBodyStyle.Fastback, 0.90f, 0.75f, 0.05f);
            Look(cars, "dodjao_charger", CarBodyStyle.Fastback, 0.55f, 0.08f, 0.10f);
            Look(cars, "golzera_quadrado_ap", CarBodyStyle.Hatch, 0.80f, 0.10f, 0.10f);
            Look(cars, "voyageira_gl", CarBodyStyle.Seda, 0.60f, 0.62f, 0.65f);
            Look(cars, "uninho_bota", CarBodyStyle.Hatch, 0.95f, 0.95f, 0.95f);
            Look(cars, "kadettao_gsi", CarBodyStyle.Hatch, 0.15f, 0.20f, 0.60f);
            Look(cars, "civiczao_vti", CarBodyStyle.Hatch, 0.12f, 0.30f, 0.72f);
            Look(cars, "golzera_g4", CarBodyStyle.Hatch, 0.70f, 0.72f, 0.75f);
            Look(cars, "corsinha_wind", CarBodyStyle.Hatch, 0.20f, 0.55f, 0.80f);
            Look(cars, "lancerao_evo", CarBodyStyle.Seda, 0.92f, 0.92f, 0.95f);
            Look(cars, "beeme_m_tres", CarBodyStyle.Seda, 0.15f, 0.55f, 0.35f);
            Look(cars, "audizao_rs_tres", CarBodyStyle.Hatch, 0.45f, 0.47f, 0.50f);
            Look(cars, "porschao_nove_onze_turbo", CarBodyStyle.Esportivo, 0.95f, 0.80f, 0.10f);
            Look(cars, "godzilla_gt_erre", CarBodyStyle.Esportivo, 0.35f, 0.38f, 0.42f);

            for (int i = 0; i < cars.Count; i++)
                cars[i].locked = System.Array.IndexOf(CarsWithEngineSound, cars[i].id) < 0;

            return cars;
        }

        /// <summary>
        /// Carros liberados no jogo: só os que já têm som de motor próprio (enginesound, em
        /// Resources/Audio/Motores/&lt;id&gt;). Os demais ficam bloqueados (<see cref="CarData.locked"/>):
        /// não aparecem nas listas nem como adversários. Quando outro carro ganhar som, é só pôr o
        /// ID dele aqui.
        /// </summary>
        public static readonly string[] CarsWithEngineSound =
        {
            "fusqueta_1600",
            "chevettao_tubarao",
            "opalao_4100",
            "mavericao_v8",
            "dodjao_charger",
            "golzera_quadrado_ap",
            "uninho_bota",
            "kadettao_gsi",
            "civiczao_vti",
            "lancerao_evo"
        };

        private static void Look(List<CarData> cars, string id, CarBodyStyle style, float r, float g, float b)
        {
            for (int i = 0; i < cars.Count; i++)
            {
                if (cars[i].id != id) continue;
                cars[i].bodyStyle = style;
                cars[i].paintColor = new Color(r, g, b, 1f);
                return;
            }
        }

        private static CarData Car(string id, string displayName, int year, CarEra era, int price, int tier,
            float partsCostMultiplier, string description, EngineSpec engine, GearboxSpec gearbox, ChassisSpec chassis)
        {
            var car = ScriptableObject.CreateInstance<CarData>();
            car.name = "Car_" + id;
            car.id = id;
            car.displayName = displayName;
            car.year = year;
            car.era = era;
            car.priceBRL = price;
            car.careerTier = tier;
            car.partsCostMultiplier = partsCostMultiplier;
            car.description = description;
            car.engine = engine;
            car.gearbox = gearbox;
            car.chassis = chassis;
            return car;
        }

        /// <summary>Motor aspirado de fábrica: a curva base é a própria ficha técnica.</summary>
        private static EngineSpec Engine(string name, int displacementCc, int cylinders,
            float powerCv, float powerRpm, float torqueKgfm, float torqueRpm, float redlineRpm,
            float internalsTorqueLimit, float safeBoostBar, float knockSensitivityDeg)
        {
            var engine = new EngineSpec
            {
                engineName = name,
                displacementCc = displacementCc,
                cylinders = cylinders,
                naPeakPowerCv = powerCv,
                naPeakPowerRpm = powerRpm,
                naPeakTorqueKgfm = torqueKgfm,
                naPeakTorqueRpm = torqueRpm,
                nominalPowerCv = powerCv,
                nominalTorqueKgfm = torqueKgfm,
                idleRpm = 900f,
                redlineRpm = redlineRpm,
                stockInternalsTorqueLimitKgfm = internalsTorqueLimit,
                stockSafeBoostBar = safeBoostBar,
                knockSensitivityDeg = knockSensitivityDeg
            };
            ApplyGeometry(engine);
            return engine;
        }

        /// <summary>
        /// Diâmetro × curso, biela e taxa de cada motor (os do motor real em que a paródia se inspira).
        /// Biela 0 = estimada (1,65 × curso). Motor fora da lista fica com a geometria estimada.
        /// </summary>
        private static readonly Dictionary<string, float[]> EngineGeometry = new Dictionary<string, float[]>
        {
            //                                       diâmetro  curso  biela   taxa
            { "Boxer 1600 a ar",            new[] { 85.5f,  69.0f, 137.0f,  7.2f } },
            { "1.4 Carburado",              new[] { 82.0f,  66.2f,   0f,    7.8f } },
            { "Seis-em-linha 4100",         new[] { 98.4f,  89.7f, 152.4f,  8.0f } },
            { "V8 302",                     new[] { 101.6f, 76.2f, 129.3f,  8.0f } },
            { "V8 318",                     new[] { 99.3f,  84.1f, 157.2f,  8.4f } },
            { "APzão 1.8",                  new[] { 81.0f,  86.4f, 144.0f,  9.0f } },
            { "APzão 1.6",                  new[] { 81.0f,  77.4f, 144.0f,  9.0f } },
            { "Sevelzinho 1.5",             new[] { 86.4f,  63.9f,   0f,    8.5f } },
            { "Família Dois 2.0",           new[] { 86.0f,  86.0f, 143.0f,  9.2f } },
            { "Vetequi 1.6 16V",            new[] { 81.0f,  77.4f, 134.0f, 10.4f } },
            { "APzão 1.8 Flex",             new[] { 81.0f,  86.4f, 144.0f, 10.5f } },
            { "Milzinho 1.0",               new[] { 71.1f,  62.9f,   0f,    9.4f } },
            { "Quatro-G 2.0 Turbo",         new[] { 85.0f,  88.0f, 150.0f,  8.8f } },
            { "Seis-em-linha 3.0 Biturbo",  new[] { 84.0f,  90.0f, 144.35f, 9.3f } },
            { "Cinco-em-linha 2.5 Turbo",   new[] { 82.5f,  92.8f, 144.0f, 10.0f } },
            { "Boxer 3.7 Biturbo",          new[] { 102.0f, 76.4f,   0f,    8.7f } },
            { "V6 3.8 Biturbo",             new[] { 95.5f,  88.4f,   0f,    9.0f } }
        };

        private static void ApplyGeometry(EngineSpec engine)
        {
            float[] g;
            if (!EngineGeometry.TryGetValue(engine.engineName, out g)) return;
            engine.boreMm = g[0];
            engine.strokeMm = g[1];
            engine.rodLengthMm = g[2];
            engine.compressionRatio = g[3];
        }

        /// <summary>
        /// Motor turbo de fábrica: informa-se a ficha técnica (com turbo) e a pressão original; a
        /// curva base "equivalente aspirada" é obtida dividindo pelo ganho da sobrealimentação.
        /// Assim o motor + turbina original reproduzem a ficha, e trocar turbina/pressão escala certo.
        /// </summary>
        private static EngineSpec FactoryTurboEngine(string name, int displacementCc, int cylinders,
            float powerCv, float powerRpm, float torqueKgfm, float torqueRpm, float redlineRpm,
            float factoryBoostBar, float fullBoostRpm, bool launchControl,
            float internalsTorqueLimit, float safeBoostBar, float knockSensitivityDeg)
        {
            float boostFactor = CarPhysicsCalculator.FactoryBoostTorqueFactor(factoryBoostBar);
            EngineSpec engine = Engine(name, displacementCc, cylinders, powerCv / boostFactor, powerRpm,
                torqueKgfm / boostFactor, torqueRpm, redlineRpm, internalsTorqueLimit, safeBoostBar, knockSensitivityDeg);
            engine.nominalPowerCv = powerCv;
            engine.nominalTorqueKgfm = torqueKgfm;
            engine.factoryTurbo = true;
            engine.factoryBoostBar = factoryBoostBar;
            engine.factoryFullBoostRpm = fullBoostRpm;
            engine.hasFactoryLaunchControl = launchControl;
            return engine;
        }

        private static GearboxSpec Gearbox(float finalDrive, float shiftTimeSec, float torqueCapacityKgfm,
            params float[] gearRatios)
        {
            return new GearboxSpec
            {
                gearRatios = gearRatios,
                finalDrive = finalDrive,
                shiftTimeSec = shiftTimeSec,
                torqueCapacityKgfm = torqueCapacityKgfm
            };
        }

        private static ChassisSpec Chassis(DrivetrainType drivetrain, float curbWeightKg, float frontWeightFraction,
            float wheelbaseM, float cgHeightM, float dragCoefficient, float frontalAreaM2, float tireDiameterM,
            float stockTireWidthMm, float maxTireWidthMm, float stockTireMu)
        {
            return new ChassisSpec
            {
                drivetrain = drivetrain,
                curbWeightKg = curbWeightKg,
                frontWeightFraction = frontWeightFraction,
                wheelbaseM = wheelbaseM,
                cgHeightM = cgHeightM,
                dragCoefficient = dragCoefficient,
                frontalAreaM2 = frontalAreaM2,
                tireDiameterM = tireDiameterM,
                stockTireWidthMm = stockTireWidthMm,
                maxTireWidthMm = maxTireWidthMm,
                stockTireMu = stockTireMu
            };
        }

        // =====================================================================
        //  PEÇAS
        // =====================================================================

        public static List<PartData> CreateParts()
        {
            var parts = new List<PartData>();
            PartData p;

            // =================================================== MOTOR (miolo)
            // O motor aguenta o MENOR torque entre pistões, bielas, virabrequim e bloco, e a MENOR
            // pressão entre pistões, junta, bloco e cabeçote. Virabrequim e bloco originais têm folga:
            // quem quebra primeiro num motor de fábrica são os pistões e as bielas.

            // ---- pistões
            p = Part("pistoes_originais", "Pistões Fundidos Originais", PartSlot.Pistoes, 0, 0, 0.010f,
                "Pistões fundidos de fábrica. Aguentam o motor original e um pouco mais — só um pouco.");
            parts.Add(p);

            p = Part("pistoes_hipereuteticos", "Pistões Hipereutéticos", PartSlot.Pistoes, 1, 1600, 0.009f,
                "Liga com mais silício: um degrau acima do fundido, barato. Bom para aspirado e turbo fraquinho.");
            Strength(p, 1.3f, 1.5f, 200f);
            parts.Add(p);

            p = Part("pistoes_forjados", "Pistões Forjados", PartSlot.Pistoes, 2, 4200, 0.007f,
                "Pistões forjados: aguentam 1,8× o torque e bem mais pressão. Sem bielas e junta à altura, não adiantam.");
            Strength(p, 1.8f, 2.4f, 600f);
            parts.Add(p);

            p = Part("pistoes_forjados_competicao", "Pistões Forjados de Competição", PartSlot.Pistoes, 3, 11000, 0.006f,
                "Liga 2618, anéis de aço e saia curta. Para metanol, nitro e pressão absurda.");
            Strength(p, 4.0f, 4.0f, 1200f);
            parts.Add(p);

            // O pistão do topo acompanha as bielas e a junta do topo: não pode ser ele o elo mais fraco
            // de um motor todo preparado.
            p = Part("pistoes_forjados_pro", "Pistões Forjados Pro (Saia Reforçada)", PartSlot.Pistoes, 4, 19000, 0.006f,
                "Forjados de arrancada com pino grosso, saia e cabeça reforçadas: acompanham bielas billet e junta com o-ring.");
            Strength(p, 7.0f, 8.0f, 2000f);
            p.boostFloorBar = PhysicsConstants.TopEngineBoostFloorBar;
            parts.Add(p);

            // ---- bielas
            p = Part("bielas_originais", "Bielas Originais", PartSlot.Bielas, 0, 0, 0.008f,
                "Bielas de fábrica: o primeiro lugar onde um motor turbinado demais se abre.");
            parts.Add(p);

            p = Part("bielas_forjadas_i", "Bielas Forjadas em I", PartSlot.Bielas, 1, 3400, 0.006f,
                "Forjadas com parafusos de cromo-molibdênio: 1,8× o torque e 600 rpm a mais.");
            Strength(p, 1.8f, 1f, 600f);
            parts.Add(p);

            p = Part("bielas_forjadas_h", "Bielas Forjadas em H", PartSlot.Bielas, 2, 7000, 0.005f,
                "Perfil em H de competição: 4× o torque original e 1200 rpm a mais.");
            Strength(p, 4.0f, 1f, 1200f);
            parts.Add(p);

            p = Part("bielas_billet", "Bielas Billet", PartSlot.Bielas, 3, 16000, 0.004f,
                "Usinadas de um bloco maciço de aço: o que existe de mais forte. Billet: só nas categorias Slick e no No Prep.");
            Strength(p, 7.0f, 1f, 2000f);
            p.isBillet = true;
            parts.Add(p);

            // ---- virabrequim
            p = Part("virabrequim_original", "Virabrequim Original", PartSlot.Virabrequim, 0, 0, 0.004f,
                "Virabrequim de fábrica: aguenta o dobro do motor original, mas não gosta de giro alto.");
            Strength(p, 2.0f, 1f, 800f);
            parts.Add(p);

            p = Part("virabrequim_forjado", "Virabrequim Forjado", PartSlot.Virabrequim, 1, 6500, 0.003f,
                "Aço forjado e balanceado: 4× o torque original e giro de sobra.");
            Strength(p, 4.0f, 1f, 1500f);
            parts.Add(p);

            p = Part("virabrequim_billet", "Virabrequim Billet", PartSlot.Virabrequim, 2, 19000, 0.002f,
                "Usinado de uma barra maciça de aço: 8× o torque original. Billet: só nas categorias Slick e no No Prep.");
            Strength(p, 8.0f, 1f, 2500f);
            p.isBillet = true;
            parts.Add(p);

            // ---- bloco
            p = Part("bloco_original", "Bloco Original", PartSlot.Bloco, 0, 0, 0.002f,
                "O bloco de fábrica aguenta o dobro do motor original. Depois disso, racha.");
            Strength(p, 2.0f, 2.5f, 0f);
            p.maxBoreOversizeMm = 1f;
            p.maxStrokeGain = 0.10f;
            parts.Add(p);

            p = Part("bloco_encamisado", "Bloco Encamisado e Cintado", PartSlot.Bloco, 1, 8000, 0.002f,
                "Camisas de aço e cinta nos mancais: 4× o torque e a pressão do original.");
            Strength(p, 4.0f, 4.0f, 0f);
            p.maxBoreOversizeMm = 2f;
            p.maxStrokeGain = 0.15f;
            parts.Add(p);

            p = Part("bloco_competicao", "Bloco de Competição", PartSlot.Bloco, 2, 18000, 0.002f,
                "Bloco fundido em liga reforçada, paredes grossas e mancais de aço: 6× o original.");
            Strength(p, 6.0f, 6.0f, 0f);
            p.maxBoreOversizeMm = 3f;
            p.maxStrokeGain = 0.20f;
            parts.Add(p);

            p = Part("bloco_billet", "Bloco Billet", PartSlot.Bloco, 3, 45000, 0.001f,
                "Usinado de um bloco maciço de alumínio: 10× o original. Billet: só nas categorias Slick e no No Prep.");
            Strength(p, 10.0f, 10.0f, 0f);
            p.boostFloorBar = PhysicsConstants.TopEngineBoostFloorBar;
            p.isBillet = true;
            p.maxBoreOversizeMm = 5f;
            p.maxStrokeGain = 0.28f;
            parts.Add(p);

            // ========================================================= CABEÇOTE

            // ---- cabeçote
            p = Part("cabecote_original", "Cabeçote Original", PartSlot.Cabecote, 0, 0, 0.004f,
                "Dutos e válvulas de fábrica: torque em baixa, sem fôlego em alta.");
            p.boostToleranceMult = 4.0f;
            parts.Add(p);

            p = Part("cabecote_polido", "Cabeçote com Dutos Polidos", PartSlot.Cabecote, 1, 2200, 0.004f,
                "Dutos lixados e casados com o coletor: +5% de fluxo.");
            Flow(p, 1.05f, 0f, 0f);
            p.boostToleranceMult = 4.0f;
            parts.Add(p);

            p = Part("cabecote_valvulas_maiores", "Cabeçote Trabalhado com Válvulas Maiores", PartSlot.Cabecote, 2, 5000, 0.005f,
                "Dutos trabalhados e válvulas maiores: +8% de fluxo.");
            Flow(p, 1.08f, 0f, 0f);
            p.boostToleranceMult = 4.0f;
            p.valveSizeMm = 1f;
            parts.Add(p);

            p = Part("cabecote_cnc", "Cabeçote Usinado em CNC", PartSlot.Cabecote, 3, 12000, 0.006f,
                "Câmaras e dutos usinados em CNC: +15,5% de fluxo.");
            Flow(p, 1.155f, 0f, 0f);
            p.boostToleranceMult = 4.0f;
            p.valveSizeMm = 1.5f;
            parts.Add(p);

            p = Part("cabecote_billet", "Cabeçote Billet", PartSlot.Cabecote, 4, 30000, 0.005f,
                "Usinado de um bloco maciço: +22% de fluxo e vedação para pressão absurda. Billet: só nas categorias Slick e no No Prep.");
            Flow(p, 1.22f, 0f, 0f);
            p.boostToleranceMult = 8.0f;
            p.boostFloorBar = PhysicsConstants.TopEngineBoostFloorBar;
            p.isBillet = true;
            p.valveSizeMm = 2f;
            parts.Add(p);

            // ---- comando
            p = Part("comando_original", "Comando Original", PartSlot.Comando, 0, 0, 0.002f,
                "Comando de fábrica: marcha lenta redonda e força em baixa.");
            parts.Add(p);

            p = Part("comando_260", "Comando 260°", PartSlot.Comando, 1, 1200, 0.002f,
                "Comando leve de rua: +4% de fluxo quase sem perder em baixa.");
            Flow(p, 1.04f, 250f, 0.02f);
            p.camDurationDeg = 260f;
            p.camLiftMm = 10f;
            parts.Add(p);

            p = Part("comando_272", "Comando 272°", PartSlot.Comando, 2, 1800, 0.003f,
                "Comando bravo: +10% de fluxo e a potência 500 rpm mais alta. Perde um pouco em baixa.");
            Flow(p, 1.10f, 500f, 0.05f);
            p.camDurationDeg = 272f;
            p.camLiftMm = 10.5f;
            parts.Add(p);

            p = Part("comando_284", "Comando 284°", PartSlot.Comando, 3, 2600, 0.003f,
                "Comando de pista: +13% de fluxo e potência 1000 rpm mais alta. Lenta galopando.");
            Flow(p, 1.13f, 1000f, 0.12f);
            p.camDurationDeg = 284f;
            p.camLiftMm = 11f;
            parts.Add(p);

            p = Part("comando_296", "Comando 296°", PartSlot.Comando, 4, 3800, 0.004f,
                "Comando de competição: +16% de fluxo, potência 1500 rpm mais alta e quase nada em baixa.");
            Flow(p, 1.16f, 1500f, 0.20f);
            p.camDurationDeg = 296f;
            p.camLiftMm = 11.5f;
            parts.Add(p);

            p = Part("comando_310_roletado", "Comando 310° Roletado", PartSlot.Comando, 5, 7500, 0.004f,
                "Tuchos roletados e perfil agressivo: +20% de fluxo, potência 2000 rpm mais alta. Marcha lenta? Que marcha lenta?");
            Flow(p, 1.20f, 2000f, 0.28f);
            p.camDurationDeg = 310f;
            p.camLiftMm = 12f;
            parts.Add(p);

            // ---- molas e válvulas
            p = Part("molas_originais", "Molas e Válvulas Originais", PartSlot.Molas, 0, 0, 0.002f,
                "Acima do corte de fábrica as válvulas flutuam e batem no pistão.");
            p.springMaxLiftMm = 12f;
            parts.Add(p);

            p = Part("molas_reforcadas", "Molas Reforçadas", PartSlot.Molas, 1, 900, 0.002f,
                "Molas mais duras: 500 rpm a mais de giro seguro.");
            p.revLimitBonusRpm = 500f;
            p.springMaxLiftMm = 13.5f;
            parts.Add(p);

            p = Part("molas_duplas", "Molas Duplas + Válvulas de Inconel", PartSlot.Molas, 2, 2400, 0.002f,
                "Molas duplas e válvulas que aguentam calor de turbo: 1000 rpm a mais.");
            p.revLimitBonusRpm = 1000f;
            p.springMaxLiftMm = 15f;
            parts.Add(p);

            p = Part("molas_titanio", "Molas Duplas + Válvulas de Titânio", PartSlot.Molas, 3, 5200, 0.002f,
                "Válvulas e pratos de titânio, levíssimos: 1500 rpm a mais.");
            p.revLimitBonusRpm = 1500f;
            p.springMaxLiftMm = 16.5f;
            parts.Add(p);

            // ---- junta e prisioneiros
            p = Part("junta_original", "Junta e Parafusos Originais", PartSlot.Junta, 0, 0, 0.002f,
                "Junta de fibra e parafusos de fábrica: a pressão segura do motor original.");
            parts.Add(p);

            p = Part("junta_mls", "Junta de Aço Multicamadas (MLS)", PartSlot.Junta, 1, 1400, 0.002f,
                "Junta de aço em camadas: 2,4× a pressão segura do original.");
            p.boostToleranceMult = 2.4f;
            parts.Add(p);

            p = Part("junta_mls_prisioneiros", "Junta MLS + Prisioneiros", PartSlot.Junta, 2, 3000, 0.002f,
                "Prisioneiros de cromo-molibdênio no lugar dos parafusos: 4× a pressão do original.");
            p.boostToleranceMult = 4.0f;
            parts.Add(p);

            p = Part("junta_oring", "O-ring no Bloco + Prisioneiros", PartSlot.Junta, 3, 6500, 0.002f,
                "Anel de aço cravado no bloco em volta de cada cilindro: 8× a pressão do original. Com pistões Pro, bloco e cabeçote billet, qualquer motor aguenta 5,5 bar.");
            p.boostToleranceMult = 8.0f;
            p.boostFloorBar = PhysicsConstants.TopEngineBoostFloorBar;
            parts.Add(p);

            // ======================================================= ALIMENTAÇÃO
            // A vazão de combustível é a MENOR entre bicos e bomba.

            // ---- módulo
            p = Part("modulo_original", "Alimentação Original", PartSlot.Modulo, 0, 0, 0.001f,
                "Carburador ou injeção de fábrica: sem mapa, sem two-step.");
            parts.Add(p);

            p = Part("modulo_corte_2step", "Módulo de Corte (2-Step)", PartSlot.Modulo, 1, 900, 0.001f,
                "Só o corte de largada (two-step), sem mexer em mapa nem em pressão.");
            p.hasTwoStep = true;
            parts.Add(p);

            p = Part("modulo_corte_pressao", "Módulo de Corte + Controlador de Pressão", PartSlot.Modulo, 2, 1800, 0.001f,
                "Two-step e controle eletrônico da pressão do turbo, ainda sem mapa de injeção e ponto.");
            p.hasTwoStep = true;
            p.hasBoostControl = true;
            parts.Add(p);

            p = Part("modulo_ft300", "FuelTéqui FT-300", PartSlot.Modulo, 3, 4300, 0.001f,
                "Injeção programável: mapas de injeção e ignição, 2-step, controle de pressão e shift light.");
            p.isProgrammable = true;
            p.ecuTier = 1;
            p.hasTwoStep = true;
            p.hasBoostControl = true;
            parts.Add(p);

            p = Part("modulo_ft600", "FuelTéqui FT-600", PartSlot.Modulo, 4, 7000, 0.001f,
                "Topo de linha: soma compensações por tempo depois da largada e pressão por marcha.");
            p.isProgrammable = true;
            p.ecuTier = 2;
            p.hasTwoStep = true;
            p.hasBoostControl = true;
            parts.Add(p);

            // ---- bicos (vazão total = lb/h × bicos × cilindros × 1,62 cv)
            p = Part("bicos_originais", "Bicos Originais", PartSlot.Bicos, 0, 0, 0.002f,
                "Bicos ou giclês de fábrica: combustível só para a potência original e um pouco mais.");
            parts.Add(p);
            Injectors(parts, "bicos_42", "Bicos 42 lb", 1, 600, 42f, 1);
            Injectors(parts, "bicos_60", "Bicos 60 lb", 2, 900, 60f, 1);
            Injectors(parts, "bicos_80", "Bicos 80 lb", 3, 1300, 80f, 1);
            Injectors(parts, "bicos_120", "Bicos 120 lb", 4, 2000, 120f, 1);
            Injectors(parts, "bicos_160", "Bicos 160 lb", 5, 2800, 160f, 1);
            Injectors(parts, "bicos_225", "Bicos 225 lb", 6, 3800, 225f, 1);
            Injectors(parts, "bicos_duplos_200", "Rampa Dupla 2× 200 lb", 7, 5500, 200f, 2);
            Injectors(parts, "bicos_duplos_350", "Rampa Dupla 2× 350 lb", 8, 8500, 350f, 2);
            Injectors(parts, "bicos_nitro", "Injeção Mecânica de Nitro 4× 400 lb", 9, 14000, 400f, 4);

            // ---- bomba
            p = Part("bomba_original", "Bomba Original", PartSlot.Bomba, 0, 0, 0.001f,
                "Bomba de fábrica: combustível para a potência original e um pouco mais.");
            parts.Add(p);

            p = Part("bomba_alta", "Bomba de Alta Vazão", PartSlot.Bomba, 1, 900, 0.002f,
                "Bomba elétrica de 255 L/h: alimenta uns 650 cv na gasolina.");
            p.fuelPumpCapacityCv = 650f;
            parts.Add(p);

            p = Part("bomba_dupla", "Duas Bombas em Paralelo", PartSlot.Bomba, 2, 1800, 0.002f,
                "Duas bombas de alta com dosador: uns 1300 cv na gasolina.");
            p.fuelPumpCapacityCv = 1300f;
            parts.Add(p);

            p = Part("bomba_mecanica", "Bomba Mecânica de Competição", PartSlot.Bomba, 3, 3500, 0.002f,
                "Bomba tocada pelo motor, vazão para metanol: uns 4500 cv na gasolina.");
            p.fuelPumpCapacityCv = 4500f;
            parts.Add(p);

            p = Part("bomba_mecanica_nitro", "Bomba Mecânica de Nitro", PartSlot.Bomba, 4, 9000, 0.002f,
                "A bomba dos carros de nitrometano, que bebe 4,5× o volume da gasolina: uns 16000 cv na gasolina.");
            p.fuelPumpCapacityCv = 16000f;
            parts.Add(p);

            // ================================================== ADMISSÃO E ESCAPE
            p = Part("admissao_original", "Coletor e Borboleta Originais", PartSlot.Admissao, 0, 0, 0.001f,
                "Coletor de fábrica, desenhado para economia e silêncio.");
            parts.Add(p);

            p = Part("admissao_borboleta_maior", "Corpo de Borboleta Maior", PartSlot.Admissao, 1, 900, 0.001f,
                "Borboleta de diâmetro maior: +2% de fluxo.");
            Flow(p, 1.02f, 0f, 0f);
            parts.Add(p);

            p = Part("admissao_coletor_alta", "Coletor de Admissão de Alta", PartSlot.Admissao, 2, 2400, 0.001f,
                "Dutos curtos e plenum grande: +4% de fluxo e potência mais alta, perde um tico em baixa.");
            Flow(p, 1.04f, 250f, 0.02f);
            parts.Add(p);

            p = Part("admissao_itb", "Borboletas Individuais com Cornetas", PartSlot.Admissao, 3, 6500, 0.001f,
                "Uma borboleta por cilindro: +7% de fluxo e resposta instantânea. Ronco de carro de corrida.");
            Flow(p, 1.07f, 500f, 0.03f);
            parts.Add(p);

            p = Part("escape_original", "Escape Original", PartSlot.Escape, 0, 0, 0.002f,
                "Coletor de ferro e silenciosos de fábrica.");
            parts.Add(p);

            p = Part("escape_2_5", "Escape Dimensionado 2,5\"", PartSlot.Escape, 1, 1200, 0.002f,
                "Tubo de 2,5 polegadas sem abafador no caminho: +2% de fluxo e turbo enchendo um pouco antes.");
            Flow(p, 1.02f, 0f, 0f);
            p.spoolFlowMult = 0.97f;
            parts.Add(p);

            p = Part("escape_dimensionado_3", "Coletor Dimensionado + Escape 3\"", PartSlot.Escape, 2, 3000, 0.002f,
                "Coletor de inox com tubos do mesmo comprimento e escape de 3\": +4% de fluxo e turbo 7% mais cedo.");
            Flow(p, 1.04f, 0f, 0.01f);
            p.spoolFlowMult = 0.93f;
            parts.Add(p);

            p = Part("escape_aberto", "Escape Aberto", PartSlot.Escape, 3, 1800, 0.003f,
                "Direto do coletor para o mundo: +5% de fluxo e turbo 10% mais cedo. Perde um pouco em baixa e acorda o bairro.");
            Flow(p, 1.05f, 0f, 0.02f);
            p.spoolFlowMult = 0.90f;
            parts.Add(p);

            // ============================================================ TURBO
            p = Part("turbina_original", "Turbina Original de Fábrica", PartSlot.Turbina, 0, 0, 0.005f,
                "A turbina que veio no carro: casada com o motor, enche cedo e tem pouca folga de vazão.");
            p.isFactoryMatchedTurbo = true;
            parts.Add(p);

            Turbo(parts, "turbina_pequena", "Turbina Pequena .42", 1, 3800, 0.008f, 1.6f, 300f, 5000f, 0.25f,
                "Enche cedo até em motor 1.0, mas falta vazão acima de ~300 cv. Ideal para rua e 201 m.");
            Turbo(parts, "turbina_048", "Turbina .48", 2, 5600, 0.008f, 2.0f, 430f, 6500f, 0.35f,
                "Um degrau acima da .42: enche cedo num 1.6 e sopra até ~430 cv.");
            Turbo(parts, "turbina_media", "Turbina Média .50", 3, 7500, 0.009f, 2.4f, 560f, 8000f, 0.45f,
                "O equilíbrio para motores de 1.6 a 2.0: enche por volta de 4000 rpm e sopra até ~560 cv.");
            Turbo(parts, "turbina_057", "Turbina .57", 4, 10500, 0.009f, 2.8f, 720f, 9200f, 0.50f,
                "Para quem já passou dos 500 cv: enche mais tarde e sopra até ~720 cv.");
            Turbo(parts, "turbina_063_roletada", "Turbina .63 Roletada", 5, 14000, 0.010f, 3.2f, 900f, 10200f, 0.50f,
                "Eixo roletado e roda grande: ~900 cv. Num 2.0 enche lá pelos 5000 rpm.");
            Turbo(parts, "turbina_grande_roletada", "Turbina Grande .70 Roletada", 6, 19000, 0.010f, 3.6f, 1150f, 11500f, 0.60f,
                "Vazão para mais de 1100 cv, eixo roletado. Precisa de cilindrada ou muito giro: em motor pequeno não enche nunca.");
            Turbo(parts, "turbina_082_roletada", "Turbina .82 Roletada", 7, 26000, 0.011f, 4.0f, 1500f, 13500f, 0.70f,
                "~1500 cv. Feita para V8 e seis cilindros; em quatro cilindros só com muito giro e two-step.");
            Turbo(parts, "turbina_096_roletada", "Turbina .96 Roletada", 8, 34000, 0.012f, 4.0f, 1900f, 16000f, 0.80f,
                "~1900 cv numa turbina só. Para V8 grande no talo; enche tarde até nele.");
            Turbo(parts, "biturbo_082_roletado", "Biturbo .82 Roletado", 9, 52000, 0.013f, 4.0f, 3000f, 27000f, 0.70f,
                "Duas .82 em paralelo: ~3000 cv. Só enche em motor grande de seis cilindros ou V8 com muito giro.");
            parts[parts.Count - 1].turboCount = 2;

            // ---- wastegate (só faz efeito com turbina)
            p = Part("wastegate_original", "Válvula Interna da Turbina", PartSlot.Wastegate, 0, 0, 0.001f,
                "A válvula de alívio que vem na carcaça da turbina, presa numa mola.");
            parts.Add(p);
            Wastegate(parts, "wastegate_38", "Wastegate Externa 38 mm", 1, 1500, 0.2f, 0.92f,
                "Válvula separada da turbina: segura 0,2 bar a mais e deixa a turbina encher 8% mais rápido.");
            Wastegate(parts, "wastegate_44", "Wastegate Externa 44 mm", 2, 2600, 0.4f, 0.86f,
                "Válvula maior, controle mais fino: 0,4 bar a mais e turbina 14% mais rápida.");
            Wastegate(parts, "wastegate_60", "Wastegate Externa 60 mm", 3, 4200, 0.6f, 0.80f,
                "Para turbina grande e muita pressão: 0,6 bar a mais e turbina 20% mais rápida.");

            // ---- intercooler (só faz efeito com turbina)
            p = Part("intercooler_original", "Arrefecimento Original", PartSlot.Intercooler, 0, 0, 0.001f,
                "O intercooler de fábrica (nos carros turbo) ou nenhum: o ar comprimido entra quente.");
            parts.Add(p);
            Intercooler(parts, "intercooler_ar_ar", "Intercooler Ar-Ar Frontal", 1, 1800, 0.35f,
                "Colmeia na frente do radiador: ar mais frio rende mais por bar e detona menos.");
            Intercooler(parts, "intercooler_ar_agua", "Intercooler Ar-Água", 2, 4200, 0.60f,
                "Trocador com água perto do motor: esfria bem e responde rápido.");
            Intercooler(parts, "intercooler_gelo", "Intercooler Ar-Água com Gelo", 3, 6000, 0.85f,
                "Caixa de gelo no porta-malas: o ar entra gelado na puxada. Só para arrancada.");

            // ======================================================= TRANSMISSÃO
            // O câmbio aguenta o MENOR torque entre câmbio e diferencial/semieixos.
            p = Part("cambio_original", "Câmbio Original", PartSlot.Cambio, 0, 0, 0.006f,
                "Engrenagens de fábrica com relações fixas. Aguenta turbo leve (até ~0,8 bar); com mais pressão ou tranco de slick, quebra.");
            // 1,3× a capacidade de projeto do carro: folga de fábrica que segura uma turbina pequena com pouca pressão.
            p.gearboxCapacityMult = 1.3f;
            parts.Add(p);

            p = Part("cambio_forjado", "Câmbio com Engrenagens Forjadas", PartSlot.Cambio, 1, 8000, 0.005f,
                "Aguenta o dobro do original e libera a escolha das relações e do diferencial.");
            Gearbox(p, 2.6f, 0.32f, false);
            parts.Add(p);

            p = Part("cambio_dentes_retos", "Câmbio de Dentes Retos", PartSlot.Cambio, 2, 15000, 0.005f,
                "Engrenagens de dentes retos, barulhentas e fortes: 3,5× o torque e troca mais rápida.");
            Gearbox(p, 3.5f, 0.22f, false);
            parts.Add(p);

            p = Part("cambio_powershift", "Câmbio de Engate Rápido", PartSlot.Cambio, 3, 23500, 0.005f,
                "Dentes retos e engate rápido: troca em menos de um décimo sem tirar o pé, turbina sempre cheia.");
            Gearbox(p, 4.5f, 0.09f, true);
            parts.Add(p);

            p = Part("cambio_sequencial", "Câmbio Sequencial de Competição", PartSlot.Cambio, 4, 38000, 0.005f,
                "Sequencial de engates por garras: 6,5× o torque e trocas de seis centésimos.");
            Gearbox(p, 6.5f, 0.06f, true);
            parts.Add(p);

            p = Part("cambio_pro_mod", "Câmbio Sequencial Pro Mod", PartSlot.Cambio, 5, 52000, 0.005f,
                "Engrenagens de aço maraging e carcaça usinada: 10× o torque e trocas de cinco centésimos. " +
                "É o câmbio dos motores mais fortes da loja.");
            Gearbox(p, 10f, 0.05f, true);
            parts.Add(p);

            p = Part("embreagem_original", "Embreagem Original", PartSlot.Embreagem, 0, 0, 0.004f,
                "Disco orgânico e platô de fábrica: pega macio e vai apertando conforme o pedal sobe. Segura pouco acima do " +
                "motor de fábrica: com turbo ela patina nas marchas, esquenta e vitrifica.");
            p.clutchCapacityX = 1.5f;
            p.clutchHeatHalfKj = 200f;
            parts.Add(p);

            p = Part("embreagem_reforcada", "Embreagem Reforçada (Platô de Carga Alta)", PartSlot.Embreagem, 1, 1600, 0.004f,
                "Disco de kevlar e platô de carga alta: ainda pega macio, mas casa mais rápido e segura um turbo leve " +
                "sem patinar nas marchas. Esquenta menos que a original.");
            p.clutchGrab = 1.1f;
            p.clutchClampPerSec = 1.8f;
            p.clutchShockMult = 1.15f;
            p.clutchCapacityX = 2.0f;
            p.clutchHeatHalfKj = 300f;
            parts.Add(p);

            p = Part("embreagem_ceramica", "Embreagem de Cerâmica + Platô Reforçado", PartSlot.Embreagem, 2, 2800, 0.005f,
                "Disco de pastilhas de cerâmica: gruda de uma vez e casa rápido. Mais força na saída e mais tranco no câmbio; " +
                "com pouco pneu faz patinar e, com pouca força, derruba o giro. Segura um turbo de rua; não tem regulagem.");
            p.clutchGrab = 1.25f;
            p.clutchClampPerSec = 3f;
            p.clutchShockMult = 1.5f;
            p.clutchCapacityX = 2.6f;
            p.clutchHeatHalfKj = 500f;
            parts.Add(p);

            p = Part("embreagem_multidisco", "Embreagem Multidisco Deslizante de Arrancada", PartSlot.Embreagem, 3, 9500, 0.005f,
                "Vários discos e contrapesos: a pressão base das molas decide quanto ela patina na saída e os contrapesos " +
                "apertam conforme o giro sobe, até travar. Segura bólido, mas só rende acertada para a pista (Acerto): " +
                "base demais derruba o motor, de menos ela patina e queima.");
            p.clutchSlipper = true;
            p.clutchCapacityX = 2.5f;
            p.clutchCounterweightX = 6f;
            p.clutchHeatHalfKj = 300f;
            parts.Add(p);

            // A do topo acompanha o motor do topo: V8 de nitro no talo não pode ser segurado pela embreagem.
            p = Part("embreagem_multidisco_pro", "Embreagem Multidisco Pro (Discos de Metal Sinterizado)", PartSlot.Embreagem, 4, 16000, 0.005f,
                "Mais discos, carcaça maior e contrapesos mais pesados: a mesma regulagem da multidisco, mas segura " +
                "os motores mais fortes da loja e aguenta muito mais calor antes de perder aderência.");
            p.clutchSlipper = true;
            p.clutchCapacityX = 4.0f;
            p.clutchCounterweightX = 10f;
            p.clutchHeatHalfKj = 900f;
            parts.Add(p);

            p = Part("diferencial_original", "Diferencial e Semieixos Originais", PartSlot.Diferencial, 0, 0, 0.003f,
                "Aguentam um pouco mais que o câmbio original. Com câmbio reforçado, viram o elo mais fraco.");
            p.gearboxCapacityMult = 3.0f;
            parts.Add(p);

            p = Part("diferencial_reforcado", "Semieixos Reforçados", PartSlot.Diferencial, 1, 2500, 0.003f,
                "Semieixos e juntas de aço mais grosso: 4,5× o torque do câmbio original.");
            p.gearboxCapacityMult = 4.5f;
            parts.Add(p);

            p = Part("diferencial_blocado", "Diferencial Blocado + Semieixos de Competição", PartSlot.Diferencial, 2, 7000, 0.003f,
                "Diferencial travado e semieixos de competição: 8× o torque do câmbio original.");
            p.gearboxCapacityMult = 8.0f;
            parts.Add(p);

            p = Part("diferencial_pro_mod", "Diferencial Pro Mod + Semieixos de 40 Estrias", PartSlot.Diferencial, 3, 14000, 0.003f,
                "Carcaça fabricada, coroa grande e semieixos de 40 estrias: 12× o torque do câmbio original.");
            p.gearboxCapacityMult = 12.0f;
            parts.Add(p);

            // ============================================================ CHASSI
            Suspension(parts, "suspensao_original", "Suspensão Original", 0, 0, 0.002f, 0f, 0.5f, false,
                "Macia e alta: o carro levanta a frente, perde tração e sofre em piso irregular.");
            Suspension(parts, "suspensao_molas_esportivas", "Molas Esportivas + Amortecedores", 1, 1800, 0.003f, 0.25f, 0.6f, false,
                "Mais baixo e mais firme: segura um pouco a transferência de peso.");
            Suspension(parts, "suspensao_rosca", "Suspensão de Rosca", 2, 4200, 0.003f, 0.55f, 0.8f, false,
                "Altura e carga reguláveis: controla a transferência de peso e copia melhor o chão.");
            Suspension(parts, "suspensao_rosca_arrancada", "Rosca com Amortecedores de Arrancada", 3, 7800, 0.003f, 0.75f, 0.85f, false,
                "Amortecedores com extensão e compressão separadas, acertados para largar.");
            Suspension(parts, "suspensao_drag", "Suspensão Drag + Wheelie Bar", 4, 12500, 0.004f, 1f, 0.9f, true,
                "Acerto de arrancada com barra anti-empinada: usa toda a transferência de peso sem virar de costas.");

            p = Part("pneu_rua", "Pneu de Rua", PartSlot.Pneus, 0, 0, 0.004f,
                "O pneu que veio no carro. Dura muito e segura pouco: com potência, só faz fumaça.");
            p.tireType = TireType.Rua;
            p.usesCarStockCompound = true;
            Tire(p, 0.9f, 0.25f, 0.28f, 0f, 26f, 0.15f, 0.45f, 0.06f, 0.15f, 0.30f, 0.013f, 0.90f);
            parts.Add(p);

            p = Part("pneu_radial", "Radial Semi-Slick Fino", PartSlot.Pneus, 1, 2800, 0.015f,
                "Radial de arrancada na medida original. Bem melhor que o de rua, mas estreito para muita potência.");
            p.tireType = TireType.RadialSemiSlick;
            Tire(p, 1.50f, 0.60f, 0.22f, 0.2f, 16f, 0.35f, 0.65f, 0.15f, 0.12f, 0.25f, 0.016f, 0.85f);
            parts.Add(p);

            p = Part("pneu_radial_largo", "Radial Semi-Slick Largo", PartSlot.Pneus, 2, 4600, 0.015f,
                "O radial mais largo que cabe na caixa de roda.");
            p.tireType = TireType.RadialSemiSlick;
            Tire(p, 1.50f, 0.60f, 0.22f, 0.8f, 16f, 0.35f, 0.65f, 0.15f, 0.12f, 0.25f, 0.016f, 0.85f);
            parts.Add(p);

            p = Part("pneu_drag_radial", "Drag Radial", PartSlot.Pneus, 3, 6400, 0.022f,
                "Radial de competição com composto mole: o melhor permitido nas categorias Radial. Gasta rápido e pede burnout.");
            p.tireType = TireType.RadialSemiSlick;
            Tire(p, 1.70f, 0.75f, 0.20f, 0.8f, 14f, 0.40f, 0.70f, 0.18f, 0.12f, 0.22f, 0.018f, 0.80f);
            parts.Add(p);

            p = Part("pneu_slick_estreito", "Slick Estreito", PartSlot.Pneus, 4, 6200, 0.035f,
                "Slick na largura do radial: gruda mais que qualquer radial, mas é proibido nas categorias Radial.");
            p.tireType = TireType.Slick;
            Tire(p, 2.10f, 1.00f, 0.17f, 0.6f, 10f, 0.52f, 0.80f, 0.28f, 0.10f, 0.21f, 0.020f, 0.62f);
            parts.Add(p);

            p = Part("pneu_slick", "Slick de Arrancada", PartSlot.Pneus, 5, 7800, 0.040f,
                "Borracha pura: gruda no VHT como chiclete, mas precisa de burnout caprichado e gasta rápido. Em pista sem tratamento perde boa parte da vantagem.");
            p.tireType = TireType.Slick;
            Tire(p, 2.30f, 1.00f, 0.16f, 1f, 9f, 0.55f, 0.82f, 0.30f, 0.10f, 0.20f, 0.022f, 0.60f);
            parts.Add(p);

            // Não existe "paraquedas original": o lugar começa vazio.
            p = Part("paraquedas_arrancada", "Paraquedas de Arrancada", PartSlot.Paraquedas, 1, 3500, 0.010f,
                "Abre sozinho logo depois da linha de chegada. Obrigatório para quem passa rápido demais para parar só no freio.");
            parts.Add(p);

            return parts;
        }

        /// <summary>
        /// Peças antigas (antes da divisão por componente) e as peças novas que as substituem.
        /// Usado ao ler saves e carros online antigos. Só entram aqui IDs que não existem mais.
        /// </summary>
        public static readonly Dictionary<string, string[]> LegacyParts = new Dictionary<string, string[]>
        {
            { "miolo_original", new[] { "pistoes_originais", "bielas_originais", "virabrequim_original", "bloco_original", "junta_original" } },
            { "miolo_forjado", new[] { "pistoes_forjados", "bielas_forjadas_i", "junta_mls" } },
            { "miolo_forjado_pro", new[] { "pistoes_forjados_competicao", "bielas_forjadas_h", "virabrequim_forjado",
                "bloco_encamisado", "junta_mls_prisioneiros" } },
            { "cabecote_comando_bravo", new[] { "cabecote_original", "comando_272", "molas_reforcadas" } },
            { "cabecote_trabalhado", new[] { "cabecote_valvulas_maiores", "comando_284", "molas_duplas" } },
            { "cabecote_competicao", new[] { "cabecote_cnc", "comando_296", "molas_titanio" } },
            { "injecao_original", new[] { "modulo_original", "bicos_originais", "bomba_original" } },
            { "injecao_programavel", new[] { "modulo_ft300", "bicos_80", "bomba_alta" } },
            { "injecao_programavel_pro", new[] { "modulo_ft600", "bicos_duplos_200", "bomba_mecanica" } },
            { "cambio_engate_rapido", new[] { "cambio_powershift", "diferencial_reforcado" } }
        };

        private static void Strength(PartData p, float torque, float boost, float revBonus)
        {
            p.torqueCapacityMult = torque;
            p.boostToleranceMult = boost;
            p.revLimitBonusRpm = revBonus;
        }

        private static void Flow(PartData p, float airflow, float bandShiftRpm, float lowEndLoss)
        {
            p.airflowMult = airflow;
            p.powerbandShiftRpm = bandShiftRpm;
            p.lowEndTorqueLoss = lowEndLoss;
        }

        private static void Injectors(List<PartData> parts, string id, string name, int tier, int price,
            float lbPerHour, int perCylinder)
        {
            float fourCylCv = lbPerHour * perCylinder * 4f * PartData.CvPerInjectorLbPerHour;
            string desc = perCylinder > 2
                ? perCylinder + " bicos de " + lbPerHour.ToString("0") + " lb por cilindro com bomba mecânica: vazão para nitrometano (~" +
                  Mathf.RoundToInt(fourCylCv / 10f) * 10 + " cv na gasolina num quatro cilindros)."
                : perCylinder > 1
                ? "Dois bicos de " + lbPerHour.ToString("0") + " lb por cilindro: vazão para metanol e nitro (~" +
                  Mathf.RoundToInt(fourCylCv / 10f) * 10 + " cv na gasolina num quatro cilindros)."
                : "Bicos de " + lbPerHour.ToString("0") + " lb/h: ~" + Mathf.RoundToInt(fourCylCv / 10f) * 10 +
                  " cv na gasolina num quatro cilindros (o dobro num V8). Metanol pede quase o dobro de vazão.";
            PartData p = Part(id, name, PartSlot.Bicos, tier, price, 0.002f, desc);
            p.injectorLbPerHour = lbPerHour;
            p.injectorsPerCylinder = perCylinder;
            parts.Add(p);
        }

        private static void Turbo(List<PartData> parts, string id, string name, int tier, int price, float wear,
            float maxBoostBar, float flowCv, float fullSpoolFlow, float spoolTimeSec, string description)
        {
            PartData p = Part(id, name, PartSlot.Turbina, tier, price, wear, description);
            p.turboMaxBoostBar = maxBoostBar;
            p.turboFlowCapacityCv = flowCv;
            p.turboFullSpoolFlow = fullSpoolFlow;
            p.turboSpoolTimeSec = spoolTimeSec;
            parts.Add(p);
        }

        private static void Wastegate(List<PartData> parts, string id, string name, int tier, int price,
            float extraBoostBar, float spoolTimeMult, string description)
        {
            PartData p = Part(id, name, PartSlot.Wastegate, tier, price, 0.002f, description);
            p.wastegateExtraBoostBar = extraBoostBar;
            p.spoolTimeMult = spoolTimeMult;
            parts.Add(p);
        }

        private static void Intercooler(List<PartData> parts, string id, string name, int tier, int price,
            float efficiency, string description)
        {
            PartData p = Part(id, name, PartSlot.Intercooler, tier, price, 0.001f, description);
            p.intercoolerEfficiency = efficiency;
            parts.Add(p);
        }

        private static void Gearbox(PartData p, float capacity, float shiftTimeSec, bool powerShift)
        {
            p.gearboxCapacityMult = capacity;
            p.shiftTimeSec = shiftTimeSec;
            p.allowsCustomRatios = true;
            p.powerShift = powerShift;
        }

        private static void Suspension(List<PartData> parts, string id, string name, int tier, int price, float wear,
            float weightTransferControl, float bumpCompliance, bool wheelieBar, string description)
        {
            PartData p = Part(id, name, PartSlot.Suspensao, tier, price, wear, description);
            p.weightTransferControl = weightTransferControl;
            p.bumpCompliance = bumpCompliance;
            p.hasWheelieBar = wheelieBar;
            parts.Add(p);
        }

        private static void Tire(PartData p, float baseMu, float prepSensitivity, float spinLoss, float widthFraction,
            float pressurePsi, float tempMin, float tempMax, float coldPenalty, float hotPenalty, float heatRate,
            float rollingResistance, float brakingMu)
        {
            p.baseMu = baseMu;
            p.prepSensitivity = prepSensitivity;
            p.spinLoss = spinLoss;
            p.widthFraction = widthFraction;
            p.optimalPressurePsi = pressurePsi;
            p.optimalTempMin = tempMin;
            p.optimalTempMax = tempMax;
            p.coldGripPenalty = coldPenalty;
            p.hotGripPenalty = hotPenalty;
            p.burnoutHeatRate = heatRate;
            p.rollingResistance = rollingResistance;
            p.brakingMu = brakingMu;
        }

        private static PartData Part(string id, string displayName, PartSlot slot, int tier, int price,
            float baseWearPerRun, string description)
        {
            var part = ScriptableObject.CreateInstance<PartData>();
            part.name = "Part_" + id;
            part.id = id;
            part.displayName = displayName;
            part.slot = slot;
            part.tier = tier;
            part.basePriceBRL = price;
            part.baseWearPerRun = baseWearPerRun;
            part.description = description;
            return part;
        }

        // =====================================================================
        //  PISTAS
        // =====================================================================

        public static List<TrackData> CreateTracks()
        {
            var tracks = new List<TrackData>();

            tracks.Add(Track("velopark", "Velopark", "Nova Santa Rita - RS",
                "A casa da arrancada brasileira. Pista colada de ponta a ponta e ar denso do nível do mar: aqui saem os recordes.",
                TrackPrepLevel.VHT, 1.00f, 0.04f, 30f, 24f, true, true, 700f, 600f, false, 400, 2000, 2));

            tracks.Add(Track("curitiba_aic", "Autódromo de Curitiba (AIC)", "Pinhais - PR",
                "Pista muito bem tratada, mas a 900 m de altitude: os aspirados sentem a falta de ar.",
                TrackPrepLevel.Alto, 0.96f, 0.08f, 900f, 19f, true, true, 650f, 550f, false, 350, 1700, 2));

            tracks.Add(Track("interlagos", "Interlagos", "São Paulo - SP",
                "A reta mais famosa do país vira pista de arrancada. Tratamento bom, asfalto de autódromo.",
                TrackPrepLevel.Alto, 0.90f, 0.12f, 760f, 22f, true, true, 700f, 600f, false, 300, 1500, 2));

            tracks.Add(Track("ecpa_piracicaba", "ECPA Piracicaba", "Piracicaba - SP",
                "Pista do interior com cola só na largada. Calor forte e aderência média.",
                TrackPrepLevel.Medio, 0.84f, 0.15f, 540f, 28f, true, true, 500f, 420f, false, 200, 1000, 1));

            tracks.Add(Track("londrina", "Autódromo de Londrina", "Londrina - PR",
                "Reta de autódromo com pouco tratamento: quem não acerta calibragem e largada fica patinando.",
                TrackPrepLevel.Medio, 0.82f, 0.16f, 580f, 27f, true, true, 520f, 450f, false, 200, 1000, 1));

            tracks.Add(Track("reta_011", "Reta 011", "Zona Leste - SP",
                "Racha clandestino de madrugada. Asfalto sujo e ondulado, sem cola, sem categoria e sem área de escape decente. Vale o acordo da puxada.",
                TrackPrepLevel.NoPrep, 0.62f, 0.45f, 760f, 18f, true, false, 320f, 0f, true, 0, 1200, 1));

            tracks.Add(Track("aeroporto_abandonado", "Aeroporto Abandonado", "Interior - GO",
                "Pista de pouso esquecida: concreto sem tratamento, mas comprida. No Prep de 201 e 402 m, categoria livre.",
                TrackPrepLevel.NoPrep, 0.66f, 0.35f, 800f, 30f, true, true, 1200f, 1000f, true, 0, 1800, 2));
            // A única pista comprida o bastante para a meia milha (evento especial).
            tracks[tracks.Count - 1].supports804 = true;
            tracks[tracks.Count - 1].shutdownLength804M = 900f;

            return tracks;
        }

        private static TrackData Track(string id, string displayName, string location, string description,
            TrackPrepLevel prepLevel, float grip, float bumpiness, float altitudeM, float ambientTempC,
            bool supports201, bool supports402, float shutdown201M, float shutdown402M, bool noPrep,
            int entryFee, int basePrize, int tier)
        {
            var track = ScriptableObject.CreateInstance<TrackData>();
            track.name = "Track_" + id;
            track.id = id;
            track.displayName = displayName;
            track.location = location;
            track.description = description;
            track.prepLevel = prepLevel;
            track.gripCoefficient = grip;
            track.bumpiness = bumpiness;
            track.altitudeM = altitudeM;
            track.ambientTempC = ambientTempC;
            track.supports201 = supports201;
            track.supports402 = supports402;
            track.shutdownLength201M = shutdown201M;
            track.shutdownLength402M = shutdown402M;
            track.isNoPrep = noPrep;
            track.enforcesCategories = !noPrep;
            track.redLightDisqualifies = !noPrep;
            track.parachuteRequiredSpeedKmh = 240f;
            track.entryFeeBRL = entryFee;
            track.basePrizeBRL = basePrize;
            track.careerTier = tier;
            return track;
        }
    }
}
