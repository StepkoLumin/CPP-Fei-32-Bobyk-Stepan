using System.Reflection;
using Core;
using Core.Abstractions;
using Core.Configuration;
using Core.Domain;
using Core.Reports;
using Core.Services;
using Core.Storage;
using Microsoft.Extensions.Configuration;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// --- Конфігурація: пізніше джерело перекриває раніше ---
var envName = Environment.GetEnvironmentVariable("CROSSAPP_ENVIRONMENT") ?? "Development";
var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddJsonFile($"appsettings.{envName}.json", optional: true)
    .AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true)
    .AddEnvironmentVariables(prefix: "CROSSAPP_")
    .AddCommandLine(args)
    .Build();

var options = config.Get<AppOptions>() ?? new AppOptions();

// Проста змінна CROSSAPP_DATA_PATH перекриває розділ Storage.
var legacy = Environment.GetEnvironmentVariable("CROSSAPP_DATA_PATH");
var storage = new StorageOptions
{
    DataPath = string.IsNullOrWhiteSpace(legacy) ? options.Storage.DataPath : legacy,
    FileName = options.Storage.FileName
};
var dataFile = storage.ResolveFullPath(AppContext.BaseDirectory);

// Secret: друкуємо лише факт наявності, ніколи саме значення.
var apiKey = config["Integration:ApiKey"];
var infoLines = new[]
{
    $"Файл даних : {dataFile}",
    apiKey is null ? "ApiKey: не заданий" : $"ApiKey: присутній, довжина {apiKey.Length}"
};

ICatalogStore store = StoreFactory.Create(args, dataFile, useCaching: true);
var service = new CatalogService(store);

// --- Скасування: Ctrl+C або таймаут (--cancel-after=мілісекунди) ---
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var cancelArg = args.FirstOrDefault(a => a.StartsWith("--cancel-after="));
if (cancelArg is not null)
    cts.CancelAfter(TimeSpan.FromMilliseconds(int.Parse(cancelArg["--cancel-after=".Length..])));

var command = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "report-top";

try
{
    switch (command)
    {
        case "config":
            Console.WriteLine($"Середовище    : {envName}");
            Console.WriteLine($"Рівень логу   : {options.Logging.MinimumLevel}");
            Console.WriteLine($"Типова одиниця: {options.Warehouse.DefaultUnit}");
            foreach (var line in infoLines) Console.WriteLine(line);
            break;

        case "export":
            foreach (var line in infoLines) Console.WriteLine(line);
            var outArg = args.FirstOrDefault(a => a.StartsWith("--out="));
            var exportPath = outArg is null ? dataFile : outArg["--out=".Length..];
            var all = service.All();
            CatalogJson.Save(all, exportPath);
            Console.WriteLine($"Експортовано {all.Count} записів у {Path.GetFullPath(exportPath)}");
            break;

        case "import":
            var dataPath = args.Where(a => !a.StartsWith("--")).Skip(1).FirstOrDefault()
                           ?? Path.Combine("data", "import.json");
            try
            {
                var added = await service.ImportAsync(new JsonCatalogImporter(), dataPath, cts.Token);
                Console.WriteLine($"Імпортовано записів: {added}");
            }
            catch (OperationCanceledException) { Console.WriteLine("Імпорт скасовано."); }
            catch (DomainException ex) { Console.WriteLine($"Дані відхилено: {ex.Message}"); }
            catch (FileNotFoundException) { Console.WriteLine($"Файл не знайдено: {dataPath}"); }
            catch (System.Text.Json.JsonException ex) { Console.WriteLine($"Некоректний JSON: {ex.Message}"); }
            break;

        case "report-top":
            Print(ReportService.TopByQuantity(service.All(), 5));
            break;

        case "report-low":
            Print(ReportService.LowStock(service.All(), 10));
            break;

        case "report-groups":
            foreach (var g in ReportService.ByUnit(service.All()))
                Console.WriteLine($"  {g.Key,-6} позицій: {g.Count,3}  сумарно: {g.TotalQuantity,6}");
            break;

        case "report-groups-query":
            foreach (var g in ReportService.ByUnitQuerySyntax(service.All()))
                Console.WriteLine($"  {g.Key,-6} позицій: {g.Count,3}  сумарно: {g.TotalQuantity,6}");
            break;

        case "report-groups-top":
            foreach (var g in ReportService.TopGroups(service.All(), 2))
                Console.WriteLine($"  {g.Key,-6} позицій: {g.Count,3}  сумарно: {g.TotalQuantity,6}");
            break;

        case "report-sum":
            var t = ReportService.Totals(service.All());
            Console.WriteLine($"  позицій {t.Items}, всього {t.Total}, середнє {t.Average:F2}, макс {t.Max}");
            break;

        case "report-moves":
            foreach (var m in ReportService.MovementLines(service.All(), SampleMovements.All()))
                Console.WriteLine($"  {m.Sku,-10} {m.Name,-22} {m.Delta,+5:+0;-0}");
            break;

        case "report-moves-all":
            foreach (var s in ReportService.MovementSummaries(service.All(), SampleMovements.All()))
                Console.WriteLine($"  {s.Sku,-10} {s.Name,-22} переміщень: {s.Moves,2}  разом: {s.NetDelta,5:+0;-0;0}");
            break;

        case "report-bench":
            Console.WriteLine("  Замір на 100 000 записів (середнє з 5 запусків):");
            foreach (var r in ReportBenchmark.Run())
                Console.WriteLine($"  {r.Name,-42} {r.AvgMs,8:F1} мс");
            break;

        case "report-demo":
            var d = DeferredDemo.Run(service.All());
            Console.WriteLine($"Дефіцитних до змін:    {d.Before}");
            Console.WriteLine($"Дефіцитних після змін: {d.After}");
            Console.WriteLine($"У знімку було: {d.SnapshotBefore}, після Clear(): {d.SnapshotAfterClear}");
            break;

        case "report-empty":
            var empty = Array.Empty<Product>();
            var te = ReportService.Totals(empty);
            Console.WriteLine($"Totals: {te.Items}, {te.Total}, {te.Average}, {te.Max}");
            Console.WriteLine($"LowStock: {ReportService.LowStock(empty, 10).Count}");
            Console.WriteLine($"Top: {ReportService.TopByQuantity(empty, 5).Count}");
            Console.WriteLine($"Groups: {ReportService.ByUnit(empty).Count}");
            break;

        default:
            Console.WriteLine("config | export | import | report-top | report-low | report-groups | report-groups-query |");
            Console.WriteLine("report-groups-top | report-sum | report-moves | report-moves-all | report-bench | report-demo | report-empty");
            break;
    }
}
catch (StorageException ex)
{
    Console.WriteLine(ex.Message);
}

static void Print(IReadOnlyList<StockLine> lines)
{
    foreach (var l in lines)
        Console.WriteLine($"  {l.Sku,-10} {l.Name,-22} {l.Quantity,6} {l.Unit}");
}