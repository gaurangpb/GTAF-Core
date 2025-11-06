using Microsoft.Extensions.Logging;

namespace Framework.Core.Logging;

public interface IFrameworkLogger
{
    void LogInformation(string message);
    void LogWarning(string message);
    void LogError(string message, Exception? exception = null);
    void LogDebug(string message);
    ILogger Logger { get; }
}

