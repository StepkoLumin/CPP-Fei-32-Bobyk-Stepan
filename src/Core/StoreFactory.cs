using Core.Abstractions;
using Core.Storage;

namespace Core;

public static class StoreFactory
{
    // Шлях до файлу даних приходить із конфігурації, а не зашитий у коді.
    public static ICatalogStore Create(string[] args, string dataFilePath, bool useCaching = false)
    {
        bool useFile = args.Contains("file", StringComparer.OrdinalIgnoreCase);

        ICatalogStore store = useFile
            ? new FileCatalogStore(dataFilePath)
            : new InMemoryCatalogStore(SampleData.Products());

        return useCaching ? new CachingCatalogStore(store) : store;
    }
}