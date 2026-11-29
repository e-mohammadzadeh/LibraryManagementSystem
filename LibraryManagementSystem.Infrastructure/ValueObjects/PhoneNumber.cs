using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Exceptions;
using System.Text.RegularExpressions;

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

		var normalized = new string(TextNormalizer.ToLatinDigits(value)
			.Where(c => !char.IsWhiteSpace(c) && c is not ('-' or '(' or ')')).ToArray());

		normalized = ToLocalIranianFormat(normalized);

		if (!Pattern.IsMatch(normalized))
			throw new ValidationException("Phone Number", "Phone number format is invalid.");
		return new PhoneNumber(normalized);
	}


	public override string ToString() => Value;
	public static implicit operator string(PhoneNumber phone) => phone.Value;


	private static string ToLocalIranianFormat(string number)
	{
		var rest = number.StartsWith("+98", StringComparison.Ordinal) ? number[3..]
			: number.StartsWith("0098", StringComparison.Ordinal) ? number[4..]
			: null;

		return rest is { Length: 10 } && rest[0] == '9' ? "0" + rest : number;
	}
}