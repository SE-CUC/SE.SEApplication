using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sandbox.ModAPI.Ingame;
using VRage.Game.ModAPI.Ingame;
using VRage.Game.ModAPI.Ingame.Utilities; // For MyIni
using VRage.Game.GUI.TextPanel; // For IMyTextSurface

// All CoreV2 components are in IngameScript namespace, so no extra using for them.

namespace IngameScript
{
    public partial class Program : MyGridProgram
    {
        private IMyApp _app;

        public Program()
        {
            // 1. Initialize MyAppBuilder
            var builder = MyAppBuilder.Create(this);

            // Configure logging from CustomData using the new extension method
            builder.UseConfiguredLogging();

            // 3. Add Commands
            builder.OnBuild(provider =>
            {
                var log = provider.GetService<ILogProvider>();
                var commandProvider = provider.GetService<ICommandProvider>();
                var eventProvider = provider.GetService<IEventProvider>();

                // Register commands from classes
                commandProvider.AddCommand(new HelloCommand(log));
                log.Info("Registered command: 'hello [name]'");

                commandProvider.AddCommand(new StatusCommand(log, provider.GetService<IConfig<MyLoggingConfig>>()));
                log.Info("Registered command: 'status'");

                // Register command via lambda
                commandProvider.AddCommand("trigger-error", "Triggers a sample error event.", (args) =>
                {
                    eventProvider.TriggerError(new Exception("This is a simulated error triggered by command."));
                });
                log.Info("Registered command: 'trigger-error'");
            });

            // 4. Add Event Handlers
            builder.OnBuild(provider =>
            {
                var log = provider.GetService<ILogProvider>();
                var eventProvider = provider.GetService<IEventProvider>();

                eventProvider.OnMainStart((arg, type, sp) => {
                    var mainLog = sp.GetService<ILogProvider>();
                    if ((type & UpdateType.Terminal) != 0 || (type & UpdateType.Trigger) != 0)
                    {
                        mainLog.Info($"Main called with argument: '{arg}' from {type}.");
                    }
                    else if ((type & UpdateType.Update10) != 0 || (type & UpdateType.Update100) != 0 || (type & UpdateType.Once) != 0)
                    {
                        mainLog.Debug($"Main called by update source: {type}.");
                    }
                });

                eventProvider.OnMain((arg, type, sp) => sp.GetService<ILogProvider>().Debug($"Event: OnMain triggered. Arg: {arg}, Type: {type}"));
                eventProvider.OnSave(sp => sp.GetService<ILogProvider>().Info("Event: OnSave triggered."));
                eventProvider.OnError((ex, sp) => sp.GetService<ILogProvider>().Error($"Event: OnError triggered. Exception: {ex.Message}"));
                log.Info("Registered event handlers for OnMainStart, OnMain, OnSave, OnError.");
            });

            // 5. Add Scheduling
            builder.OnBuild(provider =>
            {
                var log = provider.GetService<ILogProvider>();
                var scheduler = provider.GetService<ISchedulerProvider>();
                scheduler.AddTask(SampleScheduledTask(provider));
                log.Info("Added a sample scheduled task.");
            });

            // 6. IGC Placeholder (No implementation yet)
            // builder.OnBuild(provider =>
            // {
            //     var igcProvider = provider.GetService<IIGCProvider>();
            //     provider.GetService<ILogProvider>().Info("IGC Provider is available but not demonstrated as there's no implementation yet.");
            // });

            // 7. Build the application
            _app = builder.Build();

            // 8. Demonstrate Usage in Constructor (Initial Log)
            var constructorLog = _app.Services.GetService<ILogProvider>();
            constructorLog.Info("Program initialized and application built.");
            constructorLog.Debug("This is a debug message from the constructor.");
        }

        public void Save()
        {
            _app.Save();
        }

        public void Main(string argument, UpdateType updateSource)
        {
            _app.Run(argument, updateSource);
        }

        // Sample scheduled task
        private IEnumerator SampleScheduledTask(IServiceProviderV2 provider)
        {
            int count = 0;
            while (true)
            {
                yield return TimeSpan.FromSeconds(5); // Run every 5 seconds
                var log = provider.GetService<ILogProvider>();
                log.Info($"Scheduled task running. Count: {++count}");
                log.Debug("This is a debug message from the scheduled task.");
            }
        }
    }
}
