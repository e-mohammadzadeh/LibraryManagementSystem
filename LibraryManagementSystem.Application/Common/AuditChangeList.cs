using LibraryManagementSystem.Infrastructure.Common;

namespace LibraryManagementSystem.Application.Common;

public sealed class AuditChangeList
{
	public const int MaxLength = 2000;
	private const int PreviewLength = 40;
	private readonly List<string> _changes = [];


	public AuditChangeList Field<T>(string name, T oldValue, T newValue)
	{
		if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
			_changes.Add($"Changed {name} from '{Format(oldValue)}' to '{Format(newValue)}'.");
		return this;
	}


	public AuditChangeList Hidden<T>(string name, T oldValue, T newValue)
	{
		if (!EqualityComparer<T>.Default.Equals(oldValue, newValue)) _changes.Add($"Changed {name}.");
		return this;
	}


	public AuditChangeList Text(string name, string? oldValue, string? newValue, bool showValues = true)
	{
		if (string.Equals(oldValue, newValue, StringComparison.Ordinal)) return this;

		var oldText = string.IsNullOrWhiteSpace(oldValue) ? "" : oldValue;
		if (oldText == null) throw new ArgumentNullException(nameof(oldText));
		var newText = string.IsNullOrWhiteSpace(newValue) ? "" : newValue;

		_changes.Add(showValues
			? $"Changed {name} from '{Shorten(oldText)}' to '{Shorten(newText)}'."
			: $"Changed {name}.");

		return this;
	}


	public AuditChangeList Note(string text)
	{
		_changes.Add(text);
		return this;
	}


	public string? Build()
	{
		if (_changes.Count == 0) return null;
		var text = string.Join(" ", _changes);
		return text.Length <= MaxLength ? text : text[..(MaxLength - 3)] + "...";
	}


	private static string Format<T>(T value) =>
		value switch
		{
			null => "None",
			string s when string.IsNullOrWhiteSpace(s) => "None",
			DateOnly d => d.ToString(ValidationConstants.DateFormat),
			_ => value.ToString() ?? "None"
		};


	private static string Shorten(string value) =>
		value.Length == 0 ? "None" : value.Length <= PreviewLength ? value : value[..PreviewLength] + "...";
}