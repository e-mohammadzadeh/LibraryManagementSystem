using LibraryManagementSystem.Application.Seeders.Models;
using LibraryManagementSystem.Infrastructure.Common;

namespace LibraryManagementSystem.Infrastructure.Interfaces;

public interface IInitialDataSeeder
{
	InitialDataSeedResult Initialize(InitialDataModel data, ICurrentUserSession session);
}