namespace task6.Data.Entities;

public sealed class RenderedTrailerExport
{
    public required string RecipeHash { get; set; }
    public required string LocaleCode { get; set; }
    public required string SeedText { get; set; }
    public int PageNumber { get; set; }
    public int SequenceIndex { get; set; }
    public required string MovieTitle { get; set; }
    public required string FilePath { get; set; }
    public long FileSizeBytes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset LastUsedAt { get; set; }

    public Locale Locale { get; set; } = null!;
}
