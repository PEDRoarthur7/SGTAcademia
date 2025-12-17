using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGTAcademia.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AdicionadoCPFAluno : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CPF",
                table: "Alunos",
                type: "longtext",
                nullable: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CPF",
                table: "Alunos");
        }
    }
}
