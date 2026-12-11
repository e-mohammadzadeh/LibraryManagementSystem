using LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;

namespace LibraryManagementSystem.Presentation.ConsoleApp.Helpers;

public abstract class EntityPrinter<TDto, TViewMode> where TViewMode : struct, Enum
{
	protected abstract string EmptyMessage { get; }
	protected virtual bool UseWarningForEmpty => false;
	protected virtual int DetailLabelWidth => 18;
	protected virtual int DetailValueWidth => 55;
	protected abstract IReadOnlyList<DetailField<TDto>> GetDetailFields(TDto item);
	protected abstract IReadOnlyList<DetailField<TDto>> GetColumns(TViewMode mode);
	protected virtual string GetDefaultTableTitle(TViewMode mode) => $"{typeof(TDto).Name.Replace("Dto", "")} List";
	protected virtual string GetDefaultDetailTitle() => $"{typeof(TDto).Name.Replace("Dto", "")} Details";


	public void PrintDetails(TDto item, string? title = null, bool clearConsole = true)
	{
		if(clearConsole)
			ConsoleHelper.ClearConsole();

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
			if(UseWarningForEmpty)
				ConsoleHelper.ShowError(EmptyMessage);
			else
				ConsoleHelper.ShowError(EmptyMessage);
			return;
		}

		if (clearConsole)
			ConsoleHelper.ClearConsole();

		var columns = GetColumns(mode);
		var headers = includeRowNumber
			? new[] { "#" }.Concat(columns.Select(c => c.Header)).ToArray()
			: columns.Select(c => c.Header).ToArray();

		var rows = items.Select((item, Index) =>
		{
			var cells = columns.Select(c => c.ValueSelector(item));
			return includeRowNumber
				? new[] { new[] { (Index + 1).ToString() } }.Concat(cells).ToArray()
				: cells.ToArray();
		}).ToList();
	}
}