using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

[RegisterService(ServiceLifetime.Scoped)]
public sealed class MainMenu
{
	private readonly IAuthenticationService _auth;
	private readonly ICurrentUserSession _session;
	private readonly IAuthorizationService _authorization;
	private readonly ILibraryStatisticsService _statistics;
	private readonly IMenuService _menu;
	private readonly AuthorMenu _authorMenu;
	private readonly TranslatorMenu _translatorMenu;
	private readonly BookMenu _bookMenu;
	private readonly UserMenu _userMenu;
	private readonly LoanMenu _loanMenu;
	private readonly FineMenu _fineMenu;
	private readonly SettingMenu _settingMenu;


	public MainMenu(IAuthenticationService auth, ICurrentUserSession session, IAuthorizationService authorization,
		ILibraryStatisticsService statistics, IMenuService menu, AuthorMenu authorMenu, TranslatorMenu translatorMenu,
		BookMenu bookMenu, UserMenu userMenu, LoanMenu loanMenu, FineMenu fineMenu, SettingMenu settingMenu)
	{
		_auth = auth;
		_session = session;
		_authorization = authorization;
		_statistics = statistics;
		_menu = menu;
		_authorMenu = authorMenu;
		_translatorMenu = translatorMenu;
		_bookMenu = bookMenu;
		_userMenu = userMenu;
		_loanMenu = loanMenu;
		_fineMenu = fineMenu;
		_settingMenu = settingMenu;
	}


	public MainMenuResult Run()
	{
		while (true)
		{
			MenuHelper.PrintHeader(_authorization, _statistics, _session);
			switch (MainMenuList())
			{
				case "authors":
				{
					Console.Clear();
					_authorMenu.Run();
					ConsoleHelper.Pause();
					break;
				}
				case "translators":
				{
					Console.Clear();
					_translatorMenu.Run();
					ConsoleHelper.Pause();
					break;
				}
				case "books":
				{
					Console.Clear();
					_bookMenu.Run();
					ConsoleHelper.Pause();
					break;
				}
				case "users":
				{
					Console.Clear();
					_userMenu.Run();
					ConsoleHelper.Pause();
					break;
				}
				case "loans":
				{
					Console.Clear();
					_loanMenu.Run();
					ConsoleHelper.Pause();
					break;
				}
				case "fines":
				{
					Console.Clear();
					_fineMenu.Run();
					ConsoleHelper.Pause();
					break;
				}
				case "setting":
				{
					Console.Clear();
					_settingMenu.Run();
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


	private string? MainMenuList() => MenuHelper.DisplayMenu("MAIN MENU", _menu.GetChildren("main"));
}