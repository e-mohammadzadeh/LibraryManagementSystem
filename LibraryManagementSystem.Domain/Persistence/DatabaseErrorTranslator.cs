using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Exceptions;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;

namespace LibraryManagementSystem.Domain.Persistence;

public static class DatabaseErrorTranslator
{
	private static readonly (string Index, string Field, string Message)[] UniqueRules =
	[
		("IX_People_NationalCode", "NationalCode", Messages.DuplicateNationalCodeMessage),
		("IX_People_Email", "Email", Messages.DuplicateEmailMessage),
		("IX_People_PhoneNumber", "PhoneNumber", Messages.DuplicatePhoneNumberMessage),
		("IX_Books_ISBN", "ISBN", Messages.DuplicateBooksNotAllowedByISBN),
		("IX_Authors_PersonId", "Author", "This person already has an author role."),
		("IX_Translators_PersonId", "Translator", "This person already has a translator role."),
		("IX_Users_PersonId", "User", "This person already has a user account.")
	];

	private static readonly HashSet<int> ConnectionErrors =
		[-1, 2, 53, 233, 4060, 10053, 10054, 10060, 18456, 40197, 40501, 40613];


	public static bool IsTranslatable(SqlException sql) =>
		sql.Number is 2601 or 2627 or 547 or 515 or 2628 or 8152 or 1205 or -2 || ConnectionErrors.Contains(sql.Number);


	public static AppException Translate(SqlException sql, Exception original)
	{
		switch (sql.Number)
		{
			case 2601 or 2627:
				foreach (var (index, field, message) in UniqueRules)
					if (sql.Message.Contains($"'{index}'", StringComparison.OrdinalIgnoreCase))
						return new DuplicateValueException(field, message, original);
				return new DuplicateValueException("Unknown", "A record with the same unique value already exists.",
					original);

			case 547:
				return new ReferencedRecordException(
					sql.Message.Contains("DELETE", StringComparison.OrdinalIgnoreCase)
						? "This record is still in use by other records and cannot be removed."
						: "A related record does not exist, so the change cannot be saved.", original);

			case 515:
			{
				var column = Regex.Match(sql.Message, @"column '([^']+)'").Groups[1].Value;
				return new ValidationException(column.Length > 0 ? column : "Unknown", "A required value is missing.", original);
			}

			case 2628 or 8152:
				return new ValidationException("Unknown", "One of the entered values is too long.", original);

			case 1205:
				return new DatabaseUnavailableException("The database is busy. Please try again.", original);

			case -2:
				return new DatabaseUnavailableException("The database took too long to respond. Please try again.",
					original);

			default:
				return new DatabaseUnavailableException(
					"The database is not reachable right now. Check the connection and try again.", original);
		}
	}
}