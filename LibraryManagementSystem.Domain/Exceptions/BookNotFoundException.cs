using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Domain.Exceptions;

public class BookNotFoundException(Guid id) : NotFoundException("Book", id);