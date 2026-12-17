namespace LibraryManagementSystem.Application.Seeders.Models;

public sealed class InitialDataModel
{
	public List<AuthorSeedModel> Authors { get; init; } = [];
	public List<TranslatorSeedModel> Translators { get; init; } = [];
	public List<BookSeedModel> Books { get; init; } = [];
	public List<UserSeedModel> Users { get; init; } = [];
}