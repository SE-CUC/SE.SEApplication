using System;
using System.Linq;
using Sandbox.ModAPI.Ingame;
using VRage.Game.GUI.TextPanel;
using VRage.Game.ModAPI.Ingame.Utilities;

namespace IngameScript
{
    //public static class MyAppBuilderExtensions
    //{
    //    public static IMyAppBuilder AddLogging(this IMyAppBuilder builder, Program program)
    //    {
    //        builder.Services.AddLogging();
    //        builder.Services.AddConfig<MyLoggingConfig>("LoggingConfig", (configProvider, sectionName) => {
    //            var config = new MyLoggingConfig();
    //            config.Outputs = configProvider.Get<string>(sectionName, "Outputs", config.Outputs);
    //            config.SurfaceBlockName = configProvider.Get<string>(sectionName, "SurfaceBlockName", config.SurfaceBlockName);
    //            config.FlushTrigger = configProvider.Get<string>(sectionName, "FlushTrigger", config.FlushTrigger);
    //            config.FlushIntervalSeconds = configProvider.Get<int>(sectionName, "FlushIntervalSeconds", config.FlushIntervalSeconds);
    //            config.LogLevel = configProvider.Get<string>(sectionName, "LogLevel", config.LogLevel);
    //            return config;
    //        });

    //        builder.OnBuild(provider =>
    //        {
    //            var log = provider.GetService<ILogProvider>();
    //            var loggingConfig = provider.GetService<IConfig<MyLoggingConfig>>();
    //            log.AddOutput(new EchoOutput(program));

    //            if (!string.IsNullOrWhiteSpace(loggingConfig.Value.SurfaceBlockName))
    //            {
    //                var surface = program.GridTerminalSystem.GetBlockWithName(loggingConfig.Value.SurfaceBlockName) as IMyTextSurface;
    //                if (surface != null)
    //                {
    //                    log.AddOutput(new SurfaceOutput(surface));
    //                    log.Info($"Added logging to surface: {loggingConfig.Value.SurfaceBlockName}");
    //                }
    //                else
    //                {
    //                    log.Error($"Could not find text surface with name: {loggingConfig.Value.SurfaceBlockName}");
    //                }
    //            }

    //            switch (loggingConfig.Value.FlushTrigger)
    //            {
    //                case "Immediate":
    //                    log.SetFlushTrigger(new ImmediateFlushTrigger());
    //                    log.Info("Using ImmediateFlushTrigger.");
    //                    break;
    //                case "Timed":
    //                    log.SetFlushTrigger(new TimedFlushTrigger(TimeSpan.FromSeconds(loggingConfig.Value.FlushIntervalSeconds)));
    //                    log.Info($"Using TimedFlushTrigger with interval {loggingConfig.Value.FlushIntervalSeconds}s.");
    //                    break;
    //                case "Command":
    //                    log.SetFlushTrigger(new CommandFlushTrigger("flush-logs"));
    //                    log.Info("Using CommandFlushTrigger ('flush-logs').");
    //                    break;
    //                default:
    //                    log.SetFlushTrigger(new ImmediateFlushTrigger());
    //                    log.Info("Defaulting to ImmediateFlushTrigger.");
    //                    break;
    //            }
    //            log.Initialize();
    //        });
    //        return builder;
    //    }

    //    public static IMyAppBuilder AddCommands(this IMyAppBuilder builder)
    //    {
    //        builder.OnBuild(provider =>
    //        {
    //            var commandProvider = provider.GetService<ICommandProvider>();
    //            var eventProvider = provider.GetService<IEventProvider>();
    //            var log = provider.GetService<ILogProvider>();
    //            var loggingConfig = provider.GetService<IConfig<MyLoggingConfig>>();

    //            commandProvider.AddCommand("hello", "Says hello to the argument.", (args) =>
    //            {
    //                log.Info($"Hello, {args.FirstOrDefault() ?? "World"}!");
    //            });
    //            log.Info("Registered command: 'hello [name]'");

    //            commandProvider.AddCommand("status", "Displays current status.", (args) =>
    //            {
    //                log.Info("Application is running smoothly.");
    //                log.Debug($"Current log level: {loggingConfig.Value.LogLevel}");
    //            });
    //            log.Info("Registered command: 'status'");

    //            commandProvider.AddCommand("trigger-error", "Triggers a sample error event.", (args) =>
    //            {
    //                eventProvider.TriggerError(new Exception("This is a simulated error triggered by command."));
    //            });
    //            log.Info("Registered command: 'trigger-error'");
    //        });
    //        return builder;
    //    }

    //    public static IMyAppBuilder AddEvents(this IMyAppBuilder builder)
    //    {
    //        builder.OnBuild(provider =>
    //        {
    //            var eventProvider = provider.GetService<IEventProvider>();
    //            var log = provider.GetService<ILogProvider>();
    //            eventProvider.OnMainStart((arg, type, sp) => log.Info($"Event: OnMainStart triggered. Arg: {arg}, Type: {type}"));
    //            eventProvider.OnMain((arg, type, sp) => log.Debug($"Event: OnMain triggered. Arg: {arg}, Type: {type}"));
    //            eventProvider.OnSave(sp => log.Info("Event: OnSave triggered."));
    //            eventProvider.OnError((ex, sp) => log.Error($"Event: OnError triggered. Exception: {ex.Message}"));
    //            log.Info("Registered event handlers for OnMainStart, OnMain, OnSave, OnError.");
    //        });
    //        return builder;
    //    }

    //    public static IMyAppBuilder AddScheduledTasks(this IMyAppBuilder builder)
    //    {
    //        builder.Services.AddSingleton<SampleTask>();
    //        builder.OnBuild(provider =>
    //        {
    //            var scheduler = provider.GetService<ISchedulerProvider>();
    //            var sampleTask = provider.GetService<SampleTask>();
    //            scheduler.AddTask(sampleTask.Run());
    //            var log = provider.GetService<ILogProvider>();
    //            log.Info("Added a sample scheduled task.");
    //        });
    //        return builder;
    //    }
    //}
}