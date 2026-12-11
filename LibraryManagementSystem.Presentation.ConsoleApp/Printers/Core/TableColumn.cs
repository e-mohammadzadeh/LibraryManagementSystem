namespace LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;

public sealed record TableColumn<T>(string Header, Func<T, string[]> ValueSelector);