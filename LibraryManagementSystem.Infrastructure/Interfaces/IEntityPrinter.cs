namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IEntityPrinter<in TDto, in TViewMode> where TViewMode : struct, Enum
{
	void PrintDetails(TDto item, string? title = null, bool clearConsole = true);


	void PrintTable(IReadOnlyList<TDto> items, TViewMode mode = default, string? title = null, bool clearConsole = true,
		bool includeRowNumber = true);
}