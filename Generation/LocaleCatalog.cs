using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using task6.Data;

namespace task6.Generation;

public sealed class LocaleCatalog(TrailerDbContext dbContext)
{
    public LocaleDataset GetOrDefault(string localeCode)
    {
        var locale = dbContext.Locales
            .AsNoTracking()
            .SingleOrDefault(item => item.Code == localeCode && item.IsEnabled);

        if (locale is null)
        {
            throw new InvalidOperationException($"Enabled locale '{localeCode}' was not found in the database.");
        }

        var items = dbContext.LocaleDictionaries
            .AsNoTracking()
            .Where(item => item.LocaleCode == locale.Code)
            .ToDictionary(item => item.Category, item => ReadItems(item.Items));

        return new LocaleDataset(
            locale.FakerLocale,
            GetRequired(items, "genres", locale.Code),
            GetRequired(items, "title_adjectives", locale.Code),
            GetRequired(items, "title_nouns", locale.Code),
            GetRequired(items, "title_suffixes", locale.Code),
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
}

public sealed record LocaleDataset(
    string FakerLocale,
    string[] Genres,
    string[] TitleAdjectives,
    string[] TitleNouns,
    string[] TitleSuffixes,
    string[] ReviewTemplates,
    string[] PromoLines);
