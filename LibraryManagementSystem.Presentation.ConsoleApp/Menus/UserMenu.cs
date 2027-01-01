using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Search;
using LibraryManagementSystem.Infrastructure.Enums.Sort;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Infrastructure.ValueObjects;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Menus;

[RegisterService(ServiceLifetime.Scoped)]
public sealed class UserMenu
{
	private readonly IUserManagementService _users;
	private readonly IRoleManagementService _roles;
	private readonly ILibraryStatisticsService _statistics;
	private readonly ICurrentUserSession _session;
	private readonly IAuthorizationService _authorization;
	private readonly IMenuService _menu;
	private readonly IEntityPrinter<UserDto, UserViewMode> _userPrinter;


	public UserMenu(IUserManagementService users, IRoleManagementService roles, ILibraryStatisticsService statistics,
		ICurrentUserSession session, IAuthorizationService authorization, IMenuService menu,
		IEntityPrinter<UserDto, UserViewMode> userPrinter)
	{
		_users = users;
		_roles = roles;
		_statistics = statistics;
		_session = session;
		_authorization = authorization;
		_menu = menu;
		_userPrinter = userPrinter;
	}


	public void Run()
	{
		if (!_authorization.CanAccessUserManagement()) return;

		while (true)
		{
			MenuHelper.PrintHeader(_authorization, _statistics, _session);
			switch (UserMenuList())
			{
				case "users.register":
				{
					Console.Clear();
					AddUser();
					ConsoleHelper.Pause();
					break;
				}
				case "users.edit":
				{
					Console.Clear();
					EditUser();
					ConsoleHelper.Pause();
					break;
				}
				case "users.remove":
				{
					Console.Clear();
					RemoveUser();
					ConsoleHelper.Pause();
					break;
				}
				case "users.search":
				{
					Console.Clear();
					SearchUser();
					ConsoleHelper.Pause();
					break;
				}
				case "users.sort":
				{
					Console.Clear();
					SortUsers();
					ConsoleHelper.Pause();
					break;
				}
				case "users.view":
				{
					Console.Clear();
					ViewUsers();
					ConsoleHelper.Pause();
					break;
				}
				case "users.renew":
				{
					Console.Clear();
					RenewMembership();
					ConsoleHelper.Pause();
					break;
				}
				case "users.change-password":
				{
					Console.Clear();
					ChangePassword();
					ConsoleHelper.Pause();
					break;
				}
				case "users.back":
				{
					ConsoleHelper.ShowInfo(Messages.BackToMainMenu);
					return;
				}
			}
		}
	}


	private string? UserMenuList() => MenuHelper.DisplayMenu("USER MENU", _menu.GetChildren("users"));


	private void AddUser()
	{
		Console.WriteLine(new string('=', 36) + " ADDING USER MENU " + new string('=', 36));
		var userDto = PromptForUserDto();
		if (userDto is null) return;

		var result = _users.AddUser(userDto, _session);
		ConsoleHelper.ShowResult(result);
	}


	private UserDto? PromptForUserDto()
	{
		var fields = ContributorMenu.PromptForContributorDto(PersonInputKind.User);
		if (fields is null) return null;

		var availableRoles = GetAssignableRoles();
		if (availableRoles.Count == 0)
		{
			ConsoleHelper.ShowError(Messages.NoRolesToAssign);
			return null;
		}

		//var allowMultiple = authorization.HasAnyPermission(Permission.AssignLibrarianRole, Permission.AssignAdminRole);

		var roles = ConsoleHelper.ReadRoles("Select role for this user", availableRoles, allowMultiple: false);
		if (roles is null || roles.Count == 0) return null;

		var newPassword = PromptNewPasswordWithConfirmation();
		if (newPassword is null) return null;

		return new UserDto
		{
			FirstName = fields.FirstName,
			LastName = fields.LastName,
			NationalCode = fields.NationalCode,
			Email = Email.Create(fields.Email),
			PhoneNumber = PhoneNumber.Create(fields.PhoneNumber),
			BirthDate = fields.BirthDate,
			RoleName = roles[0].Name,
			Password = newPassword
		};
	}


	private IReadOnlyList<RoleDto> GetAssignableRoles() =>
		[.. _roles.GetAllRoles().Where(role => _users.CanAssignRole(role.Name))];


