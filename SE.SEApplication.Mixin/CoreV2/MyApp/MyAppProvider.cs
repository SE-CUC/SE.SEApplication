using System;

namespace IngameScript
{
    public class MyAppProvider : IMyAppProvider
    {
        private readonly IServiceProviderV2 _serviceProvider;

        public IEventProvider Event => _serviceProvider.GetService<IEventProvider>();
        public IConfigProvider Config => _serviceProvider.GetService<IConfigProvider>();
        public ICommandProvider Command => _serviceProvider.GetService<ICommandProvider>();
        public ISchedulerProviderV2 Scheduler => _serviceProvider.GetService<ISchedulerProviderV2>();
        public ILogProvider Log => _serviceProvider.GetService<ILogProvider>();
        //public IIGCProvider IGC => _serviceProvider.GetService<IIGCProvider>();
        public IServiceProviderV2 Service => _serviceProvider;

        public MyAppProvider(IServiceProviderV2 serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
    }
}