using System.Dynamic;

namespace NovaCoreFramework.DependencyInjection;

public class ServiceContainer
{
    private readonly List<ServiceDescriptor> _descriptors = new();

    public void BuildSingletons()
    {
        foreach (var descriptor in _descriptors)
        {
            if(descriptor.Lifetime == ServiceLifetime.Singleton)
            {
                descriptor.SingletonInstance = CreateInstance(descriptor.ImplementationType);
            }
        }
    }

    public void AddSingleton<TService, TImplementation>()
        where TImplementation : TService
    {
        _descriptors.Add(new ServiceDescriptor(
            typeof(TService),
            typeof(TImplementation),
            ServiceLifetime.Singleton));
    }

    public void AddTransient<TService, TImplemetation>()
        where TImplemetation : TService
    {
        _descriptors.Add(new ServiceDescriptor(
            typeof(TService),
            typeof(TImplemetation),
            ServiceLifetime.Transient));
    }

    public void AddScoped<TService, TImplementation>()
        where TImplementation: TService
    {
        _descriptors.Add(new ServiceDescriptor(
            typeof(TService),
            typeof(TImplementation),
            ServiceLifetime.Scoped));
    }

    public TService GetService<TService>()
    {
        var descriptor = _descriptors.FirstOrDefault(d => d.ServiceType == typeof(TService));

        if (descriptor == null)
            return default!;

        return (TService?)Resolve(descriptor)!;
    }

    public ScopedContainer CreateScope()
    {
        return new ScopedContainer(_descriptors);
    }

    private object? Resolve(ServiceDescriptor descriptor)
    {
        switch(descriptor.Lifetime)
        {
            case ServiceLifetime.Singleton:
                if(descriptor.SingletonInstance == null)
                {
                    descriptor.SingletonInstance = CreateInstance(descriptor.ImplementationType);
                }
                return descriptor.SingletonInstance;

            case ServiceLifetime.Transient:
                return CreateInstance(descriptor.ImplementationType);

            default: return null;
        }
    }


    private object CreateInstance(Type type)
    {
        var constructor = type.GetConstructors().FirstOrDefault();

        if (constructor == null)
            return Activator.CreateInstance(type)!;

        var parameters = constructor.GetParameters().Select(p =>
        {
            var paramDescriptor = _descriptors.FirstOrDefault(d => d.ServiceType == p.ParameterType);

            if (paramDescriptor == null)
                throw new Exception($"Cannot resolve service: {p.ParameterType.Name}");

            return Resolve(paramDescriptor);
        }).ToArray();

        return constructor.Invoke(parameters);
    }
}