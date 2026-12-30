namespace task6.Data.Entities;

public sealed class Locale
{
    public required string Code { get; set; }
    public required string FakerLocale { get; set; }
    public bool IsEnabled { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<LocaleDictionary> Dictionaries { get; set; } = new List<LocaleDictionary>();
    public ICollection<RenderedTrailerExport> RenderedTrailerExports { get; set; } = new List<RenderedTrailerExport>();
}
