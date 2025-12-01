namespace Api
{
    using Azure.Messaging.ServiceBus;
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    public class ConsumerWrapper : IDisposable
    {
        private readonly string _topicName;
        private readonly ServiceBusProcessorOptions _options;
        private readonly ServiceBusProcessor _processor;
        private static readonly Random rand = new Random();
        private bool _disposed = false;
        private TaskCompletionSource<string> _tcs;
        private readonly SemaphoreSlim _tcsLock = new SemaphoreSlim(1,1);

        public ConsumerWrapper(ServiceBusClient client, string topicName, ServiceBusProcessorOptions options = null)
        {
            this._topicName = topicName ?? throw new ArgumentNullException(nameof(topicName));
            if (client == null) throw new ArgumentNullException(nameof(client));
            this._options = options ?? new ServiceBusProcessorOptions();

            // Create the processor for the topic
            this._processor = client.CreateProcessor(this._topicName, this._options);

            // register handlers
            this._processor.ProcessMessageAsync += MessageHandler;
            this._processor.ProcessErrorAsync += ErrorHandler;

            // Start processing
            this._processor.StartProcessingAsync().GetAwaiter().GetResult();
        }

        /// <summary>
        /// Read a single message, waits up to 1 second. Returns null if no message was available.
        /// </summary>
        private async Task MessageHandler(ProcessMessageEventArgs args)
        {
            string body = args.Message?.Body.ToString();
            // Try to set result if a readMessage is waiting
            await _tcsLock.WaitAsync();
            try
            {
                if (_tcs != null && !_tcs.Task.IsCompleted)
                {
                    _tcs.SetResult(body);
                }
            }
            finally
            {
                _tcsLock.Release();
            }

            // complete message to remove from queue
            try
            {
                await args.CompleteMessageAsync(args.Message);
            }
            catch
            {
                // ignore
            }
        }

        private Task ErrorHandler(ProcessErrorEventArgs args)
        {
            // log if needed
            return Task.CompletedTask;
        }

        /// <summary>
        /// Read a single message, waits up to 1 second. Returns null if no message was available.
        /// </summary>
        public async Task<string> readMessage()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(ConsumerWrapper));
            // create tcs and wait for a message with timeout
            await _tcsLock.WaitAsync();
            try
            {
                _tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            }
            finally
            {
                _tcsLock.Release();
            }

            var delayTask = Task.Delay(TimeSpan.FromSeconds(1));
            var completed = await Task.WhenAny(_tcs.Task, delayTask);
            if (completed == _tcs.Task)
            {
                return await _tcs.Task;
            }
            else
            {
                // timeout - attempt to clear TCS to avoid memory leak
                await _tcsLock.WaitAsync();
                try
                {
                    if (_tcs != null && !_tcs.Task.IsCompleted)
                    {
                        _tcs.TrySetResult(null);
                    }
                }
                finally { _tcsLock.Release(); }
                return null;
            }
        }

        /// <summary>
        /// Properly close and dispose the consumer.
        /// </summary>
        public void Dispose()
        {
            if (_disposed) return;
            try
            {
                // Stop processing
                this._processor.StopProcessingAsync().GetAwaiter().GetResult();
            }
            catch
            {
            }
            try
            {
                this._processor.ProcessMessageAsync -= MessageHandler;
                this._processor.ProcessErrorAsync -= ErrorHandler;
                this._processor.DisposeAsync().AsTask().GetAwaiter().GetResult();
            }
            catch
            {
            }
            _disposed = true;
            _tcsLock?.Dispose();
        }
    }
}
