using Core.Domain;

namespace Core.Reports;

public sealed record DeferredDemoResult(int Before, int After, int SnapshotBefore, int SnapshotAfterClear);

public static class DeferredDemo
{
    public static DeferredDemoResult Run(IEnumerable<Product> items)
    {
        var source = items.ToList();
        if (source.Count == 0) return new DeferredDemoResult(0, 0, 0, 0);

        var query = source.Where(p => p.Quantity < 10);       // запит побудовано, не виконано
        var extra = source.OrderBy(p => p.Quantity).First();  // елемент з найменшим залишком

        int before = query.Count();                           // перше виконання
        source.Add(extra);                                    // змінюємо джерело
        int after = query.Count();                            // друге виконання: число більше

        var snapshot = query.ToList();                        // фіксуємо результат
        int snapBefore = snapshot.Count;
        source.Clear();
        int snapAfter = snapshot.Count;                       // не змінюється

        return new DeferredDemoResult(before, after, snapBefore, snapAfter);
    }
}