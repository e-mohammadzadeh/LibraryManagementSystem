using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Exceptions;
using LibraryManagementSystem.Infrastructure.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Domain.Persistence;

public class LibraryDbContext : DbContext
{
	public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

	public DbSet<Person> People => Set<Person>();
	public DbSet<Author> Authors => Set<Author>();
	public DbSet<Translator> Translators => Set<Translator>();
	public DbSet<User> Users => Set<User>();
	public DbSet<Book> Books => Set<Book>();
	public DbSet<BookAuthor> BookAuthors => Set<BookAuthor>();
	public DbSet<BookTranslator> BookTranslators => Set<BookTranslator>();
	public DbSet<Role> Roles => Set<Role>();
	public DbSet<Loan> Loans => Set<Loan>();
	public DbSet<Fine> Fines => Set<Fine>();
	public DbSet<AuditLog> AuditLogs => Set<AuditLog>();


	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.ApplyConfigurationsFromAssembly(typeof(LibraryDbContext).Assembly);
	}


	public override int SaveChanges(bool acceptAllChangesOnSuccess)
	{
		try
		{
			return base.SaveChanges(acceptAllChangesOnSuccess);
		}
		catch (DbUpdateConcurrencyException ex)
		{
			ChangeTracker.Clear();
			throw new ConcurrencyConflictException("This record was changed by someone else. Reload it and try again.",
				ex);
		}
		catch (DbUpdateException ex) when (ex.InnerException is SqlException sql &&
		                                   DatabaseErrorTranslator.IsTranslatable(sql))
		{
			ChangeTracker.Clear();
			throw DatabaseErrorTranslator.Translate(sql, ex);
		}
	}
}