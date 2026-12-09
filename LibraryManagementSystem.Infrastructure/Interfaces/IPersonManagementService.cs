using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs.Contributor;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IPersonManagementService
{
	ServiceResult<Person> ResolveOrCreatePerson(ContributorDto dto);
}