namespace LibraryManagementSystem.Application.Seeders.Models;

public sealed class TranslatorSeedModel
{
	public string Key { get; init; } = null!;
	public string FirstName { get; init; } = null!;
	public string LastName { get; init; } = null!;
	public string NationalCode { get; init; } = null!;
	public string Email { get; init; } = null!;
	public string PhoneNumber { get; init; } = null!;
	public DateOnly BirthDate { get; init; }
	public DateOnly? DeathDate { get; init; }
	public string? Biography { get; init; }
}