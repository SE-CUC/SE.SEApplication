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
    // Original Program class commented out:
    /*
    using System.Collections.Immutable;
    using System.Text;
    using Sandbox.Game.EntityComponents;
    using Sandbox.ModAPI.Interfaces;
    using SpaceEngineers.Game.ModAPI.Ingame;
    using VRage;
    using VRage.Collections;
    using VRage.Game;
    using VRage.Game.Components;
    using VRage.Game.ObjectBuilders.Definitions;
    using VRageMath;

    public partial class Program : MyGridProgram
    {
        private ISEApplication _app;

        public Program()
        {
            var builder = SEApplication.CreateBuilder(this);

            builder.Services.AddSingleton(GridTerminalSystem);

            builder.Services.AddSingleton<IMyGridBlocks, MyGridBlocks>(s => new MyGridBlocks(s.GetService<IMyGridTerminalSystem>(), Me.CubeGrid));

            builder.OnMain((str, updt, provider) => Echo($"Main called with argument: {str}, UpdateType: {updt}"));

            builder.OnSave(provider => Echo("Save called"));

            builder.OnMainStart((str, updt, provider) => Echo($"MainStart called with argument: {str}, UpdateType: {updt}"));

            builder.OnMainEnd((str, updt, provider) => Echo($"MainEnd called with argument: {str}, UpdateType: {updt}"));

            _app = builder.Build();
        }

        public void Save() => _app.Save();

        public void Main(string argument, UpdateType updateSource) => _app.Run(argument, updateSource);
    }

    interface IMyGridBlocks
    {
        IMyTerminalBlock[] MyTerminalBlocks { get; }

        string GetBlocksAsString();
    }

    class MyGridBlocks : IMyGridBlocks
    {
        private readonly IMyGridTerminalSystem _gridTerminalSystem;

        private IMyCubeGrid _cubeGrid;
        public MyGridBlocks(IMyGridTerminalSystem gridTerminalSystem, IMyCubeGrid cubeGrid)
        {
            _gridTerminalSystem = gridTerminalSystem;
            _cubeGrid = cubeGrid;
        }

        IMyTerminalBlock[] GetMyBlocks()
        {
            var list = new List<IMyTerminalBlock>();
            _gridTerminalSystem.GetBlocks(list);
            return list.Where(block => block.CubeGrid == _cubeGrid).ToArray();
        }

        public IMyTerminalBlock[] MyTerminalBlocks => GetMyBlocks();
        public string GetBlocksAsString()
        {
            return string.Join(", ", GetMyBlocks().Select(block => block.CustomName));
        }
    }
    */

    public partial class Program : MyGridProgram
    {
        private IMyApp _app;
        private ILogProvider _log;
        private IConfig<MyLoggingConfig> _loggingConfig;

        public Program()
        {
            // 1. Initialize MyAppBuilder
            var builder = MyAppBuilder.Create(this);

            // 2. Add Logging
            builder.Services.AddLogging(); // Registers ILoggingManager and ILogProvider

            // Configure logging from CustomData
            builder.Services.AddConfig<MyLoggingConfig>("LoggingConfig", (configProvider, sectionName) => {
                var config = new MyLoggingConfig();
                config.Outputs = configProvider.Get<string>(sectionName, "Outputs", config.Outputs);
                config.SurfaceBlockName = configProvider.Get<string>(sectionName, "SurfaceBlockName", config.SurfaceBlockName);
                config.FlushTrigger = configProvider.Get<string>(sectionName, "FlushTrigger", config.FlushTrigger);
                config.FlushIntervalSeconds = configProvider.Get<int>(sectionName, "FlushIntervalSeconds", config.FlushIntervalSeconds);
                config.LogLevel = configProvider.Get<string>(sectionName, "LogLevel", config.LogLevel);
                return config;
            });

            builder.OnBuild(provider =>
            {
                _log = provider.GetService<ILogProvider>();
                _loggingConfig = provider.GetService<IConfig<MyLoggingConfig>>();

                // Add Echo output by default
                _log.AddOutput(new EchoOutput(this));

                // Add Surface output if configured
                if (!string.IsNullOrWhiteSpace(_loggingConfig.Value.SurfaceBlockName))
                {
                    var surface = GridTerminalSystem.GetBlockWithName(_loggingConfig.Value.SurfaceBlockName) as IMyTextSurface;
                    if (surface != null)
                    {
                        _log.AddOutput(new SurfaceOutput(surface));
                        _log.Info($"Added logging to surface: {_loggingConfig.Value.SurfaceBlockName}");
                    }
                    else
                    {
                        _log.Error($"Could not find text surface with name: {_loggingConfig.Value.SurfaceBlockName}");
                    }
                }

                // Set flush trigger based on config
                switch (_loggingConfig.Value.FlushTrigger)
                {
                    case "Immediate":
                        _log.SetFlushTrigger(new ImmediateFlushTrigger());
                        _log.Info("Using ImmediateFlushTrigger.");
                        break;
                    case "Timed":
                        _log.SetFlushTrigger(new TimedFlushTrigger(TimeSpan.FromSeconds(_loggingConfig.Value.FlushIntervalSeconds)));
                        _log.Info($"Using TimedFlushTrigger with interval {_loggingConfig.Value.FlushIntervalSeconds}s.");
                        break;
                    case "Command":
                        _log.SetFlushTrigger(new CommandFlushTrigger("flush-logs"));
                        _log.Info("Using CommandFlushTrigger ('flush-logs').");
                        break;
                    default:
                        _log.SetFlushTrigger(new ImmediateFlushTrigger());
                        _log.Info("Defaulting to ImmediateFlushTrigger.");
                        break;
                }

                // Initialize the log provider (sets log level from config)
                _log.Initialize();
            });


            // 3. Add Commands
            builder.OnBuild(provider =>
            {
                var commandProvider = provider.GetService<ICommandProvider>();
                var eventProvider = provider.GetService<IEventProvider>(); // Get EventProvider

                commandProvider.AddCommand("hello", "Says hello to the argument.", (args) =>
                {
                    _log.Info($"Hello, {args.FirstOrDefault() ?? "World"}!");
                });
                _log.Info("Registered command: 'hello [name]'");

                commandProvider.AddCommand("status", "Displays current status.", (args) =>
                {
                    _log.Info("Application is running smoothly.");
                    _log.Debug($"Current log level: {_loggingConfig.Value.LogLevel}");
                });
                _log.Info("Registered command: 'status'");

                commandProvider.AddCommand("trigger-error", "Triggers a sample error event.", (args) =>
                {
                    eventProvider.TriggerError(new Exception("This is a simulated error triggered by command."));
                });
                _log.Info("Registered command: 'trigger-error'");
            });

            // 4. Add Event Handlers
            builder.OnBuild(provider =>
            {
                var eventProvider = provider.GetService<IEventProvider>();
                eventProvider.OnMainStart((arg, type, sp) => _log.Info($"Event: OnMainStart triggered. Arg: {arg}, Type: {type}"));
                eventProvider.OnMain((arg, type, sp) => _log.Debug($"Event: OnMain triggered. Arg: {arg}, Type: {type}"));
                eventProvider.OnSave(sp => _log.Info("Event: OnSave triggered."));
                eventProvider.OnError((ex, sp) => _log.Error($"Event: OnError triggered. Exception: {ex.Message}"));
                _log.Info("Registered event handlers for OnMainStart, OnMain, OnSave, OnError.");
            });

            // 5. Add Scheduling
            builder.OnBuild(provider =>
            {
                var scheduler = provider.GetService<ISchedulerProvider>();
                scheduler.AddTask(SampleScheduledTask());
                _log.Info("Added a sample scheduled task.");
            });

            // 6. IGC Placeholder (No implementation yet)
            // builder.OnBuild(provider =>
            // {
            //     var igcProvider = provider.GetService<IIGCProvider>();
            //     _log.Info("IGC Provider is available but not demonstrated as there's no implementation yet.");
            // });

            // 7. Build the application
            _app = builder.Build();

            // 8. Demonstrate Usage in Constructor (Initial Log)
            _log.Info("Program initialized and application built.");
            _log.Debug("This is a debug message from the constructor.");
        }

        public void Save()
        {
            _app.Save();
            // Manually trigger OnSave event for demonstration
            var eventProvider = _app.Services.GetService<IEventProvider>(); // Changed _app.ServiceProvider to _app.Services
            eventProvider?.TriggerSave();
        }

        public void Main(string argument, UpdateType updateSource)
        {
            // Manually trigger OnMainStart and OnMain events for demonstration
            var eventProvider = _app.Services.GetService<IEventProvider>(); // Changed _app.ServiceProvider to _app.Services
            eventProvider?.TriggerMainStart(argument, updateSource);

            _app.Run(argument, updateSource);

            if ((updateSource & UpdateType.Terminal) != 0 || (updateSource & UpdateType.Trigger) != 0)
            {
                _log.Info($"Main called with argument: '{argument}' from {updateSource}.");
            }
            else if ((updateSource & UpdateType.Update10) != 0 || (updateSource & UpdateType.Update100) != 0 || (updateSource & UpdateType.Once) != 0) // Changed UpdateType.UpdateOnce to UpdateType.Once
            {
                _log.Debug($"Main called by update source: {updateSource}.");
            }

            // Manually trigger OnMainEnd event for demonstration
            eventProvider?.TriggerMainEnd(argument, updateSource);
        }

        // Sample scheduled task
        private IEnumerator SampleScheduledTask()
        {
            int count = 0;
            while (true)
            {
                yield return TimeSpan.FromSeconds(5); // Run every 5 seconds
                _log.Info($"Scheduled task running. Count: {++count}");
                _log.Debug("This is a debug message from the scheduled task.");
            }
        }
    }
}
