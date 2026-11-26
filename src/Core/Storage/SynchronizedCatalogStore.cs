using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

// Робить будь-яке сховище безпечним для одночасних запитів: усі виклики під одним lock.
public sealed class SynchronizedCatalogStore(ICatalogStore inner) : ICatalogStore
{
    private readonly object _gate = new();

    public IReadOnlyList<Product> Find(Func<Product, bool> predicate)
    { lock (_gate) return inner.Find(predicate); }

    public IReadOnlyList<Product> List()
    { lock (_gate) return inner.List(); }

    public Product? GetById(string id)
    { lock (_gate) return inner.GetById(id); }

    public void Add(Product item)
    { lock (_gate) inner.Add(item); }

    public void Update(Product item)
    { lock (_gate) inner.Update(item); }

    public bool Remove(string id)
    { lock (_gate) return inner.Remove(id); }
}