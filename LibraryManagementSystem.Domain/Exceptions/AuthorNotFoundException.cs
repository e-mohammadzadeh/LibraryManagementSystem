namespace LibraryManagementSystem.Domain.Exceptions;

public class AuthorNotFoundException : NotFoundException
{
	public AuthorNotFoundException(Guid authorId) : base("Author", authorId) { }
}