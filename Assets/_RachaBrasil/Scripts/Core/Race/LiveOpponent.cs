namespace RachaBrasil.Race
{
    /// <summary>Por onde a puxada do jogador sai para o outro aparelho. Quem implementa é a sala (<c>LiveRoom</c>).</summary>
    public interface ILiveRaceSender
    {
        void SendStatus(LiveStatus status);
        void SendTree(float delaySec);
        void SendLaunch(float reactionTime, float tireTempAtLaunch);
        void SendSamples(int firstIndex, GhostSample[] samples, int count);
        void SendMarks(GhostTrace marks);
        void SendResult(LaneResult result);
    }

    /// <summary>O carro do outro antes da largada: o bastante para desenhar o burnout e o alinhamento.</summary>
    public struct LiveStatus
    {
        public LaneStage stage;
        /// <summary>Alinhado e segurando o freio/embreagem há tempo bastante: pode armar o pinheirinho.</summary>
        public bool armed;
        public float throttle;
        public float tireTemp01;
        public float rpm;
        public float boostBar;
    }

    /// <summary>
    /// O adversário do x1 ao vivo numa corrida: guarda o que já chegou do outro aparelho e repassa o que
    /// sai deste.
    ///
    /// Como a corrida fica justa com internet lenta: cada aparelho simula só o carro do seu jogador e mede
    /// a reação a partir do verde que apareceu na própria tela. O que viaja é a puxada pronta, em pedaços
    /// (um fantasma que vai chegando), e no fim o resultado. Ganha a menor soma de reação e tempo de pista;
    /// o atraso da rede só mexe no desenho do carro do outro, nunca no resultado.
    /// </summary>
    public sealed class LiveOpponent
    {
        private readonly ILiveRaceSender sender;

        /// <summary>Este aparelho criou a sala: é ele que dispara o pinheirinho e decide empate exato.</summary>
        public bool IsHost { get; private set; }

        public LiveStatus Status { get; private set; }
        public bool TreeReceived { get; private set; }
        public float TreeDelaySec { get; private set; }
        public bool Launched { get; private set; }
        public float ReactionTime { get; private set; }
        public float TireTempAtLaunch { get; private set; }
        /// <summary>A puxada do outro, crescendo conforme chega.</summary>
        public GhostTrace Trace { get; private set; }
        /// <summary>Resultado medido no aparelho do outro. Nulo até o carro dele parar.</summary>
        public LaneResult Result { get; private set; }
        /// <summary>O outro saiu ou a conexão caiu antes de o resultado dele chegar.</summary>
        public bool Left { get; private set; }

        /// <summary>Não falta mais nada do outro: dá para pular a espera.</summary>
        public bool IsComplete
        {
            get { return Result != null || Left; }
        }

        public LiveOpponent(bool isHost, ILiveRaceSender sender)
        {
            IsHost = isHost;
            this.sender = sender;
            Trace = GhostTrace.CreateLive();
        }

        // ------------------------------------------------------------ chegada

        public void ReceiveStatus(LiveStatus status)
        {
            if (!Launched) Status = status;
        }

        public void ReceiveTree(float delaySec)
        {
            TreeReceived = true;
            TreeDelaySec = delaySec;
        }

        public void ReceiveLaunch(float reactionTime, float tireTempAtLaunch)
        {
            Launched = true;
            ReactionTime = reactionTime;
            TireTempAtLaunch = tireTempAtLaunch;
            Trace.reactionTime = reactionTime;
            Trace.tireTempAtLaunch = tireTempAtLaunch;
        }

        /// <summary>Falso se o pedaço não encaixa no que já chegou (mensagem estragada).</summary>
        public bool ReceiveSamples(int firstIndex, GhostSample[] samples)
        {
            if (!Launched || Result != null || firstIndex != Trace.Count) return false;
            for (int i = 0; i < samples.Length; i++)
                if (!Trace.AppendLive(samples[i]))
                    return false;
            return true;
        }

        public void ReceiveMarks(GhostTrace marks)
        {
            Trace.finished = marks.finished;
            Trace.failure = marks.failure;
            Trace.failureDistanceM = marks.failureDistanceM;
            Trace.time60ft = marks.time60ft;
            Trace.time100 = marks.time100;
            Trace.time201 = marks.time201;
            Trace.speed201Ms = marks.speed201Ms;
            Trace.time300 = marks.time300;
            Trace.time402 = marks.time402;
            Trace.speed402Ms = marks.speed402Ms;
            Trace.finishTime = marks.finishTime;
            Trace.finishSpeedMs = marks.finishSpeedMs;
        }

        public void ReceiveResult(LaneResult result)
        {
            Result = result;
        }

        public void ReceiveLeft()
        {
            if (Result == null) Left = true;
        }

        // ------------------------------------------------------------- saída

        internal void SendStatus(LiveStatus status)
        {
            if (sender != null) sender.SendStatus(status);
        }

        internal void SendTree(float delaySec)
        {
            if (sender != null) sender.SendTree(delaySec);
        }

        internal void SendLaunch(float reactionTime, float tireTempAtLaunch)
        {
            if (sender != null) sender.SendLaunch(reactionTime, tireTempAtLaunch);
        }

        internal void SendSamples(int firstIndex, GhostSample[] samples, int count)
        {
            if (sender != null) sender.SendSamples(firstIndex, samples, count);
        }

        internal void SendMarks(GhostTrace marks)
        {
            if (sender != null) sender.SendMarks(marks);
        }

        internal void SendResult(LaneResult result)
        {
            if (sender != null) sender.SendResult(result);
        }
    }
}
