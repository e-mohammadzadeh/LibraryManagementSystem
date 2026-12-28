using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Infrastructure.ValueObjects;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

[RegisterService(ServiceLifetime.Scoped)]
public class LoginMenu
{
	private readonly IAuthenticationService _auth;
	private readonly IMenuService _menu;
	private readonly RegisterMenu _registerMenu;


	public LoginMenu(IAuthenticationService auth, IMenuService menu, RegisterMenu registerMenu)
	{
		_auth = auth;
		_menu = menu;
		_registerMenu = registerMenu;
	}


	public AuthUserDto? Run()
	{
		while (true)
		{
			switch (LoginMenuList(_menu))
			{
				case "login":
				{
					Console.Clear();
					var loggedInUser = PerformLogin();
					if (loggedInUser is not null) return loggedInUser;
					ConsoleHelper.Pause();
					break;
				}
				case "create-account":
				{
					Console.Clear();
					var registeredUser = _registerMenu.Show();
					if (registeredUser is not null) return registeredUser;
					ConsoleHelper.Pause();
					break;
				}
				case "exit":
				{
					ConsoleHelper.ShowInfo(Messages.ExitingProgram);
					return null;
				}
			}
		}
	}


	private static string? LoginMenuList(IMenuService menuService) =>
		MenuHelper.DisplayMenu("LOGIN MENU", menuService.GetChildren("login"));


	private AuthUserDto? PerformLogin()
	{
		while (true)
		{
			Console.WriteLine(new string('=', 35) + " LOGIN MENU " + new string('=', 35));
			Console.WriteLine("Please log in to access the Library Management System.\n");
			var email = ConsoleHelper.GetValidEmail(Messages.EnterEmailPrompt);
			if (email is null) return null;

			var password =
				ConsoleHelper.GetValidPassword(string.Format(Messages.EnterPasswordPrompt, "").Replace("  ", " "));
			if (password is null) return null;
			var result = _auth.Login(Email.Create(email), password);
			if (result is { IsSuccess: true, Data: not null })
			{
				var lastLogin = result.Data.LastLoginDate;
				ConsoleHelper.ShowSuccess(lastLogin is not null
					? $"\nWelcome back, {result.Data.FullName}! Your last login was on {lastLogin:f}."
					: $"\nWelcome, {result.Data.FullName}! This is your first login.");
				return result.Data;
			}

			ConsoleHelper.ShowError(result.Message ?? Messages.LoginFailed);
		}
	}
}