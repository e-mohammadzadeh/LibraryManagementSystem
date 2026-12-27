using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Exceptions;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Rules;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Exceptions;
using LibraryManagementSystem.Infrastructure.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;

namespace LibraryManagementSystem.Application.Services;

[RegisterService(typeof(ILoanManagementService), ServiceLifetime.Scoped)]
public class LoanManagementService : ILoanManagementService
{
	private readonly ILoanRepository _loanRepository;
	private readonly IUserRepository _userRepository;
	private readonly IBookRepository _bookRepository;
	private readonly IFineRepository _fineRepository;
	private readonly IFineManagementService _fineManagementService;
	private readonly IUserAutoRemovalService _userAutoRemovalService;
	private readonly IAuditLogManagementService _auditLog;
	private readonly IAuthorizationService _authorization;
	private readonly IUnitOfWork _unitOfWork;


	public LoanManagementService(ILoanRepository loanRepository, IUserRepository userRepository,
		IBookRepository bookRepository, IFineRepository fineRepository, IFineManagementService fineManagementService,
		IUserAutoRemovalService userAutoRemovalService, IAuditLogManagementService auditLog,
		IAuthorizationService authorization, IUnitOfWork unitOfWork)
	{
		_loanRepository = loanRepository;
		_userRepository = userRepository;
		_bookRepository = bookRepository;
		_fineRepository = fineRepository;
		_fineManagementService = fineManagementService;
		_userAutoRemovalService = userAutoRemovalService;
		_auditLog = auditLog;
		_authorization = authorization;
		_unitOfWork = unitOfWork;
	}


	public ServiceResult<LoanDto> BorrowBook(LoanDto dto, ICurrentUserSession session)
	{
		if (session.IsMember && session.CurrentUser.Id != dto.UserId)
			return ServiceResult<LoanDto>.Fail(Messages.BorrowBookForYourself);

		var user = _userRepository.GetById(dto.UserId, EntityFilter.Active);
		if (user is null) return ServiceResult<LoanDto>.Fail(Messages.NotUserMatched);

		if (!user.IsActive) return ServiceResult<LoanDto>.Fail(Messages.MembershipExpired);

		if (user.ShouldRemove)
			return ServiceResult<LoanDto>.Fail(string.Format(Messages.FlaggedForRemoval, "Borrowing"));

		if (_fineRepository.HasFines(dto.UserId, FineFilter.Unpaid))
			return ServiceResult<LoanDto>.Fail(Messages.BorrowFailedForFine);

		if (CountLoans(dto.UserId, LoanFilter.Active) >= ValidationConstants.MaxActiveLoansPerUser)
			return ServiceResult<LoanDto>.Fail(Messages.MaximumLoansReached);

		if (_loanRepository.GetByUserId(dto.UserId, LoanFilter.Overdue).Count > 0)
			return ServiceResult<LoanDto>.Fail(Messages.BorrowBlockedDueToOverdue);

		var book = _bookRepository.GetById(dto.BookId, EntityFilter.Active);
		if (book is null) return ServiceResult<LoanDto>.Fail(Messages.NotBookMatched);

		if (book.AvailableCopies <= 0) return ServiceResult<LoanDto>.Fail(Messages.NotEnoughCopiesAvailable);

		if (_loanRepository.GetByBookAndUser(dto.BookId, dto.UserId, LoanFilter.Active).Count > 0)
			return ServiceResult<LoanDto>.Fail(Messages.BookAlreadyBorrowed);

		var today = AppClock.Today;
		var loan = new Loan
		{
			BookId = book.Id,
			UserId = user.Id,
			BorrowDate = today,
			DueDate = today.AddDays(ValidationConstants.LoanPeriodDays),
			ReturnDate = null,
			Status = LoanStatus.Borrowed,
			RenewalCount = 0
		};

		using var tx = _unitOfWork.Begin();

		if (!_bookRepository.TryTakeCopy(book.Id))
			return ServiceResult<LoanDto>.Fail(Messages.NotEnoughCopiesAvailable);

		_loanRepository.Add(loan);
		_auditLog.Record(AuditAction.LoanBorrowed, "Loan", loan.Id, "Loan borrowed.");

		tx.Commit();
		var saved = _loanRepository.GetById(loan.Id, LoanFilter.All) ?? throw new NotFoundException("Loan", loan.Id);
		return ServiceResult<LoanDto>.Ok(saved.ToDto(), Messages.BorrowedSuccessfully);
	}


