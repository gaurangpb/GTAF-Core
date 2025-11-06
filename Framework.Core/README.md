# Framework.Core

A comprehensive .NET testing framework built on NUnit 4 for UI, API, and Integration testing. This framework provides a robust foundation for automated testing with built-in support for Selenium WebDriver, HTTP client, dependency injection, logging, and reporting.

## Features

- **Multi-Type Testing Support**: UI, API, and Integration testing capabilities
- **Selenium WebDriver Integration**: Support for Chrome, Firefox, and Edge browsers
- **Remote WebDriver Support**: Configure and use remote Selenium Grid
- **Dependency Injection**: Built-in Microsoft.Extensions.DependencyInjection support
- **Configuration Management**: JSON-based configuration with environment-specific settings
- **Comprehensive Reporting**: 
  - Azure DevOps Test Plans integration
  - ExtentReports HTML reports
  - Screenshot capture on test failures
- **Logging**: Serilog-based logging with file and console outputs
- **Retry Policies**: Polly-based retry mechanisms for handling transient failures
- **Thread-Safe Driver Management**: ThreadLocal storage for parallel test execution
- **Page Object Model Support**: Simplified BasePage class with automatic context access (no constructor parameters needed)
- **Wait Helpers**: Extensive wait utilities for element interactions
- **Extension Methods**: JavaScript execution helpers for Selenium

## Project Structure

```
Framework.Core/
├── Attributes/
│   ├── AdoTestCaseAttribute.cs       # Maps test methods to Azure DevOps test cases
│   └── AdoTestSuiteAttribute.cs      # Maps test classes to Azure DevOps test suites
├── BaseClasses/
│   ├── BaseUITest.cs                 # Base class for UI tests with WebDriver
│   ├── BaseAPITest.cs                # Base class for API tests with HttpClient
│   └── BaseIntegrationTest.cs        # Base class combining UI and API testing
├── Configuration/
│   ├── ConfigurationManager.cs       # Configuration builder and manager
│   └── FrameworkConfiguration.cs    # Strongly-typed configuration classes
├── DependencyInjection/
│   ├── FrameworkServiceProvider.cs   # Service provider wrapper
│   └── ServiceCollectionExtensions.cs # DI registration extensions
├── DriverManagement/
│   ├── DriverContext.cs              # Wraps IWebDriver with additional context
│   ├── DriverFactory.cs              # Factory for creating WebDriver instances
│   ├── DriverManager.cs              # Thread-safe driver lifecycle management
│   ├── IDriverFactory.cs             # Interface for driver factory
│   ├── IDriverManager.cs             # Interface for driver manager
│   └── PageContextProvider.cs        # Thread-local context provider for page objects
├── Logging/
│   ├── FrameworkLogger.cs            # Framework logger implementation
│   ├── IFrameworkLogger.cs           # Logger interface
│   └── SerilogConfiguration.cs       # Serilog configuration setup
├── Reporting/
│   ├── AzureDevOpsReporter.cs        # Azure DevOps test results reporter
│   ├── ExtentReporter.cs             # ExtentReports integration
│   ├── IAzureDevOpsReporter.cs       # ADO reporter interface
│   ├── IExtentReporter.cs            # ExtentReports interface
│   ├── ReportingManager.cs           # Centralized reporting manager
│   └── TestResultCollector.cs        # Test result data model
└── Utilities/
    ├── BasePage.cs                   # Base class for Page Object Model
    ├── ExtensionMethods.cs           # Selenium extension methods
    ├── RetryPolicy.cs                # Retry policy helpers using Polly
    └── WaitHelpers.cs                # Wait utility methods
```

## Configuration

The framework uses `appsettings.json` for configuration. Create environment-specific files like `appsettings.Development.json` or `appsettings.CI.json`.

### Configuration Structure

