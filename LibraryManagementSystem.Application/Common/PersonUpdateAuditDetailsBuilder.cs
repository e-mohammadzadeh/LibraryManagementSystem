using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.DTOs.Contributor;
using LibraryManagementSystem.Infrastructure.ValueObjects;

namespace LibraryManagementSystem.Application.Common;

public static class PersonUpdateAuditDetailsBuilder
{
	public static string? Build(Person person, ContributorDto dto) =>
		Collect(new AuditChangeList(), person, dto).Build();


	public static AuditChangeList Collect(AuditChangeList changes, Person person, ContributorDto dto) =>
		Collect(changes, person, dto.FirstName, dto.LastName, dto.NationalCode, dto.Email, dto.PhoneNumber,
			dto.BirthDate);


	public static AuditChangeList Collect(AuditChangeList changes, Person person, string firstName, string lastName,
		string nationalCode, Email email, PhoneNumber phoneNumber, DateOnly birthDate) =>
		changes
			.Field("first name", person.FirstName, firstName)
			.Field("last name", person.LastName, lastName)
			.Hidden("national code", person.NationalCode, nationalCode)
			.Hidden("email", person.Email, email)
			.Hidden("phone number", person.PhoneNumber, phoneNumber)
			.Field("birth date", person.BirthDate, birthDate);
}