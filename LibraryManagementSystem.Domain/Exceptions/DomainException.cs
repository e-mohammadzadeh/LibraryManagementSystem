using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Domain.Exceptions;

public class DomainException : AppException
{
	public class DomainException(string message, Exception? inner = null)
		: AppException(message, ErrorKind.BusinessRule, "BUSINESS_RULE", inner);
}