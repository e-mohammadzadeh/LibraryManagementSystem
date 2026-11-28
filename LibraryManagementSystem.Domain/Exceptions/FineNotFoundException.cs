namespace LibraryManagementSystem.Domain.Exceptions;

public class FineNotFoundException : NotFoundException
{
	public FineNotFoundException(Guid fineId) : base("Fine", fineId) { }
}