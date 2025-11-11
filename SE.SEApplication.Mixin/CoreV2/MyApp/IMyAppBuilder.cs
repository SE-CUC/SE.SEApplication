using System;
using System.Collections.Generic;
using Sandbox.ModAPI.Ingame;

namespace IngameScript
{
    public interface IMyAppBuilder
    {
        IServiceCollectionV2 Services { get; }
        IMyAppBuilder OnBuild(Action<IServiceProviderV2> action);
        IMyAppBuilder OnMainStart(Action<string, UpdateType, IServiceProviderV2> action);
        IMyAppBuilder OnMain(Action<string, UpdateType, IServiceProviderV2> action);
        IMyAppBuilder OnMainEnd(Action<string, UpdateType, IServiceProviderV2> action);
        IMyAppBuilder OnSave(Action<IServiceProviderV2> action);
        IMyAppBuilder OnError(Action<Exception, IServiceProviderV2> action);
        IMyAppBuilder OnTerminalAction(Action<string, UpdateType, IServiceProviderV2> action);
        IMyAppBuilder OnRun(Action<IServiceProviderV2> action);
        IMyAppBuilder AddCommand(string name, string description, Action<List<string>> action);
        IMyApp Build();
    }
}