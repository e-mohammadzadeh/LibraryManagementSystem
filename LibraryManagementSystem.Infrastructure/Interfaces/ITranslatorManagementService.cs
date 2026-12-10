using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums.Search;
using LibraryManagementSystem.Infrastructure.Enums.Sort;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface ITranslatorManagementService
{
	ServiceResult<ContributorDto> AddTranslator(ContributorDto dto, Guid? restoredBy = null);
	ServiceResult<ContributorDto> UpdateTranslator(ContributorDto dto, Guid? updatedBy = null);
	ServiceResult<ContributorDto> RemoveTranslator(Guid id, Guid? removedBy = null);
	IReadOnlyList<ContributorDto> SearchTranslator(string searchItem, ContributorSearchField field);
	IReadOnlyList<ContributorDto> GetAllTranslators(ContributorSortField sortField = ContributorSortField.FullName,
		SortDirection sortDirection = SortDirection.Ascending);
	IReadOnlyList<BookDto> GetBooksByTranslator(Guid translatorId);
	IReadOnlyList<ContributorDto> GetRemovedTranslators();
}