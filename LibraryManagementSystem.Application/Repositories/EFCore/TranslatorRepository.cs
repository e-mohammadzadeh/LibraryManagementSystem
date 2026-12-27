using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Repositories.EFCore;

[RegisterService(typeof(ITranslatorRepository), ServiceLifetime.Scoped)]
public class TranslatorRepository : ContributorRepository<Translator>, ITranslatorRepository
{
	public TranslatorRepository(LibraryDbContext context) : base(context) { }
}