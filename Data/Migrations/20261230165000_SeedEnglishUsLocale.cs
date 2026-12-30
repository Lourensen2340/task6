using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using task6.Data;

#nullable disable

namespace task6.Data.Migrations;

[DbContext(typeof(TrailerDbContext))]
[Migration("20261230165000_SeedEnglishUsLocale")]
public sealed class SeedEnglishUsLocale : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            INSERT INTO public.locales (code, faker_locale, is_enabled)
            VALUES ('en-US', 'en', true)
            ON CONFLICT (code) DO NOTHING;

            INSERT INTO public.locale_dictionaries (locale_code, category, items)
            VALUES
                ('en-US', 'genres', '["Action", "Adventure", "Comedy", "Drama", "Fantasy", "Mystery", "Romance", "Science Fiction", "Thriller", "Western"]'::jsonb),
                ('en-US', 'title_adjectives', '["Hidden", "Last", "Silent", "Golden", "Electric", "Midnight", "Distant", "Broken", "Wild", "Infinite"]'::jsonb),
                ('en-US', 'title_nouns', '["Signal", "Horizon", "Promise", "Empire", "Echo", "Voyage", "Shadow", "Kingdom", "Crossing", "Miracle"]'::jsonb),
                ('en-US', 'title_suffixes', '["Returns", "After Dark", "Forever", "Unbound", "Awakening"]'::jsonb),
                ('en-US', 'review_templates', '["{actor} brings real heart to this {genre} story.", "A surprising {genre} film with a memorable performance from {actor}.", "The best moments belong to {actor}; a delightful take on the {genre}.", "I came for the {genre} and stayed for {actor}.", "A bold, funny, and wonderfully strange {genre} adventure."]'::jsonb),
                ('en-US', 'promo_lines', '["One choice changes everything", "The story begins tonight", "Nothing stays buried", "The future has a past", "Some journeys find you"]'::jsonb)
            ON CONFLICT (locale_code, category) DO NOTHING;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            DELETE FROM public.locale_dictionaries
            WHERE locale_code = 'en-US';

            DELETE FROM public.locales
            WHERE code = 'en-US';
            """);
    }
}
