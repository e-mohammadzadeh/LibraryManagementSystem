using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Application.Authorization;

public interface IAuthorizationService
{
	bool HasPermission(Permission permission);
	bool HasAnyPermission(params Permission[] permissions);
	ServiceResult<string> CheckUserEligibility(UserDto user, string operation);
	bool CanAccessContributorManagement();
	bool CanAccessBookManagement();
	bool CanAccessFineManagement();
	bool CanAccessLoanManagement();
	bool CanAccessUserManagement();
	bool CanAccessAuditLogManagement();
	bool CanAccessStatistics();
}