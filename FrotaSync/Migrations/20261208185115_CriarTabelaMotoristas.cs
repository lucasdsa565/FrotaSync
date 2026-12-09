using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrotaSync.Data.Migrations
{
    /// <inheritdoc />
    public partial class CriarTabelaMotoristas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Motoristas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CNH = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    CategoriaCNH = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    ValidadeCNH = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Motoristas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Motoristas_CNH",
                table: "Motoristas",
                column: "CNH",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Motoristas");
        }
    }
}
