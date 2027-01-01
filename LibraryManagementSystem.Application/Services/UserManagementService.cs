using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Application.Validators;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Enums.Search;
using LibraryManagementSystem.Infrastructure.Enums.Sort;
using LibraryManagementSystem.Infrastructure.Exceptions;
using LibraryManagementSystem.Infrastructure.Interfaces;
using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Application.Services;

[RegisterService(typeof(IUserManagementService), ServiceLifetime.Scoped)]
public class UserManagementService : IUserManagementService
{
	private readonly IPersonManagementService _personService;
	private readonly IUserRepository _userRepository;
	private readonly IRoleRepository _roleRepository;
	private readonly ILoanRepository _loanRepository;
	private readonly IFineRepository _finesRepository;
	private readonly IPasswordHasher _passwordHasher;
	private readonly IAuthorizationService _authorization;
	private readonly IAuditLogManagementService _auditLog;
	private readonly IUnitOfWork _unitOfWork;


	public UserManagementService(IPersonManagementService personService, IUserRepository userRepository,
		IRoleRepository roleRepository, ILoanRepository loanRepository, IFineRepository fineRepository,
		IPasswordHasher passwordHasher, IAuthorizationService authorization, IAuditLogManagementService auditLog,
		IUnitOfWork unitOfWork)
	{
		_personService = personService;
		_userRepository = userRepository;
		_roleRepository = roleRepository;
		_loanRepository = loanRepository;
		_finesRepository = fineRepository;
		_passwordHasher = passwordHasher;
		_authorization = authorization;
		_auditLog = auditLog;
		_unitOfWork = unitOfWork;
	}


	public ServiceResult<UserDto> AddUser(UserDto dto, ICurrentUserSession session)
	{
		ArgumentNullException.ThrowIfNull(dto);
		ArgumentNullException.ThrowIfNull(session);
		if (!_authorization.HasPermission(Permission.AddUser))
			return ServiceResult<UserDto>.Fail(Messages.AccessDenied);

		var dateValidation = Validator.UserBirthDateValidator(dto.BirthDate);
		if (!dateValidation.IsValid) return ServiceResult<UserDto>.Fail(dateValidation.ErrorMessage!);

		if (!CanAssignRole(dto.RoleName)) return ServiceResult<UserDto>.Fail(Messages.CanOnlyAssignAllowedRoles);

		var role = _roleRepository.GetByName(dto.RoleName);
		if (role is null) return ServiceResult<UserDto>.Fail(Messages.CanOnlyAssignAllowedRoles);

		using var tx = _unitOfWork.Begin();

		var personDto = ToContributorDto(dto);
		var personResult = _personService.ResolveOrCreatePerson(personDto);
		if (!personResult.IsSuccess) return ServiceResult<UserDto>.Fail(personResult.Message!);
		var person = personResult.Data!;

		var existingUser = _userRepository.GetByPersonId(person.Id, EntityFilter.All);
		if (existingUser is not null)
		{
			if (!existingUser.IsRemoved) return ServiceResult<UserDto>.Fail("This person already has a user account");
			if (!session.IsAdmin) return ServiceResult<UserDto>.Fail(Messages.AccessDenied);
			if (existingUser.RoleId != role.Id)
				return ServiceResult<UserDto>.Fail(
					"This person already has a removed account with a different role. Restore the existing role first.");

			var restoreResult = RestoreUser(existingUser, session.CurrentUser.Id);
			if (!restoreResult.IsSuccess) return restoreResult;

			tx.Commit();
			return ServiceResult<UserDto>.Warning(restoreResult.Data!, Messages.RemovedPersonRestored);
		}

		var passwordResult = _passwordHasher.CreatePasswordHash(dto.Password);

		var newUser = new User
		{
			PersonId = person.Id,
			RoleId = role.Id,
			Role = role,
			IsActive = true,
			MembershipStartDate = AppClock.Today,
			MembershipExpiryDate = AppClock.Today.AddYears(ValidationConstants.MembershipPeriod),
			PasswordHash = passwordResult.Hash,
			PasswordSalt = passwordResult.Salt
		};

		_userRepository.Add(newUser);
		var savedUser = _userRepository.GetById(newUser.Id, EntityFilter.Active);
		if (savedUser is null) return ServiceResult<UserDto>.Fail(Messages.UserAddFailed);
		_auditLog.Record(AuditAction.UserCreated, "User", savedUser.Id, "New user role created.");

		tx.Commit();
		return ServiceResult<UserDto>.Ok(savedUser.ToDto(), Messages.UserAddedSuccessfully);
	}


