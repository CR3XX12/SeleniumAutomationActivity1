using OpenQA.Selenium;
using SeleniumAutomation.Tests.Infrastructure;
using SeleniumAutomation.Tests.Pages.Components;

namespace SeleniumAutomation.Tests.Pages;

public class ProductsPage
{
    private readonly IWebDriver driver;
    private readonly BrowserActions actions;
    private readonly CartHeader cartHeader;
    private static readonly By Title = By.CssSelector("[data-test='title']");
    private static readonly By Products = By.CssSelector("[data-test='inventory-item']");

    public ProductsPage(IWebDriver driver, BrowserActions actions)
    {
        this.driver = driver;
        this.actions = actions;
        cartHeader = new CartHeader(driver, actions);
    }

    public string Heading => actions.Element("Read visible Products heading", Title,
        element => element.Text, requireText: true);

    public int ProductCount => actions.CountElements("Count available products", Products);

    public string UrlPath => actions.Run("Read current URL path", null, () => new Uri(driver.Url).AbsolutePath);

    public int CartItemCount => cartHeader.ItemCount;

    public void AddToCart(string productSlug)
    {
        var add = By.CssSelector($"[data-test='add-to-cart-{productSlug}']");
        var remove = By.CssSelector($"[data-test='remove-{productSlug}']");
        actions.Element("Add selected product to cart", add, element => element.Click(), requireEnabled: true);
        actions.Element("Wait for selected product's Remove button", remove, element => element.Displayed);
    }

    public CartPage OpenCart() => cartHeader.Open();
}
