using Sandbox.ModAPI.Ingame;
using System;
using System.Collections.Generic;

namespace IngameScript
{
    public class SEApplicationBuilder
    {
        public IServiceCollection Services { get; }
        private readonly Program _program;
        private readonly List<Action<SEApplication>> _appActions = new List<Action<SEApplication>>();

        private readonly List<Action<IServiceCollection>> _configureServicesActions = new List<Action<IServiceCollection>>();
        private readonly List<Action<IServiceProvider>> _afterServicesConfiguredActions = new List<Action<IServiceProvider>>();


        internal SEApplicationBuilder(Program program)
        {
            _program = program;
            Services = new ServiceCollection();
            Services.AddSingleton(program);
        }

        public SEApplicationBuilder OnBuildEnd(Action<IServiceProvider> action)
        {
            _afterServicesConfiguredActions.Add(action);
            return this;
        }

        public SEApplicationBuilder OnMainStart(Action<string, UpdateType, IServiceProvider> action)
        {
            _appActions.Add(app => app.OnMainStart += (arg, update) => action(arg, update, app.Services));
            return this;
        }

        public SEApplicationBuilder OnMain(Action<string, UpdateType, IServiceProvider> action)
        {
            _appActions.Add(app => app.OnMain += (arg, update) => action(arg, update, app.Services));
            return this;
        }

        public SEApplicationBuilder OnMainEnd(Action<string, UpdateType, IServiceProvider> action)
        {
            _appActions.Add(app => app.OnMainEnd += (arg, update) => action(arg, update, app.Services));
            return this;
        }

        public SEApplicationBuilder OnSave(Action<IServiceProvider> action)
        {
            _appActions.Add(app => app.OnSave += () => action(app.Services));
            return this;
        }

        public SEApplicationBuilder OnError(Action<Exception, IServiceProvider> action)
        {
            _appActions.Add(app => app.OnError += (ex) => action(ex, app.Services));
            return this;
        }

        public SEApplicationBuilder OnTerminalAction(Action<string, UpdateType, IServiceProvider> action)
        {
            _appActions.Add(app => app.OnTerminalAction += (arg, update) => action(arg, update, app.Services));
            return this;
        }

        public ISEApplication Build()
        {
            var tempServiceProvider = ((ServiceCollection)Services).BuildServiceProvider();

            foreach (var action in _afterServicesConfiguredActions)
            {
                action(tempServiceProvider);
            }

            var finalServiceProvider = ((ServiceCollection)Services).BuildServiceProvider();
            var app = new SEApplication(finalServiceProvider, _program);

            foreach (var action in _appActions)
            {
                action(app);
            }

            foreach (var action in _afterServicesConfiguredActions)
            {
                action(app.Services);
            }

            return app;
        }
    }
}