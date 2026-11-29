using LibraryManagementSystem.Application.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.ValueObjects;

namespace LibraryManagementSystem.Application.Seeders;

public static class AdminSeeder
{
	public static void EnsureAdmin(UserManagementService userService, string initialPassword)
	{
		var admin = new User
		{
			Person = new Person
			{
				FirstName = "Sara",
				LastName = "Admin",
				NationalCode = "2790806801",
				Email = Email.Create("admin@library.com"),
				PhoneNumber = PhoneNumber.Create("09120000010"),
				BirthDate = new DateOnly(1985, 3, 15)
			}
		};

		var result = userService.CreateInitialAdmin(admin, initialPassword);

		if (!result.IsSuccess)
			throw new InvalidOperationException($"Initial admin creation failed: {result.Message}");
	}
}