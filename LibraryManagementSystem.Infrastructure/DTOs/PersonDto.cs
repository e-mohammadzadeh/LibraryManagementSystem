using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.Infrastructure.ValueObjects;

namespace LibraryManagementSystem.Infrastructure.DTOs;

public class PersonDto
{
	[Required]
	public Guid Id { get; set; }

	[Required, MaxLength(100)]
	public string FirstName { get; set; } = string.Empty;

	[Required, MaxLength(100)]
	public string LastName { get; set; } = string.Empty;

	[Required, MaxLength(20)]
	public string NationalCode { get; set; } = string.Empty;

	[Required, EmailAddress]
	public Email Email { get; set; } = null!;

	[Required]
	public PhoneNumber PhoneNumber { get; set; } = null!;

	[Required]
	public DateOnly BirthDate { get; set; }

	public DateTime CreatedAt { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public Guid? UpdatedByUserId { get; set; }
}