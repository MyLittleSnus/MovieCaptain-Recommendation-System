using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieCaptain.Content.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class update_reviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Movies_MovieId",
                schema: "content",
                table: "Reviews");

            migrationBuilder.AlterColumn<string>(
                name: "Text",
                schema: "content",
                table: "Reviews",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Rating",
                schema: "content",
                table: "Reviews",
                type: "integer",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<Guid>(
                name: "MovieId",
                schema: "content",
                table: "Reviews",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Movies_MovieId",
                schema: "content",
                table: "Reviews",
                column: "MovieId",
                principalSchema: "content",
                principalTable: "Movies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Movies_MovieId",
                schema: "content",
                table: "Reviews");

            migrationBuilder.AlterColumn<string>(
                name: "Text",
                schema: "content",
                table: "Reviews",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<decimal>(
                name: "Rating",
                schema: "content",
                table: "Reviews",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<Guid>(
                name: "MovieId",
                schema: "content",
                table: "Reviews",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Movies_MovieId",
                schema: "content",
                table: "Reviews",
                column: "MovieId",
                principalSchema: "content",
                principalTable: "Movies",
                principalColumn: "Id");
        }
    }
}
