using System.Text.RegularExpressions;
using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Infrastructure.ValueObjects;

public sealed record PhoneNumber
{
	private static readonly Regex Pattern =
		new(@"^\+?[0-9]{7,15}$", RegexOptions.Compiled, TimeSpan.FromMilliseconds(100));

	public string Value { get; }
	private PhoneNumber(string value) => Value = value;


	public static PhoneNumber Create(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
			throw new ValidationException("Phone Number", "Phone number cannot be empty.");

		var normalized = new string(value.Where(c => !char.IsWhiteSpace(c) && c is not ('-' or '(' or ')')).ToArray());
		if (!Pattern.IsMatch(normalized))
			throw new ValidationException("Phone Number", "Phone number format is invalid.");

		return new PhoneNumber(normalized);
	}


	public override string ToString() => Value;
	public static implicit operator string(PhoneNumber phone) => phone.Value;
}