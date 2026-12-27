using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Services;

[RegisterService(typeof(IRoleManagementService), ServiceLifetime.Scoped)]
public class RoleManagementService : IRoleManagementService
{
	private readonly IRoleRepository _roleRepository;


	public RoleManagementService(IRoleRepository roleRepository) { _roleRepository = roleRepository; }

	public IReadOnlyList<RoleDto> GetAllRoles() => [.. _roleRepository.GetAll().Select(r => r.ToDto())]; 
	public RoleDto? GetById(Guid id) => _roleRepository.GetById(id)?.ToDto();
}