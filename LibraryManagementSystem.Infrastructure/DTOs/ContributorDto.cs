using LibraryManagementSystem.Infrastructure.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Infrastructure.DTOs;

public class ContributorDto
{
	[Required]
	public Guid Id { get; init; }

	[Required]
	public Guid PersonId { get; init; }

	[Required, MaxLength(100)]
	public string FirstName { get; set; } = null!;

	[Required, MaxLength(100)]
	public string LastName { get; set; } = null!;

	[Required, MaxLength(20)]
	public string NationalCode { get; set; } = null!;

	[Required, EmailAddress]
	public Email Email { get; set; } = null!;

	[Required]
	public PhoneNumber PhoneNumber { get; set; } = null!;

	[Required]
	public DateOnly BirthDate { get; set; }

	public DateOnly? DeathDate { get; set; }
	public int BookCount { get; set; }

	[MaxLength(2000)]
	public string? Biography { get; set; }

	public DateTime CreatedAt { get; init; }
	public DateTime? UpdatedAt { get; init; }


	public ContributorDto Clone()
	{
		return new ContributorDto
		{
			Id = Id,
			PersonId = PersonId,
			FirstName = FirstName,
			LastName = LastName,
			NationalCode = NationalCode,
			Email = Email,
			PhoneNumber = PhoneNumber,
			BirthDate = BirthDate,
			DeathDate = DeathDate,
			Biography = Biography,
			CreatedAt = CreatedAt,
			UpdatedAt = UpdatedAt
		};
	}
}