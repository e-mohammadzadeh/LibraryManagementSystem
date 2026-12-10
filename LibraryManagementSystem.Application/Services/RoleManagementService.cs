using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Interfaces;

namespace LibraryManagementSystem.Application.Services;

public class RoleManagementService : IRoleManagementService
{
	private readonly IRoleRepository _roleRepository;


	public RoleManagementService(IRoleRepository roleRepository) { _roleRepository = roleRepository; }

	public IReadOnlyList<Role> GetAllRoles() => _roleRepository.GetAll(); 

	public Role? GetById(Guid id) => _roleRepository.GetById(id);
}