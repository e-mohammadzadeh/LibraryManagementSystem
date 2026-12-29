using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Persistence;
using LibraryManagementSystem.Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Repositories.EFCore;

[RegisterService(typeof(IAuditLogRepository), ServiceLifetime.Scoped)]
public class AuditLogRepository : IAuditLogRepository
{
	protected readonly LibraryDbContext Context;


	public AuditLogRepository(LibraryDbContext context) => Context = context;


	public void Add(AuditLog auditLog)
	{
		ArgumentNullException.ThrowIfNull(auditLog);

		auditLog.Id = Guid.CreateVersion7();
		auditLog.OccurredAt = AppClock.Now;

		Context.AuditLogs.Add(auditLog);
		Context.SaveChanges();
		Context.Entry(auditLog).State = EntityState.Detached;
	}


	public IReadOnlyList<AuditLog> GetAll() => [.. GetAuditLogsQuery().OrderBy(a => a.OccurredAt)];


	public IReadOnlyList<AuditLog> GetByPerformedByUserId(Guid userId) =>
		[.. GetAuditLogsQuery().Where(a => a.PerformedByUserId == userId).OrderBy(a => a.OccurredAt)];


	public IReadOnlyList<AuditLog> GetByEntity(string entityType, Guid entityId) =>
	[
		.. GetAuditLogsQuery().Where(a => a.EntityType == entityType && a.EntityId == entityId)
			.OrderByDescending(a => a.OccurredAt)
	];


	private IQueryable<AuditLog> GetAuditLogsQuery() =>
		Context.AuditLogs
			.AsNoTracking()
			.Include(a => a.PerformedByUser)
			.ThenInclude(u => u!.Person);
}