using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Domain.Rules;

public class LoanRenewalRules
{
	public static bool CanRenew(Loan loan, out string errorMessage) {
		ArgumentNullException.ThrowIfNull(loan);

		if (loan.Status != LoanStatus.Borrowed || loan.ReturnDate.HasValue)
		{
			errorMessage = "Only borrowed loans can be renewed.";
			return false;
		}

		var today = DateOnly.FromDateTime(DateTime.UtcNow);

		if (loan.DueDate < today)
		{
			errorMessage = "Overdue loans cannot be renewed. Please return the book and pay any applicable fine.";
			return false;
		}

		if (loan.RenewalCount >= ValidationConstants.MaxRenewals)
		{
			errorMessage = "This loan has already reached the maximum number of renewals.";
			return false;
		}

		errorMessage = string.Empty;
		return true;
	}
}