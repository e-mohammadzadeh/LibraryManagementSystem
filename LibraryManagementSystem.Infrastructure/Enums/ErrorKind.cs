namespace LibraryManagementSystem.Infrastructure.Enums;

public enum ErrorKind
{
	Validation,
	NotFound,
	Conflict,
	Forbidden,
	BusinessRule,
	Unavailable,
	Unexpected
}