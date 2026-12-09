using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrotaSync.Data.Migrations
{
    /// <inheritdoc />
    public partial class AtualizarEstruturaVeiculo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Disponivel",
                table: "Veiculos");

            migrationBuilder.DropColumn(
                name: "Marca",
                table: "Veiculos");

            migrationBuilder.AlterColumn<int>(
                name: "Quilometragem",
                table: "Veiculos",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,2)",
                oldPrecision: 12,
                oldScale: 2);

            migrationBuilder.DropPrimaryKey(
                name: "PK_Veiculos",
                table: "Veiculos");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Veiculos");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "Veiculos",
                type: "uniqueidentifier",
                nullable: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Veiculos",
                table: "Veiculos",
                column: "Id");

            migrationBuilder.AddColumn<string>(
                name: "CategoriaExigida",
                table: "Veiculos",
                type: "nvarchar(1)",
                maxLength: 1,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Veiculos",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoriaExigida",
                table: "Veiculos");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Veiculos");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quilometragem",
                table: "Veiculos",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Veiculos",
                table: "Veiculos");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Veiculos");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Veiculos",
                type: "int",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Veiculos",
                table: "Veiculos",
                column: "Id");

            migrationBuilder.AddColumn<bool>(
                name: "Disponivel",
                table: "Veiculos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Marca",
                table: "Veiculos",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
