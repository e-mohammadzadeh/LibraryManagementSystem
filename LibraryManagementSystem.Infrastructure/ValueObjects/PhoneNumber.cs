using System.Text.RegularExpressions;
using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Infrastructure.ValueObjects;

public sealed record PhoneNumber
{
	public string Value { get; }
	private PhoneNumber(string value) => Value = value;


	public static PhoneNumber Create(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
			throw new ValidationException("Phone Number", "Phone number cannot be empty.");
		return !Regex.IsMatch(value, @"^\+?[0-9]{7,15}$")
			? throw new ValidationException("Phone Number", "Phone number format is invalid.")
			: new PhoneNumber(value.Trim());
	}


	public override string ToString() => Value;
	public static implicit operator string(PhoneNumber phone) => phone.Value;
}