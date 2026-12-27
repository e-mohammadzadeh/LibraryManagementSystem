using LibraryManagementSystem.Infrastructure.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Infrastructure.DTOs;

public class AuthUserDto
{
	[Required]
	public Guid Id { get; init; }

	[Required, MaxLength(200)]
	public string FullName { get; init; } = null!;

	[Required, EmailAddress, StringLength(320)]
	public string Email { get; init; } = null!;

	[Required]
	public LibraryUserRole RoleName { get; init; }

	public IReadOnlySet<Permission> Permissions { get; init; } = new HashSet<Permission>();
	public bool IsActive { get; init; }
	public DateOnly MembershipExpiryDate { get; init; }
	public bool ShouldRemove { get; init; }

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public DateTime? LastLoginDate { get; init; }
}