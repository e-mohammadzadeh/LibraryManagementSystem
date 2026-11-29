using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Domain.Exceptions;

public class FineNotFoundException(Guid id) : NotFoundException("Fine", id);