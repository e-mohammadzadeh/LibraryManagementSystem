using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Infrastructure.DTOs.Loans;

public class LoanDto
{
	public Guid Id { get; init; }
	public string BookName { get; init; } = null!;
	public Guid BookId { get; init; }
	public string BookISBN { get; init; } = null!;
	public string UserName { get; init; } = null!;
	public Guid UserId { get; init; }
	public string UserNationalCode { get; init; } = null!;
	public DateOnly BorrowDate { get; init; }
	public DateOnly DueDate { get; init; }
	public DateOnly? ReturnDate { get; init; }
	public LoanStatus Status { get; init; }
	public int RenewalCount { get; init; }
	public int OverdueDays
	{
		get
		{
			var endDate = ReturnDate ?? AppClock.Today;
			return endDate > DueDate ? endDate.DayNumber - DueDate.DayNumber : 0;
		}
	}


	public DateTime CreatedAt { get; init; }
	public DateTime? UpdatedAt { get; init; }
}