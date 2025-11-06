using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Remote;
using Framework.Core.Configuration;

namespace Framework.Core.DriverManagement;

public class DriverFactory : IDriverFactory
{
    public IWebDriver CreateDriver(WebDriverSettings settings)
    {
        return settings.BrowserType.ToLower() switch
        {
            "chrome" => CreateChromeDriver(settings),
            "firefox" => CreateFirefoxDriver(settings),
            "edge" => CreateEdgeDriver(settings),
            _ => CreateChromeDriver(settings)
        };
    }

    public IWebDriver CreateChromeDriver(WebDriverSettings settings)
    {
        var options = new OpenQA.Selenium.Chrome.ChromeOptions();

        if (settings.IsHeadless)
        {
            options.AddArgument("--headless");
        }

        if (settings.ChromeOptions.Arguments.Any())
        {
            options.AddArguments(settings.ChromeOptions.Arguments);
        }

        if (settings.ChromeOptions.Preferences.Any())
        {
            var prefs = new Dictionary<string, object>();
            foreach (var pref in settings.ChromeOptions.Preferences)
            {
                prefs[pref.Key] = pref.Value;
            }
            options.AddUserProfilePreference("prefs", prefs);
        }

        if (settings.IsRemote && !string.IsNullOrEmpty(settings.RemoteUrl))
        {
            return new RemoteWebDriver(new Uri(settings.RemoteUrl), options);
        }

        return new ChromeDriver(options);
    }

    public IWebDriver CreateFirefoxDriver(WebDriverSettings settings)
    {
        var options = new OpenQA.Selenium.Firefox.FirefoxOptions();

        if (settings.IsHeadless)
        {
            options.AddArgument("--headless");
        }

        if (settings.FirefoxOptions.Arguments.Any())
        {
            options.AddArguments(settings.FirefoxOptions.Arguments);
        }

        if (settings.IsRemote && !string.IsNullOrEmpty(settings.RemoteUrl))
        {
            return new RemoteWebDriver(new Uri(settings.RemoteUrl), options);
        }

        return new FirefoxDriver(options);
    }

    public IWebDriver CreateEdgeDriver(WebDriverSettings settings)
    {
        var options = new OpenQA.Selenium.Edge.EdgeOptions();

        if (settings.IsHeadless)
        {
            options.AddArgument("--headless");
        }

        if (settings.IsRemote && !string.IsNullOrEmpty(settings.RemoteUrl))
        {
            return new RemoteWebDriver(new Uri(settings.RemoteUrl), options);
        }

        return new EdgeDriver(options);
    }

    public IWebDriver CreateRemoteDriver(WebDriverSettings settings)
    {
        if (string.IsNullOrEmpty(settings.RemoteUrl))
        {
            throw new ArgumentException("RemoteUrl must be specified for remote driver");
        }

        // Use DriverOptions for remote driver
        DriverOptions options = settings.BrowserType.ToLower() switch
        {
            "chrome" => new OpenQA.Selenium.Chrome.ChromeOptions(),
            "firefox" => new OpenQA.Selenium.Firefox.FirefoxOptions(),
            "edge" => new OpenQA.Selenium.Edge.EdgeOptions(),
            _ => new OpenQA.Selenium.Chrome.ChromeOptions()
        };

        return new RemoteWebDriver(new Uri(settings.RemoteUrl), options);
    }
}

