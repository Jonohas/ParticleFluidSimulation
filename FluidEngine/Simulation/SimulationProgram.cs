using OpenGL;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Shared.Properties;

namespace FluidEngine.Simulation;


public class SimulationProgram : GameWindow
{
    private static FluidSimulation simulation;

    private Vector2 Scale;

    private double _timeAccumulator = 0.0;
    // It's crucial to use a fixed time step for physics calculations to ensure
    // stability. This value represents a 120Hz physics update rate,
    // independent of the rendering frame rate.
    private const double FixedDeltaTime = 1.0 / 120.0;


    public SimulationProgram()
        : base(GameWindowSettings.Default, new NativeWindowSettings() { ClientSize = WindowProperties.Instance.Size, Title = "Particle fluid simulation", StartFocused = true})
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

        simulation = new FluidSimulation(0, WindowProperties.Instance.Width, 0, WindowProperties.Instance.Height);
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

        // Add the real (variable) frame time to the accumulator.
        _timeAccumulator += args.Time;

        // Update the simulation with fixed steps until the accumulator is drained.
        while (_timeAccumulator >= FixedDeltaTime)
        {
            // NOTE: You must change the signature of the Update method in your
            // FluidSimulation class from:
            // public void Update()
            // to:
            // public void Update(float dt)
            simulation.Update((float)FixedDeltaTime);
            _timeAccumulator -= FixedDeltaTime;
        }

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
        simulation.SetBoundary(0, ClientSize.X,0, ClientSize.Y);
    }

    protected override void OnUnload()
    {
        base.OnUnload();

        // Dispose the ShaderStore which will in turn dispose all ShaderPrograms it manages.
        ShaderStore.Instance.Dispose();
    }
}