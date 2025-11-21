using System.IO.Pipes;
using System.Text.Json;
using FluidEngine.Simulation;
using Shared;

namespace FluidEngine;

public abstract class Program
{
    private const string PipeName = "FluidEngineSimPipe";
    private static SimulationProgram _gameWindow; // Reference to your OpenTK GameWindow
    private static CancellationTokenSource _ipcCancellationTokenSource;

    public static async Task Main(string[] args)
    {
        using (_gameWindow = new SimulationProgram(800, 600, "Fluid simulation"))
        {
            _gameWindow.Run(); // This blocks the main thread
        }
    }
}