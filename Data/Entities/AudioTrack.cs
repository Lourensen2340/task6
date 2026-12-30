namespace task6.Data.Entities;

public sealed class AudioTrack
{
    public required string TrackId { get; set; }
    public required string StoragePath { get; set; }
    public decimal DurationSec { get; set; }
    public required string Kind { get; set; }
    public bool IsActive { get; set; } = true;
}
