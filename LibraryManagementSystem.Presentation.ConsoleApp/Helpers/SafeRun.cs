namespace LibraryManagementSystem.Presentation.ConsoleApp.Helpers;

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


	public static bool TryGet<T>(Func<T> func, string operation, out T? result)
	{
		try
		{
			result = func();
			return true;
		}
		catch (Exception ex)
		{
			result = default;
			ErrorReporter.Report(ex, operation);
			ConsoleHelper.Pause();
			return false;
		}
	}


	public static void Screen(Action action, string operation)
	{
		Console.Clear();
		try
		{
			action();
		}
		catch (Exception ex)
		{
			ErrorReporter.Report(ex, operation);
		}

		ConsoleHelper.Pause();
	}
}