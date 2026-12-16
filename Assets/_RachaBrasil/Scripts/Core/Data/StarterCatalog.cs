using System.Collections.Generic;
using RachaBrasil.Physics;
using UnityEngine;

namespace RachaBrasil.Data
{
    /// <summary>
    /// Catálogo inicial do jogo definido em código: 17 carros (anos 50 aos atuais, nomes paródia),
    /// 24 peças, 7 pistas. Serve a três propósitos:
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
            Look(cars, "civiczao_vti", CarBodyStyle.Hatch, 0.10f, 0.45f, 0.30f);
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
            "civiczao_vti"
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
            return new EngineSpec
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

            // ---------------------------------------------------------- MIOLO
            PartData p = Part("miolo_original", "Miolo Original", PartSlot.Miolo, 0, 0, 0.010f,
                "Pistões e bielas de fábrica. Aguentam o motor original e um pouco mais — só um pouco.");
            parts.Add(p);

            p = Part("miolo_forjado", "Pistões e Bielas Forjados", PartSlot.Miolo, 1, 9000, 0.006f,
                "Miolo forjado: aguenta 1,8× o torque e bem mais pressão. Obrigatório para turbo de verdade, mas gasto também cansa.");
            p.torqueCapacityMult = 1.8f;
            p.boostToleranceMult = 2.4f;
            p.revLimitBonusRpm = 600f;
            parts.Add(p);

            p = Part("miolo_forjado_pro", "Miolo Forjado Pro", PartSlot.Miolo, 2, 28000, 0.005f,
                "Bielas em H, pistões de competição e bloco cintado. Para metanol, nitro e pressão absurda.");
            p.torqueCapacityMult = 4.0f;
            p.boostToleranceMult = 4.0f;
            p.revLimitBonusRpm = 1200f;
            parts.Add(p);

            // ------------------------------------------------------- CABEÇOTE
            p = Part("cabecote_original", "Cabeçote Original", PartSlot.Cabecote, 0, 0, 0.006f,
                "Cabeçote e comando de fábrica: torque em baixa, sem fôlego em alta.");
            parts.Add(p);

            p = Part("cabecote_comando_bravo", "Comando Bravo + Molas", PartSlot.Cabecote, 1, 3500, 0.007f,
                "Comando de maior duração e molas reforçadas: +10% de fluxo e 500 rpm a mais, perde um pouco em baixa.");
            p.airflowMult = 1.10f;
            p.powerbandShiftRpm = 500f;
            p.lowEndTorqueLoss = 0.05f;
            p.revLimitBonusRpm = 500f;
            parts.Add(p);

            p = Part("cabecote_trabalhado", "Cabeçote Trabalhado + Comando de Pista", PartSlot.Cabecote, 2, 9500, 0.008f,
                "Dutos trabalhados, válvulas maiores e comando de pista: +22% de fluxo, potência lá em cima.");
            p.airflowMult = 1.22f;
            p.powerbandShiftRpm = 1000f;
            p.lowEndTorqueLoss = 0.12f;
            p.revLimitBonusRpm = 1000f;
            parts.Add(p);

            p = Part("cabecote_competicao", "Cabeçote de Competição", PartSlot.Cabecote, 3, 24000, 0.010f,
                "Fluxo usinado em CNC e comando de competição: +34% de fluxo. Marcha lenta? Que marcha lenta?");
            p.airflowMult = 1.34f;
            p.powerbandShiftRpm = 1500f;
            p.lowEndTorqueLoss = 0.20f;
            p.revLimitBonusRpm = 1500f;
            parts.Add(p);

            // -------------------------------------------------------- TURBINA
            p = Part("turbina_original", "Turbina Original de Fábrica", PartSlot.Turbina, 0, 0, 0.005f,
                "A turbina que veio no carro: casada com o motor, enche cedo e tem pouca folga de vazão.");
            p.isFactoryMatchedTurbo = true;
            parts.Add(p);

            p = Part("turbina_pequena", "Turbina Pequena .42", PartSlot.Turbina, 1, 3800, 0.008f,
                "Enche cedo até em motor 1.0, mas falta vazão acima de ~300 cv. Ideal para rua e 201 m.");
            p.turboMaxBoostBar = 1.6f;
            p.turboFlowCapacityCv = 300f;
            p.turboFullSpoolFlow = 5000f;
            p.turboSpoolTimeSec = 0.25f;
            parts.Add(p);

            p = Part("turbina_media", "Turbina Média .50", PartSlot.Turbina, 2, 7500, 0.009f,
                "O equilíbrio para motores de 1.6 a 2.0: enche por volta de 4000 rpm e sopra até ~560 cv.");
            p.turboMaxBoostBar = 2.4f;
            p.turboFlowCapacityCv = 560f;
            p.turboFullSpoolFlow = 8000f;
            p.turboSpoolTimeSec = 0.45f;
            parts.Add(p);

