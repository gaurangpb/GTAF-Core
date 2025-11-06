using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Drawing;

namespace Framework.Core.Utilities;

public static class ExtensionMethods
{
    public static void ScrollIntoView(this IWebElement element, IWebDriver driver)
    {
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
    }

    public static void HighlightElement(this IWebElement element, IWebDriver driver, string color = "yellow")
    {
        var originalStyle = element.GetAttribute("style");
        ((IJavaScriptExecutor)driver).ExecuteScript($"arguments[0].style.border='3px solid {color}';", element);
        Thread.Sleep(500);
        ((IJavaScriptExecutor)driver).ExecuteScript($"arguments[0].style.border='{originalStyle}';", element);
    }

    public static void ClickWithJavaScript(this IWebElement element, IWebDriver driver)
    {
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
    }

    public static void SetAttribute(this IWebElement element, IWebDriver driver, string attributeName, string value)
    {
        ((IJavaScriptExecutor)driver).ExecuteScript($"arguments[0].setAttribute('{attributeName}', '{value}');", element);
    }

    public static string GetComputedStyle(this IWebElement element, IWebDriver driver, string property)
    {
        return ((IJavaScriptExecutor)driver).ExecuteScript($"return window.getComputedStyle(arguments[0]).{property};", element).ToString();
    }

    public static bool IsElementInViewport(this IWebElement element, IWebDriver driver)
    {
        return (bool)((IJavaScriptExecutor)driver).ExecuteScript(
            "var rect = arguments[0].getBoundingClientRect();" +
            "return (rect.top >= 0 && rect.left >= 0 && rect.bottom <= (window.innerHeight || document.documentElement.clientHeight) && " +
            "rect.right <= (window.innerWidth || document.documentElement.clientWidth));", element);
    }
}

