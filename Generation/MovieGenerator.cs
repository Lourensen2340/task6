using Bogus;
using Microsoft.EntityFrameworkCore;
using task6.Data;
using task6.Mondels;

namespace task6.Generation;

public sealed class MovieGenerator(LocaleCatalog catalog, TrailerDbContext dbContext)
{
    private IReadOnlyList<MediaFile>? _trailerClips;
    private IReadOnlyList<MediaFile>? _audioTracks;

    public MovieDto Generate(
        ulong seed,
        string locale,
        int page,
        int index,
        double likesAvg,
        double reviewsAvg)
    {
        var dataset = catalog.GetOrDefault(locale);
        var coreRng = new SplitMix64(SeedDerivation.Derive(seed, locale, page, index, "core"));
        var faker = new Faker(dataset.FakerLocale)
        {
            Random = new Randomizer(coreRng.NextInt(1, int.MaxValue))
        };

        var genre = dataset.Genres[coreRng.NextInt(0, dataset.Genres.Length)];
        var year = coreRng.NextInt(1950, 2027);
        var actors = Enumerable.Range(0, coreRng.NextInt(2, 5))
            .Select(_ => faker.Name.FullName())
            .ToArray();

        var title = dataset.Titles.Length > 0
            ? dataset.Titles[coreRng.NextInt(0, dataset.Titles.Length)]
            : $"{dataset.TitleAdjectives[coreRng.NextInt(0, dataset.TitleAdjectives.Length)]} " +
              $"{dataset.TitleNouns[coreRng.NextInt(0, dataset.TitleNouns.Length)]}" +
              (coreRng.NextDouble() < 0.35
                  ? $" {dataset.TitleSuffixes[coreRng.NextInt(0, dataset.TitleSuffixes.Length)]}"
                  : string.Empty);

        var trailer = BuildTrailerRecipe(
            seed,
            locale,
            page,
            index,
            title,
            actors[0],
            dataset,
            GetTrailerClips(),
            GetAudioTracks());
        var likesRng = new SplitMix64(SeedDerivation.Derive(seed, locale, page, index, "likes"));
        var likesCount = ProbabilisticCounter.SampleAverage(likesAvg, likesRng);
        var reviewsCountRng = new SplitMix64(SeedDerivation.Derive(seed, locale, page, index, "reviews-count"));
        var reviewsCount = ProbabilisticCounter.SampleAverage(reviewsAvg, reviewsCountRng);
        var reviews = new ReviewDto[reviewsCount];

        for (var reviewIndex = 0; reviewIndex < reviewsCount; reviewIndex++)
        {
            var reviewRng = new SplitMix64(SeedDerivation.Derive(seed, locale, page, index, $"review:{reviewIndex}"));
            var reviewFaker = new Faker(dataset.FakerLocale)
            {
                Random = new Randomizer(reviewRng.NextInt(1, int.MaxValue))
            };
            var template = dataset.ReviewTemplates[reviewRng.NextInt(0, dataset.ReviewTemplates.Length)];
            var genreLabel = dataset.Code.StartsWith("en", StringComparison.OrdinalIgnoreCase)
                ? genre.ToLowerInvariant()
                : genre;
            var text = template
                .Replace("{actor}", actors[reviewRng.NextInt(0, actors.Length)])
                .Replace("{genre}", genreLabel);

            reviews[reviewIndex] = new ReviewDto(reviewFaker.Name.FullName(), text, reviewRng.NextInt(1, 6));
        }

        return new MovieDto(index, title, actors, year, genre, likesCount, reviews, trailer);
    }