```json
{
  "Framework": {
    "WebDriver": {
      "BrowserType": "Chrome",
      "IsHeadless": false,
      "IsRemote": false,
      "RemoteUrl": "",
      "ImplicitWait": 10,
      "PageLoadTimeout": 30,
      "WindowSize": {
        "Width": 1920,
        "Height": 1080
      },
      "ChromeOptions": {
        "Arguments": ["--disable-extensions"],
        "Preferences": {}
      }
    },
    "Reporting": {
      "AzureDevOps": {
        "Enabled": true,
        "OrganizationUrl": "https://dev.azure.com/yourorg",
        "ProjectName": "YourProject",
        "PersonalAccessToken": "#{ADO_PAT}#",
        "TestPlanId": 12345,
        "TestSuiteId": 67890,
        "CreateTestRun": true,
        "TestRunTitle": "Automated Test Run - {DateTime}",
        "AttachScreenshots": true,
        "UpdateTestPoints": true
      },
      "ExtentReports": {
        "Enabled": true,
        "ReportPath": "./TestResults/ExtentReport.html",
        "ReportTitle": "Test Automation Report",
        "Theme": "dark",
        "AttachScreenshots": true
      }
    },
    "Logging": {
      "MinimumLevel": "Information",
      "WriteTo": [
        { "Name": "File", "Args": { "path": "logs/test-execution-.log" } },
        { "Name": "Console" }
      ]
    },
    "Retry": {
      "MaxAttempts": 3,
      "DelayMilliseconds": 1000,
      "RetryOnExceptions": ["StaleElementReferenceException"]
    }
  }
}
```

### Environment Variables

Set `ASPNETCORE_ENVIRONMENT` to control which configuration file is loaded:
- `Development` → `appsettings.Development.json`
- `CI` → `appsettings.CI.json`
- Default → `appsettings.json`

## Usage

### UI Testing

```csharp
using NUnit.Framework;
using Framework.Core.BaseClasses;
using Framework.Core.Attributes;
using OpenQA.Selenium;

[TestFixture]
[AdoTestSuite(67890)]  // Optional: Link to ADO test suite
public class LoginTests : BaseUITest
{
    [Test]
    [AdoTestCase(12345)]  // Link to ADO test case
    public void ValidLoginTest()
    {
        // DriverContext.Driver is available
        DriverContext.Driver.Navigate().GoToUrl("https://example.com");
        
        // Use wait helpers
        var loginButton = DriverContext.Driver.WaitForElementClickable(By.Id("login"));
        loginButton.Click();
        
        // Logger is available
        Logger.LogInformation("Login button clicked");
    }
}
```

### API Testing

```csharp
using NUnit.Framework;
using Framework.Core.BaseClasses;
using System.Net.Http;
using System.Text.Json;

[TestFixture]
public class ApiTests : BaseAPITest
{
    [Test]
    public async Task GetUserTest()
    {
        var response = await HttpClient.GetAsync("https://api.example.com/users/1");
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        var user = JsonSerializer.Deserialize<User>(content);
        
        Logger.LogInformation($"Retrieved user: {user.Name}");
    }
}
```

### Integration Testing (UI + API)

```csharp
using NUnit.Framework;
using Framework.Core.BaseClasses;

[TestFixture]
public class IntegrationTests : BaseIntegrationTest
{
    [Test]
    public async Task EndToEndTest()
    {
        // Use UI automation
        DriverContext.Driver.Navigate().GoToUrl("https://example.com");
        
        // Use API calls
        var response = await HttpClient.GetAsync("https://api.example.com/data");
        var data = await response.Content.ReadAsStringAsync();
        
        // Combine both in your test
    }
}
```

### Page Object Model

The framework provides a simplified Page Object Model pattern. Page classes inherit from `BasePage` and automatically have access to `DriverContext` and `Configuration` without needing constructor parameters. The framework manages these dependencies through `PageContextProvider`.

```csharp
using Framework.Core.Utilities;
using OpenQA.Selenium;

public class LoginPage : BasePage
{
    private By UsernameField => By.Id("username");
    private By PasswordField => By.Id("password");
    private By LoginButton => By.Id("login");
    
    // No constructor needed! DriverContext and Configuration are automatically available
    // via PageContextProvider when test inherits from BaseUITest
    
    public void Navigate()
    {
        var baseUrl = Configuration?["Application:BaseUrl"] ?? "https://example.com";
        DriverContext.Driver.Navigate().GoToUrl(baseUrl);
        WaitForPageLoad();
    }
    
    public void Login(string username, string password)
    {
        FindElement(UsernameField).SendKeys(username);
        FindElement(PasswordField).SendKeys(password);
        WaitForElementToBeClickable(LoginButton);
        FindElement(LoginButton).Click();
    }
}
```

**Using page objects in tests:**

