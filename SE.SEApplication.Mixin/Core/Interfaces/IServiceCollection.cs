using System;

namespace IngameScript
{
    public interface IServiceCollection
    {
        void AddSingleton<TService>(TService instance) 
            where TService : class;
        void AddSingleton<TService, TImplementation>(Func<IServiceProvider, TImplementation> factory) 
            where TService : class 
            where TImplementation : class, TService;

        void AddSingleton<TService>(Func<IServiceProvider, TService> factory)
            where TService : class;

        void AddTransient<TService, TImplementation>(Func<IServiceProvider, TImplementation> factory) 
            where TService : class 
            where TImplementation : class, TService;

        void AddTransient<TService>(Func<IServiceProvider, TService> factory) 
            where TService : class;
    }
}