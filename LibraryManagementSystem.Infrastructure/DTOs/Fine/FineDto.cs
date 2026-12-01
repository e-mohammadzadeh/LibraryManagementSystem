using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.ValueObjects;

namespace LibraryManagementSystem.Infrastructure.DTOs.Fine;

public class FineDto
{
	public Guid Id { get; init; }
	public Guid LoanId { get; init; }
	public Guid UserId { get; init; }
	public string UserFullName { get; init; } = string.Empty;
	public string BookName { get; init; } = string.Empty;
	public int OverdueDays { get; init; }
	public Money Money { get; init; } = null!;
	public FineStatus Status { get; init; }
	public string Reason { get; init; } = string.Empty;
	public DateTime CreatedAt { get; init; }
	public DateTime? UpdatedAt { get; init; }
	public DateOnly? PaidAt { get; init; }
}