using System.Text.RegularExpressions;
using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Infrastructure.ValueObjects;

public sealed record Email
{
	public const int MaxLength = 254;

	private static readonly Regex Pattern =
		new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled, TimeSpan.FromMilliseconds(100));

	public string Value { get; }
	private Email(string value) => Value = value;


	public static Email Create(string value)
	{
		if (string.IsNullOrWhiteSpace(value)) throw new ValidationException("Email", "Email cannot be empty.");

		var normalized = value.Trim().ToLowerInvariant();
		if (normalized.Length > MaxLength)
			throw new ValidationException("Email", $"Email cannot be longer than {MaxLength} characters.");
		if (!Pattern.IsMatch(normalized)) throw new ValidationException("Email", "Email format is invalid.");

		return new Email(normalized);
	}


	public override string ToString() => Value;
	public static implicit operator string(Email email) => email.Value;
}