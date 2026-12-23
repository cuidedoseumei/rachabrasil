using System;
using System.Collections.Generic;
using System.Threading;

namespace RachaBrasil.Work
{
    /// <summary>
    /// A thread principal do jogo. O Unity só deixa criar e mexer nos objetos dele (as peças e os
    /// carros do catálogo são <c>ScriptableObject</c>) a partir dela; a conta em segundo plano que
    /// precisar criar uma peça (encomenda sob medida, pneu de outra largura) pede por aqui e espera.
    /// Sem <see cref="Install"/> (testes e ferramentas fora do Unity) tudo roda onde foi chamado.
    /// </summary>
    public static class MainThread
    {
        private sealed class Call
        {
            public Func<object> work;
            public object result;
            public Exception error;
            public bool done;
        }

        private static readonly Queue<Call> Calls = new Queue<Call>();
        private static int mainId = -1;

        /// <summary>Chame uma vez, da thread principal.</summary>
        public static void Install()
        {
            mainId = Thread.CurrentThread.ManagedThreadId;
        }

        /// <summary>Esquece a thread principal (testes; depois disto tudo volta a rodar onde foi chamado).</summary>
        public static void Uninstall()
        {
            mainId = -1;
            Pump();
        }

        public static bool IsMain
        {
            get { return mainId < 0 || Thread.CurrentThread.ManagedThreadId == mainId; }
        }

        /// <summary>Roda <paramref name="work"/> na thread principal e devolve o resultado (espera, se chamado de outra).</summary>
        public static T Run<T>(Func<T> work) where T : class
        {
            if (IsMain) return work();
            var call = new Call { work = () => work() };
            lock (Calls)
            {
                Calls.Enqueue(call);
            }

            lock (call)
            {
                while (!call.done)
                {
                    // O jogo fechou (ou saiu do modo de jogo no editor): ninguém mais vai atender.
                    if (BackgroundWork.Stopping) throw new OperationCanceledException();
                    Monitor.Wait(call, 250);
                }
            }

            if (call.error != null) throw new InvalidOperationException("A chamada na thread principal falhou.", call.error);
            return (T)call.result;
        }

        /// <summary>Atende os pedidos pendentes. O jogo chama a cada quadro, da thread principal.</summary>
        public static void Pump()
        {
            while (true)
            {
                Call call;
                lock (Calls)
                {
                    if (Calls.Count == 0) return;
                    call = Calls.Dequeue();
                }

                try
                {
                    call.result = call.work();
                }
                catch (Exception error)
                {
                    call.error = error;
                }

                lock (call)
                {
                    call.done = true;
                    Monitor.PulseAll(call);
                }
            }
        }
    }

    /// <summary>Uma conta em segundo plano: pronta quando <see cref="Done"/>; aí vale <see cref="Result"/> ou <see cref="Error"/>.</summary>
    public sealed class BackgroundJob<T>
    {
        private volatile bool done;
        private volatile bool canceled;

        public bool Done { get { return done; } }
        public bool Canceled { get { return canceled; } }
        public T Result { get; private set; }
        public Exception Error { get; private set; }

        /// <summary>Quem pediu desistiu: a conta para no próximo ponto em que olhar <see cref="Canceled"/> e o resultado é descartado.</summary>
        public void Cancel()
        {
            canceled = true;
        }

        internal void Finish(T result, Exception error)
        {
            Result = result;
            Error = error;
            done = true;
        }
    }

    /// <summary>
    /// Contas pesadas fora do quadro (prévia de peça na oficina, carro do adversário): rodam em
    /// poucas threads de prioridade baixa e a tela só pergunta se já ficou pronto. Onde não há
    /// threads (navegador) <see cref="Available"/> é falso e quem chama faz a conta do jeito antigo.
    /// Se uma conta falhar em segundo plano, o recurso se desliga sozinho e o jogo volta ao jeito antigo.
    /// </summary>
    public static class BackgroundWork
    {
        private static readonly object Sync = new object();
        private static readonly LinkedList<Action> Pending = new LinkedList<Action>();
        private static readonly List<Thread> Workers = new List<Thread>();
        private static int maxWorkers;
        private static int idle;
        private static volatile bool failed;
        private static volatile bool stopping;

        /// <summary>Recebe o erro de uma conta que falhou (o jogo escreve no log).</summary>
        public static Action<Exception> OnError;

        public static bool Available
        {
            get { return maxWorkers > 0 && !failed && !stopping; }
        }

        internal static bool Stopping
        {
            get { return stopping; }
        }

        /// <summary>Liga o segundo plano com até <paramref name="workers"/> threads (0 desliga).</summary>
        public static void Enable(int workers)
        {
            lock (Sync)
            {
                maxWorkers = Math.Max(0, workers);
                stopping = false;
                failed = false;
            }
        }

        /// <summary>Quantas threads usar nesta máquina: deixa um núcleo para o jogo, no máximo três.</summary>
        public static int SuggestedWorkers
        {
            get { return Math.Max(1, Math.Min(3, Environment.ProcessorCount - 1)); }
        }

        /// <summary>Para as threads (ao fechar o jogo). As contas na fila são abandonadas.</summary>
        public static void Shutdown()
        {
            lock (Sync)
            {
                stopping = true;
                maxWorkers = 0;
                Pending.Clear();
                Monitor.PulseAll(Sync);
            }
        }

        /// <summary>
        /// Põe a conta na fila. <paramref name="work"/> recebe o próprio pedido para poder olhar
        /// <see cref="BackgroundJob{T}.Canceled"/> no meio. Só chame com <see cref="Available"/>.
        /// </summary>
        public static BackgroundJob<T> Run<T>(Func<BackgroundJob<T>, T> work)
        {
            var job = new BackgroundJob<T>();
            Action run = () =>
            {
                if (job.Canceled)
                {
                    job.Finish(default(T), null);
                    return;
                }

                try
                {
                    job.Finish(work(job), null);
                }
                catch (OperationCanceledException error)
                {
                    job.Finish(default(T), error);
                }
                catch (Exception error)
                {
                    failed = true;
                    job.Finish(default(T), error);
                    Action<Exception> report = OnError;
                    if (report != null) report(error);
                }
            };

            lock (Sync)
            {
                if (maxWorkers <= 0 || stopping)
                {
                    job.Finish(default(T), new InvalidOperationException("Segundo plano desligado."));
                    return job;
                }

                Pending.AddLast(run);
                if (idle == 0 && Workers.Count < maxWorkers) StartWorker();
                Monitor.Pulse(Sync);
            }

            return job;
        }

        private static void StartWorker()
        {
            var thread = new Thread(WorkerLoop)
            {
                IsBackground = true,
                Name = "Racha Brasil conta " + (Workers.Count + 1),
                Priority = ThreadPriority.BelowNormal
            };
            Workers.Add(thread);
            thread.Start();
        }

        private static void WorkerLoop()
        {
            while (true)
            {
                Action run;
                lock (Sync)
                {
                    while (Pending.Count == 0)
                    {
                        if (stopping)
                        {
                            Workers.Remove(Thread.CurrentThread);
                            return;
                        }

                        idle++;
                        Monitor.Wait(Sync, 2000);
                        idle--;
                    }

                    run = Pending.First.Value;
                    Pending.RemoveFirst();
                }

                run();
            }
        }
    }
}
