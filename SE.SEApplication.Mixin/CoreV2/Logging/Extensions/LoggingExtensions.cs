using Sandbox.ModAPI.Ingame;
using System;
using System.Collections.Generic;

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

        public static MyAppBuilder UseConfiguredLogging(this MyAppBuilder builder)
        {
            // Register logging configuration
            builder.Services.AddConfig<MyLoggingConfig>(MyLoggingConfig.SectionName, (configProvider, sectionName) => {
                var config = new MyLogging.Models.MyLoggingConfig();
                config.Load(configProvider);
                return config;
            });

            builder.OnBuild(provider =>
            {
                var log = provider.GetService<ILogProvider>();
                var config = provider.GetService<IConfig<MyLoggingConfig>>().Value;
                var program = provider.GetService<Program>();

                // Configure Outputs from comma-separated string
                var outputs = SplitString(config.Outputs, ',');
                foreach (var output in outputs)
                {
                    var trimmedOutput = output.Trim();
                    if (trimmedOutput.Equals("Echo", StringComparison.OrdinalIgnoreCase))
                    {
                        log.AddOutput(new EchoOutput(program));
                        log.Info("Added Echo logger from configuration.");
                    }
                    else if (trimmedOutput.Equals("Surface", StringComparison.OrdinalIgnoreCase))
                    {
                        if (!string.IsNullOrWhiteSpace(config.SurfaceBlockName))
                        {
                            var surface = program.GridTerminalSystem.GetBlockWithName(config.SurfaceBlockName) as IMyTextSurface;
                            if (surface != null)
                            {
                                log.AddOutput(new SurfaceOutput(surface));
                                log.Info($"Added logging to surface: {config.SurfaceBlockName}");
                            }
                            else
                            {
                                log.Error($"Could not find text surface with name: {config.SurfaceBlockName}");
                            }
                        }
                        else
                        {
                            log.Error("'Surface' output specified in config, but SurfaceBlockName is empty.");
                        }
                    }
                }

                // Configure Flush Trigger
                switch (config.FlushTrigger)
                {
                    case "Immediate":
                        log.SetFlushTrigger(new ImmediateFlushTrigger());
                        log.Info("Using ImmediateFlushTrigger.");
                        break;
                    case "Timed":
                        log.SetFlushTrigger(new TimedFlushTrigger(TimeSpan.FromSeconds(config.FlushIntervalSeconds)));
                        log.Info($"Using TimedFlushTrigger with interval {config.FlushIntervalSeconds}s.");
                        break;
                    case "Command":
                        log.SetFlushTrigger(new CommandFlushTrigger("flush-logs"));
                        log.Info("Using CommandFlushTrigger ('flush-logs').");
                        break;
                    default:
                        log.SetFlushTrigger(new ImmediateFlushTrigger());
                        log.Info("Defaulting to ImmediateFlushTrigger.");
                        break;
                }

                // Initialize the log provider (sets log level from config and default trigger if none was set)
                log.Initialize();
            });
            return builder;
        }

        // Helper to split string since LINQ is not available
        private static List<string> SplitString(string input, char separator)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(input))
            {
                return result;
            }
            int startIndex = 0;
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] == separator)
                {
                    result.Add(input.Substring(startIndex, i - startIndex));
                    startIndex = i + 1;
                }
            }
            result.Add(input.Substring(startIndex)); // Add the last part
            return result;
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