	private void EditUser()
	{
		var canEditOthers = _authorization.HasPermission(Permission.EditUser);
		var canEditOwn = _authorization.HasPermission(Permission.EditOwnProfile);

		switch (canEditOthers)
		{
			case false when !canEditOwn:
			{
				ConsoleHelper.ShowError(Messages.AccessDenied);
				return;
			}
			case false:
			{
				var me = _users.GetUserById(_session.CurrentUser.Id);
				if (me is null)
				{
					ConsoleHelper.ShowError(Messages.NotAvailableUser);
					return;
				}

				EditUserLoop(me, isSelfServiceEdit: true, menuId: "users.edit.my-profile");
				return;
			}
		}

		while (true)
		{
			Console.Clear();
			var selectedItem = MenuHelper.DisplayMenu("EDIT USER MENU", _menu.GetChildren("users.edit"),
				Messages.EditMenuQuestion);

			switch (selectedItem)
			{
				case "users.edit.my-profile":
				{
					var me = _users.GetUserById(_session.CurrentUser.Id);
					if (me is null)
					{
						ConsoleHelper.ShowError(Messages.NotAvailableUser);
						break;
					}

					EditUserLoop(me, isSelfServiceEdit: true, menuId: "users.edit.my-profile");
					break;
				}
				case "users.edit.other-user":
				{
					var other = MenuHelper.SelectExisting(_users.GetAllUsers(excludeUserId: _session.CurrentUser.Id),
						list => MenuHelper.SelectUser(list, users => _userPrinter.PrintTable(users)),
						Messages.NotAvailableUser);

					if (other is null) break;

					EditUserLoop(other, isSelfServiceEdit: false, menuId: "users.edit.other-user");
					break;
				}
				default:
				{
					ConsoleHelper.ShowInfo(string.Format(Messages.EditCancelled, "User"));
					return;
				}
			}
		}
	}


	private void EditUserLoop(UserDto desiredUser, bool isSelfServiceEdit, string menuId)
	{
		while (true)
		{
			Console.Clear();
			var rows = new List<string[][]>
			{
				new string[][] { ["1"], ["First Name"], [desiredUser.FirstName] },
				new string[][] { ["2"], ["Last Name"], [desiredUser.LastName] },
				new string[][] { ["3"], ["National Code"], [desiredUser.NationalCode] },
				new string[][] { ["4"], ["Email"], [desiredUser.Email] },
				new string[][] { ["5"], ["Phone Number"], [desiredUser.PhoneNumber] },
				new string[][] { ["6"], ["Birth Date"], [desiredUser.BirthDate.ToString("yyyy-MM-dd")] },
			};

			var canChangeRole = !isSelfServiceEdit && _authorization.HasPermission(Permission.EditUserRoles);
			if (canChangeRole) rows.Add([[(rows.Count + 1).ToString()], ["Role"], [desiredUser.RoleName.ToString()]]);

			ConsoleTable.PrintTable(isSelfServiceEdit ? "Edit My Profile" : "Edit User",
				["#", "Field", "Current Value"], rows);

			var selectedItem =
				MenuHelper.DisplayMenu("EDIT USER", _menu.GetChildren(menuId), Messages.EditFieldMenuQuestion);
			if (selectedItem is null) return;
			if (selectedItem == $"{menuId}.back")
			{
				ConsoleHelper.ShowInfo(string.Format(Messages.EditCancelled, "User Edit"));
				return;
			}

			var draft = desiredUser.Clone();
			var updated = TryUpdateUserField(draft, selectedItem, menuId);
			if (updated)
			{
				var refreshed = _users.GetUserById(desiredUser.Id);
				if (refreshed is not null) desiredUser = refreshed;
			}

			var continueEditing = ConsoleHelper.ReadYesNo(Messages.EditContinuesQuestion);
			if (continueEditing != true) return;
		}
	}


