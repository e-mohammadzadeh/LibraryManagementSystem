using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.DTOs;

namespace LibraryManagementSystem.Application.Mapping;

public static class PersonMapper
{
	public static PersonDto ToDto(this Person person)
	{
		ArgumentNullException.ThrowIfNull(person);

		return new PersonDto
		{
			Id = person.Id,
			FirstName = person.FirstName,
			LastName = person.LastName,
			NationalCode = person.NationalCode,
			Email = person.Email,
			PhoneNumber = person.PhoneNumber,
			BirthDate = person.BirthDate,
			CreatedAt = person.CreatedAt,
			UpdatedAt = person.UpdatedAt,
			UpdatedByUserId = person.UpdatedByUserId
		};
	}
}