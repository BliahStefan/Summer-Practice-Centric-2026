using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP2026.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UserPhoto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_RecipePhotos_UserId",
                table: "RecipePhotos",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipePhotos_Users_UserId",
                table: "RecipePhotos",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipePhotos_Users_UserId",
                table: "RecipePhotos");

            migrationBuilder.DropIndex(
                name: "IX_RecipePhotos_UserId",
                table: "RecipePhotos");
        }
    }
}
