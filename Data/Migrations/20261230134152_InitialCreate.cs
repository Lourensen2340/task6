using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace task6.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "audio_tracks",
                schema: "public",
                columns: table => new
                {
                    track_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    storage_path = table.Column<string>(type: "text", nullable: false),
                    duration_sec = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("audio_tracks_pkey", x => x.track_id);
                });

            migrationBuilder.CreateTable(
                name: "locales",
                schema: "public",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    faker_locale = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("locales_pkey", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "trailer_clips",
                schema: "public",
                columns: table => new
                {
                    clip_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    storage_path = table.Column<string>(type: "text", nullable: false),
                    duration_sec = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    default_preset = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    tags = table.Column<string[]>(type: "text[]", nullable: false, defaultValueSql: "'{}'::text[]"),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("trailer_clips_pkey", x => x.clip_id);
                });

            migrationBuilder.CreateTable(
                name: "locale_dictionaries",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    locale_code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    category = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    items = table.Column<JsonDocument>(type: "jsonb", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("locale_dictionaries_pkey", x => x.id);
                    table.ForeignKey(
                        name: "locale_dictionaries_locale_code_fkey",
                        column: x => x.locale_code,
                        principalSchema: "public",
                        principalTable: "locales",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "rendered_trailer_exports",
                schema: "public",
                columns: table => new
                {
                    recipe_hash = table.Column<string>(type: "character(64)", nullable: false),
                    locale = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    seed_text = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    page_number = table.Column<int>(type: "integer", nullable: false),
                    sequence_index = table.Column<int>(type: "integer", nullable: false),
                    movie_title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    file_path = table.Column<string>(type: "text", nullable: false),
                    file_size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    last_used_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("rendered_trailer_exports_pkey", x => x.recipe_hash);
                    table.ForeignKey(
                        name: "rendered_trailer_exports_locale_fkey",
                        column: x => x.locale,
                        principalSchema: "public",
                        principalTable: "locales",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "uq_locale_dictionaries_code_category",
                schema: "public",
                table: "locale_dictionaries",
                columns: new[] { "locale_code", "category" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_rendered_trailer_exports_locale",
                schema: "public",
                table: "rendered_trailer_exports",
                column: "locale");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "audio_tracks",
                schema: "public");

            migrationBuilder.DropTable(
                name: "locale_dictionaries",
                schema: "public");

            migrationBuilder.DropTable(
                name: "rendered_trailer_exports",
                schema: "public");

            migrationBuilder.DropTable(
                name: "trailer_clips",
                schema: "public");

            migrationBuilder.DropTable(
                name: "locales",
                schema: "public");
        }
    }
}
