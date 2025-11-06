using AventStack.ExtentReports;

namespace Framework.Core.Reporting;

public interface IExtentReporter
{
    ExtentReports ExtentReports { get; }
    ExtentTest CreateTest(string testName, string? description = null);
    ExtentTest GetCurrentTest();
    void Flush();
    void AttachScreenshot(string screenshotPath, string? title = null);
}

