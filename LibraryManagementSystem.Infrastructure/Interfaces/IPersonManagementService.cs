using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IPersonManagementService
{
	ServiceResult<Person> ResolveOrCreatePerson(ContributorDto dto);
}