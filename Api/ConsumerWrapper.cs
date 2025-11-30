namespace Api
{
    using Azure.Messaging.ServiceBus;
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    public class ConsumerWrapper : IAsyncDisposable, IDisposable
    {
        private readonly string _topicName;
        private readonly ServiceBusProcessor _processor;
        private readonly ServiceBusClient _client;
        private bool _disposed = false;

        public ConsumerWrapper(ServiceBusClient client, string topicName, ServiceBusProcessorOptions options = null)
        {
            this._topicName = topicName ?? throw new ArgumentNullException(nameof(topicName));
            this._client = client ?? throw new ArgumentNullException(nameof(client));

            // Create the processor from the client using provided options or defaults
            this._processor = this._client.CreateProcessor(this._topicName, options ?? new ServiceBusProcessorOptions());

            // We won't start processing automatically; readMessage will register handlers when needed.
        }

        /// <summary>
        /// Read a single message, waits up to 1 second. Returns null if no message was available.
        /// </summary>
        public async Task<string> readMessage()
        {
            var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

            Task ProcessMessageAsync(ProcessMessageEventArgs args)
            {
                try
                {
                    var body = args.Message?.Body.ToString();
                    // Complete the message so it's removed from the queue/topic
                    return args.CompleteMessageAsync(args.Message).ContinueWith(_ =>
                    {
                        tcs.TrySetResult(body);
                    });
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                    return Task.CompletedTask;
                }
            }

            Task ProcessErrorAsync(ProcessErrorEventArgs args)
            {
                // treat errors as no message but set exception if severe
                tcs.TrySetException(args.Exception);
                return Task.CompletedTask;
            }

            // Register handlers
            _processor.ProcessMessageAsync += ProcessMessageAsync;
            _processor.ProcessErrorAsync += ProcessErrorAsync;

            try
            {
                await _processor.StartProcessingAsync().ConfigureAwait(false);

                using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1)))
                {
                    try
                    {
                        using (cts.Token.Register(() => tcs.TrySetResult(null)))
                        {
                            return await tcs.Task.ConfigureAwait(false);
                        }
                    }
                    catch (TaskCanceledException)
                    {
                        return null;
                    }
                }
            }
            finally
            {
                // Stop processing and unregister handlers
                try
                {
                    await _processor.StopProcessingAsync().ConfigureAwait(false);
                }
                catch
                {
                    // ignore
                }
                _processor.ProcessMessageAsync -= ProcessMessageAsync;
                _processor.ProcessErrorAsync -= ProcessErrorAsync;
            }
        }

        /// <summary>
        /// Properly close and dispose the processor.
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            if (_disposed) return;
            try
            {
                await _processor.StopProcessingAsync().ConfigureAwait(false);
            }
            catch
            {
            }
            await _processor.DisposeAsync().ConfigureAwait(false);
            _disposed = true;
        }

        // Keep synchronous Dispose for compatibility
        public void Dispose()
        {
            DisposeAsync().GetAwaiter().GetResult();
        }
    }
}
