using System;

namespace IngameScript
{
    public interface ILoggingTrigger : IDisposable
    {
        void Attach(ILoggingManager manager, ISchedulerProvider scheduler, ICommandProvider commands);
        void Detach();
    }
}