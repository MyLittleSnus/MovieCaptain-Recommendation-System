using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieCaptain.Recommendations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class recommendations_initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "recommendations");

            migrationBuilder.CreateTable(
                name: "Viewers",
                schema: "recommendations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Surname = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Viewers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FriendRelationships",
                schema: "recommendations",
                columns: table => new
                {
                    ViewerId = table.Column<Guid>(type: "uuid", nullable: false),
                    FriendId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FriendRelationships", x => new { x.FriendId, x.ViewerId });
                    table.ForeignKey(
                        name: "FK_FriendRelationships_Viewers_FriendId",
                        column: x => x.FriendId,
                        principalSchema: "recommendations",
                        principalTable: "Viewers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FriendRelationships_Viewers_ViewerId",
                        column: x => x.ViewerId,
                        principalSchema: "recommendations",
                        principalTable: "Viewers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MovieRating",
                schema: "recommendations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ViewerId = table.Column<Guid>(type: "uuid", nullable: false),
                    MovieId = table.Column<Guid>(type: "uuid", nullable: false),
                    Stars = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieRating", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovieRating_Viewers_ViewerId",
                        column: x => x.ViewerId,
                        principalSchema: "recommendations",
                        principalTable: "Viewers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                schema: "recommendations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Released = table.Column<DateOnly>(type: "date", nullable: false),
                    IsUkrainian = table.Column<bool>(type: "boolean", nullable: false),
                    Vector = table.Column<double[]>(type: "double precision[]", nullable: false),
                    Reactions = table.Column<int>(type: "integer", nullable: false),
                    ViewerId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Movies_Viewers_ViewerId",
                        column: x => x.ViewerId,
                        principalSchema: "recommendations",
                        principalTable: "Viewers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FriendRelationships_ViewerId",
                schema: "recommendations",
                table: "FriendRelationships",
                column: "ViewerId");

            migrationBuilder.CreateIndex(
                name: "IX_MovieRating_ViewerId",
                schema: "recommendations",
                table: "MovieRating",
                column: "ViewerId");

            migrationBuilder.CreateIndex(
                name: "IX_Movies_ViewerId",
                schema: "recommendations",
                table: "Movies",
                column: "ViewerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FriendRelationships",
                schema: "recommendations");

            migrationBuilder.DropTable(
                name: "MovieRating",
                schema: "recommendations");

            migrationBuilder.DropTable(
                name: "Movies",
                schema: "recommendations");

            migrationBuilder.DropTable(
                name: "Viewers",
                schema: "recommendations");
        }
    }
}
