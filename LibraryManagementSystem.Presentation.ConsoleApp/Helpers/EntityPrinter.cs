using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Helpers;

public abstract class EntityPrinter<TDto, TViewMode> : IEntityPrinter<TDto, TViewMode> where TViewMode : struct, Enum
{
	protected abstract string EmptyMessage { get; }
	protected virtual bool UseWarningForEmpty => false;
	protected virtual int DetailLabelWidth => 18;
	protected virtual int DetailValueWidth => 55;
	protected abstract IReadOnlyList<DetailField<TDto>> GetDetailFields(TDto item);
	protected abstract IReadOnlyList<TableColumn<TDto>> GetColumns(TViewMode mode);
	protected virtual string GetDefaultTableTitle(TViewMode mode) => $"{typeof(TDto).Name.Replace("Dto", "")} List";
	protected virtual string GetDefaultDetailTitle() => $"{typeof(TDto).Name.Replace("Dto", "")} Details";


	public void PrintDetails(TDto item, string? title = null, bool clearConsole = true)
	{
		if (clearConsole) ConsoleHelper.ClearConsole();

		var rows = GetDetailFields(item)
			.Select(f => (f.Label, f.ValueSelector(item)))
			.ToList();
		ConsoleTable.PrintKeyValueTable(title ?? GetDefaultDetailTitle(), rows, DetailLabelWidth, DetailValueWidth);
	}


	public void PrintTable(IReadOnlyList<TDto> items, TViewMode mode = default, string? title = null,
		bool clearConsole = true, bool includeRowNumber = true)
	{
		if (items.Count == 0)
		{
			if (UseWarningForEmpty)
				ConsoleHelper.ShowWarning(EmptyMessage);
			else
				ConsoleHelper.ShowError(EmptyMessage);
			return;
		}

		if (clearConsole) ConsoleHelper.ClearConsole();

		var columns = GetColumns(mode);
		var headers = includeRowNumber
			? ["#", .. columns.Select(c => c.Header)]
			: columns.Select(c => c.Header).ToArray();

		var rows = items.Select((item, index) =>
		{
			var cells = columns.Select(c => c.ValueSelector(item));
			return includeRowNumber
				? [[(index + 1).ToString()], .. cells]
				: cells.ToArray();
		}).ToList();

		ConsoleTable.PrintTable(title ?? GetDefaultTableTitle(mode), headers, rows);
	}
}