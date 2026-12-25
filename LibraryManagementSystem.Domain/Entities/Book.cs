using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.ValueObjects;

namespace LibraryManagementSystem.Domain.Entities;

public class Book
{
	[Key]
	public Guid Id { get; set; }

	[Required]
	[MaxLength(300)]
	public string Title { get; set; } = string.Empty;

	[Required]
	public ISBN ISBN { get; set; } = null!;

	public ICollection<BookAuthor> BookAuthors { get; set; } = [];
	public ICollection<BookTranslator> BookTranslators { get; set; } = [];

	[Required]
	public DateOnly PublishDate { get; set; }

	[Required]
	public BookGenre Genre { get; set; } = null!;

	[Required] [MaxLength(200)]
	public string Publisher { get; set; } = string.Empty;

	[Required]
	public Language OriginalLanguage { get; set; }

	[Range(1, 10)]
	public int TotalCopies { get; set; }

	[Range(1, 10)]
	public int AvailableCopies { get; set; }

	[MaxLength(2000)]
	public string? Description { get; set; }

	public DateTime CreatedAt { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public Guid? UpdatedByUserId { get; set; }
	public bool IsRemoved { get; set; }
}