using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieCaptain.Recommendations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class update_viewers_preferences_scheme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movies_Viewers_ViewerId",
                schema: "recommendations",
                table: "Movies");

            migrationBuilder.DropIndex(
                name: "IX_Movies_ViewerId",
                schema: "recommendations",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "ViewerId",
                schema: "recommendations",
                table: "Movies");

            migrationBuilder.CreateTable(
                name: "ViewersPreferences",
                schema: "recommendations",
                columns: table => new
                {
                    PreferencesId = table.Column<Guid>(type: "uuid", nullable: false),
                    ViewerId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViewersPreferences", x => new { x.PreferencesId, x.ViewerId });
                    table.ForeignKey(
                        name: "FK_ViewersPreferences_Movies_PreferencesId",
                        column: x => x.PreferencesId,
                        principalSchema: "recommendations",
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ViewersPreferences_Viewers_ViewerId",
                        column: x => x.ViewerId,
                        principalSchema: "recommendations",
                        principalTable: "Viewers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ViewersPreferences_ViewerId",
                schema: "recommendations",
                table: "ViewersPreferences",
                column: "ViewerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ViewersPreferences",
                schema: "recommendations");

            migrationBuilder.AddColumn<Guid>(
                name: "ViewerId",
                schema: "recommendations",
                table: "Movies",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Movies_ViewerId",
                schema: "recommendations",
                table: "Movies",
                column: "ViewerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Viewers_ViewerId",
                schema: "recommendations",
                table: "Movies",
                column: "ViewerId",
                principalSchema: "recommendations",
                principalTable: "Viewers",
                principalColumn: "Id");
        }
    }
}
