using Microsoft.Extensions.Logging;

namespace Framework.Core.Logging;

public class FrameworkLogger : IFrameworkLogger
{
    public ILogger Logger { get; }

    public FrameworkLogger(ILogger<FrameworkLogger> logger)
    {
        Logger = logger;
    }

    public void LogInformation(string message)
    {
        Logger.LogInformation(message);
    }

    public void LogWarning(string message)
    {
        Logger.LogWarning(message);
    }

    public void LogError(string message, Exception? exception = null)
    {
        Logger.LogError(exception, message);
    }

    public void LogDebug(string message)
    {
        Logger.LogDebug(message);
    }
}

