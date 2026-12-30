using task6.Generation;

public sealed class MovieGenerator(LocaleCatalog catalog)
{
    
        var dataset = catalog.GetOrDefault(locale);

        // 1. Ядро фильма (не зависит от likesAvg и reviewsAvg)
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

        var title = $"{dataset.TitleAdjectives[coreRng.NextInt(0, dataset.TitleAdjectives.Length)]} " +
                    $"{dataset.TitleNouns[coreRng.NextInt(0, dataset.TitleNouns.Length)]}" +
                    (coreRng.NextDouble() < 0.35
                        ? $" {dataset.TitleSuffixes[coreRng.NextInt(0, dataset.TitleSuffixes.Length)]}"
                        : string.Empty);

        var trailer = BuildTrailerRecipe(seed, locale, page, index, title, genre, actors.First(), dataset);

        // 2. Лайки (изолированный поток)
        var likesRng = new SplitMix64(SeedDerivation.Derive(seed, locale, page, index, "likes"));
        var likesCount = ProbabilisticCounter.SampleAverage(likesAvg, likesRng);

        // 3. Отзывы (изолированный поток)
        var reviewsCountRng = new SplitMix64(SeedDerivation.Derive(seed, locale, page, index, "reviews-count"));
        var reviewsCount = ProbabilisticCounter.SampleAverage(reviewsAvg, reviewsCountRng);

        var reviews = new ReviewDto[reviewsCount];
        for (var r = 0; r < reviewsCount; r++)
        {
            var revRng = new SplitMix64(SeedDerivation.Derive(seed, locale, page, index, $"review:{r}"));
            var revFaker = new Faker(dataset.FakerLocale)
            {
                Random = new Randomizer(revRng.NextInt(1, int.MaxValue))
            };
            var template = dataset.ReviewTemplates[revRng.NextInt(0, dataset.ReviewTemplates.Length)];
            var text = template
                .Replace("{actor}", actors[revRng.NextInt(0, actors.Length)])
                .Replace("{genre}", genre.ToLowerInvariant());

            reviews[r] = new ReviewDto(revFaker.Name.FullName(), text, revRng.NextInt(1, 6));
        }

        return new MovieDto(index, title, actors, year, genre, likesCount, reviews, trailer);
    }

    private static TrailerRecipeDto BuildTrailerRecipe(
        ulong seed, string locale, int page, int index,
        string title, string genre, string leadActor, LocaleDataset dataset)
    {
        var rng = new SplitMix64(SeedDerivation.Derive(seed, locale, page, index, "trailer"));
        var clipCount = rng.NextInt(2, 4);
        var clips = new TrailerClipDto[clipCount];

        for (var i = 0; i < clipCount; i++)
        {
            clips[i] = new TrailerClipDto(
                ClipId: $"clip_{rng.NextInt(1, 501):D3}", // связка с пулом нарезок/футажей
                StartSec: Math.Round(rng.NextDouble() * 4.0, 2),
                DurationSec: Math.Round(1.8 + rng.NextDouble() * 1.4, 2),
                ZoomStart: Math.Round(1.0 + rng.NextDouble() * 0.15, 2),
                ZoomEnd: Math.Round(1.15 + rng.NextDouble() * 0.25, 2),
                PlaybackRate: Math.Round(0.85 + rng.NextDouble() * 0.35, 2),
                ColorPreset: rng.NextInt(0, 6),
                Transition: rng.NextInt(0, 4)
            );
        }

        var promo = dataset.PromoLines[rng.NextInt(0, dataset.PromoLines.Length)];
        return new TrailerRecipeDto(
            DurationSec: 7,
            Title: title,
            Subtitle: $"{promo} • {leadActor.ToUpperInvariant()}",
            FreezeFrameSeed: SeedDerivation.Derive(seed, locale, page, index, "freeze"),
            AudioTrackId: $"audio_{rng.NextInt(1, 21):D2}",
            TitleAnimation: rng.NextInt(0, 4),
            Clips: clips
        );
    }
}

public sealed record ReviewDto(string Author, string Text, int Rating);
public sealed record TrailerClipDto(
    string ClipId, double StartSec, double DurationSec,
    double ZoomStart, double ZoomEnd, double PlaybackRate,
    int ColorPreset, int Transition);
public sealed record TrailerRecipeDto(
    int DurationSec, string Title, string Subtitle,
    ulong FreezeFrameSeed, string AudioTrackId, int TitleAnimation,
    TrailerClipDto[] Clips);
public sealed record MovieDto(
    int SequenceIndex, string Title, string[] Actors, int Year,
    string Genre, int Likes, ReviewDto[] Reviews, TrailerRecipeDto Trailer);