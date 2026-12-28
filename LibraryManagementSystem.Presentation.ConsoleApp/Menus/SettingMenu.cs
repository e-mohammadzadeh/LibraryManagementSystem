using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Application.Seeders.Models;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

[RegisterService(ServiceLifetime.Scoped)]
public sealed class SettingMenu
{
	private readonly IAuditLogManagementService _auditLogs;
	private readonly IMenuService _menu;
	private readonly IAuthorizationService _authorization;
	private readonly ICurrentUserSession _session;
	private readonly ILibraryStatisticsService _statistics;
	private readonly AuditLogPrinter _auditLogPrinter;
	private readonly IInitialDataSeeder _initialDataSeeder;


	public SettingMenu(IAuditLogManagementService auditLogs, IMenuService menu, IAuthorizationService authorization,
		ICurrentUserSession session, ILibraryStatisticsService statistics, AuditLogPrinter auditLogPrinter,
		IInitialDataSeeder initialDataSeeder)
	{
		_auditLogs = auditLogs;
		_menu = menu;
		_authorization = authorization;
		_session = session;
		_statistics = statistics;
		_auditLogPrinter = auditLogPrinter;
		_initialDataSeeder = initialDataSeeder;
	}


	public void Run()
	{
		if (!_authorization.CanAccessSettingManagement()) return;
		while (true)
		{
			MenuHelper.PrintHeader(_authorization, _statistics, _session);
			switch (SettingMenuList())
			{
				case "setting.auditLog":
				{
					Console.Clear();
					AuditLogMenu();
					ConsoleHelper.Pause();
					break;
				}
				case "setting.initialize-data":
				{
					var data = InitialDataLoader.Load();
					var result = _initialDataSeeder.Initialize(data, _session);

					Console.WriteLine("Initial data initialization completed.");

					Console.WriteLine($"Authors:     {result.AuthorsCreated} created, {result.AuthorsSkipped} skipped");
					Console.WriteLine(
						$"Translators: {result.TranslatorsCreated} created, {result.TranslatorsSkipped} skipped");
					Console.WriteLine($"Books:       {result.BooksCreated} created, {result.BooksSkipped} skipped");
					Console.WriteLine($"Users:       {result.UsersCreated} created, {result.UsersSkipped} skipped");

					if (result.Errors.Count > 0)
					{
						Console.WriteLine("\nErrors:");

						foreach (var error in result.Errors) Console.WriteLine($"- {error}");
					}

					break;
				}
				case "setting.initialize-data.back":
				{
					ConsoleHelper.ShowInfo(Messages.BackToMainMenu);
					return;
				}
			}
		}
	}


	private string? SettingMenuList() => MenuHelper.DisplayMenu("SETTING MENU", _menu.GetChildren("setting"));


	private void AuditLogMenu()
	{
		while (true)
		{
			ConsoleHelper.ClearConsole();
			switch (AuditLogMenuList())
			{
				case "setting.auditLog.view":
				{
					Console.Clear();
					_auditLogPrinter.PrintTable(_auditLogs.GetAll());
					ConsoleHelper.Pause();
					break;
				}
				case "setting.auditLog.back":
				{
					ConsoleHelper.ShowInfo(Messages.BackToSettingMenu);
					return;
				}
			}
		}
	}


	private string? AuditLogMenuList() =>
		MenuHelper.DisplayMenu("AUDIT LOG MENU", _menu.GetChildren("setting.auditLog"));
}