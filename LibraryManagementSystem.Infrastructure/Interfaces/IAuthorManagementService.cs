using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums.Search;
using LibraryManagementSystem.Infrastructure.Enums.Sort;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IAuthorManagementService
{
	ServiceResult<ContributorDto> AddAuthor(ContributorDto dto, Guid? restoredBy = null);
	ServiceResult<ContributorDto> UpdateAuthor(ContributorDto dto, Guid? updatedBy = null);
	ServiceResult<ContributorDto> RemoveAuthor(Guid id, Guid? removedBy = null);
	IReadOnlyList<ContributorDto> SearchAuthor(string searchItem, ContributorSearchField field);
	IReadOnlyList<ContributorDto> GetAllAuthors(ContributorSortField sortField = ContributorSortField.FullName,
		SortDirection sortDirection = SortDirection.Ascending);
	IReadOnlyList<BookDto> GetBooksByAuthor(Guid authorId);
	IReadOnlyList<ContributorDto> GetRemovedAuthors();
}