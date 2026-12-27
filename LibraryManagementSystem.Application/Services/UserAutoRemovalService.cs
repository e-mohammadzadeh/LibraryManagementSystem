using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Services;

[RegisterService(typeof(IUserAutoRemovalService), ServiceLifetime.Scoped)]
public class UserAutoRemovalService : IUserAutoRemovalService
{
	private readonly IUserRepository _userRepository;
	private readonly ILoanRepository _loanRepository;
	private readonly IFineRepository _fineRepository;
	private readonly IAuditLogManagementService _auditLog;


	public UserAutoRemovalService(IUserRepository userRepository, ILoanRepository loanRepository,
		IFineRepository fineRepository, IAuditLogManagementService auditLog)
	{
		_userRepository = userRepository;
		_loanRepository = loanRepository;
		_fineRepository = fineRepository;
		_auditLog = auditLog;
	}


	private bool CanBeAutoRemoved(User? user)
	{
		if (user is null) return false;
		if (!user.ShouldRemove) return false;
		if (user.Role.Name == LibraryUserRole.Admin) return false;

		if (_loanRepository.GetByUserId(user.Id, LoanFilter.Active).Count > 0) return false;
		return !_fineRepository.HasFines(user.Id, FineFilter.Unpaid);
	}


	public ServiceResult<string> TryAutoRemove(Guid userId)
	{
		var user = _userRepository.GetById(userId, EntityFilter.Active)!;
		if (user is null || !CanBeAutoRemoved(user))
			return ServiceResult<string>.Fail(Messages.UserAutoRemoveNotEligible);

		user.UpdatedByUserId = null;
		_userRepository.Remove(user);
		_auditLog.RecordSystemEvent(AuditAction.UserRemoved, "User", user.Id, "User removed automatically: flagged for removal, no active loans, no unpaid fines.");

		return ServiceResult<string>.Ok($"{user.Person.FirstName} {user.Person.LastName}", Messages.UserAutoRemovedSuccessfully);
	}
}