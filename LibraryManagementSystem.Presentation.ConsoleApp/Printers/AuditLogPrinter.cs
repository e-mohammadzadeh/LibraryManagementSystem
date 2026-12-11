using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Printers;

public sealed class AuditLogPrinter : EntityPrinter<AuditLogDto, DefaultViewMode>
{
	protected override string EmptyMessage => Messages.NotAvailableAuditLog;
	protected override bool UseWarningForEmpty => true;


	protected override IReadOnlyList<DetailField<AuditLogDto>> GetDetailFields(AuditLogDto log) =>
	[
		new("Date & Time", l => DisplayFormat.DateTime(l.OccurredAt)),
		new("Performed By", l => DisplayFormat.Text(l.PerformedByName, 25)),
		new("User ID", l => [l.PerformedByUserId.ToString() ?? "N/A"]),
		new("Action", l => DisplayFormat.Text(l.Action.ToString(), 20)),
		new("Entity", l => [l.EntityType]),
		new("Entity ID", l => [l.EntityId.ToString()]),
		new("Details", l => DisplayFormat.Lines(l.Details))
	];


	protected override IReadOnlyList<TableColumn<AuditLogDto>> GetColumns(DefaultViewMode mode) =>
	[
		new("Date & Time", l => DisplayFormat.DateTime(l.OccurredAt)),
		new("Performed By", l => DisplayFormat.Text(l.PerformedByName, 25)),
		new("User ID", l => [l.PerformedByUserId.ToString() ?? "N/A"]),
		new("Action", l => DisplayFormat.Text(l.Action.ToString(), 20)),
		new("Entity", l => [l.EntityType]),
		new("Entity ID", l => [l.EntityId.ToString()]),
		new("Details", l => DisplayFormat.Text(l.Details, 40))
	];
}