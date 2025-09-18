using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieCaptain.Content.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class update_reactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Commentary_Authors_AuthorId",
                schema: "content",
                table: "Commentary");

            migrationBuilder.DropForeignKey(
                name: "FK_MovieCommentaries_Commentary_Id",
                schema: "content",
                table: "MovieCommentaries");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewCommentaries_Commentary_Id",
                schema: "content",
                table: "ReviewCommentaries");

            migrationBuilder.DropTable(
                name: "CommentReactions",
                schema: "content");

            migrationBuilder.DropTable(
                name: "ReviewReactions",
                schema: "content");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Commentary",
                schema: "content",
                table: "Commentary");

            migrationBuilder.RenameTable(
                name: "Commentary",
                schema: "content",
                newName: "Commentaries",
                newSchema: "content");

            migrationBuilder.RenameIndex(
                name: "IX_Commentary_AuthorId",
                schema: "content",
                table: "Commentaries",
                newName: "IX_Commentaries_AuthorId");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "content",
                table: "Reactions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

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

            migrationBuilder.AddPrimaryKey(
                name: "PK_Commentaries",
                schema: "content",
                table: "Commentaries",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Reactions_TargetId",
                schema: "content",
                table: "Reactions",
                column: "TargetId");

            migrationBuilder.AddForeignKey(
                name: "FK_Commentaries_Authors_AuthorId",
                schema: "content",
                table: "Commentaries",
                column: "AuthorId",
                principalSchema: "content",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MovieCommentaries_Commentaries_Id",
                schema: "content",
                table: "MovieCommentaries",
                column: "Id",
                principalSchema: "content",
                principalTable: "Commentaries",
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

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewCommentaries_Commentaries_Id",
                schema: "content",
                table: "ReviewCommentaries",
                column: "Id",
                principalSchema: "content",
                principalTable: "Commentaries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Commentaries_Authors_AuthorId",
                schema: "content",
                table: "Commentaries");

            migrationBuilder.DropForeignKey(
                name: "FK_MovieCommentaries_Commentaries_Id",
                schema: "content",
                table: "MovieCommentaries");

            migrationBuilder.DropForeignKey(
                name: "FK_Reactions_Commentaries_TargetId",
                schema: "content",
                table: "Reactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Reactions_Reviews_TargetId",
                schema: "content",
                table: "Reactions");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewCommentaries_Commentaries_Id",
                schema: "content",
                table: "ReviewCommentaries");

            migrationBuilder.DropIndex(
                name: "IX_Reactions_TargetId",
                schema: "content",
                table: "Reactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Commentaries",
                schema: "content",
                table: "Commentaries");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "content",
                table: "Reactions");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                schema: "content",
                table: "Reactions");

            migrationBuilder.DropColumn(
                name: "TargetId",
                schema: "content",
                table: "Reactions");

            migrationBuilder.RenameTable(
                name: "Commentaries",
                schema: "content",
                newName: "Commentary",
                newSchema: "content");

            migrationBuilder.RenameIndex(
                name: "IX_Commentaries_AuthorId",
                schema: "content",
                table: "Commentary",
                newName: "IX_Commentary_AuthorId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Commentary",
                schema: "content",
                table: "Commentary",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "CommentReactions",
                schema: "content",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CommentaryId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommentReactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommentReactions_Commentary_CommentaryId",
                        column: x => x.CommentaryId,
                        principalSchema: "content",
                        principalTable: "Commentary",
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
                name: "ReviewReactions",
                schema: "content",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewId = table.Column<Guid>(type: "uuid", nullable: false)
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
                        name: "FK_ReviewReactions_Reviews_ReviewId",
                        column: x => x.ReviewId,
                        principalSchema: "content",
                        principalTable: "Reviews",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CommentReactions_CommentaryId",
                schema: "content",
                table: "CommentReactions",
                column: "CommentaryId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewReactions_ReviewId",
                schema: "content",
                table: "ReviewReactions",
                column: "ReviewId");

            migrationBuilder.AddForeignKey(
                name: "FK_Commentary_Authors_AuthorId",
                schema: "content",
                table: "Commentary",
                column: "AuthorId",
                principalSchema: "content",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MovieCommentaries_Commentary_Id",
                schema: "content",
                table: "MovieCommentaries",
                column: "Id",
                principalSchema: "content",
                principalTable: "Commentary",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewCommentaries_Commentary_Id",
                schema: "content",
                table: "ReviewCommentaries",
                column: "Id",
                principalSchema: "content",
                principalTable: "Commentary",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
