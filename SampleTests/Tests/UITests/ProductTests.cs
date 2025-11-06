using NUnit.Framework;
using Framework.Core.BaseClasses;
using Framework.Core.Attributes;
using SampleTests.Pages;

namespace SampleTests.Tests.UITests;

[TestFixture]
[AdoTestSuite(1002)]
public class ProductTests : BaseUITest
{
    private LoginPage? _loginPage;
    private HomePage? _homePage;
    private CartPage? _cartPage;

    protected override void SetUpTest()
    {
        // Initialize page objects
        _loginPage = new LoginPage();
        _homePage = new HomePage();
        _cartPage = new CartPage();
    }

    [Test]
    [AdoTestCase(2001)]
    [Description("Verify products are displayed on home page")]
    public void VerifyProductsDisplayedTest()
    {
        Logger.LogInformation("Starting products display test");

        _loginPage!.Navigate();
        _loginPage.Login("standard_user", "secret_sauce");

        Assert.That(_homePage!.IsHomePageDisplayed(), Is.True, "Home page should be displayed");

        var productCount = _homePage.GetProductCount();
        Assert.That(productCount, Is.GreaterThan(0), "At least one product should be displayed");

        Logger.LogInformation($"Found {productCount} products on the page");
    }

    [Test]
    [AdoTestCase(2002)]
    [Description("Verify adding product to cart")]
    public void AddProductToCartTest()
    {
        Logger.LogInformation("Starting add product to cart test");

        _loginPage!.Navigate();
        _loginPage.Login("standard_user", "secret_sauce");

        var productNames = _homePage!.GetProductNames();
        Assert.That(productNames.Count, Is.GreaterThan(0), "Products should be available");

        var firstProduct = productNames.First();
        Logger.LogInformation($"Adding product '{firstProduct}' to cart");

        _homePage.AddProductToCart(firstProduct);
        _homePage.ClickShoppingCart();

        Assert.That(_cartPage!.IsCartPageDisplayed(), Is.True, "Cart page should be displayed");
        Assert.That(_cartPage.GetCartItemCount(), Is.EqualTo(1), "Cart should contain one item");

        var cartItems = _cartPage.GetCartItemNames();
        Assert.That(cartItems, Contains.Item(firstProduct), "Cart should contain the added product");

        Logger.LogInformation("Product added to cart successfully");
    }

    [Test]
    [AdoTestCase(2003)]
    [Description("Verify logout functionality")]
    public void LogoutTest()
    {
        Logger.LogInformation("Starting logout test");

        _loginPage!.Navigate();
        _loginPage.Login("standard_user", "secret_sauce");

        Assert.That(_homePage!.IsHomePageDisplayed(), Is.True, "Home page should be displayed");

        _homePage.Logout();

        Assert.That(_loginPage.IsLoginPageDisplayed(), Is.True, "Should return to login page after logout");

        Logger.LogInformation("Logout test completed successfully");
    }
}
