using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Printers;

[RegisterService(typeof(IEntityPrinter<LoanDto, DefaultViewMode>), ServiceLifetime.Singleton)]
public sealed class LoanPrinter : EntityPrinter<LoanDto, DefaultViewMode>
{
	protected override string EmptyMessage => Messages.NotAvailableLoan;


	protected override IReadOnlyList<DetailField<LoanDto>> GetDetailFields(LoanDto loan) =>
	[
		new("ID", l => [l.Id.ToString()]),
		new("Book Name", l => [l.BookName]),
		new("Book Id", l => [l.BookId.ToString()]),
		new("User Name", l => [l.UserName]),
		new("User Id", l => [l.UserId.ToString()]),
		new("Borrow Date", l => DisplayFormat.Date(l.BorrowDate)),
		new("Due Date", l => DisplayFormat.Date(l.DueDate)),
		new("Return Date", l => DisplayFormat.NullableDate(l.ReturnDate)),
		new("Status", l => [l.Status.ToString()]),
		new("Renewal Count", l => [l.RenewalCount.ToString()]),
		new("Created At", l => DisplayFormat.DateTime(l.CreatedAt)),
		new("Updated At", l => DisplayFormat.NullableDateTime(l.UpdatedAt))
	];


	protected override IReadOnlyList<TableColumn<LoanDto>> GetColumns(DefaultViewMode mode) =>
	[
		new("Book", l => DisplayFormat.Text(l.BookName, 40)),
		new("User", l => DisplayFormat.Text(l.UserName, 35)),
		new("Borrow Date", l => DisplayFormat.Date(l.BorrowDate)),
		new("Return Date", l => DisplayFormat.NullableDate(l.ReturnDate)),
		new("Due Date", l => DisplayFormat.Date(l.DueDate)),
		new("Status", l => [l.Status.ToString()]),
		new("Overdue", l => [l.OverdueDays > 0 ? $"{l.OverdueDays} days" : "No"])
	];
}