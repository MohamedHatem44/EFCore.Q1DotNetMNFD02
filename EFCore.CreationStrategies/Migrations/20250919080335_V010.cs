using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCore.CreationStrategies.Migrations
{
    /// <inheritdoc />
    public partial class V010 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "TestTable",
                newName: "D2_Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "D2_Name",
                table: "TestTable",
                newName: "Name");
        }
    }
}
