using Framework.Core.Telemetry;

namespace Framework.Core.Configuration;

public class FrameworkConfiguration
{
    public WebDriverSettings WebDriver { get; set; } = new();
    public ReportingSettings Reporting { get; set; } = new();
    public LoggingSettings Logging { get; set; } = new();
    public RetrySettings Retry { get; set; } = new();
    public TelemetrySettings Telemetry { get; set; } = new();
}

public class WebDriverSettings
{
    public string BrowserType { get; set; } = "Chrome";
    public bool IsHeadless { get; set; } = false;
    public bool IsRemote { get; set; } = false;
    public string RemoteUrl { get; set; } = string.Empty;
    public int ImplicitWait { get; set; } = 10;
    public int PageLoadTimeout { get; set; } = 30;
    public WindowSize WindowSize { get; set; } = new();
    public ChromeOptions ChromeOptions { get; set; } = new();
    public FirefoxOptions FirefoxOptions { get; set; } = new();
}

public class WindowSize
{
    public int Width { get; set; } = 1920;
    public int Height { get; set; } = 1080;
}

public class ChromeOptions
{
    public List<string> Arguments { get; set; } = new();
    public Dictionary<string, object> Preferences { get; set; } = new();
}

public class FirefoxOptions
{
    public List<string> Arguments { get; set; } = new();
    public Dictionary<string, object> Preferences { get; set; } = new();
}

public class ReportingSettings
{
    public AzureDevOpsSettings AzureDevOps { get; set; } = new();
    public ExtentReportsSettings ExtentReports { get; set; } = new();
    public AllureSettings Allure { get; set; } = new();
}

public class AzureDevOpsSettings
{
    public bool Enabled { get; set; } = true;
    public string OrganizationUrl { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string PersonalAccessToken { get; set; } = string.Empty;
    public int TestPlanId { get; set; }
    public int TestSuiteId { get; set; }
    public bool CreateTestRun { get; set; } = true;
    public string TestRunTitle { get; set; } = string.Empty;
    public bool AttachScreenshots { get; set; } = true;
    public bool UpdateTestPoints { get; set; } = true;
}

public class ExtentReportsSettings
{
    public bool Enabled { get; set; } = true;
    public string ReportPath { get; set; } = "./TestResults/ExtentReport.html";
    public string ReportTitle { get; set; } = "Test Automation Report";
    public string Theme { get; set; } = "dark";
    public bool AttachScreenshots { get; set; } = true;
}

public class AllureSettings
{
    public bool Enabled { get; set; } = false;
    public string ResultsPath { get; set; } = "./allure-results";
}

public class LoggingSettings
{
    public string MinimumLevel { get; set; } = "Information";
    public List<WriteToSettings> WriteTo { get; set; } = new();
}

public class WriteToSettings
{
    public string Name { get; set; } = string.Empty;
    public Dictionary<string, object> Args { get; set; } = new();
}

public class RetrySettings
{
    public int MaxAttempts { get; set; } = 3;
    public int DelayMilliseconds { get; set; } = 1000;
    public List<string> RetryOnExceptions { get; set; } = new();
}

