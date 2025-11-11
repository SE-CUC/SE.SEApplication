using System;
using System.Collections;

namespace IngameScript
{
    public static class TaskSchedulerExtensions
    {
        public static MyAppBuilder UseTaskScheduler(this MyAppBuilder builder)
        {
            
            builder.OnBuild((provider) =>
            {
                builder.Services.AddSingleton<ISchedulerService>(new SchedulerService(provider.GetService<ILogProvider>()));
            });
            builder.OnRun((provider) =>
            {   
                var scheduler = provider.GetService<ISchedulerService>();
                scheduler.Run();
            });
            return builder;
        }

        public static IEnumerator Wait(int ticks)
        {
            for (int i = 0; i < ticks; i++)
            {
                yield return null;
            }
        }
    }
}
