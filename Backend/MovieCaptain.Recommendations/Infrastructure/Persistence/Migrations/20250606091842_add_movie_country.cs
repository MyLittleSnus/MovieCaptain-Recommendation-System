using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieCaptain.Recommendations.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class add_movie_country : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Country",
                schema: "recommendations",
                table: "Movies",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Country",
                schema: "recommendations",
                table: "Movies");
        }
    }
}
