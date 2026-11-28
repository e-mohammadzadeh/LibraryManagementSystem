namespace LibraryManagementSystem.Domain.Exceptions;

public class BookNotFoundException : DomainException
{
	public BookNotFoundException(Guid bookId) : base($"Book with id '{bookId}' was not found.") { }

}