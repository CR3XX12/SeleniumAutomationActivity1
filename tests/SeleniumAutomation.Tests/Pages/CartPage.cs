using System.Globalization;
using OpenQA.Selenium;
using SeleniumAutomation.Tests.Infrastructure;
using SeleniumAutomation.Tests.Pages.Components;

namespace SeleniumAutomation.Tests.Pages;

public sealed record CartItem(string Name, decimal UnitPrice, int Quantity);

public class CartPage
{
    private readonly BrowserActions actions;
    private readonly CartHeader cartHeader;
    private static readonly By List = By.CssSelector("[data-test='cart-list']");
    private static readonly By Rows = By.CssSelector("[data-test='inventory-item']");
    private static readonly By Name = By.CssSelector("[data-test='inventory-item-name']");
    private static readonly By Price = By.CssSelector("[data-test='inventory-item-price']");
    private static readonly By Quantity = By.CssSelector("[data-test='item-quantity']");

    public CartPage(IWebDriver driver, BrowserActions actions)
    {
        this.actions = actions;
        cartHeader = new CartHeader(driver, actions);
    }

    internal void WaitUntilLoaded() => actions.Element("Wait for cart list", List, element => element.Displayed);

    public int CartItemCount => cartHeader.ItemCount;

    public bool HasCartBadge => cartHeader.HasBadge;

    public IReadOnlyList<CartItem> Items => actions.Elements("Read cart product names, prices, and quantities", Rows,
        rows => rows.Select(row => new CartItem(
            row.FindElement(Name).Text,
            decimal.Parse(row.FindElement(Price).Text, NumberStyles.Currency, CultureInfo.GetCultureInfo("en-US")),
            int.Parse(row.FindElement(Quantity).Text, CultureInfo.InvariantCulture))).ToArray());

    public void RemoveProduct(string productSlug)
    {
        var remove = By.CssSelector($"[data-test='remove-{productSlug}']");
        actions.Element("Remove selected product from cart", remove, element => element.Click(), requireEnabled: true);
        actions.WaitForAbsent("Wait for removed product to leave the cart", remove);
    }
}
