using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.DTOs.Books;

namespace LibraryManagementSystem.Application.Common;

public static class BookUpdateAuditDetailsBuilder
{
	public static string? Build(Book book, BookDto dto, IReadOnlyList<Author> authors,
		IReadOnlyList<Translator> translators)
	{
		var changes = new AuditChangeList()
			.Field("book name", book.Title, dto.Title)
			.Field("ISBN", book.ISBN, dto.ISBN)
			.Field("publish date", book.PublishDate, dto.PublishDate)
			.Field("total copies", book.TotalCopies, dto.TotalCopies)
			.Field("genre", book.Genre, dto.Genre)
			.Field("publisher", book.Publisher, dto.Publisher)
			.Field("original language", book.OriginalLanguage, dto.OriginalLanguage)
			.Text("description", book.Description, dto.Description);

		if (!book.BookAuthors.Select(ba => ba.AuthorId).ToHashSet().SetEquals(authors.Select(a => a.Id)))
			changes.Note($"Changed authors from '{Names(book.BookAuthors.Select(ba => ba.Author.Person))}' " +
			             $"to '{Names(authors.Select(a => a.Person))}'.");

		if (!book.BookTranslators.Select(bt => bt.TranslatorId).ToHashSet().SetEquals(translators.Select(t => t.Id)))
			changes.Note(
				$"Changed translators from '{Names(book.BookTranslators.Select(bt => bt.Translator.Person))}' " +
				$"to '{Names(translators.Select(t => t.Person))}'.");

		if (book.BookTranslators.Count > 0 || translators.Count > 0)
			changes.Field("translated language",
				book.BookTranslators.Select(bt => bt.TranslationLanguage).FirstOrDefault(), dto.TranslatedLanguage);

		return changes.Build();
	}


	private static string Names(IEnumerable<Person> people)
	{
		var names = people.Select(p => $"{p.FirstName} {p.LastName}").Order().ToList();
		return names.Count == 0 ? "None" : string.Join(", ", names);
	}
}