using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using task6.Data;
using task6.Generation;
using task6.Mondels;

namespace task6.Pages;

public sealed class IndexModel(TrailerDbContext dbContext, MovieGenerator movieGenerator) : PageModel
{
    private const int PageSize = 12;

    public IReadOnlyList<string> Locales { get; private set; } = [];
    public string SelectedLocale { get; private set; } = "";
    public string Seed { get; private set; } = "";
    public double LikesAverage { get; private set; } = 3;
    public double ReviewsAverage { get; private set; } = 2;
    public MoviesPageResponseDto? InitialPage { get; private set; }
    public string? SetupMessage { get; private set; }

    public async Task OnGetAsync(
        string? locale,
        string? seed,
        double likesAverage = 3,
        double reviewsAverage = 2,
        CancellationToken cancellationToken = default)
    {
        Locales = await dbContext.Locales
            .AsNoTracking()
            .Where(item => item.IsEnabled)
            .OrderBy(item => item.Code)
            .Select(item => item.Code)
            .ToListAsync(cancellationToken);

        Seed = string.IsNullOrWhiteSpace(seed)
            ? SeedDerivation.ParseSeed(null).ToString()
            : seed.Trim();
        LikesAverage = IsAverageValid(likesAverage) ? likesAverage : 3;
        ReviewsAverage = IsAverageValid(reviewsAverage) ? reviewsAverage : 2;

        if (Locales.Count == 0)
        {
            SetupMessage = "В базе данных нет включённых локалей. Добавьте локаль и словари генерации в таблицы locales и locale_dictionaries.";
            return;
        }

        SelectedLocale = Locales.Contains(locale, StringComparer.OrdinalIgnoreCase)
            ? Locales.First(item => string.Equals(item, locale, StringComparison.OrdinalIgnoreCase))
            : Locales[0];

        InitialPage = GeneratePage(1, SelectedLocale, Seed, LikesAverage, ReviewsAverage);
    }

    public async Task<IActionResult> OnGetMoviesAsync(
        int pageNumber = 1,
        string? locale = null,
        string? seed = null,
        double likesAverage = 3,
        double reviewsAverage = 2,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1)
        {
            return BadRequest(new { message = "Номер страницы должен быть больше нуля." });
        }

        if (!IsAverageValid(likesAverage) || !IsAverageValid(reviewsAverage))
        {
            return BadRequest(new { message = "Среднее количество лайков и отзывов должно быть в диапазоне от 0 до 10." });
        }

        if (string.IsNullOrWhiteSpace(seed))
        {
            return BadRequest(new { message = "Укажите seed или запросите случайный." });
        }

        var selectedLocale = await dbContext.Locales
            .AsNoTracking()
            .Where(item => item.IsEnabled && item.Code == locale)
            .Select(item => item.Code)
            .SingleOrDefaultAsync(cancellationToken);

        if (selectedLocale is null)
        {
            return BadRequest(new { message = "Выбранная локаль отсутствует или отключена в базе данных." });
        }

        return new JsonResult(GeneratePage(pageNumber, selectedLocale, seed.Trim(), likesAverage, reviewsAverage));
    }

    private MoviesPageResponseDto GeneratePage(
        int page,
        string locale,
        string seedText,
        double likesAverage,
        double reviewsAverage)
    {
        var seed = SeedDerivation.ParseSeed(seedText);
        var firstIndex = checked((page - 1) * PageSize + 1);
        var movies = Enumerable.Range(firstIndex, PageSize)
            .Select(index => movieGenerator.Generate(seed, locale, page, index, likesAverage, reviewsAverage))
            .ToArray();

        return new MoviesPageResponseDto(page, PageSize, seedText, locale, likesAverage, reviewsAverage, movies);
    }

    private static bool IsAverageValid(double value) =>
        double.IsFinite(value) && value is >= 0 and <= 10;
}
