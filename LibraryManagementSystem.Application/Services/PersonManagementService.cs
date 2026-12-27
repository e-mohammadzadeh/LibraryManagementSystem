using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Application.Validators;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Interfaces;
using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Application.Services;

[RegisterService(typeof(IPersonManagementService), ServiceLifetime.Scoped)]
public class PersonManagementService : IPersonManagementService
{
	private readonly IPersonRepository _personRepository;
	private readonly PersonUniquenessChecker _uniquenessChecker;


	public PersonManagementService(IPersonRepository personRepository, PersonUniquenessChecker uniquenessChecker)
	{
		_personRepository = personRepository;
		_uniquenessChecker = uniquenessChecker;
	}


	public ServiceResult<PersonDto> ResolveOrCreatePerson(ContributorDto dto)
	{
		ArgumentNullException.ThrowIfNull(dto);

		dto.NationalCode = TextNormalizer.NormalizeNationalCode(dto.NationalCode);

		var existingPerson = _personRepository.GetByNationalCode(dto.NationalCode, EntityFilter.All);
		if (existingPerson is not null)
		{
			var existingDuplicate =
				GetDuplicateMessage(_uniquenessChecker.Check(existingPerson, dto.NationalCode, dto.Email,
					dto.PhoneNumber));

			return existingDuplicate is not null
				? ServiceResult<PersonDto>.Fail(existingDuplicate)
				: ServiceResult<PersonDto>.Ok(existingPerson.ToDto(), "Existing person found. Stored details are used.");
		}

		var duplicateMessage = GetDuplicateMessage(_uniquenessChecker.Check(dto.NationalCode, dto.Email, dto.PhoneNumber));
		if (duplicateMessage is not null)
			return ServiceResult<PersonDto>.Fail(duplicateMessage);
		
		var person = new Person
		{
			FirstName = dto.FirstName,
			LastName = dto.LastName,
			NationalCode = dto.NationalCode,
			Email = dto.Email,
			PhoneNumber = dto.PhoneNumber,
			BirthDate = dto.BirthDate
		};

		_personRepository.Add(person);
		return ServiceResult<PersonDto>.Ok(person.ToDto(), "Person was created successfully.");
	}


	public ServiceResult<PersonDto> UpdatePerson(Guid personId, ContributorDto dto, Guid? updatedBy = null)
	{
		ArgumentNullException.ThrowIfNull(dto);

		var person = _personRepository.GetById(personId);
		if (person is null) return ServiceResult<PersonDto>.Fail("Person was not found.");

		var duplicate = _uniquenessChecker.Check(person, dto.NationalCode, dto.Email, dto.PhoneNumber);
		var duplicateMessage = GetDuplicateMessage(duplicate);
		if (duplicateMessage is not null) return ServiceResult<PersonDto>.Fail(duplicateMessage);

		var noChanges =
			person.FirstName == dto.FirstName &&
			person.LastName == dto.LastName &&
			person.NationalCode == dto.NationalCode &&
			person.Email == dto.Email &&
			person.PhoneNumber == dto.PhoneNumber &&
			person.BirthDate == dto.BirthDate;

		if (noChanges) return ServiceResult<PersonDto>.Warning(person.ToDto(), Messages.NoChangesDetected);

		person.FirstName = dto.FirstName;
		person.LastName = dto.LastName;
		person.NationalCode = dto.NationalCode;
		person.Email = dto.Email;
		person.PhoneNumber = dto.PhoneNumber;
		person.BirthDate = dto.BirthDate;
		person.UpdatedByUserId = updatedBy;

		_personRepository.Update(person);
		return ServiceResult<PersonDto>.Ok(person.ToDto(), "Person information was updated successfully.");
	}


	private static bool HasActiveRole(Person person)
	{
		return
			(person.Author is not null && !person.Author.IsRemoved) ||
			(person.Translator is not null && !person.Translator.IsRemoved) ||
			(person.User is not null && !person.User.IsRemoved);
	}


	private static string? GetDuplicateMessage(DuplicateField duplicate)
	{
		return duplicate switch
		{
			DuplicateField.NationalCode => Messages.DuplicateNationalCodeMessage,
			DuplicateField.Email => Messages.DuplicateEmailMessage,
			DuplicateField.PhoneNumber => Messages.DuplicatePhoneNumberMessage,
			DuplicateField.None => null,
			_ => throw new ArgumentOutOfRangeException(nameof(duplicate))
		};
	}
}