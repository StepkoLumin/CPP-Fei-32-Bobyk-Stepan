using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using Api.Endpoints;
using Api.Infrastructure;
using Core.Abstractions;
using Scalar.AspNetCore;
using Infrastructure;
using Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Налаштування JSON
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.Encoder =
        JavaScriptEncoder.UnsafeRelaxedJsonEscaping;

    o.SerializerOptions.DefaultIgnoreCondition =
        JsonIgnoreCondition.WhenWritingNull;
});

// OpenAPI та обробка помилок
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

// Лабораторна №11: підключення SQLite
var raw = builder.Configuration.GetConnectionString("AppDb")
    ?? "Data Source=data/app.db";

var csb = new SqliteConnectionStringBuilder(raw);

// Формування абсолютного шляху до бази даних
if (!Path.IsPathRooted(csb.DataSource))
{
    csb.DataSource = Path.GetFullPath(
        Path.Combine(
            builder.Environment.ContentRootPath,
            csb.DataSource
        )
    );
}

// Створення каталогу для бази даних
Directory.CreateDirectory(
    Path.GetDirectoryName(csb.DataSource)!
);

// Реєстрація Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(csb.ConnectionString));

// Реєстрація нового сховища SQLite
builder.Services.AddScoped<ICatalogStore, EfCatalogStore>();

var app = builder.Build();

// Автоматичне застосування міграцій у Development
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    db.Database.Migrate();
}

// Обробка помилок
app.UseExceptionHandler();
app.UseStatusCodePages();

// Обробка порушення унікальності артикулу
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (DbUpdateException ex)
        when (ex.InnerException is SqliteException sqlite
              && sqlite.SqliteExtendedErrorCode == 2067)
    {
        await Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Конфлікт даних",
            detail: "Товар з таким артикулом вже існує."
        ).ExecuteAsync(context);
    }
});

// OpenAPI та Scalar
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    app.MapGet("/boom", () =>
    {
        throw new InvalidOperationException(
            "secret internal detail"
        );
    });
}

// Перевірка працездатності API
app.MapGet("/health", () =>
    Results.Ok(new { status = "ok" }));

// Маршрути товарів
app.MapProducts();

app.Run();
