using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using task6.Data;

#nullable disable

namespace task6.Data.Migrations;

[DbContext(typeof(TrailerDbContext))]
[Migration("20261230192200_SeedTrailerMedia")]
public sealed class SeedTrailerMedia : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            INSERT INTO public.trailer_clips (clip_id, storage_path, duration_sec, default_preset, tags, is_active)
            VALUES
                ('clip_sintel', '/media/trailers/sintel-trailer.mp4', 52.21, 0, ARRAY['trailer','fantasy'], true),
                ('clip_bunny', '/media/trailers/bunny-trailer.mp4', 33.00, 1, ARRAY['trailer','animation'], true),
                ('clip_bbb', '/media/trailers/bbb-sample.mp4', 10.03, 2, ARRAY['trailer','animation'], true),
                ('clip_flower', '/media/trailers/flower.mp4', 5.06, 3, ARRAY['trailer','nature'], true),
                ('clip_city', '/media/trailers/sample-city.mp4', 10.24, 4, ARRAY['trailer','city'], true),
                ('clip_movie300', '/media/trailers/movie-300.mp4', 300.14, 5, ARRAY['trailer','sample'], true)
            ON CONFLICT (clip_id) DO UPDATE
            SET storage_path = EXCLUDED.storage_path,
                duration_sec = EXCLUDED.duration_sec,
                default_preset = EXCLUDED.default_preset,
                tags = EXCLUDED.tags,
                is_active = EXCLUDED.is_active;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            DELETE FROM public.trailer_clips
            WHERE clip_id IN ('clip_sintel', 'clip_bunny', 'clip_bbb', 'clip_flower', 'clip_city', 'clip_movie300');
            """);
    }
}
