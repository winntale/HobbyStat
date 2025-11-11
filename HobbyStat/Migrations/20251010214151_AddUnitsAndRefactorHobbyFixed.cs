using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HobbyStat.Migrations
{
    /// <inheritdoc />
    public partial class AddUnitsAndRefactorHobbyFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Units",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.Id);
                });

            migrationBuilder.Sql("INSERT INTO Units (Name, CreatedAt) VALUES ('unit', datetime('now'))");

            migrationBuilder.AddColumn<int>(
                name: "UnitId",
                table: "StatisticEntries",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "HobbyUnits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HobbyId = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HobbyUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HobbyUnits_Hobbies_HobbyId",
                        column: x => x.HobbyId,
                        principalTable: "Hobbies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HobbyUnits_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "Hobbies");

            migrationBuilder.CreateIndex(
                name: "IX_StatisticEntries_UnitId",
                table: "StatisticEntries",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_HobbyUnits_HobbyId",
                table: "HobbyUnits",
                column: "HobbyId");

            migrationBuilder.CreateIndex(
                name: "IX_HobbyUnits_UnitId_HobbyId",
                table: "HobbyUnits",
                columns: new[] { "UnitId", "HobbyId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_StatisticEntries_Units_UnitId",
                table: "StatisticEntries",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StatisticEntries_Units_UnitId",
                table: "StatisticEntries");

            migrationBuilder.DropTable(
                name: "HobbyUnits");

            migrationBuilder.DropTable(
                name: "Units");

            migrationBuilder.DropIndex(
                name: "IX_StatisticEntries_UnitId",
                table: "StatisticEntries");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "StatisticEntries");

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "Hobbies",
                type: "TEXT",
                maxLength: 15,
                nullable: false,
                defaultValue: "");
        }
    }
}
