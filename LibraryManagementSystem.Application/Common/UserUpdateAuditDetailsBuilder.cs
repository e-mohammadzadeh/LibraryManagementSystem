using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs.Users;

namespace LibraryManagementSystem.Application.Common;

public class UserUpdateAuditDetailsBuilder
{
	private readonly IRoleRepository _roleRepository;

	public UserUpdateAuditDetailsBuilder(IRoleRepository roleRepository) { _roleRepository = roleRepository; }


	public static string? Build(User user, UserDto dto, string? oldRoleName)
	{
		var changes = new List<string>();

		AddIfChanged(changes, "first name", user.Person.FirstName, dto.FirstName);
		AddIfChanged(changes, "last name", user.Person.LastName, dto.LastName);
		AddIfChanged(changes, "national code", user.Person.NationalCode, dto.NationalCode, sensitive: true);
		AddIfChanged(changes, "email", user.Person.Email.Value, dto.Email, sensitive: true);
		AddIfChanged(changes, "phone number", user.Person.PhoneNumber.Value, dto.PhoneNumber, sensitive: true);
		AddIfChanged(changes, "birth date", user.Person.BirthDate.ToString(ValidationConstants.DateFormat),
			dto.BirthDate.ToString(ValidationConstants.DateFormat));
		AddIfChanged(changes, "role", oldRoleName, dto.RoleName.ToString());

		return changes.Count > 0 ? string.Join(" ", changes) : null;
	}


	private static void AddIfChanged(List<string> changes, string field, string? oldValue, string? newValue,
		bool sensitive = false)
	{
		if (oldValue == newValue) return;

		changes.Add(sensitive
			? $"Changed {field}."
			: $"Changed {field} from '{oldValue}' to '{newValue}'.");
	}
}