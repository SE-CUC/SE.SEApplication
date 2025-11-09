using System;

namespace IngameScript
{
    /// <summary>
    /// Specifies the contract for a collection of service descriptors.
    /// </summary>
    public interface IServiceCollectionV2
    {
        /// <summary>
        /// Adds a singleton service of the type specified in <typeparamref name="TService"/>
        /// to the service collection.
        /// </summary>
        void AddSingleton<TService>(TService implementationInstance);
        
        /// <summary>
        /// Adds a singleton service of the type specified in <typeparamref name="TService"/> with a factory
        /// specified in <paramref name="factory"/> to the service collection.
        /// </summary>
        void AddSingleton<TService>(Func<IServiceProviderV2, TService> factory);

        /// <summary>
        /// Creates a <see cref="ServiceProviderV2"/> containing the services.
        /// </summary>
        IServiceProviderV2 BuildServiceProvider();
    }
}
