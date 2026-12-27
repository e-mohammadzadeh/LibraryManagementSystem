using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Application.Mapping;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Enums;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Services;

[RegisterService(typeof(IAuditLogManagementService), ServiceLifetime.Scoped)]
public class AuditLogManagementService : IAuditLogManagementService
{
	private readonly IUserRepository _userRepository;
	private readonly IAuditLogRepository _auditLogRepository;
	private readonly ICurrentUserSession _currentUserSession;
	private readonly IAuthorizationService _authorization;


	public AuditLogManagementService(IUserRepository userRepository, IAuditLogRepository auditLogRepository,
		ICurrentUserSession currentUserSession, IAuthorizationService authorization)
	{
		_userRepository = userRepository;
		_auditLogRepository = auditLogRepository;
		_currentUserSession = currentUserSession;
		_authorization = authorization;
	}


	public void Record(AuditAction action, string entityType, Guid entityId, string? details = null)
	{
		if (!_currentUserSession.IsAuthenticated)
			throw new InvalidOperationException("An authenticated user is required to record this action.");
		details = details is { Length: > AuditChangeList.MaxLength }
			? details[..(AuditChangeList.MaxLength - 3)] + "..."
			: details;
		CreateAuditLog(_currentUserSession.CurrentUser.Id, action, entityType, entityId, details);
	}


	public void RecordSystemEvent(AuditAction action, string entityType, Guid entityId, string? details = null) =>
		CreateAuditLog(null, action, entityType, entityId, details);



	public IReadOnlyList<AuditLogDto> GetAll() =>
		!_authorization.HasPermission(Permission.ViewAuditLog) ? [] : MapToDto(_auditLogRepository.GetAll());



	public IReadOnlyList<AuditLogDto> GetByPerformedByUserId(Guid userId) =>
		MapToDto(_auditLogRepository.GetByPerformedByUserId(userId));



	public IReadOnlyList<AuditLogDto> GetByEntity(string entityType, Guid entityId) =>
		MapToDto(_auditLogRepository.GetByEntity(entityType, entityId));



	private void CreateAuditLog(Guid? performedByUserId, AuditAction action, string entityType, Guid entityId,
		string? details)
	{
		var auditLog = new AuditLog
		{
			PerformedByUserId = performedByUserId == Guid.Empty ? null : performedByUserId,
			Action = action,
			EntityType = entityType,
			EntityId = entityId,
			Details = details
		};

		_auditLogRepository.Add(auditLog);
	}


	private IReadOnlyList<AuditLogDto> MapToDto(IReadOnlyList<AuditLog> auditLogs) =>
	[
		.. auditLogs.OrderByDescending(a => a.OccurredAt).Select(auditLog =>
		{
			var user = auditLog.PerformedByUserId.HasValue
				? _userRepository.GetById(auditLog.PerformedByUserId.Value, EntityFilter.All)
				: null;

			var performedByName = user is not null
				? $"{user.Person.FirstName} {user.Person.LastName}"
				: "System";

			return auditLog.ToDto(performedByName);
		})
	];
}