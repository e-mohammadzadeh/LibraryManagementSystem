using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.DTOs.Contributor;

namespace LibraryManagementSystem.Application.Common;

public static class ContributorUpdateAuditDetailsBuilder
{
	public static string? Build(Contributor entity, ContributorDto dto) =>
		PersonUpdateAuditDetailsBuilder.Collect(new AuditChangeList(), entity.Person, dto)
			.Field("death date", entity.DeathDate, dto.DeathDate)
			.Text("biography", entity.Biography, dto.Biography, showValues: false)
			.Build();
}