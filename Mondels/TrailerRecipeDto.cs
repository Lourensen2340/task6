namespace task6.Mondels
{
    public sealed record TrailerRecipeDto(
     int DurationSec,
     string Title,
     string Subtitle,
     string FreezeFrameSeed,
     string AudioTrackId,
     int TitleAnimation,
     TrailerClipDto[] Clips,
     string? AudioSourceUrl = null);
}
