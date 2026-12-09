using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Infrastructure.DTOs;

public class RoleDto
{
	public Guid Id { get; init; }
	public LibraryUserRole Name { get; init; }
}