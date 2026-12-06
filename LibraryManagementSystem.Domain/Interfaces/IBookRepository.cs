using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.ValueObjects;
using System.Linq.Expressions;

namespace LibraryManagementSystem.Domain.Interfaces;

public interface IBookRepository
{
	void Add(Book book);
	Book? GetById(Guid id, EntityFilter filter);
	Book? GetByISBN(ISBN isbn, EntityFilter filter = EntityFilter.Active);
	IReadOnlyList<Book> GetAll(EntityFilter filter);
	IReadOnlyList<Book> GetByAuthorId(Guid authorId, EntityFilter filter);
	IReadOnlyList<Book> GetByTranslatorId(Guid translatorId, EntityFilter filter);
	bool Exists(Expression<Func<Book, bool>> predicate, Guid? excludeId = null);
	bool ExistsIncludingRemoved(Expression<Func<Book, bool>> predicate, Guid? excludeId = null);
	void Remove(Book book);
	void Update(Book book);
	void Restore(Book book, Guid? updatedByUserId = null);
	bool TryTakeCopy(Guid bookId);
	bool TryReturnCopy(Guid bookId);
}