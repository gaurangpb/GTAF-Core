using NUnit.Framework;
using Framework.Core.BaseClasses;
using Framework.Core.Attributes;
using SampleTests.Pages;
using SampleTests.Models;
using SampleTests.Services;
using System.Net;

namespace SampleTests.Tests.IntegrationTests;

[TestFixture]
[AdoTestSuite(1003)]
public class EndToEndTests : BaseIntegrationTest
{
    private LoginPage? _loginPage;
    private HomePage? _homePage;
    private CartPage? _cartPage;
    private JsonPlaceholderApiClient? _apiClient;

    protected override void SetUpTest()
    {
        // Initialize page objects and API client
        _loginPage = new LoginPage();
        _homePage = new HomePage();
        _cartPage = new CartPage();
        _apiClient = new JsonPlaceholderApiClient(HttpClient, Configuration);
    }

    [Test]
    [AdoTestCase(3001)]
    [Description("End-to-end test: Verify user data from API and UI login flow")]
    public async Task UserDataToUILoginFlowTest()
    {
        Logger.LogInformation("Starting user data to UI login flow test");

        // Step 1: Get user data from API
        var apiResponse = await _apiClient!.GetUserByIdAsync(1);
        Assert.That(apiResponse.IsSuccess, Is.True, "API call should succeed");
        Assert.That(apiResponse.Data, Is.Not.Null, "User data should not be null");

        var user = apiResponse.Data!;
        Logger.LogInformation($"Retrieved user from API: {user.Name} ({user.Email})");

        // Step 2: Use UI to verify login (using demo site credentials)
        // Note: In a real scenario, you might use the API user data to create/login via UI
        // Ensure DriverContext is available after async operation
        EnsureDriverContext();
        _loginPage!.Navigate();
        _loginPage.Login("standard_user", "secret_sauce");

        Assert.That(_homePage!.IsHomePageDisplayed(), Is.True, "Home page should be displayed after login");

        Logger.LogInformation("Integration test completed: API data retrieval and UI login flow");
    }

    [Test]
    [AdoTestCase(3002)]
    [Description("End-to-end test: Create post via API and verify in UI context")]
    public async Task CreatePostAndVerifyContextTest()
    {
        Logger.LogInformation("Starting create post and verify context test");

        // Step 1: Create a post via API
        var newPost = new Post
        {
            UserId = 1,
            Title = "Integration Test Post",
            Body = "This post was created during integration testing"
        };

        var createResponse = await _apiClient!.CreatePostAsync(newPost);
        Assert.That(createResponse.IsSuccess, Is.True, "Post creation should succeed");
        Assert.That(createResponse.Data, Is.Not.Null, "Created post should not be null");

        var createdPost = createResponse.Data!;
        Logger.LogInformation($"Created post via API with ID: {createdPost.Id}");

        // Step 2: Verify UI is accessible (demonstrating combined UI + API testing)
        // Ensure DriverContext is available after async operation
        EnsureDriverContext();
        _loginPage!.Navigate();
        _loginPage.Login("standard_user", "secret_sauce");

        Assert.That(_homePage!.IsHomePageDisplayed(), Is.True, "Home page should be accessible");

        // In a real scenario, you might navigate to a page showing the post
        // and verify it's displayed correctly

        Logger.LogInformation("Integration test completed: Post created via API and UI context verified");
    }

    [Test]
    [AdoTestCase(3003)]
    [Description("End-to-end test: Verify product count matches expected data")]
    public async Task ProductCountVerificationTest()
    {
        Logger.LogInformation("Starting product count verification test");

        // Step 1: Login via UI
        _loginPage!.Navigate();
        _loginPage.Login("standard_user", "secret_sauce");

        Assert.That(_homePage!.IsHomePageDisplayed(), Is.True, "Home page should be displayed");

        // Step 2: Get product count from UI
        var productCount = _homePage.GetProductCount();
        var productNames = _homePage.GetProductNames();

        Logger.LogInformation($"Found {productCount} products on UI");
        Logger.LogInformation($"Product names: {string.Join(", ", productNames)}");

        // Step 3: Verify UI state
        Assert.That(productCount, Is.GreaterThan(0), "Should have products displayed");
        Assert.That(productNames.Count, Is.EqualTo(productCount), "Product count should match names count");

        // Step 4: API call to verify backend state (if API exists)
        // In this example, we're demonstrating the pattern
        var apiResponse = await _apiClient!.GetAllUsersAsync();
        Assert.That(apiResponse.IsSuccess, Is.True, "API should be accessible");

        Logger.LogInformation("Integration test completed: Product count verified across UI and API");
    }

    [Test]
    [AdoTestCase(3004)]
    [Description("End-to-end test: Complete shopping flow with API verification")]
    public async Task CompleteShoppingFlowTest()
    {
        Logger.LogInformation("Starting complete shopping flow test");

        // Step 1: Login via UI
        _loginPage!.Navigate();
        _loginPage.Login("standard_user", "secret_sauce");

        Assert.That(_homePage!.IsHomePageDisplayed(), Is.True, "Home page should be displayed");

        // Step 2: Get product list
        var productNames = _homePage.GetProductNames();
        Assert.That(productNames.Count, Is.GreaterThan(0), "Products should be available");

        // Step 3: Add product to cart
        var firstProduct = productNames.First();
        Logger.LogInformation($"Adding product '{firstProduct}' to cart");
        _homePage.AddProductToCart(firstProduct);

        // Step 4: Navigate to cart
        _homePage.ClickShoppingCart();
        Assert.That(_cartPage!.IsCartPageDisplayed(), Is.True, "Cart page should be displayed");

        // Step 5: Verify cart contents
        var cartItemCount = _cartPage.GetCartItemCount();
        Assert.That(cartItemCount, Is.EqualTo(1), "Cart should contain one item");

        var cartItems = _cartPage.GetCartItemNames();
        Assert.That(cartItems, Contains.Item(firstProduct), "Cart should contain the added product");

        // Step 6: Verify API is accessible (could verify order creation via API)
        // Note: This await doesn't need EnsureDriverContext since we're not using UI after it
        var apiResponse = await _apiClient!.GetAllUsersAsync();
        Assert.That(apiResponse.IsSuccess, Is.True, "API should be accessible for order verification");

        Logger.LogInformation("Complete shopping flow test finished successfully");
    }
}
