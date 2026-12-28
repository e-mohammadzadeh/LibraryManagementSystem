using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Sort;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

[RegisterService(ServiceLifetime.Scoped)]
public class TranslatorMenu
{
	private readonly ITranslatorManagementService _translators;
	private readonly ILibraryStatisticsService _statistics;
	private readonly ICurrentUserSession _session;
	private readonly IAuthorizationService _authorization;
	private readonly IMenuService _menu;
	private readonly IEntityPrinter<ContributorDto, ContributorViewMode> _contributorPrinter;
	private readonly IEntityPrinter<BookDto, BookViewMode> _bookPrinter;



	public TranslatorMenu(ITranslatorManagementService translators, ILibraryStatisticsService statistics,
		ICurrentUserSession session, IAuthorizationService authorization, IMenuService menu,
		IEntityPrinter<ContributorDto, ContributorViewMode> contributorPrinter,
		IEntityPrinter<BookDto, BookViewMode> bookPrinter)
	{
		_translators = translators;
		_statistics = statistics;
		_session = session;
		_authorization = authorization;
		_menu = menu;
		_contributorPrinter = contributorPrinter;
		_bookPrinter = bookPrinter;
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

		var contributorMode = _authorization.HasPermission(Permission.ViewContributorDetails)
			? ContributorViewMode.Full
			: ContributorViewMode.Summary;

		var desiredTranslator = MenuHelper.SelectExisting(_translators.GetAllTranslators(),
			translator =>
				MenuHelper.SelectTranslator(translator, list => _contributorPrinter.PrintTable(list, contributorMode)),
			Messages.NotAvailableTranslator);
		if (desiredTranslator is null) return;

		ContributorMenu.EditContributor(desiredTranslator, "Translator", "translators", _menu,
			_translators.UpdateTranslator, _session.CurrentUser.Id, _contributorPrinter);
	}


	private void RemoveTranslator()
	{
		Console.WriteLine(new string('=', 36) + " REMOVING TRANSLATOR MENU " + new string('=', 36));
		var contributorMode = _authorization.HasPermission(Permission.ViewContributorDetails)
			? ContributorViewMode.Full
			: ContributorViewMode.Summary;

		var desiredTranslator = MenuHelper.SelectExisting(_translators.GetAllTranslators(),
			translator =>
				MenuHelper.SelectTranslator(translator, list => _contributorPrinter.PrintTable(list, contributorMode)),
			Messages.NotAvailableTranslator);

		ContributorMenu.RemoveContributor(desiredTranslator, x => _contributorPrinter.PrintDetails(x, "Remove"),
			() => _translators.RemoveTranslator(desiredTranslator!.Id, _session.CurrentUser.Id));
	}


	private void SearchTranslator() =>
		ContributorMenu.SearchContributor(_translators.GetAllTranslators(), "Translator", "translators",
			_menu, _session, _translators.SearchTranslator, Messages.NotTranslatorMatched, _contributorPrinter);



	private void SortTranslators() =>
		MenuHelper.SortByMenu<ContributorSortField, ContributorDto>(_menu, "translators.sort", "SORT TRANSLATORS",
			TryMapTranslatorSortField, _translators.GetAllTranslators, (translators, description) =>
			{
				var title = $"Sorted Translators - {description}";
				var mode = _authorization.HasPermission(Permission.FullSortContributor)
					? ContributorViewMode.Full
					: ContributorViewMode.Summary;

				_contributorPrinter.PrintTable(translators, mode, title);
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


	private void ViewTranslators()
	{
		var contributorMode = _authorization.HasPermission(Permission.ViewContributorDetails)
			? ContributorViewMode.Full
			: ContributorViewMode.Summary;

		ContributorMenu.ViewContributors("Translator", "translators", Messages.BackToTranslatorMenu,
			Messages.NotAvailableTranslator, Messages.NotAvailableRemovedTranslator, _menu,
			() => _translators.GetAllTranslators(), _translators.GetRemovedTranslators, () =>
				MenuHelper.SelectExisting(_translators.GetAllTranslators(),
					t => MenuHelper.SelectTranslator(t, list => _contributorPrinter.PrintTable(list, contributorMode)),
					Messages.NotAvailableTranslator), ViewBooksByTranslator, _session, _contributorPrinter);
	}


	private void ViewBooksByTranslator()
	{
		var contributorMode = _authorization.HasPermission(Permission.ViewContributorDetails)
			? ContributorViewMode.Full
			: ContributorViewMode.Summary;

		var desiredTranslator = MenuHelper.SelectExisting(_translators.GetAllTranslators(),
			translator =>
				MenuHelper.SelectTranslator(translator, list => _contributorPrinter.PrintTable(list, contributorMode)),
			Messages.NotAvailableTranslator);
		if (desiredTranslator is null) return;

		var books = _translators.GetBooksByTranslator(desiredTranslator.Id);
		if (books.Count == 0)
		{
			ConsoleHelper.ShowWarning(Messages.TranslatorHasNoBooks);
			return;
		}

		var bookMode = _session.IsMember ? BookViewMode.PublicCatalog : BookViewMode.StaffCatalog;
		_bookPrinter.PrintTable(books, bookMode);
	}
}