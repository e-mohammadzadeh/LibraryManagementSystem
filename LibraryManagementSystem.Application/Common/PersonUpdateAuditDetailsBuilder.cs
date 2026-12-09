using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.DTOs.Contributor;
using LibraryManagementSystem.Infrastructure.Common;

namespace LibraryManagementSystem.Application.Common;

public static class PersonUpdateAuditDetailsBuilder
{
	public static string? Build(Person person, ContributorDto dto)
	{
		var changes = new List<string>();

		AddIfChanged(changes, "first name", person.FirstName, dto.FirstName);
		AddIfChanged(changes, "last name", person.LastName, dto.LastName);
		AddIfChanged(changes, "national code", person.NationalCode, dto.NationalCode, sensitive: true);
		AddIfChanged(changes, "email", person.Email, dto.Email, sensitive: true);
		AddIfChanged(changes, "phone number", person.PhoneNumber, dto.PhoneNumber, sensitive: true);
		AddIfChanged(changes, "birth date", person.BirthDate.ToString(ValidationConstants.DateFormat),
			dto.BirthDate.ToString(ValidationConstants.DateFormat));

		return changes.Count > 0 ? string.Join(" ", changes) : null;
	}


	private static void AddIfChanged(List<string> changes, string field, string? oldValue, string? newValue,
		bool sensitive = false)
	{
		if (oldValue == newValue)
			return;

		changes.Add(sensitive
			? $"Changed {field}."
			: $"Changed {field} from '{oldValue}' to '{newValue}'.");
	}
}