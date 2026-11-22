using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

// Сховище на диску у форматі JSON з кешуванням у пам'яті.
// Шлях приходить ззовні (з конфігурації), а запис атомарний.
public sealed class FileCatalogStore(string path) : ICatalogStore
{
    private readonly Dictionary<string, Product> _cache = new(StringComparer.OrdinalIgnoreCase);
    private readonly string _path = Path.GetFullPath(path);
    private bool _loaded;

    // Ліниве завантаження: файл читається лише при першому зверненні.
    private void EnsureLoaded()
    {
        if (_loaded) return;
        foreach (var p in CatalogJson.Load(_path))
            _cache[p.Id] = p;
        _loaded = true;
    }

    // Запис поточного стану: .tmp + File.Move (див. CatalogJson.Save).
    private void Flush() => CatalogJson.Save(_cache.Values, _path);

    public IReadOnlyList<Product> Find(Func<Product, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        EnsureLoaded();
        return _cache.Values.Where(predicate).ToList();
    }

    public IReadOnlyList<Product> List()
    {
        EnsureLoaded();
        return _cache.Values.ToList();
    }

    public Product? GetById(string id)
    {
        EnsureLoaded();
        return _cache.GetValueOrDefault(id);
    }

    public void Add(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        EnsureLoaded();
        if (_cache.ContainsKey(item.Id))
            throw new InvalidOperationException($"Запис з id={item.Id} уже існує.");
        _cache.Add(item.Id, item);
        Flush();
    }

    public void Update(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        EnsureLoaded();
        _cache[item.Id] = item;
        Flush();
    }

    public bool Remove(string id)
    {
        EnsureLoaded();
        if (!_cache.Remove(id)) return false;
        Flush();
        return true;
    }
}