namespace LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;

public sealed record DetailField<T>(string Label, Func<T, string[]> ValueSelector);