	private bool TryUpdateUserField(UserDto user, string selectedItem, string menuId)
	{
		var field = selectedItem[(menuId.Length + 1)..];

		switch (field)
		{
			case "firstname":
			{
				var value = ConsoleHelper.GetValidName("\nEnter new first name",
					ValidationConstants.MinNameLength, ValidationConstants.MaxNameLength);
				if (value is null) return false;
				user.FirstName = value;
				break;
			}
			case "lastname":
			{
				var value = ConsoleHelper.GetValidName("\nEnter new last name",
					ValidationConstants.MinNameLength, ValidationConstants.MaxNameLength);
				if (value is null) return false;
				user.LastName = value;
				break;
			}
			case "national-code":
			{
				var value = ConsoleHelper.GetValidNationalCode("\nEnter new national code");
				if (value is null) return false;
				user.NationalCode = value;
				break;
			}
			case "email":
			{
				var value = ConsoleHelper.GetValidEmail("\nEnter new email");
				if (value is null) return false;
				user.Email = Email.Create(value);
				break;
			}
			case "phone-number":
			{
				var value = ConsoleHelper.GetValidPhoneNumber("\nEnter new phone number");
				if (value is null) return false;
				user.PhoneNumber = PhoneNumber.Create(value);
				break;
			}
			case "birthdate":
			{
				var value = ConsoleHelper.GetValidUserBirthDate("\nEnter new birth date");
				if (value is null) return false;
				user.BirthDate = value.Value;
				break;
			}
			case "role":
			{
				var newRole = ConsoleHelper.ReadRoles("\nSelect role for this user", [.. _roles.GetAllRoles()],
					allowMultiple: false);
				if (newRole is null || newRole.Count == 0) return false;
				user.RoleName = newRole[0].Name;
				break;
			}
			default:
				return false;
		}

		var result = _users.UpdateUser(user, _session, _session.CurrentUser.Id);
		ConsoleHelper.ShowResult(result);
		return result.IsSuccess;
	}


	private void RemoveUser()
	{
		Console.WriteLine(new string('=', 36) + " REMOVING USER MENU " + new string('=', 36));
		var desiredUser = MenuHelper.SelectExisting(_users.GetAllUsers(excludeUserId: _session.CurrentUser.Id),
			list => MenuHelper.SelectUser(list, users => _userPrinter.PrintTable(users)), Messages.NotAvailableUser);
		if (desiredUser is null) return;

		// Block removing self
		if (_session.CurrentUser.Id == desiredUser.Id)
		{
			ConsoleHelper.ShowError(Messages.CannotRemoveYourself);
			return;
		}

		ContributorMenu.RemoveContributor(desiredUser, user => _userPrinter.PrintDetails(user),
			() => _users.RemoveUser(desiredUser.Id, _session));
	}


	private void SearchUser()
	{
		if (_users.GetAllUsers().Count == 0)
		{
			ConsoleHelper.ShowWarning(Messages.NotAvailableUser);
			return;
		}

		while (true)
		{
			Console.Clear();
			var selectedId = MenuHelper.DisplayMenu("SEARCHING USER MENU", _menu.GetChildren("users.search"),
				Messages.SearchMenuQuestion);

			if (selectedId is null) return;

			if (selectedId.Equals("users.search.back", StringComparison.OrdinalIgnoreCase))
			{
				ConsoleHelper.ShowInfo(string.Format(Messages.SearchCancelled, "User"));
				return;
			}

			switch (selectedId.ToLowerInvariant())
			{
				case "users.search.name":
				{
					ContributorMenu.SearchAndDisplay(Messages.SearchName,
						term => _users.SearchUser(term, UserSearchField.FullName),
						u => _userPrinter.PrintTable(u, UserViewMode.Full), Messages.NotUserMatched);
					break;
				}
				case "users.search.national-code":
				{
					ContributorMenu.SearchAndDisplay(Messages.SearchNationalCode,
						term => _users.SearchUser(term, UserSearchField.NationalCode),
						u => _userPrinter.PrintTable(u, UserViewMode.Full), Messages.NotUserMatched);
					break;
				}
				case "users.search.email":
				{
					ContributorMenu.SearchAndDisplay(Messages.SearchEmail,
						term => _users.SearchUser(term, UserSearchField.Email),
						u => _userPrinter.PrintTable(u, UserViewMode.Full), Messages.NotUserMatched);
					break;
				}
				case "users.search.phone-number":
				{
					ContributorMenu.SearchAndDisplay(Messages.SearchPhoneNumber,
						term => _users.SearchUser(term, UserSearchField.PhoneNumber),
						u => _userPrinter.PrintTable(u, UserViewMode.Full), Messages.NotUserMatched);
					break;
				}
				case "users.search.role":
				{
					SearchRoleAndDisplay("Enter a role to search");
					break;
				}
				default:
				{
					ConsoleHelper.ShowError(Messages.InvalidMenuChoice);
					break;
				}
			}

			ConsoleHelper.Pause();
		}
	}


