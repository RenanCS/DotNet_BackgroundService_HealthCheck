namespace Domain.Interfaces.Worker
{
    public interface IWorkerStatus
    {
        string WorkerName { get; }
        bool IsAlive { get; }
        bool IsReady { get; }

    }
}