            p = Part("turbina_grande_roletada", "Turbina Grande .70 Roletada", PartSlot.Turbina, 3, 19000, 0.010f,
                "Vazão para mais de 1100 cv, eixo roletado. Precisa de cilindrada ou muito giro: em motor pequeno não enche nunca.");
            p.turboMaxBoostBar = 3.6f;
            p.turboFlowCapacityCv = 1150f;
            p.turboFullSpoolFlow = 11500f;
            p.turboSpoolTimeSec = 0.60f;
            parts.Add(p);

            // -------------------------------------------------------- INJEÇÃO
            p = Part("injecao_original", "Alimentação Original", PartSlot.Injecao, 0, 0, 0.001f,
                "Carburador ou injeção de fábrica: sem mapa, sem two-step, vazão só para a potência original.");
            parts.Add(p);

            p = Part("injecao_programavel", "FuelTéqui FT-300 + Bicos 80 lb", PartSlot.Injecao, 1, 6500, 0.002f,
                "Injeção programável: mapas de injeção e ignição, 2-step, controle de pressão e shift light. Bicos para ~520 cv na gasolina.");
            p.isProgrammable = true;
            p.ecuTier = 1;
            p.hasTwoStep = true;
            p.hasBoostControl = true;
            p.maxFuelFlowCv = 520f;
            parts.Add(p);

            p = Part("injecao_programavel_pro", "FuelTéqui FT-600 + Bicos de Alta Vazão", PartSlot.Injecao, 2, 16000, 0.002f,
                "Topo de linha com bicos de 225 lb: vazão de sobra para metanol e nitrometano. Soma compensações por tempo depois da largada e pressão por marcha.");
            p.isProgrammable = true;
            p.ecuTier = 2;
            p.hasTwoStep = true;
            p.hasBoostControl = true;
            p.maxFuelFlowCv = 2600f;
            parts.Add(p);

            // --------------------------------------------------------- CÂMBIO
            p = Part("cambio_original", "Câmbio Original", PartSlot.Cambio, 0, 0, 0.006f,
                "Engrenagens de fábrica com relações fixas. Aguenta turbo leve (até ~0,8 bar); com mais pressão ou tranco de slick, quebra.");
            // 1,3× a capacidade de projeto do carro: folga de fábrica que segura uma turbina pequena com pouca pressão.
            p.gearboxCapacityMult = 1.3f;
            parts.Add(p);

            p = Part("cambio_forjado", "Câmbio com Engrenagens Forjadas", PartSlot.Cambio, 1, 8000, 0.005f,
                "Aguenta o dobro do original e libera a escolha das relações e do diferencial.");
            p.gearboxCapacityMult = 2.6f;
            p.shiftTimeSec = 0.32f;
            p.allowsCustomRatios = true;
            parts.Add(p);

            p = Part("cambio_engate_rapido", "Câmbio de Engate Rápido", PartSlot.Cambio, 2, 26000, 0.005f,
                "Dentes retos e engate rápido: troca em menos de um décimo sem tirar o pé, turbina sempre cheia.");
            p.gearboxCapacityMult = 4.5f;
            p.shiftTimeSec = 0.09f;
            p.allowsCustomRatios = true;
            p.powerShift = true;
            parts.Add(p);

            // ------------------------------------------------------ EMBREAGEM
            p = Part("embreagem_original", "Embreagem Original", PartSlot.Embreagem, 0, 0, 0.004f,
                "Disco orgânico e platô de fábrica: pega macio e vai apertando conforme o pedal sobe. Segura pouco acima do " +
                "motor de fábrica: com turbo ela patina nas marchas, esquenta e vitrifica.");
            p.clutchCapacityX = 1.5f;
            p.clutchHeatHalfKj = 200f;
            parts.Add(p);

            p = Part("embreagem_ceramica", "Embreagem de Cerâmica + Platô Reforçado", PartSlot.Embreagem, 1, 2800, 0.005f,
                "Disco de pastilhas de cerâmica: gruda de uma vez e casa rápido. Mais força na saída e mais tranco no câmbio; " +
                "com pouco pneu faz patinar e, com pouca força, derruba o giro. Segura um turbo de rua; não tem regulagem.");
            p.clutchGrab = 1.25f;
            p.clutchClampPerSec = 3f;
            p.clutchShockMult = 1.5f;
            p.clutchCapacityX = 2.6f;
            p.clutchHeatHalfKj = 500f;
            parts.Add(p);

            p = Part("embreagem_multidisco", "Embreagem Multidisco Deslizante de Arrancada", PartSlot.Embreagem, 2, 9500, 0.005f,
                "Vários discos e contrapesos: a pressão base das molas decide quanto ela patina na saída e os contrapesos " +
                "apertam conforme o giro sobe, até travar. Segura bólido, mas só rende acertada para a pista (Acerto): " +
                "base demais derruba o motor, de menos ela patina e queima.");
            p.clutchSlipper = true;
            p.clutchCapacityX = 2.5f;
            p.clutchCounterweightX = 6f;
            p.clutchHeatHalfKj = 300f;
            parts.Add(p);

