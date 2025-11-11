using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MarcasAutosApi.Migrations
{
    /// <inheritdoc />
    public partial class initial_migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MarcasAutos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PaisOrigen = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AnoFundacion = table.Column<int>(type: "integer", nullable: true),
                    Activa = table.Column<bool>(type: "boolean", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarcasAutos", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "MarcasAutos",
                columns: new[] { "Id", "Activa", "AnoFundacion", "FechaCreacion", "Nombre", "PaisOrigen" },
                values: new object[,]
                {
                    { 1, true, 1937, new DateTime(2025, 10, 29, 3, 15, 19, 657, DateTimeKind.Utc).AddTicks(793), "Toyota", "Japón" },
                    { 2, true, 1903, new DateTime(2025, 10, 29, 3, 15, 19, 657, DateTimeKind.Utc).AddTicks(876), "Ford", "Estados Unidos" },
                    { 3, true, 1937, new DateTime(2025, 10, 29, 3, 15, 19, 657, DateTimeKind.Utc).AddTicks(878), "Volkswagen", "Alemania" },
                    { 4, true, 1926, new DateTime(2025, 10, 29, 3, 15, 19, 657, DateTimeKind.Utc).AddTicks(879), "Mercedes-Benz", "Alemania" },
                    { 5, true, 1948, new DateTime(2025, 10, 29, 3, 15, 19, 657, DateTimeKind.Utc).AddTicks(881), "Honda", "Japón" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MarcasAutos");
        }
    }
}
