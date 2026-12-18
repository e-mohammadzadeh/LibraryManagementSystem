using LibraryManagementSystem.Application.Seeders.Models;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Infrastructure.ValueObjects;

namespace LibraryManagementSystem.Application.Seeders;

public class InitialDataSeeder : IInitialDataSeeder
{
	private readonly IAuthorManagementService _authorService;
	private readonly ITranslatorManagementService _translatorService;
	private readonly IBookManagementService _bookService;
	private readonly IUserManagementService _userService;
	private readonly Dictionary<string, ContributorDto> _authors = [];
	private readonly Dictionary<string, ContributorDto> _translators = [];


	public InitialDataSeeder(IAuthorManagementService authorService, ITranslatorManagementService translatorService,
		IBookManagementService bookService, IUserManagementService userService)
	{
		_authorService = authorService;
		_translatorService = translatorService;
		_bookService = bookService;
		_userService = userService;
	}


	public ServiceResult<string> Initialize(ICurrentUserSession session)
	{
		ArgumentNullException.ThrowIfNull(session);

		if (!session.IsAdmin) return ServiceResult<string>.Fail(Messages.AccessDenied);


		return ServiceResult<string>.Ok("test", "Initial data initialized successfully.");
	}


	private void InitializeAuthors(InitialDataModel data, InitialDataSeedResult result)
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

			if (_authors.ContainsKey(seed.Key))
			{
				result.Errors.Add($"Duplicate author key: {seed.Key}");
				continue;
			}

			var existing = existingAuthors.FirstOrDefault(a => a.NationalCode == seed.NationalCode);
			if (existing is not null)
			{
				_authors.Add(seed.Key, existing);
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
			if (!addResult.IsSuccess || addResult.Data is null)
			{
				result.Errors.Add(
					$"Author '{seed.FirstName} {seed.LastName}' could not be created: {addResult.Message}");
				continue;
			}

			_authors.Add(seed.Key, addResult.Data);
			result.AuthorsCreated++;
		}
	}


	private void InitializeTranslators(InitialDataModel data, InitialDataSeedResult result)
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

			if (_translators.ContainsKey(seed.Key))
			{
				result.Errors.Add($"Duplicate translator key: {seed.Key}");
				continue;
			}

			var existing = existingTranslators.FirstOrDefault(t => t.NationalCode == seed.NationalCode);

			if (existing is not null)
			{
				_translators.Add(seed.Key, existing);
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

			if (!addResult.IsSuccess || addResult.Data is null)
			{
				result.Errors.Add(
					$"Translator '{seed.FirstName} {seed.LastName}' could not be created: {addResult.Message}");
				continue;
			}

			_translators.Add(seed.Key, addResult.Data);
			result.TranslatorsCreated++;
		}
	}
}