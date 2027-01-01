using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Masar.Assessment.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20270101144358_AddUserTrackSelection : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "user_track_selections",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                track_specialization_id = table.Column<Guid>(type: "uuid", nullable: false),
                personality_assessment_attempt_id = table.Column<Guid>(type: "uuid", nullable: false),
                is_current = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                last_modified_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                last_modified_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_track_selections", x => x.id);
                table.ForeignKey(
                    name: "fk_user_track_selections_assessment_attempts_personality_asses",
                    column: x => x.personality_assessment_attempt_id,
                    principalTable: "assessment_attempts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_user_track_selections_personality_assessment_attempt_id",
            table: "user_track_selections",
            column: "personality_assessment_attempt_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_track_selections_track_specialization_id",
            table: "user_track_selections",
            column: "track_specialization_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_track_selections_user_profile_id",
            table: "user_track_selections",
            column: "user_profile_id",
            unique: true,
            filter: "is_current = true");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "user_track_selections");
    }
}
