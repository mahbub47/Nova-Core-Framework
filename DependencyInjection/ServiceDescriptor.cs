namespace NovaCoreFramework.DependencyInjection;

public class ServiceDescriptor
{
    public Type ServiceType { get; }

    public Type ImplementationType { get; }
    public ServiceLifetime Lifetime { get; }

    public object? SingletonInstance { get; set; }

    public ServiceDescriptor(Type serviceType, Type implementationType, ServiceLifetime lifetime)
    {
        ServiceType = serviceType;
        ImplementationType = implementationType;
        Lifetime = lifetime;
    }
}