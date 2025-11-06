using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using Framework.Core.DriverManagement;
using Framework.Core.Configuration;
using Microsoft.Extensions.Configuration;

namespace Framework.Core.Utilities;

public abstract class BasePage
{
    /// <summary>
    /// Gets the DriverContext for the current thread from PageContextProvider.
    /// </summary>
    protected DriverContext DriverContext => PageContextProvider.GetDriverContext();

    /// <summary>
    /// Gets the Configuration for the current thread from PageContextProvider.
    /// Returns null if not set (Configuration is optional for most pages).
    /// </summary>
    protected IConfiguration? Configuration => PageContextProvider.GetConfiguration();

    /// <summary>
    /// Parameterless constructor - DriverContext and Configuration are accessed via PageContextProvider.
    /// </summary>
    protected BasePage()
    {
    }

    protected IWebElement FindElement(By locator, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(DriverContext.Driver, TimeSpan.FromSeconds(timeoutSeconds));
        return wait.Until(driver => driver.FindElement(locator));
    }

    protected IReadOnlyCollection<IWebElement> FindElements(By locator, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(DriverContext.Driver, TimeSpan.FromSeconds(timeoutSeconds));
        return wait.Until(driver => driver.FindElements(locator));
    }

    protected bool IsElementPresent(By locator, int timeoutSeconds = 5)
    {
        try
        {
            FindElement(locator, timeoutSeconds);
            return true;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
    }

    protected bool IsElementVisible(By locator, int timeoutSeconds = 5)
    {
        try
        {
            var element = FindElement(locator, timeoutSeconds);
            return element.Displayed;
        }
        catch
        {
            return false;
        }
    }

    protected void WaitForElementToBeVisible(By locator, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(DriverContext.Driver, TimeSpan.FromSeconds(timeoutSeconds));
        wait.Until(driver => driver.FindElement(locator).Displayed);
    }

    protected void WaitForElementToBeClickable(By locator, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(DriverContext.Driver, TimeSpan.FromSeconds(timeoutSeconds));
        wait.Until(ExpectedConditions.ElementToBeClickable(locator));
    }

    protected void WaitForPageLoad(int timeoutSeconds = 30)
    {
        var wait = new WebDriverWait(DriverContext.Driver, TimeSpan.FromSeconds(timeoutSeconds));
        wait.Until(driver => ((IJavaScriptExecutor)driver).ExecuteScript("return document.readyState").Equals("complete"));
    }
}

