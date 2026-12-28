using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Printers;

public enum UserViewMode 
{
	Summary,
	Membership,
	Full
}

[RegisterService(typeof(IEntityPrinter<UserDto, UserViewMode>), ServiceLifetime.Singleton)]
public sealed class UserPrinter : EntityPrinter<UserDto, UserViewMode>
{
	protected override string EmptyMessage => Messages.NotAvailableUser;

	protected override IReadOnlyList<DetailField<UserDto>> GetDetailFields(UserDto user) =>
	[
		new("Name", u => [u.FullName]),
		new("National Code", u => [u.NationalCode]),
		new("Email", u => [u.Email]),
		new("Phone Number", u => [u.PhoneNumber]),
		new("Birth Date", u => DisplayFormat.Date(u.BirthDate)),
		new("Role", u => [u.RoleName.ToString()]),
		new("Active From", u => DisplayFormat.Date(u.MembershipStartDate)),
		new("Active Until", u => DisplayFormat.Date(u.MembershipExpiryDate)),
		new("Is Active", u => DisplayFormat.Bool(u.IsActive)),
		new("Created At", u => DisplayFormat.DateTime(u.CreatedAt)),
		new("Updated At", u => DisplayFormat.NullableDateTime(u.UpdatedAt)),
		new("Last Login", u => DisplayFormat.NullableDateTime(u.LastLoginDate, "Never"))
	];


	protected override IReadOnlyList<TableColumn<UserDto>> GetColumns(UserViewMode mode) => mode switch
	{
		UserViewMode.Summary =>
		[
			new TableColumn<UserDto>("User Name", u => DisplayFormat.Text(u.FullName, 20)),
			new TableColumn<UserDto>("Email", u => DisplayFormat.Text(u.Email, 30)),
			new TableColumn<UserDto>("Role", u => [u.RoleName.ToString()]),
			new TableColumn<UserDto>("Is Active", u => DisplayFormat.Bool(u.IsActive))
		],
		UserViewMode.Membership =>
		[
			new TableColumn<UserDto>("User Name", u => DisplayFormat.Text(u.FullName, 20)),
			new TableColumn<UserDto>("Email", u => DisplayFormat.Text(u.Email, 30)),
			new TableColumn<UserDto>("Role", u => [u.RoleName.ToString()]),
			new TableColumn<UserDto>("Is Active", u => DisplayFormat.Bool(u.IsActive)),
			new TableColumn<UserDto>("Active From", u => DisplayFormat.Date(u.MembershipStartDate)),
			new TableColumn<UserDto>("Active Until", u => DisplayFormat.Date(u.MembershipExpiryDate))
		],
		UserViewMode.Full =>
		[
			new TableColumn<UserDto>("User Name", u => DisplayFormat.Text(u.FullName, 20)),
			new TableColumn<UserDto>("National Code", u => [u.NationalCode]),
			new TableColumn<UserDto>("Email", u => DisplayFormat.Text(u.Email, 30)),
			new TableColumn<UserDto>("Phone", u => [u.PhoneNumber]),
			new TableColumn<UserDto>("Role", u => [u.RoleName.ToString()]),
			new TableColumn<UserDto>("Birth Date", u => DisplayFormat.Date(u.BirthDate)),
			new TableColumn<UserDto>("Active From", u => DisplayFormat.Date(u.MembershipStartDate)),
			new TableColumn<UserDto>("Active Until", u => DisplayFormat.Date(u.MembershipExpiryDate)),
			new TableColumn<UserDto>("Is Active", u => DisplayFormat.Bool(u.IsActive)),
			new TableColumn<UserDto>("Should Remove", u => DisplayFormat.Bool(u.ShouldRemove)),
			new TableColumn<UserDto>("Last Login", u => DisplayFormat.NullableDateTime(u.LastLoginDate, "Never")),
			new TableColumn<UserDto>("Updated At", u => DisplayFormat.NullableDateTime(u.UpdatedAt))
		],
		_ => throw new ArgumentOutOfRangeException(nameof(mode))
	};
}