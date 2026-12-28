using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using RachaBrasil.Audio;
using RachaBrasil.Career;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Physics;

static class Dados
{
    static GameDatabase db;
    static TrackData velo;

    static CarBuild B(string car, params string[] parts)
    {
        CarBuild b = CarBuild.CreateStock(db.GetCar(car), db);
        foreach (string id in parts)
        {
            // carro carburado: a injeção programável pede antes a conversão
            if (id == "modulo_ft300" && b.car.carbureted) b.Install(db.GetPart(InductionRules.ConversionId));
            PartData p = db.GetPart(id) ?? throw new Exception("peça " + id);
            if (!b.Install(p)) throw new Exception("não monta " + id);
        }
        return b;
    }

    static void Linha(string nome, CarBuild b, RaceDistance d, bool avisos = false)
    {
        PerformanceSummary s = CarPhysicsCalculator.Evaluate(b, velo, d);
        RunResult r = s.predictedRun;
        Console.WriteLine($"{nome,-46} {(d == RaceDistance.M201 ? 201 : 402)} m  {s.dyno.peakPowerCv,5:0} cv {s.dyno.peakTorqueKgfm,5:0.0} kgfm  60 pés {r.time60ft:0.00}  {r.elapsedTime:0.00} s  {r.trapSpeedKmh:0} km/h  risco {s.breakdown.totalRisk * 100:0.0}%");
        if (avisos) foreach (BuildWarning w in s.warnings) Console.WriteLine($"      [{w.severity}] {w.message}");
    }

    static void Main(string[] a)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        db = StarterCatalog.CreateDatabase();
        velo = db.GetTrack("velopark");
        string dir = a.Length > 0 ? a[0] : "dados";
        Directory.CreateDirectory(dir);

        Console.WriteLine("Pista oficial de aderência 1,00, piloto ideal, previsão do próprio jogo.\n\n# Carros originais");
        foreach (string id in new[] { "fusqueta_1600", "chevettao_tubarao", "brasilinha_1600", "uninho_bota", "golzera_quadrado_ap", "opalao_4100", "mavericao_v8" })
            foreach (RaceDistance d in new[] { RaceDistance.M201, RaceDistance.M402 }) Linha(db.GetCar(id).displayName, B(id), d);

        Console.WriteLine("\n# Pneus no Fusqueta e no Opalão originais");
        foreach (string id in new[] { "fusqueta_1600", "opalao_4100" })
            foreach (string p in new[] { "pneu_rua", "pneu_radial", "pneu_slick" }) Linha(db.GetCar(id).displayName + " " + p, B(id, p), RaceDistance.M201);

        Console.WriteLine("\n# Preparações prontas");
        foreach (string id in new[] { "opalao_4100", "golzera_quadrado_ap", "mavericao_v8" })
            foreach (CarPrep prep in new[] { CarPrep.Original, CarPrep.Mexido, CarPrep.AspiradoForte, CarPrep.TurboDeRua, CarPrep.TurboForte, CarPrep.Bolido })
                Linha(db.GetCar(id).displayName + " " + prep.ToLabel(), BuildPresets.Create(db, db.GetCar(id), prep, EventClass.Livre, velo), RaceDistance.M201);

        Console.WriteLine("\n# Pressão com miolo original e com miolo forjado (Golzera, etanol, turbina média, injeção programável)");
        string[] forjado = { "pistoes_forjados", "bielas_forjadas_h", "virabrequim_forjado", "bloco_encamisado", "junta_mls_prisioneiros" };
        foreach (bool forj in new[] { false, true })
            foreach (float bar in new[] { 0.6f, 0.8f, 1.0f, 1.2f, 1.5f })
            {
                var pecas = new List<string> { "modulo_ft300", "bicos_80", "bomba_alta", "turbina_media", "embreagem_ceramica", "cambio_forjado", "ignicao_velas_cabos", "pneu_radial~w:225" };
                if (forj) pecas.AddRange(forjado);
                CarBuild b = B("golzera_quadrado_ap", pecas.ToArray());
                b.fuel = FuelType.Etanol; b.tune.boostBar = bar; b.tune.twoStepRpm = 4500;
                Linha((forj ? "forjado " : "original ") + bar + " bar", b, RaceDistance.M201, bar == 1.2f);
            }

        Console.WriteLine("\n# Tamanho da turbina (Golzera forjado, 1,2 bar)");
        foreach (string t in new[] { "turbina_pequena", "turbina_media", "turbina_grande_roletada" })
        {
            var pecas = new List<string>(forjado) { "modulo_ft300", "bicos_80", "bomba_alta", t, "embreagem_ceramica", "cambio_forjado", "ignicao_velas_cabos", "pneu_radial~w:225" };
            CarBuild b = B("golzera_quadrado_ap", pecas.ToArray());
            b.fuel = FuelType.Etanol; b.tune.boostBar = 1.2f; b.tune.twoStepRpm = 4500;
            PerformanceSummary s = CarPhysicsCalculator.Evaluate(b, velo, RaceDistance.M201);
            Linha(t + " (cheia a " + s.dyno.fullBoostRpm.ToString("0") + " rpm)", b, RaceDistance.M201);
        }

