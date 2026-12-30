using Microsoft.EntityFrameworkCore;
using task6.Data.Entities;

namespace task6.Data;

public sealed class TrailerDbContext(DbContextOptions<TrailerDbContext> options) : DbContext(options)
{
    public DbSet<AudioTrack> AudioTracks => Set<AudioTrack>();
    public DbSet<Locale> Locales => Set<Locale>();
    public DbSet<LocaleDictionary> LocaleDictionaries => Set<LocaleDictionary>();
    public DbSet<RenderedTrailerExport> RenderedTrailerExports => Set<RenderedTrailerExport>();
    public DbSet<TrailerClip> TrailerClips => Set<TrailerClip>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AudioTrack>(entity =>
        {
            entity.ToTable("audio_tracks", "public");
            entity.HasKey(x => x.TrackId).HasName("audio_tracks_pkey");
            entity.Property(x => x.TrackId).HasColumnName("track_id").HasMaxLength(64).IsRequired();
            entity.Property(x => x.StoragePath).HasColumnName("storage_path").HasColumnType("text").IsRequired();
            entity.Property(x => x.DurationSec).HasColumnName("duration_sec").HasPrecision(6, 2);
            entity.Property(x => x.Kind).HasColumnName("kind").HasMaxLength(32).IsRequired();
            entity.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        });

        modelBuilder.Entity<Locale>(entity =>
        {
            entity.ToTable("locales", "public");
            entity.HasKey(x => x.Code).HasName("locales_pkey");
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(16).IsRequired();
            entity.Property(x => x.FakerLocale).HasColumnName("faker_locale").HasMaxLength(16).IsRequired();
            entity.Property(x => x.IsEnabled).HasColumnName("is_enabled").HasDefaultValue(true);
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<LocaleDictionary>(entity =>
        {
            entity.ToTable("locale_dictionaries", "public");
            entity.HasKey(x => x.Id).HasName("locale_dictionaries_pkey");
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(x => x.LocaleCode).HasColumnName("locale_code").HasMaxLength(16).IsRequired();
            entity.Property(x => x.Category).HasColumnName("category").HasMaxLength(32).IsRequired();
            entity.Property(x => x.Items).HasColumnName("items").HasColumnType("jsonb").IsRequired();
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
            entity.HasIndex(x => new { x.LocaleCode, x.Category }).IsUnique().HasDatabaseName("uq_locale_dictionaries_code_category");
            entity.HasOne(x => x.Locale)
                .WithMany(x => x.Dictionaries)
                .HasForeignKey(x => x.LocaleCode)
                .HasPrincipalKey(x => x.Code)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("locale_dictionaries_locale_code_fkey");
        });

        modelBuilder.Entity<RenderedTrailerExport>(entity =>
        {
            entity.ToTable("rendered_trailer_exports", "public");
            entity.HasKey(x => x.RecipeHash).HasName("rendered_trailer_exports_pkey");
            entity.Property(x => x.RecipeHash).HasColumnName("recipe_hash").HasColumnType("character(64)").IsRequired();
            entity.Property(x => x.LocaleCode).HasColumnName("locale").HasMaxLength(16).IsRequired();
            entity.Property(x => x.SeedText).HasColumnName("seed_text").HasMaxLength(64).IsRequired();
            entity.Property(x => x.PageNumber).HasColumnName("page_number");
            entity.Property(x => x.SequenceIndex).HasColumnName("sequence_index");
            entity.Property(x => x.MovieTitle).HasColumnName("movie_title").HasMaxLength(255).IsRequired();
            entity.Property(x => x.FilePath).HasColumnName("file_path").HasColumnType("text").IsRequired();
            entity.Property(x => x.FileSizeBytes).HasColumnName("file_size_bytes");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
            entity.Property(x => x.LastUsedAt).HasColumnName("last_used_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
            entity.HasOne(x => x.Locale)
                .WithMany(x => x.RenderedTrailerExports)
                .HasForeignKey(x => x.LocaleCode)
                .HasPrincipalKey(x => x.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("rendered_trailer_exports_locale_fkey");
        });

        modelBuilder.Entity<TrailerClip>(entity =>
        {
            entity.ToTable("trailer_clips", "public");
            entity.HasKey(x => x.ClipId).HasName("trailer_clips_pkey");
            entity.Property(x => x.ClipId).HasColumnName("clip_id").HasMaxLength(64).IsRequired();
            entity.Property(x => x.StoragePath).HasColumnName("storage_path").HasColumnType("text").IsRequired();
            entity.Property(x => x.DurationSec).HasColumnName("duration_sec").HasPrecision(6, 2);
            entity.Property(x => x.DefaultPreset).HasColumnName("default_preset").HasDefaultValue(0);
            entity.Property(x => x.Tags).HasColumnName("tags").HasColumnType("text[]").HasDefaultValueSql("'{}'::text[]");
            entity.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        });
    }
}
