using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Services;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

public static class AuditLogMenu
{
	public static void AuditLogMenuController(IAuditLogManagementService auditLogManagementService,
		IMenuService menuService, IAuthorizationService authorization, ICurrentUserSession session,
		LibraryStatisticsService statisticsService)
	{
		if (!authorization.CanAccessAuditLogManagement()) return;
		while (true)
		{
			MenuHelper.PrintHeader(authorization, statisticsService, session);
			switch (AuditLogMenuList(menuService))
			{
				case "auditLog.view":
				{
					Console.Clear();
					AuditLogPrinter.PrintTable(auditLogManagementService.GetAll());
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


	private static string? AuditLogMenuList(IMenuService menuService) =>
		MenuHelper.DisplayMenu("AUDIT LOG MENU", menuService.GetChildren("auditLog"));
}