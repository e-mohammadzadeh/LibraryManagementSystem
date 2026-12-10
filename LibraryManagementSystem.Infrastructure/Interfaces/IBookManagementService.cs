using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Enums.Search;
using LibraryManagementSystem.Infrastructure.Enums.Sort;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IBookManagementService
{
	ServiceResult<BookDto> AddBook(BookDto dto, Guid? createdBy = null);
	ServiceResult<BookDto> UpdateBook(BookDto dto, Guid? updatedBy = null);
	ServiceResult<BookDto> RemoveBook(Guid bookId, Guid? removedBy = null);
	IReadOnlyList<BookDto> SearchBooks(string searchTerm, BookSearchField field);
	IReadOnlyList<BookDto> SearchBooksByDate(DateOnly from, DateOnly to, Func<BookDto, DateOnly> selector);


	IReadOnlyList<BookDto> GetAllBooks(BookSortField sortField = BookSortField.Title,
		SortDirection sortDirection = SortDirection.Ascending);


	BookDto? GetBookById(Guid id);
	IReadOnlyList<BookDto> GetAvailableBooks(EntityFilter filter);
	IReadOnlyList<BookDto> GetRemovedBooks();
}