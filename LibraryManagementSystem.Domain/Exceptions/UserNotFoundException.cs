using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Domain.Exceptions;

public class UserNotFoundException(Guid id) : NotFoundException("User", id);