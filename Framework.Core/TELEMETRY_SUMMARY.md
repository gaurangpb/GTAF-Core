# Telemetry System - Implementation Summary

## Overview

A comprehensive telemetry system has been added to Framework.Core to help track usage statistics across client projects. The system is designed to be privacy-conscious, opt-in by default, and non-intrusive.

## What Has Been Implemented

### 1. Core Components

#### Telemetry Models (`TelemetryModels.cs`)
- `TestRunTelemetry`: Aggregated statistics for entire test runs
- `TestExecutionTelemetry`: Individual test execution data (optional)
- `TestTypeStatistics`: Statistics by test type (UI/API/Integration)
- `BrowserStatistics`: Browser usage statistics

#### Telemetry Services (`ITelemetryService.cs` and implementations)
- **HttpTelemetryService**: Sends data to HTTP endpoints
- **FileTelemetryService**: Writes data to local JSON files
- **ConsoleTelemetryService**: Outputs data to console (for debugging)

#### Telemetry Collector (`TelemetryCollector.cs`)
- Centralized collection and aggregation of test execution data
- Tracks test run lifecycle
- Aggregates statistics by test type and browser
- Handles client identification (with hashing for privacy)

### 2. Configuration

#### Telemetry Settings (`TelemetryConfiguration.cs`)
- `Enabled`: Opt-in by default (disabled)
- `Provider`: Http, File, or Console
- `AnonymizeClientInfo`: Privacy protection (default: true)
- `CollectTestNames`: Control individual test name collection (default: false)
- `BatchSize` & `FlushIntervalSeconds`: Performance tuning

#### Integration with Framework Configuration
- Added `TelemetrySettings` to `FrameworkConfiguration`
- Updated `appsettings.json` with default telemetry configuration
- Integrated into dependency injection system

### 3. Integration Points

#### Base Test Classes
- **BaseUITest**: Tracks UI test execution, browser type, duration
- **BaseAPITest**: Tracks API test execution, duration
- **BaseIntegrationTest**: Automatically detected and tracked as Integration tests

#### Lifecycle Hooks
- Test run start: `StartTestRun()` in `[OneTimeSetUp]`
- Test execution: `RecordTestExecution()` in `[TearDown]`
- Test run end: `EndTestRunAsync()` in `[OneTimeTearDown]`

### 4. Data Collected

#### Test Run Level (Always Collected)
- Framework version
- Client project identifier (hashed by default)
- Test run start/end times and total duration
- Total test counts (passed/failed/skipped)
- Test type statistics (UI/API/Integration)
- Browser statistics (for UI tests)
- Environment information (OS, .NET version, machine name)

#### Test Execution Level (Optional, when `CollectTestNames: true`)
- Individual test names
- Test type
- Browser type (for UI tests)
- Outcome
- Duration
- Start/end times

## Usage

### Enable Telemetry (File Provider - Recommended for Testing)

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

### Enable Telemetry (HTTP Provider - Production)

```json
{
  "Framework": {
    "Telemetry": {
      "Enabled": true,
      "Provider": "Http",
      "EndpointUrl": "https://your-telemetry-endpoint.com",
      "ApiKey": "your-api-key"
    }
  }
}
```

### Enable Telemetry (Console Provider - Debugging)

```json
{
  "Framework": {
    "Telemetry": {
      "Enabled": true,
      "Provider": "Console"
    }
  }
}
```

## Privacy & Security

1. **Opt-in by default**: Telemetry is disabled unless explicitly enabled
2. **Client anonymization**: Client project names are hashed using SHA256
3. **Configurable data collection**: Control what data is collected
4. **Test name privacy**: Individual test names not collected by default
5. **Secure transmission**: API key support for HTTP endpoints

## Benefits

1. **Usage Tracking**: Know which clients are using the framework
2. **Test Volume**: Understand test execution volume across projects
3. **Performance Insights**: Track execution times to identify bottlenecks
4. **Browser Usage**: Understand browser distribution for UI tests
5. **Framework Adoption**: Track framework version adoption

## Next Steps

### For Framework Maintainers

1. **Build a Telemetry Endpoint**: Create an HTTP endpoint to receive telemetry data
   - Endpoint: `POST /api/telemetry/testrun`
   - Endpoint: `POST /api/telemetry/testexecutions`
   - Implement authentication using API keys
   - Store data in database or analytics platform

2. **Data Analysis**: Build dashboards to visualize:
   - Client adoption over time
   - Test execution volumes
   - Performance trends
   - Browser usage distribution

3. **Optional Enhancements**:
   - Add Application Insights integration
   - Add support for other telemetry providers (e.g., Prometheus)
   - Add telemetry aggregation for distributed test runs

### For Framework Users

1. **Enable Telemetry**: If you want to contribute usage statistics, enable telemetry in your configuration
2. **Configure Provider**: Choose File (local), Http (remote), or Console (debug)
3. **Review Data**: Check telemetry files or endpoint to verify data collection

## Files Created/Modified

### New Files
- `Framework.Core/Telemetry/TelemetryConfiguration.cs`
- `Framework.Core/Telemetry/TelemetryModels.cs`
- `Framework.Core/Telemetry/ITelemetryService.cs`
- `Framework.Core/Telemetry/TelemetryService.cs` (HttpTelemetryService)
- `Framework.Core/Telemetry/FileTelemetryService.cs`
- `Framework.Core/Telemetry/ConsoleTelemetryService.cs`
- `Framework.Core/Telemetry/TelemetryCollector.cs`
- `Framework.Core/Telemetry/README.md`

### Modified Files
- `Framework.Core/Configuration/FrameworkConfiguration.cs` - Added TelemetrySettings
- `Framework.Core/DependencyInjection/ServiceCollectionExtensions.cs` - Registered telemetry services
- `Framework.Core/BaseClasses/BaseUITest.cs` - Integrated telemetry collection
- `Framework.Core/BaseClasses/BaseAPITest.cs` - Integrated telemetry collection
- `Framework.Core/appsettings.json` - Added telemetry configuration section

## Example Telemetry Output

### Test Run Telemetry (File Provider)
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
  ]
}
```

## Testing

To test the telemetry system:

1. Enable telemetry in `appsettings.json`:
   ```json
   "Telemetry": {
     "Enabled": true,
     "Provider": "File"
   }
   ```

2. Run your tests:
   ```bash
   dotnet test
   ```

3. Check telemetry output:
   - File provider: `Telemetry/test-run-{timestamp}.json`
   - Console provider: Check console output
   - HTTP provider: Check your endpoint logs

## Notes

- Telemetry collection is non-blocking and won't affect test execution performance
- If telemetry service fails, it logs errors but doesn't interrupt test execution
- Telemetry is collected at the test run level (OneTimeSetUp/OneTimeTearDown) to avoid duplicate collection in parallel test execution

