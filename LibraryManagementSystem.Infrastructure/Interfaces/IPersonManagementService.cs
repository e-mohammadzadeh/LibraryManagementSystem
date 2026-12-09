using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IPersonManagementService
{
	ServiceResult<PersonDto> ResolveOrCreatePerson(ContributorDto dto);
	ServiceResult<PersonDto> UpdatePerson(Guid personId, ContributorDto dto, Guid? updatedBy = null);
}