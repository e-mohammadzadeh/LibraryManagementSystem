using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Infrastructure.DTOs;

public class BookDto
{
	[Required]
	public Guid Id { get; init; }

	[Required, MaxLength(300)]
	public string Title { get; set; } = null!;

	[Required]
	public ISBN ISBN { get; set; } = null!;

	public IReadOnlyList<ContributorDto> Authors { get; set; } = [];
	public IReadOnlyList<ContributorDto> Translators { get; set; } = [];

	[Required]
	public DateOnly PublishDate { get; set; }

	[Required]
	public BookGenre Genre { get; set; } = null!;

	[Required, MaxLength(200)]
	public string Publisher { get; set; } = null!;

	[Required]
	public Language OriginalLanguage { get; set; }

	[Range(1, 10)]
	public int TotalCopies { get; set; }

	public int AvailableCopies { get; init; }

	[MaxLength(2000)]
	public string? Description { get; set; }

	public Language? TranslatedLanguage { get; set; }
	public DateTime CreatedAt { get; init; }
	public DateTime? UpdatedAt { get; init; }
	public Guid UpdatedByUserId { get; init; }
}