	public ServiceResult<UserDto> UpdateUser(UserDto dto, ICurrentUserSession session, Guid? updatedBy = null)
	{
		ArgumentNullException.ThrowIfNull(dto);
		ArgumentNullException.ThrowIfNull(session);

		var user = _userRepository.GetById(dto.Id, EntityFilter.Active);
		if (user is null) return ServiceResult<UserDto>.Fail(Messages.UserUpdateFailed);

		var isSelf = session.CurrentUser.Id == dto.Id;
		if (isSelf)
		{
			if (!_authorization.HasPermission(Permission.EditOwnProfile))
				return ServiceResult<UserDto>.Fail(Messages.AccessDenied);
		}
		else
		{
			if (!_authorization.HasPermission(Permission.EditUser))
				return ServiceResult<UserDto>.Fail(Messages.AccessDenied);
		}

		var personChanged = PersonUpdateAuditDetailsBuilder.Build(user.Person, ToContributorDto(dto)) is not null;
		var roleChanged = user.Role.Name != dto.RoleName;
		var emailChanged = !Equals(user.Person.Email, dto.Email);
		if (!personChanged && !roleChanged)
			return ServiceResult<UserDto>.Warning(user.ToDto(), Messages.NoChangesDetected);

		if (emailChanged && !isSelf && !_authorization.HasPermission(Permission.EditUserRoles))
			return ServiceResult<UserDto>.Fail(Messages.AccessDenied);

		if (roleChanged)
		{
			if (!_authorization.HasPermission(Permission.EditUserRoles))
				return ServiceResult<UserDto>.Fail(Messages.AccessDenied);

			if (!CanAssignRole(dto.RoleName)) return ServiceResult<UserDto>.Fail(Messages.CanOnlyAssignAllowedRoles);

			var requestedRole = _roleRepository.GetByName(dto.RoleName);
			if (requestedRole is null) return ServiceResult<UserDto>.Fail(Messages.CanOnlyAssignAllowedRoles);

			user.RoleId = requestedRole.Id;
			user.Role = requestedRole;
		}

		var auditDetails = UserUpdateAuditDetailsBuilder.Build(user, dto) ?? "User updated.";

		using var tx = _unitOfWork.Begin();

		if (personChanged)
		{
			var personResult = _personService.UpdatePerson(user.PersonId, ToContributorDto(dto), updatedBy);
			if (personResult.IsFailure) return ServiceResult<UserDto>.Fail(personResult.Message!);
		}


		user.UpdatedByUserId = updatedBy;
		_userRepository.Update(user);

		var updatedUser = _userRepository.GetById(dto.Id, EntityFilter.Active);
		if (updatedUser is null) return ServiceResult<UserDto>.Fail(Messages.UserUpdateFailed);
		_auditLog.Record(AuditAction.UserUpdated, "User", dto.Id, auditDetails);
		tx.Commit();

		if (isSelf) session.UpdateCurrentUser(updatedUser.ToAuthUserDto());
		return ServiceResult<UserDto>.Ok(updatedUser.ToDto(), Messages.UserUpdatedSuccessfully);
	}


	public ServiceResult<UserDto> RemoveUser(Guid userId, ICurrentUserSession? session = null)
	{
		if (!_authorization.HasPermission(Permission.RemoveUser))
			return ServiceResult<UserDto>.Fail(Messages.AccessDenied);

		var user = _userRepository.GetById(userId, EntityFilter.Active);
		if (user is null) return ServiceResult<UserDto>.Fail(Messages.UserRemoveFailed);

		if (session is not null && session.CurrentUser.Id == userId)
			return ServiceResult<UserDto>.Fail(Messages.CannotRemoveYourself);

		if (session is not null && !CanRemoveUser(session, user))
			return ServiceResult<UserDto>.Fail(Messages.AccessDenied);

		if (_loanRepository.GetByUserId(userId, LoanFilter.Active).Count > 0)
			return ServiceResult<UserDto>.Fail(Messages.UserRemovalFailedByActiveLoans);

		if (_finesRepository.HasFines(userId, FineFilter.Unpaid))
			return ServiceResult<UserDto>.Fail(Messages.UserRemovalFailedByUnpaidFines);

		user.UpdatedByUserId = session?.CurrentUser.Id;

		using var tx = _unitOfWork.Begin();

		_userRepository.Remove(user);

		var removedUser = _userRepository.GetById(userId, EntityFilter.Removed);
		if (removedUser is null) return ServiceResult<UserDto>.Fail(Messages.UserRemoveFailed);

		_auditLog.Record(AuditAction.UserRemoved, "User", userId, "User removed.");

		tx.Commit();
		return ServiceResult<UserDto>.Ok(removedUser.ToDto(), Messages.UserRemovedSuccessfully);
	}


