using LibraryManagementSystem.Infrastructure.Interfaces;

namespace LibraryManagementSystem.Application.Seeders.Models;

public interface IInitialDataSeeder
{
	InitialDataSeedResult Initialize(InitialDataModel data, ICurrentUserSession session);
}