using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Core.Domain;
using Core.Dto;

namespace Core.Storage;

public static class CatalogJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,                       // читаємо і camelCase, і PascalCase
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,    // кирилиця без \uXXXX
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    // Атомарний запис: спершу .tmp, потім переміщення поверх основного файлу.
    public static void Save(IEnumerable<Product> items, string path)
    {
        var full = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);

        var dtos = items.Select(p => p.ToDto()).ToList();
        var tmp = full + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(dtos, Options));
        File.Move(tmp, full, overwrite: true);
    }

    public static List<Product> Load(string path)
    {
        if (!File.Exists(path)) return [];
        try
        {
            var dtos = JsonSerializer.Deserialize<List<ProductDto>>(File.ReadAllText(path), Options) ?? [];
            return dtos.Select(Product.FromDto).ToList();   // FromDto повторно перевіряє інваріанти
        }
        catch (JsonException ex)
        {
            throw new StorageException($"Файл даних пошкоджений: {path}. {ex.Message}", ex);
        }
    }
}