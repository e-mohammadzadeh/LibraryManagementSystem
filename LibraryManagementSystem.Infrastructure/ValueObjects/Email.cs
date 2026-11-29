using System.Text.RegularExpressions;
using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Infrastructure.ValueObjects;

public sealed record Email
{
	public string Value { get; }
	private Email(string value) => Value = value;


	public static Email Create(string value)
	{
		if (string.IsNullOrWhiteSpace(value)) throw new ValidationException("Email", "Email cannot be empty.");
		return !Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")
			? throw new ValidationException("Email", "Email format is invalid.")
			: new Email(value.Trim().ToLowerInvariant());
	}


	public override string ToString() => Value;
	public static implicit operator string(Email email) => email.Value;
}