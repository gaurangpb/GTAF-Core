using OpenQA.Selenium;
using Framework.Core.Configuration;

namespace Framework.Core.DriverManagement;

public class DriverManager : IDriverManager
{
    private readonly IDriverFactory _driverFactory;
    private readonly ThreadLocal<IWebDriver> _driver = new(() => null!);
    private readonly ThreadLocal<DriverContext> _driverContext = new(() => null!);

    public DriverManager(IDriverFactory driverFactory)
    {
        _driverFactory = driverFactory;
    }

    public IWebDriver GetDriver()
    {
        if (_driver.Value == null)
        {
            throw new InvalidOperationException("Driver has not been initialized. Call CreateDriver first.");
        }
        return _driver.Value;
    }

    public IWebDriver CreateDriver(WebDriverSettings settings)
    {
        if (_driver.Value != null)
        {
            QuitDriver();
        }

        var driver = _driverFactory.CreateDriver(settings);
        
        // Configure timeouts
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(settings.ImplicitWait);
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(settings.PageLoadTimeout);
        
        // Set window size
        if (settings.WindowSize.Width > 0 && settings.WindowSize.Height > 0)
        {
            driver.Manage().Window.Size = new System.Drawing.Size(settings.WindowSize.Width, settings.WindowSize.Height);
        }
        else
        {
            driver.Manage().Window.Maximize();
        }

        _driver.Value = driver;
        
        // Create driver context
        _driverContext.Value = new DriverContext(driver, settings);
        
        return driver;
    }

    public void QuitDriver()
    {
        if (_driver.Value != null)
        {
            try
            {
                _driver.Value.Quit();
            }
            catch (Exception)
            {
                // Ignore exceptions during quit
            }
            finally
            {
                _driver.Value = null!;
                _driverContext.Value = null!;
            }
        }
    }

    public void DisposeDriver()
    {
        QuitDriver();
        _driver.Dispose();
        _driverContext.Dispose();
    }

    public DriverContext GetDriverContext()
    {
        if (_driverContext.Value == null)
        {
            throw new InvalidOperationException("Driver context has not been initialized. Create driver first.");
        }
        return _driverContext.Value;
    }
}