            // ------------------------------------------------------ SUSPENSÃO
            p = Part("suspensao_original", "Suspensão Original", PartSlot.Suspensao, 0, 0, 0.002f,
                "Macia e alta: o carro levanta a frente, perde tração e sofre em piso irregular.");
            p.weightTransferControl = 0f;
            p.bumpCompliance = 0.5f;
            parts.Add(p);

            p = Part("suspensao_rosca", "Suspensão de Rosca", PartSlot.Suspensao, 1, 4200, 0.003f,
                "Altura e carga reguláveis: controla a transferência de peso e copia melhor o chão.");
            p.weightTransferControl = 0.55f;
            p.bumpCompliance = 0.8f;
            parts.Add(p);

            p = Part("suspensao_drag", "Suspensão Drag + Wheelie Bar", PartSlot.Suspensao, 2, 12500, 0.004f,
                "Acerto de arrancada com barra anti-empinada: usa toda a transferência de peso sem virar de costas.");
            p.weightTransferControl = 1f;
            p.bumpCompliance = 0.9f;
            p.hasWheelieBar = true;
            parts.Add(p);

            // ---------------------------------------------------------- PNEUS
            p = Part("pneu_rua", "Pneu de Rua", PartSlot.Pneus, 0, 0, 0.004f,
                "O pneu que veio no carro. Dura muito e segura pouco: com potência, só faz fumaça.");
            p.tireType = TireType.Rua;
            p.usesCarStockCompound = true;
            p.prepSensitivity = 0.25f;
            p.spinLoss = 0.28f;
            p.widthFraction = 0f;
            p.optimalPressurePsi = 26f;
            p.optimalTempMin = 0.15f;
            p.optimalTempMax = 0.45f;
            p.coldGripPenalty = 0.06f;
            p.hotGripPenalty = 0.15f;
            p.burnoutHeatRate = 0.30f;
            p.rollingResistance = 0.013f;
            p.brakingMu = 0.90f;
            parts.Add(p);

            p = Part("pneu_radial", "Radial Semi-Slick Fino", PartSlot.Pneus, 1, 2800, 0.015f,
                "Radial de arrancada na medida original. Bem melhor que o de rua, mas estreito para muita potência.");
            p.tireType = TireType.RadialSemiSlick;
            p.baseMu = 1.50f;
            p.prepSensitivity = 0.60f;
            p.spinLoss = 0.22f;
            p.widthFraction = 0.2f;
            p.optimalPressurePsi = 16f;
            p.optimalTempMin = 0.35f;
            p.optimalTempMax = 0.65f;
            p.coldGripPenalty = 0.15f;
            p.hotGripPenalty = 0.12f;
            p.burnoutHeatRate = 0.25f;
            p.rollingResistance = 0.016f;
            p.brakingMu = 0.85f;
            parts.Add(p);

            p = Part("pneu_radial_largo", "Radial Semi-Slick Largo", PartSlot.Pneus, 2, 4600, 0.015f,
                "O radial mais largo que cabe na caixa de roda. O máximo permitido nas categorias Radial.");
            p.tireType = TireType.RadialSemiSlick;
            p.baseMu = 1.50f;
            p.prepSensitivity = 0.60f;
            p.spinLoss = 0.22f;
            p.widthFraction = 0.8f;
            p.optimalPressurePsi = 16f;
            p.optimalTempMin = 0.35f;
            p.optimalTempMax = 0.65f;
            p.coldGripPenalty = 0.15f;
            p.hotGripPenalty = 0.12f;
            p.burnoutHeatRate = 0.25f;
            p.rollingResistance = 0.016f;
            p.brakingMu = 0.85f;
            parts.Add(p);

            p = Part("pneu_slick", "Slick de Arrancada", PartSlot.Pneus, 3, 7800, 0.040f,
                "Borracha pura: gruda no VHT como chiclete, mas precisa de burnout caprichado e gasta rápido. Em pista sem tratamento perde boa parte da vantagem.");
            p.tireType = TireType.Slick;
            p.baseMu = 2.30f;
            p.prepSensitivity = 1.00f;
            p.spinLoss = 0.16f;
            p.widthFraction = 1f;
            p.optimalPressurePsi = 9f;
            p.optimalTempMin = 0.55f;
            p.optimalTempMax = 0.82f;
            p.coldGripPenalty = 0.30f;
            p.hotGripPenalty = 0.10f;
            p.burnoutHeatRate = 0.20f;
            p.rollingResistance = 0.022f;
            p.brakingMu = 0.60f;
            parts.Add(p);

            // ------------------------------------------------------ PARAQUEDAS
            // Não existe "paraquedas original": o lugar começa vazio.
            p = Part("paraquedas_arrancada", "Paraquedas de Arrancada", PartSlot.Paraquedas, 1, 3500, 0.010f,
                "Abre sozinho logo depois da linha de chegada. Obrigatório para quem passa rápido demais para parar só no freio.");
            parts.Add(p);

            return parts;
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
