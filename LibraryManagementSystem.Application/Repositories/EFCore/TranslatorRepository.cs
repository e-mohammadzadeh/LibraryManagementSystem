using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Persistence;

namespace LibraryManagementSystem.Application.Repositories.EFCore;

public class TranslatorRepository : ContributorRepository<Translator>, ITranslatorRepository
{
	public TranslatorRepository(LibraryDbContext context) : base(context) { }
}