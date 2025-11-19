using System.Collections.Concurrent;
using System.IO.Pipes;

namespace WebApplication1;

public class NamedPipeServerService : IHostedService, IDisposable
{
    private const string PipeName = "FluidEngineSimPipe";
    private readonly ILogger<NamedPipeServerService> _logger;
    private CancellationTokenSource _cancellationTokenSource;
    private Task _pipeServerTask;
    private readonly ConcurrentQueue<string> _messageQueue = new ConcurrentQueue<string>();

    public NamedPipeServerService(ILogger<NamedPipeServerService> logger)
    {
        _logger = logger;
    }

    public void EnqueueMessage(string message)
    {
        _messageQueue.Enqueue(message);
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Named Pipe Server Service is starting.");
        _cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        _pipeServerTask = Task.Run(() => RunPipeServerAsync(_cancellationTokenSource.Token), _cancellationTokenSource.Token);

        return Task.CompletedTask;
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Named Pipe Server Service is stopping.");
        _cancellationTokenSource?.Cancel();

        if (_pipeServerTask != null)
        {
            await Task.WhenAny(_pipeServerTask, Task.Delay(Timeout.Infinite, cancellationToken));
        }

        _logger.LogInformation("Named Pipe Server Service stopped.");
    }

    private async Task RunPipeServerAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                using (var serverPipe = new NamedPipeServerStream(
                    PipeName,
                    PipeDirection.InOut,
                    NamedPipeServerStream.MaxAllowedServerInstances,
                    PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous | PipeOptions.WriteThrough))
                {
                    _logger.LogInformation($"Pipe Server: Waiting for client connection on pipe '{PipeName}'...");

                    var connectTask = serverPipe.WaitForConnectionAsync(cancellationToken);
                    await connectTask;

                    if (cancellationToken.IsCancellationRequested)
                    {
                        _logger.LogInformation("Pipe Server: Connection wait cancelled.");
                        return;
                    }

                    _logger.LogInformation("Pipe Server: Client connected.");

                    using (var writer = new StreamWriter(serverPipe))
                    using (var reader = new StreamReader(serverPipe))
                    {
                        writer.AutoFlush = true;
                        // var i = 1000.0f; // Removed, as messages will now come from the queue

                        while (serverPipe.IsConnected)
                        {
                            try
                            {
                                // Send messages from the queue
                                if (_messageQueue.TryDequeue(out string messageToSend))
                                {
                                    await writer.WriteLineAsync(messageToSend);
                                    await writer.FlushAsync();
                                }

                                await Task.Delay(100, cancellationToken);
                            }
                            catch (IOException ex) when (ex.HResult == unchecked((int)0x800700E7))
                            {
                                _logger.LogWarning("Pipe Server: Client disconnected due to broken pipe. HResult: {HResult}", ex.HResult);
                                break;
                            }
                            catch (OperationCanceledException)
                            {
                                _logger.LogInformation("Pipe Server: Interaction cancelled.");
                                break;
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Pipe Server: Error during client interaction.");
                                break;
                            }
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Pipe Server: Operation cancelled, stopping server loop.");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Pipe Server: Error in pipe server loop.");
                await Task.Delay(5000, cancellationToken);
            }
        }
    }

    public void Dispose()
    {
        _cancellationTokenSource?.Dispose();
    }
}