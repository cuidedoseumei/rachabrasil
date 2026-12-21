using System; using System.IO; using RachaBrasil.Audio;
static class P {
  static void Wav(string path, float[] d, int sr) {
    using var w = new BinaryWriter(File.Create(path));
    w.Write("RIFF"u8); w.Write(36 + d.Length * 2); w.Write("WAVEfmt "u8); w.Write(16); w.Write((short)1); w.Write((short)1);
    w.Write(sr); w.Write(sr * 2); w.Write((short)2); w.Write((short)16); w.Write("data"u8); w.Write(d.Length * 2);
    foreach (var s in d) w.Write((short)Math.Round(Math.Clamp(s, -1f, 1f) * 32767));
  }
  static void Main(string[] a) {
    int cyl = int.Parse(a[1]);
    for (int b = 0; b < 3; b++) foreach (bool load in new[]{true,false}) {
      var d = SoundSynth.CreateEngineLoop(cyl, EngineSoundModel.BandRpm(b), load, out float rpm);
      string name = $"b{b}_{(load?"carga":"solto")}";
      Wav(Path.Combine(a[0], name + ".wav"), d, SoundSynth.SampleRate);
      Console.WriteLine($"{name}\t{rpm:F2}");
    }
  }
}
