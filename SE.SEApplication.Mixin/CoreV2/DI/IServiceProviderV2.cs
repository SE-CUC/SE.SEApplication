using System;

namespace IngameScript
{
    public partial interface IMyAppProvider
    {
        IServiceProviderV2 Service { get; }
    }

    public interface IServiceProviderV2
    {
        object GetService(Type serviceType);
        T GetService<T>();
    }
}