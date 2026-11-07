using Core.Domain;

namespace Core.Tests;

public static class TestData
{
    public static IReadOnlyList<Product> Items() => new List<Product>
    {
        Product.Create("t0000001", "SKU-BIG",  "Big",    "pcs", 100),
        Product.Create("t0000002", "SKU-MID",  "Middle", "pcs",  50),
        Product.Create("t0000003", "SKU-LOW1", "Low 1",  "m",     3),
        Product.Create("t0000004", "SKU-LOW2", "Low 2",  "m",     9),
    };
}