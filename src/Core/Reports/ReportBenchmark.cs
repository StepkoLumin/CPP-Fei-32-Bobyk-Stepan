using System.Diagnostics;
using Core.Domain;

namespace Core.Reports;

public sealed record BenchmarkResult(string Name, double AvgMs);

public static class ReportBenchmark
{
    public static List<Product> Generate(int count)
    {
        var units = new[] { "шт", "м", "кг", "л" };
        var rnd = new Random(42);                 // фіксоване зерно: дані однакові щоразу
        var list = new List<Product>(count);
        for (int i = 1; i <= count; i++)
            list.Add(Product.Create($"g{i:D7}", $"SKU-{i:D6}", $"Товар {i}",
                                    units[i % units.Length], rnd.Next(0, 500)));
        return list;
    }

    public static IReadOnlyList<BenchmarkResult> Run(int count = 100_000, int repeats = 5)
    {
        var data = Generate(count);
        var results = new List<BenchmarkResult>();

        // Прогрів: перший запуск повільніший через JIT-компіляцію, його не міряємо
        ReportService.ByUnit(data);

        results.Add(Measure("ByUnit (GroupBy)", repeats, () => ReportService.ByUnit(data)));
        results.Add(Measure("TopByQuantity (сортування 100 000)", repeats, () => ReportService.TopByQuantity(data, 5)));
        results.Add(Measure("LowStock (Where + сортування)", repeats, () => ReportService.LowStock(data, 10)));

        // Порівняння: запит без ToList, який перебирається тричі
        results.Add(Measure("Без ToList: запит перебирається 3 рази", repeats, () =>
        {
            var query = data.Where(p => p.Quantity < 100)
                            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit));
            int count1 = query.Count();                 // прохід 1
            int sum = query.Sum(l => l.Quantity);       // прохід 2
            var list = query.ToList();                  // прохід 3
            return count1 + sum + list.Count;
        }));

        // Те саме з ToList посередині: фільтр + проєкція виконуються один раз
        results.Add(Measure("З ToList: матеріалізовано 1 раз", repeats, () =>
        {
            var list = data.Where(p => p.Quantity < 100)
                           .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
                           .ToList();                   // єдиний прохід
            int count1 = list.Count;                    // властивість, без обходу
            int sum = list.Sum(l => l.Quantity);        // обхід уже готового списку
            return count1 + sum + list.Count;
        }));

        return results;
    }

    private static BenchmarkResult Measure(string name, int repeats, Func<object> action)
    {
        double total = 0;
        for (int i = 0; i < repeats; i++)
        {
            var sw = Stopwatch.StartNew();
            action();
            sw.Stop();
            total += sw.Elapsed.TotalMilliseconds;
        }
        return new BenchmarkResult(name, total / repeats);
    }
}