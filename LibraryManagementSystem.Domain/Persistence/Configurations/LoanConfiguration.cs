using LibraryManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Domain.Persistence.Configurations;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
	public void Configure(EntityTypeBuilder<Loan> builder)
	{
		builder.ToTable("Loans", t =>
		{
			t.HasCheckConstraint(
				"CK_Loans_RenewalCount_NonNegative",
				"[RenewalCount] >= 0");

			t.HasCheckConstraint(
				"CK_Loans_DueDate_AfterOrEqual_BorrowDate",
				"[DueDate] >= [BorrowDate]");

			t.HasCheckConstraint(
				"CK_Loans_ReturnDate_AfterOrEqual_BorrowDate",
				"[ReturnDate] IS NULL OR [ReturnDate] >= [BorrowDate]");
		});

		builder.HasKey(l => l.Id);
		builder.Property(l => l.Id).ValueGeneratedNever();

		builder.HasOne(l => l.Book)
			.WithMany()
			.HasForeignKey(l => l.BookId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(l => l.User)
			.WithMany()
			.HasForeignKey(l => l.UserId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.Property(l => l.BorrowDate).IsRequired();
		builder.Property(l => l.DueDate).IsRequired();
		builder.Property(l => l.ReturnDate).IsRequired(false);
		builder.Property(l => l.Status).IsRequired();
		builder.Property(l => l.RenewalCount).IsRequired();

		builder.HasIndex(l => l.UserId);
		builder.HasIndex(l => l.BookId);
		builder.HasIndex(l => l.Status);
		builder.HasIndex(l => l.DueDate);

		builder.Property(l => l.CreatedAt).IsRequired();
		builder.Property(l => l.UpdatedAt).IsRequired(false);
		builder.Property(l => l.UpdatedByUserId).IsRequired(false);
	}
}