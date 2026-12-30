using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Domain.Interfaces;

public interface IAuthorRepository : IContributorRepository<Author>
{
	IReadOnlyDictionary<Guid, int> GetBookCounts();
}

