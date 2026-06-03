using Docs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Docs.Infrastructure.Persistence;

/// <summary>EF Core context for the documents and document_meta tables.</summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Document> Documents => Set<Document>();

    public DbSet<DocumentMeta> DocumentMetas => Set<DocumentMeta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>(entity =>
        {
            entity.ToTable("documents");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.FileName).IsRequired();
            entity.Property(d => d.StorageKey).IsRequired();
            entity.Property(d => d.UserId).IsRequired();
            entity.Property(d => d.UploadedAt).IsRequired();
        });

        modelBuilder.Entity<DocumentMeta>(entity =>
        {
            // 1:1 with Document; the FK (DocumentId) is also the primary key.
            entity.ToTable("document_meta");
            entity.HasKey(m => m.DocumentId);
            entity.Property(m => m.Type).IsRequired();
            entity.Property(m => m.Status).IsRequired();
        });
    }
}
