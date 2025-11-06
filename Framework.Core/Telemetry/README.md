# Telemetry System

The Framework.Core telemetry system allows you to collect usage statistics about your test framework usage across client projects. This helps track:

- Who is using the framework (anonymized client identification)
- How many test cases are being run
- Execution times for client projects
- Test type distribution (UI, API, Integration)
- Browser usage statistics

## Features

- **Opt-in by default**: Telemetry is disabled by default (`Enabled: false`)
- **Privacy-first**: Client information is hashed/anonymized by default
- **Multiple providers**: HTTP endpoint, File-based, or Console output
- **Configurable**: Control what data is collected
- **Non-intrusive**: Fails gracefully if telemetry service is unavailable

## Configuration

Add telemetry settings to your `appsettings.json`:

```json
{
  "Framework": {
    "Telemetry": {
      "Enabled": true,
      "Provider": "Http",
      "EndpointUrl": "https://your-telemetry-endpoint.com",
      "ApiKey": "your-api-key",
      "AnonymizeClientInfo": true,
      "BatchSize": 10,
      "FlushIntervalSeconds": 30,
      "CollectTestNames": false,
      "CollectEnvironmentInfo": true
    }
  }
}
```

### Configuration Options

- **Enabled**: Enable/disable telemetry collection (default: `false`)
- **Provider**: `Http`, `File`, or `Console` (default: `File`)
- **EndpointUrl**: HTTP endpoint URL for telemetry data (required for `Http` provider)
- **ApiKey**: API key for authentication (optional)
- **AnonymizeClientInfo**: Hash client project names for privacy (default: `true`)
- **BatchSize**: Number of test execution records to batch before sending (default: `10`)
- **FlushIntervalSeconds**: Interval in seconds to flush queued telemetry (default: `30`)
- **CollectTestNames**: Whether to collect individual test names (default: `false` for privacy)
- **CollectEnvironmentInfo**: Collect environment details like OS, .NET version (default: `true`)

## Providers

### HTTP Provider

Sends telemetry data to a remote HTTP endpoint. Useful for centralized telemetry collection.

```json
{
  "Telemetry": {
    "Enabled": true,
    "Provider": "Http",
    "EndpointUrl": "https://api.example.com/telemetry",
    "ApiKey": "your-api-key"
  }
}
```

The HTTP provider sends:
- Test run telemetry to: `POST /api/telemetry/testrun`
- Test execution telemetry to: `POST /api/telemetry/testexecutions`

### File Provider

Writes telemetry data to local files. Useful for local analysis or forwarding to other systems.

```json
{
  "Telemetry": {
    "Enabled": true,
    "Provider": "File"
  }
}
```

Files are written to:
- Test run telemetry: `Telemetry/test-run-{timestamp}.json`
- Test execution telemetry: `Telemetry/test-execution-telemetry.json`

### Console Provider

Outputs telemetry data to the console. Useful for debugging and development.

```json
{
  "Telemetry": {
    "Enabled": true,
    "Provider": "Console"
  }
}
```

## Collected Data

### Test Run Telemetry

Aggregated statistics for the entire test run:

```json
{
  "frameworkVersion": "1.2.3",
  "clientProjectHash": "a1b2c3d4e5f6g7h8",
  "clientProjectName": "SampleTests",
  "testRunStartTime": "2024-01-15T10:00:00Z",
  "testRunEndTime": "2024-01-15T10:05:30Z",
  "totalExecutionTime": "00:05:30",
  "totalTestCount": 15,
  "passedTestCount": 14,
  "failedTestCount": 1,
  "skippedTestCount": 0,
  "testTypeStats": [
    {
      "testType": "UI",
      "testCount": 10,
      "totalExecutionTime": "00:03:20",
      "passedCount": 9,
      "failedCount": 1
    },
    {
      "testType": "API",
      "testCount": 5,
      "totalExecutionTime": "00:02:10",
      "passedCount": 5,
      "failedCount": 0
    }
  ],
  "browserStats": [
    {
      "browserType": "Chrome",
      "testCount": 10,
      "totalExecutionTime": "00:03:20"
    }
  ],
  "environment": "Development",
  "machineName": "DEV-MACHINE",
  "operatingSystem": "Microsoft Windows NT 10.0.26100.0",
  "dotNetVersion": "8.0.0"
}
```

### Test Execution Telemetry

Individual test execution data (only collected if `CollectTestNames: true`):

```json
{
  "testName": "VerifyProductsDisplayedTest",
  "testType": "UI",
  "browserType": "Chrome",
  "outcome": "Passed",
  "duration": "00:00:15",
  "startTime": "2024-01-15T10:00:05Z",
  "endTime": "2024-01-15T10:00:20Z"
}
```

## Privacy Considerations

- **Client identification**: By default, client project names are hashed using SHA256
- **Test names**: Individual test names are not collected by default (`CollectTestNames: false`)
- **Opt-in**: Telemetry must be explicitly enabled
- **Configurable**: You control what data is collected

## Example: Setting Up Telemetry Collection

1. **Enable telemetry** in `appsettings.json`:

```json
{
  "Framework": {
    "Telemetry": {
      "Enabled": true,
      "Provider": "File"
    }
  }
}
```

2. **Run your tests** - telemetry will be collected automatically

3. **Check output**:
   - File provider: Check `Telemetry/` directory
   - Console provider: Check console output
   - HTTP provider: Check your endpoint logs

## Integration with CI/CD

For CI/CD environments, you can override settings via environment variables or use environment-specific config files:

```json
// appsettings.CI.json
{
  "Framework": {
    "Telemetry": {
      "Enabled": true,
      "Provider": "Http",
      "EndpointUrl": "https://telemetry.internal.company.com/api",
      "CollectTestNames": false
    }
  }
}
```

## Building a Telemetry Endpoint

If you want to collect telemetry via HTTP, you'll need to build an endpoint that accepts:

- `POST /api/telemetry/testrun` - Receives test run telemetry
- `POST /api/telemetry/testexecutions` - Receives batch of test execution telemetry

The endpoint should:
- Accept JSON payloads
- Optionally validate API key from `X-API-Key` header
- Store or process the telemetry data
- Return appropriate HTTP status codes

## Troubleshooting

- **Telemetry not being sent**: Check that `Enabled: true` in configuration
- **HTTP errors**: Verify endpoint URL and API key
- **File not created**: Check write permissions in the output directory
- **No data collected**: Ensure tests inherit from `BaseUITest`, `BaseAPITest`, or `BaseIntegrationTest`

