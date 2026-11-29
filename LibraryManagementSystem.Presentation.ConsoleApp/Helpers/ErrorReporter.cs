using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Domain.Exceptions;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Enums;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Helpers;

public static class ErrorReporter
{
	public static IErrorLogger Logger { get; set; } = new FileErrorLogger();
	public static bool ShowDetails { get; set; } // from appsettings, development only


	public static ErrorInfo Report(Exception ex, string? operation = null)
	{
		var info = ExceptionMapper.Map(ex);
		var reference = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
		Logger.Log(reference, info, ex, operation);

		switch (info.Kind)
		{
			case ErrorKind.Unexpected:
				ConsoleHelper.ShowError($"{info.UserMessage} Reference: {reference}");
				break;
			case ErrorKind.Unavailable:
				ConsoleHelper.ShowError(info.UserMessage);
				break;
			default:
				ConsoleHelper.ShowWarning(info.UserMessage);
				break;
		}

		if (ShowDetails) ConsoleHelper.ShowInfo(ex.ToString());
		return info;
	}
}


public static class SafeRun
{
	public static bool Try(Action action, string operation)
	{
		try
		{
			action();
			return true;
		}
		catch (Exception ex)
		{
			ErrorReporter.Report(ex, operation);
			ConsoleHelper.Pause();
			return false;
		}
	}


	public static T? Try<T>(Func<T> func, string operation)
	{
		try
		{
			return func();
		}
		catch (Exception ex)
		{
			ErrorReporter.Report(ex, operation);
			ConsoleHelper.Pause();
			return default;
		}
	}
}