        Console.WriteLine("\n# Carros até R$ 14.000");
        var baratos = db.AvailableCars.FindAll(c => c.priceBRL <= 14000 && c.careerTier <= 1);
        baratos.Sort((x, y) => x.priceBRL.CompareTo(y.priceBRL));
        foreach (CarData c in baratos) Console.WriteLine($"  {c.displayName,-28} R$ {c.priceBRL}  {CarPhysicsCalculator.Evaluate(B(c.id), velo, RaceDistance.M201).predictedRun.elapsedTime:0.00} s nos 201 m");

        // Puxada do trailer: posição, velocidade, giro, marcha e patinação a 60 quadros por segundo.
        var js = new StringBuilder("{");
        foreach (var (nome, id, prep) in new[] { ("opalao", "opalao_4100", CarPrep.TurboForte), ("mavericao", "mavericao_v8", CarPrep.TurboForte), ("golzera", "golzera_quadrado_ap", CarPrep.TurboForte) })
        {
            CarBuild b = BuildPresets.Create(db, db.GetCar(id), prep, EventClass.Livre, velo);
            VehicleSpec spec = CarPhysicsCalculator.BuildSpec(b, velo);
            DriverProfile piloto = DriverProfile.Ideal();
            float giro = CarPhysicsCalculator.FindBestLaunchRpm(spec, piloto);
            RunState st = CarPhysicsCalculator.CreateRunState(spec, RaceDistance.M201, RunOptions.Prediction());
            var linhas = new List<string>();
            float prox = 0f;
            for (int i = 0; i < 20000 && !st.finished; i++)
            {
                CarPhysicsCalculator.Step(spec, st, CarPhysicsCalculator.ComputeAutoInput(spec, st, piloto, giro), PhysicsConstants.FixedDt);
                if (!st.launched || st.time < prox) continue;
                prox += 1f / 60f;
                linhas.Add($"[{st.time:0.###},{st.distanceM:0.###},{st.speedMs:0.##},{st.rpm:0},{st.gear},{st.slip:0.##},{st.wheelSpeedMs:0.##},{st.weightTransfer:0.###}]");
            }
            if (js.Length > 1) js.Append(',');
            js.Append($"\"{nome}\":{{\"largada\":{giro:0},\"corte\":{spec.revLimitRpm:0},\"et\":{st.time:0.##},\"t\":[{string.Join(",", linhas)}]}}");
        }
        // Curvas de potência do Golzera, para a cena da oficina.
        foreach (var (nome, prep) in new[] { ("curva_original", CarPrep.Original), ("curva_turbo", CarPrep.TurboForte) })
        {
            CarBuild b = BuildPresets.Create(db, db.GetCar("golzera_quadrado_ap"), prep, EventClass.Livre, velo);
            DynoResult d = CarPhysicsCalculator.ComputeDyno(CarPhysicsCalculator.BuildSpec(b, velo), 100f);
            js.Append($",\"{nome}\":{{\"pico\":{d.peakPowerCv:0},\"rpm\":[{string.Join(",", Array.ConvertAll(d.rpm, x => x.ToString("0")))}],\"cv\":[{string.Join(",", Array.ConvertAll(d.powerCv, x => x.ToString("0.#")))}]}}");
        }
        File.WriteAllText(Path.Combine(dir, "puxada.json"), js.Append('}').ToString());

        foreach (Sfx id in (Sfx[])Enum.GetValues(typeof(Sfx))) Wav(dir, "sfx_" + id, () => SoundSynth.Create(id));
        foreach (SoundLoop id in (SoundLoop[])Enum.GetValues(typeof(SoundLoop))) Wav(dir, "laco_" + id, () => SoundSynth.Create(id));
    }

    static void Wav(string dir, string nome, Func<float[]> f)
    {
        float[] d;
        try { d = f(); } catch (Exception) { return; }
        if (d == null || d.Length == 0) return;
        using var w = new BinaryWriter(File.Create(Path.Combine(dir, nome + ".wav")));
        w.Write("RIFF"u8); w.Write(36 + d.Length * 2); w.Write("WAVEfmt "u8); w.Write(16); w.Write((short)1); w.Write((short)1);
        w.Write(SoundSynth.SampleRate); w.Write(SoundSynth.SampleRate * 2); w.Write((short)2); w.Write((short)16); w.Write("data"u8); w.Write(d.Length * 2);
        foreach (float s in d) w.Write((short)Math.Round(Math.Clamp(s, -1f, 1f) * 32767));
    }
}
