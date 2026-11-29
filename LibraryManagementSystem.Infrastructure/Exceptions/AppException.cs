using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Infrastructure.Exceptions;

public abstract class AppException : Exception
{
	protected AppException(string message, ErrorKind kind, string code, Exception? innerException = null) : base(message, innerException)
	{
		Kind = kind;
		Code = code;
	}


	public ErrorKind Kind { get; }
	public string Code { get; }
}