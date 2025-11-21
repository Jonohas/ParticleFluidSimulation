using System.Reflection;

namespace Shared;

public abstract class Singleton<T> where T : Singleton<T>
{
    private static T s_instance;
    private static readonly object s_lock = new object();

    /// <summary>
    /// Gets the single instance of the derived singleton class.
    /// This property is thread-safe.
    /// </summary>
    public static T Instance
    {
        get
        {
            // Double-checked locking to ensure thread-safe lazy initialization
            if (s_instance == null)
            {
                lock (s_lock)
                {
                    if (s_instance == null)
                    {
                        // Use reflection to find a private or protected parameterless constructor
                        // to instantiate the derived class.
                        // This prevents external classes from creating instances directly.
                        s_instance = (T)typeof(T)
                            .GetConstructor(
                                BindingFlags.Instance | BindingFlags.NonPublic,
                                null,
                                Type.EmptyTypes,
                                null
                            )
                            ?.Invoke(null);

                        if (s_instance == null)
                        {
                            throw new InvalidOperationException(
                                $"A private or protected parameterless constructor is "
                                    + $"missing in the singleton class {typeof(T).Name}."
                            );
                        }
                    }
                }
            }
            return s_instance;
        }
    }

    /// <summary>
    /// Protected constructor to prevent direct instantiation of the base class.
    /// Derived singleton classes must declare a private or protected parameterless constructor.
    /// </summary>
    protected Singleton()
    {
        // Check to prevent accidental direct instantiation if reflection somehow bypasses
        // the constructor check, or if a derived class doesn't follow the pattern.
        if (s_instance != null)
        {
            throw new InvalidOperationException(
                "Attempted to create a new instance of a singleton class. "
                    + "Use the 'Instance' property instead."
            );
        }
    }
}