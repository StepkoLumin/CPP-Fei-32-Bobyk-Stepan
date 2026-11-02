using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IEnumerable<Product> Products() => new List<Product>
    {
        // шт (9)
        Product.Create("p0000001", "SKU-001", "Болт M8",          "шт", 120),
        Product.Create("p0000002", "SKU-002", "Гайка M8",         "шт",  95),
        Product.Create("p0000003", "SKU-003", "Шайба 8",          "шт",  60),
        Product.Create("p0000004", "SKU-004", "Шуруп 4x40",       "шт",  45),
        Product.Create("p0000005", "SKU-005", "Дюбель 6x40",      "шт",  30),
        Product.Create("p0000006", "SKU-006", "Петля дверна",     "шт",  12),
        Product.Create("p0000007", "SKU-007", "Замок врізний",    "шт",   7),
        Product.Create("p0000008", "SKU-008", "Ручка дверна",     "шт",   4),
        Product.Create("p0000009", "SKU-009", "Скоба",            "шт",  25),
        // м (4)
        Product.Create("p0000010", "SKU-010", "Кабель ВВГ 3x2.5", "м",  120),
        Product.Create("p0000011", "SKU-011", "Труба ПП 20",      "м",   80),
        Product.Create("p0000012", "SKU-012", "Шланг 1/2",        "м",   40),
        Product.Create("p0000013", "SKU-013", "Дріт 1.5",         "м",    9),
        // кг (2)
        Product.Create("p0000014", "SKU-014", "Цемент М500",      "кг", 300),
        Product.Create("p0000015", "SKU-015", "Гіпс",             "кг", 150),
        // л (2)
        Product.Create("p0000016", "SKU-016", "Фарба біла",       "л",   35),
        Product.Create("p0000017", "SKU-017", "Грунтовка",        "л",   50),
    };
}