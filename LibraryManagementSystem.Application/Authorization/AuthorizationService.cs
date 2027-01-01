using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Authorization;

[RegisterService(typeof(IAuthorizationService), ServiceLifetime.Scoped)]
public class AuthorizationService : IAuthorizationService
{
	private readonly ICurrentUserSession _session;
	private readonly ILoanRepository _loanRepository;


	public AuthorizationService(ICurrentUserSession session, ILoanRepository loanRepository)
	{
		_session = session;
		_loanRepository = loanRepository;
	}


	public bool HasPermission(Permission permission) =>
		_session.IsAuthenticated && _session.Permissions.Contains(permission);



	public bool HasAnyPermission(params Permission[] permissions) => permissions.Any(HasPermission);


	public ServiceResult<string> CheckUserEligibility(UserDto user, string operation)
	{
		ArgumentNullException.ThrowIfNull(user);
		ArgumentException.ThrowIfNullOrWhiteSpace(operation);

		if (!_session.IsAuthenticated) return ServiceResult<string>.Fail(Messages.AuthenticationRequired);

		if (!user.IsActive) return ServiceResult<string>.Fail(string.Format(Messages.InactiveAccountFor, operation));

		if (user.ShouldRemove) return ServiceResult<string>.Fail(string.Format(Messages.FlaggedForRemoval, operation));

		if (user.MembershipExpiryDate < AppClock.Today) return ServiceResult<string>.Fail(Messages.MembershipExpired);

		if (_loanRepository.GetByUserId(user.Id, LoanFilter.Overdue).Count > 0)
			return ServiceResult<string>.Fail(string.Format(Messages.OverdueBlockedFor, operation));

		return ServiceResult<string>.Ok("Eligible", $"Eligible to {operation}.");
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
		HasAnyPermission(Permission.AddUser, Permission.EditUser, Permission.EditOwnProfile, Permission.EditUserPrivates,
			Permission.RemoveUser, Permission.SearchUser, Permission.SortUser, Permission.AssignMemberRole,
			Permission.AssignLibrarianRole, Permission.AssignAdminRole, Permission.ViewUserDetails,
			Permission.ViewAllUsers, Permission.ViewRemovedUsers, Permission.ChangePassword,
			Permission.RenewLibrarianMembership, Permission.RenewMemberMembership, Permission.RenewInactiveMembership);



	public bool CanAccessSettingManagement() =>
		HasAnyPermission(Permission.Setting, Permission.ViewAuditLog, Permission.InitializeData);


	public bool CanAccessStatistics() => HasPermission(Permission.ViewStatistics);
}