using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.DTOs.Books;

namespace LibraryManagementSystem.Application.Common;

public static class BookUpdateAuditDetailsBuilder
{
	public static string? Build(Book book, BookDto dto, IReadOnlyList<Author>? resolvedAuthors = null, IReadOnlyList<Translator>? resolvedTranslators = null)
	{
		var changes = new List<string>();

		if (dto.Title != book.Title) changes.Add($"Changed book name from '{book.Title}' to '{dto.Title}'.");

		if (dto.ISBN != book.ISBN) changes.Add($"Changed ISBN from '{book.ISBN}' to '{dto.ISBN}'.");

		if (dto.PublishDate != book.PublishDate)
			changes.Add(
				$"Changed publish date from '{book.PublishDate:yyyy-MM-dd}' to '{dto.PublishDate:yyyy-MM-dd}'.");

		if (dto.TotalCopies != book.TotalCopies)
			changes.Add($"Changed total copies from '{book.TotalCopies}' to '{dto.TotalCopies}'.");

		if (dto.Genre != book.Genre) changes.Add($"Changed genre from '{book.Genre}' to '{dto.Genre}'.");

		if (dto.Publisher != book.Publisher)
			changes.Add($"Changed publisher from '{book.Publisher}' to '{dto.Publisher}'.");

		if (dto.Description != book.Description)
		{
			var oldDesc = string.IsNullOrWhiteSpace(book.Description) ? "None" : book.Description;
			var newDesc = string.IsNullOrWhiteSpace(dto.Description) ? "None" : dto.Description;
			changes.Add($"Changed description from '{oldDesc}' to '{newDesc}'.");
		}

		// Authors
		if (resolvedAuthors is not null)
		{
			var oldAuthors = book.BookAuthors
				.Select(ba => $"{ba.Author.Person.FirstName} {ba.Author.Person.LastName}")
				.OrderBy(name => name)
				.ToList();

			var newAuthors = resolvedAuthors
				.Select(a => $"{a.Person.FirstName} {a.Person.LastName}")
				.OrderBy(name => name)
				.ToList();

			if (!oldAuthors.SequenceEqual(newAuthors))
			{
				var oldText = oldAuthors.Count > 0 ? string.Join(", ", oldAuthors) : "None";
				var newText = newAuthors.Count > 0 ? string.Join(", ", newAuthors) : "None";
				changes.Add($"Changed authors from '{oldText}' to '{newText}'.");
			}
		}

		// Translators
		if (resolvedTranslators is not null)
		{
			var oldTranslators = book.BookTranslators
				.Select(bt => $"{bt.Translator.Person.FirstName} {bt.Translator.Person.LastName}")
				.OrderBy(name => name)
				.ToList();

			var newTranslators = resolvedTranslators
				.Select(t => $"{t.Person.FirstName} {t.Person.LastName}")
				.OrderBy(name => name)
				.ToList();

			if (!oldTranslators.SequenceEqual(newTranslators))
			{
				var oldText = oldTranslators.Count > 0 ? string.Join(", ", oldTranslators) : "None";
				var newText = newTranslators.Count > 0 ? string.Join(", ", newTranslators) : "None";
				changes.Add($"Changed translators from '{oldText}' to '{newText}'.");
			}
		}

		if (dto.OriginalLanguage != book.OriginalLanguage)
			changes.Add($"Changed original language from '{book.OriginalLanguage}' to '{dto.OriginalLanguage}'.");

		var oldTranslatedLanguage = book.BookTranslators
			.Select(bt => bt.TranslationLanguage)
			.FirstOrDefault();

		if (dto.TranslatedLanguage != oldTranslatedLanguage)
			changes.Add($"Changed translated language from '{oldTranslatedLanguage}' to '{dto.TranslatedLanguage}'.");

		return changes.Count > 0 ? string.Join(" ", changes) : null;
	}
}