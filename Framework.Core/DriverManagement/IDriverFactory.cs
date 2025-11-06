using OpenQA.Selenium;
using Framework.Core.Configuration;

namespace Framework.Core.DriverManagement;

public interface IDriverFactory
{
    IWebDriver CreateDriver(WebDriverSettings settings);
    IWebDriver CreateChromeDriver(WebDriverSettings settings);
    IWebDriver CreateFirefoxDriver(WebDriverSettings settings);
    IWebDriver CreateEdgeDriver(WebDriverSettings settings);
    IWebDriver CreateRemoteDriver(WebDriverSettings settings);
}

