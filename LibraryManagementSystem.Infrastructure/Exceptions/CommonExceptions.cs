using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Infrastructure.Exceptions;

public class ValidationException : AppException
{
	public ValidationException(string field, string message, Exception? inner = null)
		: base(message, ErrorKind.Validation, "VALIDATION", inner)
	{
		Field = field;
	}


	public string Field { get; }
}


public class NotFoundException(string entity, Guid id)
	: AppException($"The requested {entity.ToLowerInvariant()} was not found.", ErrorKind.NotFound, "NOT_FOUND")
{
	public string Entity { get; } = entity;
	public Guid Id { get; } = id;
}


public class AccessDeniedException(string message)
	: AppException(message, ErrorKind.Forbidden, "ACCESS_DENIED");


public class DuplicateValueException(string field, string message, Exception inner)
	: AppException(message, ErrorKind.Conflict, "DUPLICATE_" + field.ToUpperInvariant(), inner)
{
	public string Field { get; } = field;
}


public class ReferencedRecordException(string message, Exception inner)
	: AppException(message, ErrorKind.Conflict, "REFERENCED", inner);


public class ConcurrencyConflictException(string message, Exception inner)
	: AppException(message, ErrorKind.Conflict, "CONCURRENCY", inner);


public class DatabaseUnavailableException(string message, Exception inner)
	: AppException(message, ErrorKind.Unavailable, "DB_UNAVAILABLE", inner);