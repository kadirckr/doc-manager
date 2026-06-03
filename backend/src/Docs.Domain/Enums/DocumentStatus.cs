namespace Docs.Domain.Enums;

/// <summary>
/// Document status — set at upload time. Not editable afterwards in the MVP.
/// </summary>
public enum DocumentStatus
{
    InProgress = 1,
    Completed = 2,
    Other = 3,
}
