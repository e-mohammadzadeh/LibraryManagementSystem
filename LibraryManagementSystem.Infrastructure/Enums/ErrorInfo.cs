namespace LibraryManagementSystem.Infrastructure.Enums;

public sealed record ErrorInfo(ErrorKind Kind, string Code, string UserMessage, bool IsExpected, bool CanRetry);