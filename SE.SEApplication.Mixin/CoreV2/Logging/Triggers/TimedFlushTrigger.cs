using System;
using System.Collections;

namespace IngameScript
{
    public class TimedFlushTrigger : ILoggingTrigger
    {
        private readonly TimeSpan _interval;
        private ILoggingManager _loggingManager;
        private ISchedulerProviderV2 _scheduler;
        private IEnumerator _scheduledTask;
        private long _taskId = -1;

        public TimedFlushTrigger(TimeSpan interval)
        {
            _interval = interval;
        }

        public void Attach(ILoggingManager manager, ISchedulerProviderV2 scheduler, ICommandProvider commands)
        {
            _loggingManager = manager;
            _scheduler = scheduler;
            _scheduledTask = FlushTask();
            _taskId = _scheduler.GetScheduler().AddTask(nameof(TimedFlushTrigger),_scheduledTask);
        }

        public void Detach()
        {
            if (_scheduler != null && _scheduledTask != null && _taskId > 0)
            {
                _scheduler.GetScheduler().RemoveTask(_taskId);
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