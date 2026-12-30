using System.Text.Json;

namespace task6.Data.Entities;

public sealed class LocaleDictionary
{
    public long Id { get; set; }
    public required string LocaleCode { get; set; }
    public required string Category { get; set; }
    public JsonDocument Items { get; set; } = null!;
    public DateTimeOffset UpdatedAt { get; set; }

    public Locale Locale { get; set; } = null!;
}