```csharp
[TestFixture]
public class LoginTests : BaseUITest
{
    private LoginPage? _loginPage;
    
    [SetUp]
    public void Setup()
    {
        // Simple parameterless instantiation
        _loginPage = new LoginPage();
    }
    
    [Test]
    public void ValidLoginTest()
    {
        _loginPage!.Navigate();
        _loginPage.Login("user", "pass");
        // Test assertions...
    }
}
```

### Using Wait Helpers

```csharp
// Wait for element to be present
var element = DriverContext.Driver.WaitForElement(By.Id("myElement"));

// Wait for element to be visible
var visibleElement = DriverContext.Driver.WaitForElementVisible(By.Id("myElement"));

// Wait for element to be clickable
var clickableElement = DriverContext.Driver.WaitForElementClickable(By.Id("myButton"));

// Wait for element to disappear
DriverContext.Driver.WaitForElementToDisappear(By.Id("loading"));

// Wait for page load
DriverContext.Driver.WaitForPageLoad();

// Wait for AJAX (if using jQuery)
DriverContext.Driver.WaitForAjax();
```

### Using Extension Methods

```csharp
var element = DriverContext.Driver.FindElement(By.Id("myElement"));

// Scroll element into view
element.ScrollIntoView(DriverContext.Driver);

// Highlight element (for debugging)
element.HighlightElement(DriverContext.Driver, "red");

// Click using JavaScript
element.ClickWithJavaScript(DriverContext.Driver);

// Check if element is in viewport
bool isVisible = element.IsElementInViewport(DriverContext.Driver);
```

### Using Retry Policies

```csharp
using Framework.Core.Utilities;
using OpenQA.Selenium;

// Retry Selenium operations
var policy = RetryPolicyHelper.CreateSeleniumRetryPolicy(maxAttempts: 3, delayMs: 1000);
policy.Execute(() => {
    var element = DriverContext.Driver.FindElement(By.Id("dynamicElement"));
    element.Click();
});

// Async retry
await RetryPolicyHelper.ExecuteWithRetryAsync(async () => {
    var response = await HttpClient.GetAsync("https://api.example.com/data");
    return response;
});
```

## Key Components

### BaseUITest

Provides:
- Automatic WebDriver initialization and cleanup
- Screenshot capture on test failures
- Browser log capture
- Page source capture on failures
- Integration with reporting systems
- Thread-safe driver management

### BaseAPITest

Provides:
- HttpClient initialization
- Test result reporting
- Logging integration
- No WebDriver overhead

### BaseIntegrationTest

Inherits from `BaseUITest` and adds:
- HttpClient for API testing
- Combined UI and API testing capabilities

### DriverManager

Features:
- ThreadLocal storage for parallel execution
- Automatic driver lifecycle management
- Support for Chrome, Firefox, and Edge
- Remote WebDriver support
- Configurable timeouts and window sizes

### ReportingManager

Handles:
- Azure DevOps test run creation
- Test result submission to ADO
- ExtentReports test execution
- Screenshot attachment
- Test point updates in ADO

## Dependencies

- **NUnit** (4.2.2) - Testing framework
- **Selenium WebDriver** (4.27.0) - Browser automation
- **Serilog** (4.1.0) - Structured logging
- **Microsoft.Extensions.Configuration** (9.0.0) - Configuration management
- **Microsoft.Extensions.DependencyInjection** (9.0.0) - Dependency injection
- **ExtentReports** (5.0.5-beta1) - HTML reporting
- **Polly** (8.4.0) - Retry policies
- **Azure DevOps REST API** - Test result reporting

## Target Framework

- .NET 8.0

## Solution File

The project includes a solution file (`dotnet-nunit.sln`) for easy management in Visual Studio or via command line:

```bash
# Build solution
dotnet build dotnet-nunit.sln

# Run tests
dotnet test

# Add new project to solution
dotnet sln add <project-path>
```

## Notes

- The framework automatically captures screenshots on test failures
- Browser logs and page source are captured for failed tests
- ThreadLocal driver management enables safe parallel test execution
- Configuration supports environment-specific overrides
- Azure DevOps integration requires a Personal Access Token (PAT) with appropriate permissions
- **Page Objects**: No need to pass `DriverContext` or `Configuration` to page constructors. The framework automatically provides these via `PageContextProvider` when tests inherit from `BaseUITest`, `BaseAPITest`, or `BaseIntegrationTest`

