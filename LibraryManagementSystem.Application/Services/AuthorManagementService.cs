using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Enums.Search;
using LibraryManagementSystem.Infrastructure.Enums.Sort;
using LibraryManagementSystem.Infrastructure.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Services;

[RegisterService(typeof(IAuthorManagementService), ServiceLifetime.Scoped)]
public class AuthorManagementService : ContributorManagementService<Author>, IAuthorManagementService
{
	private readonly IBookAuthorRepository _bookAuthorRepository;
	private readonly IAuthorRepository _authorRepository;


	public AuthorManagementService(IAuthorRepository authorRepository, IPersonManagementService personService,
		IAuthorizationService authorization, IAuditLogManagementService auditLog,
		IBookAuthorRepository bookAuthorRepository, IUnitOfWork unitOfWork)
		: base(authorRepository, personService, authorization, auditLog, new ContributorMessages(
				Messages.AuthorAddedSuccessfully, Messages.AuthorUpdateFailed, Messages.AuthorUpdatedSuccessfully,
				Messages.AuthorRemoveFailed, Messages.AuthorRestoredSuccessfully, Messages.AuthorRestoreFailed,
				Messages.AuthorHasAssociatedBooks, Messages.AuthorRemovedSuccessfully),
			new ContributorAudit("Author", AuditAction.AuthorCreated, AuditAction.AuthorUpdated,
				AuditAction.AuthorRemoved, AuditAction.AuthorRestored), unitOfWork)
	{
		_bookAuthorRepository = bookAuthorRepository;
		_authorRepository = authorRepository;
	}


	protected override IEnumerable<BookDto> GetBooks(Guid authorId) =>
		_bookAuthorRepository.GetByAuthorId(authorId, EntityFilter.Active).Select(ba => ba.Book.ToDto());


	public ServiceResult<ContributorDto> AddAuthor(ContributorDto dto, Guid? restoredBy = null) =>
		AddContributor(dto, restoredBy);


	public ServiceResult<ContributorDto> UpdateAuthor(ContributorDto dto, Guid? updatedBy = null) =>
		UpdateContributor(dto, updatedBy);


	public ServiceResult<ContributorDto> RemoveAuthor(Guid id, Guid? removedBy = null) =>
		RemoveContributor(id, removedBy);


	public IReadOnlyList<ContributorDto> SearchAuthor(string searchItem, ContributorSearchField field) =>
		SearchContributors(searchItem, field);


	public IReadOnlyList<ContributorDto> GetAllAuthors(ContributorSortField sortField, SortDirection sortDirection) =>
		GetAllContributors(_authorRepository.GetBookCounts(), sortField, sortDirection);


	public IReadOnlyList<BookDto> GetBooksByAuthor(Guid authorId) => GetBooksOf(authorId);
	public IReadOnlyList<ContributorDto> GetRemovedAuthors() => GetRemovedContributors();
}