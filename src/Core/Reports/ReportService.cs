using Core.Domain;

namespace Core.Reports;

public static class ReportService
{
    // 1) Дефіцит: Where → OrderBy/ThenBy → Select
    public static IReadOnlyList<StockLine> LowStock(IEnumerable<Product> source, int threshold) =>
        source.Where(p => p.Quantity < threshold)
              .OrderBy(p => p.Quantity)
              .ThenBy(p => p.Sku, StringComparer.Ordinal)
              .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
              .ToList();

    // 2) Топ-N через власний TopBy
    public static IReadOnlyList<StockLine> TopByQuantity(IEnumerable<Product> source, int n) =>
        source.TopBy(p => p.Quantity, n, p => p.Sku)
              .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
              .ToList();

    // 3) Групування за одиницею
    public static IReadOnlyList<GroupSummary> ByUnit(IEnumerable<Product> source) =>
        source.GroupBy(p => p.Unit, StringComparer.OrdinalIgnoreCase)
              .Select(g => new GroupSummary(g.Key, g.Count(), g.Sum(p => p.Quantity)))
              .OrderByDescending(s => s.TotalQuantity)
              .ToList();

    // 3б) Те саме в синтаксисі запитів
    public static IReadOnlyList<GroupSummary> ByUnitQuerySyntax(IEnumerable<Product> source) =>
        (from product in source
         group product by product.Unit into g
         orderby g.Sum(p => p.Quantity) descending
         select new GroupSummary(g.Key, g.Count(), g.Sum(p => p.Quantity)))
        .ToList();

    // 3в) Топ-N груп за сумою
    public static IReadOnlyList<GroupSummary> TopGroups(IEnumerable<Product> source, int n) =>
        ByUnit(source).TopBy(s => s.TotalQuantity, n, s => s.Key).ToList();

    // 4) Агрегати
    public static (int Items, int Total, double Average, int Max) Totals(IEnumerable<Product> source)
    {
        var list = source.ToList();
        return list.Count == 0
            ? (0, 0, 0d, 0)
            : (list.Count, list.Sum(p => p.Quantity),
               list.Average(p => p.Quantity), list.Max(p => p.Quantity));
    }

        // 5) Join: лише товари, які мають переміщення (внутрішнє з'єднання)
    public static IReadOnlyList<MovementLine> MovementLines(
        IEnumerable<Product> products, IEnumerable<StockMovement> movements) =>
        products.Join(movements,
                      product => product.Id,
                      movement => movement.ProductId,
                      (product, movement) => new MovementLine(product.Sku, product.Name, movement.Delta))
                .OrderBy(l => l.Sku, StringComparer.Ordinal)
                .ToList();

    // 6) GroupJoin: ВСІ товари, навіть без переміщень (Moves = 0)
    public static IReadOnlyList<MovementSummary> MovementSummaries(
        IEnumerable<Product> products, IEnumerable<StockMovement> movements) =>
        products.GroupJoin(movements,
                           product => product.Id,
                           movement => movement.ProductId,
                           (product, ms) => new MovementSummary(
                               product.Sku, product.Name, ms.Count(), ms.Sum(m => m.Delta)))
                .OrderBy(s => s.Sku, StringComparer.Ordinal)
                .ToList();
}