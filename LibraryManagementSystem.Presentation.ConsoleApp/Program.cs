using LibraryManagementSystem.Application.Authentication;
using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.Menu;
using LibraryManagementSystem.Application.Repositories.EFCore;
using LibraryManagementSystem.Application.Security;
using LibraryManagementSystem.Application.Seeders;
using LibraryManagementSystem.Application.Seeders.Models;
using LibraryManagementSystem.Application.Services;
using LibraryManagementSystem.Application.Validators;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Persistence;
using LibraryManagementSystem.Infrastructure.Common;
using LibraryManagementSystem.Infrastructure.DTOs;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Menus;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers;
using LibraryManagementSystem.Presentation.ConsoleApp.Printers.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text;


namespace LibraryManagementSystem.Presentation.ConsoleApp;

public static class Program
{
	private static volatile bool _cancelled;

	
	private static void Main()
	{
		Console.OutputEncoding = Encoding.UTF8;
		RegisterGlobalHandlers();

		try
		{
			var configuration = LoadConfiguration();

			AppClock.Zone = TimeZoneInfo.FindSystemTimeZoneById(configuration["App:TimeZone"] ?? "UTC");
			ErrorReporter.ShowDetails = bool.TryParse(configuration["Diagnostics:ShowErrorDetails"], out var showDetails) && showDetails;

			using var provider = BuildServiceProvider(configuration);
			InitializeDatabase(provider, configuration);

			Console.Title = "Library Management System";
			RunApplication(provider);
		}
		catch (Exception ex)
		{
			ErrorReporter.Report(ex, "Startup");
			ConsoleHelper.ShowInfo($"The application could not start: {ex.Message}");
			ConsoleHelper.Pause();
		}
	}


	private static void RegisterGlobalHandlers()
	{
		AppDomain.CurrentDomain.UnhandledException += (_, e) =>
		{
			if (e.ExceptionObject is Exception ex) ErrorReporter.Report(ex, "Unhandled");
		};

		TaskScheduler.UnobservedTaskException += (_, e) =>
		{
			ErrorReporter.Report(e.Exception, "UnobservedTask");
			e.SetObserved();
		};

		Console.CancelKeyPress += (_, e) =>
		{
			e.Cancel = true;
			_cancelled = true;
		};
	}


	private static IConfiguration LoadConfiguration()
	{
		var configurationPath = Path.Combine(AppContext.BaseDirectory, "Configuration");

		return new ConfigurationBuilder()
			.SetBasePath(configurationPath)
			.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
			.AddEnvironmentVariables()
			.Build();
	}


