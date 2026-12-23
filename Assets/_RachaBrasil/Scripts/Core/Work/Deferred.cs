using System;

namespace RachaBrasil.Work
{
    /// <summary>
    /// Um valor que custa caro (a prévia de uma peça): pedido uma vez, calculado em segundo plano quando há
    /// threads e lido quando fica pronto. Sem segundo plano, é calculado na hora, mas só quando quem pede
    /// deixa (a tela libera um por quadro, para não parar tudo de uma vez).
    /// </summary>
    public sealed class Deferred<T> where T : class
    {
        private readonly Func<Func<T>> prepare;
        private BackgroundJob<T> job;
        private T value;

        /// <param name="prepare">
        /// Separa o que a conta precisa (roda na thread de quem pede) e devolve a conta em si, que pode rodar
        /// em qualquer thread. É chamado de novo se a conta em segundo plano falhar.
        /// </param>
        public Deferred(Func<Func<T>> prepare)
        {
            this.prepare = prepare;
        }

        /// <summary>O valor, se já ficou pronto.</summary>
        public T Value
        {
            get { return value; }
        }

        /// <summary>
        /// Devolve o valor se estiver pronto; senão null, e a conta segue em segundo plano. Sem segundo plano,
        /// calcula agora se <paramref name="syncAllowed"/> (e o desliga, para o próximo esperar a vez).
        /// </summary>
        public T Poll(ref bool syncAllowed)
        {
            if (value != null) return value;
            if (job != null)
            {
                if (!job.Done) return null;
                BackgroundJob<T> finished = job;
                job = null;
                if (finished.Error == null && finished.Result != null)
                {
                    value = finished.Result;
                    return value;
                }
                // Falhou em segundo plano: cai para a conta direta, abaixo.
            }

            if (BackgroundWork.Available)
            {
                Func<T> work = prepare();
                job = BackgroundWork.Run<T>(self => work());
                return null;
            }

            if (!syncAllowed) return null;
            syncAllowed = false;
            value = prepare()();
            return value;
        }

        /// <summary>Quem pediu não quer mais: a conta que ainda não começou é descartada.</summary>
        public void Cancel()
        {
            if (job != null) job.Cancel();
            job = null;
        }
    }
}
