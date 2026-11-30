using System.Linq.Expressions;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Enums.Filters;

namespace LibraryManagementSystem.Domain.Interfaces;

public interface ILoanRepository
{
	void Add(Loan loan);
	Loan? GetById(Guid id, LoanFilter filter);
	IReadOnlyList<Loan> GetAll(LoanFilter filter);
	IReadOnlyList<Loan> GetByUserId(Guid userId, LoanFilter filter);
	IReadOnlyList<Loan> GetByBookId(Guid bookId, LoanFilter filter);
	IReadOnlyList<Loan> GetByBookAndUser(Guid bookId, Guid userId, LoanFilter filter);
	IReadOnlyList<Loan> Search(Expression<Func<Loan, bool>> predicate, Guid? userId, LoanFilter filter);
	void Update(Loan loan);
}