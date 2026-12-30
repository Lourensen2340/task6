namespace task6.Mondels
{
    public sealed record TrailerClipDto(
    string ClipId,
    double StartSec,
    double DurationSec,
    double ZoomStart,
    double ZoomEnd,
    double PlaybackRate,
    int ColorPreset,
    int Transition,
    string? SourceUrl = null);
}