	public ServiceResult<LoanDto> ReturnBook(Guid loanId, ICurrentUserSession session)
	{
		var loan = _loanRepository.GetById(loanId, LoanFilter.Active);
		if (loan is null) return ServiceResult<LoanDto>.Fail(Messages.ActiveLoanNotFound);

		if (session.IsMember && session.CurrentUser.Id != loan.UserId)
			return ServiceResult<LoanDto>.Fail(Messages.ReturnOwnLoans);

		using var tx = _unitOfWork.Begin();

		loan.ReturnDate = AppClock.Today;
		loan.Status = LoanStatus.Returned;
		loan.UpdatedByUserId = session.CurrentUser.Id;

		_loanRepository.Update(loan);

		if (!_bookRepository.TryReturnCopy(loan.BookId))
			throw new DomainException("The book's stock is inconsistent: all copies are already in the library.");

		_auditLog.Record(AuditAction.LoanReturned, "Loan", loanId, "Loan returned.");

		string? fineNote = null;
		if (loan.ReturnDate > loan.DueDate)
		{
			var fineResult = _fineManagementService.CreateFineForLoan(loanId);
			if (fineResult.IsFailure) return ServiceResult<LoanDto>.Fail(fineResult.Message!);
			fineNote = fineResult.Message;
		}

		var removalResult = _userAutoRemovalService.TryAutoRemove(loan.UserId);

		tx.Commit();

		var message = Messages.ReturnedSuccessfully;
		if (fineNote is not null) message += $" | {fineNote}";
		if (removalResult.IsSuccess) message += $" | {removalResult.Message}";

		var returned = _loanRepository.GetById(loan.Id, LoanFilter.All) ?? loan;

		return fineNote is null && !removalResult.IsSuccess
			? ServiceResult<LoanDto>.Ok(returned.ToDto(), message)
			: ServiceResult<LoanDto>.Warning(returned.ToDto(), message);
	}


	public ServiceResult<LoanDto> RenewLoan(LoanDto dto, ICurrentUserSession session)
	{
		if (!session.IsAuthenticated) return ServiceResult<LoanDto>.Fail(Messages.AuthenticationRequired);

		var loan = _loanRepository.GetById(dto.Id, LoanFilter.Active);
		if (loan is null) return ServiceResult<LoanDto>.Fail(Messages.ActiveLoanNotFound);

		if (session.IsMember && session.CurrentUser.Id != loan.UserId)
			return ServiceResult<LoanDto>.Fail(Messages.RenewOwnLoans);

		if (!LoanRenewalRules.CanRenew(loan, out var errorMessage)) return ServiceResult<LoanDto>.Fail(errorMessage);

		var eligibility = _authorization.CheckUserEligibility(loan.User.ToDto(), "renew");
		if (!eligibility.IsSuccess) return ServiceResult<LoanDto>.Fail(eligibility.Message!);

		if (_fineRepository.HasFines(loan.UserId, FineFilter.Unpaid))
			return ServiceResult<LoanDto>.Fail(Messages.UserHasUnpaidFines);

		using var tx = _unitOfWork.Begin();

		loan.DueDate = loan.DueDate.AddDays(ValidationConstants.LoanPeriodDays);
		loan.RenewalCount++;
		loan.UpdatedByUserId = session.CurrentUser.Id;

		_loanRepository.Update(loan);
		_auditLog.Record(AuditAction.LoanRenewed, "Loan", loan.Id, "Loan renewed.");

		tx.Commit();
		var renewed = _loanRepository.GetById(loan.Id, LoanFilter.Active) ?? loan;
		return ServiceResult<LoanDto>.Ok(renewed.ToDto(), Messages.RenewedSuccessfully);
	}


