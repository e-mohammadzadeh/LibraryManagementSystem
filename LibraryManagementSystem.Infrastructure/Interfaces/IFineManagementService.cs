using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs.Fine;
using LibraryManagementSystem.Infrastructure.Enums.Filters;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IFineManagementService
{
	ServiceResult<FineDto> CreateFineForLoan(Guid loanId);
	ServiceResult<FineDto> PayFine(Guid fineId, ICurrentUserSession session);
	ServiceResult<FineDto> WaiveFine(Guid fineId, ICurrentUserSession session);
	IReadOnlyList<FineDto> GetAll(ICurrentUserSession session, FineFilter filter);
	IReadOnlyList<FineDto> GetFinesByUser(Guid userId, FineFilter filter);
}