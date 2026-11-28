namespace LibraryManagementSystem.Domain.Exceptions;

public class LoanNotFoundException : NotFoundException
{
	public LoanNotFoundException(Guid loanId) : base("Loan", loanId) { }
}