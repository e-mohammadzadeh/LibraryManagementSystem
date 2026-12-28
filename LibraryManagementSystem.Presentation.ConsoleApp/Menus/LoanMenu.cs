using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

[RegisterService(ServiceLifetime.Scoped)]
public class LoanMenu
{
	private readonly ILoanManagementService _loans;
	private readonly IUserManagementService _users;
	private readonly IBookManagementService _book;
	private readonly IAuthorizationService _authorization;
	private readonly ICurrentUserSession _session;
	private readonly ILibraryStatisticsService _statistics;
	private readonly IMenuService _menu;
	private readonly IEntityPrinter<LoanDto, DefaultViewMode> _loanPrinter;
	private readonly IEntityPrinter<UserDto, UserViewMode> _userPrinter;
	private readonly IEntityPrinter<BookDto, BookViewMode> _bookPrinter;


	public LoanMenu(ILoanManagementService loans, IUserManagementService users, IBookManagementService books,
		IAuthorizationService authorization, ICurrentUserSession session, ILibraryStatisticsService statistics,
		IMenuService menu, IEntityPrinter<LoanDto, DefaultViewMode> loanPrinter,
		IEntityPrinter<UserDto, UserViewMode> userPrinter, IEntityPrinter<BookDto, BookViewMode> bookPrinter)
	{
		_loans = loans;
		_users = users;
		_book = books;
		_authorization = authorization;
		_session = session;
		_statistics = statistics;
		_menu = menu;
		_loanPrinter = loanPrinter;
		_userPrinter = userPrinter;
		_bookPrinter = bookPrinter;
	}


	public void Run()
	{
		if (!_authorization.CanAccessLoanManagement()) return;
		while (true)
		{
			MenuHelper.PrintHeader(_authorization, _statistics, _session);
			switch (LoanMenuList())
			{
				case "loans.borrow":
				{
					Console.Clear();
					BorrowBook();
					ConsoleHelper.Pause();
					break;
				}
				case "loans.return":
				{
					Console.Clear();
					ReturnBook();
					ConsoleHelper.Pause();
					break;
				}
				case "loans.renew":
				{
					Console.Clear();
					RenewLoan();
					ConsoleHelper.Pause();
					break;
				}
				case "loans.search":
				{
					Console.Clear();
					SearchLoan();
					ConsoleHelper.Pause();
					break;
				}
				case "loans.view":
				{
					Console.Clear();
					ViewLoans();
					ConsoleHelper.Pause();
					break;
				}
				case "loans.back":
				{
					ConsoleHelper.ShowInfo(Messages.BackToMainMenu);
					return;
				}
			}
		}
	}


	private string? LoanMenuList() =>
		MenuHelper.DisplayMenu("LOAN MENU", [.. _menu.GetChildren("loans").Where(c => c.Id != "loans.filter")]);


	private void BorrowBook()
	{
		Guid userId;
		UserDto? user;
		if (_session.IsMember)
		{
			userId = _session.CurrentUser.Id;
			user = _users.GetUserById(userId);
		}
		else
		{
			user = MenuHelper.SelectUser(_users.GetAllUsers(), users => _userPrinter.PrintTable(users));
			if (user is null)
			{
				ConsoleHelper.ShowWarning(Messages.UserNotFound);
				return;
			}

			userId = user.Id;
		}

		var eligibilityResult = _authorization.CheckUserEligibility(user!, "borrow");
		if (!eligibilityResult.IsSuccess)
		{
			ConsoleHelper.ShowError(eligibilityResult.Message!);
			return;
		}

		var availableBooks = _book.GetAvailableBooks(EntityFilter.Active);
		if (availableBooks.Count is 0)
		{
			ConsoleHelper.ShowWarning(Messages.NotAvailableBookToBorrow);
			return;
		}

		_bookPrinter.PrintTable(availableBooks, ResolveBookViewMode());
		BookDto selectedBook;
		while (true)
		{
			var input = ConsoleHelper.ReadInt("Enter your desired book id to borrow", 1, availableBooks.Count);
			if (input is null) return;
			selectedBook = availableBooks[input.Value - 1];
			break;
		}

		var dto = new LoanDto { BookId = selectedBook.Id, UserId = userId };
		var result = _loans.BorrowBook(dto, _session);
		ConsoleHelper.ShowResult(result);
	}


