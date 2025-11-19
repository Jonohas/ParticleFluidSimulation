namespace FluidEngine;

public abstract class Program
{
    public static void Main(string[] args)
    {
        // This line creates a new instance, and wraps the instance in a using statement so it's automatically disposed once we've exited the block.
        using (SimulationProgram game = new SimulationProgram(800, 600, "Fluid simulation"))
        {
            game.Run();
        }
    }
}