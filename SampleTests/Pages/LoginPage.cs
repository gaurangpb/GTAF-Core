using OpenQA.Selenium;
using Framework.Core.Utilities;

namespace SampleTests.Pages;

public class LoginPage : BasePage
{
    private By UsernameField => By.Id("user-name");
    private By PasswordField => By.Id("password");
    private By LoginButton => By.Id("login-button");
    private By ErrorMessage => By.CssSelector("h3[data-test='error']");

    public void Navigate()
    {
        var baseUrl = Configuration?["Application:BaseUrl"] ?? "https://www.saucedemo.com";
        DriverContext.Driver.Navigate().GoToUrl(baseUrl);
        WaitForPageLoad();
    }

    public void EnterUsername(string username)
    {
        WaitForElementToBeVisible(UsernameField);
        FindElement(UsernameField).Clear();
        FindElement(UsernameField).SendKeys(username);
    }

    public void EnterPassword(string password)
    {
        WaitForElementToBeVisible(PasswordField);
        FindElement(PasswordField).Clear();
        FindElement(PasswordField).SendKeys(password);
    }

    public void ClickLogin()
    {
        WaitForElementToBeClickable(LoginButton);
        FindElement(LoginButton).Click();
    }

    public void Login(string username, string password)
    {
        EnterUsername(username);
        EnterPassword(password);
        ClickLogin();
    }

    public bool IsErrorMessageDisplayed()
    {
        return IsElementVisible(ErrorMessage, timeoutSeconds: 5);
    }

    public string GetErrorMessage()
    {
        if (IsErrorMessageDisplayed())
        {
            return FindElement(ErrorMessage).Text;
        }
        return string.Empty;
    }

    public bool IsLoginPageDisplayed()
    {
        return IsElementVisible(LoginButton, timeoutSeconds: 5);
    }
}
