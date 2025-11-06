using Microsoft.Extensions.Configuration;

namespace Framework.Core.DriverManagement;

/// <summary>
/// Provides thread-local access to DriverContext and Configuration for page objects.
/// This eliminates the need to pass these dependencies through page constructors.
/// </summary>
public static class PageContextProvider
{
    private static readonly ThreadLocal<DriverContext?> _driverContext = new(() => null);
    private static readonly ThreadLocal<IConfiguration?> _configuration = new(() => null);

    /// <summary>
    /// Sets the current thread's DriverContext.
    /// </summary>
    public static void SetDriverContext(DriverContext driverContext)
    {
        _driverContext.Value = driverContext;
    }

    /// <summary>
    /// Gets the current thread's DriverContext.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when DriverContext has not been set for the current thread.</exception>
    public static DriverContext GetDriverContext()
    {
        if (_driverContext.Value == null)
        {
            throw new InvalidOperationException(
                "DriverContext has not been initialized. Ensure the test inherits from BaseUITest and TestInitialization() has been called.");
        }
        return _driverContext.Value;
    }

    /// <summary>
    /// Sets the current thread's Configuration.
    /// </summary>
    public static void SetConfiguration(IConfiguration configuration)
    {
        _configuration.Value = configuration;
    }

    /// <summary>
    /// Gets the current thread's Configuration.
    /// </summary>
    /// <returns>The configuration, or null if not set.</returns>
    public static IConfiguration? GetConfiguration()
    {
        return _configuration.Value;
    }

    /// <summary>
    /// Clears the thread-local context (useful for cleanup).
    /// </summary>
    public static void Clear()
    {
        _driverContext.Value = null;
        _configuration.Value = null;
    }
}

