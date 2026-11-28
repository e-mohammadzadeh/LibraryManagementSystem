using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Domain.Exceptions;

public abstract class AppException : Exception
{
	protected AppException(string message, ErrorKind kind, string code, Exception? inner = null) : base(message, inner)
	{
		Kind = kind;
		Code = code;
	}


	public ErrorKind Kind { get; }
	public string Code { get; }
}


public class DomainException(string message, Exception? inner = null)
	: AppException(message, ErrorKind.BusinessRule, "BUSINESS_RULE", inner);


public class ValidationException(string field, string message)
	: AppException(message, ErrorKind.Validation, "VALIDATION")
{
	public string Field { get; } = field;
}


public class NotFoundException(string entity, Guid id)
	: AppException($"{entity} with id '{id}' was not found.", ErrorKind.NotFound, "NOT_FOUND");


public class DuplicateValueException(string field, string message, Exception inner)
	: AppException(message, ErrorKind.Conflict, "DUPLICATE_" + field.ToUpperInvariant(), inner);


public class ReferencedRecordException(string message, Exception inner)
	: AppException(message, ErrorKind.Conflict, "REFERENCED", inner);


public class ConcurrencyConflictException(string message, Exception inner)
	: AppException(message, ErrorKind.Conflict, "CONCURRENCY", inner);


public class DatabaseUnavailableException(string message, Exception inner)
	: AppException(message, ErrorKind.Unavailable, "DB_UNAVAILABLE", inner);