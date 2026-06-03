namespace Docs.Application.UseCases.GetEnums;

/// <summary>A single dropdown option: the stored integer value and its display label.</summary>
public sealed record EnumOption(int Value, string Label);

/// <summary>
/// The option lists for the document type and status dropdowns.
/// Values are the integers stored in the database; labels are the Turkish display text.
/// </summary>
public sealed record GetEnumsResult(
    IReadOnlyList<EnumOption> Types,
    IReadOnlyList<EnumOption> Statuses);
