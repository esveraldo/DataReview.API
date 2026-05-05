using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataReview.API.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeCompleto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Documento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Endereco = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RendaMensal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LimiteCreditoSolicitado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevisadoPorIA = table.Column<bool>(type: "bit", nullable: false),
                    ResumoRevisaoIA = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegistroRevisaoIA",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeEntidade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Operacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DadosEnviadosJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResultadoRevisaoJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aprovado = table.Column<bool>(type: "bit", nullable: false),
                    NivelRisco = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistroRevisaoIA", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "RegistroRevisaoIA");
        }
    }
}
