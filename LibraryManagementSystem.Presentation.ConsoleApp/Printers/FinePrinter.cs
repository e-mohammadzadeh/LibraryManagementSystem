using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Printers;

[RegisterService(typeof(IEntityPrinter<FineDto, DefaultViewMode>), ServiceLifetime.Singleton)]
public sealed class FinePrinter : EntityPrinter<FineDto, DefaultViewMode>
{
	protected override string EmptyMessage => Messages.FineNotFound;


	protected override IReadOnlyList<DetailField<FineDto>> GetDetailFields(FineDto fine) =>
	[
		new("Fine ID", f => [f.Id.ToString()]),
		new("Loan ID", f => [f.LoanId.ToString()[..8]]),
		new("User ID", f => [f.UserId.ToString()[..8]]),
		new("User", f => [f.UserFullName]),
		new("Book", f => [f.BookName]),
		new("Overdue Days", f => [f.OverdueDays.ToString()]),
		new("Amount", f => [f.Money.ToString()]),
		new("Status", f => [f.Status.ToString()]),
		new("Reason", f => [GetReasonText(f)]),
		new("Created At", f => DisplayFormat.DateTime(f.CreatedAt)),
		new("Updated At", f => DisplayFormat.NullableDateTime(f.UpdatedAt)),
		new("Paid At", f => DisplayFormat.NullableDateTime(f.PaidAt))
	];


	protected override IReadOnlyList<TableColumn<FineDto>> GetColumns(DefaultViewMode mode) =>
	[
		new("Loan ID", f => [f.LoanId.ToString()[..8]]),
		new("User", f => DisplayFormat.Text(f.UserFullName, 35)),
		new("Book", f => DisplayFormat.Text(f.BookName, 40)),
		new("Amount", f => [f.Money.ToString()]),
		new("Days", f => [f.OverdueDays.ToString()]),
		new("Status", f => [f.Status.ToString()])
	];


	private static string GetReasonText(FineDto f) => f.ReasonCode switch
	{
		FineReasonCode.OverdueReturn => $"Overdue return for book \"{f.BookName}\".",
		FineReasonCode.DamagedBook => $"Book \"{f.BookName}\" returned damaged.",
		FineReasonCode.LostBook => $"Book \"{f.BookName}\" was lost.",
		_ => f.ReasonCode.ToString()
	};
}