	private void SearchRoleAndDisplay(string prompt)
	{
		var roles = ConsoleHelper.ReadRoles(prompt, [.. _roles.GetAllRoles()], allowMultiple: false);
		if (roles is null || roles.Count == 0) return;

		var result = _users.SearchByRole(roles[0].Id);
		DisplayUserResults(result);
	}


	private void DisplayUserResults(IReadOnlyList<UserDto> result)
	{
		if (result.Count == 0)
		{
			ConsoleHelper.ShowWarning(Messages.NotRoleMatched);
			return;
		}

		_userPrinter.PrintTable(result, UserViewMode.Full);
	}


	private void SortUsers() =>
		MenuHelper.SortByMenu<UserSortField, UserDto>(
			_menu,
			"users.sort",
			"SORT USERS",
			TryMapUserSortField,
			(sortField, direction) => _users.GetAllUsers(sortField, direction),
			(users, description) => _userPrinter.PrintTable(users, UserViewMode.Full, $"Sorted Users - {description}"),
			Messages.NotAvailableUser,
			"User",
			"users.sort.back");


	private static bool TryMapUserSortField(string menuId, out UserSortField field)
	{
		switch (menuId.ToLowerInvariant())
		{
			case "users.sort.firstname":
				field = UserSortField.FirstName;
				return true;
			case "users.sort.lastname":
				field = UserSortField.LastName;
				return true;
			case "users.sort.fullname":
				field = UserSortField.FullName;
				return true;
			case "users.sort.national-code":
				field = UserSortField.NationalCode;
				return true;
			case "users.sort.email":
				field = UserSortField.Email;
				return true;
			case "users.sort.birthdate":
				field = UserSortField.BirthDate;
				return true;
			case "users.sort.role":
				field = UserSortField.Role;
				return true;
			case "users.sort.membership-start":
				field = UserSortField.MembershipStartDate;
				return true;
			case "users.sort.membership-expiry":
				field = UserSortField.MembershipExpiryDate;
				return true;
			case "users.sort.last-login":
				field = UserSortField.LastLoginDate;
				return true;
			default:
				field = default;
				return false;
		}
	}


	private void ViewUsers()
	{
		while (true)
		{
			ConsoleHelper.ClearConsole();
			switch (ViewUserMenuList())
			{
				case "users.view.own-details":
				{
					Console.Clear();
					var userDto = _users.GetUserById(_session.CurrentUser.Id);
					if (userDto is null)
					{
						ConsoleHelper.ShowError(Messages.NotUserMatched);
						break;
					}

					_userPrinter.PrintDetails(userDto, "My Details");
					if (userDto.ShouldRemove) ConsoleHelper.ShowError(Messages.AccountScheduledForRemoval);
					ConsoleHelper.Pause();
					break;
				}
				case "users.view.user-details":
				{
					Console.Clear();
					var userDto = MenuHelper.SelectExisting(_users.GetAllUsers(excludeUserId: _session.CurrentUser.Id),
						list => MenuHelper.SelectUser(list, users => _userPrinter.PrintTable(users)),
						Messages.NotAvailableUser);
					if (userDto is null) break;
					_userPrinter.PrintDetails(userDto);
					ConsoleHelper.Pause();
					break;
				}
				case "users.view.all-users":
				{
					Console.Clear();
					var users = _users.GetAllUsers();
					if (users.Count is 0)
						ConsoleHelper.ShowWarning(Messages.NotAvailableUser);
					else
						_userPrinter.PrintTable(users, UserViewMode.Full);
					ConsoleHelper.Pause();
					break;
				}
				case "users.view.removed-users":
				{
					Console.Clear();
					var removedUsers = _users.GetRemovedUsers();
					if (removedUsers.Count is 0)
						ConsoleHelper.ShowWarning(Messages.NotAvailableRemovedUser);
					else
						_userPrinter.PrintTable(removedUsers, UserViewMode.Full);
					ConsoleHelper.Pause();
					break;
				}
				case "users.view.back":
				{
					ConsoleHelper.ShowInfo(Messages.BackToUserMenu);
					return;
				}
			}
		}
	}


