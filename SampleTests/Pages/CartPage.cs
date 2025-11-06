using OpenQA.Selenium;
using Framework.Core.Utilities;

namespace SampleTests.Pages;

public class CartPage : BasePage
{
    private By CartTitle => By.CssSelector(".title");
    private By CartItems => By.CssSelector(".cart_item");
    private By CheckoutButton => By.Id("checkout");
    private By ContinueShoppingButton => By.Id("continue-shopping");
    private By RemoveButton(string productName) => By.XPath($"//div[text()='{productName}']/ancestor::div[@class='cart_item']//button");

    public bool IsCartPageDisplayed()
    {
        return IsElementVisible(CartTitle, timeoutSeconds: 10);
    }

    public int GetCartItemCount()
    {
        return FindElements(CartItems).Count;
    }

    public void ClickCheckout()
    {
        WaitForElementToBeClickable(CheckoutButton);
        FindElement(CheckoutButton).Click();
    }

    public void ClickContinueShopping()
    {
        WaitForElementToBeClickable(ContinueShoppingButton);
        FindElement(ContinueShoppingButton).Click();
    }

    public void RemoveItem(string productName)
    {
        var removeButton = RemoveButton(productName);
        if (IsElementVisible(removeButton, timeoutSeconds: 5))
        {
            FindElement(removeButton).Click();
        }
    }

    public List<string> GetCartItemNames()
    {
        var items = new List<string>();
        var cartItemElements = FindElements(CartItems);
        
        foreach (var item in cartItemElements)
        {
            var itemNameElement = item.FindElement(By.CssSelector(".inventory_item_name"));
            items.Add(itemNameElement.Text);
        }
        
        return items;
    }
}