	private void ReturnBook()
	{
		var loan = MenuHelper.SelectActiveLoan(_loans, _users, _session, _userPrinter, _loanPrinter, "return");
		if (loan is null) return;

		var result = _loans.ReturnBook(loan.Id, _session);
		ConsoleHelper.ShowResult(result);
	}


	private void RenewLoan()
	{
		var loan = MenuHelper.SelectActiveLoan(_loans, _users, _session, _userPrinter, _loanPrinter, "renew");
		if (loan is null) return;

		var result = _loans.RenewLoan(loan, _session);
		ConsoleHelper.ShowResult(result);
	}


	private void SearchLoan(bool activeOnly = false)
	{
		var loanList = activeOnly ? _loans.GetAllLoans(LoanFilter.Active) : _loans.GetAllLoans(LoanFilter.All);

		if (loanList.Count == 0)
		{
			ConsoleHelper.ShowWarning(activeOnly ? Messages.NotAvailableActionLoan : Messages.NotAvailableLoan);
			return;
		}

		while (true)
		{
			Console.Clear();
			var selectedId = MenuHelper.DisplayMenu("SEARCHING LOAN MENU", _menu.GetChildren("loans.search"),
				Messages.SearchMenuQuestion);
			if (selectedId is null) return;

			switch (selectedId.ToLowerInvariant())
			{
				case "loans.search.title":
				{
					Console.Clear();
					SearchLoanAndDisplay(criteria =>
					{
						var title = ConsoleHelper.GetValidName("Enter a book title to search",
							ValidationConstants.MinBookNameLength, ValidationConstants.MaxBookNameLength);
						if (string.IsNullOrWhiteSpace(title)) return false;

						criteria.BookTitle = title;
						return true;
					}, activeOnly);
					break;
				}
				case "loans.search.isbn":
				{
					Console.Clear();
					SearchLoanAndDisplay(
						criteria =>
						{
							var isbn = ConsoleHelper.ReadString("Enter a book ISBN to search");
							if (string.IsNullOrWhiteSpace(isbn)) return false;

							criteria.ISBN = isbn;
							return true;
						}, activeOnly);
					break;
				}
				case "loans.search.name":
				{
					Console.Clear();
					SearchLoanAndDisplay(criteria =>
					{
						var name = ConsoleHelper.GetValidName("Enter a member name to search",
							ValidationConstants.MinNameLength, ValidationConstants.MaxNameLength);
						if (string.IsNullOrWhiteSpace(name)) return false;

						var parts = name.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
						criteria.UserFirstName = parts[0];
						if (parts.Length > 1) criteria.UserLastName = parts[1];
						return true;
					}, activeOnly);
					break;
				}
				case "loans.search.national-code":
				{
					Console.Clear();
					SearchLoanAndDisplay(
						criteria =>
						{
							var nationalCode =
								ConsoleHelper.GetValidNationalCode("Enter a member national code to search");
							if (string.IsNullOrWhiteSpace(nationalCode)) return false;

							criteria.NationalCode = nationalCode;
							return true;
						}, activeOnly);
					break;
				}
				case "loans.search.status":
				{
					Console.Clear();
					SearchLoanAndDisplay(
						criteria =>
						{
							var status = ConsoleHelper.ReadLoanStatus("Enter loan status");
							if (status is null) return false;

							criteria.Status = status;
							return true;
						}, activeOnly);
					break;
				}
				case "loans.search.back":
				{
					ConsoleHelper.ShowInfo(string.Format(Messages.SearchCancelled, "Loan"));
					return;
				}
			}
		}
	}


