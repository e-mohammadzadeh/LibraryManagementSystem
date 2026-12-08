using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs.Users;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Interfaces;

namespace LibraryManagementSystem.Application.Authorization;

public class AuthorizationService : IAuthorizationService
{
	private readonly ICurrentUserSession _session;
	private readonly ILoanRepository _loanRepository;


	public AuthorizationService(ICurrentUserSession session, ILoanRepository loanRepository)
	{
		_session = session;
		_loanRepository = loanRepository;
	}


	public bool HasPermission(Permission permission)
	{
		return _session.IsAuthenticated && _session.Permissions.Contains(permission);
	}


	public bool HasAnyPermission(params Permission[] permissions) => permissions.Any(HasPermission);


	public ServiceResult<string> CheckBorrowEligibility(UserDto user)
	{
		if (!_session.IsAuthenticated) return ServiceResult<string>.Fail(Messages.AuthenticationRequired);

		if (!user.IsActive) return ServiceResult<string>.Fail(Messages.InactiveAccount);

		if (user.ShouldRemove) return ServiceResult<string>.Fail(Messages.UserAutoRemovedSuccessfully);

		if (user.MembershipExpiryDate < AppClock.Today) return ServiceResult<string>.Fail(Messages.MembershipExpired);

		return _loanRepository.GetByUserId(user.Id, LoanFilter.Overdue).Count > 0
			? ServiceResult<string>.Fail(Messages.BorrowBlockedDueToOverdue)
			: ServiceResult<string>.Ok("Eligible to borrow.", "Borrowing allowed.");
	}


	public bool CanAccessContributorManagement() =>
		HasAnyPermission(Permission.AddContributor, Permission.EditContributor, Permission.RemoveContributor,
			Permission.SearchForMember, Permission.FullSearchContributor, Permission.FullSortContributor,
			Permission.ViewContributorDetails, Permission.ViewAllContributors, Permission.ViewRemovedContributors,
			Permission.ViewContributorBooks, Permission.RestoreContributor);


	public bool CanAccessBookManagement() =>
		HasAnyPermission(Permission.AddBook, Permission.EditBook, Permission.RemoveBook, Permission.RestoreBook,
			Permission.SearchBook, Permission.FullSortBook, Permission.ViewBookDetails, Permission.ViewAllBooks,
			Permission.ViewRemovedBooks);


	public bool CanAccessFineManagement() =>
		HasAnyPermission(Permission.ViewFine, Permission.WaiveFine, Permission.ViewFinesByUser,
			Permission.ViewAllFines);


	public bool CanAccessLoanManagement() =>
		HasAnyPermission(Permission.ViewLoan, Permission.ViewAllLoans, Permission.ViewLoansByUser,
			Permission.ViewLoansByBook, Permission.SearchLoans);


	public bool CanAccessUserManagement() =>
		HasAnyPermission(Permission.AddUser, Permission.EditUser, Permission.EditOwnProfile, Permission.EditUserRoles,
			Permission.RemoveUser, Permission.SearchUser, Permission.SortUser, Permission.AssignMemberRole,
			Permission.AssignLibrarianRole, Permission.AssignAdminRole, Permission.ViewUserDetails,
			Permission.ViewAllUsers, Permission.ViewRemovedUsers, Permission.ChangePassword,
			Permission.RenewLibrarianMembership, Permission.RenewMemberMembership, Permission.RenewInactiveMembership);



	public bool CanAccessAuditLogManagement() { return HasAnyPermission(Permission.ViewAuditLog); }


	public bool CanAccessStatistics() { return HasPermission(Permission.ViewStatistics); }
}