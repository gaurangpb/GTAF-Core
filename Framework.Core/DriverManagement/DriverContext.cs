using OpenQA.Selenium;
using Framework.Core.Configuration;

namespace Framework.Core.DriverManagement;

public class DriverContext
{
    public IWebDriver Driver { get; }
    public WebDriverSettings Settings { get; }

    public DriverContext(IWebDriver driver, WebDriverSettings settings)
    {
        Driver = driver;
        Settings = settings;
    }

    public void Navigate(string url)
    {
        Driver.Navigate().GoToUrl(url);
    }

    public string GetCurrentUrl()
    {
        return Driver.Url;
    }

    public string GetPageTitle()
    {
        return Driver.Title;
    }

    public string GetPageSource()
    {
        return Driver.PageSource;
    }

    public byte[] TakeScreenshot()
    {
        var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
        return screenshot.AsByteArray;
    }

    public string SaveScreenshot(string filePath)
    {
        var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
        screenshot.SaveAsFile(filePath);
        return filePath;
    }
}

