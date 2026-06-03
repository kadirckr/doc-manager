using Docs.Application.Repositories;
using Docs.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Docs.Infrastructure;

/// <summary>
/// DI registrations for the Infrastructure layer: the EF Core context (PostgreSQL) and repositories.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DocsDb")
            ?? "Host=localhost;Port=5432;Database=docs;Username=postgres;Password=postgres";

        services.AddDbContext<AppDbContext>(options =>
            options
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IDocumentRepository, DocumentRepository>();

        return services;
    }
}
