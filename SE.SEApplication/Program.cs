using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sandbox.ModAPI.Ingame;
using VRage.Game.ModAPI.Ingame; 
using VRage.Game.ModAPI.Ingame.Utilities;
using VRage.Game.GUI.TextPanel;

namespace IngameScript
{
    public partial class Program : MyGridProgram
    {
        private IMyApp _app;

        public Program()
        {
            var builder = MyAppBuilder.Create(this);

            builder.UseConfiguredLogging();
            builder.UseTaskScheduler();

            builder.OnBuild(provider =>
            {
                var log = provider.GetService<ILogProvider>();
                var commandProvider = provider.GetService<ICommandProvider>();
                var eventProvider = provider.GetService<IEventProvider>();

                commandProvider.AddCommand(new HelloCommand(log));
                log.Info("Registered command: 'hello [name]'");

                commandProvider.AddCommand(new StatusCommand(log, provider.GetService<IConfig<MyLoggingConfig>>()));
                log.Info("Registered command: 'status'");

            });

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

                eventProvider.OnMain((arg, type, sp) =>
                {
                    sp.GetService<ILogProvider>().Debug($"Event: OnMain triggered. Arg: {arg}, Type: {type}");
                });
                eventProvider.OnSave(sp => sp.GetService<ILogProvider>().Info("Event: OnSave triggered."));
                eventProvider.OnError((ex, sp) => sp.GetService<ILogProvider>().Error($"Event: OnError triggered. Exception: {ex.Message}"));
                log.Info("Registered event handlers for OnMainStart, OnMain, OnSave, OnError.");
            });

            SampleTaskRegistrar.RegisterSampleTasks(builder);

            _app = builder.Build();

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
    }
}