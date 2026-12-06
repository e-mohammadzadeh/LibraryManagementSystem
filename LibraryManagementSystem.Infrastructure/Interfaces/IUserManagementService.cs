using LibraryManagementSystem.Infrastructure.DTOs.Users;
using LibraryManagementSystem.Infrastructure.Enums.Sort;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IUserManagementService
{
	void FlagForRemoval(Guid userId);
	void UpdateLastLogin(Guid userId);
	void UpdateLastLoginInLogout(Guid userId);
	IReadOnlyList<UserDto> GetAllUsers(UserSortField sortField = UserSortField.FullName,
		SortDirection sortDirection = SortDirection.Ascending);
}