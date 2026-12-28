using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Infrastructure.ValueObjects;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

[RegisterService(ServiceLifetime.Scoped)]
public class RegisterMenu
{
	private readonly IAuthenticationService _auth;


	public RegisterMenu(IAuthenticationService auth)
	{
		_auth = auth;
	}

	public AuthUserDto? Show()
	{
		Console.Clear();
		Console.WriteLine(new string('=', 30) + " CREATE ACCOUNT " + new string('=', 30));

		var fields = ContributorMenu.PromptForContributorDto(PersonInputKind.User);
		if (fields is null)
		{
			ConsoleHelper.ShowInfo(Messages.RegistrationCancelled);
			return null;
		}

		var newPassword = ConsoleHelper.GetValidPassword(string.Format(Messages.EnterPasswordPrompt, "new"));
		if (newPassword is null) return null;

		while (true)
		{
			var confirmPassword = ConsoleHelper.GetValidPassword(Messages.PasswordConfirmation);
			if (confirmPassword is null) return null;
			if (newPassword == confirmPassword) break;
			ConsoleHelper.ShowError(Messages.PasswordMatchedFailed);
		}

		var dto = new UserDto
		{
			FirstName = fields.FirstName,
			LastName = fields.LastName,
			NationalCode = fields.NationalCode,
			Email = Email.Create(fields.Email),
			PhoneNumber = PhoneNumber.Create(fields.PhoneNumber),
			BirthDate = fields.BirthDate,
			Password = newPassword
		};

		var result = _auth.Register(dto);

		if (!result.IsSuccess || result.Data is null)
		{
			ConsoleHelper.ShowError(result.Message ?? Messages.UserRegistrationFailed);
			return null;
		}

		if (result.IsWarning)
			ConsoleHelper.ShowWarning(result.Message!);
		else
			ConsoleHelper.ShowSuccess(result.Message ?? Messages.UserRegistrationSuccessfully);

		ConsoleHelper.ShowSuccess(string.Format(Messages.RegistrationSuccessLoginPrompt, result.Data.FullName));
		return result.Data;
	}
}