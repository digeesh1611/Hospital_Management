using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CogMediHospitalManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class init04 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P001",
                column: "CreatedDate",
                value: new DateTime(2026, 7, 9, 15, 50, 46, 603, DateTimeKind.Local).AddTicks(4704));

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P002",
                column: "CreatedDate",
                value: new DateTime(2026, 7, 9, 15, 50, 46, 612, DateTimeKind.Local).AddTicks(7325));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P001",
                column: "CreatedDate",
                value: new DateTime(2026, 7, 9, 15, 46, 26, 346, DateTimeKind.Local).AddTicks(1423));

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: "P002",
                column: "CreatedDate",
                value: new DateTime(2026, 7, 9, 15, 46, 26, 352, DateTimeKind.Local).AddTicks(3146));
        }
    }
}
