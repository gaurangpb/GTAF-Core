using System.Net.Http;
using System.Text;
using System.Text.Json;
using Framework.Core.Configuration;
using Framework.Core.Logging;

namespace Framework.Core.Telemetry;

public class HttpTelemetryService : ITelemetryService
{
    private readonly TelemetrySettings _settings;
    private readonly IFrameworkLogger _logger;
    private readonly HttpClient _httpClient;
    private readonly Queue<TestExecutionTelemetry> _testExecutionQueue;
    private readonly System.Timers.Timer? _flushTimer;

    public HttpTelemetryService(TelemetrySettings settings, IFrameworkLogger logger, HttpClient httpClient)
    {
        _settings = settings;
        _logger = logger;
        _httpClient = httpClient;
        _testExecutionQueue = new Queue<TestExecutionTelemetry>();

        if (!string.IsNullOrEmpty(_settings.EndpointUrl))
        {
            _httpClient.BaseAddress = new Uri(_settings.EndpointUrl);
        }

        if (!string.IsNullOrEmpty(_settings.ApiKey))
        {
            _httpClient.DefaultRequestHeaders.Add("X-API-Key", _settings.ApiKey);
        }

        _httpClient.DefaultRequestHeaders.Add("User-Agent", $"Framework.Core/{GetFrameworkVersion()}");

        // Setup periodic flush
        if (_settings.FlushIntervalSeconds > 0)
        {
            _flushTimer = new System.Timers.Timer(_settings.FlushIntervalSeconds * 1000);
            _flushTimer.Elapsed += async (sender, e) => await FlushAsync();
            _flushTimer.AutoReset = true;
            _flushTimer.Start();
        }
    }

    public Task InitializeAsync()
    {
        _logger.LogInformation("HTTP Telemetry Service initialized");
        return Task.CompletedTask;
    }

    public async Task SendTestRunTelemetryAsync(TestRunTelemetry telemetry)
    {
        try
        {
            var json = JsonSerializer.Serialize(telemetry, new JsonSerializerOptions
            {
                WriteIndented = false,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/telemetry/testrun", content);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogDebug("Test run telemetry sent successfully");
            }
            else
            {
                _logger.LogWarning($"Failed to send test run telemetry: {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error sending test run telemetry: {ex.Message}", ex);
        }
    }

    public async Task SendTestExecutionTelemetryAsync(TestExecutionTelemetry telemetry)
    {
        if (_settings.CollectTestNames)
        {
            _testExecutionQueue.Enqueue(telemetry);
        }

        // Batch send if queue reaches batch size
        if (_testExecutionQueue.Count >= _settings.BatchSize)
        {
            await FlushTestExecutionsAsync();
        }
    }

    public async Task FlushAsync()
    {
        await FlushTestExecutionsAsync();
    }

    private async Task FlushTestExecutionsAsync()
    {
        if (_testExecutionQueue.Count == 0) return;

        try
        {
            var telemetries = new List<TestExecutionTelemetry>();
            while (_testExecutionQueue.Count > 0)
            {
                telemetries.Add(_testExecutionQueue.Dequeue());
            }

            var json = JsonSerializer.Serialize(telemetries, new JsonSerializerOptions
            {
                WriteIndented = false,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/telemetry/testexecutions", content);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogDebug($"Sent {telemetries.Count} test execution telemetry records");
            }
            else
            {
                _logger.LogWarning($"Failed to send test execution telemetry: {response.StatusCode}");
                // Re-queue failed items
                foreach (var item in telemetries)
                {
                    _testExecutionQueue.Enqueue(item);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error flushing test execution telemetry: {ex.Message}", ex);
        }
    }

    public async Task DisposeAsync()
    {
        _flushTimer?.Stop();
        _flushTimer?.Dispose();
        await FlushAsync();
        _httpClient?.Dispose();
    }

    private static string GetFrameworkVersion()
    {
        var assembly = System.Reflection.Assembly.GetExecutingAssembly();
        var version = assembly.GetName().Version?.ToString() ?? "1.0.0";
        return version;
    }
}

