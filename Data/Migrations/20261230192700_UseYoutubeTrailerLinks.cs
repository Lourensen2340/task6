using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using task6.Data;

#nullable disable

namespace task6.Data.Migrations;

[DbContext(typeof(TrailerDbContext))]
[Migration("20261230192700_UseYoutubeTrailerLinks")]
public sealed class UseYoutubeTrailerLinks : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            INSERT INTO public.trailer_clips (clip_id, storage_path, duration_sec, default_preset, tags, is_active)
            VALUES
                ('clip_sintel', 'https://www.youtube.com/watch?v=HOfdboHvshg', 52.00, 0, ARRAY['trailer','youtube','fantasy'], true),
                ('clip_bunny', 'https://www.youtube.com/watch?v=qWjzVHG9T1I', 33.00, 1, ARRAY['trailer','youtube','animation'], true),
                ('clip_bbb', 'https://www.youtube.com/watch?v=aqz-KE-bpKQ', 635.00, 2, ARRAY['trailer','youtube','animation'], true),
                ('clip_flower', 'https://www.youtube.com/watch?v=WwHux5QZfC8', 40.00, 3, ARRAY['trailer','youtube','scifi'], true),
                ('clip_city', 'https://www.youtube.com/watch?v=YoHD9XEInc0', 148.00, 4, ARRAY['trailer','youtube','scifi'], true),
                ('clip_movie300', 'https://www.youtube.com/watch?v=zSWdZVtXT7E', 150.00, 5, ARRAY['trailer','youtube','scifi'], true),
                ('clip_matrix', 'https://www.youtube.com/watch?v=vKQi3bBA1y8', 139.00, 1, ARRAY['trailer','youtube','action'], true),
                ('clip_inception', 'https://www.youtube.com/watch?v=8hP9D6kZseM', 143.00, 2, ARRAY['trailer','youtube','thriller'], true)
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
            UPDATE public.trailer_clips SET storage_path = '/media/trailers/sintel-trailer.mp4', duration_sec = 52.21 WHERE clip_id = 'clip_sintel';
            UPDATE public.trailer_clips SET storage_path = '/media/trailers/bunny-trailer.mp4', duration_sec = 33.00 WHERE clip_id = 'clip_bunny';
            UPDATE public.trailer_clips SET storage_path = '/media/trailers/bbb-sample.mp4', duration_sec = 10.03 WHERE clip_id = 'clip_bbb';
            UPDATE public.trailer_clips SET storage_path = '/media/trailers/flower.mp4', duration_sec = 5.06 WHERE clip_id = 'clip_flower';
            UPDATE public.trailer_clips SET storage_path = '/media/trailers/sample-city.mp4', duration_sec = 10.24 WHERE clip_id = 'clip_city';
            UPDATE public.trailer_clips SET storage_path = '/media/trailers/movie-300.mp4', duration_sec = 300.14 WHERE clip_id = 'clip_movie300';
            DELETE FROM public.trailer_clips WHERE clip_id IN ('clip_matrix', 'clip_inception');
            """);
    }
}
