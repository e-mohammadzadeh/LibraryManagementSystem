using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;

public class DisplayFormat
{
	public static string[] Text(string? value, int? wrapWidth = null, string fallback = "-")
	{
		if (string.IsNullOrWhiteSpace(value)) return [fallback];
		return wrapWidth.HasValue ? ConsoleTable.WrapText(value, wrapWidth.Value) : [value];
	}


	public static string[] Date(DateTime value) => [value.ToString(ValidationConstants.DateFormat)];
	public static string[] Date(DateOnly value) => [value.ToString(ValidationConstants.DateFormat)];
	public static string[] DateTime(DateTime value) => [value.ToString(ValidationConstants.DateTimeFormat)];
	public static string[] Bool(bool value) => [value ? "Yes" : "No"];


	public static string[] Lines(string? value, string fallback = "-") =>
		string.IsNullOrWhiteSpace(value) ? [fallback] : value.Split('\n');


	public static string[] NullableDate(DateTime? value, string fallback = "N/A") =>
		[value?.ToString(ValidationConstants.DateFormat) ?? fallback];


	public static string[] NullableDate(DateOnly? value, string fallback = "N/A") =>
		[value?.ToString(ValidationConstants.DateFormat) ?? fallback];



	public static string[] NullableDateTime(DateOnly? value, string fallback = "N/A") =>
		[value?.ToString(ValidationConstants.DateFormat) ?? fallback];


	public static string[] NullableDateTime(DateTime? value, string fallback = "N/A") =>
		[value?.ToString(ValidationConstants.DateTimeFormat) ?? fallback];



	public static string[] List<TItem>(IEnumerable<TItem> items, Func<TItem, string> selector, string fallback = "-")
	{
		var result = items.Select(selector).ToArray();
		return result.Length > 0 ? result : [fallback];
	}
}