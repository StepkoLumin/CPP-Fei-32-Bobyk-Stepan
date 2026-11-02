using Core;
using Core.Abstractions;
using Core.Reports;
using Core.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

ICatalogStore store = StoreFactory.Create(args, useCaching: true);
var service = new CatalogService(store);

var items = service.All();
var command = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "report-top";

switch (command)
{
    case "report-top":
        Print(ReportService.TopByQuantity(items, 5));
        break;

    case "report-low":
        Print(ReportService.LowStock(items, 10));
        break;

    case "report-groups":
        foreach (var g in ReportService.ByUnit(items))
            Console.WriteLine($"  {g.Key,-6} позицій: {g.Count,3}  сумарно: {g.TotalQuantity,6}");
        break;

    case "report-groups-query":
        foreach (var g in ReportService.ByUnitQuerySyntax(items))
            Console.WriteLine($"  {g.Key,-6} позицій: {g.Count,3}  сумарно: {g.TotalQuantity,6}");
        break;

    case "report-groups-top":
        foreach (var g in ReportService.TopGroups(items, 2))
            Console.WriteLine($"  {g.Key,-6} позицій: {g.Count,3}  сумарно: {g.TotalQuantity,6}");
        break;

    case "report-sum":
        var t = ReportService.Totals(items);
        Console.WriteLine($"  позицій {t.Items}, всього {t.Total}, середнє {t.Average:F2}, макс {t.Max}");
        break;

    case "report-moves":
        foreach (var m in ReportService.MovementLines(items, SampleMovements.All()))
            Console.WriteLine($"  {m.Sku,-10} {m.Name,-22} {m.Delta,+5:+0;-0}");
        break;

    case "report-moves-all":
        foreach (var s in ReportService.MovementSummaries(items, SampleMovements.All()))
            Console.WriteLine($"  {s.Sku,-10} {s.Name,-22} переміщень: {s.Moves,2}  разом: {s.NetDelta,5:+0;-0;0}");
        break;

    case "report-bench":
        Console.WriteLine("  Замір на 100 000 записів (середнє з 5 запусків):");
        foreach (var r in ReportBenchmark.Run())
            Console.WriteLine($"  {r.Name,-42} {r.AvgMs,8:F1} мс");
        break;

    case "report-demo":
        var d = DeferredDemo.Run(items);
        Console.WriteLine($"Дефіцитних до змін:    {d.Before}");
        Console.WriteLine($"Дефіцитних після змін: {d.After}");
        Console.WriteLine($"У знімку було: {d.SnapshotBefore}, після Clear(): {d.SnapshotAfterClear}");
        break;

    default:
        Console.WriteLine("report-top | report-low | report-groups | report-groups-query | report-groups-top |");
        Console.WriteLine("report-sum | report-moves | report-moves-all | report-bench | report-demo");
        break;
}

static void Print(IReadOnlyList<StockLine> lines)
{
    foreach (var l in lines)
        Console.WriteLine($"  {l.Sku,-10} {l.Name,-22} {l.Quantity,6} {l.Unit}");
}