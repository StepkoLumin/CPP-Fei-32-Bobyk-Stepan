using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using Api.Endpoints;
using Api.Infrastructure;
using Core;
using Core.Abstractions;
using Core.Storage;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Кирилиця у відповідях без \uXXXX; null-поля (Note) не серіалізуються.
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
    o.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();                      // формат помилок RFC 9457
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

// Singleton: одне сховище на весь застосунок. Обгортка робить його потокобезпечним.
builder.Services.AddSingleton<ICatalogStore>(_ =>
    new SynchronizedCatalogStore(new InMemoryCatalogStore(SampleData.Products())));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                  // /openapi/v1.json
    app.MapScalarApiReference();       // /scalar/v1

    // Лише для демонстрації: показує, що клієнт не бачить деталей винятку. Після показу можна видалити.
    app.MapGet("/boom", () => { throw new InvalidOperationException("secret internal detail"); });
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapProducts();

app.Run();