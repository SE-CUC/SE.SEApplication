using System;
using System.Collections;

namespace IngameScript
{
    public class TimedFlushTrigger : ILoggingTrigger
    {
        private readonly TimeSpan _interval;
        private ILoggingManager _loggingManager;
        private ISchedulerProvider _scheduler;
        private IEnumerator _scheduledTask;

        public TimedFlushTrigger(TimeSpan interval)
        {
            _interval = interval;
        }

        public void Attach(ILoggingManager manager, ISchedulerProvider scheduler, ICommandProvider commands)
        {
            _loggingManager = manager;
            _scheduler = scheduler;
            _scheduledTask = FlushTask();
            _scheduler.AddTask(_scheduledTask);
        }

        public void Detach()
        {
            if (_scheduler != null && _scheduledTask != null)
            {
                _scheduler.RemoveTask(_scheduledTask);
            }
            _loggingManager = null;
            _scheduler = null;
            _scheduledTask = null;
        }

        private IEnumerator FlushTask()
        {
            while (true)
            {
                yield return _interval;
                _loggingManager?.Flush();
            }
        }

        public void Dispose()
        {
            Detach();
        }
    }
}