namespace Api
{
    using Azure.Messaging.ServiceBus;
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    public class ConsumerWrapper : IDisposable
    {
        private readonly string _topicName;
        private readonly ServiceBusProcessor _processor;
        private static readonly Random rand = new Random();
        private bool _disposed = false;

        public ConsumerWrapper(ServiceBusClient client, string topicName, ServiceBusProcessorOptions options = null)
        {
            this._topicName = topicName ?? throw new ArgumentNullException(nameof(topicName));
            if (client == null) throw new ArgumentNullException(nameof(client));

            options = options ?? new ServiceBusProcessorOptions();

            // Create the processor for the given topic. Note: for topics you generally need a subscription,
            // so caller should provide a valid entity path (e.g. "topicName/subscriptions/subscriptionName")
            this._processor = client.CreateProcessor(this._topicName, options);
        }

        /// <summary>
        /// Read a single message, waits up to 1 second. Returns null if no message was available.
        /// </summary>
        public async Task<string> readMessage()
        {
            // Use an event-driven handler and a TaskCompletionSource to get a single message with timeout.
            var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

            async Task ProcessMessageHandler(ProcessMessageEventArgs args)
            {
                try
                {
                    var body = args.Message.Body.ToString();
                    tcs.TrySetResult(body);
                    // complete the message so it won't be received again
                    await args.CompleteMessageAsync(args.Message);
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            }

            Task ProcessErrorHandler(ProcessErrorEventArgs args)
            {
                // Treat errors as a no-message condition for single-read semantics
                tcs.TrySetResult(null);
                return Task.CompletedTask;
            }

            _processor.ProcessMessageAsync += ProcessMessageHandler;
            _processor.ProcessErrorAsync += ProcessErrorHandler;

            try
            {
                await _processor.StartProcessingAsync();

                using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1)))
                {
                    try
                    {
                        await Task.WhenAny(tcs.Task, Task.Delay(Timeout.Infinite, cts.Token));
                    }
                    catch (TaskCanceledException)
                    {
                        // timeout expired
                    }
                }

                if (tcs.Task.IsCompletedSuccessfully)
                {
                    return tcs.Task.Result;
                }

                return null;
            }
            catch (OperationCanceledException)
            {
                // treat as no message available
                return null;
            }
            catch (Exception)
            {
                // log if needed; return null for no message
                return null;
            }
            finally
            {
                try
                {
                    await _processor.StopProcessingAsync();
                }
                catch
                {
                    // ignore
                }

                _processor.ProcessMessageAsync -= ProcessMessageHandler;
                _processor.ProcessErrorAsync -= ProcessErrorHandler;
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
                // Attempt to stop processing cleanly
                _processor.StopProcessingAsync().GetAwaiter().GetResult();
            }
            catch
            {
                // ignore errors on close
            }
            _processor.DisposeAsync().AsTask().GetAwaiter().GetResult();
            _disposed = true;
        }
    }
}
