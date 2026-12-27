using LibraryManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Domain.Persistence.Configurations;

public class BookTranslatorConfiguration : IEntityTypeConfiguration<BookTranslator>
{
	public void Configure(EntityTypeBuilder<BookTranslator> builder)
	{
		builder.ToTable("BookTranslators");

		builder.HasKey(bt => new { bt.BookId, bt.TranslatorId });
		builder.HasIndex(bt => bt.TranslatorId);

		builder.HasOne(bt => bt.Book)
			.WithMany(b => b.BookTranslators)
			.HasForeignKey(bt => bt.BookId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(bt => bt.Translator)
			.WithMany(t => t.BookTranslators)
			.HasForeignKey(bt => bt.TranslatorId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.Property(bt => bt.TranslationLanguage).HasMaxLength(100).IsRequired(false);
	}
}