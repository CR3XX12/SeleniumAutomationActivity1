using System.Text.Json;
using System.Text.RegularExpressions;

namespace SeleniumAutomation.Tests.TestData.Products;

public sealed record ProductDefinition
{
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public required decimal Price { get; init; }
}

public sealed record ProductCatalog
{
    public required ProductDefinition Backpack { get; init; }
    public required ProductDefinition BikeLight { get; init; }

    public static ProductCatalog Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "TestData", "Products", "products.json");
        ProductCatalog catalog;
        try
        {
            catalog = JsonSerializer.Deserialize<ProductCatalog>(File.ReadAllText(path),
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })
                ?? throw new JsonException("The product catalog must be an object, not null.");
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"Invalid product data in '{path}': {exception.Message}", exception);
        }

        foreach (var (key, product) in new[] { ("backpack", catalog.Backpack), ("bikeLight", catalog.BikeLight) })
        {
            if (product is null || string.IsNullOrWhiteSpace(product.Name)
                || product.Slug is null || !Regex.IsMatch(product.Slug, "^[a-z0-9]+(?:-[a-z0-9]+)*$")
                || product.Price <= 0)
            {
                throw new InvalidOperationException($"Product '{key}' requires a name, a valid slug, and a positive price in '{path}'.");
            }
        }

        return catalog;
    }
}
