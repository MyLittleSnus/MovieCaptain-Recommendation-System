using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieCaptain.Content.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class movie_modifiers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //"00000000-0000-0000-0000-000000000000"
            migrationBuilder.AddColumn<Guid>(
                name: "AuthorId",
                schema: "content",
                table: "Movies",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("0197442d-64e3-73c8-b1b7-d6fe4b326a40"));

            migrationBuilder.AddColumn<Guid>(
                name: "ModifierId",
                schema: "content",
                table: "Movies",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("0197442d-64e3-73c8-b1b7-d6fe4b326a40"));

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "content",
                table: "Movies",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "HasAdminPrivilege",
                schema: "content",
                table: "Authors",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Movies_AuthorId",
                schema: "content",
                table: "Movies",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Movies_ModifierId",
                schema: "content",
                table: "Movies",
                column: "ModifierId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Authors_AuthorId",
                schema: "content",
                table: "Movies",
                column: "AuthorId",
                principalSchema: "content",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Authors_ModifierId",
                schema: "content",
                table: "Movies",
                column: "ModifierId",
                principalSchema: "content",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movies_Authors_AuthorId",
                schema: "content",
                table: "Movies");

            migrationBuilder.DropForeignKey(
                name: "FK_Movies_Authors_ModifierId",
                schema: "content",
                table: "Movies");

            migrationBuilder.DropIndex(
                name: "IX_Movies_AuthorId",
                schema: "content",
                table: "Movies");

            migrationBuilder.DropIndex(
                name: "IX_Movies_ModifierId",
                schema: "content",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "AuthorId",
                schema: "content",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "ModifierId",
                schema: "content",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "content",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "HasAdminPrivilege",
                schema: "content",
                table: "Authors");
        }
    }
}