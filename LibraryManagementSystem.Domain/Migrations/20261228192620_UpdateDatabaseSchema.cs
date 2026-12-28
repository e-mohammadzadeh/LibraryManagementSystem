using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementSystem.Domain.Migrations;

/// <inheritdoc />
public partial class _20261228192620_UpdateDatabaseSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_BookAuthors_Authors_AuthorId",
            table: "BookAuthors");

        migrationBuilder.DropForeignKey(
            name: "FK_BookAuthors_Books_BookId",
            table: "BookAuthors");

        migrationBuilder.DropForeignKey(
            name: "FK_BookTranslators_Books_BookId",
            table: "BookTranslators");

        migrationBuilder.DropForeignKey(
            name: "FK_Fines_Users_UserId",
            table: "Fines");

        migrationBuilder.DropIndex(
            name: "IX_Fines_UserId",
            table: "Fines");

        migrationBuilder.DropColumn(
            name: "Reason",
            table: "Fines");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Fines");

        migrationBuilder.DropColumn(
            name: "TranslationLanguage",
            table: "BookTranslators");

        migrationBuilder.AddColumn<string>(
            name: "ReasonCode",
            table: "Fines",
            type: "nvarchar(30)",
            maxLength: 30,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "TranslatedLanguage",
            table: "Books",
            type: "int",
            maxLength: 100,
            nullable: true);

        migrationBuilder.AddCheckConstraint(
            name: "CK_Users_MembershipExpiry_AfterOrEqual_Start",
            table: "Users",
            sql: "[MembershipExpiryDate] >= [MembershipStartDate]");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Loans_DueDate_AfterOrEqual_BorrowDate",
            table: "Loans",
            sql: "[DueDate] >= [BorrowDate]");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Loans_RenewalCount_NonNegative",
            table: "Loans",
            sql: "[RenewalCount] >= 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Loans_ReturnDate_AfterOrEqual_BorrowDate",
            table: "Loans",
            sql: "[ReturnDate] IS NULL OR [ReturnDate] >= [BorrowDate]");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Fines_Money_NonNegative",
            table: "Fines",
            sql: "[Money] >= 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Fines_OverdueDays_NonNegative",
            table: "Fines",
            sql: "[OverdueDays] >= 0");

        migrationBuilder.AddForeignKey(
            name: "FK_BookAuthors_Authors_AuthorId",
            table: "BookAuthors",
            column: "AuthorId",
            principalTable: "Authors",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_BookAuthors_Books_BookId",
            table: "BookAuthors",
            column: "BookId",
            principalTable: "Books",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_BookTranslators_Books_BookId",
            table: "BookTranslators",
            column: "BookId",
            principalTable: "Books",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_BookAuthors_Authors_AuthorId",
            table: "BookAuthors");

        migrationBuilder.DropForeignKey(
            name: "FK_BookAuthors_Books_BookId",
            table: "BookAuthors");

        migrationBuilder.DropForeignKey(
            name: "FK_BookTranslators_Books_BookId",
            table: "BookTranslators");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Users_MembershipExpiry_AfterOrEqual_Start",
            table: "Users");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Loans_DueDate_AfterOrEqual_BorrowDate",
            table: "Loans");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Loans_RenewalCount_NonNegative",
            table: "Loans");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Loans_ReturnDate_AfterOrEqual_BorrowDate",
            table: "Loans");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Fines_Money_NonNegative",
            table: "Fines");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Fines_OverdueDays_NonNegative",
            table: "Fines");

        migrationBuilder.DropColumn(
            name: "ReasonCode",
            table: "Fines");

        migrationBuilder.DropColumn(
            name: "TranslatedLanguage",
            table: "Books");

        migrationBuilder.AddColumn<string>(
            name: "Reason",
            table: "Fines",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<Guid>(
            name: "UserId",
            table: "Fines",
            type: "uniqueidentifier",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<int>(
            name: "TranslationLanguage",
            table: "BookTranslators",
            type: "int",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Fines_UserId",
            table: "Fines",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_BookAuthors_Authors_AuthorId",
            table: "BookAuthors",
            column: "AuthorId",
            principalTable: "Authors",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_BookAuthors_Books_BookId",
            table: "BookAuthors",
            column: "BookId",
            principalTable: "Books",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_BookTranslators_Books_BookId",
            table: "BookTranslators",
            column: "BookId",
            principalTable: "Books",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Fines_Users_UserId",
            table: "Fines",
            column: "UserId",
            principalTable: "Users",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}
