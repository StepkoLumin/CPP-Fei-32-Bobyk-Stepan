using Core.Domain;

namespace Core.Abstractions;

// Інтерфейс визначає контракт (правила): які операції зобов'язана виконувати будь-яка схованка.
// Завдяки цьому сервіс працює з абстракцією, а не з конкретним класом (DIP).
public interface ICatalogStore
{
    // Повертає незмінюваний список усіх товарів (захищає колекцію від модифікацій ззовні)
    IReadOnlyList<Product> List();

    // Шукає товар за id; повертає null, якщо не знайдено
    Product? GetById(string id);

    // Додає новий товар (має перевіряти унікальність id)
    void Add(Product item);

    // Оновлює існуючий товар
    void Update(Product item);

    // Видаляє товар за id, повертає true у разі успіху
    bool Remove(string id);
    
    // Предикатний пошук (додаткове завдання): фільтрує товари за переданою умовою
    IReadOnlyList<Product> Find(Func<Product, bool> predicate);
}