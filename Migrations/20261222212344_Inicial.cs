using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProgramacion22.Migrations;

/// <inheritdoc />
public partial class _20261222212344_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Clientes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nombre = table.Column<string>(type: "TEXT", nullable: false),
                Documento = table.Column<int>(type: "INTEGER", nullable: false),
                CorreoElectronico = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clientes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Vehiculos",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Marca = table.Column<string>(type: "TEXT", nullable: false),
                Modelo = table.Column<string>(type: "TEXT", nullable: false),
                Tipo = table.Column<string>(type: "TEXT", nullable: false),
                Disponible = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vehiculos", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Ventas",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ClienteId = table.Column<string>(type: "TEXT", nullable: false),
                ClienteId1 = table.Column<int>(type: "INTEGER", nullable: false),
                VehiculoId = table.Column<string>(type: "TEXT", nullable: false),
                VehiculoId1 = table.Column<int>(type: "INTEGER", nullable: false),
                FechaHora = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ventas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Ventas_Clientes_ClienteId1",
                    column: x => x.ClienteId1,
                    principalTable: "Clientes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Ventas_Vehiculos_VehiculoId1",
                    column: x => x.VehiculoId1,
                    principalTable: "Vehiculos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Ventas_ClienteId1",
            table: "Ventas",
            column: "ClienteId1");

        migrationBuilder.CreateIndex(
            name: "IX_Ventas_VehiculoId1",
            table: "Ventas",
            column: "VehiculoId1");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Ventas");

        migrationBuilder.DropTable(
            name: "Clientes");

        migrationBuilder.DropTable(
            name: "Vehiculos");
    }
}
