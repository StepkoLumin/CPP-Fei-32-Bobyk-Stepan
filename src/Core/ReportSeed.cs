using Core.Services;

namespace Core;

public static class ReportSeed
{
    // Додає тестові товари, лише якщо їх ще немає в сховищі.
    public static void EnsureSeeded(CatalogService service)
    {
        var existing = service.All().Select(p => p.Sku).ToHashSet();

        foreach (var (sku, name, unit, qty) in Items)
        {
            if (!existing.Contains(sku))
                service.Add(sku, name, unit, qty);
        }
    }

    private static readonly (string Sku, string Name, string Unit, int Qty)[] Items =
    {
        // шт (9)
        ("SKU-001", "Болт M8",          "шт", 120),
        ("SKU-002", "Гайка M8",         "шт",  95),
        ("SKU-003", "Шайба 8",          "шт",  60),
        ("SKU-004", "Шуруп 4x40",       "шт",  45),
        ("SKU-005", "Дюбель 6x40",      "шт",  30),
        ("SKU-006", "Петля дверна",     "шт",  12),
        ("SKU-007", "Замок врізний",    "шт",   7),   // дефіцит
        ("SKU-008", "Ручка дверна",     "шт",   4),   // дефіцит
        ("SKU-009", "Скоба",            "шт",  25),
        // м (4)
        ("SKU-010", "Кабель ВВГ 3x2.5", "м",  120),
        ("SKU-011", "Труба ПП 20",      "м",   80),
        ("SKU-012", "Шланг 1/2",        "м",   40),
        ("SKU-013", "Дріт 1.5",         "м",    9),   // дефіцит
        // кг (2)
        ("SKU-014", "Цемент М500",      "кг", 300),
        ("SKU-015", "Гіпс",             "кг", 150),
        // л (2)
        ("SKU-016", "Фарба біла",       "л",   35),
        ("SKU-017", "Грунтовка",        "л",   50),
    };
}