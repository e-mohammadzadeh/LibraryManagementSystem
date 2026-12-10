using LibraryManagementSystem.Application.Services;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.ValueObjects;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

public class LoginMenu
{
	private readonly AuthenticationService _auth;


	public LoginMenu(AuthenticationService auth) => _auth = auth;


	public AuthUserDto? Run()
	{
		while (true)
		{
			Console.Clear();
			Console.WriteLine(new string('=', 35) + " LOGIN MENU " + new string('=', 35));
			Console.WriteLine("1. Login");
			Console.WriteLine("2. Create Account");
			Console.WriteLine("3. Exit");
			Console.WriteLine(new string('=', 82));

			var choice = ConsoleHelper.ReadInt(Messages.MainMenuQuestion, 1, 3, allowCancel: false);
			if (choice is null) return null;

			switch (choice.Value)
			{
				case 1:
				{
					Console.Clear();
					var loggedInUser = PerformLogin();
					if (loggedInUser is not null) return loggedInUser;
					ConsoleHelper.Pause();
					break;
				}
				case 2:
				{
					Console.Clear();
					var registeredUser = RegisterMenu.Show(_auth);
					if (registeredUser is not null) return registeredUser;
					ConsoleHelper.Pause();
					break;
				}
				case 3:
				{
					ConsoleHelper.ShowInfo(Messages.ExitingProgram);
					return null;
				}
			}
		}
	}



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
				ConsoleHelper.ShowSuccess(result.Data.LastLoginDate is not null
					? $"\nWelcome back, {result.Data.FullName}! Your last login was on {result.Data.LastLoginDate:f}."
					: $"\nWelcome, {result.Data.FullName}! This is your first login.");
				return result.Data;
			}

			ConsoleHelper.ShowError(result.Message ?? Messages.LoginFailed);
		}
	}
}