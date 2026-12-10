using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs.Library;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface ILibraryStatisticsService
{
	ServiceResult<LibraryStatisticsDto> GetLibraryStatistics(ICurrentUserSession session);
}