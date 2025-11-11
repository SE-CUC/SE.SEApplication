using System;

namespace IngameScript
{
    public class ImmediateFlushTrigger : ILoggingTrigger
    {
        private ILoggingManager _loggingManager;

        public void Attach(ILoggingManager manager, ISchedulerProviderV2 scheduler, ICommandProvider commands)
        {
            _loggingManager = manager;
        }

        public void Detach()
        {
            _loggingManager = null;
        }

        // This trigger flushes immediately, so no special task is needed.
        // The flush will be called directly from MyApplication.Main if this is the active trigger.
        // However, since MyApplication.Main no longer calls Flush(), this trigger needs to be
        // explicitly called by the MyAppBuilder or a similar mechanism.
        // For now, this trigger will simply ensure that if it's the active one,
        // the logs are flushed. The actual call to Flush() will be handled by MyAppBuilder.
        public void Flush()
        {
            _loggingManager?.Flush();
        }

        public void Dispose()
        {
            Detach();
        }
    }
}