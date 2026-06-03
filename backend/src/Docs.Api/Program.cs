using Docs.Api.Endpoints.V1;
using Docs.Application;
using Docs.Domain.Entities;
using Docs.Infrastructure;
using Docs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddOpenApi();
}

WebApplication app = builder.Build();

// Retries allow the API to start before PostgreSQL is ready in Docker.
await MigrateDatabaseAsync(app);
await SeedDatabaseAsync(app);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // interactive API UI at /scalar/v1
}

app.MapDocumentEndpoints();
app.MapEnumEndpoints();

await app.RunAsync();

static async Task MigrateDatabaseAsync(WebApplication app)
{
    const int maxAttempts = 10;

    using IServiceScope scope = app.Services.CreateScope();
    AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    for (int attempt = 1; ; attempt++)
    {
        try
        {
            await db.Database.MigrateAsync();
            return;
        }
        catch when (attempt < maxAttempts)
        {
            await Task.Delay(TimeSpan.FromSeconds(2));
        }
    }
}

static async Task SeedDatabaseAsync(WebApplication app)
{
    using IServiceScope scope = app.Services.CreateScope();
    AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (await db.Documents.AnyAsync())
        return;

    Document[] documents =
    [
        new() { Id = new Guid("11111111-1111-1111-1111-111111111111"), FileName = "Müşteri X Sözleşmesi 2026.pdf", StorageKey = string.Empty, UserId = 1, UploadedAt = new DateTime(2026, 3,  1, 10, 0, 0, DateTimeKind.Utc) },
        new() { Id = new Guid("22222222-2222-2222-2222-222222222222"), FileName = "Müşteri X Sözleşmesi 2025.pdf", StorageKey = string.Empty, UserId = 1, UploadedAt = new DateTime(2026, 2, 15,  9, 0, 0, DateTimeKind.Utc) },
        new() { Id = new Guid("33333333-3333-3333-3333-333333333333"), FileName = "Acme Sözleşme.pdf",             StorageKey = string.Empty, UserId = 1, UploadedAt = new DateTime(2026, 4, 10, 14, 0, 0, DateTimeKind.Utc) },
        new() { Id = new Guid("44444444-4444-4444-4444-444444444444"), FileName = "Mart Faturası.pdf",             StorageKey = string.Empty, UserId = 1, UploadedAt = new DateTime(2026, 3, 31, 16, 0, 0, DateTimeKind.Utc) },
        new() { Id = new Guid("55555555-5555-5555-5555-555555555555"), FileName = "eski_dokuman.pdf",              StorageKey = string.Empty, UserId = 2, UploadedAt = new DateTime(2025, 1,  1,  0, 0, 0, DateTimeKind.Utc) },
    ];

    db.Documents.AddRange(documents);
    await db.SaveChangesAsync();
}
