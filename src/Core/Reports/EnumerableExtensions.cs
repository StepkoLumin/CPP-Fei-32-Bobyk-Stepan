namespace Core.Reports;

public static class EnumerableExtensions
{
    public static IEnumerable<T> TopBy<T>(
        this IEnumerable<T> source,
        Func<T, int> selector,
        int n,
        Func<T, string> tieBreaker) =>
        source.OrderByDescending(selector)
              .ThenBy(tieBreaker, StringComparer.Ordinal)
              .Take(n);
}