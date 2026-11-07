using Core.Domain;
using Core.Services;
using Core.Storage;

namespace Core.Tests;

public class ImportTests
{
    [Fact]
    public async Task ImportAsync_WhenAlreadyCancelled_Throws()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var service = new CatalogService(new InMemoryCatalogStore(Array.Empty<Product>()));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.ImportAsync(new JsonCatalogImporter(), "any.json", cts.Token));
    }

    [Fact]
    public async Task LoadAsync_BadRecord_ThrowsDomainException_WithRecordNumber()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");
        try
        {
            await File.WriteAllTextAsync(path,
                """[{"Id":"t0000009","Sku":"SKU-X","Name":"Bad","Unit":"pcs","Quantity":-5}]""");

            var ex = await Assert.ThrowsAsync<DomainException>(
                () => new JsonCatalogImporter().LoadAsync(path));

            Assert.IsAssignableFrom<ArgumentException>(ex.InnerException);
            Assert.Contains("1:", ex.Message);
        }
        finally { File.Delete(path); }
    }
}