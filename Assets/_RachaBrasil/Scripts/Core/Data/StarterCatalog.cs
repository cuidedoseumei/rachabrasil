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
                Chassis(DrivetrainType.RWD, 1560f, 0.56f, 2.82f, 0.53f, 0.46f, 2.05f, 0.643f, 205f, 285f, 0.90f)));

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

            // ------------------------------------------------- Preparação dos anos 80 e 90 (pedido de 2026-12-18)
            // Dados de fábrica pesquisados (Quatro Rodas, fichas técnicas); ficam bloqueados até ter
            // som de motor próprio (CarsWithEngineSound). Carro flex: números no álcool.
            cars.Add(Car("brasilinha_1600", "Brasilinha 1600", 1978, CarEra.Classicos50a70, 7500, 1, 1.0f,
                "A perua do Fusqueta com dupla carburação. Motor a ar lá atrás e espaço para a família toda.",
                Engine("Boxer 1600 dupla carburação", 1584, 4, 60f, 4600f, 11.7f, 3000f, 5000f, 17f, 0.6f, 1f),
                Gearbox(4.125f, 0.50f, 16f, 3.80f, 2.06f, 1.32f, 0.89f),
                Chassis(DrivetrainType.RWD, 890f, 0.40f, 2.40f, 0.52f, 0.45f, 1.95f, 0.620f, 165f, 225f, 0.90f)));

            cars.Add(Car("cento_quarentinha_rallye", "Cento e Quarentinha Rallye", 1980, CarEra.Anos80e90, 9000, 1, 1.0f,
                "O pequeno polegar: 1.3 com carburador de corpo duplo num carro de 800 kg.",
                Engine("Fiasa 1.3 Weber", 1297, 4, 72f, 5800f, 10.8f, 4000f, 6200f, 18f, 0.6f, 1f),
                Gearbox(4.07f, 0.45f, 14f, 4.09f, 2.24f, 1.45f, 0.96f),
                Chassis(DrivetrainType.FWD, 800f, 0.62f, 2.225f, 0.50f, 0.42f, 1.75f, 0.562f, 145f, 205f, 0.92f)));

            cars.Add(Car("chevettinho_sr", "Chevettinho S/R", 1981, CarEra.Anos80e90, 11000, 1, 1.0f,
                "O hatch esportivo de faixas: 1.6 de corpo duplo e tração traseira leve.",
                Engine("1.6 S/R", 1599, 4, 72f, 5800f, 11.6f, 3600f, 6200f, 20f, 0.6f, 1f),
                Gearbox(3.90f, 0.48f, 18f, 3.746f, 2.157f, 1.378f, 1.00f),
                Chassis(DrivetrainType.RWD, 898f, 0.53f, 2.395f, 0.50f, 0.42f, 1.80f, 0.575f, 175f, 235f, 0.92f)));

            cars.Add(Car("audizao_rs_dois", "Audizão RS-Dois", 1994, CarEra.Anos80e90, 420000, 5, 3.0f,
                "A perua com dedo do Porschão: cinco cilindros turbo e tração integral. Mais rápida que muito esportivo.",
                FactoryTurboEngine("Cinco-em-linha 2.2 20V Turbo", 2226, 5, 315f, 6500f, 41.8f, 3000f, 7000f,
                    1.40f, 3000f, false, 60f, 1.6f, -4f),
                Gearbox(4.111f, 0.35f, 55f, 3.50f, 1.889f, 1.32f, 1.034f, 0.857f, 0.711f),
                Chassis(DrivetrainType.AWD, 1595f, 0.57f, 2.597f, 0.52f, 0.34f, 2.00f, 0.628f, 245f, 275f, 1.10f)));

            cars.Add(Car("temprao_turbo", "Temprão Turbo", 1994, CarEra.Anos80e90, 30000, 3, 1.3f,
                "O primeiro turbo de fábrica nacional em sedã: 165 cv e a turbina que enche lá em cima.",
                FactoryTurboEngine("Fiasa 2.0 Turbo", 1995, 4, 165f, 5250f, 26.5f, 3000f, 6000f,
                    0.80f, 3000f, false, 40f, 1.3f, -3f),
                Gearbox(3.18f, 0.45f, 32f, 3.75f, 2.28f, 1.52f, 1.16f, 0.92f),
                Chassis(DrivetrainType.FWD, 1275f, 0.63f, 2.543f, 0.52f, 0.32f, 2.10f, 0.590f, 195f, 245f, 1.00f)));

            cars.Add(Car("calibrao_16v", "Calibrão 16V", 1994, CarEra.Anos80e90, 40000, 3, 1.3f,
                "Cupê importado mais aerodinâmico do seu tempo, com o 2.0 16V que gira alto.",
                Engine("Família Dois 2.0 16V", 1998, 4, 150f, 6000f, 20.0f, 4800f, 6800f, 34f, 1.0f, 1f),
                Gearbox(3.55f, 0.45f, 28f, 3.55f, 2.16f, 1.48f, 1.13f, 0.89f),
                Chassis(DrivetrainType.FWD, 1220f, 0.62f, 2.60f, 0.48f, 0.29f, 1.95f, 0.607f, 205f, 245f, 1.00f)));

            cars.Add(Car("astrao_gsi", "Astrão GSi", 1995, CarEra.Anos80e90, 30000, 2, 1.2f,
                "O belga de 150 cv: hatch importado com o mesmo 16V do Calibrão.",
                Engine("Família Dois 2.0 16V", 1998, 4, 150f, 6000f, 20.0f, 4800f, 6800f, 34f, 1.0f, 1f),
                Gearbox(3.55f, 0.45f, 28f, 3.545f, 2.158f, 1.478f, 1.129f, 0.886f),
                Chassis(DrivetrainType.FWD, 1100f, 0.62f, 2.517f, 0.50f, 0.32f, 1.95f, 0.596f, 195f, 235f, 1.00f)));

            cars.Add(Car("corsinha_gsi", "Corsinha GSi", 1995, CarEra.Anos80e90, 15000, 2, 1.0f,
                "O Corsinha bravo: 1.6 16V de 108 cv, câmbio curto e menos de uma tonelada.",
                Engine("Família Um 1.6 16V", 1598, 4, 108f, 6200f, 14.8f, 4000f, 6800f, 26f, 0.9f, 1f),
                Gearbox(3.74f, 0.45f, 20f, 3.73f, 2.13f, 1.41f, 1.12f, 0.89f),
                Chassis(DrivetrainType.FWD, 999f, 0.62f, 2.443f, 0.50f, 0.35f, 1.85f, 0.578f, 185f, 225f, 0.98f)));

            cars.Add(Car("omegao_cd", "Omegão CD 4.1", 1995, CarEra.Anos80e90, 35000, 3, 1.3f,
                "O sedã de luxo com o seis-em-linha do Opalão, agora com injeção e tração traseira.",
                Engine("Seis-em-linha 4.1 Injeção", 4093, 6, 168f, 4500f, 29.1f, 3500f, 5500f, 58f, 0.8f, 0f),
                Gearbox(3.15f, 0.45f, 42f, 3.81f, 2.11f, 1.33f, 1.00f, 0.81f),
                Chassis(DrivetrainType.RWD, 1449f, 0.52f, 2.73f, 0.52f, 0.30f, 2.10f, 0.627f, 205f, 285f, 0.98f)));

            cars.Add(Car("golzera_bola_gti", "Golzera Bola GTI 16V", 1996, CarEra.Anos80e90, 32000, 2, 1.1f,
                "A bolinha com o 2.0 16V alemão de 145 cv. O primeiro nacional de pneu 50.",
                Engine("Dois-litros 16V", 1984, 4, 145f, 6250f, 18.4f, 4800f, 6800f, 34f, 1.0f, 1f),
                Gearbox(3.89f, 0.45f, 26f, 3.50f, 2.12f, 1.43f, 1.03f, 0.84f),
                Chassis(DrivetrainType.FWD, 1060f, 0.62f, 2.47f, 0.50f, 0.34f, 1.90f, 0.576f, 195f, 235f, 1.00f)));

            cars.Add(Car("golfao_gti", "Golfão GTI", 2003, CarEra.Anos2000Atuais, 45000, 3, 1.4f,
                "1.8 20V turbo de 180 cv. Torque cheio desde baixo e a turbina que aceita muito mais.",
                FactoryTurboEngine("1.8 20V Turbo", 1781, 4, 180f, 5500f, 23.5f, 3500f, 6800f,
                    0.90f, 2000f, false, 36f, 1.3f, -3f),
                Gearbox(3.68f, 0.40f, 30f, 3.30f, 1.94f, 1.31f, 1.03f, 0.84f),
                Chassis(DrivetrainType.FWD, 1344f, 0.61f, 2.515f, 0.52f, 0.31f, 2.10f, 0.632f, 205f, 245f, 1.02f)));

            cars.Add(Car("mareao_turbo", "Mareão Turbo", 2005, CarEra.Anos2000Atuais, 28000, 3, 1.3f,
                "Cinco cilindros turbo e 182 cv num sedã de família. O nacional mais rápido do seu tempo.",
                FactoryTurboEngine("Cinco-em-linha 2.0 20V Turbo", 1998, 5, 182f, 6000f, 27f, 2750f, 6500f,
                    1.00f, 2500f, false, 42f, 1.3f, -3f),
                Gearbox(3.176f, 0.45f, 32f, 3.80f, 2.235f, 1.52f, 1.156f, 0.914f),
                Chassis(DrivetrainType.FWD, 1310f, 0.62f, 2.54f, 0.52f, 0.32f, 2.05f, 0.615f, 195f, 245f, 1.00f)));

            cars.Add(Car("civiczao_si", "Civiczão Si", 2007, CarEra.Anos2000Atuais, 60000, 3, 1.5f,
                "Sedã de 192 cv a 7.800 rpm e câmbio de seis marchas. O Vetequi que grita.",
                Engine("Cá-Vinte 2.0 i-VTEC", 1998, 4, 192f, 7800f, 19.2f, 6100f, 8000f, 34f, 0.8f, 2f),
                Gearbox(4.765f, 0.35f, 30f, 3.267f, 2.130f, 1.517f, 1.147f, 0.921f, 0.659f),
                Chassis(DrivetrainType.FWD, 1322f, 0.61f, 2.70f, 0.50f, 0.31f, 2.10f, 0.625f, 215f, 245f, 1.05f)));

            cars.Add(Car("corollao_xei", "Corollão XEi", 2008, CarEra.Anos2000Atuais, 38000, 2, 1.2f,
                "O sedã que nunca quebra: 1.8 16V flex com corrente no comando.",
                Engine("Um-Zê-Zê 1.8 VVT-i Flex", 1794, 4, 136f, 6000f, 17.5f, 4200f, 6400f, 30f, 0.9f, 1f),
                Gearbox(4.312f, 0.45f, 24f, 3.166f, 1.904f, 1.310f, 1.031f, 0.815f),
                Chassis(DrivetrainType.FWD, 1110f, 0.61f, 2.60f, 0.52f, 0.30f, 2.10f, 0.632f, 205f, 235f, 1.00f)));

            cars.Add(Car("focao_glx", "Focão 2.0 16V", 2008, CarEra.Anos2000Atuais, 30000, 2, 1.2f,
                "O hatch médio vindo da Argentina, com o Duratequi 2.0 flex de 148 cv no álcool.",
                Engine("Duratequi 2.0 16V Flex", 1999, 4, 148f, 6250f, 19.5f, 4500f, 6750f, 32f, 0.9f, 1f),
                Gearbox(4.06f, 0.45f, 26f, 3.545f, 2.045f, 1.281f, 0.951f, 0.756f),
                Chassis(DrivetrainType.FWD, 1231f, 0.61f, 2.615f, 0.52f, 0.32f, 2.08f, 0.615f, 195f, 235f, 1.00f)));

            cars.Add(Car("focao_dois", "Focão II 2.0 16V", 2009, CarEra.Anos2000Atuais, 36000, 2, 1.2f,
                "A segunda geração argentina, lançada em setembro de 2008, com o Duratequi 2.0 de 145 cv.",
                Engine("Duratequi 2.0 16V", 1999, 4, 145f, 6000f, 18.9f, 4500f, 6750f, 32f, 0.9f, 1f),
                Gearbox(4.06f, 0.45f, 26f, 3.545f, 2.045f, 1.281f, 0.951f, 0.756f),
                Chassis(DrivetrainType.FWD, 1340f, 0.61f, 2.64f, 0.52f, 0.31f, 2.15f, 0.632f, 205f, 245f, 1.00f)));

            cars.Add(Car("dusterzao_4x4", "Dusterzão 4x4", 2015, CarEra.Anos2000Atuais, 50000, 2, 1.2f,
                "Utilitário 2.0 com tração nas quatro e primeira curtíssima. Sai do lugar como trator.",
                Engine("Efe-Quatro-Erre 2.0 Flex", 1998, 4, 142f, 5500f, 20.9f, 3750f, 6200f, 34f, 1.0f, 1f),
                Gearbox(4.86f, 0.45f, 30f, 4.45f, 2.59f, 1.69f, 1.17f, 0.87f, 0.67f),
                Chassis(DrivetrainType.AWD, 1353f, 0.60f, 2.673f, 0.60f, 0.40f, 2.60f, 0.686f, 215f, 245f, 0.98f)));

            cars.Add(Car("etiozinho", "Etiozinho 1.5", 2016, CarEra.Anos2000Atuais, 35000, 1, 1.0f,
                "Hatch simples e leve com 1.5 de corrente. Ninguém espera nada dele.",
                Engine("Ene-Erre 1.5 Flex", 1496, 4, 96f, 5600f, 13.9f, 4000f, 6200f, 24f, 0.9f, 1f),
                Gearbox(3.94f, 0.45f, 18f, 3.54f, 1.90f, 1.31f, 0.97f, 0.80f),
                Chassis(DrivetrainType.FWD, 965f, 0.62f, 2.46f, 0.53f, 0.33f, 2.10f, 0.603f, 185f, 225f, 0.98f)));

            cars.Add(Car("upzinho_tsi", "Upzinho TSI", 2017, CarEra.Anos2000Atuais, 45000, 2, 1.2f,
                "Três cilindros turbo de injeção direta: 105 cv num carrinho de 950 kg. Remap e vira foguete.",
                FactoryTurboEngine("TSI 1.0 Três Cilindros", 999, 3, 105f, 5000f, 16.8f, 1500f, 6200f,
                    1.00f, 1500f, false, 26f, 1.3f, -3f),
                Gearbox(4.929f, 0.40f, 22f, 3.769f, 2.095f, 1.281f, 0.927f, 0.740f),
                Chassis(DrivetrainType.FWD, 958f, 0.63f, 2.421f, 0.52f, 0.37f, 2.05f, 0.603f, 185f, 225f, 1.00f)));

            cars.Add(Car("virtusao_tsi", "Virtusão TSI", 2023, CarEra.Anos2000Atuais, 85000, 2, 1.3f,
                "Sedã de três cilindros turbo com câmbio manual de cinco marchas. Leve para o tamanho.",
                FactoryTurboEngine("TSI 1.0 Três Cilindros", 999, 3, 116f, 5500f, 16.8f, 1750f, 6200f,
                    1.00f, 1750f, false, 26f, 1.3f, -3f),
                Gearbox(3.933f, 0.40f, 22f, 3.769f, 2.095f, 1.281f, 0.927f, 0.740f),
                Chassis(DrivetrainType.FWD, 1130f, 0.61f, 2.651f, 0.52f, 0.30f, 2.15f, 0.635f, 195f, 225f, 1.00f)));

            // ------------------------------------------------- Escolha inicial dos anos 70, 80 e 90 (pedido de 2026-12-19)
            // Dados de fábrica pesquisados (Quatro Rodas, fichas técnicas, clubes de marca); potência líquida.
            // Ficam bloqueados até ter som de motor próprio (CarsWithEngineSound).
            cars.Add(Car("karmanguinha_tc", "Karmanguinha TC", 1972, CarEra.Classicos50a70, 8500, 1, 1.0f,
                "O fastback nacional de grife: carroceria bonita em cima da mecânica do Fusqueta 1600.",
                Engine("Boxer 1600 dupla carburação", 1584, 4, 54f, 4600f, 10.8f, 3000f, 5000f, 17f, 0.6f, 1f),
                Gearbox(4.125f, 0.50f, 16f, 3.80f, 2.06f, 1.32f, 0.89f),
                Chassis(DrivetrainType.RWD, 920f, 0.40f, 2.40f, 0.46f, 0.39f, 1.75f, 0.660f, 155f, 205f, 0.88f)));

            cars.Add(Car("espezao_dois", "Espezão Dois", 1973, CarEra.Classicos50a70, 13000, 1, 1.0f,
                "O esportivo da casa do Fusqueta: cupê baixo de bico em cunha e o boxer 1.7 de dupla carburação.",
                Engine("Boxer 1700 dupla carburação", 1678, 4, 66f, 4800f, 11.5f, 3000f, 5400f, 18f, 0.6f, 1f),
                Gearbox(3.875f, 0.50f, 17f, 3.80f, 2.06f, 1.32f, 0.89f),
                Chassis(DrivetrainType.RWD, 890f, 0.40f, 2.40f, 0.44f, 0.38f, 1.58f, 0.615f, 185f, 225f, 0.90f)));

            cars.Add(Car("corcelao_gt", "Corcelão GT", 1973, CarEra.Classicos50a70, 9500, 1, 1.0f,
                "O cupê de faixas pretas: 1.4 de corpo duplo e tração dianteira num carro leve.",
                Engine("Cléon 1.4 corpo duplo", 1372, 4, 72f, 5400f, 10.5f, 3600f, 5900f, 17f, 0.6f, 1f),
                Gearbox(4.12f, 0.48f, 15f, 3.61f, 2.27f, 1.48f, 1.03f),
                Chassis(DrivetrainType.FWD, 920f, 0.62f, 2.438f, 0.50f, 0.43f, 1.85f, 0.589f, 185f, 215f, 0.90f)));

            cars.Add(Car("passatao_ts", "Passatão TS", 1976, CarEra.Classicos50a70, 10000, 1, 1.0f,
                "O primeiro da casa do Fusqueta com motor a água na frente: 1.6 de corpo duplo que gira a 6.100 rpm.",
                Engine("Bê-Esse 1.6 corpo duplo", 1588, 4, 80f, 6100f, 12.4f, 3600f, 6500f, 20f, 0.8f, 1f),
                Gearbox(4.11f, 0.45f, 17f, 3.45f, 2.06f, 1.37f, 0.94f),
                Chassis(DrivetrainType.FWD, 902f, 0.60f, 2.47f, 0.50f, 0.39f, 1.80f, 0.575f, 175f, 215f, 0.92f)));

            cars.Add(Car("landauzao_v8", "Landauzão V8", 1976, CarEra.Classicos50a70, 14000, 1, 1.0f,
                "Quase duas toneladas de sedã de luxo com o V8 302 e câmbio automático de três marchas.",
                Engine("V8 302", 4942, 8, 154f, 4400f, 35f, 2400f, 5000f, 62f, 0.8f, 0f),
                Gearbox(3.07f, 0.40f, 50f, 2.46f, 1.46f, 1.00f),
                Chassis(DrivetrainType.RWD, 1838f, 0.55f, 3.02f, 0.55f, 0.47f, 2.40f, 0.682f, 215f, 285f, 0.90f)));

            cars.Add(Car("puminha_gte", "Puminha GTE", 1976, CarEra.Classicos50a70, 12500, 1, 1.0f,
                "Cupê de fibra de 770 kg em cima do chassi da Brasilinha. Leve, baixo e bonito.",
                Engine("Boxer 1600 dupla carburação", 1584, 4, 60f, 4700f, 11.7f, 3000f, 5200f, 17f, 0.6f, 1f),
                Gearbox(4.125f, 0.50f, 16f, 3.80f, 2.06f, 1.32f, 0.89f),
                Chassis(DrivetrainType.RWD, 770f, 0.40f, 2.15f, 0.45f, 0.36f, 1.64f, 0.629f, 195f, 235f, 0.92f)));

            cars.Add(Car("pumao_gtb", "Pumão GTB", 1978, CarEra.Classicos50a70, 45000, 3, 1.3f,
                "O Puminha que cresceu: capô comprido e o seis-em-linha 250-S do Opalão, com carburador de corpo duplo.",
                Engine("Seis-em-linha 250-S", 4093, 6, 153f, 4800f, 30f, 2600f, 5300f, 58f, 0.8f, 0f),
                Gearbox(3.07f, 0.50f, 44f, 3.07f, 2.02f, 1.39f, 1.00f),
                Chassis(DrivetrainType.RWD, 1215f, 0.55f, 2.42f, 0.48f, 0.40f, 1.86f, 0.657f, 215f, 285f, 0.92f)));

            cars.Add(Car("santa_matildona", "Santa Matildona 4.1", 1978, CarEra.Classicos50a70, 50000, 3, 1.3f,
                "O fora de série carioca: cupê de fibra feito à mão com o 250-S. Raro de achar.",
                Engine("Seis-em-linha 250-S", 4093, 6, 153f, 4800f, 30f, 2600f, 5300f, 58f, 0.8f, 0f),
                Gearbox(3.07f, 0.50f, 44f, 3.07f, 2.02f, 1.39f, 1.00f),
                Chassis(DrivetrainType.RWD, 1240f, 0.55f, 2.37f, 0.48f, 0.39f, 1.85f, 0.643f, 205f, 285f, 0.92f)));

            cars.Add(Car("corcelao_dois_gt", "Corcelão II GT", 1980, CarEra.Anos80e90, 10500, 1, 1.0f,
                "O Corcelão de segunda geração com faixas de GT e câmbio de cinco marchas.",
                Engine("Cléon 1.6 corpo duplo", 1555, 4, 71f, 5600f, 11.0f, 3600f, 6000f, 18f, 0.6f, 1f),
                Gearbox(4.125f, 0.45f, 16f, 3.46f, 2.21f, 1.42f, 0.97f, 0.86f),
                Chassis(DrivetrainType.FWD, 950f, 0.62f, 2.438f, 0.50f, 0.42f, 1.84f, 0.589f, 185f, 215f, 0.90f)));

            cars.Add(Car("ogginho_css", "Ogginho CSS", 1984, CarEra.Anos80e90, 9000, 1, 1.0f,
                "O sedãzinho preto de filetes vermelhos: 1.4 a álcool com carburador de corpo duplo em 810 kg.",
                Engine("Fiasa 1.4 Weber", 1415, 4, 66f, 5600f, 10.8f, 3000f, 6300f, 18f, 0.6f, 1f),
                Gearbox(4.07f, 0.45f, 15f, 4.09f, 2.24f, 1.45f, 0.96f, 0.80f),
                Chassis(DrivetrainType.FWD, 810f, 0.62f, 2.225f, 0.50f, 0.42f, 1.71f, 0.561f, 165f, 205f, 0.92f)));

            cars.Add(Car("passatao_gts", "Passatão GTS Pointer", 1984, CarEra.Anos80e90, 12500, 1, 1.0f,
                "O fastback esportivo com o APzão 1.8 a álcool e rodas de liga aro 14.",
                Engine("APzão 1.8 Álcool", 1781, 4, 92f, 5000f, 15.2f, 2600f, 6200f, 34f, 1.2f, 0f),
                Gearbox(4.111f, 0.45f, 20f, 3.455f, 1.789f, 1.133f, 0.829f),
                Chassis(DrivetrainType.FWD, 980f, 0.61f, 2.47f, 0.50f, 0.40f, 1.80f, 0.578f, 185f, 225f, 0.94f)));

            cars.Add(Car("escortao_xr3", "Escortão XR3", 1984, CarEra.Anos80e90, 12000, 1, 1.0f,
                "O hatch esportivo dos anos 80: 1.6 com carburador de corpo duplo e cinco marchas.",
                Engine("CHT 1.6 Weber", 1555, 4, 83f, 5600f, 12.8f, 4000f, 6200f, 18f, 0.7f, 1f),
                Gearbox(4.06f, 0.45f, 16f, 3.15f, 1.91f, 1.27f, 0.95f, 0.75f),
                Chassis(DrivetrainType.FWD, 934f, 0.62f, 2.40f, 0.50f, 0.38f, 1.80f, 0.578f, 185f, 225f, 0.94f)));

            cars.Add(Car("miurao_saga", "Miurão Saga", 1986, CarEra.Anos80e90, 11000, 1, 1.0f,
                "O fora de série gaúcho: cupê 2+2 de fibra com a mecânica do Santanão.",
                Engine("APzão 1.8 Álcool", 1781, 4, 92f, 5000f, 15.2f, 2600f, 6200f, 34f, 1.2f, 0f),
                Gearbox(4.11f, 0.45f, 20f, 3.45f, 1.79f, 1.13f, 0.83f, 0.68f),
                Chassis(DrivetrainType.FWD, 1200f, 0.60f, 2.58f, 0.48f, 0.38f, 1.80f, 0.615f, 185f, 225f, 0.92f)));

            cars.Add(Car("monzao_sr", "Monzão S/R", 1987, CarEra.Anos80e90, 14000, 1, 1.0f,
                "O hatch de pintura em dois tons com o 2.0 a álcool. O mais bravo da família Monzão.",
                Engine("Família Dois 2.0 corpo duplo", 1998, 4, 110f, 5600f, 17.3f, 3000f, 6200f, 32f, 0.9f, 1f),
                Gearbox(3.74f, 0.45f, 26f, 3.42f, 2.16f, 1.48f, 1.12f, 0.89f),
                Chassis(DrivetrainType.FWD, 1055f, 0.62f, 2.574f, 0.50f, 0.38f, 1.89f, 0.590f, 195f, 235f, 0.96f)));

            cars.Add(Car("santanao_2000", "Santanão GLS 2000", 1988, CarEra.Anos80e90, 12000, 1, 1.0f,
                "O sedã executivo com o APzão 2.0 a álcool. Grande, macio e com torque de sobra.",
                Engine("APzão 2.0 corpo duplo", 1984, 4, 112f, 5200f, 17.3f, 3400f, 6000f, 34f, 1.0f, 0f),
                Gearbox(3.89f, 0.45f, 28f, 3.45f, 1.94f, 1.29f, 0.97f, 0.80f),
                Chassis(DrivetrainType.FWD, 1080f, 0.60f, 2.55f, 0.52f, 0.40f, 1.97f, 0.589f, 185f, 225f, 0.92f)));

            cars.Add(Car("opalao_diplomata", "Opalão Diplomata SE 4.1", 1988, CarEra.Anos80e90, 14000, 1, 1.0f,
                "O Opalão de luxo: seis-em-linha 4.1 de torque baixo e tração traseira. Pesado, mas empurra.",
                Engine("Seis-em-linha 4100", 4093, 6, 118f, 4000f, 28f, 2000f, 4800f, 56f, 0.8f, 0f),
                Gearbox(3.077f, 0.50f, 42f, 3.07f, 2.02f, 1.39f, 1.00f),
                Chassis(DrivetrainType.RWD, 1332f, 0.55f, 2.667f, 0.52f, 0.42f, 2.06f, 0.629f, 195f, 275f, 0.92f)));

            cars.Add(Car("paratizona_gls", "Paratizona GLS 1.8", 1988, CarEra.Anos80e90, 11500, 1, 1.0f,
                "A perua do Golzera Quadrado com o APzão 1.8. Leve e com porta-malas para as peças.",
                Engine("APzão 1.8", 1781, 4, 95f, 5400f, 15.6f, 3200f, 6200f, 34f, 1.2f, 0f),
                Gearbox(4.11f, 0.45f, 22f, 3.45f, 1.94f, 1.29f, 0.97f, 0.80f),
                Chassis(DrivetrainType.FWD, 970f, 0.60f, 2.358f, 0.52f, 0.42f, 1.90f, 0.575f, 175f, 225f, 0.94f)));

            cars.Add(Car("monzao_classic", "Monzão Classic SE", 1991, CarEra.Anos80e90, 12500, 1, 1.0f,
                "O Monzão de luxo com o 2.0 de injeção multiponto. Confortável e mais forte do que parece.",
                Engine("Família Dois 2.0 MPFI", 1998, 4, 116f, 5400f, 17.8f, 3200f, 6200f, 32f, 0.9f, 1f),
                Gearbox(3.72f, 0.45f, 26f, 3.42f, 2.16f, 1.48f, 1.13f, 0.89f),
                Chassis(DrivetrainType.FWD, 1129f, 0.62f, 2.574f, 0.52f, 0.38f, 1.86f, 0.596f, 185f, 225f, 0.94f)));

            cars.Add(Car("veronao_glx", "Veronão 2.0i GLX", 1993, CarEra.Anos80e90, 12000, 1, 1.0f,
                "O Escortão de porta-malas: APzão 2.0 de injeção num sedã de 1.115 kg.",
                Engine("APzão 2.0i", 1984, 4, 116f, 5600f, 17.7f, 3200f, 6300f, 34f, 1.0f, 1f),
                Gearbox(3.67f, 0.45f, 26f, 3.78f, 2.12f, 1.34f, 1.03f, 0.84f),
                Chassis(DrivetrainType.FWD, 1115f, 0.62f, 2.52f, 0.50f, 0.32f, 1.91f, 0.575f, 175f, 215f, 0.94f)));

            cars.Add(Car("uninho_turbo", "Uninho Turbo", 1994, CarEra.Anos80e90, 18000, 2, 1.1f,
                "O primeiro turbo de fábrica nacional: 1.4 com intercooler num Uninho de menos de uma tonelada.",
                FactoryTurboEngine("Fiasa 1.4 Turbo i.e.", 1372, 4, 118f, 5750f, 17.5f, 3500f, 6500f,
                    0.80f, 3250f, false, 26f, 1.2f, -3f),
                Gearbox(3.73f, 0.45f, 22f, 3.909f, 2.238f, 1.444f, 1.029f, 0.872f),
                Chassis(DrivetrainType.FWD, 975f, 0.63f, 2.361f, 0.50f, 0.34f, 1.90f, 0.540f, 175f, 205f, 0.98f)));

            cars.Add(Car("vectrao_gsi", "Vectrão GSi", 1994, CarEra.Anos80e90, 26000, 2, 1.2f,
                "O sedã de 150 cv com o 2.0 16V do Calibrão. Passa de 200 km/h com quatro portas.",
                Engine("Família Dois 2.0 16V", 1998, 4, 150f, 6000f, 20.0f, 4600f, 6800f, 34f, 1.0f, 1f),
                Gearbox(3.55f, 0.45f, 28f, 3.55f, 2.16f, 1.48f, 1.13f, 0.89f),
                Chassis(DrivetrainType.FWD, 1235f, 0.62f, 2.60f, 0.50f, 0.29f, 1.99f, 0.615f, 195f, 235f, 1.00f)));

            cars.Add(Car("pointerzao_gti", "Pointerzão GTI", 1994, CarEra.Anos80e90, 13500, 1, 1.0f,
                "O hatch de cinco portas com o APzão 2.0 de injeção. Corpo de Escortão, alma de Golzera.",
                Engine("APzão 2.0i", 1984, 4, 116f, 5600f, 17.4f, 3000f, 6300f, 34f, 1.0f, 1f),
                Gearbox(3.89f, 0.45f, 26f, 3.45f, 2.12f, 1.44f, 1.03f, 0.84f),
                Chassis(DrivetrainType.FWD, 1190f, 0.62f, 2.525f, 0.50f, 0.34f, 1.90f, 0.578f, 185f, 225f, 0.96f)));

            cars.Add(Car("paliozinho_16v", "Paliozinho 16V", 1997, CarEra.Anos80e90, 13000, 1, 1.0f,
                "O hatch compacto com o 1.6 de dezesseis válvulas e duplo comando. Gosta de giro.",
                Engine("Torque 1.6 16V", 1581, 4, 106f, 5750f, 15.1f, 4500f, 6500f, 24f, 0.9f, 1f),
                Gearbox(3.77f, 0.45f, 20f, 3.91f, 2.24f, 1.52f, 1.16f, 0.87f),
                Chassis(DrivetrainType.FWD, 960f, 0.62f, 2.37f, 0.52f, 0.33f, 1.96f, 0.583f, 175f, 215f, 0.96f)));

            cars.Add(Car("paratizona_gti", "Paratizona GTI 16V", 1998, CarEra.Anos80e90, 30000, 2, 1.1f,
                "A perua bolinha com o 2.0 16V de 145 cv. Leva a família a 200 km/h.",
                Engine("Dois-litros 16V", 1984, 4, 145f, 6250f, 18.5f, 4750f, 6800f, 34f, 1.0f, 1f),
                Gearbox(3.89f, 0.45f, 26f, 3.50f, 2.12f, 1.43f, 0.97f, 0.80f),
                Chassis(DrivetrainType.FWD, 1170f, 0.61f, 2.468f, 0.52f, 0.36f, 1.98f, 0.576f, 195f, 235f, 1.00f)));

            cars.Add(Car("astrinha_gsi", "Astrinha GSi", 2003, CarEra.Anos2000Atuais, 14000, 1, 1.0f,
                "O hatch nacional esportivo: 2.0 16V de 136 cv, rodas aro 16 e câmbio curto.",
                Engine("Família Dois 2.0 16V", 1998, 4, 136f, 5400f, 19.2f, 4000f, 6500f, 34f, 1.0f, 1f),
                Gearbox(4.17f, 0.40f, 28f, 3.58f, 2.02f, 1.35f, 0.98f, 0.81f),
                Chassis(DrivetrainType.FWD, 1180f, 0.62f, 2.614f, 0.52f, 0.32f, 2.05f, 0.632f, 205f, 235f, 1.00f)));

            // Aparência provisória: silhueta e cor de fábrica.
            Look(cars, "fusqueta_1600", CarBodyStyle.Besouro, 0.93f, 0.90f, 0.78f);
            Look(cars, "chevettao_tubarao", CarBodyStyle.Seda, 0.85f, 0.55f, 0.10f);
            Look(cars, "opalao_4100", CarBodyStyle.Fastback, 0.10f, 0.10f, 0.12f);
            Look(cars, "mavericao_v8", CarBodyStyle.Fastback, 0.90f, 0.75f, 0.05f);
            Look(cars, "dodjao_charger", CarBodyStyle.Fastback, 0.55f, 0.08f, 0.10f);
            Look(cars, "golzera_quadrado_ap", CarBodyStyle.Hatch, 0.80f, 0.10f, 0.10f);
            Look(cars, "voyageira_gl", CarBodyStyle.Seda, 0.60f, 0.62f, 0.65f);
            Look(cars, "uninho_bota", CarBodyStyle.Hatch, 0.10f, 0.10f, 0.11f);
            Look(cars, "kadettao_gsi", CarBodyStyle.Hatch, 0.15f, 0.20f, 0.60f);
            Look(cars, "civiczao_vti", CarBodyStyle.Hatch, 0.12f, 0.30f, 0.72f);
            Look(cars, "golzera_g4", CarBodyStyle.Hatch, 0.70f, 0.72f, 0.75f);
            Look(cars, "lancerao_evo", CarBodyStyle.Seda, 0.92f, 0.92f, 0.95f);
            Look(cars, "beeme_m_tres", CarBodyStyle.Seda, 0.15f, 0.55f, 0.35f);
            Look(cars, "audizao_rs_tres", CarBodyStyle.Hatch, 0.45f, 0.47f, 0.50f);
            Look(cars, "porschao_nove_onze_turbo", CarBodyStyle.Esportivo, 0.95f, 0.80f, 0.10f);
            Look(cars, "godzilla_gt_erre", CarBodyStyle.Esportivo, 0.35f, 0.38f, 0.42f);
            Look(cars, "brasilinha_1600", CarBodyStyle.Hatch, 0.92f, 0.78f, 0.20f);
            Look(cars, "cento_quarentinha_rallye", CarBodyStyle.Hatch, 0.80f, 0.10f, 0.08f);
            Look(cars, "chevettinho_sr", CarBodyStyle.Hatch, 0.08f, 0.08f, 0.09f);
            Look(cars, "audizao_rs_dois", CarBodyStyle.Hatch, 0.10f, 0.30f, 0.75f);
            Look(cars, "temprao_turbo", CarBodyStyle.Seda, 0.08f, 0.08f, 0.09f);
            Look(cars, "calibrao_16v", CarBodyStyle.Esportivo, 0.78f, 0.07f, 0.08f);
            Look(cars, "astrao_gsi", CarBodyStyle.Hatch, 0.75f, 0.08f, 0.10f);
            Look(cars, "corsinha_gsi", CarBodyStyle.Hatch, 0.12f, 0.22f, 0.55f);
            Look(cars, "omegao_cd", CarBodyStyle.Seda, 0.10f, 0.14f, 0.28f);
            Look(cars, "golzera_bola_gti", CarBodyStyle.Hatch, 0.68f, 0.14f, 0.08f);
            Look(cars, "golfao_gti", CarBodyStyle.Hatch, 0.68f, 0.70f, 0.72f);
            Look(cars, "mareao_turbo", CarBodyStyle.Seda, 0.45f, 0.05f, 0.08f);
            Look(cars, "civiczao_si", CarBodyStyle.Seda, 0.78f, 0.06f, 0.08f);
            Look(cars, "corollao_xei", CarBodyStyle.Seda, 0.70f, 0.72f, 0.74f);
            Look(cars, "focao_glx", CarBodyStyle.Hatch, 0.12f, 0.24f, 0.48f);
            Look(cars, "focao_dois", CarBodyStyle.Hatch, 0.70f, 0.72f, 0.74f);
            Look(cars, "dusterzao_4x4", CarBodyStyle.Hatch, 0.80f, 0.40f, 0.10f);
            Look(cars, "etiozinho", CarBodyStyle.Hatch, 0.93f, 0.93f, 0.92f);
            Look(cars, "upzinho_tsi", CarBodyStyle.Hatch, 0.85f, 0.08f, 0.08f);
            Look(cars, "virtusao_tsi", CarBodyStyle.Seda, 0.10f, 0.15f, 0.30f);
            Look(cars, "karmanguinha_tc", CarBodyStyle.Fastback, 0.25f, 0.42f, 0.65f);
            Look(cars, "espezao_dois", CarBodyStyle.Esportivo, 0.45f, 0.62f, 0.25f);
            Look(cars, "corcelao_gt", CarBodyStyle.Seda, 0.95f, 0.78f, 0.12f);
            Look(cars, "passatao_ts", CarBodyStyle.Fastback, 0.70f, 0.10f, 0.08f);
            Look(cars, "landauzao_v8", CarBodyStyle.Seda, 0.72f, 0.73f, 0.75f);
            Look(cars, "puminha_gte", CarBodyStyle.Esportivo, 0.95f, 0.80f, 0.15f);
            Look(cars, "pumao_gtb", CarBodyStyle.Esportivo, 0.75f, 0.76f, 0.78f);
            Look(cars, "santa_matildona", CarBodyStyle.Esportivo, 0.45f, 0.08f, 0.10f);
            Look(cars, "corcelao_dois_gt", CarBodyStyle.Seda, 0.75f, 0.12f, 0.10f);
            Look(cars, "ogginho_css", CarBodyStyle.Seda, 0.08f, 0.08f, 0.09f);
            Look(cars, "passatao_gts", CarBodyStyle.Fastback, 0.15f, 0.30f, 0.65f);
            Look(cars, "escortao_xr3", CarBodyStyle.Hatch, 0.90f, 0.30f, 0.12f);
            Look(cars, "miurao_saga", CarBodyStyle.Esportivo, 0.70f, 0.71f, 0.73f);
            Look(cars, "monzao_sr", CarBodyStyle.Hatch, 0.68f, 0.69f, 0.71f);
            Look(cars, "santanao_2000", CarBodyStyle.Seda, 0.20f, 0.28f, 0.45f);
            Look(cars, "opalao_diplomata", CarBodyStyle.Seda, 0.10f, 0.10f, 0.11f);
            Look(cars, "paratizona_gls", CarBodyStyle.Hatch, 0.92f, 0.92f, 0.90f);
            Look(cars, "monzao_classic", CarBodyStyle.Seda, 0.40f, 0.08f, 0.12f);
            Look(cars, "veronao_glx", CarBodyStyle.Seda, 0.18f, 0.30f, 0.55f);
            Look(cars, "uninho_turbo", CarBodyStyle.Hatch, 0.80f, 0.08f, 0.08f);
            Look(cars, "vectrao_gsi", CarBodyStyle.Seda, 0.72f, 0.08f, 0.10f);
            Look(cars, "pointerzao_gti", CarBodyStyle.Hatch, 0.10f, 0.10f, 0.12f);
            Look(cars, "paliozinho_16v", CarBodyStyle.Hatch, 0.20f, 0.50f, 0.35f);
            Look(cars, "paratizona_gti", CarBodyStyle.Hatch, 0.12f, 0.22f, 0.55f);
            Look(cars, "astrinha_gsi", CarBodyStyle.Hatch, 0.70f, 0.72f, 0.74f);

            for (int i = 0; i < cars.Count; i++)
            {
                cars[i].locked = System.Array.IndexOf(CarsWithEngineSound, cars[i].id) < 0;
                cars[i].carbureted = System.Array.IndexOf(CarburetedCars, cars[i].id) >= 0;
            }

            return cars;
        }

        /// <summary>
        /// Carros que saíram de fábrica carburados (<see cref="CarData.carbureted"/>): a admissão deles é o
        /// carburador e a injeção vem pela conversão (<see cref="InductionRules"/>). Os de injeção de fábrica
        /// (Kadettão GSi, Monzão Classic, os 2.0i, os turbo...) ficam de fora.
        /// </summary>
        public static readonly string[] CarburetedCars =
        {
            "fusqueta_1600", "chevettao_tubarao", "opalao_4100", "mavericao_v8", "dodjao_charger",
            "golzera_quadrado_ap", "voyageira_gl", "uninho_bota",
            "brasilinha_1600", "cento_quarentinha_rallye", "chevettinho_sr",
            "karmanguinha_tc", "espezao_dois", "corcelao_gt", "passatao_ts", "landauzao_v8", "puminha_gte",
            "pumao_gtb", "santa_matildona", "corcelao_dois_gt", "ogginho_css", "passatao_gts", "escortao_xr3",
            "miurao_saga", "monzao_sr", "santanao_2000", "opalao_diplomata", "paratizona_gls"
        };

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
            "lancerao_evo",
            "chevettinho_sr",
            "brasilinha_1600",
            "cento_quarentinha_rallye",
            "audizao_rs_dois",
            "temprao_turbo",
            "calibrao_16v",
            "astrao_gsi",
            "corsinha_gsi",
            "omegao_cd",
            "golzera_bola_gti",
            "golfao_gti",
            "mareao_turbo",
            "civiczao_si",
            "corollao_xei",
            "dusterzao_4x4",
            "etiozinho",
            "upzinho_tsi",
            "virtusao_tsi",
            "karmanguinha_tc",
            "espezao_dois",
            "corcelao_gt",
            "passatao_ts",
            "landauzao_v8",
            "puminha_gte",
            "pumao_gtb",
            "santa_matildona",
            "corcelao_dois_gt",
            "ogginho_css",
            "passatao_gts",
            "escortao_xr3",
            "miurao_saga",
            "monzao_sr",
            "santanao_2000",
            "opalao_diplomata",
            "paratizona_gls",
            "monzao_classic",
            "veronao_glx",
            "uninho_turbo",
            "vectrao_gsi",
            "pointerzao_gti",
            "paliozinho_16v",
            "paratizona_gti",
            "astrinha_gsi",
            "voyageira_gl",
            "golzera_g4",
            "beeme_m_tres",
            "audizao_rs_tres",
            "porschao_nove_onze_turbo",
            "godzilla_gt_erre",
            "focao_glx",
            "focao_dois"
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
                knockSensitivityDeg = knockSensitivityDeg,
                valvesPerCylinder = IsMultiValve(name) ? 4 : 2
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
            { "Quatro-G 2.0 Turbo",         new[] { 85.0f,  88.0f, 150.0f,  8.8f } },
            { "Seis-em-linha 3.0 Biturbo",  new[] { 84.0f,  90.0f, 144.35f, 9.3f } },
            { "Cinco-em-linha 2.5 Turbo",   new[] { 82.5f,  92.8f, 144.0f, 10.0f } },
            { "Boxer 3.7 Biturbo",          new[] { 102.0f, 76.4f,   0f,    8.7f } },
            { "V6 3.8 Biturbo",             new[] { 95.5f,  88.4f,   0f,    9.0f } },
            { "Boxer 1600 dupla carburação", new[] { 85.5f, 69.0f, 137.0f,  7.2f } },
            { "Boxer 1700 dupla carburação", new[] { 88.0f, 69.0f, 137.0f,  7.5f } },
            { "Cléon 1.4 corpo duplo",      new[] { 75.3f,  77.0f,   0f,    8.0f } },
            { "Cléon 1.6 corpo duplo",      new[] { 77.0f,  83.5f,   0f,    8.0f } },
            { "Bê-Esse 1.6 corpo duplo",    new[] { 79.5f,  80.0f, 136.0f,  7.5f } },
            { "Seis-em-linha 250-S",        new[] { 98.4f,  89.7f, 152.4f,  8.5f } },
            { "Fiasa 1.4 Weber",            new[] { 76.0f,  78.0f,   0f,   10.65f } },
            { "APzão 1.8 Álcool",           new[] { 81.0f,  86.4f, 144.0f, 12.0f } },
            { "CHT 1.6 Weber",              new[] { 77.0f,  83.5f,   0f,   12.1f } },
            { "Família Dois 2.0 corpo duplo", new[] { 86.0f, 86.0f, 146.0f, 12.0f } },
            { "APzão 2.0 corpo duplo",      new[] { 82.5f,  92.8f, 144.0f, 12.0f } },
            { "Família Dois 2.0 MPFI",      new[] { 86.0f,  86.0f, 146.0f,  8.8f } },
            { "APzão 2.0i",                 new[] { 82.5f,  92.8f, 144.0f, 10.5f } },
            { "Fiasa 1.4 Turbo i.e.",       new[] { 80.5f,  67.4f,   0f,    7.8f } },
            { "Torque 1.6 16V",             new[] { 86.4f,  67.4f,   0f,   10.15f } },
            { "Duratequi 2.0 16V Flex",     new[] { 87.5f,  83.1f,   0f,   10.8f } },
            { "Duratequi 2.0 16V",          new[] { 87.5f,  83.1f,   0f,   10.8f } }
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

        /// <summary>Motores de quatro (ou cinco) válvulas por cilindro do catálogo, pelo nome.</summary>
        private static readonly string[] MultiValveNames =
        {
            "16V", "20V", "VTEC", "VVT", "Vetequi", "Biturbo", "TSI", "Quatro-G", "Duratequi", "Efe-Quatro-Erre",
            "Ene-Erre", "Torque 1.6", "Cinco-em-linha"
        };

        private static bool IsMultiValve(string engineName)
        {
            for (int i = 0; i < MultiValveNames.Length; i++)
                if (engineName.IndexOf(MultiValveNames[i], System.StringComparison.Ordinal) >= 0) return true;
            return false;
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
            p.factoryStrengthShare = 0.75f;
            Strength(p, 1.3f, 1.5f, 200f);
            parts.Add(p);

            p = Part("pistoes_forjados", "Pistões Forjados (Liga 4032)", PartSlot.Pistoes, 2, 4200, 0.007f,
                "Pistões forjados: aguentam 2× o torque e bem mais pressão. Sem bielas e junta à altura, não adiantam.");
            p.factoryStrengthShare = 0.5f;
            Strength(p, 2.0f, 2.4f, 600f);
            parts.Add(p);

            p = Part("pistoes_forjados_competicao", "Pistões Forjados de Competição (Liga 2618)", PartSlot.Pistoes, 3, 11000, 0.006f,
                "Liga 2618, anéis de aço e saia curta. Para metanol, nitro e pressão absurda.");
            p.factoryStrengthShare = 0.25f;
            Strength(p, 3.0f, 4.0f, 1200f);
            parts.Add(p);

            // O pistão do topo acompanha as bielas e a junta do topo: não pode ser ele o elo mais fraco
            // de um motor todo preparado.
            p = Part("pistoes_forjados_pro", "Pistões Forjados Pro (Saia Reforçada)", PartSlot.Pistoes, 4, 19000, 0.006f,
                "Forjados de arrancada com pino grosso, saia e cabeça reforçadas: acompanham bielas billet e junta com o-ring.");
            p.factoryStrengthShare = 0f;
            Strength(p, 7.0f, 8.0f, 2000f);
            p.boostFloorBar = PhysicsConstants.TopEngineBoostFloorBar;
            p.torqueFloorKgfmAtOneLiter = 97.0f;
            parts.Add(p);

            // ---- bielas
            p = Part("bielas_originais", "Bielas Originais", PartSlot.Bielas, 0, 0, 0.008f,
                "Bielas de fábrica: o primeiro lugar onde um motor turbinado demais se abre.");
            parts.Add(p);

            p = Part("bielas_forjadas_i", "Bielas Forjadas", PartSlot.Bielas, 1, 3400, 0.006f,
                "Forjadas em aço, com parafusos de cromo-molibdênio: 2× o torque e 600 rpm a mais.");
            p.factoryStrengthShare = 0.5f;
            Strength(p, 2.0f, 1f, 600f);
            parts.Add(p);

            p = Part("bielas_forjadas_h", "Bielas Forjadas Pro (Parafusos Especiais)", PartSlot.Bielas, 2, 7000, 0.005f,
                "Aço de competição, perfil reforçado e parafusos de liga especial: 3× o torque original e 1200 rpm a mais.");
            p.factoryStrengthShare = 0.25f;
            Strength(p, 3.0f, 1f, 1200f);
            parts.Add(p);

            p = Part("bielas_billet", "Bielas Billet", PartSlot.Bielas, 3, 16000, 0.004f,
                "Usinadas de um bloco maciço de aço: com pistões Pro, virabrequim e bloco billet, o motor aguenta ~95 kgfm num 1.0, ~145 num 2.0 e ~255 num V8 5.0, seja qual for o original. Billet: só na Turbo A e no No Prep.");
            p.factoryStrengthShare = 0f;
            Strength(p, 4.0f, 1f, 2000f);
            p.torqueFloorKgfmAtOneLiter = 97.0f;
            p.isBillet = true;
            parts.Add(p);

            // ---- virabrequim
            p = Part("virabrequim_original", "Virabrequim Original", PartSlot.Virabrequim, 0, 0, 0.004f,
                "Virabrequim de fábrica: aguenta o dobro do motor original, mas não gosta de giro alto.");
            Strength(p, 2.0f, 1f, 800f);
            parts.Add(p);

            p = Part("virabrequim_nitretado", "Virabrequim Original Nitretado e Balanceado", PartSlot.Virabrequim, 1, 2500, 0.003f,
                "O virabrequim de fábrica retificado, nitretado (a superfície fica mais dura) e balanceado: 2,8× o torque " +
                "original e um pouco mais de giro. O degrau barato antes do forjado.");
            Strength(p, 2.8f, 1f, 1100f);
            parts.Add(p);

            p = Part("virabrequim_forjado", "Virabrequim Forjado", PartSlot.Virabrequim, 2, 6500, 0.003f,
                "Aço forjado e balanceado: 4× o torque original e giro de sobra.");
            p.factoryStrengthShare = 0.25f;
            Strength(p, 4.0f, 1f, 1500f);
            parts.Add(p);

            p = Part("virabrequim_billet", "Virabrequim Billet", PartSlot.Virabrequim, 3, 19000, 0.002f,
                "Usinado de uma barra maciça de aço: com pistões Pro, bielas e bloco billet, o motor aguenta ~95 kgfm num 1.0, ~145 num 2.0 e ~255 num V8 5.0. Billet: só na Turbo A e no No Prep.");
            p.factoryStrengthShare = 0f;
            Strength(p, 4.0f, 1f, 2500f);
            p.torqueFloorKgfmAtOneLiter = 97.0f;
            p.isBillet = true;
            parts.Add(p);

            // ---- bloco
            p = Part("bloco_original", "Bloco Original", PartSlot.Bloco, 0, 0, 0.002f,
                "O bloco de fábrica aguenta o dobro do motor original. Depois disso, racha.");
            Strength(p, 2.0f, 2.5f, 0f);
            p.maxBoreOversizeMm = 1f;
            p.maxStrokeGain = 0.10f;
            parts.Add(p);

            p = Part("bloco_cinta", "Bloco com Cinta nos Mancais", PartSlot.Bloco, 1, 3500, 0.002f,
                "O bloco de fábrica com uma cinta de aço amarrando as capas dos mancais: o virabrequim não chicoteia e o " +
                "bloco aguenta 2,8× o torque. A pressão segura não muda (os cilindros são os de fábrica).");
            Strength(p, 2.8f, 2.5f, 0f);
            p.maxBoreOversizeMm = 1f;
            p.maxStrokeGain = 0.10f;
            parts.Add(p);

            p = Part("bloco_encamisado", "Bloco Encamisado e Cintado", PartSlot.Bloco, 2, 8000, 0.002f,
                "Camisas de aço nos cilindros, além da cinta nos mancais: 4× o torque e a pressão do original.");
            p.factoryStrengthShare = 0.75f;
            Strength(p, 4.0f, 4.0f, 0f);
            p.maxBoreOversizeMm = 2f;
            p.maxStrokeGain = 0.15f;
            parts.Add(p);

            p = Part("bloco_competicao", "Bloco de Competição", PartSlot.Bloco, 3, 13000, 0.002f,
                "Bloco fundido em liga reforçada, paredes grossas e mancais de aço: 6× o original, e mais folga de diâmetro e de curso para as peças sob medida.");
            p.factoryStrengthShare = 0.25f;
            Strength(p, 6.0f, 6.0f, 0f);
            p.maxBoreOversizeMm = 3f;
            p.maxStrokeGain = 0.20f;
            parts.Add(p);

            p = Part("bloco_billet", "Bloco Billet", PartSlot.Bloco, 4, 45000, 0.001f,
                "Usinado de um bloco maciço de alumínio: com pistões Pro, bielas e virabrequim billet, ~95 kgfm num 1.0, ~145 num 2.0 e ~255 num V8 5.0, e 5× a pressão do original. Billet: só na Turbo A e no No Prep.");
            p.factoryStrengthShare = 0f;
            Strength(p, 6.0f, 5.0f, 0f);
            p.torqueFloorKgfmAtOneLiter = 97.0f;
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
                "Dutos lixados e casados com o coletor: +4% de fluxo.");
            Flow(p, 1.04f, 0f, 0f);
            p.boostToleranceMult = 4.0f;
            parts.Add(p);

            p = Part("cabecote_valvulas_maiores", "Cabeçote Trabalhado com Válvulas Maiores", PartSlot.Cabecote, 2, 5000, 0.005f,
                "Dutos trabalhados e válvulas maiores: +7% de fluxo.");
            Flow(p, 1.07f, 0f, 0f);
            p.boostToleranceMult = 4.0f;
            p.valveSizeMm = 1f;
            parts.Add(p);

            p = Part("cabecote_cnc", "Cabeçote Usinado em CNC", PartSlot.Cabecote, 3, 12000, 0.006f,
                "Câmaras e dutos usinados em CNC: +13% de fluxo.");
            Flow(p, 1.13f, 0f, 0f);
            p.boostToleranceMult = 4.0f;
            p.valveSizeMm = 1.5f;
            parts.Add(p);

            p = Part("cabecote_billet", "Cabeçote Billet", PartSlot.Cabecote, 4, 30000, 0.005f,
                "Usinado de um bloco maciço: +19% de fluxo e vedação para pressão absurda. Billet: só na Turbo A e no No Prep.");
            p.factoryStrengthShare = 0f;
            Flow(p, 1.19f, 0f, 0f);
            p.boostToleranceMult = 5.0f;
            p.boostFloorBar = PhysicsConstants.TopEngineBoostFloorBar;
            p.isBillet = true;
            p.valveSizeMm = 2f;
            parts.Add(p);

            // ---- comando
            p = Part("comando_original", "Comando Original", PartSlot.Comando, 0, 0, 0.002f,
                "Comando de fábrica: marcha lenta redonda e força em baixa.");
            parts.Add(p);

            p = Part("comando_260", "Comando 260°", PartSlot.Comando, 1, 1200, 0.002f,
                "Comando leve de rua: +2% de fluxo e a potência 250 rpm mais alta, quase sem perder em baixa.");
            Flow(p, 1.02f, 250f, 0.02f);
            p.camDurationDeg = 260f;
            p.camLiftMm = 10f;
            parts.Add(p);

            p = Part("comando_272", "Comando 272°", PartSlot.Comando, 2, 1800, 0.003f,
                "Comando bravo: +4% de fluxo e a potência 500 rpm mais alta. Perde um pouco em baixa.");
            Flow(p, 1.04f, 500f, 0.05f);
            p.camDurationDeg = 272f;
            p.camLiftMm = 10.5f;
            parts.Add(p);

            p = Part("comando_284", "Comando 284°", PartSlot.Comando, 3, 2600, 0.003f,
                "Comando de pista: +5,5% de fluxo e potência 1000 rpm mais alta. Lenta galopando. Precisa de molas para o giro e de cabeçote, admissão e escape à altura: sem eles a faixa não sobe tudo isso.");
            Flow(p, 1.055f, 1000f, 0.12f);
            p.camDurationDeg = 284f;
            p.camLiftMm = 11f;
            parts.Add(p);

            p = Part("comando_296", "Comando 296°", PartSlot.Comando, 4, 3800, 0.004f,
                "Comando de competição: +7% de fluxo, potência 1500 rpm mais alta e quase nada em baixa. Precisa de molas para o giro e de cabeçote, admissão e escape à altura: sem eles a faixa não sobe tudo isso.");
            Flow(p, 1.07f, 1500f, 0.20f);
            p.camDurationDeg = 296f;
            p.camLiftMm = 11.5f;
            parts.Add(p);

            p = Part("comando_310_roletado", "Comando 310° Roletado", PartSlot.Comando, 5, 7500, 0.004f,
                "Tuchos roletados e perfil agressivo: +8,5% de fluxo, potência 2000 rpm mais alta. Marcha lenta? Que marcha lenta? Precisa de molas para o giro e de cabeçote, admissão e escape à altura: sem eles a faixa não sobe tudo isso.");
            Flow(p, 1.085f, 2000f, 0.28f);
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

            p = Part("molas_duplas", "Molas Duplas + Válvulas de Superliga", PartSlot.Molas, 2, 2400, 0.002f,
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

            p = Part("junta_mls", "Junta de Aço Multicamadas (MLS)", PartSlot.Junta, 1, 600, 0.002f,
                "Junta de aço em camadas: 2,4× a pressão segura do original.");
            p.factoryStrengthShare = 0.75f;
            p.boostToleranceMult = 2.4f;
            parts.Add(p);

            p = Part("junta_mls_prisioneiros", "Junta MLS + Prisioneiros", PartSlot.Junta, 2, 3000, 0.002f,
                "Prisioneiros de cromo-molibdênio no lugar dos parafusos: 4× a pressão do original.");
            p.factoryStrengthShare = 0.5f;
            p.boostToleranceMult = 4.0f;
            parts.Add(p);

            p = Part("junta_oring", "O-ring no Bloco + Prisioneiros", PartSlot.Junta, 3, 6500, 0.002f,
                "Anel de aço cravado no bloco em volta de cada cilindro: 8× a pressão do original. Com pistões Pro, bloco e cabeçote billet, qualquer motor aguenta 5,5 bar.");
            p.factoryStrengthShare = 0.25f;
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

            p = Part("modulo_ft600", "FuelTéqui FT-600", PartSlot.Modulo, 4, 11000, 0.001f,
                "Topo de linha: soma compensações por tempo depois da largada e pressão por marcha.");
            p.isProgrammable = true;
            p.ecuTier = 2;
            p.hasTwoStep = true;
            p.hasBoostControl = true;
            parts.Add(p);

            // ---- bicos (vazão total = lb/h × bicos × cilindros × 1,6 cv no aspirado; com turbo ÷ 1,2)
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
            Injectors(parts, "bicos_nitro", "Injeção Mecânica de Nitrometano 4× 400 lb", 9, 14000, 400f, 4);

            // ---- bomba
            p = Part("bomba_original", "Bomba Original", PartSlot.Bomba, 0, 0, 0.001f,
                "Bomba de fábrica: combustível para a potência original e um pouco mais.");
            parts.Add(p);

            // Capacidade em cv na gasolina num aspirado; com turbo o motor gasta 20% a mais por cv, o etanol pede 1,4× e
            // o metanol 2,1× a vazão (manual da FuelTech). A de 255 L/h entrega ~190 L/h na pressão de trabalho com
            // turbo: ~310 lb/h de gasolina, 500 cv com consumo 0,6.
            p = Part("bomba_alta", "Bomba de Alta Vazão", PartSlot.Bomba, 1, 900, 0.002f,
                "Bomba elétrica de 255 L/h: uns 500 cv na gasolina com turbo (600 no aspirado; no etanol, ~360 com turbo).");
            p.fuelPumpCapacityCv = 600f;
            parts.Add(p);

            p = Part("bomba_450", "Bomba de Alta Vazão 450 L/h", PartSlot.Bomba, 2, 1600, 0.002f,
                "A bomba elétrica mais vendida depois da de 255 L/h: uns 800 cv na gasolina com turbo (no etanol ~570), sem precisar de duas.");
            p.fuelPumpCapacityCv = 960f;
            parts.Add(p);

            p = Part("bomba_dupla", "Duas Bombas em Paralelo", PartSlot.Bomba, 3, 1800, 0.002f,
                "Duas bombas de 255 L/h com dosador: uns 1000 cv na gasolina com turbo (no etanol ~710, no metanol ~480).");
            p.fuelPumpCapacityCv = 1200f;
            parts.Add(p);

            p = Part("bomba_mecanica", "Bomba Mecânica de Competição", PartSlot.Bomba, 4, 5000, 0.002f,
                "Bomba tocada pelo motor, vazão para metanol: uns 1800 cv no metanol com turbo (4500 na gasolina aspirado).");
            p.fuelPumpCapacityCv = 4500f;
            parts.Add(p);

            p = Part("bomba_mecanica_nitro", "Bomba Mecânica de Nitrometano", PartSlot.Bomba, 5, 9000, 0.002f,
                "A bomba dos carros de nitrometano, que bebe 4,5× o volume da gasolina: uns 16000 cv na gasolina.");
            p.fuelPumpCapacityCv = 16000f;
            parts.Add(p);

            // ================================================== ADMISSÃO E ESCAPE
            // Admissão em cinco degraus. No carro carburado de fábrica a admissão é o carburador: o original, o
            // filtro (no carburador de fábrica), os três carburadores e a conversão para injeção, que libera os
            // bicos, a injeção programável e as admissões de injeção (InductionRules). No carburador, a vazão de
            // combustível é a dele (fuelPumpCapacityCv, em cv na gasolina), no lugar da dos bicos. O fluxo de
            // topo (borboletas individuais com coletor e escape completos) fica uns 2% acima do de antes.
            p = Part("admissao_original", "Coletor e Borboleta Originais", PartSlot.Admissao, 0, 0, 0.001f,
                "Coletor de fábrica, desenhado para economia e silêncio. No carro carburado, o carburador de fábrica.");
            parts.Add(p);

            p = Part("admissao_filtro", "Filtro Esportivo e Duto Frio", PartSlot.Admissao, 1, 400, 0.001f,
                "Filtro de algodão e um duto que puxa ar frio de fora do cofre: +1% de fluxo. Serve no carburador de fábrica.");
            Flow(p, 1.01f, 0f, 0f);
            parts.Add(p);

            p = Part("carburador_corpo_duplo", "Carburador de Corpo Duplo", PartSlot.Admissao, 2, 1600, 0.001f,
                "Carburador de dois corpos com o coletor dele: +1,5% de fluxo e combustível para uns 240 cv na gasolina. " +
                "Só no carro carburado de fábrica.");
            Flow(p, 1.015f, 0f, 0f);
            p.fuelPumpCapacityCv = 240f;
            parts.Add(p);

            p = Part("carburador_trio_40", "Trio de Carburadores 40", PartSlot.Admissao, 3, 4800, 0.001f,
                "Carburadores de corpo duplo de 40 mm em linha, um corpo por cilindro ou por par: +3% de fluxo, potência " +
                "150 rpm mais alta e combustível para uns 340 cv. Só no carro carburado de fábrica.");
            Flow(p, 1.03f, 150f, 0.02f);
            p.fuelPumpCapacityCv = 340f;
            parts.Add(p);

            p = Part("carburador_quadrijet", "Quadrijet", PartSlot.Admissao, 4, 5600, 0.001f,
                "Carburador de quatro corpos com abertura progressiva e coletor de alumínio: +3,5% de fluxo, potência " +
                "150 rpm mais alta e combustível para uns 460 cv. O máximo do carburador; só no carro carburado de fábrica.");
            Flow(p, 1.035f, 150f, 0.01f);
            p.fuelPumpCapacityCv = 460f;
            parts.Add(p);

            p = Part(InductionRules.ConversionId, "Conversão para Injeção", PartSlot.Admissao, 5, 3800, 0.001f,
                "Coletor com bicos, corpo de borboleta e chicote no lugar do carburador: rende como o original, mas libera os " +
                "bicos, a injeção programável e as admissões de injeção. Só no carro carburado de fábrica.");
            parts.Add(p);

            p = Part("admissao_borboleta_maior", "Corpo de Borboleta Maior", PartSlot.Admissao, 6, 900, 0.001f,
                "Borboleta de diâmetro maior: +1,5% de fluxo. No carro carburado, só depois da conversão para injeção.");
            Flow(p, 1.015f, 0f, 0f);
            parts.Add(p);

            p = Part("admissao_coletor_alta", "Coletor de Admissão de Alta", PartSlot.Admissao, 7, 2400, 0.001f,
                "Dutos curtos e plenum grande: +2,5% de fluxo e potência 150 rpm mais alta, perde um tico em baixa.");
            Flow(p, 1.025f, 150f, 0.02f);
            parts.Add(p);

            p = Part("admissao_coletor_alta_borboleta", "Coletor de Alta com Borboleta Grande", PartSlot.Admissao, 8, 3800, 0.001f,
                "O coletor de alta com uma borboleta grande casada com ele: +3,2% de fluxo e potência 200 rpm mais alta.");
            Flow(p, 1.032f, 200f, 0.02f);
            parts.Add(p);

            p = Part("admissao_itb", "Borboletas Individuais com Cornetas", PartSlot.Admissao, 9, 6500, 0.001f,
                "Uma borboleta por cilindro: +4% de fluxo, potência 300 rpm mais alta e resposta instantânea. Ronco de carro de corrida.");
            Flow(p, 1.04f, 300f, 0.03f);
            parts.Add(p);

            // ---- coletor de escape (separado do escapamento). O do aspirado não serve com turbina (o kit da
            // turbina traz o coletor dele); o da turbina (spoolFlowMult < 1) só trabalha com ela.
            p = Part("coletor_escape_original", "Coletor de Escape Original", PartSlot.ColetorEscape, 0, 0, 0.002f,
                "Coletor de ferro fundido de fábrica (com turbina, o que vem no kit dela).");
            parts.Add(p);

            p = Part("coletor_4x2x1", "Coletor 4×2×1", PartSlot.ColetorEscape, 1, 1400, 0.002f,
                "Tubos por cilindro que se juntam aos pares e depois num só: +2,5% de fluxo e força no meio do giro. " +
                "Só no aspirado (com turbina vale o coletor dela). No seis cilindros e no V8, o mesmo desenho por bancada.");
            Flow(p, 1.025f, 0f, 0f);
            parts.Add(p);

            p = Part("coletor_4x1_inox", "Coletor 4×1 de Inox", PartSlot.ColetorEscape, 2, 2800, 0.002f,
                "Um tubo por cilindro, todos do mesmo comprimento, num coletor só: +4% de fluxo, força em alta. " +
                "Só no aspirado (com turbina vale o coletor dela).");
            Flow(p, 1.04f, 0f, 0.01f);
            parts.Add(p);

            p = Part("coletor_turbo_reforcado", "Coletor de Turbo Reforçado", PartSlot.ColetorEscape, 3, 1200, 0.002f,
                "Coletor de ferro fundido grosso para a turbina, que não trinca nem vaza: +1% de fluxo e turbina enchendo 4% " +
                "antes. Só com turbina.");
            Flow(p, 1.01f, 0f, 0f);
            p.spoolFlowMult = 0.96f;
            parts.Add(p);

            p = Part("coletor_turbo_tubular", "Coletor de Turbo Tubular", PartSlot.ColetorEscape, 4, 3500, 0.002f,
                "Tubos por cilindro soldados até a flange da turbina: +2% de fluxo e turbina enchendo 8% antes. Só com turbina.");
            Flow(p, 1.02f, 0f, 0f);
            p.spoolFlowMult = 0.92f;
            parts.Add(p);

            // ---- escapamento (do coletor para trás). Coletor e escapamento completos: uns +6,5% no aspirado.
            p = Part("escape_original", "Escapamento Original", PartSlot.Escape, 0, 0, 0.002f,
                "Tubos finos e silenciosos de fábrica.");
            parts.Add(p);

            p = Part("escape_2_5", "Escapamento 2,5\"", PartSlot.Escape, 1, 900, 0.002f,
                "Tubo de 2,5 polegadas com um abafador esportivo: +1% de fluxo e turbina enchendo 3% antes.");
            Flow(p, 1.01f, 0f, 0f);
            p.spoolFlowMult = 0.97f;
            parts.Add(p);

            p = Part("escape_3", "Escapamento 3\"", PartSlot.Escape, 2, 1600, 0.002f,
                "Tubo de 3 polegadas, do coletor (ou da turbina) até o fim: +2% de fluxo e turbina enchendo 5% antes, sem perder em baixa.");
            Flow(p, 1.02f, 0f, 0f);
            p.spoolFlowMult = 0.95f;
            parts.Add(p);

            p = Part("escape_aberto", "Escape Aberto", PartSlot.Escape, 3, 600, 0.003f,
                "Direto do coletor para o mundo: +2,5% de fluxo e turbina 6% mais cedo, mas perde em baixa e acorda o bairro.");
            Flow(p, 1.025f, 0f, 0.03f);
            p.spoolFlowMult = 0.94f;
            parts.Add(p);

            // ============================================================ TURBO
            p = Part("turbina_original", "Turbina Original de Fábrica", PartSlot.Turbina, 0, 0, 0.005f,
                "A turbina que veio no carro: casada com o motor, enche cedo e tem pouca folga de vazão.");
            p.isFactoryMatchedTurbo = true;
            parts.Add(p);

            // O nome é o apelido de balcão e o rotor do compressor em mm (0,25 cv por mm², a mesma conta da
            // turbina sob medida). De bucha: barata, enche mais tarde. Roletada: cara, enche antes.
            Turbo(parts, "turbina_pequena", "Turbina .42 (35 mm)", 1, 2800, 0.008f, 2.0f, 300f, 5000f, 0.25f, false,
                "De bucha. Enche cedo até em motor 1.0, mas falta vazão acima de ~300 cv. Ideal para rua e 201 m.");
            Turbo(parts, "turbina_048", "Turbina .48 (41 mm)", 2, 3400, 0.008f, 2.5f, 430f, 6500f, 0.35f, false,
                "De bucha. Um degrau acima da .42: enche cedo num 1.6 e sopra até ~430 cv.");
            Turbo(parts, "turbina_media", "Turbina .50 (47 mm)", 3, 4200, 0.009f, 3.0f, 560f, 8000f, 0.45f, false,
                "De bucha. O equilíbrio para motores de 1.6 a 2.0: enche por volta de 4000 rpm e sopra até ~560 cv.");
            Turbo(parts, "turbina_047_roletada", "Turbina .50 (47 mm) Roletada", 4, 9500, 0.009f, 3.0f, 560f, 7200f, 0.32f, true,
                "A mesma vazão da .50 (~560 cv) com eixo roletado: enche uns 10% mais cedo e bem mais rápido.");
            Turbo(parts, "turbina_057", "Turbina .57 (54 mm)", 5, 5200, 0.009f, 3.5f, 720f, 9200f, 0.50f, false,
                "De bucha. Para quem já passou dos 500 cv: enche mais tarde e sopra até ~720 cv.");
            Turbo(parts, "turbina_054_roletada", "Turbina .57 (54 mm) Roletada", 6, 12000, 0.009f, 3.5f, 720f, 8300f, 0.36f, true,
                "~720 cv com eixo roletado: enche uns 10% mais cedo e bem mais rápido que a de bucha.");
            Turbo(parts, "turbina_060_bucha", "Turbina .63 (60 mm)", 7, 4800, 0.010f, 4.0f, 900f, 11400f, 0.70f, false,
                "De bucha. ~900 cv por pouco dinheiro, mas enche tarde e devagar: num 2.0 só lá pelos 5700 rpm.");
            Turbo(parts, "turbina_063_roletada", "Turbina .63 (60 mm) Roletada", 8, 14000, 0.010f, 4.0f, 900f, 10200f, 0.50f, true,
                "Eixo roletado e roda grande: ~900 cv. Num 2.0 enche lá pelos 5000 rpm.");
            Turbo(parts, "turbina_068_bucha", "Turbina .70 (68 mm)", 9, 5600, 0.010f, 4.5f, 1150f, 12900f, 0.85f, false,
                "De bucha. Vazão para mais de 1100 cv a preço de turbina de rua; precisa de cilindrada ou muito giro e demora a encher.");
            Turbo(parts, "turbina_grande_roletada", "Turbina .70 (68 mm) Roletada", 10, 19000, 0.010f, 4.5f, 1150f, 11500f, 0.60f, true,
                "Vazão para mais de 1100 cv, eixo roletado. Precisa de cilindrada ou muito giro: em motor pequeno não enche nunca.");
            Turbo(parts, "turbina_078_bucha", "Turbina 78 mm", 11, 7000, 0.011f, 5.2f, 1500f, 15100f, 1.00f, false,
                "De bucha. ~1500 cv. Só para V8 e seis cilindros grandes: enche muito tarde e devagar.");
            Turbo(parts, "turbina_082_roletada", "Turbina 78 mm Roletada", 12, 26000, 0.011f, 5.2f, 1500f, 13500f, 0.70f, true,
                "~1500 cv. Feita para V8 e seis cilindros; em quatro cilindros só com muito giro e two-step.");
            Turbo(parts, "turbina_096_roletada", "Turbina 88 mm Roletada", 13, 34000, 0.012f, 6.0f, 1900f, 16000f, 0.80f, true,
                "~1900 cv numa turbina só. Para V8 grande no talo; enche tarde até nele.");
            Turbo(parts, "biturbo_082_roletado", "Biturbo 78 mm Roletado", 14, 52000, 0.013f, 5.2f, 3000f, 27000f, 0.70f, true,
                "Duas de 78 mm em paralelo: ~3000 cv. Só enche em motor grande de seis cilindros ou V8 com muito giro.");
            parts[parts.Count - 1].turboCount = 2;

            // ---- wastegate (só faz efeito com turbina)
            p = Part("wastegate_original", "Válvula Interna da Turbina", PartSlot.Wastegate, 0, 0, 0.001f,
                "A válvula de alívio que vem na carcaça da turbina, presa numa mola. Só turbina abaixo de 60 mm tem; e em " +
                "giro alto um pouco do escape escapa dela e a pressão sobe acima do mapa.");
            parts.Add(p);
            // Turbina de 60 mm para cima não tem válvula interna: sem wastegate externa ela vai sozinha à pressão
            // máxima. Válvula pequena para a turbina não segura pressão baixa (a largada e o mapa ficam acima do pedido).
            Wastegate(parts, "wastegate_38", "Wastegate Externa 38 mm", 1, 1500, 0.2f, 0.92f, 600f,
                "Válvula separada da turbina, para turbina de até ~600 cv: segura 0,2 bar a mais e deixa a turbina encher " +
                "8% mais rápido. Em turbina maior não segura pressão baixa.");
            Wastegate(parts, "wastegate_44", "Wastegate Externa 44 mm", 2, 2600, 0.4f, 0.86f, 900f,
                "Para turbina de até ~900 cv: 0,4 bar a mais e turbina 14% mais rápida.");
            Wastegate(parts, "wastegate_60", "Wastegate Externa 60 mm", 3, 4200, 0.6f, 0.80f, 2000f,
                "Para as turbinas grandes, que não têm válvula interna (até ~2000 cv por turbina): 0,6 bar a mais e turbina " +
                "20% mais rápida.");

            // ---- intercooler (só faz efeito com turbina)
            p = Part("intercooler_original", "Arrefecimento Original", PartSlot.Intercooler, 0, 0, 0.001f,
                "O intercooler de fábrica (nos carros turbo) ou nenhum: o ar comprimido entra quente.");
            parts.Add(p);
            // Eficiências pelo mercado: ar-ar de 55% a 65%, ar-água ~78%, com gelo ~92%.
            Intercooler(parts, "intercooler_ar_ar", "Intercooler Ar-Ar Frontal", 1, 1800, 0.55f,
                "Colmeia na frente do radiador: esfria uns 55% do calor da compressão. Ar mais frio rende mais por bar e detona menos.");
            Intercooler(parts, "intercooler_ar_ar_grande", "Intercooler Ar-Ar Grande de Competição", 2, 3200, 0.65f,
                "Colmeia grossa que ocupa a frente toda e tubos de alumínio: esfria uns 65%, sem água nem gelo para cuidar.");
            Intercooler(parts, "intercooler_ar_agua", "Intercooler Ar-Água", 3, 4200, 0.78f,
                "Trocador com água perto do motor: esfria bem (uns 78%) e responde rápido.");
            Intercooler(parts, "intercooler_gelo", "Intercooler Ar-Água com Gelo", 4, 6000, 0.92f,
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

            p = Part("cambio_dentes_retos", "Câmbio de Dentes Retos", PartSlot.Cambio, 2, 10000, 0.005f,
                "Engrenagens de dentes retos, barulhentas e fortes: 3,5× o torque e troca mais rápida.");
            Gearbox(p, 3.5f, 0.22f, false);
            parts.Add(p);

            p = Part("cambio_powershift", "Câmbio de Engate Rápido", PartSlot.Cambio, 3, 18000, 0.005f,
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

            p = Part("embreagem_reforcada", "Embreagem Reforçada (Platô de Carga Alta)", PartSlot.Embreagem, 1, 900, 0.004f,
                "Disco de aramida e platô de carga alta: ainda pega macio, mas casa mais rápido e segura um turbo leve " +
                "sem patinar nas marchas. Esquenta menos que a original.");
            p.clutchGrab = 1.1f;
            p.clutchClampPerSec = 1.8f;
            p.clutchShockMult = 1.15f;
            p.clutchCapacityX = 2.0f;
            p.clutchHeatHalfKj = 300f;
            parts.Add(p);

            p = Part("embreagem_ceramica", "Embreagem de Cerâmica + Platô Reforçado", PartSlot.Embreagem, 2, 1400, 0.005f,
                "Disco de pastilhas de cerâmica: gruda de uma vez e casa rápido. Mais força na saída e mais tranco no câmbio; " +
                "com pouco pneu faz patinar e, com pouca força, derruba o giro. Segura um turbo de rua; não tem regulagem.");
            p.clutchGrab = 1.25f;
            p.clutchClampPerSec = 3f;
            p.clutchShockMult = 1.5f;
            p.clutchCapacityX = 2.6f;
            p.clutchHeatHalfKj = 500f;
            parts.Add(p);

            p = Part("embreagem_bidisco", "Embreagem Bi-disco de Cerâmica", PartSlot.Embreagem, 3, 3200, 0.005f,
                "Dois discos de cerâmica no mesmo platô: segura 3,4× o torque do motor de fábrica e esquenta bem menos que a " +
                "de um disco. Pega como a cerâmica, sem regulagem: o degrau antes da deslizante.");
            p.clutchGrab = 1.2f;
            p.clutchClampPerSec = 2.6f;
            p.clutchShockMult = 1.4f;
            p.clutchCapacityX = 3.4f;
            p.clutchHeatHalfKj = 700f;
            parts.Add(p);

            p = Part("embreagem_multidisco", "Embreagem Multidisco Deslizante de Arrancada", PartSlot.Embreagem, 4, 9500, 0.005f,
                "Vários discos e contrapesos: a pressão base das molas decide quanto ela patina na saída e os contrapesos " +
                "apertam conforme o giro sobe, até travar. Segura bólido, mas só rende acertada para a pista (Acerto): " +
                "base demais derruba o motor, de menos ela patina e queima.");
            p.clutchSlipper = true;
            p.clutchCapacityX = 2.5f;
            p.clutchCounterweightX = 6f;
            p.clutchHeatHalfKj = 300f;
            parts.Add(p);

            // A do topo acompanha o motor do topo: V8 de nitro no talo não pode ser segurado pela embreagem.
            p = Part("embreagem_multidisco_pro", "Embreagem Multidisco Pro (Discos de Metal Sinterizado)", PartSlot.Embreagem, 5, 16000, 0.005f,
                "Mais discos, carcaça maior e contrapesos mais pesados: a mesma regulagem da multidisco, mas segura " +
                "os motores mais fortes da loja e aguenta muito mais calor antes de perder aderência.");
            p.clutchSlipper = true;
            p.clutchCapacityX = 4.0f;
            p.clutchCounterweightX = 10f;
            p.clutchHeatHalfKj = 900f;
            parts.Add(p);

            // O diferencial aberto dá às duas rodas o torque da que tem menos chão; os outros mandam o torque para a
            // roda que agarra (razão de bias: autoblocante 1,6, blocante 6, spool travado).
            p = Part("diferencial_original", "Diferencial e Semieixos Originais", PartSlot.Diferencial, 0, 0, 0.003f,
                "Diferencial aberto: quando uma roda alivia e patina, a outra fica com o mesmo pouco torque. Os semieixos " +
                "aguentam um pouco mais que o câmbio original; com câmbio reforçado, viram o elo mais fraco.");
            p.gearboxCapacityMult = 3.0f;
            parts.Add(p);

            p = Part("diferencial_reforcado", "Semieixos Reforçados", PartSlot.Diferencial, 1, 2500, 0.003f,
                "Semieixos e juntas de aço mais grosso: 4,5× o torque do câmbio original. O diferencial continua aberto.");
            p.gearboxCapacityMult = 4.5f;
            parts.Add(p);

            p = Part("diferencial_autoblocante", "Diferencial Autoblocante + Semieixos Reforçados", PartSlot.Diferencial, 2, 4800, 0.003f,
                "Discos de fricção que mandam até 1,6× o torque para a roda que agarra: a roda leve já não segura a outra, " +
                "mas no tranco da largada, com o eixo pulando, ainda escorrega. Semieixos de 4,5× o torque do câmbio original.");
            p.gearboxCapacityMult = 4.5f;
            p.diffBiasRatio = 1.6f;
            parts.Add(p);

            p = Part("diferencial_blocado", "Diferencial Blocante + Semieixos de Competição", PartSlot.Diferencial, 3, 7000, 0.003f,
                "Trava as duas rodas sob carga (só destrava na curva): a largada não escolhe roda. Semieixos de competição, " +
                "8× o torque do câmbio original.");
            p.gearboxCapacityMult = 8.0f;
            p.diffBiasRatio = 6f;
            parts.Add(p);

            p = Part("diferencial_pro_mod", "Spool Pro Mod + Semieixos de 40 Estrias", PartSlot.Diferencial, 4, 14000, 0.003f,
                "Eixo travado de vez (spool), carcaça fabricada, coroa grande e semieixos de 40 estrias: as duas rodas " +
                "sempre juntas e 12× o torque do câmbio original.");
            p.gearboxCapacityMult = 12.0f;
            p.diffBiasRatio = PhysicsConstants.SpoolBiasRatio;
            parts.Add(p);

            // ============================================================ CHASSI
            Suspension(parts, "suspensao_original", "Suspensão Original", 0, 0, 0.002f, 0f, 0.5f, false,
                "Macia e alta: o carro levanta a frente, perde tração e sofre em piso irregular.");
            Suspension(parts, "suspensao_molas_esportivas", "Molas Esportivas Rebaixadas", 1, 1800, 0.003f, 0.25f, 0.6f, false,
                "Mais baixo e mais firme: segura um pouco a transferência de peso. Os amortecedores são à parte.");
            Suspension(parts, "suspensao_rosca", "Suspensão de Rosca", 2, 4200, 0.003f, 0.55f, 0.8f, false,
                "Altura e carga reguláveis: controla a transferência de peso e copia melhor o chão.");
            Suspension(parts, "suspensao_rosca_arrancada", "Rosca de Arrancada (Molas e Coxins)", 3, 7800, 0.003f, 0.75f, 0.85f, false,
                "Molas, coxins e geometria acertados para largar, com altura e carga reguláveis. Os amortecedores são à parte.");
            Suspension(parts, "suspensao_drag", "Suspensão Drag + Wheelie Bar", 4, 12500, 0.004f, 1f, 0.9f, true,
                "Acerto de arrancada com barra anti-empinada: usa toda a transferência de peso sem virar de costas.");

            // Pneus por composto: a largura se escolhe na compra (TireSizes). Os antigos "radial fino/largo" viraram o
            // Semi-Slick (pneu_radial) e o "slick estreito" virou o slick numa largura menor (LegacyTires).
            p = Part("pneu_rua", "Pneu de Rua", PartSlot.Pneus, 0, 0, 0.004f,
                "O pneu que veio no carro. Dura muito e segura pouco: com potência, só faz fumaça.");
            p.tireType = TireType.Rua;
            p.usesCarStockCompound = true;
            Tire(p, 0.9f, 0.25f, 0.30f, 0f, 26f, 0.15f, 0.45f, 0.06f, 0.25f, 0.30f, 0.013f, 0.90f);
            parts.Add(p);

            p = Part("pneu_esportivo", "Esportivo de Rua", PartSlot.Pneus, 1, 1800, 0.008f,
                "Pneu de rua homologado de composto mole (treadwear baixo): segura bem mais que o original e vale nas " +
                "categorias de pneu de rua. Esquenta rápido e não gosta de burnout longo.");
            p.tireType = TireType.Rua;
            Tire(p, 1.22f, 0.40f, 0.31f, 0.2f, 24f, 0.22f, 0.52f, 0.10f, 0.25f, 0.28f, 0.014f, 0.88f);
            parts.Add(p);

            p = Part("pneu_radial", "Semi-Slick", PartSlot.Pneus, 2, 3800, 0.015f,
                "Radial de arrancada com banda quase lisa: bem melhor que o de rua. Na largura que você escolher, da " +
                "original até a maior que cabe na caixa de roda.");
            p.tireType = TireType.RadialSemiSlick;
            Tire(p, 1.50f, 0.60f, 0.32f, 0.2f, 16f, 0.35f, 0.65f, 0.15f, 0.25f, 0.25f, 0.016f, 0.85f);
            parts.Add(p);

            p = Part("pneu_drag_radial", "Drag Radial", PartSlot.Pneus, 3, 6400, 0.022f,
                "Radial de competição com composto mole: o melhor permitido na Turbo B (proibido na Turbo C). Gasta rápido e pede burnout.");
            p.tireType = TireType.RadialSemiSlick;
            p.dragRadial = true;
            Tire(p, 1.70f, 0.75f, 0.38f, 0.8f, 14f, 0.40f, 0.70f, 0.18f, 0.28f, 0.22f, 0.018f, 0.80f);
            parts.Add(p);

            p = Part("pneu_slick", "Slick de Arrancada", PartSlot.Pneus, 4, 7800, 0.040f,
                "Borracha pura: gruda na cola da pista como chiclete, mas precisa de burnout caprichado e gasta rápido. Em pista sem tratamento perde boa parte da vantagem. Proibido na Turbo C e na Turbo B.");
            p.tireType = TireType.Slick;
            Tire(p, 2.30f, 1.00f, 0.45f, 1f, 9f, 0.55f, 0.82f, 0.30f, 0.32f, 0.20f, 0.022f, 0.60f);
            parts.Add(p);

            p = Part("pneu_slick_pro", "Slick Pro de Parede Mole", PartSlot.Pneus, 5, 10500, 0.050f,
                "Slick de composto mais mole e parede que torce na largada: a banda assenta no chão e segura mais que o " +
                "slick comum, rodando bem vazio (com beadlock, mais ainda). Pede pista tratada e burnout no ponto; dura pouco.");
            p.tireType = TireType.Slick;
            Tire(p, 2.46f, 1.00f, 0.46f, 1f, 7f, 0.58f, 0.84f, 0.32f, 0.33f, 0.19f, 0.023f, 0.58f);
            parts.Add(p);

            // Não existe "paraquedas original": o lugar começa vazio.
            p = Part("paraquedas_arrancada", "Paraquedas de Arrancada", PartSlot.Paraquedas, 1, 3500, 0.010f,
                "Abre sozinho logo depois da linha de chegada. Obrigatório para quem passa rápido demais para parar só no freio.");
            parts.Add(p);

            AddLaterParts(parts);
            AddInstalledWeights(parts);
            return parts;
        }

        /// <summary>
        /// Peso que cada peça acrescenta ao carro em relação à original (kg). Kit turbo (turbina, coletor, downpipe
        /// e tubos) pesa de 12 a 28 kg e cresce com a turbina; um kit completo de rua pesa ~28-37 kg. O intercooler
        /// com caixa de gelo leva a água e o gelo; câmbio e diferencial Pro Mod são carcaças grandes de competição;
        /// slick e drag radial são mais pesados que o pneu de rua. A gaiola e o alívio ficam onde já estavam.
        /// Peças do cofre do motor (<see cref="PartData.weightAtEngine"/>) pesam na frente ou atrás, conforme o motor.
        /// </summary>
        private static void AddInstalledWeights(List<PartData> parts)
        {
            // id -> kg, onde: "motor", "tracao" (sobre o eixo de tração) ou a fração na frente.
            var weights = new Dictionary<string, KeyValuePair<float, object>>
            {
                { "wastegate_38", W(2f, "motor") }, { "wastegate_44", W(2.5f, "motor") }, { "wastegate_60", W(3.5f, "motor") },
                { "intercooler_ar_ar", W(10f, "motor") }, { "intercooler_ar_agua", W(14f, "motor") },
                { "intercooler_gelo", W(30f, 0.4f) },
                { "blowoff_simples", W(0.5f, "motor") }, { "blowoff_dupla", W(1f, "motor") }, { "blowoff_eletronica", W(1.5f, "motor") },
                { "bomba_alta", W(1.5f, 0.35f) }, { "bomba_dupla", W(4f, 0.35f) }, { "bomba_mecanica", W(6f, 0.35f) },
                { "bomba_mecanica_nitro", W(8f, 0.35f) },
                { "bicos_duplos_200", W(1f, "motor") }, { "bicos_duplos_350", W(1.5f, "motor") }, { "bicos_nitro", W(3f, "motor") },
                { "escape_2_5", W(-2f, "motor") }, { "escape_3", W(-2.5f, "motor") }, { "escape_aberto", W(-6f, "motor") },
                { "coletor_4x2x1", W(-3f, "motor") }, { "coletor_4x1_inox", W(-5f, "motor") },
                { "coletor_turbo_reforcado", W(2f, "motor") }, { "coletor_turbo_tubular", W(-1f, "motor") },
                { "admissao_filtro", W(0.5f, "motor") }, { "admissao_coletor_alta", W(1f, "motor") },
                { "admissao_coletor_alta_borboleta", W(1.5f, "motor") }, { "admissao_itb", W(2f, "motor") },
                { "carburador_corpo_duplo", W(0.5f, "motor") }, { "carburador_trio_40", W(3f, "motor") },
                { "carburador_quadrijet", W(2f, "motor") }, { InductionRules.ConversionId, W(2f, "motor") },
                { "bomba_450", W(2f, 0.35f) }, { "intercooler_ar_ar_grande", W(13f, "motor") },
                { "embreagem_bidisco", W(2f, "motor") }, { "bloco_cinta", W(1.5f, "motor") },
                { "ignicao_capacitiva", W(1.5f, 0.5f) },
                { "cambio_dentes_retos", W(2f, "motor") }, { "cambio_powershift", W(3f, "motor") },
                { "cambio_sequencial", W(6f, "motor") }, { "cambio_pro_mod", W(15f, "motor") },
                { "cambio_pauerglaide", W(10f, "motor") }, { "cambio_turbo_hidra", W(25f, "motor") },
                { "cambio_pauerglaide_pro", W(12f, "motor") },
                { "embreagem_multidisco", W(3f, "motor") }, { "embreagem_multidisco_pro", W(5f, "motor") },
                { "diferencial_reforcado", W(1f, "tracao") }, { "diferencial_autoblocante", W(3f, "tracao") },
                { "diferencial_blocado", W(4f, "tracao") },
                { "diferencial_pro_mod", W(15f, "tracao") },
                { "suspensao_rosca_arrancada", W(2f, 0.5f) }, { "suspensao_drag", W(10f, 0.2f) },
                { "pneu_esportivo", W(1f, "tracao") }, { "pneu_radial", W(4f, "tracao") }, { "pneu_drag_radial", W(6f, "tracao") },
                { "pneu_slick", W(12f, "tracao") }, { "pneu_slick_pro", W(13f, "tracao") },
                { "paraquedas_arrancada", W(7f, 0f) },
                { "bloco_encamisado", W(2f, "motor") }, { "bloco_competicao", W(8f, "motor") },
                { "cabecote_billet", W(2f, "motor") },
            };

            foreach (PartData p in parts)
            {
                if (p.slot == PartSlot.Turbina && !p.isFactoryMatchedTurbo)
                {
                    // A biturbo pesa o mesmo que a sob medida de 2 × 78 mm (as medidas padrão da encomenda).
                    p.weightDeltaKg = p.turboCount > 1 ? 48f : TurboKitKg(p.turboFlowCapacityCv);
                    p.weightAtEngine = true;
                    continue;
                }

                KeyValuePair<float, object> w;
                if (!weights.TryGetValue(p.id, out w)) continue;
                p.weightDeltaKg = w.Key;
                if (w.Value is string where)
                {
                    p.weightAtEngine = where == "motor";
                    p.weightOverDriveAxle = where == "tracao";
                }
                else p.weightFrontShare = (float)w.Value;
            }
        }

        private static KeyValuePair<float, object> W(float kg, object where)
        {
            return new KeyValuePair<float, object>(kg, where);
        }

        /// <summary>Peso do kit de uma turbina (turbina, coletor, downpipe, tubos) pela vazão: ~13 kg a 28 kg.</summary>
        public static float TurboKitKg(float flowCv)
        {
            return Mathf.Round(10f + 0.009f * flowCv);
        }

        /// <summary>
        /// As peças acrescentadas depois da divisão por componente: volante, polias, cárter, bomba de óleo,
        /// ignição, nitro, água-metanol, blow-off, câmbios automáticos e conversor, cardã, rodas, pneus da
        /// frente, barras de tração, amortecedores, gaiola, alívio de peso e lastro. Cada lugar tem a sua
        /// "original" (ou "sem") de nível 0, que o carro de fábrica e os saves antigos já trazem.
        /// </summary>
        private static void AddLaterParts(List<PartData> parts)
        {
            PartData p;

            // ============================================================ VOLANTE
            p = Part("volante_original", "Volante Original", PartSlot.Volante, 0, 0, 0f,
                "Volante de ferro fundido de fábrica: guarda energia, segura o giro na saída e demora para subir e descer de giro.");
            parts.Add(p);
            p = Part("volante_aliviado", "Volante Aliviado", PartSlot.Volante, 1, 900, 0f,
                "Volante original torneado: o motor sobe de giro mais rápido nas marchas baixas. Na largada o giro cai um pouco mais.");
            p.flywheelInertiaMult = 0.75f;
            Weight(p, -3f, 0.5f, 0f);
            parts.Add(p);
            p = Part("volante_aco_leve", "Volante de Aço Leve", PartSlot.Volante, 2, 1800, 0f,
                "Volante de aço forjado e usinado, bem mais leve: a 1ª e a 2ª ficam mais rápidas, mas a embreagem precisa " +
                "segurar o giro na saída sem a ajuda do peso.");
            p.flywheelInertiaMult = 0.55f;
            Weight(p, -5f, 0.5f, 0f);
            parts.Add(p);
            p = Part("volante_aluminio", "Volante de Alumínio", PartSlot.Volante, 3, 3200, 0f,
                "Volante de alumínio com face de atrito de aço: quase nada de inércia. O motor sobe como moto; com embreagem " +
                "fraca ou largada baixa, o carro morre na saída.");
            p.flywheelInertiaMult = 0.38f;
            Weight(p, -7f, 0.5f, 0f);
            parts.Add(p);

            // ============================================================ POLIAS
            p = Part("polias_originais", "Polias e Acessórios Originais", PartSlot.Polias, 0, 0, 0f,
                "Alternador, bomba d'água, direção hidráulica e ar-condicionado tocados pelo motor: comem alguns cavalos.");
            parts.Add(p);
            p = Part("polias_aliviadas", "Polias Aliviadas de Alumínio", PartSlot.Polias, 1, 700, 0f,
                "Polias menores e leves: os acessórios giram mais devagar e roubam menos (cerca de 1,5% a mais no volante).");
            p.accessoryPowerMult = 1.015f;
            Weight(p, -2f, 0.5f, 0f);
            parts.Add(p);
            p = Part("polias_sem_acessorios", "Polias Aliviadas sem Ar e sem Direção Hidráulica", PartSlot.Polias, 2, 1500, 0f,
                "Tira o compressor do ar e a bomba da direção: cerca de 3% a mais no volante e 14 kg a menos no cofre.");
            p.accessoryPowerMult = 1.03f;
            Weight(p, -14f, 0.5f, 0f);
            parts.Add(p);
            p = Part("polias_bomba_eletrica", "Bomba d'Água Elétrica e Sem Alternador", PartSlot.Polias, 3, 2600, 0f,
                "Só a correia do virabrequim fica: bomba d'água elétrica e bateria carregada antes de cada puxada. " +
                "Cerca de 4,5% a mais no volante.");
            p.accessoryPowerMult = 1.045f;
            Weight(p, -16f, 0.5f, 0f);
            parts.Add(p);

            // ======================================================== LUBRIFICAÇÃO
            // Cárter e bomba de óleo num componente só (eram dois até a revisão da escada de peças): o cárter
            // diz quanta aceleração o óleo aguenta no pescador; a bomba libera giro e, com estágios de retorno,
            // faz vácuo no cárter. O cárter seco já vem com a bomba que ele precisa.
            p = Part("carter_original", "Cárter e Bomba de Óleo Originais", PartSlot.Carter, 0, 0, 0f,
                "Cárter raso e bomba interna de fábrica: numa largada forte (acima de ~1,1 g) o óleo corre para trás e o " +
                "pescador puxa ar; muito acima do giro de fábrica a bomba cavita e a pressão cai.");
            p.oilControlG = 1.1f;
            parts.Add(p);
            p = Part("carter_defletor", "Cárter com Defletores", PartSlot.Carter, 1, 900, 0f,
                "Chapas internas que seguram o óleo em volta do pescador: aguenta largadas de radial (~1,6 g). " +
                "A bomba continua a original.");
            p.oilControlG = 1.6f;
            parts.Add(p);
            p = Part("carter_arrancada", "Cárter de Arrancada + Bomba de Alto Volume", PartSlot.Carter, 2, 2800, 0f,
                "Mais fundo, com portinholas que só deixam o óleo voltar para o pescador (~2,4 g), e bomba de alto " +
                "volume: pressão firme em qualquer giro.");
            p.oilControlG = 2.4f;
            p.oilPumpStages = 1;
            Weight(p, 3f, 0.5f, 0f);
            parts.Add(p);
            p = Part("lubrificacao_externa", "Cárter de Arrancada + Bomba Externa de 2 Estágios", PartSlot.Carter, 3, 4200, 0f,
                "Bomba externa tocada por correia, com um estágio de pressão e um de retorno: já faz um pouco de vácuo " +
                "no cárter, os anéis selam melhor e o motor rende um tico a mais.");
            p.oilControlG = 2.4f;
            p.oilPumpStages = 2;
            Weight(p, 5f, 0.5f, 0f);
            parts.Add(p);
            p = Part("carter_seco", "Cárter Seco de 3 Estágios", PartSlot.Carter, 4, 8500, 0f,
                "O óleo fica num tanque fora do motor e a bomba de 3 estágios o devolve: nunca falta óleo, o motor desce " +
                "no cofre e o vácuo no cárter rende alguns cavalos.");
            p.oilControlG = 4.5f;
            p.drySump = true;
            p.oilPumpStages = 3;
            Weight(p, 8f, 0.5f, -10f);
            parts.Add(p);
            p = Part("carter_seco_5", "Cárter Seco de 5 Estágios", PartSlot.Carter, 5, 12500, 0f,
                "Cárter seco com um estágio de pressão e quatro de retorno, um por par de cilindros: o máximo de vácuo " +
                "e o óleo sempre limpo de ar.");
            p.oilControlG = 4.5f;
            p.drySump = true;
            p.oilPumpStages = 5;
            Weight(p, 10f, 0.5f, -10f);
            parts.Add(p);

            // O lugar da bomba de óleo ficou só para os saves e carros antigos: não aparece mais na oficina.
            p = Part("bomba_oleo_original", "Bomba de Óleo Interna Original", PartSlot.BombaOleo, 0, 0, 0f,
                "Faz parte da lubrificação (veja Lubrificação).");
            parts.Add(p);

            // ============================================================ IGNIÇÃO
            p = Part("ignicao_original", "Ignição Original", PartSlot.Ignicao, 0, 0, 0f,
                "Bobina, cabos e velas de fábrica: com muita pressão no cilindro (turbo alto ou nitro) a faísca não salta " +
                "e o motor falha. Aguenta a pressão de fábrica (ou ~1 bar no carro aspirado).");
            parts.Add(p);
            Ignition(parts, "ignicao_velas_cabos", "Velas Frias e Cabos de Silicone", 1, 600, 1.8f, 0.5f,
                "Velas um grau mais frias e cabos de baixa resistência: a faísca aguenta ~1,8 bar e a vela fria detona menos.");
            Ignition(parts, "ignicao_bobinas_individuais", "Bobinas Individuais e Velas Frias", 2, 2200, 3.5f, 1f,
                "Uma bobina por cilindro, encostada na vela: faísca forte até ~3,5 bar de carga no cilindro.");
            Ignition(parts, "ignicao_capacitiva", "Ignição Capacitiva de Competição", 3, 4800, 9f, 1f,
                "Descarga capacitiva com várias faíscas por ciclo: acende qualquer coisa que caiba no cilindro, " +
                "pressão de bólido ou nitro grande.");

            // ============================================================== NITRO
            p = Part("nitro_sem", "Sem Nitro", PartSlot.Nitro, 0, 0, 0f, "Nenhum kit de óxido nitroso instalado.");
            parts.Add(p);
            Nitro(parts, "nitro_seco_75", "Kit de Nitro Seco 75 cv", 1, 2800, 75f, false, 3000f, 60, 8f,
                "Só o nitro entra pela admissão: o combustível a mais vem dos bicos, que precisam ter vazão sobrando. " +
                "Proibido na aspirada, na Turbo C e na Turbo B.");
            Nitro(parts, "nitro_molhado_150", "Kit de Nitro Molhado 150 cv", 2, 4800, 150f, true, 3000f, 110, 10f,
                "O kit injeta nitro e combustível juntos: não depende dos bicos. Ponto e pressão precisam de folga para " +
                "não detonar. Proibido na aspirada, na Turbo C e na Turbo B.");
            Nitro(parts, "nitro_placa_250", "Nitro de Placa 250 cv", 3, 7800, 250f, true, 3500f, 180, 12f,
                "Placa entre o coletor e o corpo de borboleta: muito nitro bem distribuído. Pede miolo forte e ignição boa.");
            Nitro(parts, "nitro_fogger_400", "Nitro Direto 400 cv (Bico por Cilindro)", 4, 13500, 400f, true, 4000f, 300, 16f,
                "Um bico de nitro em cada cilindro: a maior dose da loja. Coisa de bólido da Turbo A.");

            // ======================================================== ÁGUA-METANOL
            p = Part("agua_metanol_sem", "Sem Água-Metanol", PartSlot.AguaMetanol, 0, 0, 0f, "Nenhuma injeção de água e metanol.");
            parts.Add(p);
            WaterMeth(parts, "agua_metanol_simples", "Água-Metanol de 1 Bico", 1, 1600, 0.20f, 0.25f, 6f,
                "Um bico antes da borboleta, ligado pela pressão do turbo: esfria o ar e alivia a detonação. " +
                "Só trabalha com turbo; rende mais na gasolina do que no álcool, que já é frio.");
            WaterMeth(parts, "agua_metanol_progressivo", "Água-Metanol Progressivo de 2 Estágios", 2, 3200, 0.32f, 0.40f, 7f,
                "Controlador que aumenta a vazão com a pressão: muito mais folga de ponto e de pressão.");
            WaterMeth(parts, "agua_metanol_competicao", "Água-Metanol de Competição (Bico por Cilindro)", 3, 5200, 0.42f, 0.55f, 8f,
                "Um bico em cada cilindro e bomba de alta pressão: o máximo de ar frio e de folga de detonação.");

            // ============================================================ BLOW-OFF
            p = Part("blowoff_sem", "Sem Blow-off (ou a de Fábrica)", PartSlot.BlowOff, 0, 0, 0f,
                "Sem válvula de alívio, a pressão volta contra o compressor na troca: a turbina engasga, perde rotação e " +
                "demora a encher de novo (o turbo de fábrica tem uma válvula de recirculação fraca).");
            parts.Add(p);
            BlowOff(parts, "blowoff_simples", "Blow-off de Alívio Simples", 1, 600, 0.45f,
                "Abre quando a borboleta fecha: a turbina continua girando na troca e volta a encher mais rápido.");
            BlowOff(parts, "blowoff_dupla", "Blow-off Dupla de Competição", 2, 1400, 0.65f,
                "Duas válvulas grandes: alivia a pressão na hora certa, sem engasgo e sem perder rotação da turbina.");
            BlowOff(parts, "blowoff_eletronica", "Blow-off de Pistão com Controle Eletrônico", 3, 3200, 0.85f,
                "A injeção abre e fecha a válvula pelo sinal da troca: a pressão quase não cai entre as marchas.");

            // ================================================ CÂMBIOS AUTOMÁTICOS
            Automatic(parts, "cambio_pauerglaide", "Câmbio Automático Pauerglaide (2 Marchas)", 3, 9500, 4f, 0.05f,
                new[] { 1.76f, 1.00f },
                "O automático de 2 marchas da arrancada americana: leve, simples e com uma troca só. Conversor no lugar " +
                "da embreagem, trava no pedal (transbrake) na largada e trocas sem tirar o pé. Só tração traseira.");
            Automatic(parts, "cambio_turbo_hidra", "Câmbio Automático Turbo-Hidra 400 (3 Marchas)", 3, 8500, 5f, 0.08f,
                new[] { 2.48f, 1.48f, 1.00f },
                "O automático de 3 marchas mais forte de rua: primeira curta para carro pesado e trocas firmes sem tirar o pé. " +
                "Só tração traseira.");
            Automatic(parts, "cambio_pauerglaide_pro", "Pauerglaide de Competição (Carcaça e Eixos Especiais)", 5, 26000, 10f, 0.04f,
                new[] { 1.76f, 1.00f },
                "Carcaça reforçada, planetárias de aço especial e eixo de entrada de competição: o automático dos " +
                "motores mais fortes da loja. Só tração traseira.");

            // ============================================================ CONVERSOR
            Converter(parts, "conversor_original", "Conversor de Torque Original (Estol 2.400 rpm)", 0, 0, 2400f, 2.2f,
                "Só trabalha com câmbio automático. Conversor de rua apertado: na largada o motor não passa de ~2.400 rpm " +
                "com tudo, e a turbina demora a encher.");
            Converter(parts, "conversor_3500", "Conversor de Estol 3.500 rpm", 1, 2400, 3500f, 2.1f,
                "Só trabalha com câmbio automático. Mais solto: o motor larga mais cheio.");
            Converter(parts, "conversor_4500", "Conversor de Estol 4.500 rpm", 2, 3600, 4500f, 2.0f,
                "Só trabalha com câmbio automático. Estol de arrancada para turbo de rua: larga com a turbina cheia.");
            Converter(parts, "conversor_5500", "Conversor de Estol 5.500 rpm (Arrancada)", 3, 5200, 5500f, 1.9f,
                "Só trabalha com câmbio automático. Bem solto: larga no meio da faixa de potência; patina mais em cima.");
            Converter(parts, "conversor_6500", "Conversor de Estol 6.500 rpm (Competição)", 4, 7400, 6500f, 1.8f,
                "Só trabalha com câmbio automático. Para motor bravo de giro alto e turbina grande.");

            // ============================================================== CARDÃ
            Driveshaft(parts, "cardan_original", "Cardã Original", 0, 0, 4f, 1f, 0f,
                "Tubo de aço e cruzetas de fábrica (só existe na tração traseira e integral): aguenta um pouco mais que o câmbio original.");
            Driveshaft(parts, "cardan_reforcado", "Cardã de Aço Reforçado", 1, 1800, 6.5f, 1.1f, 1f,
                "Tubo mais grosso e cruzetas maiores: aguenta bem mais, mas pesa um pouco mais para girar.");
            Driveshaft(parts, "cardan_aluminio", "Cardã de Alumínio", 2, 3200, 8f, 0.6f, -3f,
                "Tubo grosso de alumínio: forte e leve para girar.");
            Driveshaft(parts, "cardan_carbono", "Cardã de Fibra de Carbono", 3, 6800, 13f, 0.4f, -5f,
                "Fibra de carbono com pontas de aço: o mais forte e o mais leve. Se quebrar, desfia em vez de chicotear.");

            // ============================================================== RODAS
            p = Part("rodas_originais", "Rodas Originais", PartSlot.Rodas, 0, 0, 0f, "As rodas que vieram no carro.");
            parts.Add(p);
            Wheels(parts, "rodas_liga_leve", "Rodas de Liga Leve de Arrancada", 1, 2600, 0.8f, -8f, false,
                "Rodas leves de aro fino: menos peso e menos inércia nas quatro rodas.");
            Wheels(parts, "rodas_forjadas", "Rodas Forjadas", 2, 5200, 0.65f, -14f, false,
                "Forjadas e usinadas: as mais leves para girar.");
            Wheels(parts, "rodas_beadlock", "Rodas Forjadas com Beadlock", 3, 7400, 0.72f, -11f, true,
                "O anel do beadlock prende o pneu no aro: dá para rodar com bem menos pressão sem o pneu girar no aro " +
                "(mais área de contato, mais tração). O anel pesa um pouco.");

            // ========================================================== PNEUS DA FRENTE
            p = Part("pneu_dianteiro_original", "Pneus da Frente Originais", PartSlot.PneusDianteiros, 0, 0, 0f,
                "Os pneus da frente que vieram no carro. Na tração dianteira os de tração são os da frente (veja Pneus).");
            parts.Add(p);
            FrontTires(parts, "pneu_dianteiro_estreito", "Pneus da Frente Estreitos (Skinny)", 1, 1400, 0.6f, 0.6f, -6f,
                "Pneus finos e leves na frente: rolam com menos atrito e pesam menos para girar. Só na tração traseira.");
            FrontTires(parts, "pneu_dianteiro_competicao", "Skinny de Competição com Rodas de Magnésio", 2, 3600, 0.45f, 0.4f, -10f,
                "O conjunto de frente mais leve que existe: quase não rouba nada. Só na tração traseira.");

            // ========================================================= BARRAS DE TRAÇÃO
            p = Part("barras_originais", "Suspensão Traseira Original (Sem Barras)", PartSlot.BarrasTracao, 0, 0, 0f,
                "Sem barras: com pneu que agarra, na largada o eixo torce e pula (wheel hop), a força chega aos pneus aos " +
                "trancos e uma roda alivia (pior ainda com diferencial aberto).");
            parts.Add(p);
            p = Part("barras_tracao", "Barras de Tração", PartSlot.BarrasTracao, 1, 1200, 0f,
                "Barras que seguram o eixo (ou o motor, na tração dianteira) na largada: menos pulo de roda e mais tração.");
            p.tractionControlBonus = 0.08f;
            p.launchHopControl = 0.6f;
            Weight(p, 4f, 0.3f, 0f);
            parts.Add(p);
            p = Part("four_link", "Four-Link de Arrancada", PartSlot.BarrasTracao, 2, 4800, 0f,
                "Quatro braços reguláveis no eixo traseiro: o anti-squat (o quanto o eixo empurra a traseira para cima " +
                "na largada) fica no Acerto. Só tração traseira e integral.");
            p.tractionControlBonus = 0.14f;
            p.launchHopControl = 0.85f;
            p.adjustableAntiSquat = true;
            Weight(p, 6f, 0.1f, 0f);
            parts.Add(p);
            p = Part("four_link_competicao", "Four-Link de Competição em Cromo-Molibdênio", PartSlot.BarrasTracao, 3, 8600, 0f,
                "Braços de cromo-molibdênio com rótulas e barra Panhard: o melhor controle do eixo, com anti-squat regulável. " +
                "Só tração traseira e integral.");
            p.tractionControlBonus = 0.2f;
            p.launchHopControl = 1f;
            p.adjustableAntiSquat = true;
            Weight(p, 3f, 0.1f, 0f);
            parts.Add(p);

            // ========================================================== AMORTECEDORES
            p = Part("amortecedores_originais", "Amortecedores Originais", PartSlot.Amortecedores, 0, 0, 0.002f,
                "Amortecedores de rua, sem regulagem: a frente sobe e desce como quer na largada.");
            p.bumpCompliance = 0f;
            parts.Add(p);
            Dampers(parts, "amortecedores_esportivos", "Amortecedores Esportivos Pressurizados", 1, 1400, 0.04f, 0f, false, 0.3f,
                "Mais firmes e sem regulagem: o carro balança menos, copia melhor o piso e a largada assenta mais rápido.");
            Dampers(parts, "amortecedores_arrancada", "Amortecedores de Arrancada Reguláveis", 2, 4200, 0.05f, 0.6f, true, 0.6f,
                "Extensão da frente e compressão de trás reguláveis no Acerto: a frente solta joga peso para trás, a traseira " +
                "firme bate o pneu no chão. Na tração dianteira é o contrário.");
            Dampers(parts, "amortecedores_duplo", "Amortecedores Duplo-Reguláveis de Competição", 3, 7800, 0.06f, 1f, true, 0.8f,
                "Os mesmos ajustes com o dobro de alcance: acerto fino para cada pista.");

            // ============================================================== GAIOLA
            p = Part("gaiola_sem", "Sem Gaiola", PartSlot.Gaiola, 0, 0, 0f,
                "Monobloco de fábrica: com muita potência ele torce e perde tração. Nas pistas oficiais, abaixo de 11,5 s " +
                "nos 402 m (7,35 s nos 201 m) a gaiola é obrigatória.");
            parts.Add(p);
            Cage(parts, "santo_antonio", "Santo Antônio de 4 Pontos", 1, 1800, 1, 0.35f, 14f, 6f,
                "Arco atrás dos bancos: vale até 10,0 s nos 402 m (6,4 s nos 201 m) e endurece um pouco o monobloco.");
            Cage(parts, "gaiola_6_pontos", "Gaiola de 6 Pontos", 2, 4200, 2, 0.7f, 28f, 10f,
                "Arco principal, arco do para-brisa e barras de porta: vale até 8,5 s nos 402 m (5,5 s nos 201 m).");
            Cage(parts, "gaiola_completa_aco", "Gaiola Completa de Aço Carbono", 3, 6800, 3, 0.95f, 62f, 14f,
                "Gaiola soldada em todo o carro: vale para qualquer tempo e deixa o monobloco rígido. Pesada.");
            Cage(parts, "gaiola_completa_cromo", "Gaiola Completa em Cromo-Molibdênio (Homologada)", 4, 9800, 3, 1f, 46f, 12f,
                "A mesma gaiola completa em tubo de cromo-molibdênio: mais rígida e bem mais leve.");

            // ======================================================== ALÍVIO DE PESO
            p = Part("alivio_sem", "Carroceria Original", PartSlot.Alivio, 0, 0, 0f, "Interior completo, vidros e chapas de fábrica.");
            parts.Add(p);
            Relief(parts, "alivio_estagio1", "Alívio Estágio 1 (Interior)", 1, 1500, -0.05f, 0.35f, -6f,
                "Sem banco de trás, carpete, forros, som e isolamento: 5% mais leve.");
            Relief(parts, "alivio_estagio2", "Alívio Estágio 2 (Interior, Capô e Vidros)", 2, 5200, -0.10f, 0.55f, -14f,
                "O estágio 1, capô de fibra e vidros de policarbonato: 10% mais leve e o centro de gravidade mais baixo.");
            Relief(parts, "alivio_estagio3", "Alívio Estágio 3 (Carroceria em Fibra)", 3, 12500, -0.165f, 0.5f, -26f,
                "Portas, para-lamas, teto e tampas de fibra, vidros de policarbonato e interior pelado: 16,5% mais leve. " +
                "Cuidado com o peso mínimo da categoria (dá para voltar com lastro).");

            // ============================================================== LASTRO
            p = Part("lastro_sem", "Sem Lastro (Bateria no Lugar)", PartSlot.Lastro, 0, 0, 0f,
                "Bateria no cofre e nenhum peso a mais.");
            parts.Add(p);
            Ballast(parts, "bateria_traseira", "Bateria Realocada para o Eixo de Tração", 1, 500, 3f,
                "A bateria (~16 kg) vai para cima do eixo de tração: na tração traseira, sai da frente e vai para o porta-malas. " +
                "Na dianteira ela já está no lugar certo.");
            Ballast(parts, "lastro_25", "Bateria Realocada e Lastro de 25 kg", 2, 800, 28f,
                "Bateria e 25 kg de chumbo parafusados sobre o eixo de tração: mais peso onde o pneu precisa.");
            Ballast(parts, "lastro_50", "Bateria Realocada e Lastro de 50 kg", 3, 1000, 53f,
                "Bateria e 50 kg de chumbo sobre o eixo de tração: para carro aliviado que ficou leve demais na traseira " +
                "(ou abaixo do peso mínimo da categoria).");
            Ballast(parts, "lastro_100", "Bateria Realocada e Lastro de 100 kg", 4, 1300, 103f,
                "Bateria e 100 kg de chumbo sobre o eixo de tração.");
        }

        private static void Weight(PartData p, float kg, float frontShare, float cgMm)
        {
            p.weightDeltaKg = kg;
            p.weightFrontShare = frontShare;
            p.cgHeightDeltaMm = cgMm;
        }

        private static void Ignition(List<PartData> parts, string id, string name, int tier, int price, float maxLoadBar,
            float knockReliefDeg, string description)
        {
            PartData p = Part(id, name, PartSlot.Ignicao, tier, price, 0f, description);
            p.ignitionMaxLoadBar = maxLoadBar;
            p.ignitionKnockReliefDeg = knockReliefDeg;
            parts.Add(p);
        }

        private static void Nitro(List<PartData> parts, string id, string name, int tier, int price, float shotCv, bool wet,
            float minRpm, int refill, float kg, string description)
        {
            PartData p = Part(id, name, PartSlot.Nitro, tier, price, 0f, description);
            p.nitroShotCv = shotCv;
            p.nitroWet = wet;
            p.nitroMinRpm = minRpm;
            p.nitroRefillBRL = refill;
            Weight(p, kg, 0.2f, 0f);
            parts.Add(p);
        }

        private static void WaterMeth(List<PartData> parts, string id, string name, int tier, int price, float knockRelief,
            float cooling, float kg, string description)
        {
            PartData p = Part(id, name, PartSlot.AguaMetanol, tier, price, 0f, description);
            p.waterMethKnockRelief = knockRelief;
            p.waterMethCooling = cooling;
            Weight(p, kg, 0.3f, 0f);
            parts.Add(p);
        }

        private static void BlowOff(List<PartData> parts, string id, string name, int tier, int price, float retention,
            string description)
        {
            PartData p = Part(id, name, PartSlot.BlowOff, tier, price, 0f, description);
            p.blowOffRetention = retention;
            parts.Add(p);
        }

        private static void Automatic(List<PartData> parts, string id, string name, int tier, int price, float capacity,
            float shiftTimeSec, float[] ratios, string description)
        {
            PartData p = Part(id, name, PartSlot.Cambio, tier, price, 0.004f, description);
            Gearbox(p, capacity, shiftTimeSec, true);
            p.isAutomatic = true;
            p.automaticGearRatios = ratios;
            parts.Add(p);
        }

        private static void Converter(List<PartData> parts, string id, string name, int tier, int price, float stallRpm,
            float torqueRatio, string description)
        {
            PartData p = Part(id, name, PartSlot.Conversor, tier, price, 0f, description);
            p.converterStallRpm = stallRpm;
            p.converterStallTorqueRatio = torqueRatio;
            parts.Add(p);
        }

        private static void Driveshaft(List<PartData> parts, string id, string name, int tier, int price, float capacity,
            float inertiaMult, float kg, string description)
        {
            PartData p = Part(id, name, PartSlot.Cardan, tier, price, 0.002f, description);
            p.gearboxCapacityMult = capacity;
            p.rotatingInertiaMult = inertiaMult;
            Weight(p, kg, 0.5f, 0f);
            parts.Add(p);
        }

        private static void Wheels(List<PartData> parts, string id, string name, int tier, int price, float inertiaMult,
            float kg, bool beadlock, string description)
        {
            PartData p = Part(id, name, PartSlot.Rodas, tier, price, 0f, description);
            p.rotatingInertiaMult = inertiaMult;
            p.beadlock = beadlock;
            Weight(p, kg, 0.5f, 0f);
            parts.Add(p);
        }

        private static void FrontTires(List<PartData> parts, string id, string name, int tier, int price, float rollingMult,
            float inertiaMult, float kg, string description)
        {
            PartData p = Part(id, name, PartSlot.PneusDianteiros, tier, price, 0.003f, description);
            p.frontRollingMult = rollingMult;
            p.rotatingInertiaMult = inertiaMult;
            Weight(p, kg, 1f, 0f);
            parts.Add(p);
        }

        private static void Dampers(List<PartData> parts, string id, string name, int tier, int price, float controlBonus,
            float range, bool adjustable, float launchControl, string description)
        {
            PartData p = Part(id, name, PartSlot.Amortecedores, tier, price, 0.002f, description);
            p.tractionControlBonus = controlBonus;
            p.damperLaunchControl = launchControl;
            p.damperRange = range;
            p.adjustableDampers = adjustable;
            p.bumpCompliance = 0.05f + 0.05f * tier;
            parts.Add(p);
        }

        private static void Cage(List<PartData> parts, string id, string name, int tier, int price, int level, float stiffness,
            float kg, float cgMm, string description)
        {
            PartData p = Part(id, name, PartSlot.Gaiola, tier, price, 0f, description);
            p.cageLevel = level;
            p.chassisStiffness = stiffness;
            Weight(p, kg, 0.45f, cgMm);
            parts.Add(p);
        }

        private static void Relief(List<PartData> parts, string id, string name, int tier, int price, float fraction,
            float frontShare, float cgMm, string description)
        {
            PartData p = Part(id, name, PartSlot.Alivio, tier, price, 0f, description);
            p.curbWeightDeltaFraction = fraction;
            p.weightFrontShare = frontShare;
            p.cgHeightDeltaMm = cgMm;
            parts.Add(p);
        }

        private static void Ballast(List<PartData> parts, string id, string name, int tier, int price, float kg, string description)
        {
            PartData p = Part(id, name, PartSlot.Lastro, tier, price, 0f, description);
            p.weightDeltaKg = kg;
            p.weightOverDriveAxle = true;
            p.weightMovedToDriveAxleKg = 16f;
            p.cgHeightDeltaMm = -0.1f * kg;
            parts.Add(p);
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
            { "cambio_engate_rapido", new[] { "cambio_powershift", "diferencial_reforcado" } },
            // Revisão da escada de peças: a bomba de óleo externa passou a fazer parte da lubrificação.
            { "bomba_oleo_externa_1", new[] { "carter_arrancada" } },
            { "bomba_oleo_externa_2", new[] { "lubrificacao_externa" } },
            { "bomba_oleo_externa_3", new[] { "carter_seco" } },
            { "bomba_oleo_externa_4", new[] { "carter_seco" } },
            { "bomba_oleo_externa_5", new[] { "carter_seco_5" } },
            // Opção C: o coletor de escape virou um componente; os pneus passaram a ser só o composto (a largura
            // equivalente sai de LegacyTires).
            { "escape_dimensionado_3", new[] { "escape_3", "coletor_4x1_inox" } },
            { "pneu_radial_largo", new[] { "pneu_radial" } },
            { "pneu_slick_estreito", new[] { "pneu_slick" } }
        };

        /// <summary>
        /// Pneus que saíram (o composto ficou, a largura virou escolha da compra): o pneu que fica no lugar e a
        /// fração da largura (entre a original e a caixa de roda do carro) em que o antigo vinha. Com a medida
        /// no ID ("pneu_radial_largo~w:225"), vale a medida.
        /// </summary>
        public static readonly Dictionary<string, KeyValuePair<string, float>> LegacyTires =
            new Dictionary<string, KeyValuePair<string, float>>
            {
                { "pneu_radial_largo", new KeyValuePair<string, float>("pneu_radial", 0.8f) },
                { "pneu_slick_estreito", new KeyValuePair<string, float>("pneu_slick", 0.6f) }
            };

        /// <summary>
        /// Versão da lista de peças. Sobe quando uma peça sai ou baixa de preço: o save de uma versão mais antiga
        /// recebe a diferença de volta em dinheiro ao abrir (<see cref="RevisedPrices"/>).
        /// </summary>
        public const int CatalogVersion = 2;

        /// <summary>
        /// Preço base antigo (R$) das peças que saíram ou baixaram de preço na versão 2 da lista, e das que
        /// passaram a incluir outra (cárter que agora traz a bomba de óleo). Usado só para o reembolso.
        /// </summary>
        public static readonly Dictionary<string, int> RevisedPrices = new Dictionary<string, int>
        {
            { "bomba_oleo_externa_1", 1800 }, { "bomba_oleo_externa_2", 3200 }, { "bomba_oleo_externa_3", 4400 },
            { "bomba_oleo_externa_4", 5600 }, { "bomba_oleo_externa_5", 7000 },
            { "carter_defletor", 900 }, { "carter_arrancada", 2200 }, { "carter_seco", 5500 },
            { "embreagem_reforcada", 1600 }, { "embreagem_ceramica", 2800 },
            { "cambio_dentes_retos", 15000 }, { "cambio_powershift", 23500 },
            { "junta_mls", 1400 }, { "bloco_competicao", 18000 }, { "escape_aberto", 1800 },
            { "turbina_pequena", 3800 }, { "turbina_048", 5600 }, { "turbina_media", 7500 }, { "turbina_057", 10500 },
            // Opção C, frente das peças novas.
            { "escape_dimensionado_3", 3000 }, { "escape_2_5", 1200 },
            { "pneu_radial_largo", 4600 }, { "pneu_slick_estreito", 6900 }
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
            // Manual da FuelTech: consumo 0,5 no aspirado e 0,6 com turbo, 80% de abertura; etanol 1,4× e metanol 2,1×.
            float fourCylCv = lbPerHour * perCylinder * 4f * PartData.CvPerInjectorLbPerHour;
            int turboCv = Mathf.RoundToInt(fourCylCv / 1.2f / 10f) * 10;
            string desc = perCylinder > 2
                ? perCylinder + " bicos de " + lbPerHour.ToString("0") + " lb por cilindro com bomba mecânica: vazão para nitrometano (~" +
                  Mathf.RoundToInt(fourCylCv / 10f) * 10 + " cv na gasolina num quatro cilindros)."
                : perCylinder > 1
                ? "Dois bicos de " + lbPerHour.ToString("0") + " lb por cilindro: vazão para metanol e nitro (~" +
                  Mathf.RoundToInt(fourCylCv / 10f) * 10 + " cv na gasolina num quatro cilindros aspirado, ~" + turboCv +
                  " com turbo; no metanol, ÷ 2,1)."
                : "Bicos de " + lbPerHour.ToString("0") + " lb/h: ~" + Mathf.RoundToInt(fourCylCv / 10f) * 10 +
                  " cv na gasolina num quatro cilindros aspirado, ~" + turboCv + " com turbo (o dobro num V8). O etanol " +
                  "pede 1,4× a vazão e o metanol 2,1×.";
            PartData p = Part(id, name, PartSlot.Bicos, tier, price, 0.002f, desc);
            p.injectorLbPerHour = lbPerHour;
            p.injectorsPerCylinder = perCylinder;
            parts.Add(p);
        }

        private static void Turbo(List<PartData> parts, string id, string name, int tier, int price, float wear,
            float maxBoostBar, float flowCv, float fullSpoolFlow, float spoolTimeSec, bool ballBearing, string description)
        {
            PartData p = Part(id, name, PartSlot.Turbina, tier, price, wear, description);
            p.turboMaxBoostBar = maxBoostBar;
            p.turboFlowCapacityCv = flowCv;
            p.turboFullSpoolFlow = fullSpoolFlow;
            p.turboSpoolTimeSec = spoolTimeSec;
            p.turboShaft = ballBearing ? 1 : 0;
            parts.Add(p);
        }

        private static void Wastegate(List<PartData> parts, string id, string name, int tier, int price,
            float extraBoostBar, float spoolTimeMult, float valveCv, string description)
        {
            PartData p = Part(id, name, PartSlot.Wastegate, tier, price, 0.002f, description);
            p.wastegateExtraBoostBar = extraBoostBar;
            p.spoolTimeMult = spoolTimeMult;
            p.wastegateValveCv = valveCv;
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
                "Racha clandestino de madrugada. Asfalto sujo e ondulado, sem cola, sem categoria e sem área de escape decente.",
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
