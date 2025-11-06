using NUnit.Framework;
using Framework.Core.BaseClasses;
using Framework.Core.Attributes;
using SampleTests.Pages;

namespace SampleTests.Tests.UITests;

[TestFixture]
[AdoTestSuite(1001)]
public class LoginTests : BaseUITest
{
    private LoginPage? _loginPage;
    private HomePage? _homePage;

    protected override void SetUpTest()
    {
        // Initialize page objects
        _loginPage = new LoginPage();
        _homePage = new HomePage();
    }

    [Test]
    [AdoTestCase(1001)]
    [Description("Verify successful login with valid credentials")]
    public void ValidLoginTest()
    {
        Logger.LogInformation("Starting valid login test");
        
        _loginPage!.Navigate();
        Assert.That(_loginPage.IsLoginPageDisplayed(), Is.True, "Login page should be displayed");

        _loginPage.Login("standard_user", "secret_sauce");
        
        Assert.That(_homePage!.IsHomePageDisplayed(), Is.True, "Home page should be displayed after login");
        Assert.That(_homePage.GetPageTitle(), Is.EqualTo("Products"), "Page title should be 'Products'");
        
        Logger.LogInformation("Login test completed successfully");
    }

    [Test]
    [AdoTestCase(1002)]
    [Description("Verify login fails with invalid credentials")]
    public void InvalidLoginTest()
    {
        Logger.LogInformation("Starting invalid login test");
        
        _loginPage!.Navigate();
        _loginPage.Login("invalid_user", "wrong_password");
        
        Assert.That(_loginPage.IsErrorMessageDisplayed(), Is.True, "Error message should be displayed");
        Assert.That(_loginPage.GetErrorMessage(), Does.Contain("Epic sadface"), "Error message should contain expected text");
        
        Logger.LogInformation("Invalid login test completed successfully");
    }

    [Test]
    [AdoTestCase(1003)]
    [Description("Verify login fails with empty credentials")]
    public void EmptyCredentialsLoginTest()
    {
        Logger.LogInformation("Starting empty credentials login test");
        
        _loginPage!.Navigate();
        _loginPage.ClickLogin();
        
        Assert.That(_loginPage.IsErrorMessageDisplayed(), Is.True, "Error message should be displayed");
        
        Logger.LogInformation("Empty credentials login test completed");
    }
}
