using System;
using System.Collections.Generic;

namespace IngameScript
{
    public class ServiceCollection : IServiceCollection
    {
        internal readonly Dictionary<Type, Func<IServiceProvider, object>> Factories = new Dictionary<Type, Func<IServiceProvider, object>>();
        internal readonly HashSet<Type> SingletonTypes = new HashSet<Type>();

        private void Register(Type serviceType, Func<IServiceProvider, object> factory, bool isSingleton)
        {
            Factories[serviceType] = factory;
            if (isSingleton)
            {
                SingletonTypes.Add(serviceType);
            }
            else
            {
                SingletonTypes.Remove(serviceType);
            }
        }

        public void AddSingleton<TService>(TService instance) where TService : class
            => Register(typeof(TService), sp => instance, true);

        public void AddSingleton<TService>(Func<IServiceProvider, TService> factory) where TService : class
            => Register(typeof(TService), sp => factory(sp), true);

        public void AddSingleton<TService, TImplementation>(Func<IServiceProvider, TImplementation> factory) where TService : class where TImplementation : class, TService
        {
            Register(typeof(TService), sp => factory(sp), true);
        }

        public void AddTransient<TService>(Func<IServiceProvider, TService> factory) where TService : class
            => Register(typeof(TService), sp => factory(sp), false);

        public void AddTransient<TService, TImplementation>(Func<IServiceProvider, TImplementation> factory) where TService : class where TImplementation : class, TService
        {
            Register(typeof(TService), sp => factory(sp), false);
        }

        public IServiceProvider BuildServiceProvider()
        {
            return new ServiceProvider(Factories, SingletonTypes);
        }
    }
}