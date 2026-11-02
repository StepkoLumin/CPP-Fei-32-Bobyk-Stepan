namespace Core.Reports;

public sealed record StockMovement(string ProductId, int Delta);

public static class SampleMovements
{
    // Id збігаються з товарами з SampleData (p0000001 ... p0000017).
    public static IEnumerable<StockMovement> All() => new List<StockMovement>
    {
        new("p0000001",  50),
        new("p0000001", -20),
        new("p0000007",  10),
        new("p0000008",   5),
        new("p0000008",  -2),
        new("p0000010", -30),
        new("p0000013",  15),
        new("p0000014", 100),
        new("p0000014", -40),
        new("p0000016",  -5),
    };
}