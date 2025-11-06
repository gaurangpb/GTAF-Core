using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Framework.Core.Configuration;
using Framework.Core.DriverManagement;
using Framework.Core.Logging;
using Framework.Core.Reporting;
using Framework.Core.Attributes;
using Framework.Core.DependencyInjection;
using Framework.Core.Telemetry;
using System.Reflection;

namespace Framework.Core.BaseClasses;

public abstract class BaseUITest
{
    protected DriverContext DriverContext { get; private set; } = null!;
    protected IFrameworkLogger Logger { get; private set; } = null!;
    protected IConfiguration Configuration { get; private set; } = null!;
    protected FrameworkConfiguration FrameworkConfig { get; private set; } = null!;
    protected ReportingManager ReportingManager { get; private set; } = null!;
    protected TestContext TestContext { get; private set; } = null!;

    private IDriverManager? _driverManager;
    protected IServiceProvider? _serviceProvider;
    private int? _testCaseId;
    private int? _testPointId;
    private int? _testSuiteId;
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
        _serviceProvider = services.BuildServiceProvider();

        // Initialize services
        Logger = _serviceProvider.GetRequiredService<IFrameworkLogger>();
        ReportingManager = _serviceProvider.GetRequiredService<ReportingManager>();
        _driverManager = _serviceProvider.GetRequiredService<IDriverManager>();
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

        // Get test suite ID from attribute or config
        var suiteAttribute = GetType().GetCustomAttribute<AdoTestSuiteAttribute>();
        _testSuiteId = suiteAttribute?.TestSuiteId ?? FrameworkConfig.Reporting.AzureDevOps.TestSuiteId;

        // Initialize ADO test run if enabled
        if (FrameworkConfig.Reporting.AzureDevOps.Enabled && FrameworkConfig.Reporting.AzureDevOps.CreateTestRun)
        {
            var runTitle = FrameworkConfig.Reporting.AzureDevOps.TestRunTitle
                .Replace("{DateTime}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                .Replace("{Environment}", environment);

            ReportingManager.InitializeTestRunAsync(
                FrameworkConfig.Reporting.AzureDevOps.TestPlanId,
                _testSuiteId ?? 0,
                runTitle).Wait();
        }

        Logger.LogInformation("Framework initialization completed");
    }

    [SetUp]
    public virtual void TestInitialization()
    {
        TestContext = TestContext.CurrentContext;
        _testStartTime = DateTime.UtcNow;

        Logger.LogInformation($"Starting test: {TestContext.Test.Name}");

        // Get test case ID from attribute
        var testMethod = GetType().GetMethod(TestContext.Test.MethodName ?? "");
        var testCaseAttribute = testMethod?.GetCustomAttribute<AdoTestCaseAttribute>();
        _testCaseId = testCaseAttribute?.TestCaseId;
        _testPointId = testCaseAttribute?.TestPointId;

        // Initialize driver
        if (_driverManager == null)
        {
            throw new InvalidOperationException("DriverManager not initialized");
        }

        var browserType = FrameworkConfig.WebDriver.BrowserType;
        Logger.LogInformation($"Creating driver for browser: {browserType}");

        _driverManager.CreateDriver(FrameworkConfig.WebDriver);
        DriverContext = _driverManager.GetDriverContext();

        // Register DriverContext and Configuration with PageContextProvider for page objects
        PageContextProvider.SetDriverContext(DriverContext);
        PageContextProvider.SetConfiguration(Configuration);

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
    /// (e.g., creating page objects, API clients, etc.). This is called automatically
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
                TestCaseId = _testCaseId,
                TestPointId = _testPointId,
                Duration = TimeSpan.Zero // Duration tracking may need to be implemented manually in NUnit 4
            };

            // Capture test outcome
            var outcome = TestContext.CurrentContext.Result.Outcome.Status switch
            {
                TestStatus.Passed => "Passed",
                TestStatus.Failed => "Failed",
                TestStatus.Skipped => "Skipped",
                TestStatus.Inconclusive => "Inconclusive",
                _ => "Unknown"
            };

            result.Outcome = outcome;

            // If failed, capture additional information
            if (outcome == "Failed")
            {
                result.ErrorMessage = TestContext.CurrentContext.Result.Message;
                result.StackTrace = TestContext.CurrentContext.Result.StackTrace;

                // Capture screenshot
                if (DriverContext != null)
                {
                    try
                    {
                        var screenshotDir = Path.Combine(Directory.GetCurrentDirectory(), "TestResults", "Screenshots");
                        if (!Directory.Exists(screenshotDir))
                        {
                            Directory.CreateDirectory(screenshotDir);
                        }

                        var screenshotPath = Path.Combine(screenshotDir, $"{TestContext.Test.Name}_{DateTime.Now:yyyyMMddHHmmss}.png");
                        DriverContext.SaveScreenshot(screenshotPath);
                        result.ScreenshotPath = screenshotPath;
                        Logger.LogInformation($"Screenshot saved: {screenshotPath}");
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError($"Failed to capture screenshot: {ex.Message}", ex);
                    }

                    // Capture browser logs
                    try
                    {
                        var logs = DriverContext.Driver.Manage().Logs;
                        var logEntries = logs.GetLog(OpenQA.Selenium.LogType.Browser);
                        result.BrowserLogs = string.Join("\n", logEntries.Select(log => log.ToString()));
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWarning($"Failed to capture browser logs: {ex.Message}");
                    }

                    // Capture page source
                    try
                    {
                        result.PageSource = DriverContext.GetPageSource();
                    }
                    catch (Exception ex)
                    {
                        Logger.LogWarning($"Failed to capture page source: {ex.Message}");
                    }
                }
            }

            // Update reports
            ReportingManager.EndTestAsync(result).Wait();

            // Record telemetry
            var testEndTime = DateTime.UtcNow;
            var duration = testEndTime - _testStartTime;

            // Determine test type - check if this class inherits from BaseIntegrationTest
            var testType = typeof(BaseIntegrationTest).IsAssignableFrom(GetType()) && GetType() != typeof(BaseIntegrationTest) ? "Integration" : "UI";

            _telemetryCollector?.RecordTestExecution(
                TestContext.Test.Name,
                testType,
                FrameworkConfig.WebDriver.BrowserType,
                outcome,
                duration,
                _testStartTime,
                testEndTime);

            Logger.LogInformation($"Test completed: {TestContext.Test.Name} - {outcome}");
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error during test cleanup: {ex.Message}", ex);
        }
        finally
        {
            // Clear page context
            PageContextProvider.Clear();

            // Quit driver
            if (_driverManager != null)
            {
                try
                {
                    _driverManager.QuitDriver();
                }
                catch (Exception ex)
                {
                    Logger.LogError($"Error quitting driver: {ex.Message}", ex);
                }
            }
        }
    }

    [OneTimeTearDown]
    public virtual void FrameworkCleanup()
    {
        try
        {
            // Finalize reports
            ReportingManager.CompleteTestRunAsync().Wait();

            // End telemetry collection
            _telemetryCollector?.EndTestRunAsync().Wait();

            Logger.LogInformation("Framework cleanup completed");
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error during framework cleanup: {ex.Message}", ex);
        }
        finally
        {
            // Dispose resources
            if (_driverManager != null)
            {
                _driverManager.DisposeDriver();
            }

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

