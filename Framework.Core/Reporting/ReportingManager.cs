using Framework.Core.Configuration;
using Framework.Core.Logging;
using AventStack.ExtentReports;

namespace Framework.Core.Reporting;

public class ReportingManager
{
    private readonly IAzureDevOpsReporter? _adoReporter;
    private readonly IExtentReporter? _extentReporter;
    private readonly IFrameworkLogger _logger;
    private readonly ReportingSettings _settings;
    private int? _testRunId;

    public ReportingManager(
        ReportingSettings settings,
        IFrameworkLogger logger,
        IAzureDevOpsReporter? adoReporter = null,
        IExtentReporter? extentReporter = null)
    {
        _settings = settings;
        _logger = logger;
        _adoReporter = adoReporter;
        _extentReporter = extentReporter;
    }

    public async Task InitializeTestRunAsync(int testPlanId, int suiteId, string runTitle)
    {
        if (_settings.AzureDevOps.Enabled && _settings.AzureDevOps.CreateTestRun && _adoReporter != null)
        {
            try
            {
                _testRunId = await _adoReporter.CreateTestRunAsync(testPlanId, suiteId, runTitle);
                _logger.LogInformation($"Created ADO Test Run: {_testRunId}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create ADO test run: {ex.Message}", ex);
            }
        }
    }

    public void StartTest(string testName, string? description = null)
    {
        if (_settings.ExtentReports.Enabled && _extentReporter != null)
        {
            _extentReporter.CreateTest(testName, description);
        }
    }

    public async Task EndTestAsync(TestResultCollector result)
    {
        // Update ExtentReports
        if (_settings.ExtentReports.Enabled && _extentReporter != null)
        {
            try
            {
                var test = _extentReporter.GetCurrentTest();
                
                if (result.Outcome.ToUpper() == "PASSED")
                {
                    test.Pass("Test passed");
                }
                else if (result.Outcome.ToUpper() == "FAILED")
                {
                    test.Fail($"Test failed: {result.ErrorMessage}");
                    if (!string.IsNullOrEmpty(result.StackTrace))
                    {
                        test.Log(Status.Fail, result.StackTrace);
                    }
                }
                else
                {
                    test.Skip("Test skipped");
                }

                if (_settings.ExtentReports.AttachScreenshots && !string.IsNullOrEmpty(result.ScreenshotPath))
                {
                    _extentReporter.AttachScreenshot(result.ScreenshotPath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to update ExtentReports: {ex.Message}", ex);
            }
        }

        // Update Azure DevOps
        if (_settings.AzureDevOps.Enabled && _adoReporter != null && _testRunId.HasValue)
        {
            try
            {
                if (result.TestCaseId.HasValue)
                {
                    await _adoReporter.AddTestResultToRunAsync(
                        _testRunId.Value,
                        result.TestCaseId.Value,
                        result.Outcome,
                        result.Duration,
                        result.ErrorMessage,
                        result.StackTrace);

                    if (_settings.AzureDevOps.AttachScreenshots && !string.IsNullOrEmpty(result.ScreenshotPath))
                    {
                        // Note: We'd need the result ID from AddTestResultToRunAsync to attach files
                        // This is a simplified version
                    }
                }

                if (_settings.AzureDevOps.UpdateTestPoints && result.TestPointId.HasValue)
                {
                    await _adoReporter.UpdateTestPointAsync(
                        result.TestPointId.Value,
                        result.Outcome,
                        result.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to update Azure DevOps: {ex.Message}", ex);
            }
        }
    }

    public async Task CompleteTestRunAsync()
    {
        if (_settings.ExtentReports.Enabled && _extentReporter != null)
        {
            _extentReporter.Flush();
        }

        if (_settings.AzureDevOps.Enabled && _adoReporter != null && _testRunId.HasValue)
        {
            try
            {
                await _adoReporter.CompleteTestRunAsync(_testRunId.Value);
                _logger.LogInformation($"ADO Test Run completed: {_testRunId}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to complete ADO test run: {ex.Message}", ex);
            }
        }
    }
}

