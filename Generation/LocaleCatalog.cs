using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using task6.Data;

namespace task6.Generation;

public sealed class LocaleCatalog(TrailerDbContext dbContext)
{
    public LocaleDataset GetOrDefault(string localeCode)
    {
        var normalizedCode = localeCode.Trim();
        var locale = dbContext.Locales
            .AsNoTracking()
            .Where(item => item.IsEnabled)
            .ToList()
            .SingleOrDefault(item => string.Equals(item.Code, normalizedCode, StringComparison.OrdinalIgnoreCase));

        if (locale is null)
        {
            throw new InvalidOperationException($"Enabled locale '{localeCode}' was not found in the database.");
        }

        var items = dbContext.LocaleDictionaries
            .AsNoTracking()
            .Where(item => item.LocaleCode == locale.Code)
            .ToDictionary(item => item.Category, item => ReadItems(item.Items));

        var titles = GetOptional(items, "titles");
        var adjectives = titles.Length > 0 ? GetOptional(items, "title_adjectives") : GetRequired(items, "title_adjectives", locale.Code);
        var nouns = titles.Length > 0 ? GetOptional(items, "title_nouns") : GetRequired(items, "title_nouns", locale.Code);
        var suffixes = titles.Length > 0 ? GetOptional(items, "title_suffixes") : GetRequired(items, "title_suffixes", locale.Code);

        return new LocaleDataset(
            locale.Code,
            locale.FakerLocale,
            GetRequired(items, "genres", locale.Code),
            titles,
            adjectives,
            nouns,
            suffixes,
            GetRequired(items, "review_templates", locale.Code),
            GetRequired(items, "promo_lines", locale.Code));
    }

    private static string[] ReadItems(JsonDocument document)
    {
        return document.RootElement.ValueKind switch
        {
            JsonValueKind.Array => document.RootElement.EnumerateArray()
                .Select(item => item.GetString() ?? throw new InvalidOperationException("Dictionary items must be strings."))
                .ToArray(),
            JsonValueKind.Object when document.RootElement.TryGetProperty("items", out var array)
                && array.ValueKind == JsonValueKind.Array => array.EnumerateArray()
                    .Select(item => item.GetString() ?? throw new InvalidOperationException("Dictionary items must be strings."))
                    .ToArray(),
            _ => throw new InvalidOperationException("Dictionary JSON must be an array of strings or an object with a string-array 'items' property.")
        };
    }

    private static string[] GetRequired(IReadOnlyDictionary<string, string[]> items, string category, string localeCode)
    {
        if (!items.TryGetValue(category, out var values) || values.Length == 0)
        {
            throw new InvalidOperationException($"Locale '{localeCode}' is missing the '{category}' dictionary or it is empty.");
        }

        return values;
    }

    private static string[] GetOptional(IReadOnlyDictionary<string, string[]> items, string category) =>
        items.TryGetValue(category, out var values) ? values : [];
}

public sealed record LocaleDataset(
    string Code,
    string FakerLocale,
    string[] Genres,
    string[] Titles,
    string[] TitleAdjectives,
    string[] TitleNouns,
    string[] TitleSuffixes,
    string[] ReviewTemplates,
    string[] PromoLines);
