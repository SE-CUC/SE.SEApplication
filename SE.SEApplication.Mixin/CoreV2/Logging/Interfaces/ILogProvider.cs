using System;
using System.Collections.Generic;

namespace IngameScript
{
    public partial interface IMyAppProvider
    {
        ILogProvider Log { get; }
    }

    public interface ILogProvider
    {
        void AddOutput(ILogOutput output);
        void SetFlushTrigger(ILoggingTrigger trigger);

        void Error(string message);
        void Error(Exception e, string message = "");
        void Info(string message);
        void Debug(string message);
        void Initialize();
    }
}