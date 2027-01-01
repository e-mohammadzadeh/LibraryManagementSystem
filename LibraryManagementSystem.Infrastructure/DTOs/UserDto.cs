using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Infrastructure.DTOs;

public class UserDto
{
	[Required]
	public Guid Id { get; init; }

	[Required]
	public Guid PersonId { get; init; }

	[Required, MaxLength(100)]
	public string FirstName { get; set; } = null!;

	[Required, MaxLength(100)]
	public string LastName { get; set; } = null!;

	public string FullName => $"{FirstName} {LastName}";

	[Required, MaxLength(20)]
	public string NationalCode { get; set; } = null!;

	[Required, EmailAddress]
	public Email Email { get; set; } = null!;

	[Required]
	public PhoneNumber PhoneNumber { get; set; } = null!;

	[Required]
	public DateOnly BirthDate { get; set; }

	[Required]
	public LibraryUserRole RoleName { get; set; }

	public DateOnly MembershipStartDate { get; init; }
	public DateOnly MembershipExpiryDate { get; init; }

	[MinLength(6)]
	public string Password { get; init; } = null!;

	public bool ShouldRemove { get; init; }
	public bool IsActive { get; init; }
	public bool IsRemoved { get; init; }
	public DateTime CreatedAt { get; init; }
	public DateTime? UpdatedAt { get; init; }
	public DateTime? LastLoginDate { get; init; }



	public UserDto Clone()
	{
		return new UserDto
		{
			Id = Id,
			PersonId = PersonId,
			FirstName = FirstName,
			LastName = LastName,
			NationalCode = NationalCode,
			Email = Email,
			PhoneNumber = PhoneNumber,
			BirthDate = BirthDate,
			RoleName = RoleName,
			MembershipStartDate = MembershipStartDate,
			MembershipExpiryDate = MembershipExpiryDate,
			ShouldRemove = ShouldRemove,
			IsActive = IsActive,
			IsRemoved = IsRemoved,
			CreatedAt = CreatedAt,
			UpdatedAt = UpdatedAt,
			LastLoginDate = LastLoginDate
		};
	}
}