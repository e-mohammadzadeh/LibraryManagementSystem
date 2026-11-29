using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Domain.Exceptions;

public class AuthorNotFoundException(Guid id) : NotFoundException("Author", id);