    private static TrailerRecipeDto BuildTrailerRecipe(
        ulong seed,
        string locale,
        int page,
        int index,
        string title,
        string leadActor,
        LocaleDataset dataset,
        IReadOnlyList<MediaFile> availableClips,
        IReadOnlyList<MediaFile> availableAudioTracks)
    {
        var rng = new SplitMix64(SeedDerivation.Derive(seed, locale, page, index, "trailer"));
        var clips = new TrailerClipDto[rng.NextInt(2, 4)];

        for (var clipIndex = 0; clipIndex < clips.Length; clipIndex++)
        {
            var asset = availableClips.Count == 0
                ? null
                : availableClips[rng.NextInt(0, availableClips.Count)];
            var clipId = asset?.Id ?? $"clip_{rng.NextInt(1, 501):D3}";
            var shotDuration = Math.Round(1.8 + rng.NextDouble() * 1.4, 2);
            var maxStart = asset is null ? 4.0 : Math.Max(0, asset.DurationSec - shotDuration - 0.05);
            clips[clipIndex] = new TrailerClipDto(
                ClipId: clipId,
                StartSec: Math.Round(rng.NextDouble() * Math.Min(4.0, maxStart), 2),
                DurationSec: shotDuration,
                ZoomStart: Math.Round(1.0 + rng.NextDouble() * 0.15, 2),
                ZoomEnd: Math.Round(1.15 + rng.NextDouble() * 0.25, 2),
                PlaybackRate: Math.Round(0.85 + rng.NextDouble() * 0.35, 2),
                ColorPreset: rng.NextInt(0, 6),
                Transition: rng.NextInt(0, 4),
                SourceUrl: asset?.Url);
        }

        var promo = dataset.PromoLines[rng.NextInt(0, dataset.PromoLines.Length)];
        var audioTrack = availableAudioTracks.Count == 0
            ? null
            : availableAudioTracks[rng.NextInt(0, availableAudioTracks.Count)];
        return new TrailerRecipeDto(
            DurationSec: 7,
            Title: title,
            Subtitle: $"{promo} • {leadActor.ToUpperInvariant()}",
            FreezeFrameSeed: SeedDerivation.Derive(seed, locale, page, index, "freeze").ToString(),
            AudioTrackId: audioTrack?.Id ?? $"audio_{rng.NextInt(1, 21):D2}",
            TitleAnimation: rng.NextInt(0, 4),
            Clips: clips,
            AudioSourceUrl: audioTrack?.Url);
    }

    private IReadOnlyList<MediaFile> GetTrailerClips() => _trailerClips ??= dbContext.TrailerClips
        .AsNoTracking()
        .Where(item => item.IsActive)
        .OrderBy(item => item.ClipId)
        .Select(item => new { item.ClipId, item.StoragePath, item.DurationSec })
        .ToList()
        .Select(item => TryCreateMediaFile(item.ClipId, item.StoragePath, (double)item.DurationSec))
        .Where(item => item is not null)
        .Select(item => item!)
        .ToArray();

    private IReadOnlyList<MediaFile> GetAudioTracks() => _audioTracks ??= dbContext.AudioTracks
        .AsNoTracking()
        .Where(item => item.IsActive)
        .OrderBy(item => item.TrackId)
        .Select(item => new { item.TrackId, item.StoragePath, item.DurationSec })
        .ToList()
        .Select(item => TryCreateMediaFile(item.TrackId, item.StoragePath, (double)item.DurationSec))
        .Where(item => item is not null)
        .Select(item => item!)
        .ToArray();

    private static MediaFile? TryCreateMediaFile(string id, string storagePath, double durationSec)
    {
        if (Uri.TryCreate(storagePath, UriKind.Absolute, out var uri))
        {
            return uri.Scheme is "http" or "https" ? new MediaFile(id, uri.ToString(), durationSec) : null;
        }

        var path = storagePath.Trim().Replace('\\', '/');
        if (path.Contains(':', StringComparison.Ordinal)
            || path.Split('/').Any(segment => segment is ".." or "."))
        {
            return null;
        }

        if (path.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase))
        {
            path = path["wwwroot/".Length..];
        }
        else if (path.StartsWith("./", StringComparison.Ordinal))
        {
            path = path[2..];
        }

        path = path.TrimStart('/');
        return string.IsNullOrWhiteSpace(path) ? null : new MediaFile(id, $"/{path}", durationSec);
    }

    private sealed record MediaFile(string Id, string Url, double DurationSec);
}
