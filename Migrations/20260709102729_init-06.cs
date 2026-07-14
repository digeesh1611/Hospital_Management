using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CogMediHospitalManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class init06 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P001",
                column: "CreatedDate",
                value: new DateTime(2026, 7, 9, 15, 57, 29, 322, DateTimeKind.Local).AddTicks(4537));

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P002",
                column: "CreatedDate",
                value: new DateTime(2026, 7, 9, 15, 57, 29, 331, DateTimeKind.Local).AddTicks(4017));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P001",
                column: "CreatedDate",
                value: new DateTime(2026, 7, 9, 15, 53, 2, 766, DateTimeKind.Local).AddTicks(1624));

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P002",
                column: "CreatedDate",
                value: new DateTime(2026, 7, 9, 15, 53, 2, 774, DateTimeKind.Local).AddTicks(9648));
        }
    }
}
