using System.IO.Pipes;
using System.Text.Json;
using Shared;

namespace FluidEngine;

public abstract class Program
{
    private const string PipeName = "FluidEngineSimPipe";
    private static SimulationProgram _gameWindow; // Reference to your OpenTK GameWindow
    private static CancellationTokenSource _ipcCancellationTokenSource;

    public static async Task Main(string[] args)
    {
        Console.WriteLine("FluidEngine Client: Starting...");

        _ipcCancellationTokenSource = new CancellationTokenSource();

        // 1. Start the Named Pipe Client on a separate background task.
        // This task will not block the main thread.
        Task pipeClientTask = Task.Run(() => RunPipeClientAsync(_ipcCancellationTokenSource.Token));

        // 2. Run the SimulationProgram (OpenTK GameWindow) on the main thread.
        // This line blocks the Main method until the GameWindow is closed.
        try
        {
            using (_gameWindow = new SimulationProgram(800, 600, "Fluid simulation via IPC"))
            {
                Console.WriteLine("FluidEngine Client: GameWindow starting on main thread.");
                _gameWindow.Run(); // This blocks the main thread
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"FluidEngine Client: Error running GameWindow on main thread: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("FluidEngine Client: GameWindow on main thread finished. Signalling IPC client to stop.");
            // Signal IPC thread to stop if UI closes unexpectedly or finishes
            _ipcCancellationTokenSource.Cancel();
        }

        Console.WriteLine("FluidEngine Client: Waiting for IPC client task to finish...");
        await pipeClientTask; // Wait for the pipe client background task to complete

        Console.WriteLine("FluidEngine Client: All processes stopped.");
        Console.ReadKey(); // Keep console open for viewing messages
    }

    private static async Task RunPipeClientAsync(CancellationToken cancellationToken)
    {
        // Give the game window a moment to initialize before trying to connect
        await Task.Delay(2000, cancellationToken);

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                using (var clientPipe = new NamedPipeClientStream(
                    ".", // Server name (local machine)
                    PipeName,
                    PipeDirection.InOut,
                    PipeOptions.Asynchronous | PipeOptions.WriteThrough))
                {
                    Console.WriteLine($"FluidEngine Client: Attempting to connect to pipe '{PipeName}'...");

                    var connectTask = clientPipe.ConnectAsync(cancellationToken);
                    await connectTask;

                    if (cancellationToken.IsCancellationRequested)
                    {
                        Console.WriteLine("FluidEngine Client: Connection attempt cancelled.");
                        return;
                    }

                    Console.WriteLine("FluidEngine Client: Connected to server.");

                    using (var writer = new StreamWriter(clientPipe))
                    using (var reader = new StreamReader(clientPipe))
                    {
                        writer.AutoFlush = true;

                        while (!cancellationToken.IsCancellationRequested && clientPipe.IsConnected)
                        {
                            try
                            {
                                var readTask = reader.ReadLineAsync();
                                var completedTask = await Task.WhenAny(readTask, Task.Delay(Timeout.Infinite, cancellationToken));

                                if (completedTask == readTask)
                                {
                                    string command = await readTask;
                                    if (command == null)
                                    {
                                        Console.WriteLine("FluidEngine Client: Server disconnected gracefully.");
                                        break;
                                    }

                                    Console.WriteLine($"FluidEngine Client: Received command: '{command}'");

                                    string response = await ProcessCommand(command);
                                    Console.WriteLine($"FluidEngine Client: Sending response: '{response}'");
                                    await writer.WriteLineAsync(response);
                                    await writer.FlushAsync();
                                }
                                else
                                {
                                    Console.WriteLine("FluidEngine Client: Read operation cancelled.");
                                    break;
                                }
                            }
                            catch (IOException ex) when (ex.HResult == unchecked((int)0x800700E7))
                            {
                                Console.WriteLine($"FluidEngine Client: Server disconnected due to broken pipe. HResult: {ex.HResult}");
                                break;
                            }
                            catch (OperationCanceledException)
                            {
                                Console.WriteLine("FluidEngine Client: IPC interaction cancelled.");
                                break;
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"FluidEngine Client: Error during IPC interaction: {ex.Message}");
                                break;
                            }
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("FluidEngine Client: Pipe client loop cancelled.");
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FluidEngine Client: Error in pipe client loop: {ex.Message}. Retrying in 5 seconds...");
                await Task.Delay(5000, cancellationToken);
            }

            await Task.Delay(1000, cancellationToken);
        }

        Console.WriteLine("FluidEngine Client: IPC client exiting gracefully.");
        // When IPC client finishes, ensure the GameWindow is also closing if it hasn't already
        if (_gameWindow != null && !_gameWindow.IsExiting)
        {
            _gameWindow.Close(); // Request the GameWindow to close itself
        }
    }

    private static async Task<string> ProcessCommand(string command)
    {
        // This check ensures we don't try to interact with a non-existent or uninitialized window.
        // It's still possible for _gameWindow to be null if the main thread hasn't assigned it yet.
        // The Task.Delay(2000) in RunPipeClientAsync helps with initialization race conditions.
        if (_gameWindow == null)
        {
            Console.WriteLine("FluidEngine Client: Warning - GameWindow not yet initialized when processing command.");
            return "ERROR: SIMULATION_NOT_READY (Window null)";
        }

        if (command.StartsWith("UPDATE-SIMULATION-PROPERTIES:"))
        {
            var data = UpdateSimulationProperties.FromCsvString(command.Split(":")[1]);
            data.SetSimulationProperties();

            Console.WriteLine("FluidEngine Client: Updating simulation properties...");
        }

        return "UNKNOWN_COMMAND";
    }
}