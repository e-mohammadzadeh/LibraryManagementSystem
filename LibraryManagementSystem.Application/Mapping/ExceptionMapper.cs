using LibraryManagementSystem.Domain.Exceptions;
using LibraryManagementSystem.Domain.Persistence;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Exceptions;
using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem.Application.Mapping;

public static class ExceptionMapper
{
	public static ErrorInfo Map(Exception ex)
	{
		switch (ex)
		{
			case AppException app:
				return new ErrorInfo(app.Kind, app.Code, app.Message, true, app.Kind == ErrorKind.Unavailable);

			case OperationCanceledException:
				return new ErrorInfo(ErrorKind.Unavailable, "CANCELLED", "The operation was cancelled.", true, true);
		}

		// reads and anything not translated at save time: look for a SQL error inside the chain
		for (var inner = ex; inner is not null; inner = inner.InnerException)
		{
			if (inner is SqlException sql && DatabaseErrorTranslator.IsTranslatable(sql))
				return Map(DatabaseErrorTranslator.Translate(sql, ex));
		}

		return new ErrorInfo(ErrorKind.Unexpected, "UNEXPECTED",
			"Something went wrong and the operation could not be completed.", false, false);
	}
}