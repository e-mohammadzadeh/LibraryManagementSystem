using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.Services;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

public sealed class MainMenu
{
	private readonly AuthorManagementService _authors;
	private readonly TranslatorManagementService _translators;
	private readonly UserManagementService _users;
	private readonly BookManagementService _books;
	private readonly LoanManagementService _loans;
	private readonly IFineManagementService _fines;
	private readonly AuthenticationService _auth;
	private readonly ICurrentUserSession _session;
	private readonly IAuthorizationService _authorization;
	private readonly LibraryStatisticsService _statistics;
	private readonly IAuditLogManagementService _auditLog;
	private readonly RoleManagementService _roles;
	private readonly IMenuService _menu;


	public MainMenu(AuthorManagementService authors, TranslatorManagementService translators,
		UserManagementService users, BookManagementService books, LoanManagementService loans,
		IFineManagementService fines, AuthenticationService auth, ICurrentUserSession session,
		IAuthorizationService authorization, LibraryStatisticsService statistics, IAuditLogManagementService auditLog,
		RoleManagementService roles, IMenuService menu)
	{
		_authors = authors;
		_translators = translators;
		_users = users;
		_books = books;
		_loans = loans;
		_fines = fines;
		_auth = auth;
		_session = session;
		_authorization = authorization;
		_statistics = statistics;
		_auditLog = auditLog;
		_roles = roles;
		_menu = menu;
	}


	public MainMenuResult Run()
	{
		while (true)
		{
			MenuHelper.PrintHeader(_authorization, _statistics, _session);
			switch (MainMenuList(_menu))
			{
				case "authors":
				{
					Console.Clear();
					AuthorMenu.AuthorMenuController(_authors, _statistics, _session, _authorization,
						_menu);
					ConsoleHelper.Pause();
					break;
				}
				case "translators":
				{
					Console.Clear();
					TranslatorMenu.TranslatorMenuController(_translators, _statistics, _session,
						_authorization, _menu);
					ConsoleHelper.Pause();
					break;
				}
				case "books":
				{
					Console.Clear();
					BookMenu.BookMenuController(_authors, _translators,
						_books, _loans, _statistics, _session, _authorization,
						_menu);
					ConsoleHelper.Pause();
					break;
				}
				case "users":
				{
					Console.Clear();
					UserMenu.UserMenuController(_users, _roles, _statistics,
						_session, _authorization, _menu);
					ConsoleHelper.Pause();
					break;
				}
				case "loans":
				{
					Console.Clear();
					LoanMenu.LoanMenuController(_loans, _menu, _users,
						_books, _statistics, _session, _authorization);
					ConsoleHelper.Pause();
					break;
				}
				case "fines":
				{
					Console.Clear();
					FineMenu.FineMenuController(_fines, _users, _session,
						_statistics, _authorization, _menu);
					ConsoleHelper.Pause();
					break;
				}
				case "auditLog":
				{
					Console.Clear();
					AuditLogMenu.AuditLogMenuController(_auditLog, _menu, _authorization, _session,
						_statistics);
					ConsoleHelper.Pause();
					break;
				}
				case "logout":
				{
					ConsoleHelper.ShowResult(_auth.Logout());
					return MainMenuResult.Logout;
				}
				case "exit":
				{
					_ = _auth.Logout();
					ConsoleHelper.ShowInfo(Messages.ExitingProgram);
					return MainMenuResult.Exit;
				}
			}
		}
	}


	private static string? MainMenuList(IMenuService menuService) =>
		MenuHelper.DisplayMenu("MAIN MENU", menuService.GetChildren("main"));
}