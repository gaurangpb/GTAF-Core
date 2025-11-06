# SampleTests

A client project demonstrating the usage of Framework.Core for UI, API, and Integration testing.

## Project Structure

```
SampleTests/
├── Models/              # API data models
│   ├── User.cs
│   ├── Post.cs
│   └── ApiResponse.cs
├── Pages/               # Page Object Model classes
│   ├── LoginPage.cs
│   ├── HomePage.cs
│   └── CartPage.cs
├── Services/            # API client services
│   └── JsonPlaceholderApiClient.cs
├── Tests/               # Test classes
│   ├── UITests/        # UI tests using BaseUITest
│   │   ├── LoginTests.cs
│   │   └── ProductTests.cs
│   ├── APITests/       # API tests using BaseAPITest
│   │   ├── UserApiTests.cs
│   │   └── PostApiTests.cs
│   └── IntegrationTests/  # Integration tests using BaseIntegrationTest
│       └── EndToEndTests.cs
├── appsettings.json
└── appsettings.Development.json
```

## Configuration

The project uses `appsettings.json` for configuration. Key settings include:

- **Application:BaseUrl**: Base URL for UI testing (default: https://www.saucedemo.com)
- **Application:ApiBaseUrl**: Base URL for API testing (default: https://jsonplaceholder.typicode.com)
- **Framework**: Framework-specific settings (WebDriver, Reporting, Logging, Retry)

## Test Types

### UI Tests

UI tests inherit from `BaseUITest` and use the Page Object Model pattern:

```csharp
[TestFixture]
public class LoginTests : BaseUITest
{
    private LoginPage? _loginPage;
    
    [Test]
    public void ValidLoginTest()
    {
        _loginPage!.Navigate();
        _loginPage.Login("standard_user", "secret_sauce");
        // Assertions...
    }
}
```

### API Tests

API tests inherit from `BaseAPITest` and use API client services:

```csharp
[TestFixture]
public class UserApiTests : BaseAPITest
{
    private JsonPlaceholderApiClient? _apiClient;
    
    [Test]
    public async Task GetAllUsersTest()
    {
        var response = await _apiClient!.GetAllUsersAsync();
        Assert.That(response.IsSuccess, Is.True);
    }
}
```

### Integration Tests

Integration tests inherit from `BaseIntegrationTest` and combine UI and API testing:

```csharp
[TestFixture]
public class EndToEndTests : BaseIntegrationTest
{
    [Test]
    public async Task UserDataToUILoginFlowTest()
    {
        // Get data from API
        var user = await _apiClient!.GetUserByIdAsync(1);
        
        // Use UI to verify
        _loginPage!.Navigate();
        _loginPage.Login("standard_user", "secret_sauce");
        // Assertions...
    }
}
```

## Page Objects

Page objects inherit from `BasePage` and encapsulate page interactions:

- **LoginPage**: Handles login functionality
- **HomePage**: Handles product listing and navigation
- **CartPage**: Handles shopping cart operations

## API Models

API models represent data structures returned from APIs:

- **User**: User data model with address, company, etc.
- **Post**: Blog post data model
- **ApiResponse<T>**: Generic wrapper for API responses

## Running Tests

```bash
# Run all tests
dotnet test

# Run specific test class
dotnet test --filter "FullyQualifiedName~LoginTests"

# Run with specific configuration
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet test
```

## Examples

### UI Test Example

```csharp
[Test]
public void ValidLoginTest()
{
    _loginPage!.Navigate();
    _loginPage.Login("standard_user", "secret_sauce");
    Assert.That(_homePage!.IsHomePageDisplayed(), Is.True);
}
```

### API Test Example

```csharp
[Test]
public async Task GetUserByIdTest()
{
    var response = await _apiClient!.GetUserByIdAsync(1);
    Assert.That(response.IsSuccess, Is.True);
    Assert.That(response.Data!.Name, Is.Not.Empty);
}
```

### Integration Test Example

```csharp
[Test]
public async Task CompleteShoppingFlowTest()
{
    // UI: Login and add product to cart
    _loginPage!.Navigate();
    _loginPage.Login("standard_user", "secret_sauce");
    _homePage!.AddProductToCart("Sauce Labs Backpack");
    
    // API: Verify backend state
    var users = await _apiClient!.GetAllUsersAsync();
    Assert.That(users.IsSuccess, Is.True);
}
```

## Parallel Test Execution

The SampleTests project is configured for parallel test execution:

- **Parallel Execution**: Enabled at the fixture level via `ParallelExecution.cs`
- **Thread Safety**: The framework uses ThreadLocal storage for WebDriver instances, ensuring each test thread has its own isolated driver
- **Parallelism Level**: Set to `Environment.ProcessorCount` by default (can be customized)

This means different test fixtures (e.g., `LoginTests`, `ProductTests`, `PostApiTests`) can run simultaneously, significantly reducing overall test execution time.

### Customizing Parallel Execution

To modify parallel execution settings, edit `ParallelExecution.cs`:

```csharp
// Run fixtures in parallel
[assembly: Parallelizable(ParallelScope.Fixtures)]

// Set maximum parallel workers (default: CPU count)
[assembly: LevelOfParallelism(4)]  // Custom value
```

**Note**: Tests within the same fixture run sequentially by default. To run tests within a fixture in parallel, change `ParallelScope.Fixtures` to `ParallelScope.All`, but ensure tests don't share state.

## Notes

- The project uses Sauce Demo (https://www.saucedemo.com) for UI testing
- The project uses JSONPlaceholder (https://jsonplaceholder.typicode.com) for API testing
- Screenshots are automatically captured on test failures
- Test results are reported via ExtentReports (if enabled)
- All tests include Azure DevOps test case mapping attributes (optional)
- Parallel execution is enabled by default - each test fixture gets its own isolated WebDriver instance
