using OpenGL;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Shared.Properties;

namespace FluidEngine.Simulation;

// using (SimulationProgram game = new SimulationProgram(800, 600, "Fluid simulation"))
// {
//     game.Run();
// }

public class SimulationProgram : GameWindow
{
    private static FluidSimulation simulation;

    private Vector2 Scale;

    public SimulationProgram(int width, int height, string title)
        : base(GameWindowSettings.Default, new NativeWindowSettings() { ClientSize = (width, height), Title = title, StartFocused = true})
    {
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);

        GLFWProvider.SetErrorCallback( (errorCode, description) => {
            if (description.Contains("Wayland: The platform does not provide the window position")) {
                // Log the warning or ignore the error
                Console.WriteLine($"Warning: {description}");
            } else {
                // Handle other errors or re-throw if they are critical
                Console.Error.WriteLine($"GLFW Error: {errorCode} - {description}");
            }
        });


        simulation = new FluidSimulation(1000, 0, width, 0, height);
        WindowProperties.Instance.UpdateSize(width, height);

        // Disable V-Sync if you're manually controlling frequency,
        // otherwise V-Sync will override or conflict.
        VSync = VSyncMode.Off;

        // If your simulation logic is also in OnUpdateFrame, you might set this too:
        UpdateFrequency = 120.0; // Target 60 updates per second for simulation logic
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.1f, 0.1f, 0.2f, 1.0f);
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit);

        simulation.Draw();

        SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        simulation.Update();

        if (KeyboardState.IsKeyDown(Keys.Escape))
        {
            Close();
        }
    }

    protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
    {
        base.OnFramebufferResize(e);
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
        WindowProperties.Instance.UpdateSize(ClientSize.X, ClientSize.Y);
        simulation.SetBoundary(0, ClientSize.X, 0, ClientSize.Y);
    }

    protected override void OnUnload()
    {
        base.OnUnload();

        // Dispose the ShaderStore which will in turn dispose all ShaderPrograms it manages.
        ShaderStore.Instance.Dispose();
    }
}