using LibraryManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Domain.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
	public void Configure(EntityTypeBuilder<AuditLog> builder)
	{
		builder.ToTable("AuditLogs");

		builder.HasKey(a => a.Id);
		builder.Property(a => a.Id).ValueGeneratedNever();

		builder.Property(a => a.PerformedByUserId).IsRequired(false);
		builder.Property(a => a.OccurredAt).IsRequired();
		builder.Property(a => a.Action).IsRequired();
		builder.Property(a => a.EntityType).IsRequired().HasMaxLength(100);
		builder.Property(a => a.EntityId).IsRequired();
		builder.Property(a => a.Details).HasMaxLength(2000).IsRequired(false);

		builder.HasIndex(a => a.OccurredAt);
		builder.HasIndex(a => a.PerformedByUserId);
		builder.HasIndex(a => new { a.EntityType, a.EntityId });

		builder.HasOne<User>()
			.WithMany()
			.HasForeignKey(a => a.PerformedByUserId)
			.OnDelete(DeleteBehavior.SetNull);

		builder.HasOne(a => a.PerformedByUser)
			.WithMany()
			.HasForeignKey(a => a.PerformedByUserId)
			.IsRequired(false)
			.OnDelete(DeleteBehavior.Restrict);
	}
}