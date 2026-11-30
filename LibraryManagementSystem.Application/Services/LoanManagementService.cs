using System.Linq.Expressions;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Rules;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs.Loans;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Interfaces;

namespace LibraryManagementSystem.Application.Services;

public class LoanManagementService
{
	private readonly ILoanRepository _loanRepository;
	private readonly IUserRepository _userRepository;
	private readonly IBookRepository _bookRepository;
	private readonly IBookManagementService _bookService;
	private readonly IFineRepository _fineRepository;
	private readonly IFineManagementService _fineManagementService;
	private readonly IUserAutoRemovalService _userAutoRemovalService;
	private readonly IAuditLogManagementService _auditLog;


	public LoanManagementService(ILoanRepository loanRepository, IUserRepository userRepository,
		IBookRepository bookRepository, IBookManagementService bookService,
		IFineRepository fineRepository, IFineManagementService fineManagementService,
		IUserAutoRemovalService userAutoRemovalService, IAuditLogManagementService auditLog)
	{
		_loanRepository = loanRepository;
		_userRepository = userRepository;
		_bookRepository = bookRepository;
		_bookService = bookService;
		_fineRepository = fineRepository;
		_fineManagementService = fineManagementService;
		_userAutoRemovalService = userAutoRemovalService;
		_auditLog = auditLog;
	}


	public ServiceResult<LoanDto> BorrowBook(LoanDto dto, ICurrentUserSession session)
	{
		if (session.IsSelfServiceMember && session.CurrentUser.Id != dto.UserId)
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

		var today = DateOnly.FromDateTime(DateTime.UtcNow);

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

		_bookService.BorrowCopy(dto.BookId);
		_loanRepository.Add(loan);
		_bookRepository.Update(book);

		_auditLog.Record(AuditAction.LoanBorrowed, "Loan", loan.Id, "Loan borrowed.");

		return ServiceResult<LoanDto>.Ok(loan.ToDto(), Messages.BorrowedSuccessfully);
	}


	public ServiceResult<LoanDto> ReturnBook(Guid loanId, ICurrentUserSession session)
	{
		var loan = _loanRepository.GetById(loanId, LoanFilter.Active);
		if (loan is null) return ServiceResult<LoanDto>.Fail(Messages.ActiveLoanNotFound);

		if (session.IsSelfServiceMember && session.CurrentUser.Id != loan.UserId)
			return ServiceResult<LoanDto>.Fail(Messages.ReturnOwnLoans);

		if (loan.ReturnDate is not null || loan.Status != LoanStatus.Borrowed)
			return ServiceResult<LoanDto>.Fail(Messages.ActiveLoanNotFound);

		loan.ReturnDate = DateOnly.FromDateTime(DateTime.UtcNow);
		loan.Status = LoanStatus.Returned;
		loan.UpdatedByUserId = session.CurrentUser.Id;

		_loanRepository.Update(loan);
		_bookService.ReturnCopy(loan.BookId);
		_userAutoRemovalService.TryAutoRemove(loan.UserId);


		_auditLog.Record(AuditAction.LoanReturned, "Loan", loanId, "Loan returned.");

		var fineResult = _fineManagementService.CreateFineForLoan(loanId);
		if (!fineResult.IsSuccess && fineResult.Message != Messages.NoFine)
			return ServiceResult<LoanDto>.Warning(loan.ToDto(),
				$"{Messages.ReturnedSuccessfully} - Note: {fineResult.Message}");

		return ServiceResult<LoanDto>.Ok(loan.ToDto(), Messages.ReturnedSuccessfully);
	}


	public ServiceResult<LoanDto> RenewLoan(LoanDto dto, ICurrentUserSession session)
	{
		var loan = _loanRepository.GetById(dto.Id, LoanFilter.Active);
		if (loan is null) return ServiceResult<LoanDto>.Fail(Messages.ActiveLoanNotFound);

		if (session.IsSelfServiceMember && session.CurrentUser.Id != loan.UserId)
			return ServiceResult<LoanDto>.Fail(Messages.RenewOwnLoans);

		if (loan.User.ShouldRemove)
			return ServiceResult<LoanDto>.Fail(string.Format(Messages.FlaggedForRemoval, "Renewing"));


		if (!LoanRenewalRules.CanRenew(loan, out var errorMessage)) return ServiceResult<LoanDto>.Fail(errorMessage);

		if (_fineRepository.HasFines(loan.UserId, FineFilter.Unpaid))
			return ServiceResult<LoanDto>.Fail(Messages.UserHasUnpaidFines);

		loan.DueDate = loan.DueDate.AddDays(ValidationConstants.LoanPeriodDays);
		loan.RenewalCount++;
		loan.UpdatedByUserId = session.CurrentUser.Id;

		_loanRepository.Update(loan);
		_auditLog.Record(AuditAction.LoanRenewed, "Loan", loan.Id, "Loan renewed.");

		return ServiceResult<LoanDto>.Ok(loan.ToDto(), Messages.RenewedSuccessfully);
	}


	public IReadOnlyList<LoanDto> GetAllLoans(ICurrentUserSession session, LoanFilter filter)
	{
		if (session.IsSelfServiceMember)
			return [.. _loanRepository.GetByUserId(session.CurrentUser.Id, filter).Select(loan => loan.ToDto())];

		return [.. _loanRepository.GetAll(filter).Select(loan => loan.ToDto())];
	}


	public IReadOnlyList<LoanDto> GetLoansByUser(Guid userId, ICurrentUserSession session, LoanFilter filter)
	{
		if (session.IsSelfServiceMember && session.CurrentUser.Id != userId) return [];
		return [.. _loanRepository.GetByUserId(userId, filter).Select(loan => loan.ToDto())];
	}


	public IReadOnlyList<LoanDto> GetLoanByBook(Guid bookId, ICurrentUserSession session, LoanFilter filter)
	{
		if (session.IsSelfServiceMember) return [];
		return [.. _loanRepository.GetByBookId(bookId, filter).Select(loan => loan.ToDto())];
	}


	public IReadOnlyList<LoanDto> SearchLoan(LoanSearchCriteria criteria, ICurrentUserSession session,
		LoanFilter filter)
	{
		ArgumentNullException.ThrowIfNull(criteria);
		ArgumentNullException.ThrowIfNull(session);

		Expression<Func<Loan, bool>> predicate = loan =>
			(string.IsNullOrWhiteSpace(criteria.BookTitle) || loan.Book.Title.Contains(criteria.BookTitle)) &&
			(string.IsNullOrWhiteSpace(criteria.ISBN) || loan.Book.ISBN.Value.Contains(criteria.ISBN)) &&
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

		Guid? userId = session.IsSelfServiceMember ? session.CurrentUser.Id : null;

		return [.. _loanRepository.Search(predicate, userId, filter).Select(loan => loan.ToDto())];
	}


	public IReadOnlyList<LoanDto> GetOwnLoansByBook(Guid bookId, ICurrentUserSession session)
	{
		return
		[
			.._loanRepository.GetByBookAndUser(bookId, session.CurrentUser.Id, LoanFilter.All)
				.Select(loan => loan.ToDto())
		];
	}


	private int CountLoans(Guid userId, LoanFilter filter) { return _loanRepository.GetByUserId(userId, filter).Count; }
}