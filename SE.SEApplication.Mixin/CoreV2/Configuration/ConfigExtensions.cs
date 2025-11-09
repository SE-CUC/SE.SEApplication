using System;

namespace IngameScript
{
    public static class ConfigExtensions
    {
        public static IServiceCollectionV2 AddConfig<T>(this IServiceCollectionV2 services, string sectionName, Func<IConfigProvider, string, T> configFactory) where T : new()
        {
            services.AddSingleton<IConfig<T>>(provider => 
                new ConfigSection<T>(provider.GetService<IConfigProvider>(), sectionName, configFactory));
            return services;
        }
    }
}