using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieCaptain.Content.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class update_reactions_structure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Commentaries_Movies_MovieId",
                schema: "content",
                table: "Commentaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Commentaries_Reviews_ReviewId",
                schema: "content",
                table: "Commentaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Reactions_Commentaries_TargetId",
                schema: "content",
                table: "Reactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Reactions_Reviews_TargetId",
                schema: "content",
                table: "Reactions");

            migrationBuilder.DropIndex(
                name: "IX_Reactions_TargetId",
                schema: "content",
                table: "Reactions");

            migrationBuilder.DropIndex(
                name: "IX_Commentaries_MovieId",
                schema: "content",
                table: "Commentaries");

            migrationBuilder.DropIndex(
                name: "IX_Commentaries_ReviewId",
                schema: "content",
                table: "Commentaries");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                schema: "content",
                table: "Reactions");

            migrationBuilder.DropColumn(
                name: "TargetId",
                schema: "content",
                table: "Reactions");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                schema: "content",
                table: "Commentaries");

            migrationBuilder.DropColumn(
                name: "MovieId",
                schema: "content",
                table: "Commentaries");

            migrationBuilder.DropColumn(
                name: "ReviewId",
                schema: "content",
                table: "Commentaries");

            migrationBuilder.DropColumn(
                name: "Stars",
                schema: "content",
                table: "Commentaries");

            migrationBuilder.DropColumn(
                name: "Title",
                schema: "content",
                table: "Commentaries");

            migrationBuilder.CreateTable(
                name: "CommentReactions",
                schema: "content",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TargetId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommentReactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommentReactions_Commentaries_TargetId",
                        column: x => x.TargetId,
                        principalSchema: "content",
                        principalTable: "Commentaries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CommentReactions_Reactions_Id",
                        column: x => x.Id,
                        principalSchema: "content",
                        principalTable: "Reactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MovieCommentaries",
                schema: "content",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MovieId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Stars = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieCommentaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovieCommentaries_Commentaries_Id",
                        column: x => x.Id,
                        principalSchema: "content",
                        principalTable: "Commentaries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovieCommentaries_Movies_MovieId",
                        column: x => x.MovieId,
                        principalSchema: "content",
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReviewCommentaries",
                schema: "content",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewCommentaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReviewCommentaries_Commentaries_Id",
                        column: x => x.Id,
                        principalSchema: "content",
                        principalTable: "Commentaries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReviewCommentaries_Reviews_ReviewId",
                        column: x => x.ReviewId,
                        principalSchema: "content",
                        principalTable: "Reviews",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReviewReactions",
                schema: "content",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TargetId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewReactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReviewReactions_Reactions_Id",
                        column: x => x.Id,
                        principalSchema: "content",
                        principalTable: "Reactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReviewReactions_Reviews_TargetId",
                        column: x => x.TargetId,
                        principalSchema: "content",
                        principalTable: "Reviews",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CommentReactions_TargetId",
                schema: "content",
                table: "CommentReactions",
                column: "TargetId");

            migrationBuilder.CreateIndex(
                name: "IX_MovieCommentaries_MovieId",
                schema: "content",
                table: "MovieCommentaries",
                column: "MovieId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewCommentaries_ReviewId",
                schema: "content",
                table: "ReviewCommentaries",
                column: "ReviewId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewReactions_TargetId",
                schema: "content",
                table: "ReviewReactions",
                column: "TargetId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CommentReactions",
                schema: "content");

            migrationBuilder.DropTable(
                name: "MovieCommentaries",
                schema: "content");

            migrationBuilder.DropTable(
                name: "ReviewCommentaries",
                schema: "content");

            migrationBuilder.DropTable(
                name: "ReviewReactions",
                schema: "content");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                schema: "content",
                table: "Reactions",
                type: "character varying(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "TargetId",
                schema: "content",
                table: "Reactions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                schema: "content",
                table: "Commentaries",
                type: "character varying(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "MovieId",
                schema: "content",
                table: "Commentaries",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReviewId",
                schema: "content",
                table: "Commentaries",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Stars",
                schema: "content",
                table: "Commentaries",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                schema: "content",
                table: "Commentaries",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reactions_TargetId",
                schema: "content",
                table: "Reactions",
                column: "TargetId");

            migrationBuilder.CreateIndex(
                name: "IX_Commentaries_MovieId",
                schema: "content",
                table: "Commentaries",
                column: "MovieId");

            migrationBuilder.CreateIndex(
                name: "IX_Commentaries_ReviewId",
                schema: "content",
                table: "Commentaries",
                column: "ReviewId");

            migrationBuilder.AddForeignKey(
                name: "FK_Commentaries_Movies_MovieId",
                schema: "content",
                table: "Commentaries",
                column: "MovieId",
                principalSchema: "content",
                principalTable: "Movies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Commentaries_Reviews_ReviewId",
                schema: "content",
                table: "Commentaries",
                column: "ReviewId",
                principalSchema: "content",
                principalTable: "Reviews",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reactions_Commentaries_TargetId",
                schema: "content",
                table: "Reactions",
                column: "TargetId",
                principalSchema: "content",
                principalTable: "Commentaries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reactions_Reviews_TargetId",
                schema: "content",
                table: "Reactions",
                column: "TargetId",
                principalSchema: "content",
                principalTable: "Reviews",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
