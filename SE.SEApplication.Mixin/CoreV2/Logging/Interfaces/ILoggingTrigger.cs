using System;

namespace IngameScript
{
    public interface ILoggingTrigger : IDisposable
    {
        void Attach(ILoggingManager manager, ISchedulerProviderV2 scheduler, ICommandProvider commands);
        void Detach();
    }
}