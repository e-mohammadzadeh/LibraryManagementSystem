using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs.Fine;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Infrastructure.ValueObjects;

namespace LibraryManagementSystem.Application.Services;

public class FineManagementService : IFineManagementService
{
	private readonly IFineRepository _fineRepository;
	private readonly ILoanRepository _loanRepository;
	private readonly IUserRepository _userRepository;
	private readonly IUserManagementService _userService;
	private readonly IUserAutoRemovalService _userAutoRemovalService;
	private readonly IAuthorizationService _authorization;
	private readonly IAuditLogManagementService _auditLog;


	public FineManagementService(IFineRepository fineRepository, ILoanRepository loanRepository,
		IUserRepository userRepository, IUserManagementService userService,
		IUserAutoRemovalService userAutoRemovalService, IAuthorizationService authorization,
		IAuditLogManagementService auditLog)
	{
		_fineRepository = fineRepository;
		_loanRepository = loanRepository;
		_userRepository = userRepository;
		_userService = userService;
		_userAutoRemovalService = userAutoRemovalService;
		_authorization = authorization;
		_auditLog = auditLog;
	}


	public ServiceResult<FineDto> CreateFineForLoan(Guid loanId)
	{
		var loan = _loanRepository.GetById(loanId, LoanFilter.Returned);
		if (loan is null) return ServiceResult<FineDto>.Fail(Messages.NotLoanMatched);

		if (loan.ReturnDate is null) return ServiceResult<FineDto>.Fail(Messages.LoanNotYetReturned);

		if (loan.ReturnDate <= loan.DueDate) return ServiceResult<FineDto>.Fail(Messages.NoFine);

		var existing = _fineRepository.GetByLoanId(loanId, FineFilter.All);
		if (existing.Count > 0) return ServiceResult<FineDto>.Fail(Messages.FineAlreadyExists);

		var overdueDays = loan.ReturnDate.Value.DayNumber - loan.DueDate.DayNumber;

		var fine = new Fine
		{
			LoanId = loanId,
			UserId = loan.UserId,
			OverdueDays = overdueDays,
			Money = Money.Create(CalculateAmount(overdueDays)),
			Status = FineStatus.Unpaid,
			PaidAt = null,
			Reason = $"Fine is created for book \"{loan.Book.Title}\" (ID: {loan.Book.Id}).",
		};

		_fineRepository.Add(fine);
		_auditLog.Record(AuditAction.FineCreated, "Fine", fine.Id, "Fine created.");
		var totalUnpaid = _fineRepository.GetTotalAmount(loan.UserId, FineFilter.Unpaid);
		
		if (totalUnpaid >= ValidationConstants.MaxUnpaidFineThreshold)
		{
			var user = _userRepository.GetById(loan.UserId, EntityFilter.Active);
			if (user is not null && !user.ShouldRemove)
			{
				_userService.FlagForRemoval(user.Id);
				return ServiceResult<FineDto>.Warning(fine.ToDto(),
					string.Format(Messages.UserEligibleForRemoval, user.Person.FirstName, user.Person.LastName));
			}
		}
		
		return ServiceResult<FineDto>.Ok(fine.ToDto(), Messages.FineCreatedSuccessfully);
	}



	public ServiceResult<FineDto> PayFine(Guid fineId, ICurrentUserSession session)
	{
		var fine = _fineRepository.GetById(fineId, FineFilter.Unpaid);
		if (fine is null) return ServiceResult<FineDto>.Fail(Messages.FineNotFound);

		if (session.IsSelfServiceMember && session.CurrentUser.Id != fine.UserId)
			return ServiceResult<FineDto>.Fail(Messages.CanPayOwnFine);
		try
		{
			Pay(fine);
			_fineRepository.Update(fine);
			_auditLog.Record(AuditAction.FinePaid, "Fine", fineId, "Fine paid.");

			var removalResult = _userAutoRemovalService.TryAutoRemove(fine.UserId);
			var message = Messages.FinePaidSuccessfully;
			if (removalResult.IsSuccess) message = $"{message} | {removalResult.Message}";
			return ServiceResult<FineDto>.Ok(fine.ToDto(), message);
		}
		catch (InvalidOperationException ex)
		{
			return ServiceResult<FineDto>.Fail(ex.Message);
		}
	}


	public ServiceResult<FineDto> WaiveFine(Guid fineId, ICurrentUserSession session)
	{
		if (!_authorization.HasPermission(Permission.WaiveFine))
			return ServiceResult<FineDto>.Fail(Messages.AdminOnlyWaive);

		var fine = _fineRepository.GetById(fineId, FineFilter.Unpaid);
		if (fine is null) return ServiceResult<FineDto>.Fail(Messages.FineNotFound);

		try
		{
			Waive(fine);
			fine.UpdatedByUserId = session.CurrentUser.Id;
			_fineRepository.Update(fine);

			Pay(fine);
			_fineRepository.Update(fine);
			_auditLog.Record(AuditAction.FineWaived, "Fine", fineId, "Fine waived.");

			var removalResult = _userAutoRemovalService.TryAutoRemove(fine.UserId);
			var message = Messages.FineWaivedSuccessfully;
			if (removalResult.IsSuccess) message = $"{message} | {removalResult.Message}";

			return ServiceResult<FineDto>.Ok(fine.ToDto(), message);
		}
		catch (InvalidOperationException ex)
		{
			return ServiceResult<FineDto>.Fail(ex.Message);
		}
	}


	public IReadOnlyList<FineDto> GetAll(ICurrentUserSession session, FineFilter filter)
	{
		return session.IsSelfServiceMember
			? GetFinesByUser(session.CurrentUser.Id, filter)
			: [.. _fineRepository.GetAll(filter).Select(f => f.ToDto())];
	}


	public IReadOnlyList<FineDto> GetFinesByUser(Guid userId, FineFilter filter = FineFilter.All) =>
		[.. _fineRepository.GetByUserId(userId, filter).Select(fine => fine.ToDto())];


	public decimal GetTotalUnpaidAmount(Guid userId) => _fineRepository.GetTotalAmount(userId, FineFilter.Unpaid);


	private static void Pay(Fine fine)
	{
		switch (fine.Status)
		{
			case FineStatus.Paid:
				throw new InvalidOperationException("Fine is already paid.");
			case FineStatus.Waived:
				throw new InvalidOperationException("Fine has been waived.");
		}

		fine.Status = FineStatus.Paid;
		fine.PaidAt = DateOnly.FromDateTime(DateTime.UtcNow);
	}


	private static void Waive(Fine fine)
	{
		switch (fine.Status)
		{
			case FineStatus.Paid:
				throw new InvalidOperationException("Cannot waive an already paid fine.");
			case FineStatus.Waived:
				throw new InvalidOperationException("Fine has already been waived.");
			default:
				fine.Status = FineStatus.Waived;
				fine.PaidAt = null;
				break;
		}
	}



	public static decimal CalculateAmount(int overdueDays) {
		if (overdueDays <= 0)
			return 0m;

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

			if (total >= ValidationConstants.MaxUnpaidFineThreshold)
				return ValidationConstants.MaxUnpaidFineThreshold;

			dailyRate *= ValidationConstants.GeometricRatio;
		}

		return Math.Min(total, ValidationConstants.MaxUnpaidFineThreshold);
	}
}