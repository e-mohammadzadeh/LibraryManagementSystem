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

namespace LibraryManagementSystem.Application.Repositories.EFCore;

[RegisterService(typeof(IFineRepository), ServiceLifetime.Scoped)]
public class FineRepository : IFineRepository
{
	protected readonly LibraryDbContext Context;


	public FineRepository(LibraryDbContext context) { Context = context; }


	public void Add(Fine fine)
	{
		ArgumentNullException.ThrowIfNull(fine);

		fine.Id = Guid.CreateVersion7();
		fine.CreatedAt = AppClock.Now;

		Context.Fines.Add(fine);
		Context.SaveChanges();
		Context.ChangeTracker.Clear();
	}


	public Fine? GetById(Guid id, FineFilter filter = FineFilter.Unpaid) =>
		Query(filter).FirstOrDefault(f => f.Id == id);


	public IReadOnlyList<Fine> GetAll(FineFilter filter = FineFilter.Unpaid) =>
		[.. Query(filter).OrderByDescending(f => f.CreatedAt)];


	public IReadOnlyList<Fine> GetByLoanId(Guid id, FineFilter filter = FineFilter.Unpaid) =>
		[.. Query(filter).Where(f => f.LoanId == id).OrderByDescending(f => f.CreatedAt)];


	public IReadOnlyList<Fine> GetByUserId(Guid id, FineFilter filter = FineFilter.Unpaid) =>
		[.. Query(filter).Where(f => f.Loan.UserId == id).OrderByDescending(f => f.CreatedAt)];


	public decimal GetTotalAmount(Guid userId, FineFilter filter = FineFilter.Unpaid)
	{
		var amounts = ApplyFilter(Context.Fines.AsNoTracking(), filter)
			.Where(f => f.Loan.UserId == userId)
			.Select(f => f.Money)
			.AsEnumerable();

		return amounts.Sum(m => (decimal)m);
	}


	public bool HasFines(Guid userId, FineFilter filter = FineFilter.Unpaid) =>
		ApplyFilter(Context.Fines.AsNoTracking(), filter)
			.Any(f => f.Loan.UserId == userId);


	public void Update(Fine fine)
	{
		ArgumentNullException.ThrowIfNull(fine);

		var tracked = Context.Fines.FirstOrDefault(f => f.Id == fine.Id) ??
		              throw new NotFoundException("Fine", fine.Id);

		tracked.OverdueDays = fine.OverdueDays;
		tracked.Money = fine.Money;
		tracked.Status = fine.Status;
		tracked.PaidAt = fine.PaidAt;
		tracked.ReasonCode = fine.ReasonCode;
		fine.UpdatedAt = AppClock.Now;
		tracked.UpdatedAt = fine.UpdatedAt;
		tracked.UpdatedByUserId = fine.UpdatedByUserId;

		Context.SaveChanges();
		Context.ChangeTracker.Clear();
	}


	private IQueryable<Fine> Query(FineFilter filter) =>
		ApplyFilter(Context.Fines
			.AsNoTracking()
			.Include(f => f.Loan).ThenInclude(l => l.Book)
			.Include(f => f.Loan).ThenInclude(l => l.User).ThenInclude(u => u.Person), filter);


	private static IQueryable<Fine> ApplyFilter(IQueryable<Fine> query, FineFilter filter)
	{
		return filter switch
		{
			FineFilter.Paid => query.Where(f => f.Status == FineStatus.Paid),
			FineFilter.Waived => query.Where(f => f.Status == FineStatus.Waived),
			FineFilter.Unpaid => query.Where(f => f.Status == FineStatus.Unpaid),
			FineFilter.All => query,
			_ => throw new ArgumentOutOfRangeException(nameof(filter), filter, null)
		};
	}
}