using AventStack.ExtentReports;
using Framework.Core.Configuration;
using Framework.Core.Logging;

namespace Framework.Core.Reporting;

public class ExtentReporter : IExtentReporter
{
    private readonly ExtentReportsSettings _settings;
    private readonly IFrameworkLogger _logger;
    private ExtentReports? _extentReports;
    private readonly ThreadLocal<ExtentTest> _currentTest = new(() => null!);

    public ExtentReports ExtentReports
    {
        get
        {
            if (_extentReports == null)
            {
                Initialize();
            }
            return _extentReports!;
        }
    }

    public ExtentReporter(ExtentReportsSettings settings, IFrameworkLogger logger)
    {
        _settings = settings;
        _logger = logger;
    }

    private void Initialize()
    {
        _extentReports = new ExtentReports();
        
        // Ensure directory exists
        var reportDirectory = Path.GetDirectoryName(_settings.ReportPath);
        if (!string.IsNullOrEmpty(reportDirectory) && !Directory.Exists(reportDirectory))
        {
            Directory.CreateDirectory(reportDirectory);
        }

        // Initialize HTML reporter for ExtentReports 5.x
        // Try multiple approaches to find the correct reporter class
        bool reporterAttached = false;
        
        try
        {
            var assembly = typeof(ExtentReports).Assembly;
            
            // Try ExtentSparkReporter first (ExtentReports 5.x)
            var sparkReporterType = assembly.GetTypes()
                .FirstOrDefault(t => t.Name == "ExtentSparkReporter");
            
            if (sparkReporterType != null)
            {
                var sparkReporter = Activator.CreateInstance(sparkReporterType, _settings.ReportPath);
                if (sparkReporter != null)
                {
                    var attachMethod = typeof(ExtentReports).GetMethod("AttachReporter");
                    attachMethod?.Invoke(_extentReports, new[] { sparkReporter });
                    reporterAttached = true;
                    _logger.LogInformation("ExtentReports initialized with ExtentSparkReporter");
                }
            }
            
            // Fallback: Try ExtentHtmlReporter (older versions)
            if (!reporterAttached)
            {
                var htmlReporterType = assembly.GetTypes()
                    .FirstOrDefault(t => t.Name == "ExtentHtmlReporter");
                
                if (htmlReporterType != null)
                {
                    var htmlReporter = Activator.CreateInstance(htmlReporterType, _settings.ReportPath);
                    if (htmlReporter != null)
                    {
                        var attachMethod = typeof(ExtentReports).GetMethod("AttachReporter");
                        attachMethod?.Invoke(_extentReports, new[] { htmlReporter });
                        reporterAttached = true;
                        _logger.LogInformation("ExtentReports initialized with ExtentHtmlReporter");
                    }
                }
            }
            
            // Last resort: Try any reporter class containing "Reporter" in the name
            if (!reporterAttached)
            {
                var reporterType = assembly.GetTypes()
                    .FirstOrDefault(t => t.Name.Contains("Reporter") && 
                                       !t.IsAbstract && 
                                       !t.IsInterface &&
                                       t.GetConstructor(new[] { typeof(string) }) != null);
                
                if (reporterType != null)
                {
                    var reporter = Activator.CreateInstance(reporterType, _settings.ReportPath);
                    if (reporter != null)
                    {
                        var attachMethod = typeof(ExtentReports).GetMethod("AttachReporter");
                        attachMethod?.Invoke(_extentReports, new[] { reporter });
                        reporterAttached = true;
                        _logger.LogInformation($"ExtentReports initialized with {reporterType.Name}");
                    }
                }
            }
            
            if (!reporterAttached)
            {
                _logger.LogWarning("Could not find a suitable ExtentReports HTML reporter. Reports may not be generated.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to initialize ExtentReports HTML reporter: {ex.Message}", ex);
        }

        // Set report title if available
        try
        {
            var titleProperty = typeof(ExtentReports).GetProperty("ReportName");
            if (titleProperty != null && !string.IsNullOrEmpty(_settings.ReportTitle))
            {
                titleProperty.SetValue(_extentReports, _settings.ReportTitle);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"Could not set ExtentReports title: {ex.Message}");
        }

        _extentReports.AddSystemInfo("Environment", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development");
        _extentReports.AddSystemInfo("Machine", Environment.MachineName);
    }

    public ExtentTest CreateTest(string testName, string? description = null)
    {
        var test = ExtentReports.CreateTest(testName, description ?? string.Empty);
        _currentTest.Value = test;
        return test;
    }

    public ExtentTest GetCurrentTest()
    {
        if (_currentTest.Value == null)
        {
            throw new InvalidOperationException("No current test. Call CreateTest first.");
        }
        return _currentTest.Value;
    }

    public void Flush()
    {
        _extentReports?.Flush();
    }

    public void AttachScreenshot(string screenshotPath, string? title = null)
    {
        if (!File.Exists(screenshotPath))
        {
            _logger.LogWarning($"Screenshot not found: {screenshotPath}");
            return;
        }

        try
        {
            var test = GetCurrentTest();
            test.AddScreenCaptureFromPath(screenshotPath, title ?? "Screenshot");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to attach screenshot: {ex.Message}", ex);
        }
    }
}
