using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masar.Assessment.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261228154843_InitialAssessment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "assessment_attempts",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                assessment_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                answers = table.Column<JsonElement>(type: "jsonb", nullable: false),
                result = table.Column<JsonElement>(type: "jsonb", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                last_modified_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                last_modified_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_assessment_attempts", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "ix_assessment_attempts_user_profile_id",
            table: "assessment_attempts",
            column: "user_profile_id");

        migrationBuilder.CreateIndex(
            name: "ix_assessment_attempts_user_profile_id_assessment_type",
            table: "assessment_attempts",
            columns: new[] { "user_profile_id", "assessment_type" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "assessment_attempts");
    }
}
