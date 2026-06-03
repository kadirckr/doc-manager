using Docs.Application.Documents;
using Docs.Application.Repositories;
using Docs.Domain.Entities;
using Docs.Domain.Enums;
using ErrorOr;
using Microsoft.EntityFrameworkCore;

namespace Docs.Infrastructure.Persistence;

/// <summary>PostgreSQL/EF Core implementation of <see cref="IDocumentRepository"/>.</summary>
internal sealed class DocumentRepository(AppDbContext db) : IDocumentRepository
{
    // "simple" = tokenize + lowercase, no language stemming.
    private const string FtsConfig = "simple";

    /// <inheritdoc />
    public async Task<ErrorOr<bool>> ExistsByFileNameAsync(int userId, string fileName, CancellationToken ct = default)
    {
        try
        {
            return await db.Documents.AsNoTracking().AnyAsync(d => d.UserId == userId && d.FileName == fileName, ct);
        }
        catch (Exception ex)
        {
            return Error.Failure("Documents.ExistsCheckFailed", $"Failed to check file name: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<ErrorOr<Success>> AddAsync(Document document, DocumentMeta meta, CancellationToken ct = default)
    {
        try
        {
            db.Documents.Add(document);
            db.DocumentMetas.Add(meta);
            await db.SaveChangesAsync(ct);

            return Result.Success;
        }
        catch (Exception ex)
        {
            return Error.Failure("Documents.AddFailed", $"Failed to save the document: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<ErrorOr<(IReadOnlyList<DocumentListItem> Items, int TotalCount)>> SearchAsync(
        int userId,
        string? query,
        DocumentType? type,
        DocumentStatus? status,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        try
        {
            // LEFT JOIN so documents without a meta row are still returned with null type/status.
            var joined =
                from d in db.Documents.AsNoTracking()
                where d.UserId == userId
                join m in db.DocumentMetas on d.Id equals m.DocumentId into metaGroup
                from m in metaGroup.DefaultIfEmpty()
                select new { Document = d, Meta = m };

            // Replace order MUST match the GIN index expression exactly to stay index-backed.
            string? tsQuery = BuildPrefixTsQuery(query);

            if (tsQuery is not null)
                joined = joined.Where(x =>
                    EF.Functions.ToTsVector(FtsConfig, x.Document.FileName.Replace(".", " ").Replace("_", " ").Replace("-", " "))
                        .Matches(EF.Functions.ToTsQuery(FtsConfig, tsQuery)));

            if (type is not null)
                joined = joined.Where(x => x.Meta != null && x.Meta.Type == type);

            if (status is not null)
                joined = joined.Where(x => x.Meta != null && x.Meta.Status == status);

            int total = await joined.CountAsync(ct);

            var ordered = tsQuery is null
                ? joined.OrderByDescending(x => x.Document.UploadedAt)
                : joined.OrderByDescending(x =>
                    EF.Functions.ToTsVector(FtsConfig, x.Document.FileName.Replace(".", " ").Replace("_", " ").Replace("-", " "))
                        .Rank(EF.Functions.ToTsQuery(FtsConfig, tsQuery)));

            List<DocumentListItem> items = await ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new DocumentListItem(
                    x.Document.Id,
                    x.Document.FileName,
                    x.Document.UploadedAt,
                    x.Meta != null ? x.Meta.Type : (DocumentType?)null,
                    x.Meta != null ? x.Meta.Status : (DocumentStatus?)null))
                .ToListAsync(ct);

            return (items, total);
        }
        catch (Exception ex)
        {
            return Error.Failure("Documents.SearchFailed", $"Failed to search documents: {ex.Message}");
        }
    }

    /// <summary>Converts free text to a prefix OR-tsquery (e.g. "müş söz" → "müş:* | söz:*"). Returns null when empty.</summary>
    private static string? BuildPrefixTsQuery(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return null;
        }

        IEnumerable<string> terms = query
            .Split([' ', '\t', '.', '_', '-'], StringSplitOptions.RemoveEmptyEntries)
            .Select(term => new string(term.Where(char.IsLetterOrDigit).ToArray()))
            .Where(term => term.Length > 0)
            .Select(term => term + ":*");

        string result = string.Join(" | ", terms);
        return result.Length == 0 ? null : result;
    }
}
