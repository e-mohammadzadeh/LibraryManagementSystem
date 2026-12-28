using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Printers;


public enum BookViewMode {
	PublicCatalog, // Shows "Available" / "Not available"
	StaffCatalog   // Shows "3/5" exact copy counts
}


[RegisterService(typeof(IEntityPrinter<BookDto, BookViewMode>), ServiceLifetime.Singleton)]
public sealed class BookPrinter : EntityPrinter<BookDto, BookViewMode> 
{
	protected override string EmptyMessage => Messages.NotAvailableBook;
	protected override int DetailLabelWidth => 22;
	protected override int DetailValueWidth => 55;


	protected override IReadOnlyList<DetailField<BookDto>> GetDetailFields(BookDto details) =>
	[
		new("Title", d => [d.Title]),
		new("ISBN", d => [d.ISBN]),
		new("Author(s)", d => DisplayFormat.List(d.Authors, a => $"{a.FirstName} {a.LastName}")),
		new("Author Email(s)", d => DisplayFormat.List(d.Authors, a => a.Email.ToString())),
		new("Translator(s)", d => DisplayFormat.List(d.Translators, t => $"{t.FirstName} {t.LastName}")),
		new("Translator Email(s)", d => DisplayFormat.List(d.Translators, t => t.Email.ToString())),
		new("Publication Date", d => DisplayFormat.Date(d.PublishDate)),
		new("Total Copies", d => [d.TotalCopies.ToString()]),
		new("Available Copies", d => [d.AvailableCopies.ToString()]),
		new("Genre", d => [d.Genre.ToString()]),
		new("Original Language", d => [d.OriginalLanguage.ToString()]),
		new("Translated Language", d => [d.TranslatedLanguage?.ToString() ?? "N/A"]),
		new("Publisher", d => DisplayFormat.Text(d.Publisher)),
		new("Description", d => DisplayFormat.Lines(d.Description)),
		new("Created At", d => DisplayFormat.DateTime(d.CreatedAt)),
		new("Updated At", d => DisplayFormat.NullableDateTime(d.UpdatedAt))
	];

	protected override IReadOnlyList<TableColumn<BookDto>> GetColumns(BookViewMode mode) =>
	[
		new("Book Name", b => DisplayFormat.Text(b.Title, ValidationConstants.BookNameWrapWidthInTable)),
		new("ISBN", b => [b.ISBN]),
		new("Author(s)", b => DisplayFormat.List(b.Authors, a => $"{a.FirstName} {a.LastName}")),
		new("Translator(s)", b => DisplayFormat.List(b.Translators, t => $"{t.FirstName} {t.LastName}")),
		new("Genre", b => [b.Genre.ToString()]),
		new("Publish Date", b => DisplayFormat.Date(b.PublishDate)),
		new("Description", b => DisplayFormat.Text(b.Description, ValidationConstants.DescriptionWrapWidthInTable)),
		new("Publisher", b => DisplayFormat.Text(b.Publisher, ValidationConstants.DescriptionWrapWidthInTable, "-")),
		new("Availability", b => mode == BookViewMode.StaffCatalog
			? [$"{b.AvailableCopies}/{b.TotalCopies}"]
			: [b.AvailableCopies > 0 ? "Available" : "Not available"])
	];

	public void PrintLoanHistory(IReadOnlyList<LoanDto> loans, LoanPrinter loanPrinter)
	{
		if (loans.Count == 0)
		{
			ConsoleHelper.ShowInfo(Messages.NoLoanHistoryForBook);
			return;
		}

		Console.WriteLine($"\nLoan History ({loans.Count} loans):");
		loanPrinter.PrintTable(loans, clearConsole: false);
	}
}