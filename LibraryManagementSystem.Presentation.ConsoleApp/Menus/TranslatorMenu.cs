using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Sort;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

public class TranslatorMenu
{
	private readonly ITranslatorManagementService _translators;
	private readonly ILibraryStatisticsService _statistics;
	private readonly ICurrentUserSession _session;
	private readonly IAuthorizationService _authorization;
	private readonly IMenuService _menu;


	public TranslatorMenu(ITranslatorManagementService translators, ILibraryStatisticsService statistics,
		ICurrentUserSession session, IAuthorizationService authorization, IMenuService menu)
	{
		_translators = translators;
		_statistics = statistics;
		_session = session;
		_authorization = authorization;
		_menu = menu;
	}


	public void Run()
	{
		if (!_authorization.CanAccessContributorManagement()) return;
		while (true)
		{
			MenuHelper.PrintHeader(_authorization, _statistics, _session);
			switch (TranslatorMenuList())
			{
				case "translators.add":
				{
					Console.Clear();
					AddTranslator();
					ConsoleHelper.Pause();
					break;
				}
				case "translators.edit":
				{
					Console.Clear();
					EditTranslator();
					ConsoleHelper.Pause();
					break;
				}
				case "translators.remove":
				{
					Console.Clear();
					RemoveTranslator();
					ConsoleHelper.Pause();
					break;
				}
				case "translators.search":
				{
					SearchTranslator();
					ConsoleHelper.Pause();
					break;
				}
				case "translators.sort":
				{
					SortTranslators();
					ConsoleHelper.Pause();
					break;
				}
				case "translators.view":
				{
					ViewTranslators();
					ConsoleHelper.Pause();
					break;
				}
				case "translators.back":
				{
					ConsoleHelper.ShowInfo(Messages.BackToMainMenu);
					return;
				}
			}
		}
	}


	private string? TranslatorMenuList() => MenuHelper.DisplayMenu("TRANSLATOR MENU", _menu.GetChildren("translators"));


	private void AddTranslator()
	{
		Console.WriteLine(new string('=', 36) + " ADDING TRANSLATOR MENU " + new string('=', 36));
		var translatorDto = ContributorMenu.PromptForContributorDto(PersonInputKind.Translator);
		if (translatorDto is null) return;

		var result = _translators.AddTranslator(translatorDto);
		ConsoleHelper.ShowResult(result);
	}


	private void EditTranslator()
	{
		Console.WriteLine(new string('=', 36) + " EDITING TRANSLATOR MENU " + new string('=', 36));
		var desiredTranslator = MenuHelper.SelectExisting(_translators.GetAllTranslators(),
			translator => MenuHelper.SelectTranslator(translator, _authorization), Messages.NotAvailableTranslator);
		if (desiredTranslator is null) return;

		ContributorMenu.EditContributor(desiredTranslator, "Translator", "translators", _menu,
			_translators.UpdateTranslator, _session.CurrentUser.Id);
	}


	private void RemoveTranslator()
	{
		Console.WriteLine(new string('=', 36) + " REMOVING TRANSLATOR MENU " + new string('=', 36));
		var desiredTranslator = MenuHelper.SelectExisting(_translators.GetAllTranslators(),
			translator => MenuHelper.SelectTranslator(translator, _authorization), Messages.NotAvailableTranslator);

		ContributorMenu.RemoveContributor(desiredTranslator, x => ContributorPrinter.PrintDetails(x, "Remove"),
			() => _translators.RemoveTranslator(desiredTranslator!.Id, _session.CurrentUser.Id));
	}


	private void SearchTranslator() =>
		ContributorMenu.SearchContributor(_translators.GetAllTranslators(), "Translator", "translators",
			_menu, _session, _translators.SearchTranslator, Messages.NotTranslatorMatched);



	private void SortTranslators() =>
		MenuHelper.SortByMenu<ContributorSortField, ContributorDto>(_menu, "translators.sort", "SORT TRANSLATORS",
			TryMapTranslatorSortField, _translators.GetAllTranslators, (list, description) =>
			{
				var title = $"Sorted Translators - {description}";
				if (_authorization.HasPermission(Permission.FullSortContributor))
					ContributorPrinter.PrintFullTable(list, title);
				else
					ContributorPrinter.PrintTable(list, title);
			}, Messages.NotAvailableTranslator, "Translator", "translators.sort.back");



	private static bool TryMapTranslatorSortField(string menuId, out ContributorSortField field)
	{
		switch (menuId.ToLowerInvariant())
		{
			case "translators.sort.firstname":
				field = ContributorSortField.FirstName;
				return true;
			case "translators.sort.lastname":
				field = ContributorSortField.LastName;
				return true;
			case "translators.sort.fullname":
				field = ContributorSortField.FullName;
				return true;
			case "translators.sort.email":
				field = ContributorSortField.Email;
				return true;
			case "translators.sort.national-code":
				field = ContributorSortField.NationalCode;
				return true;
			case "translators.sort.birthdate":
				field = ContributorSortField.BirthDate;
				return true;
			case "translators.sort.book-count":
				field = ContributorSortField.BookCount;
				return true;
			default:
				field = default;
				return false;
		}
	}


	private void ViewTranslators() =>
		ContributorMenu.ViewContributors("Translator", "translators", Messages.BackToTranslatorMenu,
			Messages.NotAvailableTranslator, Messages.NotAvailableRemovedTranslator, _menu,
			() => _translators.GetAllTranslators(), _translators.GetRemovedTranslators, () =>
				MenuHelper.SelectExisting(_translators.GetAllTranslators(),
					translator => MenuHelper.SelectTranslator(translator, _authorization),
					Messages.NotAvailableTranslator), ViewBooksByTranslator, _session);


	private void ViewBooksByTranslator()
	{
		var desiredTranslator = MenuHelper.SelectExisting(_translators.GetAllTranslators(),
			translator => MenuHelper.SelectTranslator(translator, _authorization), Messages.NotAvailableTranslator);
		if (desiredTranslator is null) return;

		var books = _translators.GetBooksByTranslator(desiredTranslator.Id);
		if (books.Count == 0)
		{
			ConsoleHelper.ShowWarning(Messages.TranslatorHasNoBooks);
			return;
		}

		BookPrinter.PrintTable(books, _authorization);
	}
}