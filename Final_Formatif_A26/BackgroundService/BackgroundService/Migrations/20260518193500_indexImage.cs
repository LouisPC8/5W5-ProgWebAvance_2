using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonBackgroundService.Migrations
{
    /// <inheritdoc />
    public partial class indexImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageIndex",
                table: "Crevettes");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Crevettes",
                newName: "IndexImage");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Crevettes",
                newName: "Nom");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nom",
                table: "Crevettes",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "IndexImage",
                table: "Crevettes",
                newName: "Price");

            migrationBuilder.AddColumn<int>(
                name: "ImageIndex",
                table: "Crevettes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