	private bool CanRemoveUser(ICurrentUserSession session, User user)
	{
		if (!_authorization.HasPermission(Permission.RemoveUser)) return false;

		if (session.IsAdmin) return user.Role.Name != LibraryUserRole.Admin;
		if (session.IsLibrarian) return user.Role.Name == LibraryUserRole.Member;
		return false;
	}


	public IReadOnlyList<UserDto> SearchUser(string searchItem, UserSearchField field)
	{
		if (!_authorization.HasPermission(Permission.SearchUser) || string.IsNullOrWhiteSpace(searchItem)) return [];

		Func<User, string?> selector = field switch
		{
			UserSearchField.FullName => user => $"{user.Person.FirstName} {user.Person.LastName}",
			UserSearchField.NationalCode => user => user.Person.NationalCode,
			UserSearchField.Email => user => user.Person.Email,
			UserSearchField.PhoneNumber => user => user.Person.PhoneNumber,
			UserSearchField.Role => user => user.Role.Name.ToString(),
			_ => throw new ArgumentOutOfRangeException(nameof(field))
		};

		return
		[
			.. _userRepository.GetAll(EntityFilter.Active)
				.Where(user =>
				{
					var value = selector(user);
					return value is not null &&
					       value.Contains(searchItem, StringComparison.OrdinalIgnoreCase);
				})
				.Select(user => user.ToDto())
		];
	}


	public IReadOnlyList<UserDto> SearchByRole(Guid roleId) =>
	[
		.. _userRepository
			.GetAll(EntityFilter.Active)
			.Where(user => user.Role.Id == roleId)
			.Select(user => user.ToDto())
	];


	public IReadOnlyList<UserDto> GetAllUsers(UserSortField sortField = UserSortField.FullName,
		SortDirection sortDirection = SortDirection.Ascending, Guid? excludeUserId = null)
	{
		if (!_authorization.HasPermission(Permission.ViewAllUsers)) return [];

		var users = _userRepository
			.GetAll(EntityFilter.Active)
			.Where(u => excludeUserId == null || u.Id != excludeUserId)
			.Select(u => u.ToDto());

		Func<UserDto, object> keySelector = sortField switch
		{
			UserSortField.FirstName => u => u.FirstName,
			UserSortField.LastName => u => u.LastName,
			UserSortField.FullName => u => u.FullName,
			UserSortField.NationalCode => u => u.NationalCode,
			UserSortField.Email => u => u.Email.Value,
			UserSortField.BirthDate => u => u.BirthDate,
			UserSortField.Role => u => u.RoleName,
			UserSortField.MembershipStartDate => u => u.MembershipStartDate,
			UserSortField.MembershipExpiryDate => u => u.MembershipExpiryDate,
			UserSortField.LastLoginDate => u => u.LastLoginDate.ToString() ?? "N/A",
			_ => throw new ArgumentOutOfRangeException(nameof(sortField))
		};

		var sorted = sortDirection == SortDirection.Ascending
			? users.OrderBy(keySelector)
			: users.OrderByDescending(keySelector);

		return [.. sorted];
	}


	public UserDto? GetUserById(Guid id) => _userRepository.GetById(id, EntityFilter.Active)?.ToDto();


	public IReadOnlyList<UserDto> GetRemovedUsers()
	{
		if (!_authorization.HasPermission(Permission.ViewRemovedUsers)) return [];
		return [.. _userRepository.GetAll(EntityFilter.Removed).Select(a => a.ToDto())];
	}


	public ServiceResult<string> ChangePassword(Guid userId, string? currentPassword, string newPassword,
		ICurrentUserSession session)
	{
		ArgumentNullException.ThrowIfNull(session);
		var isOwn = session.CurrentUser.Id == userId;
		if (!isOwn && !_authorization.HasPermission(Permission.ChangePassword))
			return ServiceResult<string>.Fail(Messages.OnlyAdminCanResetPassword);

		var user = _userRepository.GetById(userId, EntityFilter.Active);
		if (user is null || user.IsRemoved) return ServiceResult<string>.Fail(Messages.UserNotFound);

		if (user.ShouldRemove) return ServiceResult<string>.Fail(Messages.UserFlaggedForRemoval);

		// Own change: verify current password
		if (isOwn)
		{
			if (string.IsNullOrWhiteSpace(currentPassword) ||
			    !_passwordHasher.VerifyPassword(currentPassword, user.PasswordHash, user.PasswordSalt))
				return ServiceResult<string>.Fail(Messages.PasswordChangeFailed);

			if (newPassword == currentPassword) return ServiceResult<string>.Fail(Messages.SelectDifferentNewPassword);
		}

		if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < ValidationConstants.MinPasswordLength)
			return ServiceResult<string>.Fail(Messages.MinimumPasswordLength);

