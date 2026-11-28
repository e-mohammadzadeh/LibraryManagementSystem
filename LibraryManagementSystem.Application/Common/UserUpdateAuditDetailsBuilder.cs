using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.DTOs.Users;

namespace LibraryManagementSystem.Application.Common;

public class UserUpdateAuditDetailsBuilder
{
	private readonly IRoleRepository _roleRepository;

	public UserUpdateAuditDetailsBuilder(IRoleRepository roleRepository)
	{
		_roleRepository = roleRepository;
	}

	public string? BuildUserUpdateAuditDetails(User user, UserDto dto)
	{
		var changes = new List<string>();

		if (dto.FirstName != user.Person.FirstName)
			changes.Add($"Changed first name from '{user.Person.FirstName}' to '{dto.FirstName}'.");

		if (dto.LastName != user.Person.LastName)
			changes.Add($"Changed last name from '{user.Person.LastName}' to '{dto.LastName}'.");

		if (dto.NationalCode != user.Person.NationalCode)
			changes.Add($"Changed national code from '{user.Person.NationalCode}' to '{dto.NationalCode}'.");

		if (dto.Email != user.Person.Email)
			changes.Add($"Changed email from '{user.Person.Email}' to '{dto.Email}'.");

		if (dto.PhoneNumber != user.Person.PhoneNumber)
			changes.Add($"Changed phone number from '{user.Person.PhoneNumber}' to '{dto.PhoneNumber}'.");

		if (dto.BirthDate != user.Person.BirthDate)
			changes.Add($"Changed birth date from '{user.Person.BirthDate:yyyy-MM-dd}' to '{dto.BirthDate:yyyy-MM-dd}'.");

		var roleName = _roleRepository.GetById(user.Id)?.Name;
		if (roleName != dto.RoleName)
			changes.Add($"Changed roles from '{roleName}' to '{dto.RoleName}'.");

		return changes.Count > 0 ? string.Join(" ", changes) : null;
	}
}