	private string? ViewUserMenuList() => MenuHelper.DisplayMenu("VIEW USER MENU", _menu.GetChildren("users.view"));


	private void RenewMembership()
	{
		Console.WriteLine(new string('=', 56) + " RENEW MEMBERSHIP " + new string('=', 56));

		var canRenewMembers = _authorization.HasPermission(Permission.RenewMemberMembership);
		var canRenewLibrarians = _authorization.HasPermission(Permission.RenewLibrarianMembership);

		var allUsers = _users.GetAllUsers();

		var renewableUsers = allUsers
			.Where(u =>
			{
				if (u.ShouldRemove) return false;
				var allRolesRenewable = (u.RoleName == LibraryUserRole.Member && canRenewMembers) ||
				                        (u.RoleName == LibraryUserRole.Librarian && canRenewLibrarians);
				var hasRenewableRole = u.RoleName is LibraryUserRole.Member or LibraryUserRole.Librarian;

				return allRolesRenewable && hasRenewableRole;
			}).ToList();

		if (renewableUsers.Count == 0)
		{
			ConsoleHelper.ShowWarning(Messages.NoRenewableUser);
			return;
		}

		var selectedUser = MenuHelper.SelectExisting(renewableUsers,
			list => MenuHelper.SelectUser(list, users => _userPrinter.PrintTable(users, UserViewMode.Membership)),
			Messages.NotAvailableUser);
		if (selectedUser is null) return;

		var years = ConsoleHelper.ReadInt(Messages.EnterYearForRenewMembership,
			ValidationConstants.MinRenewMembershipYear, ValidationConstants.MaxRenewMembershipYear);
		if (years is null) return;

		var result = _users.RenewMembership(selectedUser.Id, years.Value);
		ConsoleHelper.ShowResult(result);
	}


	private void ChangePassword()
	{
		Console.Clear();
		var selectedItem = MenuHelper.DisplayMenu("CHANGE PASSWORD", _menu.GetChildren("users.change-password"));
		if (selectedItem is null) return;
		Guid targetUserId;
		bool isOwn;

		switch (selectedItem)
		{
			case "users.change-password.own":
			{
				Console.Clear();
				targetUserId = _session.CurrentUser.Id;
				isOwn = true;
				break;
			}
			case "users.change-password.other":
			{
				Console.Clear();
				var user = MenuHelper.SelectExisting(_users.GetAllUsers(excludeUserId: _session.CurrentUser.Id),
					list => MenuHelper.SelectUser(list, users => _userPrinter.PrintTable(users)),
					Messages.NotAvailableUser);
				if (user is null) return;
				if (user.ShouldRemove)
				{
					ConsoleHelper.ShowError(Messages.UserFlaggedForRemoval);
					return;
				}

				targetUserId = user.Id;
				isOwn = targetUserId == _session.CurrentUser.Id;
				break;
			}
			case "users.change-password.back":
			{
				ConsoleHelper.ShowInfo(Messages.BackToUserMenu);
				return;
			}
			default:
			{
				return;
			}
		}

		string? currentPassword = null;
		if (isOwn)
		{
			currentPassword = ConsoleHelper.GetValidPassword(string.Format(Messages.EnterPasswordPrompt, "current"));
			if (currentPassword is null) return;
		}

		var newPassword = PromptNewPasswordWithConfirmation();
		if (newPassword is null) return;

		var result = _users.ChangePassword(targetUserId, currentPassword, newPassword, _session);
		ConsoleHelper.ShowResult(result);
	}


	private static string? PromptNewPasswordWithConfirmation()
	{
		var newPassword = ConsoleHelper.GetValidPassword(string.Format(Messages.EnterPasswordPrompt, "new"));
		if (newPassword is null) return null;

		var confirmPassword = ConsoleHelper.GetValidPassword(Messages.PasswordConfirmation);
		if (confirmPassword is null) return null;

		if (newPassword != confirmPassword)
		{
			ConsoleHelper.ShowError(Messages.PasswordMatchedFailed);
			return null;
		}

		return newPassword;
	}
}