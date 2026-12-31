using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using task6.Data;

#nullable disable

namespace task6.Data.Migrations;

[DbContext(typeof(TrailerDbContext))]
[Migration("20261230181200_SeedAdditionalLocales")]
public sealed class SeedAdditionalLocales : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            INSERT INTO public.locales (code, faker_locale, is_enabled)
            VALUES
                ('ru-RU', 'ru', true),
                ('de-DE', 'de', true),
                ('fr-FR', 'fr', true),
                ('es-ES', 'es', true)
            ON CONFLICT (code) DO NOTHING;

            INSERT INTO public.locale_dictionaries (locale_code, category, items)
            VALUES
                ('ru-RU', 'genres', '["Боевик", "Приключения", "Комедия", "Драма", "Фэнтези", "Детектив", "Мелодрама", "Фантастика", "Триллер", "Вестерн"]'::jsonb),
                ('ru-RU', 'title_adjectives', '["Тайный", "Последний", "Тихий", "Золотой", "Полночный", "Дальний", "Сломанный", "Дикий", "Скрытый", "Вечный"]'::jsonb),
                ('ru-RU', 'title_nouns', '["Сигнал", "Горизонт", "Рубеж", "Голос", "Путь", "Берег", "Код", "Город", "Король", "Полёт"]'::jsonb),
                ('ru-RU', 'title_suffixes', '["Возвращается", "После полуночи", "Навсегда", "Без границ", "Пробуждение"]'::jsonb),
                ('ru-RU', 'titles', '["Тайный сигнал", "Последний горизонт", "Тихий голос", "Золотой рубеж", "Полночный рейс", "Дальний берег", "Сломанный код", "Дикий север", "Скрытый город", "Вечный полёт", "Чужое обещание", "Забытый король"]'::jsonb),
                ('ru-RU', 'review_templates', '["{actor} наполняет историю в жанре {genre} настоящей силой.", "Неожиданный фильм в жанре {genre} с яркой работой {actor}.", "Лучшие сцены принадлежат {actor}: свежий взгляд на жанр {genre}.", "Я пришёл ради жанра {genre}, а остался ради {actor}.", "Смелая и странно прекрасная картина в жанре {genre}."]'::jsonb),
                ('ru-RU', 'promo_lines', '["Один выбор меняет всё", "История начинается сегодня", "Ничто не остаётся скрытым", "У будущего есть прошлое", "Некоторые пути находят тебя"]'::jsonb),

                ('de-DE', 'genres', '["Action", "Abenteuer", "Komödie", "Drama", "Fantasy", "Krimi", "Romanze", "Science-Fiction", "Thriller", "Western"]'::jsonb),
                ('de-DE', 'title_adjectives', '["Das letzte", "Stiller", "Goldenes", "Ferne", "Zerbrochenes", "Wilde", "Unendliches", "Verborgenes", "Elektrisches", "Mitternachts"]'::jsonb),
                ('de-DE', 'title_nouns', '["Signal", "Horizont", "Versprechen", "Reich", "Echo", "Reise", "Schatten", "Königreich", "Überfahrt", "Wunder"]'::jsonb),
                ('de-DE', 'title_suffixes', '["kehrt zurück", "nach Mitternacht", "für immer", "ohne Grenzen", "Erwachen"]'::jsonb),
                ('de-DE', 'titles', '["Das letzte Signal", "Stiller Horizont", "Goldenes Versprechen", "Ferne Reise", "Zerbrochenes Königreich", "Wilde Überfahrt", "Unendliches Echo", "Verborgenes Wunder", "Elektrisches Reich", "Mitternachtsschatten", "Das goldene Tor", "Stiller Schwur"]'::jsonb),
                ('de-DE', 'review_templates', '["{actor} gibt dieser {genre}-Geschichte echtes Herz.", "Ein überraschender {genre}-Film mit einer starken Leistung von {actor}.", "Die besten Momente gehören {actor}: eine besondere Sicht auf {genre}.", "Ich kam wegen {genre} und blieb wegen {actor}.", "Ein mutiges, seltsames und wunderbares {genre}-Abenteuer."]'::jsonb),
                ('de-DE', 'promo_lines', '["Eine Entscheidung ändert alles", "Die Geschichte beginnt heute Nacht", "Nichts bleibt begraben", "Die Zukunft hat eine Vergangenheit", "Manche Reisen finden dich"]'::jsonb),

                ('fr-FR', 'genres', '["Action", "Aventure", "Comédie", "Drame", "Fantasy", "Policier", "Romance", "Science-fiction", "Thriller", "Western"]'::jsonb),
                ('fr-FR', 'title_adjectives', '["Secret", "Dernier", "Silencieux", "Doré", "Lointain", "Brisé", "Sauvage", "Infini", "Électrique", "Oublié"]'::jsonb),
                ('fr-FR', 'title_nouns', '["Signal", "Horizon", "Serment", "Empire", "Écho", "Voyage", "Royaume", "Passage", "Miracle", "Présage"]'::jsonb),
                ('fr-FR', 'title_suffixes', '["revient", "après minuit", "pour toujours", "sans limites", "éveil"]'::jsonb),
                ('fr-FR', 'titles', '["Signal secret", "Horizon lointain", "Promesse oubliée", "Empire silencieux", "Voyage de minuit", "Ombre dorée", "Royaume brisé", "Passage sauvage", "Miracle électrique", "Écho infini", "Serment perdu", "Dernier présage"]'::jsonb),
                ('fr-FR', 'review_templates', '["{actor} donne une vraie âme à cette histoire de {genre}.", "Un film de {genre} surprenant, porté par {actor}.", "Les meilleurs moments appartiennent à {actor}, dans une belle lecture du genre {genre}.", "Je suis venu pour le genre {genre} et je suis resté pour {actor}.", "Une aventure de {genre} audacieuse, étrange et magnifique."]'::jsonb),
                ('fr-FR', 'promo_lines', '["Un choix change tout", "L''histoire commence ce soir", "Rien ne reste enfoui", "Le futur a un passé", "Certains voyages vous trouvent"]'::jsonb),

                ('es-ES', 'genres', '["Acción", "Aventura", "Comedia", "Drama", "Fantasía", "Misterio", "Romance", "Ciencia ficción", "Suspense", "Western"]'::jsonb),
                ('es-ES', 'title_adjectives', '["Oculta", "Última", "Silenciosa", "Dorada", "Lejana", "Rota", "Salvaje", "Infinita", "Eléctrica", "Eterna"]'::jsonb),
                ('es-ES', 'title_nouns', '["Señal", "Promesa", "Sombra", "Frontera", "Travesía", "Corona", "Leyenda", "Mirada", "Ciudad", "Estrella"]'::jsonb),
                ('es-ES', 'title_suffixes', '["regresa", "después de medianoche", "para siempre", "sin límites", "despertar"]'::jsonb),
                ('es-ES', 'titles', '["Señal oculta", "Última frontera", "Promesa silenciosa", "Sombra dorada", "Travesía lejana", "Corona rota", "Leyenda salvaje", "Ciudad infinita", "Mirada eléctrica", "Estrella eterna", "Horizonte perdido", "Reino olvidado"]'::jsonb),
                ('es-ES', 'review_templates', '["{actor} aporta verdadero corazón a esta historia de {genre}.", "Una película de {genre} sorprendente con una gran actuación de {actor}.", "Los mejores momentos pertenecen a {actor}: una mirada memorable al género {genre}.", "Vine por el género {genre} y me quedé por {actor}.", "Una aventura de {genre} audaz, extraña y maravillosa."]'::jsonb),
                ('es-ES', 'promo_lines', '["Una decisión lo cambia todo", "La historia comienza esta noche", "Nada permanece enterrado", "El futuro tiene un pasado", "Algunos viajes te encuentran"]'::jsonb)
            ON CONFLICT (locale_code, category) DO NOTHING;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            DELETE FROM public.locale_dictionaries
            WHERE locale_code IN ('ru-RU', 'de-DE', 'fr-FR', 'es-ES');

            DELETE FROM public.locales
            WHERE code IN ('ru-RU', 'de-DE', 'fr-FR', 'es-ES');
            """);
    }
}
