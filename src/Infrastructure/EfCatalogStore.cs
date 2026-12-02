using Core.Abstractions;
using Core.Domain;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public sealed class EfCatalogStore(AppDbContext db)
    : ICatalogStore
{
    // Перетворення запису БД на доменний об'єкт
    private static Product ToDomain(ProductRow row)
    {
        return Product.Create(
            row.Id,
            row.Sku,
            row.Name,
            row.Unit,
            row.Quantity
        );
    }

    // Перетворення доменного об'єкта на запис БД
    private static ProductRow ToRow(Product p)
    {
        return new ProductRow
        {
            Id = p.Id,
            Sku = p.Sku,
            Name = p.Name,
            Unit = p.Unit,
            Quantity = p.Quantity
        };
    }

    // Отримання всіх товарів
    public IReadOnlyList<Product> List()
    {
        return db.Products
            .AsNoTracking()
            .OrderBy(x => x.Sku)
            .AsEnumerable()
            .Select(ToDomain)
            .ToList();
    }

    // Отримання товару за ідентифікатором
    public Product? GetById(string id)
    {
        var row = db.Products
            .AsNoTracking()
            .SingleOrDefault(x => x.Id == id);

        return row is null ? null : ToDomain(row);
    }

    // Пошук товарів за заданою умовою
    public IReadOnlyList<Product> Find(
        Func<Product, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        return db.Products
            .AsNoTracking()
            .AsEnumerable()
            .Select(ToDomain)
            .Where(predicate)
            .ToList();
    }

    // Додавання товару
    public void Add(Product item)
    {
        db.Products.Add(ToRow(item));
        db.SaveChanges();
    }

    // Оновлення товару
    public void Update(Product item)
    {
        var row = db.Products
            .Single(x => x.Id == item.Id);

        row.Sku = item.Sku;
        row.Name = item.Name;
        row.Unit = item.Unit;
        row.Quantity = item.Quantity;

        db.SaveChanges();
    }

    // Видалення товару
    public bool Remove(string id)
    {
        var row = db.Products
            .SingleOrDefault(x => x.Id == id);

        if (row is null)
            return false;

        db.Products.Remove(row);
        db.SaveChanges();

        return true;
    }
}
