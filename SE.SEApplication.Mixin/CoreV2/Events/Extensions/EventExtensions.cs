using System;

namespace IngameScript
{
    public static class EventExtensions
    {
        public static IServiceCollectionV2 AddEvents(this IServiceCollectionV2 services)
        {
            services.AddSingleton<IEventProvider>(new EventProvider());
            return services;
        }
    }
}