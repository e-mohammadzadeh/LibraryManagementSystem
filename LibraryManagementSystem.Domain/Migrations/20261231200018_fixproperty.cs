using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementSystem.Domain.Migrations;

/// <inheritdoc />
public partial class _20261231200018_fixproperty : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "UpdatedAt",
            table: "Translators");

        migrationBuilder.DropColumn(
            name: "UpdatedByUserId",
            table: "Translators");

        migrationBuilder.DropColumn(
            name: "UpdatedAt",
            table: "Authors");

        migrationBuilder.DropColumn(
            name: "UpdatedByUserId",
            table: "Authors");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "UpdatedAt",
            table: "Translators",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedByUserId",
            table: "Translators",
            type: "uniqueidentifier",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "UpdatedAt",
            table: "Authors",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "UpdatedByUserId",
            table: "Authors",
            type: "uniqueidentifier",
            nullable: true);
    }
}
