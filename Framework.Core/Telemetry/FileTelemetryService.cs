using System.Text.Json;
using Framework.Core.Configuration;
using Framework.Core.Logging;

namespace Framework.Core.Telemetry;

public class FileTelemetryService : ITelemetryService
{
    private readonly TelemetrySettings _settings;
    private readonly IFrameworkLogger _logger;
    private readonly string _outputPath;
    private readonly List<TestExecutionTelemetry> _testExecutions = new();

    public FileTelemetryService(TelemetrySettings settings, IFrameworkLogger logger)
    {
        _settings = settings;
        _logger = logger;
        _outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Telemetry", "test-execution-telemetry.json");
    }

    public Task InitializeAsync()
    {
        var directory = Path.GetDirectoryName(_outputPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        _logger.LogInformation($"File Telemetry Service initialized. Output: {_outputPath}");
        return Task.CompletedTask;
    }

    public async Task SendTestRunTelemetryAsync(TestRunTelemetry telemetry)
    {
        try
        {
            var runPath = Path.Combine(Path.GetDirectoryName(_outputPath) ?? ".", 
                $"test-run-{DateTime.Now:yyyyMMddHHmmss}.json");
            
            var json = JsonSerializer.Serialize(telemetry, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await File.WriteAllTextAsync(runPath, json);
            _logger.LogInformation($"Test run telemetry saved to: {runPath}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error saving test run telemetry: {ex.Message}", ex);
        }
    }

    public Task SendTestExecutionTelemetryAsync(TestExecutionTelemetry telemetry)
    {
        if (_settings.CollectTestNames)
        {
            _testExecutions.Add(telemetry);
        }
        return Task.CompletedTask;
    }

    public async Task FlushAsync()
    {
        if (_testExecutions.Count == 0) return;

        try
        {
            var executions = _testExecutions.ToList();
            _testExecutions.Clear();

            var json = JsonSerializer.Serialize(executions, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await File.AppendAllTextAsync(_outputPath, json + Environment.NewLine);
            _logger.LogInformation($"Flushed {executions.Count} test execution records");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error flushing test execution telemetry: {ex.Message}", ex);
        }
    }

    public Task DisposeAsync()
    {
        FlushAsync().Wait();
        return Task.CompletedTask;
    }
}

