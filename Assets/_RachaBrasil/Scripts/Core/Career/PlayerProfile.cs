using System;
using System.Collections.Generic;
using RachaBrasil.Data;
using RachaBrasil.Garage;

namespace RachaBrasil.Career
{
    /// <summary>Números da carreira do jogador.</summary>
    [Serializable]
    public sealed class CareerStats
    {
        public int races;
        public int wins;
        public int losses;
        public int redLights;
        public int breakdowns;
        public int moneyEarned;
        public int moneySpent;

        /// <summary>Dinheiro do jogo comprado na loja (não conta como ganho de corrida).</summary>
        public int moneyBought;
        /// <summary>Melhor reação válida (s). Negativo = ainda não tem.</summary>
        public float bestReaction = -1f;
    }

    /// <summary>Melhor tempo do jogador em uma pista e distância.</summary>
    [Serializable]
    public sealed class BestTime
    {
        public string trackId;
        public int distance;
        public string carId;
        public float elapsedTime;
        public float trapSpeedKmh;
        public float reactionTime;
    }

    /// <summary>Quantas vezes o jogador correu e venceu um evento da carreira.</summary>
    [Serializable]
    public sealed class EventProgress
    {
        public string eventId;
        public int attempts;
        public int wins;
    }

    /// <summary>Peça desmontada e guardada na garagem, pronta para voltar para o carro sem custo.</summary>
    public sealed class StoredPart
    {
        /// <summary>Carro (instância) a que a peça pertence. Peça guardada não troca de carro.</summary>
        public string carInstanceId;
        public PartData part;
        public float condition = 1f;
    }

    /// <summary>
    /// Tudo que pertence ao jogador na carreira: dinheiro, carros, peças guardadas e progresso.
    /// Quem altera é o <see cref="CareerManager"/> (regras) e o <c>TuningManager</c> (oficina);
    /// quem grava em disco é o <c>SaveSystem</c>.
    /// </summary>
    public sealed class PlayerProfile
    {
        public string playerName = "Piloto";
        /// <summary>
        /// O dinheiro da carreira. Na memória ele nunca fica como o número que aparece na tela: fica
        /// em duas cópias embaralhadas com chaves sorteadas, que mudam a cada alteração. Quem procura
        /// o saldo com um editor de memória (Cheat Engine, GameGuardian) não acha o valor, e mexer em
        /// uma cópia só não adianta: se as duas discordam, vale a menor. Barra o curioso, não quem
        /// desmonta o jogo.
        /// </summary>
        public int money
        {
            get
            {
                int first = moneyA ^ keyA;
                int second = moneyB ^ keyB;
                return first <= second ? first : second;
            }
            set
            {
                lock (keySource)
                {
                    keyA = keySource.Next(int.MinValue, int.MaxValue);
                    keyB = keySource.Next(int.MinValue, int.MaxValue);
                }

                moneyA = value ^ keyA;
                moneyB = value ^ keyB;
            }
        }

        private static readonly System.Random keySource = new System.Random();
        private int moneyA, moneyB, keyA, keyB;

        public readonly List<CarBuild> garage = new List<CarBuild>();
        public string activeCarInstanceId;
        public readonly List<StoredPart> storedParts = new List<StoredPart>();
        public readonly List<EventProgress> events = new List<EventProgress>();
        public readonly List<BestTime> bestTimes = new List<BestTime>();
        public CareerStats stats = new CareerStats();
        /// <summary>Desafios do dia e da semana, conquistas e os contadores deles.</summary>
        public GoalProgress goals = new GoalProgress();
        /// <summary>Quantas vezes o Seu Zé consertou o carro fiado.</summary>
        public int helpCount;
        /// <summary>Quantos bicos o jogador já fez na oficina.</summary>
        public int oddJobs;
        /// <summary>Leva da loja de usados a que <see cref="usedLotSold"/> se refere.</summary>
        public int usedLotBatch;
        /// <summary>Vagas da leva atual da loja de usados já vendidas ao jogador.</summary>
        public readonly List<int> usedLotSold = new List<int>();
        /// <summary>Treino livre: a última pista e distância escolhidas (vazio = a pista da próxima etapa).</summary>
        public string practiceTrackId;
        public int practiceDistance;

        /// <summary>Carro selecionado para correr (o primeiro da garagem se a seleção se perdeu).</summary>
        public CarBuild ActiveCar
        {
            get
            {
                for (int i = 0; i < garage.Count; i++)
                    if (garage[i].instanceId == activeCarInstanceId) return garage[i];
                return garage.Count > 0 ? garage[0] : null;
            }
        }

        public CarBuild FindCar(string instanceId)
        {
            for (int i = 0; i < garage.Count; i++)
                if (garage[i].instanceId == instanceId) return garage[i];
            return null;
        }

        public EventProgress GetProgress(string eventId, bool create)
        {
            for (int i = 0; i < events.Count; i++)
                if (events[i].eventId == eventId) return events[i];
            if (!create) return null;
            var progress = new EventProgress { eventId = eventId };
            events.Add(progress);
            return progress;
        }

        public int GetWins(string eventId)
        {
            EventProgress progress = GetProgress(eventId, false);
            return progress != null ? progress.wins : 0;
        }

        public BestTime GetBestTime(string trackId, RaceDistance distance)
        {
            for (int i = 0; i < bestTimes.Count; i++)
                if (bestTimes[i].trackId == trackId && bestTimes[i].distance == (int)distance) return bestTimes[i];
            return null;
        }

        /// <summary>Registra o tempo se for o melhor do jogador na pista e distância. Retorna true se foi recorde.</summary>
        public bool RegisterTime(string trackId, RaceDistance distance, string carId, float elapsedTime,
            float trapSpeedKmh, float reactionTime)
        {
            if (elapsedTime <= 0f) return false;
            BestTime best = GetBestTime(trackId, distance);
            if (best != null && best.elapsedTime <= elapsedTime) return false;
            if (best == null)
            {
                best = new BestTime { trackId = trackId, distance = (int)distance };
                bestTimes.Add(best);
            }

            best.carId = carId;
            best.elapsedTime = elapsedTime;
            best.trapSpeedKmh = trapSpeedKmh;
            best.reactionTime = reactionTime;
            return true;
        }

        // ------------------------------------------------------- peças guardadas

        public StoredPart FindStored(string carInstanceId, PartData part)
        {
            for (int i = 0; i < storedParts.Count; i++)
                if (storedParts[i].carInstanceId == carInstanceId && storedParts[i].part == part) return storedParts[i];
            return null;
        }

        /// <summary>Guarda uma peça desmontada. Se já houver uma igual guardada, fica a mais conservada.</summary>
        public void Store(string carInstanceId, PartData part, float condition)
        {
            if (part == null) return;
            StoredPart existing = FindStored(carInstanceId, part);
            if (existing != null)
            {
                if (condition > existing.condition) existing.condition = condition;
                return;
            }

            storedParts.Add(new StoredPart { carInstanceId = carInstanceId, part = part, condition = condition });
        }

        public void RemoveStoredOf(string carInstanceId)
        {
            storedParts.RemoveAll(p => p.carInstanceId == carInstanceId);
        }
    }
}
