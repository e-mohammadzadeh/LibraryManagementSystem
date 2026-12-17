namespace LibraryManagementSystem.Application.Seeders.Models;

public sealed class BookSeedModel
{
	public string Title { get; init; } = null!;
	public string ISBN { get; init; } = null!;
	public List<string> Authors { get; init; } = [];
	public List<string> AuthorKeys { get; init; } = [];
	public List<string> Translators { get; init; } = [];
	public List<string> TranslatorKeys { get; init; } = [];
	public DateOnly PublishDate { get; init; }
	public string Genre { get; init; } = null!;
	public string Publisher { get; init; } = null!;
	public string OriginalLanguage { get; init; } = null!;
	public string? TranslatedLanguage { get; init; }
	public int TotalCopies { get; init; }
	public string? Description { get; init; }
}