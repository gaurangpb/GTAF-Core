using System.Security.Cryptography;
using System.Text;
using Framework.Core.Configuration;
using Framework.Core.Logging;

namespace Framework.Core.Telemetry;

public class TelemetryCollector
{
    private readonly ITelemetryService? _telemetryService;
    private readonly TelemetrySettings _settings;
    private readonly IFrameworkLogger _logger;
    private readonly TestRunTelemetry _testRunTelemetry;
    private readonly Dictionary<string, TestTypeStatistics> _testTypeStats = new();
    private readonly Dictionary<string, BrowserStatistics> _browserStats = new();
    private DateTime _testRunStartTime;
    private bool _testRunStarted = false;

    public TelemetryCollector(ITelemetryService? telemetryService, TelemetrySettings settings, IFrameworkLogger logger)
    {
        _telemetryService = telemetryService;
        _settings = settings;
        _logger = logger;
        _testRunTelemetry = new TestRunTelemetry();
    }

    public void StartTestRun()
    {
        if (!_settings.Enabled || _telemetryService == null) return;
        if (_testRunStarted) return;

        _testRunStartTime = DateTime.UtcNow;
        _testRunTelemetry.TestRunStartTime = _testRunStartTime;
        _testRunTelemetry.FrameworkVersion = GetFrameworkVersion();
        _testRunTelemetry.ClientProjectHash = GetClientProjectHash();
        _testRunTelemetry.ClientProjectName = GetClientProjectName();

        if (_settings.CollectEnvironmentInfo)
        {
            _testRunTelemetry.Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown";
            _testRunTelemetry.MachineName = Environment.MachineName;
            _testRunTelemetry.OperatingSystem = Environment.OSVersion.ToString();
            _testRunTelemetry.DotNetVersion = Environment.Version.ToString();
        }

        _testRunStarted = true;
        _logger.LogInformation("Telemetry collection started");
    }

    public void RecordTestExecution(string testName, string testType, string? browserType, string outcome, TimeSpan duration, DateTime startTime, DateTime endTime)
    {
        if (!_settings.Enabled || _telemetryService == null) return;

        // Update test run statistics
        _testRunTelemetry.TotalTestCount++;
        
        switch (outcome.ToUpper())
        {
            case "PASSED":
                _testRunTelemetry.PassedTestCount++;
                break;
            case "FAILED":
                _testRunTelemetry.FailedTestCount++;
                break;
            case "SKIPPED":
                _testRunTelemetry.SkippedTestCount++;
                break;
        }

        // Update test type statistics
        if (!_testTypeStats.ContainsKey(testType))
        {
            _testTypeStats[testType] = new TestTypeStatistics { TestType = testType };
        }
        
        var typeStat = _testTypeStats[testType];
        typeStat.TestCount++;
        typeStat.TotalExecutionTime = typeStat.TotalExecutionTime.Add(duration);
        
        if (outcome.ToUpper() == "PASSED")
            typeStat.PassedCount++;
        else if (outcome.ToUpper() == "FAILED")
            typeStat.FailedCount++;

        // Update browser statistics (for UI tests)
        if (!string.IsNullOrEmpty(browserType))
        {
            if (!_browserStats.ContainsKey(browserType))
            {
                _browserStats[browserType] = new BrowserStatistics { BrowserType = browserType };
            }
            
            var browserStat = _browserStats[browserType];
            browserStat.TestCount++;
            browserStat.TotalExecutionTime = browserStat.TotalExecutionTime.Add(duration);
        }

        // Send individual test execution telemetry if enabled
        if (_settings.CollectTestNames)
        {
            var telemetry = new TestExecutionTelemetry
            {
                TestName = testName,
                TestType = testType,
                BrowserType = browserType,
                Outcome = outcome,
                Duration = duration,
                StartTime = startTime,
                EndTime = endTime
            };

            _telemetryService.SendTestExecutionTelemetryAsync(telemetry).ContinueWith(task =>
            {
                if (task.IsFaulted)
                {
                    _logger.LogError($"Error sending test execution telemetry: {task.Exception?.Message}");
                }
            }, TaskContinuationOptions.OnlyOnFaulted);
        }
    }

    public async Task EndTestRunAsync()
    {
        if (!_settings.Enabled || _telemetryService == null || !_testRunStarted) return;

        try
        {
            _testRunTelemetry.TestRunEndTime = DateTime.UtcNow;
            _testRunTelemetry.TotalExecutionTime = _testRunTelemetry.TestRunEndTime - _testRunStartTime;
            _testRunTelemetry.TestTypeStats = _testTypeStats.Values.ToList();
            _testRunTelemetry.BrowserStats = _browserStats.Values.ToList();

            await _telemetryService.SendTestRunTelemetryAsync(_testRunTelemetry);
            await _telemetryService.FlushAsync();

            _logger.LogInformation($"Telemetry sent: {_testRunTelemetry.TotalTestCount} tests, {_testRunTelemetry.TotalExecutionTime.TotalSeconds:F2}s");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error sending test run telemetry: {ex.Message}", ex);
        }
    }

    private static string GetFrameworkVersion()
    {
        var assembly = System.Reflection.Assembly.GetExecutingAssembly();
        var version = assembly.GetName().Version?.ToString() ?? "1.0.0";
        return version;
    }

    private static string GetClientProjectHash()
    {
        try
        {
            // Get the entry assembly (the test project, not the framework)
            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();
            if (entryAssembly == null)
            {
                // Fallback to any loaded assembly that's not Framework.Core
                entryAssembly = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => !a.FullName?.Contains("Framework.Core") ?? false);
            }

            if (entryAssembly != null)
            {
                var assemblyName = entryAssembly.GetName().Name ?? "Unknown";
                return HashString(assemblyName);
            }
        }
        catch
        {
            // Ignore errors
        }

        return HashString("Unknown");
    }

    private static string GetClientProjectName()
    {
        try
        {
            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();
            if (entryAssembly == null)
            {
                entryAssembly = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => !a.FullName?.Contains("Framework.Core") ?? false);
            }

            return entryAssembly?.GetName().Name ?? "Unknown";
        }
        catch
        {
            return "Unknown";
        }
    }

    private static string HashString(string input)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hash).Substring(0, 16); // First 16 chars of hash
    }
}

