namespace Domain.Queue
{
    public interface IMessageProcessingService<T>
    {
        ValueTask EnqueueMessageAsync(T data, CancellationToken cancellationToken = default);
        IAsyncEnumerable<T> DequeueMessagesAsync(CancellationToken cancellationToken = default);
        ValueTask CompleteChannel();

    }
}
