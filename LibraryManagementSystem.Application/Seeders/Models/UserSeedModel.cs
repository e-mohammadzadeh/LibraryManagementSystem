namespace LibraryManagementSystem.Application.Seeders.Models;

public sealed class UserSeedModel
{
	public string FirstName { get; init; } = null!;
	public string LastName { get; init; } = null!;
	public string NationalCode { get; init; } = null!;
	public string Email { get; init; } = null!;
	public string PhoneNumber { get; init; } = null!;
	public DateOnly BirthDate { get; init; }
	public string RoleName { get; init; } = null!;
	public string Password { get; init; } = null!;
}