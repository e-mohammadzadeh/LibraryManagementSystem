namespace LibraryManagementSystem.Infrastructure.Common;

public static class TextNormalizer
{
	public static string ToLatinDigits(string value)
	{
		var chars = value.ToCharArray();
		for (var i = 0; i < chars.Length; i++)
		{
			chars[i] = chars[i] switch
			{
				>= '\u06F0' and <= '\u06F9' => (char)('0' + (chars[i] - '\u06F0')), // Persian digits
				>= '\u0660' and <= '\u0669' => (char)('0' + (chars[i] - '\u0660')), // Arabic-Indic digits
				_ => chars[i]
			};
		}

		return new string(chars);
	}


	public static string NormalizeNationalCode(string value) =>
		new(ToLatinDigits(value).Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray());
}