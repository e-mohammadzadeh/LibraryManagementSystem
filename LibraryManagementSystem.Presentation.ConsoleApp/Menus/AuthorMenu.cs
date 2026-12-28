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
public sealed class AuthorMenu
{
	private readonly IAuthorManagementService _authors;
	private readonly ILibraryStatisticsService _statistics;
	private readonly ICurrentUserSession _session;
	private readonly IAuthorizationService _authorization;
	private readonly IMenuService _menu;
	private readonly IEntityPrinter<ContributorDto, ContributorViewMode> _contributorPrinter;
	private readonly IEntityPrinter<BookDto, BookViewMode> _bookPrinter;


	public AuthorMenu(IAuthorManagementService authors, ILibraryStatisticsService statistics,
		ICurrentUserSession session, IAuthorizationService authorization, IMenuService menu,
		IEntityPrinter<ContributorDto, ContributorViewMode> contributorPrinter,
		IEntityPrinter<BookDto, BookViewMode> bookPrinter)
	{
		_authors = authors;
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
			switch (AuthorMenuList())
			{
				case "authors.add":
				{
					Console.Clear();
					AddAuthor();
					ConsoleHelper.Pause();
					break;
				}
				case "authors.edit":
				{
					Console.Clear();
					EditAuthor();
					ConsoleHelper.Pause();
					break;
				}
				case "authors.remove":
				{
					Console.Clear();
					RemoveAuthor();
					ConsoleHelper.Pause();
					break;
				}
				case "authors.search":
				{
					SearchAuthor();
					ConsoleHelper.Pause();
					break;
				}
				case "authors.sort":
				{
					SortAuthors();
					ConsoleHelper.Pause();
					break;
				}
				case "authors.view":
				{
					ViewAuthors();
					
					ConsoleHelper.Pause();
					break;
				}
				case "authors.back":
				{
					ConsoleHelper.ShowInfo(Messages.BackToMainMenu);
					return;
				}
			}
		}
	}


	private string? AuthorMenuList() => MenuHelper.DisplayMenu("AUTHOR MENU", _menu.GetChildren("authors"));


	private void AddAuthor()
	{
		Console.WriteLine(new string('=', 36) + " ADDING AUTHOR MENU " + new string('=', 36));
		var authorDto = ContributorMenu.PromptForContributorDto(PersonInputKind.Author);
		if (authorDto is null) return;

		var result = _authors.AddAuthor(authorDto);
		ConsoleHelper.ShowResult(result);
	}


	private void EditAuthor()
	{
		Console.WriteLine(new string('=', 36) + " EDITING AUTHOR MENU " + new string('=', 36));

		var contributorMode = _authorization.HasPermission(Permission.ViewContributorDetails)
			? ContributorViewMode.Full
			: ContributorViewMode.Summary;

		var desiredAuthor = MenuHelper.SelectExisting(_authors.GetAllAuthors(),
			author => MenuHelper.SelectAuthor(author, list => _contributorPrinter.PrintTable(list, contributorMode)),
			Messages.NotAvailableAuthor);
		if (desiredAuthor is null) return;

		ContributorMenu.EditContributor(desiredAuthor, "Author", "authors", _menu,
			_authors.UpdateAuthor, _session.CurrentUser.Id, _contributorPrinter);
	}


	private void RemoveAuthor()
	{
		Console.WriteLine(new string('=', 36) + " REMOVING AUTHOR MENU " + new string('=', 36));

		var contributorMode = _authorization.HasPermission(Permission.ViewContributorDetails)
			? ContributorViewMode.Full
			: ContributorViewMode.Summary;

		var desiredAuthor = MenuHelper.SelectExisting(_authors.GetAllAuthors(),
			author => MenuHelper.SelectAuthor(author, list => _contributorPrinter.PrintTable(list, contributorMode)),
			Messages.NotAvailableAuthor);

		if (desiredAuthor is null) return;

		ContributorMenu.RemoveContributor(desiredAuthor, x => _contributorPrinter.PrintDetails(x, "Remove"),
			() => _authors.RemoveAuthor(desiredAuthor.Id, _session.CurrentUser.Id));
	}


	private void SearchAuthor() =>
		ContributorMenu.SearchContributor(_authors.GetAllAuthors(), "Author", "authors", _menu,
			_session, _authors.SearchAuthor, Messages.NotAuthorMatched, _contributorPrinter);


	private void SortAuthors() =>
		MenuHelper.SortByMenu<ContributorSortField, ContributorDto>(
			_menu,
			sortMenuId: "authors.sort",
			menuTitle: "SORT AUTHORS",
			mapField: TryMapAuthorSortField,
			loadSorted: _authors.GetAllAuthors,
			display: (authors, description) =>
			{
				var title = $"Sorted Authors - {description}";
				var mode = _authorization.HasPermission(Permission.FullSortContributor)
					? ContributorViewMode.Full
					: ContributorViewMode.Summary;

				_contributorPrinter.PrintTable(authors, mode, title);
			},
			emptyMessage: Messages.NotAvailableAuthor,
			entityNameForCancel: "Author",
			backMenuId: "authors.sort.back");



	private static bool TryMapAuthorSortField(string menuId, out ContributorSortField field)
	{
		switch (menuId.ToLowerInvariant())
		{
			case "authors.sort.firstname":
				field = ContributorSortField.FirstName;
				return true;
			case "authors.sort.lastname":
				field = ContributorSortField.LastName;
				return true;
			case "authors.sort.fullname":
				field = ContributorSortField.FullName;
				return true;
			case "authors.sort.email":
				field = ContributorSortField.Email;
				return true;
			case "authors.sort.national-code":
				field = ContributorSortField.NationalCode;
				return true;
			case "authors.sort.birthdate":
				field = ContributorSortField.BirthDate;
				return true;
			case "authors.sort.book-count":
				field = ContributorSortField.BookCount;
				return true;
			default:
				field = default;
				return false;
		}
	}


	private void ViewAuthors()
	{
		var contributorMode = _authorization.HasPermission(Permission.ViewContributorDetails)
			? ContributorViewMode.Full
			: ContributorViewMode.Summary;

		ContributorMenu.ViewContributors("Author", "authors", Messages.BackToAuthorMenu, Messages.NotAvailableAuthor,
			Messages.NotAvailableRemovedAuthor, _menu, () => _authors.GetAllAuthors(), _authors.GetRemovedAuthors, () =>
				MenuHelper.SelectExisting(_authors.GetAllAuthors(),
					a => MenuHelper.SelectAuthor(a, list => _contributorPrinter.PrintTable(list, contributorMode)),
					Messages.NotAvailableAuthor),
			ViewBooksByAuthor, _session, _contributorPrinter);
	}


	private void ViewBooksByAuthor()
	{
		var contributorMode = _authorization.HasPermission(Permission.ViewContributorDetails)
			? ContributorViewMode.Full
			: ContributorViewMode.Summary;

		var desiredAuthor = MenuHelper.SelectExisting(_authors.GetAllAuthors(),
			author => MenuHelper.SelectAuthor(author, list => _contributorPrinter.PrintTable(list, contributorMode)),
			Messages.NotAvailableAuthor);
		if (desiredAuthor is null) return;

		var books = _authors.GetBooksByAuthor(desiredAuthor.Id);
		if (books.Count == 0)
		{
			ConsoleHelper.ShowWarning(Messages.AuthorHasNoBooks);
			return;
		}

		var bookMode = _session.IsMember ? BookViewMode.PublicCatalog : BookViewMode.StaffCatalog;
		_bookPrinter.PrintTable(books, bookMode);
	}
}