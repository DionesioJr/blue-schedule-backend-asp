using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Agenda.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "IsActive", "Name", "PasswordHash", "Photo", "UpdatedAt", "Uuid" },
                values: new object[] { 1, new DateTime(2025, 8, 30, 3, 0, 14, 571, DateTimeKind.Utc).AddTicks(5594), "admin@blueagenda.com.br", true, "Administrator", "$2a$11$F7ZQIA4eq2Hxan6hvOuIj./tX2y8Q4njMsdBaaU.VLR0wFpH4dZN2", null, new DateTime(2025, 8, 30, 3, 0, 14, 571, DateTimeKind.Utc).AddTicks(5900), new Guid("00000000-0000-0000-0000-000000000001") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
