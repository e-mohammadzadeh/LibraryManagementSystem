using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Domain.Exceptions;

public sealed class FileErrorLogger : IErrorLogger
{
	private readonly string _directory = Path.Combine(AppContext.BaseDirectory, "logs");
	private readonly object _lock = new();


	public void Log(string reference, ErrorInfo info, Exception ex, string? operation)
	{
		try
		{
			lock (_lock)
			{
				Directory.CreateDirectory(_directory);
				var file = Path.Combine(_directory, $"errors-{DateTime.UtcNow:yyyyMMdd}.log");
				var level = info.IsExpected ? "WARN" : "ERROR";
				File.AppendAllText(file,
					$"[{DateTime.UtcNow:O}] {level} {reference} {info.Kind}/{info.Code} op={operation}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
			}
		}
		catch
		{
			/* logging must never crash the app */
		}
	}
}