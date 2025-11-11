using System;
using System.Collections.Generic;

namespace IngameScript
{
    public class ServiceCollectionV2 : IServiceCollectionV2
    {
        private readonly Dictionary<Type, Func<IServiceProviderV2, object>> _serviceFactories = new Dictionary<Type, Func<IServiceProviderV2, object>>();

        public void AddSingleton<TService>(TService implementationInstance)
        {
            _serviceFactories[typeof(TService)] = provider => implementationInstance;
        }

        public void AddSingleton<TService>(Func<IServiceProviderV2, TService> factory)
        {
            _serviceFactories[typeof(TService)] = provider => factory(provider);
        }

        public void AddSingleton<T, K>(K implementationInstance)
        {
            _serviceFactories[typeof(T)] = provider => implementationInstance;
        }

        public IServiceProviderV2 BuildServiceProvider()
        {
            return new ServiceProviderV2(_serviceFactories);
        }
    }
}
