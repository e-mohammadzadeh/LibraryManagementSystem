using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

public sealed class AuditLogMenu
{
	private readonly IAuditLogManagementService _auditLogs;
	private readonly IMenuService _menu;
	private readonly IAuthorizationService _authorization;
	private readonly ICurrentUserSession _session;
	private readonly ILibraryStatisticsService _statistics;
	private readonly AuditLogPrinter _auditLogPrinter;


	public AuditLogMenu(IAuditLogManagementService auditLogs, IMenuService menu, IAuthorizationService authorization,
		ICurrentUserSession session, ILibraryStatisticsService statistics, AuditLogPrinter auditLogPrinter)
	{
		_auditLogs = auditLogs;
		_menu = menu;
		_authorization = authorization;
		_session = session;
		_statistics = statistics;
		_auditLogPrinter = auditLogPrinter;
	}


	public void Run()
	{
		if (!_authorization.CanAccessAuditLogManagement()) return;
		while (true)
		{
			MenuHelper.PrintHeader(_authorization, _statistics, _session);
			switch (AuditLogMenuList())
			{
				case "auditLog.view":
				{
					Console.Clear();
					_auditLogPrinter.PrintTable(_auditLogs.GetAll());
					ConsoleHelper.Pause();
					break;
				}
				case "auditLog.back":
				{
					ConsoleHelper.ShowInfo(Messages.BackToMainMenu);
					return;
				}
			}
		}
	}


	private string? AuditLogMenuList() => MenuHelper.DisplayMenu("AUDIT LOG MENU", _menu.GetChildren("auditLog"));
}