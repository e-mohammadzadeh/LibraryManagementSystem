using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Application.Seeders.Models;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Infrastructure.ValueObjects;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Seeders;

[RegisterService(typeof(IInitialDataSeeder), ServiceLifetime.Scoped)]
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


	public InitialDataSeedResult Initialize(InitialDataModel data, ICurrentUserSession session)
	{
		ArgumentNullException.ThrowIfNull(data);
		ArgumentNullException.ThrowIfNull(session);

		var result = new InitialDataSeedResult();
		var authors = new Dictionary<string, ContributorDto>(StringComparer.OrdinalIgnoreCase);
		var translators = new Dictionary<string, ContributorDto>(StringComparer.OrdinalIgnoreCase);

		InitializeAuthors(data, result, authors);
		InitializeTranslators(data,result, translators);
		InitializeBooks(data, result, authors, translators);
		InitializeUsers(data, result, session);

		return result;
	}


	private void InitializeAuthors(InitialDataModel data, InitialDataSeedResult result,
		Dictionary<string, ContributorDto> authors)
	{
		var existingAuthors = _authorService.GetAllAuthors().ToList();
		var removedAuthors = _userService.GetRemovedUsers().ToList();

		foreach (var seed in data.Authors)
		{
			if (string.IsNullOrWhiteSpace(seed.Key))
			{
				result.Errors.Add("An author has an empty key.");
				continue;
			}

			if (authors.ContainsKey(seed.Key))
			{
				result.Errors.Add($"Duplicate author key: {seed.Key}");
				continue;
			}

			var existing = existingAuthors.FirstOrDefault(a => a.NationalCode == seed.NationalCode);
			if (existing is not null)
			{
				authors.Add(seed.Key, existing);
				result.AuthorsSkipped++;
				continue;
			}

			var removed = removedAuthors.FirstOrDefault(a => a.NationalCode == seed.NationalCode);
			if (removed is not null)
			{
				result.AuthorsSkipped++;
				continue;
			}

			var dto = new ContributorDto
			{
				FirstName = seed.FirstName,
				LastName = seed.LastName,
				NationalCode = seed.NationalCode,
				Email = Email.Create(seed.Email),
				PhoneNumber = PhoneNumber.Create(seed.PhoneNumber),
				BirthDate = seed.BirthDate,
				DeathDate = seed.DeathDate,
				Biography = seed.Biography
			};

			var addResult = _authorService.AddAuthor(dto);
			if (addResult.IsFailure || addResult.Data is null)
			{
				result.Errors.Add(
					$"Author '{seed.FirstName} {seed.LastName}' could not be created: {addResult.Message}");
				continue;
			}

			authors.Add(seed.Key, addResult.Data);
			result.AuthorsCreated++;
		}
	}


	private void InitializeTranslators(InitialDataModel data, InitialDataSeedResult result,
		Dictionary<string, ContributorDto> translators)
	{
		var existingTranslators = _translatorService.GetAllTranslators().ToList();
		var removedTranslators = _translatorService.GetRemovedTranslators().ToList();

		foreach (var seed in data.Translators)
		{
			if (string.IsNullOrWhiteSpace(seed.Key))
			{
				result.Errors.Add("A translator has an empty key.");
				continue;
			}

			if (translators.ContainsKey(seed.Key))
			{
				result.Errors.Add($"Duplicate translator key: {seed.Key}");
				continue;
			}

			var existing = existingTranslators.FirstOrDefault(t => t.NationalCode == seed.NationalCode);

			if (existing is not null)
			{
				translators.Add(seed.Key, existing);
				result.TranslatorsSkipped++;
				continue;
			}

			var removed = removedTranslators.FirstOrDefault(t => t.NationalCode == seed.NationalCode);

			if (removed is not null)
			{
				result.TranslatorsSkipped++;
				continue;
			}

			var dto = new ContributorDto
			{
				FirstName = seed.FirstName,
				LastName = seed.LastName,
				NationalCode = seed.NationalCode,
				Email = Email.Create(seed.Email),
				PhoneNumber = PhoneNumber.Create(seed.PhoneNumber),
				BirthDate = seed.BirthDate,
				DeathDate = seed.DeathDate,
				Biography = seed.Biography
			};

			var addResult = _translatorService.AddTranslator(dto);

			if (addResult.IsFailure || addResult.Data is null)
			{
				result.Errors.Add(
					$"Translator '{seed.FirstName} {seed.LastName}' could not be created: {addResult.Message}");
				continue;
			}

			translators.Add(seed.Key, addResult.Data);
			result.TranslatorsCreated++;
		}
	}


	private void InitializeBooks(InitialDataModel data, InitialDataSeedResult result,
		Dictionary<string, ContributorDto> authors, Dictionary<string, ContributorDto> translators)
	{
		var existingBooks = _bookService.GetAllBooks().Select(b => b.ISBN.Value)
			.ToHashSet(StringComparer.OrdinalIgnoreCase);
		var removedBooks = _bookService.GetRemovedBooks().Select(b => b.ISBN.Value)
			.ToHashSet(StringComparer.OrdinalIgnoreCase);

		foreach (var seed in data.Books)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(seed.ISBN))
				{
					result.Errors.Add($"Book '{seed.Title}' has an empty ISBN.");
					continue;
				}

				var isbn = ISBN.Create(seed.ISBN);
				if (existingBooks.Contains(isbn.Value) || removedBooks.Contains(isbn.Value))
				{
					result.BooksSkipped++;
					continue;
				}

				if (!Enum.TryParse<Genre>(seed.Genre, true, out var genre) || !Enum.IsDefined(genre))
				{
					result.Errors.Add($"Book '{seed.Title}' has an invalid genre: '{seed.Genre}'.");
					continue;
				}

				if (!Enum.TryParse<Language>(seed.OriginalLanguage, true, out var originalLanguage) ||
				    !Enum.IsDefined(originalLanguage))
				{
					result.Errors.Add($"Book '{seed.Title}' has an invalid original language: '{seed.OriginalLanguage}'.");
					continue;
				}

				Language? translatedLanguage = null;
				if (!string.IsNullOrWhiteSpace(seed.TranslatedLanguage))
				{
					if (!Enum.TryParse<Language>(seed.TranslatedLanguage, true, out var parsedLanguage) ||
					    !Enum.IsDefined(parsedLanguage))
					{
						result.Errors.Add($"Book '{seed.Title}' has an invalid translated language: '{seed.TranslatedLanguage}'.");
						continue;
					}

					translatedLanguage = parsedLanguage;
				}

				var bookAuthors = new List<ContributorDto>();
				var bookTranslators = new List<ContributorDto>();

				var missingReference = false;

				foreach (var key in seed.AuthorKeys.Distinct())
				{
					if (!authors.TryGetValue(key, out var author))
					{
						result.Errors.Add($"Book '{seed.Title}' references unknown author key '{key}'.");
						missingReference = true;
						break;
					}

					bookAuthors.Add(author);
				}
				if (missingReference)
					continue;

				foreach (var key in seed.TranslatorKeys.Distinct())
				{
					if (!translators.TryGetValue(key, out var translator))
					{
						result.Errors.Add($"Book '{seed.Title}' references unknown translator key '{key}'.");
						missingReference = true;
						break;
					}

					bookTranslators.Add(translator);
				}

				if(missingReference)
					continue;

				var dto = new BookDto
				{
					Title = seed.Title,
					ISBN = isbn,
					Authors = bookAuthors,
					Translators = bookTranslators,
					PublishDate = seed.PublishDate,
					Genre = BookGenre.Create(genre),
					Publisher = seed.Publisher,
					OriginalLanguage = originalLanguage,
					TranslatedLanguage = translatedLanguage,
					TotalCopies = seed.TotalCopies,
					Description = seed.Description
				};

				var addResult = _bookService.AddBook(dto);

				if (addResult.IsFailure || addResult.Data is null)
				{
					result.Errors.Add($"Book '{seed.Title}' could not be created: {addResult.Message}.");
					continue;
				}

				existingBooks.Add(isbn.Value);
				result.BooksCreated++;
			}
			catch (Exception ex)
			{
				result.Errors.Add($"Book '{seed.Title}' could not be processed: {ex.Message}");
			}
		}
	}


	private void InitializeUsers(InitialDataModel data, InitialDataSeedResult result, ICurrentUserSession session)
	{
		var existingUsers = _userService.GetAllUsers().Select(u => u.NationalCode).ToHashSet(StringComparer.Ordinal);
		var removedUsers = _userService.GetRemovedUsers().Select(u => u.NationalCode).ToHashSet(StringComparer.Ordinal);

		foreach (var seed in data.Users)
		{
			try
			{
				if (existingUsers.Contains(seed.NationalCode) || removedUsers.Contains(seed.NationalCode))
				{
					result.UsersSkipped++;
					continue;
				}

				if (!Enum.TryParse<LibraryUserRole>(seed.Role, true, out var role) || !Enum.IsDefined(role))
				{
					result.Errors.Add($"User '{seed.FirstName} {seed.LastName}' has an invalid role: '{seed.Role}'.");
					continue;
				}

				if (!_userService.CanAssignRole(role))
				{
					result.Errors.Add($"The current administrator cannot assign role '{role}' to '{seed.FirstName} {seed.LastName}'.");
					continue;
				}

				var dto = new UserDto
				{
					FirstName = seed.FirstName,
					LastName = seed.LastName,
					NationalCode = seed.NationalCode,
					Email = Email.Create(seed.Email),
					PhoneNumber = PhoneNumber.Create(seed.PhoneNumber),
					BirthDate = seed.BirthDate,
					RoleName = role,
					Password = seed.Password
				};

				var addResult = _userService.AddUser(dto, session);

				if (addResult.IsFailure || addResult.Data is null)
				{
					result.Errors.Add($"User '{seed.FirstName} {seed.LastName}' could not be created: {addResult.Message}");
					continue;
				}

				existingUsers.Add(seed.NationalCode);
				result.UsersCreated++;
			}
			catch (Exception ex)
			{
				result.Errors.Add($"User '{seed.FirstName} {seed.LastName}' could not be processed: {ex.Message}");
			}
		}
	}
}