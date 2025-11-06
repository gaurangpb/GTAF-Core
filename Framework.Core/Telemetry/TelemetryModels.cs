namespace Framework.Core.Telemetry;

public class TestRunTelemetry
{
    public string FrameworkVersion { get; set; } = string.Empty;
    public string ClientProjectHash { get; set; } = string.Empty; // Hashed assembly name for privacy
    public string ClientProjectName { get; set; } = string.Empty; // Optional, can be anonymized
    public DateTime TestRunStartTime { get; set; }
    public DateTime TestRunEndTime { get; set; }
    public TimeSpan TotalExecutionTime { get; set; }
    public int TotalTestCount { get; set; }
    public int PassedTestCount { get; set; }
    public int FailedTestCount { get; set; }
    public int SkippedTestCount { get; set; }
    public List<TestTypeStatistics> TestTypeStats { get; set; } = new();
    public List<BrowserStatistics> BrowserStats { get; set; } = new();
    public string? Environment { get; set; }
    public string? MachineName { get; set; }
    public string? OperatingSystem { get; set; }
    public string? DotNetVersion { get; set; }
}

public class TestTypeStatistics
{
    public string TestType { get; set; } = string.Empty; // UI, API, Integration
    public int TestCount { get; set; }
    public TimeSpan TotalExecutionTime { get; set; }
    public int PassedCount { get; set; }
    public int FailedCount { get; set; }
}

public class BrowserStatistics
{
    public string BrowserType { get; set; } = string.Empty;
    public int TestCount { get; set; }
    public TimeSpan TotalExecutionTime { get; set; }
}

public class TestExecutionTelemetry
{
    public string TestName { get; set; } = string.Empty;
    public string TestType { get; set; } = string.Empty; // UI, API, Integration
    public string? BrowserType { get; set; }
    public string Outcome { get; set; } = string.Empty;
    public TimeSpan Duration { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}

