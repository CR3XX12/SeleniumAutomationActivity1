using System.Globalization;
using OpenQA.Selenium;
using SeleniumAutomation.Tests.Infrastructure;

namespace SeleniumAutomation.Tests.Pages.Components;

internal sealed class CartHeader(IWebDriver driver, BrowserActions actions)
{
    private static readonly By Badge = By.CssSelector("[data-test='shopping-cart-badge']");
    private static readonly By Link = By.CssSelector("[data-test='shopping-cart-link']");

    public int ItemCount => actions.Elements("Read cart badge count", Badge,
        elements => elements.Count == 0 ? 0 : int.Parse(elements[0].Text, CultureInfo.InvariantCulture));

    public bool HasBadge => actions.Elements("Check whether the cart badge exists", Badge,
        elements => elements.Count > 0);

    public CartPage Open()
    {
        actions.Element("Open shopping cart", Link, element => element.Click(), requireEnabled: true);
        var cart = new CartPage(driver, actions);
        cart.WaitUntilLoaded();
        return cart;
    }
}
