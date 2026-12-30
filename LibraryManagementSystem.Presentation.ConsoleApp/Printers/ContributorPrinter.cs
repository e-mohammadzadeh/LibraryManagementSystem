using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Printers;

public enum ContributorViewMode
{
	Summary,
	Full
}

[RegisterService(typeof(IEntityPrinter<ContributorDto, ContributorViewMode>), ServiceLifetime.Singleton)]
public sealed class ContributorPrinter : EntityPrinter<ContributorDto, ContributorViewMode>
{
	protected override string EmptyMessage => Messages.NotAvailableContributor;
	protected override bool UseWarningForEmpty => true;


	protected override IReadOnlyList<DetailField<ContributorDto>> GetDetailFields(ContributorDto contributor) =>
	[
		new("First Name", c => [c.FirstName]),
		new("Last Name", c => [c.LastName]),
		new("National Code", c => [c.NationalCode]),
		new("Email", c => [c.Email]),
		new("Phone Number", c => [c.PhoneNumber]),
		new("Birth Date", c => DisplayFormat.Date(c.BirthDate)),
		new("Biography", c => [c.Biography ?? "N/A"]),
		new("Created At", c => DisplayFormat.DateTime(c.CreatedAt)),
		new("Updated At", c => DisplayFormat.NullableDateTime(c.UpdatedAt))
	];


	protected override IReadOnlyList<TableColumn<ContributorDto>> GetColumns(ContributorViewMode mode) =>
		mode switch
		{
			ContributorViewMode.Summary =>
			[
				new TableColumn<ContributorDto>("First Name", c => [c.FirstName]),
				new TableColumn<ContributorDto>("Last Name", c => [c.LastName]),
				new TableColumn<ContributorDto>("Email", c => [c.Email.ToString()]),
				new TableColumn<ContributorDto>("Biography", c => [c.Biography ?? "N/A"])
			],
			ContributorViewMode.Full =>
			[
				new TableColumn<ContributorDto>("First Name", c => [c.FirstName]),
				new TableColumn<ContributorDto>("Last Name", c => [c.LastName]),
				new TableColumn<ContributorDto>("National Code", c => [c.NationalCode]),
				new TableColumn<ContributorDto>("Email", c => [c.Email]),
				new TableColumn<ContributorDto>("Phone Number", c => [c.PhoneNumber]),
				new TableColumn<ContributorDto>("Birth Date", c => DisplayFormat.Date(c.BirthDate)),
				new TableColumn<ContributorDto>("Biography", c => [c.Biography ?? "N/A"]),
				new TableColumn<ContributorDto>("Book Count", c => [c.BookCount.ToString()])
			],
			_ => throw new ArgumentOutOfRangeException(nameof(mode))
		};
}