	private void SearchLoanAndDisplay(Func<LoanSearchCriteria, bool> configureCriteria, bool activeOnly)
	{
		var criteria = new LoanSearchCriteria();
		if (!configureCriteria(criteria))
		{
			ConsoleHelper.ShowInfo(string.Format(Messages.SearchCancelled, "Loan"));
			return;
		}

		var filter = activeOnly ? LoanFilter.Active : LoanFilter.All;

		var results = _loans.SearchLoan(criteria, _session, filter);
		DisplayLoanResults(results);
		ConsoleHelper.Pause();
	}



	private void DisplayLoanResults(IReadOnlyList<LoanDto> results)
	{
		if (results.Count == 0)
		{
			ConsoleHelper.ShowWarning(Messages.NotLoanMatched);
			return;
		}

		Console.Clear();
		_loanPrinter.PrintTable(results);
	}


	private void ViewLoans()
	{
		while (true)
		{
			ConsoleHelper.ClearConsole();
			switch (ShowViewLoanMenu())
			{
				case "loans.view.own":
				{
					BrowseMyLoans();
					ConsoleHelper.Pause();
					break;
				}
				case "loans.view.by-user":
				{
					BrowseLoansByUser();
					ConsoleHelper.Pause();
					break;
				}
				case "loans.view.by-book":
				{
					BrowseLoansByBook();
					ConsoleHelper.Pause();
					break;
				}
				case "loans.view.full":
				{
					DisplayLoans(_loans.GetAllLoans(LoanFilter.All), Messages.NotAvailableLoanHistory);
					ConsoleHelper.Pause();
					break;
				}
				case "loans.view.back":
				{
					ConsoleHelper.ShowInfo(Messages.BackToLoanMenu);
					return;
				}
			}
		}
	}


	private string? ShowViewLoanMenu() => MenuHelper.DisplayMenu("VIEW LOAN MENU", _menu.GetChildren("loans.view"));


	private LoanFilter? PickLoanFilter() =>
		MenuHelper.DisplayMenu("LOAN FILTER", _menu.GetChildren("loans.filter")) switch
		{
			"loans.filter.active" => LoanFilter.Active,
			"loans.filter.overdue" => LoanFilter.Overdue,
			"loans.filter.returned" => LoanFilter.Returned,
			"loans.filter.all" => LoanFilter.All,
			_ => null
		};


	private void BrowseMyLoans()
	{
		var filter = PickLoanFilter();
		if (filter is null) return;

		DisplayLoans(_loans.GetMyLoans(_session, filter.Value),
			filter.Value switch
			{
				LoanFilter.Active => Messages.NoActiveLoans,
				LoanFilter.Overdue => Messages.NoOverdueLoans,
				LoanFilter.Returned => Messages.NoReturnedLoans,
				_ => Messages.NotAvailableLoan
			});
	}


	private void BrowseLoansByUser()
	{
		var user = MenuHelper.SelectUser(_users.GetAllUsers(),
			users => _userPrinter.PrintTable(users));
		if (user is null) return;

		var filter = PickLoanFilter();
		if (filter is null) return;

		Console.Clear();
		DisplayLoans(_loans.GetLoansByUser(user.Id, _session, filter.Value),
			Messages.NotAvailableLoan);
	}


	private void BrowseLoansByBook()
	{
		var book = MenuHelper.SelectBook(_book.GetAllBooks(),
			books => _bookPrinter.PrintTable(books, ResolveBookViewMode(), "Books List"));
		if (book is null) return;

		var filter = PickLoanFilter();
		if (filter is null) return;

		Console.Clear();
		DisplayLoans(_loans.GetLoanByBook(book.Id, _session, filter.Value), Messages.NotAvailableLoan);
	}


	private void DisplayLoans(IReadOnlyList<LoanDto> loans, string emptyMessage)
	{
		if (loans.Count == 0)
		{
			ConsoleHelper.ShowWarning(emptyMessage);
			return;
		}

		Console.Clear();
		_loanPrinter.PrintTable(loans);
	}


	private BookViewMode ResolveBookViewMode() =>
		_authorization.HasAnyPermission(Permission.ViewBookDetails, Permission.AddBook, Permission.EditBook)
			? BookViewMode.StaffCatalog
			: BookViewMode.PublicCatalog;
}