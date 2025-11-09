using System;
using System.Collections.Generic;

namespace IngameScript
{
    public class ServiceProviderV2 : IServiceProviderV2
    {
        private readonly Dictionary<Type, Func<IServiceProviderV2, object>> _serviceFactories;
        private readonly Dictionary<Type, object> _cachedInstances = new Dictionary<Type, object>();
        private readonly object _lock = new object();

        public ServiceProviderV2(Dictionary<Type, Func<IServiceProviderV2, object>> serviceFactories)
        {
            _serviceFactories = serviceFactories;
        }

        public object GetService(Type serviceType)
        {
            lock (_lock)
            {
                if (_cachedInstances.ContainsKey(serviceType))
                {
                    return _cachedInstances[serviceType];
                }

                if (_serviceFactories.ContainsKey(serviceType))
                {
                    var factory = _serviceFactories[serviceType];
                    var instance = factory(this);
                    _cachedInstances[serviceType] = instance;
                    return instance;
                }

                return null;
            }
        }

        public T GetService<T>()
        {
            return (T)GetService(typeof(T));
        }
    }
}
