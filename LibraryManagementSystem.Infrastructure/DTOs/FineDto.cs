using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Infrastructure.DTOs;

public class FineDto
{
	[Required]
	public Guid Id { get; init; }

	[Required]
	public Guid LoanId { get; init; }

	[Required]
	public Guid UserId { get; init; }

	[Required, MaxLength(200)]
	public string UserFullName { get; init; } = string.Empty;

	[Required, MaxLength(300)]
	public string BookName { get; init; } = string.Empty;

	[Range(0, 365)]
	public int OverdueDays { get; init; }

	[Required]
	public Money Money { get; init; } = null!;

	[Required]
	public FineStatus Status { get; init; }

	[Required]
	public FineReasonCode ReasonCode { get; init; }

	public DateTime CreatedAt { get; init; }
	public DateTime? UpdatedAt { get; init; }
	public DateOnly? PaidAt { get; init; }
}