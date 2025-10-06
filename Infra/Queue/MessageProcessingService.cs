using Domain.Queue;
using System.Threading.Channels;

namespace Infra.Queue
{
    public sealed class MessageProcessingService<T> : IMessageProcessingService<T>
    {
        private readonly Channel<T> _channel;

        public MessageProcessingService()
        {
            var options = new UnboundedChannelOptions
            {
                SingleReader = true,
                SingleWriter = true
            };

            _channel = Channel.CreateUnbounded<T>(options);
        }

        public ValueTask EnqueueMessageAsync(T data, CancellationToken cancellationToken = default)
        {
            return _channel.Writer.WriteAsync(data);
        }

        public IAsyncEnumerable<T> DequeueMessagesAsync(CancellationToken cancellationToken = default)
        {
            return _channel.Reader.ReadAllAsync();
        }
        public ValueTask CompleteChannel()
        {
            _channel.Writer.Complete();
            return ValueTask.CompletedTask;
        }

    }
}
