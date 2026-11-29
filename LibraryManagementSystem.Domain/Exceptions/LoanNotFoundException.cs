using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Domain.Exceptions;

public class LoanNotFoundException(Guid id) : NotFoundException("Loan", id);