using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sofia_Castro_DR4_AT.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Destinos_PacotesTuristicos_PacoteTuristicoId",
                table: "Destinos");

            migrationBuilder.DropIndex(
                name: "IX_Destinos_PacoteTuristicoId",
                table: "Destinos");

            migrationBuilder.DropColumn(
                name: "PacoteTuristicoId",
                table: "Destinos");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Reservas",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReservaId",
                table: "Reservas",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DestinoPacoteTuristico",
                columns: table => new
                {
                    DestinosId = table.Column<int>(type: "INTEGER", nullable: false),
                    PacotesTuristicosId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DestinoPacoteTuristico", x => new { x.DestinosId, x.PacotesTuristicosId });
                    table.ForeignKey(
                        name: "FK_DestinoPacoteTuristico_Destinos_DestinosId",
                        column: x => x.DestinosId,
                        principalTable: "Destinos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DestinoPacoteTuristico_PacotesTuristicos_PacotesTuristicosId",
                        column: x => x.PacotesTuristicosId,
                        principalTable: "PacotesTuristicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Reservas",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DeletedAt", "ReservaId" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_ReservaId",
                table: "Reservas",
                column: "ReservaId");

            migrationBuilder.CreateIndex(
                name: "IX_DestinoPacoteTuristico_PacotesTuristicosId",
                table: "DestinoPacoteTuristico",
                column: "PacotesTuristicosId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Reservas_ReservaId",
                table: "Reservas",
                column: "ReservaId",
                principalTable: "Reservas",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Reservas_ReservaId",
                table: "Reservas");

            migrationBuilder.DropTable(
                name: "DestinoPacoteTuristico");

            migrationBuilder.DropIndex(
                name: "IX_Reservas_ReservaId",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "ReservaId",
                table: "Reservas");

            migrationBuilder.AddColumn<int>(
                name: "PacoteTuristicoId",
                table: "Destinos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Destinos",
                keyColumn: "Id",
                keyValue: 1,
                column: "PacoteTuristicoId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Destinos",
                keyColumn: "Id",
                keyValue: 2,
                column: "PacoteTuristicoId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Destinos_PacoteTuristicoId",
                table: "Destinos",
                column: "PacoteTuristicoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Destinos_PacotesTuristicos_PacoteTuristicoId",
                table: "Destinos",
                column: "PacoteTuristicoId",
                principalTable: "PacotesTuristicos",
                principalColumn: "Id");
        }
    }
}
