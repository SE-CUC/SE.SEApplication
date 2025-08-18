using System;
using System.Collections.Generic;

namespace IngameScript
{
    public class ServiceProvider : IServiceProvider
    {
        private readonly Dictionary<Type, Func<IServiceProvider, object>> _factories;
        private readonly Dictionary<Type, object> _singletons = new Dictionary<Type, object>();
        private readonly HashSet<Type> _singletonTypes;

        internal ServiceProvider(Dictionary<Type, Func<IServiceProvider, object>> factories, HashSet<Type> singletonTypes)
        {
            _factories = factories;
            _singletonTypes = singletonTypes;
        }

        public T GetService<T>() where T : class
        {
            var type = typeof(T);

            object singletonInstance;
            if (_singletons.TryGetValue(type, out singletonInstance))
            {
                return (T)singletonInstance;
            }

            Func<IServiceProvider, object> factory;
            if (!_factories.TryGetValue(type, out factory))
            {
                throw new InvalidOperationException("No registration for type " + type.FullName);
            }

            var instance = factory(this);

            if (_singletonTypes.Contains(type))
            {
                _singletons[type] = instance;
            }

            return (T)instance;
        }
    }
}