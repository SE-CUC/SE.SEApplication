using System;
using System.Collections.Generic;
using Sandbox.ModAPI.Ingame;

namespace IngameScript
{
    public class MyAppBuilder : IMyAppBuilder
    {
        public static MyAppBuilder Create(Program program, AutoConfigFeatures features = AutoConfigFeatures.All)
        {
            return new MyAppBuilder(program, features);
        }

        public IServiceCollectionV2 Services { get; }
        private readonly Program _program;
        private readonly List<Action<IEventProvider>> _eventConfigurationActions = new List<Action<IEventProvider>>();
        private readonly List<Action<ICommandProvider>> _commandConfigurationActions = new List<Action<ICommandProvider>>();
        private readonly List<Action<IServiceProviderV2>> _onBuildActions = new List<Action<IServiceProviderV2>>();

        private readonly List<Action<IServiceProviderV2>> _onRunActions = new List<Action<IServiceProviderV2>>();

        public MyAppBuilder(Program program, AutoConfigFeatures features = AutoConfigFeatures.All)
        {
            _program = program;
            Services = new ServiceCollectionV2();
            Services.AddSingleton(_program);

            Services.AddLogging();
            Services.AddEvents();
            Services.AddSingleton<IConfigProvider>(provider => new ConfigProvider(_program));
            Services.AddSingleton<ICommandProvider>(provider => new CommandProvider(provider.GetService<ILogProvider>()));
            Services.AddSingleton<ISchedulerProviderV2>(provider => new SchedulerProviderV2(provider.GetService<ISchedulerService>()));

            if ((features & AutoConfigFeatures.Logging) != 0)
            {
                this.UseConfiguredLogging();
            }

            if ((features & AutoConfigFeatures.Scheduler) != 0)
            {
                this.UseTaskScheduler();
            }
        }
        public IMyAppBuilder OnBuild(Action<IServiceProviderV2> action)
        {
            _onBuildActions.Add(action);
            return this;
        }
        public IMyAppBuilder OnRun(Action<IServiceProviderV2> action)
        {
            _onRunActions.Add(action);
            return this;
        }
        public IMyAppBuilder OnMainStart(Action<string, UpdateType, IServiceProviderV2> action)
        {
            _eventConfigurationActions.Add(p => p.OnMainStart(action));
            return this;
        }
        public IMyAppBuilder OnMain(Action<string, UpdateType, IServiceProviderV2> action)
        {
            _eventConfigurationActions.Add(p => p.OnMain(action));
            return this;
        }
        public IMyAppBuilder OnMainEnd(Action<string, UpdateType, IServiceProviderV2> action)
        {
            _eventConfigurationActions.Add(p => p.OnMainEnd(action));
            return this;
        }
        public IMyAppBuilder OnSave(Action<IServiceProviderV2> action)
        {
            _eventConfigurationActions.Add(p => p.OnSave(action));
            return this;
        }
        public IMyAppBuilder OnError(Action<Exception, IServiceProviderV2> action)
        {
            _eventConfigurationActions.Add(p => p.OnError(action));
            return this;
        }
        public IMyAppBuilder OnTerminalAction(Action<string, UpdateType, IServiceProviderV2> action)
        {
            _eventConfigurationActions.Add(p => p.OnTerminalAction(action));
            return this;
        }
        public IMyAppBuilder AddCommand(string name, string description, Action<List<string>> action)
        {
            _commandConfigurationActions.Add(p => p.AddCommand(name, description, action));
            return this;
        }
        public IMyApp Build()
        {
            Services.AddSingleton<IMyAppProvider>(provider => new MyAppProvider(provider));
            var serviceProvider = Services.BuildServiceProvider();

            foreach (var onBuildAction in _onBuildActions)
            {
                onBuildAction(serviceProvider);
            }
            var logProvider = serviceProvider.GetService<ILogProvider>();
            var schedulerProvider = serviceProvider.GetService<ISchedulerProviderV2>();
            var commandProvider = serviceProvider.GetService<ICommandProvider>();
            var eventProvider = serviceProvider.GetService<IEventProvider>();
            logProvider?.Info("Application build process started.");
            logProvider?.Debug("Core services registered: Logging, Config, Command, Scheduler.");
            (logProvider as LogProvider)?.Initialize();
            logProvider?.Info("Building application...");
            logProvider?.Debug("Initializing EventProvider...");
            eventProvider.Initialize(serviceProvider);
            foreach (var configAction in _eventConfigurationActions)
            {
                configAction(eventProvider);
            }
            logProvider?.Debug("Event configurations applied.");
            logProvider?.Debug("Applying command configurations...");
            foreach (var commandAction in _commandConfigurationActions)
            {
                commandAction(commandProvider);
            }
            logProvider?.Debug("Command configurations applied.");

            var app = new MyApp(serviceProvider, serviceProvider.GetService<ILoggingManager>(), _program, serviceProvider.GetService<IMyAppProvider>(), _onRunActions);
            logProvider?.Info("Application build complete.");
            return app;
        }
        private List<string> SplitString(string input, char separator)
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
            result.Add(input.Substring(startIndex));
            return result;
        }
    }
}