using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Infrastructure.DTOs;

public class RoleDto
{
	[Required]
	public Guid Id { get; init; }

	[Required]
	public LibraryUserRole Name { get; init; }
}