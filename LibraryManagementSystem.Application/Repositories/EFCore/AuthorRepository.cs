using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Repositories.EFCore;

[RegisterService(typeof(IAuthorRepository), ServiceLifetime.Scoped)]
public class AuthorRepository : ContributorRepository<Author>, IAuthorRepository
{
	public AuthorRepository(LibraryDbContext context) : base(context) { }
}