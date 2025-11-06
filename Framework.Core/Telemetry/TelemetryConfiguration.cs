namespace Framework.Core.Telemetry;

public class TelemetrySettings
{
    public bool Enabled { get; set; } = false;
    public TelemetryProvider Provider { get; set; } = TelemetryProvider.Http;
    public string? EndpointUrl { get; set; }
    public string? ApiKey { get; set; }
    public bool AnonymizeClientInfo { get; set; } = true;
    public int BatchSize { get; set; } = 10;
    public int FlushIntervalSeconds { get; set; } = 30;
    public bool CollectTestNames { get; set; } = false; // Privacy: don't collect actual test names by default
    public bool CollectEnvironmentInfo { get; set; } = true;
}

public enum TelemetryProvider
{
    Http,
    File,
    Console // For debugging
}

