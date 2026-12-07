namespace LibraryManagementSystem.Infrastructure.Enums.Filters;

public enum LoanFilter
{
	All,      // All loans (including removed)
	Active,   // Only active loans (not removed) – default
	Overdue,  // Only overdue loans
	Returned, // Only returned loans
}