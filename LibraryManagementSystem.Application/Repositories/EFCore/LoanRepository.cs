using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Persistence;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace LibraryManagementSystem.Application.Repositories.EFCore;

[RegisterService(typeof(ILoanRepository), ServiceLifetime.Scoped)]
public class LoanRepository : ILoanRepository
{
	protected readonly LibraryDbContext Context;


	public LoanRepository(LibraryDbContext context) { Context = context; }


	public void Add(Loan loan)
	{
		ArgumentNullException.ThrowIfNull(loan);

		loan.Id = Guid.CreateVersion7();
		loan.CreatedAt = AppClock.Now;

		Context.Entry(loan).State = EntityState.Added;
		Context.SaveChanges();
	}


	public Loan? GetById(Guid id, LoanFilter filter = LoanFilter.Active) =>
		Query(filter).FirstOrDefault(l => l.Id == id);


	public IReadOnlyList<Loan> GetAll(LoanFilter filter = LoanFilter.Active) =>
		[.. Query(filter).OrderByDescending(l => l.CreatedAt)];


	public IReadOnlyList<Loan> GetByUserId(Guid userId, LoanFilter filter = LoanFilter.Active) =>
		[.. Query(filter).Where(l => l.UserId == userId).OrderByDescending(l => l.CreatedAt)];


	public IReadOnlyList<Loan> GetByBookId(Guid bookId, LoanFilter filter = LoanFilter.Active) =>
		[.. Query(filter).Where(l => l.BookId == bookId).OrderByDescending(l => l.CreatedAt)];


	public IReadOnlyList<Loan> GetByBookAndUser(Guid bookId, Guid userId, LoanFilter filter = LoanFilter.Active) =>
		[.. Query(filter).Where(l => l.BookId == bookId && l.UserId == userId).OrderByDescending(l => l.CreatedAt)];


	public IReadOnlyList<Loan> Search(Expression<Func<Loan, bool>> predicate, Guid? userId,
		LoanFilter filter = LoanFilter.Active) {
		ArgumentNullException.ThrowIfNull(predicate);

		var query = Query(filter);
		if (userId.HasValue)
			query = query.Where(l => l.UserId == userId.Value);

		return [.. query.Where(predicate).OrderByDescending(l => l.CreatedAt)];
	}


	public void Update(Loan loan)
	{
		ArgumentNullException.ThrowIfNull(loan);

		var tracked = Context.Loans.FirstOrDefault(l => l.Id == loan.Id) ??
		              throw new NotFoundException("Loan", loan.Id);

		tracked.DueDate = loan.DueDate;
		tracked.ReturnDate = loan.ReturnDate;
		tracked.Status = loan.Status;
		tracked.RenewalCount = loan.RenewalCount;
		tracked.UpdatedAt = AppClock.Now;
		tracked.UpdatedByUserId = loan.UpdatedByUserId;

		Context.SaveChanges();
		Context.ChangeTracker.Clear();
	}


	private IQueryable<Loan> Query(LoanFilter filter) =>
		ApplyFilter(Context.Loans
			.AsNoTracking()
			.Include(l => l.Book)
			.Include(l => l.User).ThenInclude(u => u.Person)
			.Include(l => l.User).ThenInclude(u => u.Role), filter);


	private static IQueryable<Loan> ApplyFilter(IQueryable<Loan> query, LoanFilter filter)
	{
		return filter switch
		{
			LoanFilter.All => query,
			LoanFilter.Active => query.Where(l => l.Status == LoanStatus.Borrowed && l.ReturnDate == null),
			LoanFilter.Overdue => query.Where(l =>
				l.Status == LoanStatus.Borrowed && l.ReturnDate == null && l.DueDate < AppClock.Today),
			LoanFilter.Returned => query.Where(l => l.ReturnDate != null),
			_ => throw new ArgumentOutOfRangeException(nameof(filter), filter, null)
		};
	}
}