		using var tx = _unitOfWork.Begin();

		var hashResult = _passwordHasher.CreatePasswordHash(newPassword);
		SetPasswordHash(userId, hashResult.Hash, hashResult.Salt);

		var message = isOwn ? Messages.PasswordChangedSuccessfully : Messages.PasswordResetSuccessfully;
		_auditLog.Record(AuditAction.UserPasswordChanged, "User", userId, "User password changed.");

		tx.Commit();
		return ServiceResult<string>.Ok(user.Person.Email, message);
	}


	public ServiceResult<UserDto> RenewMembership(Guid userId, int years)
	{
		if (!_authorization.HasAnyPermission(Permission.RenewLibrarianMembership,
			    Permission.RenewMemberMembership))
			return ServiceResult<UserDto>.Fail(Messages.AccessDenied);

		var user = _userRepository.GetById(userId, EntityFilter.Active);
		if (user is null) return ServiceResult<UserDto>.Fail(Messages.UserNotFound);

		if (user.ShouldRemove)
			return ServiceResult<UserDto>.Fail(string.Format(Messages.UserMarkedForRemoval,
				$"{user.Person.FirstName} {user.Person.LastName}"));

		if (years <= 0) return ServiceResult<UserDto>.Fail(Messages.InvalidMembershipRenewalPeriod);

		if (!_authorization.HasPermission(Permission.RenewInactiveMembership) && !user.IsActive)
			return ServiceResult<UserDto>.Fail(Messages.RenewInactiveMembership);


		switch (user.Role.Name)
		{
			case LibraryUserRole.Librarian:
			{
				if (!_authorization.HasPermission(Permission.RenewLibrarianMembership))
					return ServiceResult<UserDto>.Fail(Messages.AccessDenied);
				break;
			}
			case LibraryUserRole.Member:
			{
				if (!_authorization.HasPermission(Permission.RenewMemberMembership))
					return ServiceResult<UserDto>.Fail(Messages.AccessDenied);
				break;
			}
			default:
				return ServiceResult<UserDto>.Fail(Messages.AccessDenied);
		}

		using var tx = _unitOfWork.Begin();

		RenewMembership(user, years);
		_userRepository.Update(user);
		_auditLog.Record(AuditAction.MembershipRenewed, "User", userId, "User membership renewed.");

		tx.Commit();
		return ServiceResult<UserDto>.Ok(user.ToDto(), Messages.MembershipRenewedSuccessfully);
	}


	public bool FlagForRemoval(Guid userId)
	{
		var user = _userRepository.GetById(userId, EntityFilter.Active);
		if (user == null || user.ShouldRemove) return false;
		if (user.Role.Name == LibraryUserRole.Admin) return false;

		user.ShouldRemove = true;
		_userRepository.Update(user);
		return true;
	}


	public void SetPasswordHash(Guid userId, byte[] passwordHash, byte[] passwordSalt)
	{
		ArgumentNullException.ThrowIfNull(passwordHash);
		ArgumentNullException.ThrowIfNull(passwordSalt);

		if (passwordHash.Length == 0) throw new ArgumentException("Password hash cannot be empty.");
		if (passwordSalt.Length == 0) throw new ArgumentException("Password salt cannot be empty.");

		var user = _userRepository.GetById(userId, EntityFilter.Active) ?? throw new NotFoundException("User", userId);

		user.PasswordHash = passwordHash;
		user.PasswordSalt = passwordSalt;

		_userRepository.Update(user);
	}


	public void UpdateLastLogin(Guid userId)
	{
		var user = _userRepository.GetById(userId, EntityFilter.Active);
		if (user == null) return;
		user.LastLoginDate = user.PreviousLoginDate;
		user.PreviousLoginDate = AppClock.Now;
		_userRepository.UpdateLoginDates(user);
	}


	public void UpdateLastLoginInLogout(Guid userId)
	{
		var user = _userRepository.GetById(userId, EntityFilter.Active);
		if (user is null) return;
		user.LastLoginDate = user.PreviousLoginDate;
		user.PreviousLoginDate = AppClock.Now;
		_userRepository.UpdateLoginDates(user);
	}



	public bool CanAssignRole(LibraryUserRole role)
	{
		return role switch
		{
			LibraryUserRole.Member => _authorization.HasPermission(Permission.AssignMemberRole),
			LibraryUserRole.Librarian => _authorization.HasPermission(Permission.AssignLibrarianRole),
			LibraryUserRole.Admin => _authorization.HasPermission(Permission.AssignAdminRole),
			_ => false
		};
	}


	private ServiceResult<UserDto> RestoreUser(User user, Guid? updatedByUserId = null)
	{
		ArgumentNullException.ThrowIfNull(user);

		if (!user.IsRemoved) return ServiceResult<UserDto>.Fail(Messages.UserRestoreFailed);
		_userRepository.Restore(user, updatedByUserId);

		var restoredUser = _userRepository.GetById(user.Id, EntityFilter.Active);
		if (restoredUser is null) return ServiceResult<UserDto>.Fail(Messages.UserRestoreFailed);

		_auditLog.Record(AuditAction.UserRestored, "User", user.Id, "User restored.");
		return ServiceResult<UserDto>.Ok(restoredUser.ToDto(), Messages.UserRestoredSuccessfully);
	}


	internal ServiceResult<User> CreateInitialAdmin(User user, string initialPassword)
	{
		ArgumentNullException.ThrowIfNull(user);

		if (string.IsNullOrWhiteSpace(initialPassword))
			throw new ArgumentException("Initial password cannot be empty.", nameof(initialPassword));

		var role = _roleRepository.GetByName(LibraryUserRole.Admin) ??
		           throw new InvalidOperationException("Admin role is missing. Did the migration run?");

		if (_userRepository.HasUserWithRole(role.Id))
			return ServiceResult<User>.Ok(user, "An active administrator already exists.");

		var person = user.Person;
		var personDto = new ContributorDto
		{
			FirstName = person.FirstName,
			LastName = person.LastName,
			NationalCode = person.NationalCode,
			Email = person.Email,
			PhoneNumber = person.PhoneNumber,
			BirthDate = person.BirthDate
		};

		var personResult = _personService.ResolveOrCreatePerson(personDto);
		if (personResult.IsFailure) return ServiceResult<User>.Fail(personResult.Message!);

		var resolvedPerson = personResult.Data!;

		if (_userRepository.GetByPersonId(resolvedPerson.Id, EntityFilter.All) is not null)
			return ServiceResult<User>.Fail("This person already has a user account.");

		user.PersonId = resolvedPerson.Id;
		user.RoleId = role.Id;
		user.Role = role;
		user.IsActive = true;

		var passwordResult = _passwordHasher.CreatePasswordHash(initialPassword);
		user.PasswordHash = passwordResult.Hash;
		user.PasswordSalt = passwordResult.Salt;
		user.MembershipStartDate = AppClock.Today;
		user.MembershipExpiryDate = AppClock.Today.AddYears(ValidationConstants.AdminMembershipPeriod);

		_userRepository.Add(user);

		var savedUser = _userRepository.GetById(user.Id, EntityFilter.Active);
		if (savedUser is null)
			return ServiceResult<User>.Fail("Initial administrator could not be retrieved after creation.");

		_auditLog.RecordSystemEvent(AuditAction.UserCreated, "User", savedUser.Id,
			"Initial administrator created by the system.");

		return ServiceResult<User>.Ok(savedUser, Messages.UserAddedSuccessfully);
	}


	private static void RenewMembership(User user, int years = 1)
	{
		var renewalBase = user.MembershipExpiryDate > AppClock.Today
			? user.MembershipExpiryDate // extend from current expiry if not yet expired
			: AppClock.Today; // restart from today if already expired

		user.MembershipExpiryDate = renewalBase.AddYears(years);
		user.IsActive = true;
		user.UpdatedAt = AppClock.Now;
	}



	private static ContributorDto ToContributorDto(UserDto dto)
	{
		return new ContributorDto
		{
			Id = dto.Id,
			FirstName = dto.FirstName,
			LastName = dto.LastName,
			NationalCode = dto.NationalCode,
			Email = dto.Email,
			PhoneNumber = dto.PhoneNumber,
			BirthDate = dto.BirthDate
		};
	}
}