using NUnit.Framework;
using SeleniumAutomation.Tests.Infrastructure;
using SeleniumAutomation.Tests.Pages;
using SeleniumAutomation.Tests.TestData;
using SeleniumAutomation.Tests.TestData.Products;

namespace SeleniumAutomation.Tests.Tests;

[TestFixture]
[Category("Cart")]
public class CartTests : BrowserTest
{
    private ProductsPage products = null!;
    private ProductCatalog catalog = null!;

    [SetUp]
    public void SignInAsStandardUser()
    {
        catalog = ProductCatalog.Load();
        var login = new LoginPage(Driver, Actions);
        login.Open(Settings.BaseUrl);
        login.SubmitCredentials(DemoUsers.Standard, DemoUsers.Password);
        products = new ProductsPage(Driver, Actions);
        Assert.That(products.Heading, Is.EqualTo(Content.Products.Heading));
        Assert.That(products.CartItemCount, Is.Zero, "Each test must start with an empty cart.");
    }

    [Test]
    public void AddingProductShowsCorrectDetailsInCart()
    {
        var product = catalog.Backpack;

        products.AddToCart(product.Slug);

        Assert.That(products.CartItemCount, Is.EqualTo(1));
        var cart = products.OpenCart();
        Assert.That(cart.Items, Is.EqualTo(new[] { new CartItem(product.Name, product.Price, 1) }));
        Assert.That(cart.CartItemCount, Is.EqualTo(1));
    }

    [Test]
    public void RemovingLastProductEmptiesCartAndClearsBadge()
    {
        var product = catalog.Backpack;
        products.AddToCart(product.Slug);
        var cart = products.OpenCart();
        Assert.That(cart.Items, Is.EqualTo(new[] { new CartItem(product.Name, product.Price, 1) }));
        Assert.That(cart.CartItemCount, Is.EqualTo(1));

        cart.RemoveProduct(product.Slug);

        Assert.That(cart.Items, Is.Empty);
        Assert.That(cart.CartItemCount, Is.Zero);
        Assert.That(cart.HasCartBadge, Is.False, "An empty cart must not display a badge, even one showing zero.");
    }

    [Test]
    public void AddingTwoProductsPreservesTheirDetailsAndQuantities()
    {
        products.AddToCart(catalog.Backpack.Slug);
        products.AddToCart(catalog.BikeLight.Slug);

        Assert.That(products.CartItemCount, Is.EqualTo(2));
        var cart = products.OpenCart();
        Assert.That(cart.Items, Is.EquivalentTo(new[]
        {
            new CartItem(catalog.Backpack.Name, catalog.Backpack.Price, 1),
            new CartItem(catalog.BikeLight.Name, catalog.BikeLight.Price, 1)
        }));
        Assert.That(cart.CartItemCount, Is.EqualTo(2));
    }
}
