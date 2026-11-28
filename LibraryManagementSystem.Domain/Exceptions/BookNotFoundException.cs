namespace LibraryManagementSystem.Domain.Exceptions;

public class BookNotFoundException : NotFoundException
{
	public BookNotFoundException(Guid bookId) : base("Book", bookId) { }
}