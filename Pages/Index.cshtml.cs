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

    public IReadOnlyList<LocaleOption> Locales { get; private set; } = [];
    public string SelectedLocale { get; private set; } = "";
    public string Seed { get; private set; } = "";
    public double LikesAverage { get; private set; } = 3;
    public double ReviewsAverage { get; private set; } = 2;
    public MoviesPageResponseDto? InitialPage { get; private set; }
    public string? SetupMessage { get; private set; }
    public UiText Ui { get; private set; } = UiCatalog.Get("en-US");

    public async Task OnGetAsync(
        string? locale,
        string? seed,
        double likesAverage = 3,
        double reviewsAverage = 2,
        CancellationToken cancellationToken = default)
    {
        var enabledLocales = await dbContext.Locales
            .AsNoTracking()
            .Where(item => item.IsEnabled)
            .OrderBy(item => item.Code)
            .Select(item => item.Code)
            .ToListAsync(cancellationToken);

        Locales = enabledLocales
            .Select(code => new LocaleOption(code, UiCatalog.DisplayName(code)))
            .ToArray();

        Seed = string.IsNullOrWhiteSpace(seed)
            ? SeedDerivation.ParseSeed(null).ToString()
            : seed.Trim();
        LikesAverage = IsAverageValid(likesAverage) ? likesAverage : 3;
        ReviewsAverage = IsAverageValid(reviewsAverage) ? reviewsAverage : 2;

        if (Locales.Count == 0)
        {
            Ui = UiCatalog.Get(locale);
            ApplyUi();
            SetupMessage = Ui.NoLocales;
            return;
        }

        SelectedLocale = Locales.Any(item => string.Equals(item.Code, locale, StringComparison.OrdinalIgnoreCase))
            ? Locales.First(item => string.Equals(item.Code, locale, StringComparison.OrdinalIgnoreCase)).Code
            : Locales.FirstOrDefault(item => string.Equals(item.Code, "en-US", StringComparison.OrdinalIgnoreCase))?.Code
              ?? Locales[0].Code;

        Ui = UiCatalog.Get(SelectedLocale);
        ApplyUi();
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
        var ui = UiCatalog.Get(locale);

        if (pageNumber < 1)
        {
            return BadRequest(new { message = ui.InvalidPage });
        }

        if (!IsAverageValid(likesAverage) || !IsAverageValid(reviewsAverage))
        {
            return BadRequest(new { message = ui.InvalidAverages });
        }

        if (string.IsNullOrWhiteSpace(seed))
        {
            return BadRequest(new { message = ui.MissingSeed });
        }

        var enabledLocales = await dbContext.Locales
            .AsNoTracking()
            .Where(item => item.IsEnabled)
            .Select(item => item.Code)
            .ToListAsync(cancellationToken);

        var selectedLocale = enabledLocales
            .FirstOrDefault(code => string.Equals(code, locale, StringComparison.OrdinalIgnoreCase));

        if (selectedLocale is null)
        {
            return BadRequest(new { message = ui.InvalidLocale });
        }

        return new JsonResult(GeneratePage(pageNumber, selectedLocale, seed.Trim(), likesAverage, reviewsAverage));
    }

    private void ApplyUi()
    {
        ViewData["Title"] = Ui.PageTitle;
        ViewData["HtmlLang"] = Ui.HtmlLang;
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

public sealed record LocaleOption(string Code, string Name);
