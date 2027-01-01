using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masar.Learning.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20270101143023_InitialLearning : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "track_specializations",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                slug = table.Column<string>(type: "character varying(140)", maxLength: 140, nullable: false),
                description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                display_order = table.Column<int>(type: "integer", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                last_modified_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                last_modified_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_track_specializations", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "stages",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                track_specialization_id = table.Column<Guid>(type: "uuid", nullable: false),
                title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                description = table.Column<string>(type: "character varying(1500)", maxLength: 1500, nullable: true),
                order = table.Column<int>(type: "integer", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                last_modified_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                last_modified_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_stages", x => x.id);
                table.ForeignKey(
                    name: "fk_stages_track_specializations_track_specialization_id",
                    column: x => x.track_specialization_id,
                    principalTable: "track_specializations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "skills",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                stage_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                description = table.Column<string>(type: "character varying(1500)", maxLength: 1500, nullable: true),
                order = table.Column<int>(type: "integer", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                last_modified_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                last_modified_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_skills", x => x.id);
                table.ForeignKey(
                    name: "fk_skills_stages_stage_id",
                    column: x => x.stage_id,
                    principalTable: "stages",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "topics",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                skill_id = table.Column<Guid>(type: "uuid", nullable: false),
                title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                order = table.Column<int>(type: "integer", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                last_modified_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                last_modified_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_topics", x => x.id);
                table.ForeignKey(
                    name: "fk_topics_skills_skill_id",
                    column: x => x.skill_id,
                    principalTable: "skills",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "topic_tasks",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                topic_id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                title = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                content = table.Column<JsonElement>(type: "jsonb", nullable: false),
                order = table.Column<int>(type: "integer", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                last_modified_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                last_modified_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_topic_tasks", x => x.id);
                table.ForeignKey(
                    name: "fk_topic_tasks_topics_topic_id",
                    column: x => x.topic_id,
                    principalTable: "topics",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_skills_stage_id_order",
            table: "skills",
            columns: new[] { "stage_id", "order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_stages_track_specialization_id_order",
            table: "stages",
            columns: new[] { "track_specialization_id", "order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_topic_tasks_topic_id_order",
            table: "topic_tasks",
            columns: new[] { "topic_id", "order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_topics_skill_id_order",
            table: "topics",
            columns: new[] { "skill_id", "order" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_track_specializations_display_order",
            table: "track_specializations",
            column: "display_order");

        migrationBuilder.CreateIndex(
            name: "ix_track_specializations_slug",
            table: "track_specializations",
            column: "slug",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "topic_tasks");

        migrationBuilder.DropTable(
            name: "topics");

        migrationBuilder.DropTable(
            name: "skills");

        migrationBuilder.DropTable(
            name: "stages");

        migrationBuilder.DropTable(
            name: "track_specializations");
    }
}
