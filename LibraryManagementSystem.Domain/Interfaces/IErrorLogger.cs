using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Domain.Interfaces;

public interface IErrorLogger
{
	void Log(string reference, ErrorInfo info, Exception ex, string? operation);
}