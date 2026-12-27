using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Domain.Persistence.Configurations;

public class FineConfiguration : IEntityTypeConfiguration<Fine>
{
	public void Configure(EntityTypeBuilder<Fine> builder)
	{
		builder.ToTable("Fines", t =>
		{
			t.HasCheckConstraint("CK_Fines_OverdueDays_NonNegative", "[OverdueDays] >= 0");
			t.HasCheckConstraint("CK_Fines_Money_NonNegative", "[Money] >= 0");
		});

		builder.HasKey(f => f.Id);
		builder.Property(f => f.Id).ValueGeneratedNever();

		builder.HasOne(f => f.Loan)
			.WithMany()
			.HasForeignKey(f => f.LoanId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasIndex(f => f.LoanId).IsUnique();
		builder.Property(f => f.OverdueDays).IsRequired();
		builder.Property(f => f.Money).HasConversion(money => money.Amount, amount => Money.Create(amount))
			.HasPrecision(18, 2).IsRequired();
		builder.Property(f => f.ReasonCode).HasConversion<string>().HasMaxLength(30).IsRequired();
		builder.Property(f => f.Status).IsRequired();
		builder.Property(f => f.PaidAt).IsRequired(false);
		builder.Property(f => f.CreatedAt).IsRequired();
		builder.Property(f => f.UpdatedAt).IsRequired(false);
		builder.Property(f => f.UpdatedByUserId).IsRequired(false);
	}
}