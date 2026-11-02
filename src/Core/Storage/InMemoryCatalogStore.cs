using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

// Реалізація сховища в оперативній пам'яті на основі Dictionary
public sealed class InMemoryCatalogStore(IEnumerable<Product>? seed = null) : ICatalogStore
{
    // Словник для швидкого пошуку за id без урахування регістру (OrdinalIgnoreCase)
    private readonly Dictionary<string, Product> _items =
        (seed ?? []).ToDictionary(p => p.Id, StringComparer.OrdinalIgnoreCase);

    // Пошук за умовою (предикатом) — додаткове завдання
    public IReadOnlyList<Product> Find(Func<Product, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return _items.Values.Where(predicate).ToList();
    }

    // Повертає список усіх товарів із словника
    public IReadOnlyList<Product> List() => _items.Values.ToList();

    // Безпечний пошук за id (повертає null, якщо ключа немає)
    public Product? GetById(string id) => _items.GetValueOrDefault(id);

    // Додавання з перевіркою на унікальність id
    public void Add(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (_items.ContainsKey(item.Id))
            throw new InvalidOperationException($"Запис з id={item.Id} уже існує.");
        _items.Add(item.Id, item);
    }

    // Оновлення запису в словнику
    public void Update(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items[item.Id] = item;
    }

    // Видалення запису за id
    public bool Remove(string id) => _items.Remove(id);
}