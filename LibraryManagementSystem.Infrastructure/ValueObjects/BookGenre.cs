using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Exceptions;

namespace LibraryManagementSystem.Infrastructure.ValueObjects;

public record BookGenre
{
	public Genre Value { get; }
	private BookGenre(Genre value) => Value = value;


	public static BookGenre Create(Genre value)
	{
		return !Enum.IsDefined(value)
			? throw new ValidationException("Genre", "Genre value is not a recognized genre.")
			: new BookGenre(value);
	}


	public override string ToString() => Value.ToString();
	public static implicit operator Genre(BookGenre genre) => genre.Value;
}