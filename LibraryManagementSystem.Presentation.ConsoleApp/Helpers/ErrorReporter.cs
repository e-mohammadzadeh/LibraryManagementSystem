using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Domain.Exceptions;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Helpers;

public static class ErrorReporter
{
	public static bool ShowDetails { get; set; }


	public static ErrorInfo Report(Exception ex, string? operation = null)
	{
		var info = ExceptionMapper.Map(ex);

		switch (info.Kind)
		{
			case ErrorKind.Unexpected:
			case ErrorKind.Unavailable:
				ConsoleHelper.ShowError(info.UserMessage);
				break;
			default:
				ConsoleHelper.ShowWarning(info.UserMessage);
				break;
		}

		if (ShowDetails) ConsoleHelper.ShowInfo($"[{info.Code}] {operation}{Environment.NewLine}{ex}");

		// TODO (next version): write operation, info and ex to a log file here.
		return info;
	}
}