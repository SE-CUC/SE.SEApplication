using Sandbox.ModAPI.Ingame;
using System;

namespace IngameScript
{
    public class SEApplication : ISEApplication
    {
        public event Action OnSave;
        public event Action<string, UpdateType> OnMainStart;
        public event Action<string, UpdateType> OnMain;
        public event Action<string, UpdateType> OnMainEnd;
        public event Action<Exception> OnError;
        public event Action<MyIGCMessage> OnIGCMessageReceived;
        public event Action<string, UpdateType> OnTerminalAction;

        public IServiceProvider Services { get; }
        private readonly Program _program;

        internal SEApplication(IServiceProvider services, Program program)
        {
            Services = services;
            _program = program;
        }

        public static SEApplicationBuilder CreateBuilder(Program program)
        {
            return new SEApplicationBuilder(program);
        }

        public void Run(string argument, UpdateType updateSource)
        {
            try
            {
                if ((updateSource & (UpdateType.Terminal | UpdateType.Trigger | UpdateType.Mod)) != 0)
                {
                    OnTerminalAction?.Invoke(argument, updateSource);
                }

                if ((updateSource & UpdateType.IGC) != 0)
                {
                    OnIGCMessageReceived?.Invoke(new MyIGCMessage());
                }

                OnMainStart?.Invoke(argument, updateSource);
                OnMain?.Invoke(argument, updateSource);
                OnMainEnd?.Invoke(argument, updateSource);
            }
            catch (Exception ex)
            {
                OnError?.Invoke(ex);
            }
        }

        public void Save()
        {
            try
            {
                OnSave?.Invoke();
            }
            catch (Exception ex)
            {
                OnError?.Invoke(ex);
            }
        }
    }
}