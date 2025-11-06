namespace Framework.Core.Reporting;

public class TestResultCollector
{
    public string TestName { get; set; } = string.Empty;
    public string Outcome { get; set; } = string.Empty;
    public TimeSpan Duration { get; set; }
    public string? ErrorMessage { get; set; }
    public string? StackTrace { get; set; }
    public string? ScreenshotPath { get; set; }
    public string? BrowserLogs { get; set; }
    public string? PageSource { get; set; }
    public int? TestCaseId { get; set; }
    public int? TestPointId { get; set; }
}

