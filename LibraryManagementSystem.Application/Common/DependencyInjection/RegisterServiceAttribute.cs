using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Application.Common.DependencyInjection;

public sealed class RegisterServiceAttribute : Attribute
{
	public Type? ServiceType { get; }
	public ServiceLifetime Lifetime { get; }


	public RegisterServiceAttribute(ServiceLifetime lifetime) => Lifetime = lifetime;


	public RegisterServiceAttribute(Type serviceType, ServiceLifetime lifetime)
	{
		ServiceType = serviceType;
		Lifetime = lifetime;
	}
}