using LibraryManagementSystem.Application.Common.DependencyInjection;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs.Library;
using LibraryManagementSystem.Infrastructure.Enums.Filters;
using LibraryManagementSystem.Infrastructure.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Services;

[RegisterService(typeof(ILibraryStatisticsService), ServiceLifetime.Scoped)]
public class LibraryStatisticsService : ILibraryStatisticsService
{
	private readonly IBookRepository _bookRepository;
	private readonly IAuthorRepository _authorRepository;
	private readonly ITranslatorRepository _translatorRepository;
	private readonly IUserRepository _userRepository;
	private readonly ILoanRepository _loanRepository;


	public LibraryStatisticsService(IBookRepository bookRepository, IAuthorRepository authorRepository,
		ITranslatorRepository translatorRepository, IUserRepository userRepository, ILoanRepository loanRepository)
	{
		_bookRepository = bookRepository;
		_authorRepository = authorRepository;
		_translatorRepository = translatorRepository;
		_userRepository = userRepository;
		_loanRepository = loanRepository;
	}


	public ServiceResult<LibraryStatisticsDto> GetLibraryStatistics(ICurrentUserSession session)
	{
		if (session is { IsAdmin: false, IsLibrarian: false })
			return ServiceResult<LibraryStatisticsDto>.Fail(Messages.LibraryStatisticsAccessDenied);

		var stats = new LibraryStatisticsDto
		{
			TotalBooks = _bookRepository.GetAll(EntityFilter.Active).Count,
			TotalAuthors = _authorRepository.GetAll(EntityFilter.Active).Count,
			TotalTranslators = _translatorRepository.GetAll(EntityFilter.Active).Count,
			TotalUsers = _userRepository.GetAll(EntityFilter.Active).Count,
			TotalActiveLoans = _loanRepository.GetAll(LoanFilter.Active).Count,
		};
		return ServiceResult<LibraryStatisticsDto>.Ok(stats, "Computed successfully");
	}
}