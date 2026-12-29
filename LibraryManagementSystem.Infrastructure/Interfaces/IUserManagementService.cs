using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Search;
using LibraryManagementSystem.Infrastructure.Enums.Sort;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IUserManagementService
{
	ServiceResult<UserDto> AddUser(UserDto dto, ICurrentUserSession session);
	ServiceResult<UserDto> UpdateUser(UserDto dto, ICurrentUserSession session, Guid? updatedBy = null);
	ServiceResult<UserDto> RemoveUser(Guid userId, ICurrentUserSession? session = null);
	IReadOnlyList<UserDto> SearchUser(string searchItem, UserSearchField field);
	IReadOnlyList<UserDto> SearchByRole(Guid roleId);
	UserDto? GetUserById(Guid id);
	IReadOnlyList<UserDto> GetRemovedUsers();


	ServiceResult<string> ChangePassword(Guid userId, string? currentPassword, string newPassword,
		ICurrentUserSession session);


	ServiceResult<UserDto> RenewMembership(Guid userId, int years);
	bool FlagForRemoval(Guid userId);
	void UpdateLastLogin(Guid userId);
	void UpdateLastLoginInLogout(Guid userId);
	bool CanAssignRole(LibraryUserRole role);


	IReadOnlyList<UserDto> GetAllUsers(UserSortField sortField = UserSortField.FullName,
		SortDirection sortDirection = SortDirection.Ascending, Guid? excludeUserId = null);
}