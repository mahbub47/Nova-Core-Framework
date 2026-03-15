using System.Dynamic;

namespace NovaCoreFramework.DependencyInjection;

public class ScopedContainer
{
    private readonly List<ServiceDescriptor> _descriptors;
    private readonly Dictionary<Type, object> _scopedInstances = new();

    public ScopedContainer(List<ServiceDescriptor> descriptors)
    {
        _descriptors = descriptors;
    }

    public TService GetService<TService>()
    {
        var descriptor = _descriptors.FirstOrDefault(d => d.ServiceType == typeof(TService));

        if (descriptor == null)
            return default!;

        return (TService?)Resolve(descriptor)!;
    }

    private object? Resolve(ServiceDescriptor descriptor)
    {
        switch(descriptor.Lifetime)
        {
            case ServiceLifetime.Singleton:
                if (descriptor.SingletonInstance == null)
                {
                    descriptor.SingletonInstance = CreateInstance(descriptor.ImplementationType);
                }
                return descriptor.SingletonInstance;
            case ServiceLifetime.Scoped:
                if (!_scopedInstances.ContainsKey(descriptor.ServiceType))
                {
                    _scopedInstances[descriptor.ServiceType] = CreateInstance(descriptor.ImplementationType);
                }
                return _scopedInstances[descriptor.ServiceType];
            case ServiceLifetime.Transient:
                return CreateInstance(descriptor.ImplementationType);
            default:
                return null;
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