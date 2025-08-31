using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Agenda.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 30, 15, 20, 13, 410, DateTimeKind.Utc).AddTicks(3294), "$2a$11$eFNy1k5uiQ9/dMNstG1Mk.JPVb.uxJ5atwuZsuFmx/9ARMdmMvZra", new DateTime(2025, 8, 30, 15, 20, 13, 410, DateTimeKind.Utc).AddTicks(3917) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 30, 3, 0, 14, 571, DateTimeKind.Utc).AddTicks(5594), "$2a$11$F7ZQIA4eq2Hxan6hvOuIj./tX2y8Q4njMsdBaaU.VLR0wFpH4dZN2", new DateTime(2025, 8, 30, 3, 0, 14, 571, DateTimeKind.Utc).AddTicks(5900) });
        }
    }
}
