namespace LibraryManagementSystem.Domain.Exceptions;

public class DomainRuleExceptions
{
	public class BookAuthorNotFoundException(Guid authorId, Guid bookId)
		: DomainException($"Author with id {authorId} and book with id {bookId} was not found.");

	public class MembershipExpiredException(string memberName)
		: DomainException($"Membership of '{memberName}' has expired.");

	public class BookNotAvailableException(string bookTitle)
		: DomainException($"Book '{bookTitle}' is not available for borrowing.");
}