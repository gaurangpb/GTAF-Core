namespace Framework.Core.Telemetry;

public interface ITelemetryService
{
    Task InitializeAsync();
    Task SendTestRunTelemetryAsync(TestRunTelemetry telemetry);
    Task SendTestExecutionTelemetryAsync(TestExecutionTelemetry telemetry);
    Task FlushAsync();
    Task DisposeAsync();
}

