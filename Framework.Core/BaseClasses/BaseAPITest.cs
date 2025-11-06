using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Framework.Core.Configuration;
using Framework.Core.Logging;
using Framework.Core.Reporting;
using Framework.Core.DependencyInjection;
using Framework.Core.Telemetry;
using System.Net.Http;

namespace Framework.Core.BaseClasses;

public abstract class BaseAPITest
{
    protected HttpClient HttpClient { get; private set; } = null!;
    protected IFrameworkLogger Logger { get; private set; } = null!;
    protected IConfiguration Configuration { get; private set; } = null!;
    protected FrameworkConfiguration FrameworkConfig { get; private set; } = null!;
    protected ReportingManager ReportingManager { get; private set; } = null!;
    protected TestContext TestContext { get; private set; } = null!;

    private IServiceProvider? _serviceProvider;
    private TelemetryCollector? _telemetryCollector;
    private DateTime _testStartTime;

    [OneTimeSetUp]
    public virtual void FrameworkInitialization()
    {
        // Build configuration
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
        var config = Framework.Core.Configuration.ConfigurationManager.BuildConfiguration(environment);
        Configuration = config;
        FrameworkConfig = new Framework.Core.Configuration.ConfigurationManager(config).FrameworkConfig;

        // Setup DI
        var services = new ServiceCollection();
        services.AddFrameworkCore(config);
        services.AddHttpClient();
        _serviceProvider = services.BuildServiceProvider();

        // Initialize services
        Logger = _serviceProvider.GetRequiredService<IFrameworkLogger>();
        ReportingManager = _serviceProvider.GetRequiredService<ReportingManager>();
        _telemetryCollector = _serviceProvider.GetService<TelemetryCollector>();
        
        // Start telemetry collection
        _telemetryCollector?.StartTestRun();
        
        // Initialize telemetry service if enabled
        if (FrameworkConfig.Telemetry.Enabled)
        {
            var telemetryService = _serviceProvider.GetService<ITelemetryService>();
            if (telemetryService != null)
            {
                telemetryService.InitializeAsync().Wait();
            }
        }

        // Create HTTP client
        var httpClientFactory = _serviceProvider.GetRequiredService<IHttpClientFactory>();
        HttpClient = httpClientFactory.CreateClient();

        Logger.LogInformation("API Test Framework initialization completed");
    }

    [SetUp]
    public void TestInitialization()
    {
        TestContext = TestContext.CurrentContext;
        _testStartTime = DateTime.UtcNow;
        Logger.LogInformation($"Starting API test: {TestContext.Test.Name}");

        // Start test in ExtentReports
        if (FrameworkConfig.Reporting.ExtentReports.Enabled)
        {
            ReportingManager.StartTest(TestContext.Test.Name, TestContext.Test.Properties.Get("Description")?.ToString());
        }

        // Call test-specific setup (can be overridden by test classes)
        SetUpTest();
    }

    /// <summary>
    /// Override this method in test classes to perform test-specific initialization
    /// (e.g., creating API clients, etc.). This is called automatically
    /// after the base framework initialization is complete.
    /// </summary>
    protected virtual void SetUpTest()
    {
        // Default implementation does nothing - test classes can override
    }

    [TearDown]
    public virtual void TestCleanup()
    {
        try
        {
            var result = new TestResultCollector
            {
                TestName = TestContext.Test.Name,
                Duration = TimeSpan.Zero // Duration tracking may need to be implemented manually in NUnit 4
            };

            var outcome = TestContext.CurrentContext.Result.Outcome.Status switch
            {
                TestStatus.Passed => "Passed",
                TestStatus.Failed => "Failed",
                TestStatus.Skipped => "Skipped",
                TestStatus.Inconclusive => "Inconclusive",
                _ => "Unknown"
            };

            result.Outcome = outcome;

            if (outcome == "Failed")
            {
                result.ErrorMessage = TestContext.CurrentContext.Result.Message;
                result.StackTrace = TestContext.CurrentContext.Result.StackTrace;
            }

            ReportingManager.EndTestAsync(result).Wait();
            
            // Record telemetry
            var testEndTime = DateTime.UtcNow;
            var duration = testEndTime - _testStartTime;
            
            _telemetryCollector?.RecordTestExecution(
                TestContext.Test.Name,
                "API",
                null,
                outcome,
                duration,
                _testStartTime,
                testEndTime);
            
            Logger.LogInformation($"API Test completed: {TestContext.Test.Name} - {outcome}");
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error during API test cleanup: {ex.Message}", ex);
        }
    }

    [OneTimeTearDown]
    public virtual void FrameworkCleanup()
    {
        try
        {
            ReportingManager.CompleteTestRunAsync().Wait();
            
            // End telemetry collection
            _telemetryCollector?.EndTestRunAsync().Wait();
            
            HttpClient?.Dispose();
            Logger.LogInformation("API Test Framework cleanup completed");
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error during API framework cleanup: {ex.Message}", ex);
        }
        finally
        {
            // Dispose telemetry service
            if (FrameworkConfig.Telemetry.Enabled && _serviceProvider != null)
            {
                var telemetryService = _serviceProvider.GetService<ITelemetryService>();
                if (telemetryService is IAsyncDisposable asyncDisposable)
                {
                    asyncDisposable.DisposeAsync().AsTask().Wait();
                }
            }
            
            if (_serviceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}

