using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Exceptions;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Infrastructure.ValueObjects;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Services;

[RegisterService(typeof(IFineManagementService), ServiceLifetime.Scoped)]
public class FineManagementService : IFineManagementService
{
	private readonly IFineRepository _fineRepository;
	private readonly ILoanRepository _loanRepository;
	private readonly IUserManagementService _userService;
	private readonly IUserAutoRemovalService _userAutoRemovalService;
	private readonly IAuthorizationService _authorization;
	private readonly IAuditLogManagementService _auditLog;
	private readonly IUnitOfWork _unitOfWork;



	public FineManagementService(IFineRepository fineRepository, ILoanRepository loanRepository,
		IUserManagementService userService, IUserAutoRemovalService userAutoRemovalService,
		IAuthorizationService authorization, IAuditLogManagementService auditLog, IUnitOfWork unitOfWork)
	{
		_fineRepository = fineRepository;
		_loanRepository = loanRepository;
		_userService = userService;
		_userAutoRemovalService = userAutoRemovalService;
		_authorization = authorization;
		_auditLog = auditLog;
		_unitOfWork = unitOfWork;
	}


	public ServiceResult<FineDto> CreateFineForLoan(Guid loanId)
	{
		var loan = _loanRepository.GetById(loanId, LoanFilter.Returned);
		if (loan is null) return ServiceResult<FineDto>.Fail(Messages.NotLoanMatched);

		if (loan.ReturnDate is null) return ServiceResult<FineDto>.Fail(Messages.LoanNotYetReturned);
		if (loan.ReturnDate <= loan.DueDate) return ServiceResult<FineDto>.Fail(Messages.NoFine);

		if (_fineRepository.GetByLoanId(loanId, FineFilter.All).Count > 0)
			return ServiceResult<FineDto>.Fail(Messages.FineAlreadyExists);

		var overdueDays = loan.ReturnDate.Value.DayNumber - loan.DueDate.DayNumber;

		var fine = new Fine
		{
			LoanId = loanId,
			OverdueDays = overdueDays,
			Money = Money.Create(CalculateAmount(overdueDays)),
			Status = FineStatus.Unpaid,
			PaidAt = null,
			ReasonCode = FineReasonCode.OverdueReturn,
		};

		using var tx = _unitOfWork.Begin();

		_fineRepository.Add(fine);
		_auditLog.Record(AuditAction.FineCreated, "Fine", fine.Id, "Fine created.");

		var message = Messages.FineCreatedSuccessfully;
		var isWarning = false;
		if (_fineRepository.GetTotalAmount(loan.UserId, FineFilter.Unpaid) >=
		    ValidationConstants.MaxUnpaidFineThreshold && _userService.FlagForRemoval(loan.UserId))
		{
			message = string.Format(Messages.UserEligibleForRemoval, loan.User.Person.FirstName,
				loan.User.Person.LastName);
			isWarning = true;
		}

		tx.Commit();

		var saved = _fineRepository.GetById(fine.Id, FineFilter.All) ?? throw new NotFoundException("Fine", fine.Id);
		return isWarning
			? ServiceResult<FineDto>.Warning(saved.ToDto(), message)
			: ServiceResult<FineDto>.Ok(saved.ToDto(), message);
	}


	public ServiceResult<FineDto> PayFine(Guid fineId, ICurrentUserSession session)
	{
		var fine = _fineRepository.GetById(fineId, FineFilter.Unpaid);
		if (fine is null) return ServiceResult<FineDto>.Fail(Messages.FineNotFound);

		if (session.IsMember && session.CurrentUser.Id != fine.Loan.UserId)
			return ServiceResult<FineDto>.Fail(Messages.CanPayOwnFine);

		return Settle(fine, FineStatus.Paid, AuditAction.FinePaid, "Fine paid.", Messages.FinePaidSuccessfully,
			session);
	}


	public ServiceResult<FineDto> WaiveFine(Guid fineId, ICurrentUserSession session)
	{
		if (!_authorization.HasPermission(Permission.WaiveFine))
			return ServiceResult<FineDto>.Fail(Messages.AdminOnlyWaive);

		var fine = _fineRepository.GetById(fineId, FineFilter.Unpaid);
		return fine is null
			? ServiceResult<FineDto>.Fail(Messages.FineNotFound)
			: Settle(fine, FineStatus.Waived, AuditAction.FineWaived, "Fine waived.", Messages.FineWaivedSuccessfully,
				session);
	}


	public IReadOnlyList<FineDto> GetAll(ICurrentUserSession session, FineFilter filter)
	{
		if (session.IsMember) return GetFinesByUser(session.CurrentUser.Id, filter);

		if (!_authorization.HasPermission(Permission.ViewAllFines)) return [];

		return [.._fineRepository.GetAll(filter).Select(f => f.ToDto())];
	}


	private ServiceResult<FineDto> Settle(Fine fine, FineStatus newStatus, AuditAction action, string auditText,
		string successMessage, ICurrentUserSession session)
	{
		using var tx = _unitOfWork.Begin();

		fine.Status = newStatus;
		fine.PaidAt = newStatus == FineStatus.Paid ? AppClock.Today : null;
		fine.UpdatedByUserId = session.CurrentUser.Id;
		_fineRepository.Update(fine);

		_auditLog.Record(action, "Fine", fine.Id, auditText);
		var removalResult = _userAutoRemovalService.TryAutoRemove(fine.Loan.UserId);

		tx.Commit();

		var message = removalResult.IsSuccess ? $"{successMessage} | {removalResult.Message}" : successMessage;
		var saved = _fineRepository.GetById(fine.Id, FineFilter.All) ?? fine;
		return ServiceResult<FineDto>.Ok(saved.ToDto(), message);
	}


	public IReadOnlyList<FineDto> GetFinesByUser(Guid userId, FineFilter filter = FineFilter.All) =>
		[.. _fineRepository.GetByUserId(userId, filter).Select(fine => fine.ToDto())];


	private static decimal CalculateAmount(int overdueDays)
	{
		if (overdueDays <= 0) return 0m;

		var fixedDays = Math.Min(
			overdueDays,
			ValidationConstants.FixedRateDays);

		var total = fixedDays * ValidationConstants.InitialDailyRate;

		if (overdueDays <= ValidationConstants.FixedRateDays)
			return Math.Min(total, ValidationConstants.MaxUnpaidFineThreshold);

		var geometricDays = overdueDays - ValidationConstants.FixedRateDays;

		var dailyRate = ValidationConstants.InitialDailyRate;

		for (var day = 0; day < geometricDays; day++)
		{
			total += dailyRate;

			if (total >= ValidationConstants.MaxUnpaidFineThreshold) return ValidationConstants.MaxUnpaidFineThreshold;

			dailyRate *= ValidationConstants.GeometricRatio;
		}

		return Math.Min(total, ValidationConstants.MaxUnpaidFineThreshold);
	}
}