using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HobbyStat.Migrations
{
    /// <inheritdoc />
    public partial class AddLastEditDateToHobby : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "MoodRating",
                table: "StatisticEntries",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastEditDate",
                table: "Hobbies",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastEditDate",
                table: "Hobbies");

            migrationBuilder.AlterColumn<int>(
                name: "MoodRating",
                table: "StatisticEntries",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);
        }
    }
}
