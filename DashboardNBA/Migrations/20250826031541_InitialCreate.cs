using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DashboardNBA.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Equipos",
                columns: table => new
                {
                    EquipoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipos", x => x.EquipoID);
                });

            migrationBuilder.CreateTable(
                name: "Partidos",
                columns: table => new
                {
                    PartidoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cuarto_Actual = table.Column<byte>(type: "tinyint", nullable: false),
                    Tiempo_Restante = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Partidos", x => x.PartidoID);
                });

            migrationBuilder.CreateTable(
                name: "Faltas",
                columns: table => new
                {
                    FaltasID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartidoID = table.Column<int>(type: "int", nullable: false),
                    EquipoID = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faltas", x => x.FaltasID);
                    table.ForeignKey(
                        name: "FK_Faltas_Equipos_EquipoID",
                        column: x => x.EquipoID,
                        principalTable: "Equipos",
                        principalColumn: "EquipoID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Faltas_Partidos_PartidoID",
                        column: x => x.PartidoID,
                        principalTable: "Partidos",
                        principalColumn: "PartidoID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PartidoEquipos",
                columns: table => new
                {
                    PartidoEquipoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartidoID = table.Column<int>(type: "int", nullable: false),
                    EquipoID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartidoEquipos", x => x.PartidoEquipoID);
                    table.ForeignKey(
                        name: "FK_PartidoEquipos_Equipos_EquipoID",
                        column: x => x.EquipoID,
                        principalTable: "Equipos",
                        principalColumn: "EquipoID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PartidoEquipos_Partidos_PartidoID",
                        column: x => x.PartidoID,
                        principalTable: "Partidos",
                        principalColumn: "PartidoID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Puntos",
                columns: table => new
                {
                    PuntosID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartidoID = table.Column<int>(type: "int", nullable: false),
                    EquipoID = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tipo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Puntos", x => x.PuntosID);
                    table.ForeignKey(
                        name: "FK_Puntos_Equipos_EquipoID",
                        column: x => x.EquipoID,
                        principalTable: "Equipos",
                        principalColumn: "EquipoID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Puntos_Partidos_PartidoID",
                        column: x => x.PartidoID,
                        principalTable: "Partidos",
                        principalColumn: "PartidoID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Faltas_EquipoID",
                table: "Faltas",
                column: "EquipoID");

            migrationBuilder.CreateIndex(
                name: "IX_Faltas_PartidoID",
                table: "Faltas",
                column: "PartidoID");

            migrationBuilder.CreateIndex(
                name: "IX_PartidoEquipos_EquipoID",
                table: "PartidoEquipos",
                column: "EquipoID");

            migrationBuilder.CreateIndex(
                name: "IX_PartidoEquipos_PartidoID",
                table: "PartidoEquipos",
                column: "PartidoID");

            migrationBuilder.CreateIndex(
                name: "IX_Puntos_EquipoID",
                table: "Puntos",
                column: "EquipoID");

            migrationBuilder.CreateIndex(
                name: "IX_Puntos_PartidoID",
                table: "Puntos",
                column: "PartidoID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Faltas");

            migrationBuilder.DropTable(
                name: "PartidoEquipos");

            migrationBuilder.DropTable(
                name: "Puntos");

            migrationBuilder.DropTable(
                name: "Equipos");

            migrationBuilder.DropTable(
                name: "Partidos");
        }
    }
}
