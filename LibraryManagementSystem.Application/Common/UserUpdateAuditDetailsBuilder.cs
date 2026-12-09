using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.DTOs.Users;

namespace LibraryManagementSystem.Application.Common;

public static class UserUpdateAuditDetailsBuilder
{
	public static string? Build(User user, UserDto dto) =>
		PersonUpdateAuditDetailsBuilder.Collect(new AuditChangeList(), user.Person, dto.FirstName, dto.LastName,
				dto.NationalCode, dto.Email, dto.PhoneNumber, dto.BirthDate)
			.Field("role", user.Role.Name, dto.RoleName)
			.Build();
}