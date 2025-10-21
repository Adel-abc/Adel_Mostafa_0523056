using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Adel_Mostafa_0523056.Migrations
{
    /// <inheritdoc />
    public partial class frist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "coaches",
                columns: new[] { "ID", "ExperienceYears", "Name", "Specialization" },
                values: new object[,]
                {
                    { 1, 14, "Ahmed", "Football" },
                    { 2, 20, "Hossam", "Football" },
                    { 3, 10, "Mohamed", "Basketball" },
                    { 4, 3, "Yasser", "Volly" },
                    { 5, 8, "Mohamed", "Basketball" }
                });

            migrationBuilder.InsertData(
                table: "competitions",
                columns: new[] { "ID", "Location", "Title", "_Date" },
                values: new object[] { 1, "Cairo", "Local", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "teams",
                columns: new[] { "ID", "City", "CoachID", "Name" },
                values: new object[,]
                {
                    { 1, "Cairo", 1, "Team one" },
                    { 2, "Giza", 2, "Team Two" },
                    { 3, "Alex", 3, "Team Three" }
                });

            migrationBuilder.InsertData(
                table: "players",
                columns: new[] { "ID", "Age", "FullName", "Position", "TeamID" },
                values: new object[,]
                {
                    { 1, 37, "Mohamed Salah", "Right Wing", 1 },
                    { 2, 31, "Mohamed El-Neny", "Attacker", 1 },
                    { 3, 31, "Ziad", "Attacker", 2 },
                    { 4, 20, "Adel Mostafa", "Player", 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "coaches",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "coaches",
                keyColumn: "ID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "competitions",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "players",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "players",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "players",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "players",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "teams",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "teams",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "teams",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "coaches",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "coaches",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "coaches",
                keyColumn: "ID",
                keyValue: 3);
        }
    }
}
