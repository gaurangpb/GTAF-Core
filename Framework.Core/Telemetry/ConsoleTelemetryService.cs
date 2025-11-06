using System.Text.Json;
using Framework.Core.Configuration;
using Framework.Core.Logging;

namespace Framework.Core.Telemetry;

public class ConsoleTelemetryService : ITelemetryService
{
    private readonly TelemetrySettings _settings;
    private readonly IFrameworkLogger _logger;

    public ConsoleTelemetryService(TelemetrySettings settings, IFrameworkLogger logger)
    {
        _settings = settings;
        _logger = logger;
    }

    public Task InitializeAsync()
    {
        _logger.LogInformation("Console Telemetry Service initialized (for debugging)");
        return Task.CompletedTask;
    }

    public Task SendTestRunTelemetryAsync(TestRunTelemetry telemetry)
    {
        var json = JsonSerializer.Serialize(telemetry, new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        Console.WriteLine("=== Test Run Telemetry ===");
        Console.WriteLine(json);
        Console.WriteLine("==========================");
        return Task.CompletedTask;
    }

    public Task SendTestExecutionTelemetryAsync(TestExecutionTelemetry telemetry)
    {
        if (_settings.CollectTestNames)
        {
            var json = JsonSerializer.Serialize(telemetry, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            Console.WriteLine($"Test Execution: {json}");
        }
        return Task.CompletedTask;
    }

    public Task FlushAsync()
    {
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }
}

