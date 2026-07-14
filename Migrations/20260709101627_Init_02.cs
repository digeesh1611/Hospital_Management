using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CogMediHospitalManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class Init_02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "PatientId", "Address", "Age", "ContactNumber", "CreatedDate", "Gender", "Name", "Status" },
                values: new object[,]
                {
                    { "P001", "", 30, "", new DateTime(2026, 7, 9, 15, 46, 26, 346, DateTimeKind.Local).AddTicks(1423), "", "John Doe", "REGISTERED" },
                    { "P002", "", 25, "", new DateTime(2026, 7, 9, 15, 46, 26, 352, DateTimeKind.Local).AddTicks(3146), "", "Jane Smith", "REGISTERED" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P001");

            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P002");
        }
    }
}
