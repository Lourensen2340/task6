namespace task6.Data.Entities;

public sealed class TrailerClip
{
    public required string ClipId { get; set; }
    public required string StoragePath { get; set; }
    public decimal DurationSec { get; set; }
    public int DefaultPreset { get; set; }
    public string[] Tags { get; set; } = [];
    public bool IsActive { get; set; } = true;
}
