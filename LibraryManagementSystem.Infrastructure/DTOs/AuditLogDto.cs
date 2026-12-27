using LibraryManagementSystem.Infrastructure.Enums;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Infrastructure.DTOs;

public class AuditLogDto
{
	[Required]
	public Guid Id { get; init; }

	[Required]
	public DateTime OccurredAt { get; init; }

	public Guid? PerformedByUserId { get; init; }

	[Required, MaxLength(200)]
	public string PerformedByName { get; init; } = null!;

	[Required]
	public AuditAction Action { get; init; }

	[Required, MaxLength(100)]
	public string EntityType { get; init; } = null!;

	[Required]
	public Guid EntityId { get; init; }

	[MaxLength(2000)]
	public string? Details { get; init; }
}