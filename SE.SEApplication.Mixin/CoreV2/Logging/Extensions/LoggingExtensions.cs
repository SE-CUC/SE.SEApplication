using Sandbox.ModAPI.Ingame;
using System;

namespace IngameScript
{
    public static class LoggingExtensions
    {
        public static IServiceCollectionV2 AddLogging(this IServiceCollectionV2 services)
        {
            services.AddSingleton<ILoggingManager>(new LoggingManager());
            services.AddSingleton<ILoggingConfigProvider>(new LoggingConfigProvider());
            
            // Register LogProvider with a factory to handle its dependencies
            services.AddSingleton<ILogProvider>(provider => 
            {
                return new LogProvider(
                    provider.GetService<ILoggingManager>(),
                    provider.GetService<ILoggingConfigProvider>(),
                    provider.GetService<Program>(),
                    provider.GetService<ISchedulerProvider>(),
                    provider.GetService<ICommandProvider>()
                );
            });

            return services;
        }

        public static MyAppBuilder AddEchoLogger(this MyAppBuilder builder)
        {
            builder.OnBuild(provider => {
                var manager = provider.GetService<ILoggingManager>();
                var program = provider.GetService<Program>();
                manager.AddOutput(new EchoOutput(program));
            });
            return builder;
        }

        public static MyAppBuilder AddSurfaceLogger(this MyAppBuilder builder, string blockName)
        {
            builder.OnBuild(provider => {
                var manager = provider.GetService<ILoggingManager>();
                var program = provider.GetService<Program>();
                var log = provider.GetService<ILogProvider>();

                var surface = program.GridTerminalSystem.GetBlockWithName(blockName) as IMyTextSurface;
                if (surface != null)
                {
                    manager.AddOutput(new SurfaceOutput(surface));
                    log.Debug($"Surface logger added for block: {blockName}");
                }
                else
                {
                    log.Error($"Could not find text surface with name: {blockName}");
                }
            });
            return builder;
        }
        
        public static MyAppBuilder AddSurfaceLogger(this MyAppBuilder builder, IMyTextSurface surface)
        {
            builder.OnBuild(provider => {
                var manager = provider.GetService<ILoggingManager>();
                var log = provider.GetService<ILogProvider>();
                if (surface != null)
                {
                    manager.AddOutput(new SurfaceOutput(surface));
                    log.Debug("Surface logger added.");
                }
                else
                {
                    log.Error("Provided text surface for logging was null.");
                }
            });
            return builder;
        }

        public static MyAppBuilder AddCommandFlushTrigger(this MyAppBuilder builder, string commandName = "flush-logs")
        {
            builder.OnBuild(provider => {
                var logProvider = provider.GetService<ILogProvider>();
                logProvider.SetFlushTrigger(new CommandFlushTrigger(commandName));
            });
            return builder;
        }

        public static MyAppBuilder AddTimedFlushTrigger(this MyAppBuilder builder, TimeSpan interval)
        {
            builder.OnBuild(provider => {
                var logProvider = provider.GetService<ILogProvider>();
                logProvider.SetFlushTrigger(new TimedFlushTrigger(interval));
            });
            return builder;
        }

        public static MyAppBuilder AddImmediateFlushTrigger(this MyAppBuilder builder)
        {
            builder.OnBuild(provider => {
                var logProvider = provider.GetService<ILogProvider>();
                logProvider.SetFlushTrigger(new ImmediateFlushTrigger());
            });
            return builder;
        }
    }
}