	private static ServiceProvider BuildServiceProvider(IConfiguration configuration)
	{
		var services = new ServiceCollection();

		var connectionString = configuration.GetConnectionString("LibraryDb") ??
		                       throw new InvalidOperationException("Connection string 'LibraryDb' was not found.");

		// ── Menus ─────────────────────────────────────────────
		services.AddScoped<MainMenu>();
		services.AddScoped<LoginMenu>();
		services.AddScoped<RegisterMenu>();
		services.AddScoped<AuthorMenu>();
		services.AddScoped<TranslatorMenu>();
		services.AddScoped<BookMenu>();
		services.AddScoped<UserMenu>();
		services.AddScoped<LoanMenu>();
		services.AddScoped<FineMenu>();
		services.AddScoped<SettingMenu>();


		// ── Database ─────────────────────────────────
		services.AddDbContext<LibraryDbContext>(o => o.UseSqlServer(connectionString));

		// ── Singletons (no scoped dependencies) ───────────────────────────────
		services.AddSingleton(MenuLoader.Load());
		services.AddSingleton<IPasswordHasher, PasswordHasher>();

		// ── Repositories ──────────────────────────────────────────────────────
		services.AddScoped<IPersonRepository, PersonRepository>();
		services.AddScoped<IRoleRepository, RoleRepository>();
		services.AddScoped<IAuthorRepository, AuthorRepository>();
		services.AddScoped<ITranslatorRepository, TranslatorRepository>();
		services.AddScoped<IBookRepository, BookRepository>();
		services.AddScoped<IBookAuthorRepository, BookAuthorRepository>();
		services.AddScoped<IBookTranslatorRepository, BookTranslatorRepository>();
		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<ILoanRepository, LoanRepository>();
		services.AddScoped<IFineRepository, FineRepository>();
		services.AddScoped<IAuditLogRepository, AuditLogRepository>();

		// ── Infrastructure services ─────────────────────────────────────────────
		services.AddScoped<ICurrentUserSession, CurrentUserSession>();
		services.AddScoped<IAuthorizationService, AuthorizationService>();

		// ── Application services — pair every concrete with its interface ──────
		services.AddScoped<BookManagementService>();
		services.AddScoped<IBookManagementService>(sp => sp.GetRequiredService<BookManagementService>());

		services.AddScoped<AuthorManagementService>();
		services.AddScoped<IAuthorManagementService>(sp => sp.GetRequiredService<AuthorManagementService>());

		services.AddScoped<TranslatorManagementService>();
		services.AddScoped<ITranslatorManagementService>(sp => sp.GetRequiredService<TranslatorManagementService>());

		services.AddScoped<LoanManagementService>();
		services.AddScoped<ILoanManagementService>(sp => sp.GetRequiredService<LoanManagementService>());

		services.AddScoped<AuthenticationService>();
		services.AddScoped<IAuthenticationService>(sp => sp.GetRequiredService<AuthenticationService>());

		services.AddScoped<LibraryStatisticsService>();
		services.AddScoped<ILibraryStatisticsService>(sp => sp.GetRequiredService<LibraryStatisticsService>());

		services.AddScoped<RoleManagementService>();
		services.AddScoped<IRoleManagementService>(sp => sp.GetRequiredService<RoleManagementService>());

		services.AddScoped<PersonUniquenessChecker>();

		services.AddScoped<PersonManagementService>();
		services.AddScoped<IPersonManagementService>(sp => sp.GetRequiredService<PersonManagementService>());

		services.AddScoped<AuditLogManagementService>();
		services.AddScoped<IAuditLogManagementService>(sp => sp.GetRequiredService<AuditLogManagementService>());

		services.AddScoped<UserAutoRemovalService>();
		services.AddScoped<IUserAutoRemovalService>(sp => sp.GetRequiredService<UserAutoRemovalService>());

		services.AddScoped<FineManagementService>();
		services.AddScoped<IFineManagementService>(sp => sp.GetRequiredService<FineManagementService>());

		services.AddScoped<UserManagementService>();
		services.AddScoped<IUserManagementService>(sp => sp.GetRequiredService<UserManagementService>());

		services.AddScoped<MenuService>();
		services.AddScoped<IMenuService>(sp => sp.GetRequiredService<MenuService>());

		services.AddScoped<IUnitOfWork, EfUnitOfWork>();

		// ── Printers ─────────────────────────────────────────────
		services.AddSingleton<UserPrinter>();
		services.AddSingleton<IEntityPrinter<UserDto, UserViewMode>>(sp => sp.GetRequiredService<UserPrinter>());

		services.AddSingleton<BookPrinter>();
		services.AddSingleton<IEntityPrinter<BookDto, BookViewMode>>(sp => sp.GetRequiredService<BookPrinter>());

		services.AddSingleton<ContributorPrinter>();
		services.AddSingleton<IEntityPrinter<ContributorDto, ContributorViewMode>>(sp => sp.GetRequiredService<ContributorPrinter>());

		services.AddSingleton<LoanPrinter>();
		services.AddSingleton<IEntityPrinter<LoanDto, DefaultViewMode>>(sp => sp.GetRequiredService<LoanPrinter>());

		services.AddSingleton<FinePrinter>();
		services.AddSingleton<IEntityPrinter<FineDto, DefaultViewMode>>(sp => sp.GetRequiredService<FinePrinter>());

		services.AddSingleton<AuditLogPrinter>();
		services.AddSingleton<IEntityPrinter<AuditLogDto, DefaultViewMode>>(sp => sp.GetRequiredService<AuditLogPrinter>());

		services.AddScoped<IInitialDataSeeder, InitialDataSeeder>();

		return services.BuildServiceProvider(new ServiceProviderOptions
		{
			ValidateScopes = true,
			ValidateOnBuild = true
		});
	}


	private static void InitializeDatabase(ServiceProvider provider, IConfiguration configuration)
	{
		using (var scope = provider.CreateScope())
		{
			scope.ServiceProvider.GetRequiredService<LibraryDbContext>().Database.Migrate();
		}

		Console.WriteLine("Database ready!");
		var password = configuration["Admin:InitialPassword"] ??
		               throw new InvalidOperationException("Setting 'Admin:InitialPassword' was not found.");

		using var bootstrapScope = provider.CreateScope();
		var userService = bootstrapScope.ServiceProvider.GetRequiredService<UserManagementService>();
		AdminSeeder.EnsureAdmin(userService, password);
	}


	private static void RunApplication(ServiceProvider provider)
	{
		while (!_cancelled)
		{
			using var scope = provider.CreateScope();
			if (!RunSession(scope.ServiceProvider)) return;
		}
	}


	private static bool RunSession(IServiceProvider sp)
	{
		var loginMenu = sp.GetRequiredService<LoginMenu>();
		var mainMenu = sp.GetRequiredService<MainMenu>();

		Console.Clear();
		if (loginMenu.Run() is null) return false;
		ConsoleHelper.Pause();

		var result = mainMenu.Run();

		if (result == MainMenuResult.Exit) return false;
		ConsoleHelper.Pause();
		return true;
	}
}