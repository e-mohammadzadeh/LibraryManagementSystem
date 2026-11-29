using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Domain.Exceptions;

public class PersonNotFoundException(Guid id) : NotFoundException("Person", id);