namespace Framework.Core.Reporting;

public interface IAzureDevOpsReporter
{
    Task<int> CreateTestRunAsync(int testPlanId, int suiteId, string runTitle);
    Task AddTestResultToRunAsync(int testRunId, int testCaseId, string outcome, TimeSpan duration, string? errorMessage = null, string? stackTrace = null);
    Task UpdateTestPointAsync(int testPointId, string outcome, string? comment = null);
    Task AttachFileToTestResultAsync(int testRunId, int resultId, string filePath);
    Task CompleteTestRunAsync(int testRunId);
    Task<int?> GetTestCaseIdByNameAsync(string testName);
}

