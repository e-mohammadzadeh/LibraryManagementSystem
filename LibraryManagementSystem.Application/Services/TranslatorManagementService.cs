using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Application.Repositories.EFCore;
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

[RegisterService(typeof(ITranslatorManagementService), ServiceLifetime.Scoped)]
public class TranslatorManagementService : ContributorManagementService<Translator>, ITranslatorManagementService
{
	private readonly IBookTranslatorRepository _bookTranslatorRepository;
	private readonly ITranslatorRepository _translatorRepository;


	public TranslatorManagementService(ITranslatorRepository translatorRepository,
		IPersonManagementService personService, IAuthorizationService authorization,
		IAuditLogManagementService auditLog, IBookTranslatorRepository bookTranslatorRepository, IUnitOfWork unitOfWork)
		: base(translatorRepository, personService, authorization, auditLog,
			new ContributorMessages(Messages.TranslatorAddedSuccessfully, Messages.TranslatorUpdateFailed,
				Messages.TranslatorUpdatedSuccessfully, Messages.TranslatorRemoveFailed,
				Messages.TranslatorRestoredSuccessfully, Messages.TranslatorRestoreFailed,
				Messages.TranslatorHasAssociatedBooks, Messages.TranslatorRemovedSuccessfully),
			new ContributorAudit("Translator", AuditAction.TranslatorCreated, AuditAction.TranslatorUpdated,
				AuditAction.TranslatorRemoved, AuditAction.TranslatorRestored), unitOfWork)
	{
		_bookTranslatorRepository = bookTranslatorRepository;
		_translatorRepository = translatorRepository;
	}


	protected override IEnumerable<BookDto> GetBooks(Guid translatorId) =>
		_bookTranslatorRepository.GetByTranslatorId(translatorId, EntityFilter.Active).Select(ba => ba.Book.ToDto());


	public ServiceResult<ContributorDto> AddTranslator(ContributorDto dto, Guid? restoredBy = null) =>
		AddContributor(dto, restoredBy);


	public ServiceResult<ContributorDto> UpdateTranslator(ContributorDto dto, Guid? updatedBy = null) =>
		UpdateContributor(dto, updatedBy);


	public ServiceResult<ContributorDto> RemoveTranslator(Guid id, Guid? removedBy = null) =>
		RemoveContributor(id, removedBy);


	public IReadOnlyList<ContributorDto> SearchTranslator(string searchItem, ContributorSearchField field) =>
		SearchContributors(searchItem, field);


	public IReadOnlyList<ContributorDto> GetAllTranslators(
		ContributorSortField sortField = ContributorSortField.FullName,
		SortDirection sortDirection = SortDirection.Ascending) =>
		GetAllContributors(_translatorRepository.GetBookCounts(), sortField, sortDirection);


	public IReadOnlyList<BookDto> GetBooksByTranslator(Guid translatorId) => GetBooksOf(translatorId);
	public IReadOnlyList<ContributorDto> GetRemovedTranslators() => GetRemovedContributors();
}