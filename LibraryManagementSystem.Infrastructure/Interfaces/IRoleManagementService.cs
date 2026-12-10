using LibraryManagementSystem.Infrastructure.DTOs;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IRoleManagementService
{
	IReadOnlyList<RoleDto> GetAllRoles();
	RoleDto? GetById(Guid id);
}