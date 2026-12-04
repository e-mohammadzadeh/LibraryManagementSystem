using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementSystem.Domain.Migrations;

/// <inheritdoc />
public partial class _20261204115854_BookTranslatorDeleteBehavior : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_BookTranslators_Translators_TranslatorId",
            table: "BookTranslators");

        migrationBuilder.AddForeignKey(
            name: "FK_BookTranslators_Translators_TranslatorId",
            table: "BookTranslators",
            column: "TranslatorId",
            principalTable: "Translators",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_BookTranslators_Translators_TranslatorId",
            table: "BookTranslators");

        migrationBuilder.AddForeignKey(
            name: "FK_BookTranslators_Translators_TranslatorId",
            table: "BookTranslators",
            column: "TranslatorId",
            principalTable: "Translators",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
