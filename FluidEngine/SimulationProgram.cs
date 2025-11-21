using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace FluidEngine;

// using (SimulationProgram game = new SimulationProgram(800, 600, "Fluid simulation"))
// {
//     game.Run();
// }

public class SimulationProgram : GameWindow
{
    private static FluidSimulation simulation;

    public SimulationProgram(int width, int height, string title)
        : base(GameWindowSettings.Default, new NativeWindowSettings() { ClientSize = (width, height), Title = title })
    {
        simulation = new FluidSimulation(5000, 0, width, 0, height);
        WindowSettings.Instance.UpdateSize(width, height);

        // Disable V-Sync if you're manually controlling frequency,
        // otherwise V-Sync will override or conflict.
        VSync = VSyncMode.Off;

        // If your simulation logic is also in OnUpdateFrame, you might set this too:
        UpdateFrequency = 60.0; // Target 60 updates per second for simulation logic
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
        GL.Viewport(0, 0, e.Width, e.Height);
        WindowSettings.Instance.UpdateSize(e.Width, e.Height);
        simulation.SetBoundary(0, e.Width, 0, e.Height);
    }

    protected override void OnUnload()
    {
        base.OnUnload();

        // Dispose the ShaderStore which will in turn dispose all ShaderPrograms it manages.
        ShaderStore.Instance.Dispose();
    }
}