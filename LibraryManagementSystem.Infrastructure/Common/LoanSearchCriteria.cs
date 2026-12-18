using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Infrastructure.Common;

public class LoanSearchCriteria
{
	public string? BookTitle { get; set; }
	public string? ISBN { get; set; }

	public string? UserFirstName { get; set; }
	public string? UserLastName { get; set; }
	public string? NationalCode { get; set; }

	public LoanStatus? Status { get; set; }

	public DateOnly? BorrowDateFrom { get; set; }
	public DateOnly? BorrowDateTo { get; set; }

	public DateOnly? DueDateFrom { get; set; }
	public DateOnly? DueDateTo { get; set; }
}