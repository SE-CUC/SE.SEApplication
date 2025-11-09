using System;
using System.Collections.Generic;
using Sandbox.ModAPI.Ingame;

namespace IngameScript
{
    public class EventProvider : IEventProvider
    {
        private IServiceProviderV2 _serviceProvider;

        private readonly List<Action<string, UpdateType, IServiceProviderV2>> _onMainStartActions = new List<Action<string, UpdateType, IServiceProviderV2>>();
        private readonly List<Action<string, UpdateType, IServiceProviderV2>> _onMainActions = new List<Action<string, UpdateType, IServiceProviderV2>>();
        private readonly List<Action<string, UpdateType, IServiceProviderV2>> _onMainEndActions = new List<Action<string, UpdateType, IServiceProviderV2>>();
        private readonly List<Action<IServiceProviderV2>> _onSaveActions = new List<Action<IServiceProviderV2>>();
        private readonly List<Action<Exception, IServiceProviderV2>> _onErrorActions = new List<Action<Exception, IServiceProviderV2>>();
        private readonly List<Action<string, UpdateType, IServiceProviderV2>> _onTerminalActions = new List<Action<string, UpdateType, IServiceProviderV2>>();

        public EventProvider()
        {
            // Parameterless constructor
        }

        public void Initialize(IServiceProviderV2 serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void OnMainStart(Action<string, UpdateType, IServiceProviderV2> action) => _onMainStartActions.Add(action);
        public void OnMain(Action<string, UpdateType, IServiceProviderV2> action) => _onMainActions.Add(action);
        public void OnMainEnd(Action<string, UpdateType, IServiceProviderV2> action) => _onMainEndActions.Add(action);
        public void OnSave(Action<IServiceProviderV2> action) => _onSaveActions.Add(action);
        public void OnError(Action<Exception, IServiceProviderV2> action) => _onErrorActions.Add(action);
        public void OnTerminalAction(Action<string, UpdateType, IServiceProviderV2> action) => _onTerminalActions.Add(action);

        public void TriggerMainStart(string argument, UpdateType updateType)
        {
            foreach (var action in _onMainStartActions)
            {
                action(argument, updateType, _serviceProvider);
            }
        }

        public void TriggerMain(string argument, UpdateType updateType)
        {
            foreach (var action in _onMainActions)
            {
                action(argument, updateType, _serviceProvider);
            }
        }

        public void TriggerMainEnd(string argument, UpdateType updateType)
        {
            foreach (var action in _onMainEndActions)
            {
                action(argument, updateType, _serviceProvider);
            }
        }

        public void TriggerSave()
        {
            foreach (var action in _onSaveActions)
            {
                action(_serviceProvider);
            }
        }

        public void TriggerError(Exception e)
        {
            foreach (var action in _onErrorActions)
            {
                action(e, _serviceProvider);
            }
        }

        public void TriggerTerminalAction(string argument, UpdateType updateType)
        {
            foreach (var action in _onTerminalActions)
            {
                action(argument, updateType, _serviceProvider);
            }
        }
    }
}
