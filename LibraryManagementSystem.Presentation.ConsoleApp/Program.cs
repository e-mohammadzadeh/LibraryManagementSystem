using LibraryManagementSystem.Application.Authentication;
using LibraryManagementSystem.Application.Authorization;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.Menu;
using LibraryManagementSystem.Application.Repositories.EFCore;
using LibraryManagementSystem.Application.Security;
using LibraryManagementSystem.Application.Seeders;
using LibraryManagementSystem.Application.Services;
using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Domain.Persistence;
using LibraryManagementSystem.Infrastructure.Interfaces;
using LibraryManagementSystem.Presentation.ConsoleApp.Helpers;
using LibraryManagementSystem.Presentation.ConsoleApp.Menus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text;
using LibraryManagementSystem.Application.Validators;


namespace LibraryManagementSystem.Presentation.ConsoleApp;

public static class Program
{
	private static void Main()
	{
		Console.OutputEncoding = Encoding.UTF8;
		RegisterGlobalHandlers();

		try
		{
			var configuration = LoadConfiguration();
			ErrorReporter.ShowDetails =
				bool.TryParse(configuration["Diagnostics:ShowErrorDetails"], out var showDetails) && showDetails;
			using var provider = BuildServiceProvider(configuration);
			InitializeDatabase(provider, configuration);

			Console.Title = "Library Management System";
			using (var scope = provider.CreateScope())
			{
				var context = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
				context.Database.Migrate();
			}

			Console.WriteLine("Database ready!");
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
			Environment.Exit(0);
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

		// ── Application services (interface + concrete share one instance) ──────
		services.AddScoped<PersonUniquenessChecker>();

		services.AddScoped<AuditLogManagementService>();
		services.AddScoped<IAuditLogManagementService>(sp => sp.GetRequiredService<AuditLogManagementService>());

		services.AddScoped<UserAutoRemovalService>();
		services.AddScoped<IUserAutoRemovalService>(sp => sp.GetRequiredService<UserAutoRemovalService>());

		services.AddScoped<BookManagementService>();
		services.AddScoped<IBookManagementService>(sp => sp.GetRequiredService<BookManagementService>());

		services.AddScoped<FineManagementService>();
		services.AddScoped<IFineManagementService>(sp => sp.GetRequiredService<FineManagementService>());

		services.AddScoped<UserManagementService>();
		services.AddScoped<IUserManagementService>(sp => sp.GetRequiredService<UserManagementService>());

		services.AddScoped<MenuService>();
		services.AddScoped<IMenuService>(sp => sp.GetRequiredService<MenuService>());

		services.AddScoped<PersonManagementService>();
		services.AddScoped<AuthorManagementService>();
		services.AddScoped<TranslatorManagementService>();
		services.AddScoped<LoanManagementService>();
		services.AddScoped<AuthenticationService>();
		services.AddScoped<LibraryStatisticsService>();
		services.AddScoped<RoleManagementService>();

		services.AddScoped<IUnitOfWork, EfUnitOfWork>();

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
		while (true)
		{
			using var scope = provider.CreateScope();
			if (!RunSession(scope.ServiceProvider)) return;
		}
	}


	private static bool RunSession(IServiceProvider sp)
	{
		var currentUserSession = sp.GetRequiredService<ICurrentUserSession>();
		var authorization = sp.GetRequiredService<IAuthorizationService>();
		var authService = sp.GetRequiredService<AuthenticationService>();
		var authorService = sp.GetRequiredService<AuthorManagementService>();
		var translatorService = sp.GetRequiredService<TranslatorManagementService>();
		var userService = sp.GetRequiredService<UserManagementService>();
		var bookService = sp.GetRequiredService<BookManagementService>();
		var loanService = sp.GetRequiredService<LoanManagementService>();
		var fineService = sp.GetRequiredService<IFineManagementService>();
		var statisticsService = sp.GetRequiredService<LibraryStatisticsService>();
		var auditLogService = sp.GetRequiredService<IAuditLogManagementService>();
		var roleService = sp.GetRequiredService<RoleManagementService>();
		var menuService = sp.GetRequiredService<IMenuService>();

		Console.Clear();
		if (!SafeRun.TryGet(() => LoginMenu.ShowLoginMenu(authService), "Login", out var loggedInUser)) return true;

		ConsoleHelper.Pause();
		if (loggedInUser is null) return false;

		while (true)
		{
			if (SafeRun.TryGet(() => MainMenu.MainMenuController(authorService, translatorService, userService,
				    bookService, loanService, fineService, authService, currentUserSession, authorization,
				    statisticsService, auditLogService, roleService, menuService), "Main menu", out var result))
			{
				if (result == MainMenuResult.Exit) return false;

				ConsoleHelper.Pause();
				return true;
			}

			if (ConsoleHelper.ReadYesNo("Return to the main menu?") != true) return true;
		}
	}
}