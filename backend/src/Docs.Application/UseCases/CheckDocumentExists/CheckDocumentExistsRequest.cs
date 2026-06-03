namespace Docs.Application.UseCases.CheckDocumentExists;

/// <summary>Checks whether a document with the given file name already exists.</summary>
public sealed record CheckDocumentExistsRequest(string FileName);
