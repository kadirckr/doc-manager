namespace Docs.Application.UseCases.CheckDocumentExists;

/// <summary>Whether a document with the queried file name already exists.</summary>
public sealed record CheckDocumentExistsResult(bool Exists);
