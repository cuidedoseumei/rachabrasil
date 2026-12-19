using RachaBrasil.Data;
using RachaBrasil.Garage;
using RachaBrasil.Race;

namespace RachaBrasil.Career
{
    /// <summary>
    /// Treino livre da carreira: o carro do jogador, sozinho na pista que ele escolher, na distância que
    /// ele escolher. Não cobra inscrição nem combustível, não gasta peça, não conta etapa nem estatística:
    /// é para testar o acerto antes de pagar uma corrida.
    /// </summary>
    public static class CareerPractice
    {
        public const string Name = "Treino livre";

        /// <summary>A distância pedida, se a pista tiver; senão a primeira que ela oferece (201, 402, 804 m).</summary>
        public static RaceDistance FitDistance(TrackData track, RaceDistance distance)
        {
            if (track == null || track.Supports(distance)) return distance;
            if (track.supports201) return RaceDistance.M201;
            return track.supports402 ? RaceDistance.M402 : RaceDistance.M804;
        }

        /// <summary>
        /// A puxada solo do treino. Corre uma cópia do carro (o da garagem não muda) e, como nas corridas da
        /// carreira, carro sem categoria oficial corre as pistas tratadas na regra livre.
        /// </summary>
        public static RaceSetup CreateSetup(CarBuild build, TrackData track, RaceDistance distance, string playerName, int seed)
        {
            RaceSetup setup = RaceSetup.Create(track, FitDistance(track, distance), build != null ? build.Clone() : null, null, null, seed);
            if (build != null && track != null && track.enforcesCategories && !CategoryRules.HasOfficialCategory(build))
            {
                setup.category = RaceCategory.Livre;
                setup.openClass = true;
                setup.classLabel = "Sem categoria oficial — regra livre";
            }

            // Fora do modo Carreira o desgaste só aparece no resultado ("o que teria gastado"), não fica no carro.
            setup.mode = GameMode.CorridaRapida;
            setup.recordGhost = false;
            setup.playerName = string.IsNullOrEmpty(playerName) ? "Você" : playerName;
            return setup;
        }
    }
}
