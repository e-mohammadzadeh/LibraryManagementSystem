using System.Reflection;
using LibraryManagementSystem.Application.Common.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Presentation.ConsoleApp.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddAttributedServices(this IServiceCollection services,
		params Assembly[] assemblies)
	{
		var registeredConcreteTypes = new HashSet<Type>();
		var registeredMappings = new HashSet<(Type Service, Type Implementation)>();

		var types = assemblies
			.Distinct()
			.SelectMany(assembly => assembly.GetTypes())
			.Where(type => type is { IsClass: true, IsAbstract: false, ContainsGenericParameters: false });

		foreach (var implementationType in types)
		{
			var attributes = implementationType.GetCustomAttributes<RegisterServiceAttribute>();

			foreach (var attribute in attributes)
			{
				if (registeredConcreteTypes.Add(implementationType))
					services.Add(ServiceDescriptor.Describe(implementationType, implementationType,
						attribute.Lifetime));

				if (attribute.ServiceType is not null)
				{
					if (!attribute.ServiceType.IsAssignableFrom(implementationType))
						throw new InvalidOperationException(
							$"{implementationType.Name} does not implement {attribute.ServiceType.Name}.");

					var mapping = (attribute.ServiceType, implementationType);

					if (registeredMappings.Add(mapping))
						services.Add(ServiceDescriptor.Describe(attribute.ServiceType,
							provider => provider.GetRequiredService(implementationType), attribute.Lifetime));
				}
			}
		}

		return services;
	}
}