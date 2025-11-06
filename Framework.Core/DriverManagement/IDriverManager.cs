using OpenQA.Selenium;
using Framework.Core.Configuration;

namespace Framework.Core.DriverManagement;

public interface IDriverManager
{
    IWebDriver GetDriver();
    IWebDriver CreateDriver(WebDriverSettings settings);
    void QuitDriver();
    void DisposeDriver();
    DriverContext GetDriverContext();
}

