using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums.Filters;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface ILoanManagementService
{
	ServiceResult<LoanDto> BorrowBook(LoanDto dto, ICurrentUserSession session);
	ServiceResult<LoanDto> ReturnBook(Guid loanId, ICurrentUserSession session);
	ServiceResult<LoanDto> RenewLoan(LoanDto dto, ICurrentUserSession session);
	IReadOnlyList<LoanDto> GetAllLoans(ICurrentUserSession session, LoanFilter filter);
	IReadOnlyList<LoanDto> GetMyLoans(ICurrentUserSession session, LoanFilter filter);
	IReadOnlyList<LoanDto> GetLoansByUser(Guid userId, ICurrentUserSession session, LoanFilter filter);
	IReadOnlyList<LoanDto> GetLoanByBook(Guid bookId, ICurrentUserSession session, LoanFilter filter);


	IReadOnlyList<LoanDto> SearchLoan(LoanSearchCriteria criteria, ICurrentUserSession session,
		LoanFilter filter);
	IReadOnlyList<LoanDto> GetOwnLoansByBook(Guid bookId, ICurrentUserSession session);
}