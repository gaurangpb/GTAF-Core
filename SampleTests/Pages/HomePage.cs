using OpenQA.Selenium;
using Framework.Core.Utilities;

namespace SampleTests.Pages;

public class HomePage : BasePage
{
    private By ProductsTitle => By.CssSelector(".title");
    private By ShoppingCart => By.Id("shopping_cart_container");
    private By MenuButton => By.Id("react-burger-menu-btn");
    private By LogoutLink => By.Id("logout_sidebar_link");
    private By ProductItems => By.CssSelector(".inventory_item");
    private By AddToCartButton(string productName) => By.XPath($"//div[text()='{productName}']/ancestor::div[@class='inventory_item']//button");

    public bool IsHomePageDisplayed()
    {
        return IsElementVisible(ProductsTitle, timeoutSeconds: 10);
    }

    public string GetPageTitle()
    {
        WaitForElementToBeVisible(ProductsTitle);
        return FindElement(ProductsTitle).Text;
    }

    public void ClickShoppingCart()
    {
        WaitForElementToBeClickable(ShoppingCart);
        FindElement(ShoppingCart).Click();
    }

    public void AddProductToCart(string productName)
    {
        var addToCartButton = AddToCartButton(productName);
        WaitForElementToBeClickable(addToCartButton);
        FindElement(addToCartButton).Click();
    }

    public int GetProductCount()
    {
        WaitForElementToBeVisible(ProductItems);
        return FindElements(ProductItems).Count;
    }

    public void Logout()
    {
        WaitForElementToBeClickable(MenuButton);
        FindElement(MenuButton).Click();
        
        WaitForElementToBeClickable(LogoutLink);
        FindElement(LogoutLink).Click();
        
        WaitForPageLoad();
    }

    public List<string> GetProductNames()
    {
        var products = new List<string>();
        var productElements = FindElements(ProductItems);
        
        foreach (var product in productElements)
        {
            var productNameElement = product.FindElement(By.CssSelector(".inventory_item_name"));
            products.Add(productNameElement.Text);
        }
        
        return products;
    }
}
