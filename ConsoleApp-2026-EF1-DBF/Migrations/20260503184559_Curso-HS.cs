using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp_2026_EF1_DBF.Migrations
{
    /// <inheritdoc />
    public partial class CursoHS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Horas",
                table: "Cursos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Horas",
                table: "Cursos");
        }
    }
}