	public IReadOnlyList<LoanDto> GetAllLoans(LoanFilter filter) =>
		[.. _loanRepository.GetAll(filter).Select(loan => loan.ToDto())];


	public IReadOnlyList<LoanDto> GetMyLoans(ICurrentUserSession session, LoanFilter filter) =>
		[.. _loanRepository.GetByUserId(session.CurrentUser.Id, filter).Select(loan => loan.ToDto())];



	public IReadOnlyList<LoanDto> GetLoansByUser(Guid userId, ICurrentUserSession session, LoanFilter filter)
	{
		if (session.IsMember && session.CurrentUser.Id != userId) return [];
		return [.. _loanRepository.GetByUserId(userId, filter).Select(loan => loan.ToDto())];
	}


	public IReadOnlyList<LoanDto> GetLoanByBook(Guid bookId, ICurrentUserSession session, LoanFilter filter)
	{
		if (!_authorization.HasAnyPermission(Permission.ViewLoansByBook) || session.IsMember) return [];

		return [.. _loanRepository.GetByBookId(bookId, filter).Select(loan => loan.ToDto())];
	}


	public IReadOnlyList<LoanDto> SearchLoan(LoanSearchCriteria criteria, ICurrentUserSession session,
		LoanFilter filter)
	{
		ArgumentNullException.ThrowIfNull(criteria);
		ArgumentNullException.ThrowIfNull(session);

		if (!_authorization.HasPermission(Permission.SearchLoans)) return [];


		Expression<Func<Loan, bool>> predicate = loan =>
			(string.IsNullOrWhiteSpace(criteria.BookTitle) || loan.Book.Title.Contains(criteria.BookTitle)) &&
			(string.IsNullOrWhiteSpace(criteria.UserFirstName) ||
			 loan.User.Person.FirstName.Contains(criteria.UserFirstName)) &&
			(string.IsNullOrWhiteSpace(criteria.UserLastName) ||
			 loan.User.Person.LastName.Contains(criteria.UserLastName)) &&
			(string.IsNullOrWhiteSpace(criteria.NationalCode) ||
			 loan.User.Person.NationalCode.Contains(criteria.NationalCode)) &&
			(!criteria.Status.HasValue || loan.Status == criteria.Status) &&
			(!criteria.BorrowDateFrom.HasValue || loan.BorrowDate >= criteria.BorrowDateFrom) &&
			(!criteria.BorrowDateTo.HasValue || loan.BorrowDate <= criteria.BorrowDateTo) &&
			(!criteria.DueDateFrom.HasValue || loan.DueDate >= criteria.DueDateFrom) &&
			(!criteria.DueDateTo.HasValue || loan.DueDate <= criteria.DueDateTo);

		Guid? userId = session.IsMember ? session.CurrentUser.Id : null;

		var results = _loanRepository.Search(predicate, userId, filter);

		if (!string.IsNullOrWhiteSpace(criteria.ISBN))
			results =
			[
				.. results.Where(l => l.Book.ISBN.Value.Contains(criteria.ISBN, StringComparison.OrdinalIgnoreCase))
			];

		return [.. results.Select(loan => loan.ToDto())];
	}


	public IReadOnlyList<LoanDto> GetOwnLoansByBook(Guid bookId, ICurrentUserSession session) =>
	[
		.._loanRepository.GetByBookAndUser(bookId, session.CurrentUser.Id, LoanFilter.All)
			.Select(loan => loan.ToDto())
	];


	private int CountLoans(Guid userId, LoanFilter filter) => _loanRepository.GetByUserId(userId, filter).Count;
}