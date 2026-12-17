using LibraryManagementSystem.Infrastructure.Common;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IInitialDataSeeder
{
	ServiceResult<string> Initialize(ICurrentUserSession session);
}