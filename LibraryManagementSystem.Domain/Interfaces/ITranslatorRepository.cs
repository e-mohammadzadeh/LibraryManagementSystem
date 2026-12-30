using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Domain.Interfaces;

public interface ITranslatorRepository : IContributorRepository<Translator>
{
	IReadOnlyDictionary<Guid, int> GetBookCounts();
}