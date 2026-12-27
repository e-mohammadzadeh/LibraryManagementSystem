using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Infrastructure.DTOs;

public class LoanDto
{
	[Required]
	public Guid Id { get; init; }

	[Required, MaxLength(300)]
	public string BookName { get; init; } = null!;

	[Required]
	public Guid BookId { get; init; }

	[Required, MaxLength(15)]
	public string BookISBN { get; init; } = null!;

	[Required, MaxLength(200)]
	public string UserName { get; init; } = null!;

	[Required]
	public Guid UserId { get; init; }

	[Required, MaxLength(20)]
	public string UserNationalCode { get; init; } = null!;

	[Required]
	public DateOnly BorrowDate { get; init; }

	[Required]
	public DateOnly DueDate { get; init; }

	public DateOnly? ReturnDate { get; init; }

	[Required]
	public LoanStatus Status { get; init; }

	[Range(0, 3)]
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