using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementSystem.Domain.Migrations;

/// <inheritdoc />
public partial class _20261229201937_auditlog : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_AuditLogs_Users_PerformedByUserId",
            table: "AuditLogs");

        migrationBuilder.AddForeignKey(
            name: "FK_AuditLogs_Users_PerformedByUserId",
            table: "AuditLogs",
            column: "PerformedByUserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_AuditLogs_Users_PerformedByUserId",
            table: "AuditLogs");

        migrationBuilder.AddForeignKey(
            name: "FK_AuditLogs_Users_PerformedByUserId",
            table: "AuditLogs",
            column: "PerformedByUserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }
}
