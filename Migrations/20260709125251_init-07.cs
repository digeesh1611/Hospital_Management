using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CogMediHospitalManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class init07 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P002");

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P001",
                columns: new[] { "Address", "ContactNumber", "CreatedDate", "Gender", "Name", "Status" },
                values: new object[] { "123 Main St", "123-456-7890", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", "bhanu ", "Active" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P001",
                columns: new[] { "Address", "ContactNumber", "CreatedDate", "Gender", "Name", "Status" },
                values: new object[] { "", "", new DateTime(2026, 7, 9, 15, 57, 29, 322, DateTimeKind.Local).AddTicks(4537), "", "John Doe", "REGISTERED" });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "PatientId", "Address", "Age", "ContactNumber", "CreatedDate", "Gender", "Name", "Status" },
                values: new object[] { "P002", "", 25, "", new DateTime(2026, 7, 9, 15, 57, 29, 331, DateTimeKind.Local).AddTicks(4017), "", "Jane Smith", "REGISTERED" });
        }
    }
}
