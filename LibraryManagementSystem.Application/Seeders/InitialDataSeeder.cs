using LibraryManagementSystem.Application.Seeders.Models;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.Interfaces;

namespace LibraryManagementSystem.Application.Seeders;

public class InitialDataSeeder : IInitialDataSeeder
{
	private readonly IAuthorManagementService _authorService;
	private readonly ITranslatorManagementService _translatorService;
	private readonly IBookManagementService _bookService;
	private readonly IUserManagementService _userService;


	public InitialDataSeeder(IAuthorManagementService authorService, ITranslatorManagementService translatorService,
		IBookManagementService bookService, IUserManagementService userService)
	{
		_authorService = authorService;
		_translatorService = translatorService;
		_bookService = bookService;
		_userService = userService;
	}


	public ServiceResult<string> Initialize(InitialDataModel data, ICurrentUserSession session)
	{
		ArgumentNullException.ThrowIfNull(session);

		if (!session.IsAdmin) return ServiceResult<string>.Fail(Messages.AccessDenied);


		return ServiceResult<string>.Ok("test", "Initial data initialized successfully.");
	}
}