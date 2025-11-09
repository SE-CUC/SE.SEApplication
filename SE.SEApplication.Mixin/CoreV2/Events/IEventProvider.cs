using System;
using Sandbox.ModAPI.Ingame;

namespace IngameScript
{
    public partial interface IMyAppProvider
    {
        IEventProvider Event { get; }
    }

    public interface IEventProvider
    {
        void OnMainStart(Action<string, UpdateType, IServiceProviderV2> action);
        void OnMain(Action<string, UpdateType, IServiceProviderV2> action);
        void OnMainEnd(Action<string, UpdateType, IServiceProviderV2> action);
        void OnSave(Action<IServiceProviderV2> action);
        void OnError(Action<Exception, IServiceProviderV2> action);
        void OnTerminalAction(Action<string, UpdateType, IServiceProviderV2> action);
        void Initialize(IServiceProviderV2 serviceProvider);

        void TriggerMainStart(string argument, UpdateType updateType);
        void TriggerMain(string argument, UpdateType updateType);
        void TriggerMainEnd(string argument, UpdateType updateType);
        void TriggerSave();
        void TriggerError(Exception e);
        void TriggerTerminalAction(string argument, UpdateType updateType);
    }
}