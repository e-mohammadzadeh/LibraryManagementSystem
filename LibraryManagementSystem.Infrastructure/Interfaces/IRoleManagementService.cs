using System.Data;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IRoleManagementService
{
	IReadOnlyList<Role> GetAllRoles();
	Role? GetById(Guid id);
}