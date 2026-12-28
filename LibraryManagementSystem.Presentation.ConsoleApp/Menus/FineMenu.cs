using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

[RegisterService(ServiceLifetime.Scoped)]
public sealed class FineMenu
{
	private readonly IFineManagementService _fines;
	private readonly IUserManagementService _users;
	private readonly ICurrentUserSession _session;
	private readonly ILibraryStatisticsService _statistics;
	private readonly IAuthorizationService _authorization;
	private readonly IMenuService _menu;
	private readonly IEntityPrinter<FineDto, DefaultViewMode> _finePrinter;
	private readonly IEntityPrinter<UserDto, UserViewMode> _userPrinter;


	public FineMenu(IFineManagementService fines, IUserManagementService users, ICurrentUserSession session,
		ILibraryStatisticsService statistics, IAuthorizationService authorization, IMenuService menu,
		IEntityPrinter<FineDto, DefaultViewMode> finePrinter, IEntityPrinter<UserDto, UserViewMode> userPrinter)
	{
		_fines = fines;
		_users = users;
		_session = session;
		_statistics = statistics;
		_authorization = authorization;
		_menu = menu;
		_finePrinter = finePrinter;
		_userPrinter = userPrinter;
	}


	public void Run()
	{
		if (!_authorization.CanAccessFineManagement()) return;
		while (true)
		{
			MenuHelper.PrintHeader(_authorization, _statistics, _session);
			switch (FineMenuList())
			{
				case "fines.pay":
				{
					Console.Clear();
					PayFine();
					ConsoleHelper.Pause();
					break;
				}
				case "fines.waive":
				{
					Console.Clear();
					WaiveFine();
					ConsoleHelper.Pause();
					break;
				}
				case "fines.view":
				{
					Console.Clear();
					ViewFines();
					ConsoleHelper.Pause();
					break;
				}
				case "fines.back":
				{
					ConsoleHelper.ShowInfo(Messages.BackToMainMenu);
					return;
				}
			}
		}
	}


	private string? FineMenuList() =>
		MenuHelper.DisplayMenu("FINE MENU", [.. _menu.GetChildren("fines").Where(c => c.Id != "fines.filter")]);


	private void PayFine()
	{
		var unpaidFines = _session.IsMember
			? _fines.GetFinesByUser(_session.CurrentUser.Id, FineFilter.Unpaid)
			: _fines.GetAll(_session, FineFilter.Unpaid);

		if (unpaidFines.Count == 0)
		{
			ConsoleHelper.ShowWarning(Messages.UnpaidFineNotFound);
			return;
		}

		Console.Clear();
		_finePrinter.PrintTable(unpaidFines);

		var selection = ConsoleHelper.ReadInt(Messages.FineNumberForPay, 1, unpaidFines.Count);
		if (selection is null) return;

		var fineToPay = unpaidFines[selection.Value - 1];

		var confirm = ConsoleHelper.ReadYesNo(Messages.ConfirmToPay);
		if (confirm != true) return;

		var payResult = _fines.PayFine(fineToPay.Id, _session);
		ConsoleHelper.ShowResult(payResult);
	}


	private void WaiveFine()
	{
		var unpaidFines = _fines.GetAll(_session, FineFilter.Unpaid);

		if (unpaidFines.Count == 0)
		{
			ConsoleHelper.ShowWarning(Messages.UnpaidFineNotFound);
			return;
		}

		Console.Clear();
		_finePrinter.PrintTable(unpaidFines);

		var selection = ConsoleHelper.ReadInt(Messages.FineNumberForWaive, 1, unpaidFines.Count);
		if (selection is null) return;

		var fineToWaive = unpaidFines[selection.Value - 1];

		var confirm = ConsoleHelper.ReadYesNo(Messages.ConfirmToWaive);
		if (confirm != true) return;

		var waiveResult = _fines.WaiveFine(fineToWaive.Id, _session);
		ConsoleHelper.ShowResult(waiveResult);
	}


	private void ViewFines()
	{
		while (true)
		{
			Console.Clear();
			switch (ShowViewFineMenu())
			{
				case "fines.view.own":
				{
					Console.Clear();
					BrowseMyFines();
					break;
				}
				case "fines.view.by-user":
				{
					Console.Clear();
					BrowseFinesByUser();
					break;
				}
				case "fines.view.full":
				{
					Console.Clear();
					BrowseFinesFullLibrary();
					break;
				}
				case "fines.view.back":
				{
					ConsoleHelper.ShowInfo(Messages.BackToFineMenu);
					return;
				}
			}

			ConsoleHelper.Pause();
		}
	}


	private string? ShowViewFineMenu() => MenuHelper.DisplayMenu("VIEW FINES MENU", _menu.GetChildren("fines.view"));



	private FineFilter? PickFineFilter() =>
		MenuHelper.DisplayMenu("FINE FILTER", _menu.GetChildren("fines.filter")) switch
		{
			"fines.filter.unpaid" => FineFilter.Unpaid,
			"fines.filter.paid" => FineFilter.Paid,
			"fines.filter.waived" => FineFilter.Waived,
			"fines.filter.all" => FineFilter.All,
			_ => null
		};


	private void BrowseMyFines()
	{
		var filter = PickFineFilter();
		if (filter is null) return;

		Console.Clear();
		DisplayFines(_fines.GetFinesByUser(_session.CurrentUser.Id, filter.Value),
			filter.Value == FineFilter.Unpaid ? Messages.UnpaidFineNotFound : Messages.FineNotFound);
	}


	private void BrowseFinesByUser()
	{
		var user = MenuHelper.SelectUser(_users.GetAllUsers(),
			users => _userPrinter.PrintTable(users));
		if (user is null) return;

		var filter = PickFineFilter();
		if (filter is null) return;

		Console.Clear();
		DisplayFines(_fines.GetFinesByUser(user.Id, filter.Value), Messages.FineNotFound);
	}


	private void BrowseFinesFullLibrary()
	{
		var filter = PickFineFilter();
		if (filter is null) return;

		Console.Clear();
		DisplayFines(_fines.GetAll(_session, filter.Value), Messages.NotAvailableFineHistory);
	}


	private void DisplayFines(IReadOnlyList<FineDto> fines, string emptyMessage)
	{
		if (fines.Count == 0)
		{
			ConsoleHelper.ShowWarning(emptyMessage);
			return;
		}

		Console.Clear();
		_finePrinter.PrintTable(fines);
	}
}