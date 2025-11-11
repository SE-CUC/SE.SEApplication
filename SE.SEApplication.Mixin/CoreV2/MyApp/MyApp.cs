using Sandbox.ModAPI.Ingame;
using System;
using System.Collections.Generic;

namespace IngameScript
{
    public class MyApp : IMyApp
    {
        private readonly IServiceProviderV2 _serviceProvider;
        private readonly IEventProvider _eventProvider;
        private readonly ILogProvider _logProvider;
        private readonly ILoggingManager _loggingManager;
        private readonly Program _program;
        private readonly IMyAppProvider _myAppProvider;

        private readonly List<Action<IServiceProviderV2>> _onRunActions;

        public IServiceProviderV2 Services => _serviceProvider;

        public IMyAppProvider MyApplication => _myAppProvider;

        public MyApp(IServiceProviderV2 serviceProvider, ILoggingManager loggingManager, Program program, IMyAppProvider myAppProvider, List<Action<IServiceProviderV2>> onRunActions)
        {
            _serviceProvider = serviceProvider;
            _loggingManager = loggingManager;
            _program = program;
            _myAppProvider = myAppProvider;
            _eventProvider = _serviceProvider.GetService<IEventProvider>();
            _logProvider = _serviceProvider.GetService<ILogProvider>();
            _onRunActions = onRunActions;
        }

        public void Run(string argument, UpdateType updateSource) // Renamed from Main
        {
            _logProvider?.Debug($"Run invoked. Argument: '{argument}', Source: {updateSource}");
            try
            {
                _eventProvider.TriggerMainStart(argument, updateSource);
                _eventProvider.TriggerMain(argument, updateSource);
                foreach (var action in _onRunActions)
                {
                    action(_serviceProvider);
                }
            }
            catch (Exception e)
            {
                _logProvider?.Error(e, "An exception occurred during main execution.");
                _eventProvider.TriggerError(e);
                throw;
            }
            finally
            {
                _eventProvider.TriggerMainEnd(argument, updateSource);
                _logProvider?.Debug("Run execution finished.");
                _loggingManager.Flush();
            }
        }

        public void Save()
        {
            _logProvider?.Info("Saving application state...");
            try
            {
                _eventProvider.TriggerSave();
            }
            catch (Exception e)
            {
                _logProvider?.Error(e, "An exception occurred during save.");
                _eventProvider.TriggerError(e);
                throw;
            }
            finally
            {
                _logProvider?.Info("Save process complete.");
            }
        }
    }
}
